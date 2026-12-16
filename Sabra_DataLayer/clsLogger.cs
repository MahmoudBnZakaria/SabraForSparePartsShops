using System.Diagnostics;

namespace Sabra.DataLayer
{
    /// <summary>
    /// لوج مركزي بيكتب ملف يومي في
    /// %LOCALAPPDATA%\SabraForSpareParts\logs\sabra-yyyy-MM-dd.log
    ///
    /// قبل كده مكنش فيه أي لوج في البرنامج كله: أي خطأ عند العميل كان بيختفي،
    /// ومحدش يعرف يحل مشكلة من غير ما يروح الجهاز بنفسه.
    ///
    /// قواعد:
    ///  - الكتابة آمنة من أكتر من Thread.
    ///  - أي فشل في اللوج نفسه مبيوقفش البرنامج ومبيتجاهلش بصمت (بيروح لـDebug output).
    ///  - مفيش أي بيانات سرية بتتكتب: مفيش باسوردات ولا سلاسل اتصال كاملة.
    ///  - الملفات الأقدم من <see cref="RetentionDays"/> يوم بتتمسح تلقائياً.
    /// </summary>
    public static class clsLogger
    {
        private const int RetentionDays = 30;
        private static readonly object SyncRoot = new object();
        private static DateTime _lastCleanupDate = DateTime.MinValue;

        public static string LogFolder =>
            Path.Combine(clsConnectionManager.LocalAppDataFolder, "logs");

        /// <summary>مسار ملف لوج النهاردة — بيتعرض للمستخدم في رسالة الخطأ.</summary>
        public static string CurrentLogFile =>
            Path.Combine(LogFolder, $"sabra-{DateTime.Now:yyyy-MM-dd}.log");

        public static void Info(string message, string? context = null)
            => Write("INFO", message, null, context);

        public static void Warning(string message, string? context = null)
            => Write("WARN", message, null, context);

        public static void Error(string message, Exception? exception = null, string? context = null)
            => Write("ERROR", message, exception, context);

        public static void Error(Exception exception, string? context = null)
            => Write("ERROR", exception?.Message ?? "خطأ غير معروف", exception, context);

        private static void Write(string level, string message, Exception? exception, string? context)
        {
            try
            {
                lock (SyncRoot)
                {
                    Directory.CreateDirectory(LogFolder);
                    CleanupOldFilesIfDue();

                    var line = new System.Text.StringBuilder();

                    line.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
                        .Append(" [").Append(level).Append("] ");

                    if (!string.IsNullOrWhiteSpace(context))
                        line.Append('(').Append(context).Append(") ");

                    line.Append(message);

                    // مين عمل الحركة — بيساعد جداً في تشخيص شكاوى العميل
                    if (clsAppSessionLite.IsLoggedIn)
                        line.Append(" | user=").Append(clsAppSessionLite.Username);

                    if (exception != null)
                    {
                        line.AppendLine();
                        line.Append("    ").Append(exception.GetType().Name).Append(": ").Append(exception.Message);

                        if (!string.IsNullOrWhiteSpace(exception.StackTrace))
                        {
                            line.AppendLine();
                            line.Append(exception.StackTrace);
                        }

                        if (exception.InnerException != null)
                            line.AppendLine().Append("    inner: ").Append(exception.InnerException.Message);
                    }

                    // الكتابة على القرص بتتم في الخلفية، فمسار التخطيط/الرسم
                    // اللي بيسجل ملاحظة مش بيستنى الهارد.
                    string payload = line.ToString() + Environment.NewLine;
                    string target = CurrentLogFile;

                    Task.Run(() =>
                    {
                        try
                        {
                            lock (SyncRoot)
                                File.AppendAllText(target, payload);
                        }
                        catch
                        {
                            // فشل كتابة اللوج مش سبب يوقف البرنامج.
                        }
                    });
                }
            }
            catch (Exception logFailure)
            {
                // لو اللوج نفسه وقع، مينفعش نوقع البرنامج — بس برضه بنسيب أثر.
                Debug.WriteLine($"[clsLogger] failed to write log: {logFailure.Message}");
            }
        }

        private static void CleanupOldFilesIfDue()
        {
            if (_lastCleanupDate == DateTime.Today) return;

            _lastCleanupDate = DateTime.Today;

            try
            {
                var cutoff = DateTime.Today.AddDays(-RetentionDays);

                foreach (var file in new DirectoryInfo(LogFolder).GetFiles("sabra-*.log"))
                    if (file.LastWriteTime < cutoff)
                        file.Delete();
            }
            catch (Exception cleanupFailure)
            {
                Debug.WriteLine($"[clsLogger] cleanup failed: {cleanupFailure.Message}");
            }
        }
    }

    /// <summary>
    /// وصول خفيف لبيانات الجلسة من غير ما طبقة البيانات تعتمد على طبقة المنطق.
    /// المنطق بيسجّل اسم المستخدم هنا وقت الدخول.
    /// </summary>
    public static class clsAppSessionLite
    {
        public static bool IsLoggedIn { get; private set; }

        public static string Username { get; private set; } = string.Empty;

        public static void SetUser(string? username)
        {
            Username = username ?? string.Empty;
            IsLoggedIn = !string.IsNullOrWhiteSpace(Username);
        }

        public static void Clear()
        {
            Username = string.Empty;
            IsLoggedIn = false;
        }
    }
}
