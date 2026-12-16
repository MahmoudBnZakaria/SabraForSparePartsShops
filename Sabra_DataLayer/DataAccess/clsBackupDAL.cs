using Microsoft.Data.SqlClient;
using Sabra.DataLayer.Models;
using System.Data;

namespace Sabra.DataLayer.Models
{
    /// <summary>نتيجة عملية نسخ احتياطي واحدة.</summary>
    public class clsBackupResult
    {
        public string FilePath { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public bool Verified { get; set; }
        public TimeSpan Duration { get; set; }
        public string DatabaseName { get; set; } = string.Empty;

        public string SizeText => SizeBytes >= 1024L * 1024L
            ? $"{SizeBytes / (1024d * 1024d):0.0} ميجا"
            : $"{SizeBytes / 1024d:0} كيلو";
    }

    /// <summary>حالة الداتابيز الحالية — بتظهر في شاشة النسخ الاحتياطي.</summary>
    public class clsDatabaseStatus
    {
        public string DatabaseName { get; set; } = string.Empty;
        public double DataSizeMb { get; set; }
        public double LogSizeMb { get; set; }
        public string RecoveryModel { get; set; } = string.Empty;
        public DateTime? LastBackupAt { get; set; }
        public string ServerName { get; set; } = string.Empty;
    }

    /// <summary>ملف نسخة احتياطية موجود على الجهاز.</summary>
    public class clsBackupFileItem
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTime CreatedAt { get; set; }

        public string SizeText => SizeBytes >= 1024L * 1024L
            ? $"{SizeBytes / (1024d * 1024d):0.0} ميجا"
            : $"{SizeBytes / 1024d:0} كيلو";
    }
}

namespace Sabra.DataLayer.DataAccess
{
    /// <summary>
    /// النسخ الاحتياطي والاسترجاع الحقيقيين بـ BACKUP DATABASE / RESTORE DATABASE.
    ///
    /// ملاحظة مهمة عن المسارات: SQL Server هو اللي بيكتب ويقرأ ملف النسخة، مش البرنامج.
    /// فلو خدمة SQL Server مش قادرة توصل للمجلد اللي المستخدم اختاره (وده الحال لما تكون
    /// شغالة بحساب NT SERVICE\MSSQLSERVER والمجلد جوه LOCALAPPDATA)، بنعمل النسخة في مجلد
    /// الـBackup الافتراضي للسيرفر وبعدين ننقلها للمكان المطلوب. ونفس الحكاية في الاسترجاع.
    /// </summary>
    public class clsBackupDAL
    {
        private const string BackupNameInfix = "_Backup_";

        /// <summary>أرقام أخطاء SQL Server اللي معناها إن السيرفر مش قادر يوصل لمسار على القرص.</summary>
        private static readonly int[] PathErrors = { 3201, 3202, 5120, 5133 };

        /// <summary>أخطاء معناها إن مسارات الملفات اللي في النسخة مش صالحة على السيرفر ده.</summary>
        private static readonly int[] MoveRequiredErrors = { 3154, 3234, 5133, 1834, 5123 };

        // ── حالة الداتابيز ───────────────────────────────────────────
        public clsDatabaseStatus GetStatus()
        {
            var status = new clsDatabaseStatus();

            using (var conn = clsConnectionManager.GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT DB_NAME() AS DatabaseName,
       SUM(CASE WHEN type_desc = 'ROWS' THEN size ELSE 0 END) * 8.0 / 1024.0 AS DataMb,
       SUM(CASE WHEN type_desc = 'LOG'  THEN size ELSE 0 END) * 8.0 / 1024.0 AS LogMb,
       CAST(SERVERPROPERTY('ServerName') AS nvarchar(256)) AS ServerName,
       (SELECT recovery_model_desc FROM sys.databases WHERE name = DB_NAME()) AS RecoveryModel
FROM sys.database_files;", conn))
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        status.DatabaseName = r.GetStr("DatabaseName") ?? string.Empty;
                        status.DataSizeMb = (double)r.GetDec("DataMb");
                        status.LogSizeMb = (double)r.GetDec("LogMb");
                        status.ServerName = r.GetStr("ServerName") ?? string.Empty;
                        status.RecoveryModel = r.GetStr("RecoveryModel") ?? string.Empty;
                    }
                }

                // msdb مش مضمون إن المستخدم عنده صلاحية عليها، فالفشل هنا مش خطأ.
                try
                {
                    using var cmd = new SqlCommand(@"
SELECT MAX(backup_finish_date)
FROM msdb.dbo.backupset
WHERE database_name = DB_NAME() AND type = 'D';", conn);
                    var value = cmd.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                        status.LastBackupAt = Convert.ToDateTime(value);
                }
                catch (SqlException)
                {
                    status.LastBackupAt = null;
                }
            }

            return status;
        }

        // ── نسخ احتياطي ──────────────────────────────────────────────
        public clsBackupResult Backup(string destinationFolder, Action<int> progress = null)
        {
            if (string.IsNullOrWhiteSpace(destinationFolder))
                throw new InvalidOperationException("لازم تحدد مكان حفظ النسخة الاحتياطية.");

            Directory.CreateDirectory(destinationFolder);

            var started = DateTime.UtcNow;
            var databaseName = GetDatabaseName();
            var fileName = BuildFileName(databaseName);
            var requestedPath = Path.Combine(destinationFolder, fileName);

            string serverSidePath;

            try
            {
                // المحاولة الأولى: السيرفر يكتب الملف على المسار المطلوب مباشرة.
                BackupTo(databaseName, requestedPath, progress);
                serverSidePath = requestedPath;
            }
            catch (SqlException ex) when (IsPathError(ex))
            {
                // السيرفر مش قادر يوصل للمسار: نعمل النسخة في مجلده الافتراضي وننقلها.
                var fallbackFolder = GetServerFolder("InstanceDefaultBackupPath")
                    ?? throw new InvalidOperationException(
                        "خدمة SQL Server مش قادرة تكتب النسخة في المكان المختار، ومقدرتش أحدد مجلد النسخ " +
                        "الافتراضي للسيرفر. اختار مكان تاني، أو ادي حساب خدمة SQL Server صلاحية على المجلد ده.", ex);

                Directory.CreateDirectory(fallbackFolder);
                var tempPath = Path.Combine(fallbackFolder, fileName);

                BackupTo(databaseName, tempPath, progress);
                serverSidePath = tempPath;

                // لو المستخدم اختار مجلد السيرفر نفسه، الملف في مكانه الصح بالفعل.
                if (!string.Equals(tempPath, requestedPath, StringComparison.OrdinalIgnoreCase))
                    File.Copy(tempPath, requestedPath, overwrite: true);
            }

            // ملف الـbackup لازم يعدّي RESTORE VERIFYONLY قبل ما نقول إنه سليم.
            var verified = Verify(serverSidePath);

            if (!string.Equals(serverSidePath, requestedPath, StringComparison.OrdinalIgnoreCase))
            {
                try { File.Delete(serverSidePath); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }

            return new clsBackupResult
            {
                FilePath = requestedPath,
                SizeBytes = new FileInfo(requestedPath).Length,
                Verified = verified,
                Duration = DateTime.UtcNow - started,
                DatabaseName = databaseName
            };
        }

        /// <summary>RESTORE VERIFYONLY — يتأكد إن الملف نسخة سليمة قابلة للاسترجاع.</summary>
        public bool Verify(string backupFilePath)
        {
            using var conn = OpenMaster();
            using var cmd = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @path WITH CHECKSUM;", conn);
            cmd.Parameters.Add("@path", SqlDbType.NVarChar, 4000).Value = backupFilePath;
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            return true;
        }

        // ── استرجاع ──────────────────────────────────────────────────
        /// <summary>
        /// استرجاع نسخة فوق الداتابيز الحالية.
        /// بيفصل كل الاتصالات التانية (SINGLE_USER WITH ROLLBACK IMMEDIATE) ويرجّعها MULTI_USER في الآخر
        /// حتى لو الاسترجاع فشل.
        /// </summary>
        public void Restore(string backupFilePath, Action<string> progress = null)
        {
            if (!File.Exists(backupFilePath))
                throw new FileNotFoundException("ملف النسخة الاحتياطية غير موجود.", backupFilePath);

            var databaseName = GetDatabaseName();
            var sourcePath = MakeVisibleToServer(backupFilePath);

            var files = ReadBackupFileList(sourcePath);
            if (files.Count == 0)
                throw new InvalidOperationException(
                    "الملف المختار مش نسخة احتياطية صالحة (مفيش ملفات داتابيز جواه).");

            using var conn = OpenMaster();
            conn.InfoMessage += (_, e) =>
            {
                foreach (SqlError line in e.Errors)
                    if (!string.IsNullOrWhiteSpace(line.Message))
                        progress?.Invoke(line.Message.Trim());
            };

            try
            {
                progress?.Invoke("بفصل الاتصالات التانية عن الداتابيز...");
                Execute(conn, $"ALTER DATABASE {Quote(databaseName)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", 120);

                progress?.Invoke("بسترجع النسخة...");

                try
                {
                    // الأول بنجرّب بمسارات النسخة الأصلية — الحالة العادية على نفس السيرفر.
                    Execute(conn, BuildRestoreCommand(databaseName, moveClause: string.Empty), 0,
                        ("@path", sourcePath));
                }
                catch (SqlException ex) when (MoveRequiredErrors.Contains(ex.Number))
                {
                    // النسخة جاية من سيرفر بمسارات مختلفة: نحدد مسارات جديدة للملفات.
                    progress?.Invoke("مسارات الملفات القديمة مش موجودة على السيرفر، بعدل المسارات...");
                    var moveClause = BuildMoveClause(databaseName, files);
                    Execute(conn, BuildRestoreCommand(databaseName, moveClause), 0, ("@path", sourcePath));
                }

                progress?.Invoke("تم الاسترجاع.");
            }
            finally
            {
                // مهم: لازم نرجّع الداتابيز MULTI_USER حتى لو الاسترجاع فشل،
                // وإلا تفضل مقفولة ومحدش يقدر يدخل.
                try
                {
                    Execute(conn, $"ALTER DATABASE {Quote(databaseName)} SET MULTI_USER;", 120);
                }
                catch (SqlException) { }

                // الاتصالات القديمة في الـpool بقت على داتابيز اتغيّر محتواها بالكامل.
                SqlConnection.ClearAllPools();
            }

            if (!string.Equals(sourcePath, backupFilePath, StringComparison.OrdinalIgnoreCase))
            {
                try { File.Delete(sourcePath); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        // ── ملفات النسخ ──────────────────────────────────────────────
        public List<clsBackupFileItem> ListBackupFiles(string folder)
        {
            var items = new List<clsBackupFileItem>();

            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return items;

            foreach (var file in new DirectoryInfo(folder).GetFiles("*" + BackupNameInfix + "*.bak"))
            {
                items.Add(new clsBackupFileItem
                {
                    FileName = file.Name,
                    FullPath = file.FullName,
                    SizeBytes = file.Length,
                    CreatedAt = file.CreationTime
                });
            }

            return items.OrderByDescending(x => x.CreatedAt).ToList();
        }

        /// <summary>بيمسح أقدم النسخ ويسيب أحدث <paramref name="keepCount"/> نسخة. بيرجع عدد الملفات اللي اتمسحت.</summary>
        public int CleanupOldBackups(string folder, int keepCount)
        {
            if (keepCount < 1) keepCount = 1;

            var deleted = 0;
            foreach (var item in ListBackupFiles(folder).Skip(keepCount))
            {
                try
                {
                    File.Delete(item.FullPath);
                    deleted++;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }

            return deleted;
        }

        public string GetDatabaseName()
        {
            var builder = new SqlConnectionStringBuilder(clsConnectionManager.ConnectionString);
            var name = builder.InitialCatalog;

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("اسم الداتابيز مش موجود في سلسلة الاتصال.");

            return name;
        }

        // ── أدوات داخلية ─────────────────────────────────────────────
        private static string BuildFileName(string databaseName)
            => $"{databaseName}{BackupNameInfix}{DateTime.Now:yyyyMMdd_HHmmss}.bak";

        private static string Quote(string identifier) => "[" + identifier.Replace("]", "]]") + "]";

        private static string Literal(string value) => "N'" + value.Replace("'", "''") + "'";

        private static string BuildRestoreCommand(string databaseName, string moveClause)
            => $"RESTORE DATABASE {Quote(databaseName)} FROM DISK = @path WITH REPLACE, RECOVERY{moveClause};";

        private static void Execute(SqlConnection conn, string sql, int timeoutSeconds, params (string Name, object Value)[] parameters)
        {
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandTimeout = timeoutSeconds;
            foreach (var p in parameters)
                cmd.Parameters.Add(p.Name, SqlDbType.NVarChar, 4000).Value = p.Value;
            cmd.ExecuteNonQuery();
        }

        private void BackupTo(string databaseName, string path, Action<int> progress)
        {
            using var conn = OpenMaster();
            conn.InfoMessage += (_, e) =>
            {
                foreach (SqlError line in e.Errors)
                {
                    var percent = ParsePercent(line.Message);
                    if (percent.HasValue) progress?.Invoke(percent.Value);
                }
            };

            Execute(conn,
                $"BACKUP DATABASE {Quote(databaseName)} TO DISK = @path WITH INIT, CHECKSUM, STATS = 10;",
                0, ("@path", path));
        }

        private static int? ParsePercent(string message)
        {
            // SQL Server بيبعت: "10 percent processed."
            var index = message.IndexOf("percent", StringComparison.OrdinalIgnoreCase);
            if (index <= 0) return null;

            return int.TryParse(message.Substring(0, index).Trim(), out var value) ? value : null;
        }

        private static bool IsPathError(SqlException ex) => PathErrors.Contains(ex.Number);

        private string? GetServerFolder(string propertyName)
        {
            using var conn = OpenMaster();
            using var cmd = new SqlCommand(
                $"SELECT CAST(SERVERPROPERTY('{propertyName}') AS nvarchar(4000));", conn);
            var value = cmd.ExecuteScalar() as string;
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private SqlConnection OpenMaster()
        {
            var builder = new SqlConnectionStringBuilder(clsConnectionManager.ConnectionString)
            {
                InitialCatalog = "master"
            };

            var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// الملف لازم يكون مقروء من خدمة SQL Server. لو المستخدم اختار ملف من مجلده ومش متاح للسيرفر،
        /// بننسخه لمجلد النسخ الافتراضي للسيرفر ونسترجع من هناك.
        /// </summary>
        private string MakeVisibleToServer(string backupFilePath)
        {
            try
            {
                if (ReadBackupFileList(backupFilePath).Count > 0) return backupFilePath;
            }
            catch (SqlException ex) when (IsPathError(ex))
            {
                // مكملين: هننسخ الملف لمكان السيرفر شايفه.
            }

            var folder = GetServerFolder("InstanceDefaultBackupPath")
                ?? throw new InvalidOperationException(
                    "خدمة SQL Server مش قادرة تقرأ ملف النسخة، ومقدرتش أحدد مجلدها الافتراضي. " +
                    "انقل الملف لمجلد على السيرفر وحدد مساره.");

            Directory.CreateDirectory(folder);
            var target = Path.Combine(folder, $"restore_{DateTime.Now:yyyyMMdd_HHmmss}_{Path.GetFileName(backupFilePath)}");
            File.Copy(backupFilePath, target, overwrite: true);

            return target;
        }

        private sealed class BackupFileEntry
        {
            public string LogicalName { get; set; } = string.Empty;
            public bool IsData { get; set; }
        }

        private List<BackupFileEntry> ReadBackupFileList(string serverSidePath)
        {
            var entries = new List<BackupFileEntry>();

            using var conn = OpenMaster();
            using var cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @path;", conn);
            cmd.Parameters.Add("@path", SqlDbType.NVarChar, 4000).Value = serverSidePath;
            cmd.CommandTimeout = 600;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                entries.Add(new BackupFileEntry
                {
                    LogicalName = reader["LogicalName"] as string ?? string.Empty,
                    IsData = string.Equals(reader["Type"] as string, "D", StringComparison.OrdinalIgnoreCase)
                });
            }

            return entries;
        }

        /// <summary>
        /// بيبني جملة MOVE لكل ملف في النسخة، بمسارات على السيرفر الحالي.
        /// بتستخدم لما النسخة جاية من سيرفر تاني أو مساراتها القديمة مش موجودة.
        /// </summary>
        private string BuildMoveClause(string databaseName, List<BackupFileEntry> files)
        {
            var folder = GetServerFolder("InstanceDefaultDataPath");
            if (string.IsNullOrWhiteSpace(folder))
                throw new InvalidOperationException(
                    "مقدرتش أحدد مجلد ملفات الداتابيز على السيرفر عشان أعدّل مسارات الاسترجاع.");

            var clauses = new List<string>();
            var dataIndex = 0;

            foreach (var file in files)
            {
                var target = file.IsData
                    ? Path.Combine(folder, dataIndex == 0 ? $"{databaseName}.mdf" : $"{databaseName}_{dataIndex}.mdf")
                    : Path.Combine(folder, $"{databaseName}_log.ldf");

                if (file.IsData) dataIndex++;

                clauses.Add($"MOVE {Quote(file.LogicalName)} TO {Literal(target)}");
            }

            return clauses.Count == 0 ? string.Empty : ", " + string.Join(", ", clauses);
        }
    }
}
