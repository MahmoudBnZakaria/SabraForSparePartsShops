using System;
using System.IO;
using System.Text.Json;

namespace SabraForSpareParts
{
    /// <summary>
    /// إعدادات النسخ الاحتياطي زي ما هي محفوظة في settings.json.
    ///
    /// كانت كلاس جوه شاشة النسخ الاحتياطي، فكانت الجدولة مربوطة بعمر الشاشة:
    /// لو الشاشة ما اتفتحتش أو التطبيق قفل، النسخة التلقائية ما بتتعملش،
    /// وفشلها كان بيتكتم. دلوقتي الموديل ده مشترك بين الشاشة والعامل المستقل.
    /// </summary>
    public class clsBackupSettings
    {
        public string? BackupLocation { get; set; }

        public bool AutomaticBackupEnabled { get; set; } = true;

        public string? BackupRepetition { get; set; } = "يومي";

        public TimeSpan BackupTime { get; set; } = new TimeSpan(23, 0, 0);

        /// <summary>آخر نسخة نجحت (التاريخ اللي بيتعرض للمستخدم).</summary>
        public DateTime? LastBackupDate { get; set; }

        public string? LastBackupFile { get; set; }

        public DateTime? LastRestoreDate { get; set; }

        public string? LastRestoreFile { get; set; }

        public bool GoogleDriveEnabled { get; set; }

        public string? GoogleDrivePath { get; set; }

        public bool CreateBackupBeforeRestore { get; set; } = true;

        public bool KeepBackupHistory { get; set; } = true;

        public int MaxBackupFiles { get; set; } = 30;

        // ---- حالة المحاولة الأخيرة ----
        // موجودة عشان الشاشة تقدر تقول «آخر محاولة فشلت بكذا» بدل ما تسكت،
        // بدل ما المستخدم يفتكر إن عنده نسخة حديثة وهو مش عنده.

        public DateTime? LastAttemptDate { get; set; }

        public bool LastAttemptSucceeded { get; set; }

        public string? LastAttemptError { get; set; }

        public DateTime? LastVerifyDate { get; set; }

        public bool LastVerifyOk { get; set; }

        public string? LastVerifyMessage { get; set; }

        /// <summary>مسار ملف إعدادات النسخ الاحتياطي (نفس المسار القديم بالحرف).</summary>
        public static string DefaultSettingsPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SabraForSpareParts",
            "settings.json");

        public static clsBackupSettings Load(string? path = null)
        {
            path ??= DefaultSettingsPath;

            try
            {
                if (!File.Exists(path))
                    return CreateDefault();

                var json = File.ReadAllText(path);

                var loaded = JsonSerializer.Deserialize<clsBackupSettings>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return loaded ?? CreateDefault();
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "clsBackupSettings.Load");

                // لو الملف الرئيسي بايظ، بنجرب نسخة الاسترجاع قبل ما نرجع الافتراضي.
                try
                {
                    var backupPath = path + ".bak";

                    if (File.Exists(backupPath))
                    {
                        var json = File.ReadAllText(backupPath);

                        var loaded = JsonSerializer.Deserialize<clsBackupSettings>(
                            json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (loaded != null)
                            return loaded;
                    }
                }
                catch (Exception backupEx)
                {
                    Sabra.DataLayer.clsLogger.Error(backupEx, "clsBackupSettings.Load(backup)");
                }

                return CreateDefault();
            }
        }

        public static clsBackupSettings CreateDefault()
        {
            return new clsBackupSettings
            {
                BackupLocation = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "SabraForSpareParts",
                    "Backups"),
                AutomaticBackupEnabled = true,
                BackupRepetition = "يومي",
                BackupTime = new TimeSpan(23, 0, 0),
                GoogleDriveEnabled = false,
                GoogleDrivePath = string.Empty,
                CreateBackupBeforeRestore = true,
                KeepBackupHistory = true,
                MaxBackupFiles = 30
            };
        }

        /// <summary>
        /// بيحفظ الإعدادات بطريقة آمنة: ملف مؤقت فريد، وبعدين استبدال ذري للقديم
        /// مع الاحتفاظ بنسخة استرجاع. القديم ما بيتمسحش قبل ما البديل يتكتب بالكامل،
        /// فمفيش لحظة يبقى فيها البرنامج من غير إعدادات.
        /// </summary>
        public bool Save(out string? error, string? path = null)
        {
            path ??= DefaultSettingsPath;
            error = null;
            string? tempPath = null;

            try
            {
                var directory = Path.GetDirectoryName(path);

                if (!string.IsNullOrWhiteSpace(directory))
                    Directory.CreateDirectory(directory);

                // اسم فريد لكل عملية حفظ: نسختين بيحفظوا في نفس اللحظة ما بيدوسوش على بعض.
                tempPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

                File.WriteAllText(
                    tempPath,
                    JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));

                if (File.Exists(path))
                {
                    // File.Replace بينقل الجديد مكان القديم في خطوة واحدة،
                    // وبيحفظ نسخة الاسترجاع في .bak لو أي حاجة فشلت.
                    File.Replace(tempPath, path, path + ".bak", true);
                }
                else
                {
                    File.Move(tempPath, path);
                }

                tempPath = null;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Sabra.DataLayer.clsLogger.Error(ex, "clsBackupSettings.Save");
                return false;
            }
            finally
            {
                if (tempPath != null)
                {
                    try
                    {
                        if (File.Exists(tempPath))
                            File.Delete(tempPath);
                    }
                    catch
                    {
                        // ملف مؤقت فاضل مش مشكلة تستاهل توقف الحفظ.
                    }
                }
            }
        }
    }
}
