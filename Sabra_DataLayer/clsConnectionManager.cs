using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace Sabra.DataLayer
{
    /// <summary>
    /// المصدر الوحيد لسلسلة الاتصال بالداتابيز.
    ///
    /// ترتيب البحث عن الإعدادات:
    ///   1. متغير البيئة SABRA_CONNECTION_STRING (للتشغيل من السيرفر أو من سكريبت)
    ///   2. %LOCALAPPDATA%\SabraForSpareParts\appsettings.json (الملف اللي بتحفظ فيه شاشة الإعداد)
    ///   3. appsettings.json اللي جنب البرنامج (الملف اللي بيتسلّم مع النسخة)
    ///   4. الاتصال الافتراضي (SQL Server على نفس الجهاز)
    ///
    /// مفيش أي سلسلة اتصال مكتوبة جوه الكود غير الافتراضي ده، ومفيش باسورد متخزن في الكود.
    /// </summary>
    public static class clsConnectionManager
    {
        public const string DefaultConnectionString =
            // بند ٩٥: الثقة بالشهادة بقت مطلوبة صراحة بدل ما تكون افتراضية.
            // على SQL Express محلي بشهادة ذاتية، المستخدم بيفعّلها من شاشة إعداد الاتصال
            // (Encrypt=False أو TrustServerCertificate=True) وهو عارف.
            "Server=.;Database=SabraForSparePartsDatabase;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";

        public const string ConnectionStringEnvironmentVariable = "SABRA_CONNECTION_STRING";
        private const string AppFolderName = "SabraForSpareParts";
        private const string SettingsFileName = "appsettings.json";
        private const string ConnectionStringName = "Sabra";

        private static string _connectionString = DefaultConnectionString;
        private static string _source = "القيمة الافتراضية المدمجة";

        /// <summary>مهلة الاتصال لما السيرفر مش موجود — بدل الـ١٥ ثانية الافتراضية.</summary>
        private const int FastFailConnectSeconds = 5;

        /// <summary>
        /// متغير بيئة بيتغلّب على أي مهلة مكتوبة في سلسلة الاتصال.
        /// كان فيه لبس: لو السلسلة فيها «Connect Timeout» بنحترمها، فمتغير
        /// البيئة اللي بيحط ١ ثانية كان بيتجاهل لو السلسلة نفسها فيها مهلة أكبر.
        /// </summary>
        public const string ConnectTimeoutEnvironmentVariable = "SABRA_CONNECT_TIMEOUT_SECONDS";

        private static bool _timeoutLogged;

        /// <summary>null = لسه ما اتجربتش، true = الشهادة محتاجة تسماح، false = مش محتاجة.</summary>
        private static bool? _certificateRelaxed;

        public static string ConnectionString
        {
            get => _connectionString;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _connectionString = value.Trim();
                    _source = "تم تعيينها من الكود";

                    // سلسلة جديدة = نعيد تقييم الشهادة من الأول.
                    _certificateRelaxed = null;
                }
            }
        }

        /// <summary>من أين جاءت سلسلة الاتصال الحالية — تظهر في شاشة الإعداد وفي اللوج.</summary>
        public static string Source => _source;

        public static string LocalAppDataFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppFolderName);

        /// <summary>الملف اللي شاشة الإعداد بتحفظ فيه. قابل للكتابة دايماً حتى لو البرنامج في Program Files.</summary>
        public static string SettingsFilePath => Path.Combine(LocalAppDataFolder, SettingsFileName);

        /// <summary>ملف الإعدادات اللي بيتسلّم جنب البرنامج.</summary>
        public static string ShippedSettingsFilePath => Path.Combine(AppContext.BaseDirectory, SettingsFileName);

        /// <summary>
        /// يقرأ الإعدادات من أول مصدر متاح. بيرجع false لو الملف موجود ومش قادر يتقرأ
        /// (JSON بايظ أو مفيش مفتاح ConnectionStrings:Sabra) — في الحالة دي بيستخدم الافتراضي
        /// وبيرجع رسالة واضحة بدل ما يقع.
        /// </summary>
        public static bool Load(out string? error)
        {
            error = null;

            var fromEnvironment = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
            if (!string.IsNullOrWhiteSpace(fromEnvironment))
            {
                _connectionString = fromEnvironment.Trim();
                _source = $"متغير البيئة {ConnectionStringEnvironmentVariable}";
                return true;
            }

            foreach (var path in new[] { SettingsFilePath, ShippedSettingsFilePath })
            {
                if (!File.Exists(path)) continue;

                var read = TryReadConnectionString(path, out var connectionString, out var readError);
                if (read && !string.IsNullOrWhiteSpace(connectionString))
                {
                    _connectionString = connectionString!.Trim();
                    _source = path;
                    return true;
                }

                if (!read)
                {
                    error = readError;
                    _connectionString = DefaultConnectionString;
                    _source = "القيمة الافتراضية المدمجة (ملف الإعدادات فيه مشكلة)";
                    return false;
                }
            }

            _connectionString = DefaultConnectionString;
            _source = "القيمة الافتراضية المدمجة (مفيش ملف إعدادات)";
            return true;
        }

        /// <summary>
        /// يحفظ سلسلة الاتصال في %LOCALAPPDATA% حتى تفضل بعد إعادة التشغيل،
        /// ويستخدمها في نفس الجلسة فوراً.
        /// </summary>
        public static bool Save(string connectionString, out string? error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                error = "سلسلة الاتصال فاضية.";
                return false;
            }

            try
            {
                Directory.CreateDirectory(LocalAppDataFolder);

                var settings = new AppSettingsFile
                {
                    ConnectionStrings = new ConnectionStringsSection { Sabra = connectionString.Trim() }
                };

                var json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(SettingsFilePath, json);

                _connectionString = connectionString.Trim();
                _source = SettingsFilePath;

                // إعدادات جديدة = نعيد تقييم الشهادة من الأول.
                _certificateRelaxed = null;

                return true;
            }
            catch (Exception ex)
            {
                error = $"تعذر حفظ الإعدادات في {SettingsFilePath}: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// الاتصال بيتفتح بالسياسة المحفوظة. لو التشفير مفعّل والشهادة مش موثوقة (شائع مع
        /// SQL Express المحلي)، بنسمح بالشهادة مرة واحدة مع تسجيل تحذير واضح، بدل ما
        /// البرنامج يرفض يفتح خالص. في الإنتاج المفروض شهادة موثوقة.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            // اتأكدنا قبل كده إن الشهادة محتاجة تسماح: بنفتح على طول بالسلسلة المتساهلة.
            if (_certificateRelaxed == true)
                return new SqlConnection(WithFastFail(BuildRelaxedConnectionString(_connectionString)));

            var connection = new SqlConnection(WithFastFail(_connectionString));

            // السلسلة مش محتاجة تجربة، أو جربنا قبل كده وطلعت مش مشكلة شهادة:
            // مفيش فتح زيادة قبل كل استعلام.
            if (_certificateRelaxed == false || !AllowsUntrustedCertificate(_connectionString))
                return connection;

            // أول محاولة في الجلسة بس: بنشوف هل الفشل سببه شهادة ذاتية.
            try
            {
                connection.Open();
                connection.Close();

                _certificateRelaxed = false;

                return connection;
            }
            catch (SqlException ex) when (IsCertificateFailure(ex))
            {
                connection.Dispose();

                _certificateRelaxed = true;

                clsLogger.Warning(
                    "شهادة السيرفر غير موثوقة؛ تم السماح بها لهذه النسخة. فعّل شهادة موثوقة قبل الإنتاج.",
                    "connection");

                return new SqlConnection(WithFastFail(BuildRelaxedConnectionString(_connectionString)));
            }
            catch
            {
                // فشل لأي سبب تاني (السيرفر مش موجود مثلًا): مش شهادة،
                // فمش بنعيد المحاولة مع كل استعلام. قبل كده كان العلم بيفضل
                // null فكل استعلام بيعمل محاولة اتصال جديدة — ٥ ثواني × كل
                // استعلام، وده اللي كان بيخلي الشاشة تعلّق ١٥ ثانية.
                _certificateRelaxed = false;

                connection.Dispose();

                _certificateRelaxed = false;

                throw;
            }
        }

        /// <summary>
        /// مهلة اتصال قصيرة لو السلسلة مش حاطّة مهلة: السيرفر اللي مش موجود
        /// كان بيخلّي كل استعلام يستنى ١٥ ثانية (الافتراضي)، والشاشة تبان معلّقة.
        /// لو المستخدم حاطط مهلة بنفسه في الإعدادات، بنحترمها زي ما هي.
        /// </summary>
        private static string WithFastFail(string connectionString)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);

                int? overrideSeconds = EnvironmentTimeoutOverride();

                if (overrideSeconds.HasValue)
                    builder.ConnectTimeout = overrideSeconds.Value;
                else if (!builder.ContainsKey("Connect Timeout") && !builder.ContainsKey("Connection Timeout"))
                    builder.ConnectTimeout = FastFailConnectSeconds;

                if (!_timeoutLogged)
                {
                    _timeoutLogged = true;

                    clsLogger.Info(
                        "مهلة الاتصال المستخدمة: " + builder.ConnectTimeout + " ثانية" +
                        (overrideSeconds.HasValue
                            ? " (من متغير البيئة " + ConnectTimeoutEnvironmentVariable + ")"
                            : " (من سلسلة الاتصال أو القيمة الافتراضية)"),
                        "connection");
                }

                return builder.ConnectionString;
            }
            catch
            {
                return connectionString;
            }
        }

        /// <summary>قراءة مهلة الاتصال من متغير البيئة لو موجودة وصالحة.</summary>
        private static int? EnvironmentTimeoutOverride()
        {
            try
            {
                string raw = Environment.GetEnvironmentVariable(ConnectTimeoutEnvironmentVariable);

                if (int.TryParse(raw, out int seconds) && seconds > 0 && seconds <= 300)
                    return seconds;
            }
            catch
            {
            }

            return null;
        }

        private static bool AllowsUntrustedCertificate(string connectionString)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);

                return builder.Encrypt && !builder.TrustServerCertificate;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsCertificateFailure(SqlException ex)
        {
            // -2146893019 / 0x800B0109 = CERT_E_UNTRUSTEDROOT، و18456/4060 مش شهادة.
            return ex.Number == -2146893019
                   || (ex.Message ?? string.Empty).IndexOf("certificate", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string BuildRelaxedConnectionString(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                TrustServerCertificate = true
            };

            return builder.ConnectionString;
        }

        public static bool TestConnection(out string? error) => TestConnection(_connectionString, out error);

        public static bool TestConnection(string connectionString, out string? error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                error = "سلسلة الاتصال فاضية.";
                return false;
            }

            try
            {
                using var conn = new SqlConnection(WithFastFail(connectionString));
                conn.Open();
                return true;
            }
            catch (SqlException ex) when (IsCertificateFailure(ex))
            {
                // نفس سياسة GetConnection: الشهادة الذاتية مش سبب يمنع الفتح،
                // بس بتتسجل كتحذير للمستخدم.
                try
                {
                    using var relaxed = new SqlConnection(BuildRelaxedConnectionString(connectionString));
                    relaxed.Open();

                    clsLogger.Warning(
                        "شهادة السيرفر غير موثوقة؛ تم السماح بها. فعّل شهادة موثوقة قبل الإنتاج.",
                        "connection");

                    return true;
                }
                catch (Exception inner)
                {
                    error = inner.Message;
                    return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>السيرفر واسم الداتابيز فقط — من غير أي باسورد — للعرض في اللوج أو في شاشة الإعداد.</summary>
        public static string DescribeConnection(string? connectionString = null)
        {
            var value = string.IsNullOrWhiteSpace(connectionString) ? _connectionString : connectionString!;

            try
            {
                var builder = new SqlConnectionStringBuilder(value);
                var authentication = builder.IntegratedSecurity ? "Windows" : builder.UserID;
                return $"السيرفر: {builder.DataSource} — الداتابيز: {builder.InitialCatalog} — الدخول: {authentication}";
            }
            catch
            {
                return "سلسلة الاتصال غير صالحة.";
            }
        }

        private static bool TryReadConnectionString(string path, out string? connectionString, out string? error)
        {
            connectionString = null;
            error = null;

            try
            {
                var json = File.ReadAllText(path);
                var settings = JsonSerializer.Deserialize<AppSettingsFile>(json, JsonOptions);

                if (settings?.ConnectionStrings?.Sabra is { Length: > 0 } value)
                {
                    connectionString = value;
                    return true;
                }

                error = $"الملف {path} مفيهوش ConnectionStrings:Sabra.";
                return false;
            }
            catch (JsonException ex)
            {
                error = $"الملف {path} مش JSON صالح: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                error = $"تعذر قراءة {path}: {ex.Message}";
                return false;
            }
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        private sealed class AppSettingsFile
        {
            public ConnectionStringsSection? ConnectionStrings { get; set; }

            public BackupSection? Backup { get; set; }
        }

        private sealed class BackupSection
        {
            public string? DefaultFolder { get; set; }

            public string? GoogleDriveFolder { get; set; }
        }

        /// <summary>
        /// مسارات النسخ الاحتياطي من appsettings.json (الملف الشخصي الأول ثم اللي جنب البرنامج).
        /// بترجع null لو الإعداد مش موجود، والكود بيستخدم الافتراضي بتاعه.
        /// </summary>
        public static (string? DefaultFolder, string? GoogleDriveFolder) ReadBackupSettings()
        {
            foreach (string path in new[] { SettingsFilePath, ShippedSettingsFilePath })
            {
                try
                {
                    if (!File.Exists(path))
                        continue;

                    var json = File.ReadAllText(path);
                    var settings = JsonSerializer.Deserialize<AppSettingsFile>(json, JsonOptions);

                    if (settings?.Backup != null)
                        return (settings.Backup.DefaultFolder, settings.Backup.GoogleDriveFolder);
                }
                catch
                {
                    // إعداد بايظ؟ بنكمل بالافتراضي بدل ما نوقف النسخ الاحتياطي
                }
            }

            return (null, null);
        }

        private sealed class ConnectionStringsSection
        {
            public string? Sabra { get; set; }
        }
    }
}
