using System;
using System.IO;
using System.Threading;
using Sabra.DataLayer;
using Sabra.LogicLayer;

namespace SabraForSpareParts
{
    /// <summary>حالة النسخ الاحتياطي اللي بتتعرض للمستخدم.</summary>
    public class clsBackupStatus
    {
        public DateTime? LastBackupDate { get; set; }

        public DateTime? LastAttemptDate { get; set; }

        public bool LastAttemptSucceeded { get; set; }

        public string? LastAttemptError { get; set; }

        public DateTime? LastVerifyDate { get; set; }

        public bool LastVerifyOk { get; set; }

        public string? LastVerifyMessage { get; set; }

        /// <summary>فات ميعاد النسخة ومافيش نسخة ناجحة بعده.</summary>
        public bool IsOverdue { get; set; }

        public DateTime? DueAt { get; set; }
    }

    /// <summary>
    /// العامل اللي بيشغّل النسخة الاحتياطية التلقائية.
    ///
    /// قبل كده الجدولة كانت Timer جوه شاشة النسخ الاحتياطي، وبتقرا حالة كنترولز
    /// وملف إعدادات: لو الشاشة ما اتفتحتش أو التطبيق قفل مفيش حاجة بتشتغل،
    /// وفشل النسخة كان بيتكتم في catch فاضي، فالمستخدم يفتكر إن عنده نسخة حديثة.
    ///
    /// دلوقتي العامل ده مستقل عن الشاشة: بيبدأ مع التطبيق، بيقرا الإعدادات من
    /// الملف نفسه، بيسجل آخر محاولة ونتيجتها وأي خطأ، وبيتحقق دوريًا من آخر نسخة
    /// (VERIFYONLY) عشان نعرف إنها قابلة للاسترجاع فعلًا.
    /// </summary>
    public static class clsBackupScheduler
    {
        private static readonly object _gate = new object();

        private static readonly clsBackupBusiness _business = new clsBackupBusiness();

        private static System.Threading.Timer? _timer;

        private static int _tickRunning;

        /// <summary>بيتنده بعد أي محاولة نسخة (نجحت أو فشلت) عشان الشاشة تحدّث عرضها.</summary>
        public static event EventHandler? StatusChanged;

        public static bool IsRunning
        {
            get
            {
                lock (_gate)
                    return _timer != null;
            }
        }

        public static DateTime? LastRunAt { get; private set; }

        /// <summary>بيبدأ العامل مرة واحدة بس، ومش بيرتبط بعمر أي شاشة.</summary>
        public static void Start()
        {
            lock (_gate)
            {
                if (_timer != null)
                    return;

                // أول فحص بعد 30 ثانية من فتح البرنامج، وبعدها كل دقيقة.
                _timer = new System.Threading.Timer(
                    Tick,
                    null,
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromMinutes(1));
            }
        }

        public static void Stop()
        {
            lock (_gate)
            {
                _timer?.Dispose();
                _timer = null;
            }
        }

        /// <summary>
        /// بتتنادى لما المستخدم يحفظ إعدادات جديدة. العامل بيقرا الإعدادات من الملف
        /// كل فحص، فمحتاج بس فحص فوري بدل ما نستنى الدقيقة الجاية.
        /// </summary>
        public static void NotifySettingsChanged()
        {
            if (!IsRunning)
                return;

            ThreadPool.QueueUserWorkItem(_ => Tick(null));
        }

        public static clsBackupStatus GetStatus()
        {
            var settings = clsBackupSettings.Load();

            return BuildStatus(settings, DateTime.Now);
        }

        private static clsBackupStatus BuildStatus(clsBackupSettings settings, DateTime now)
        {
            DateTime? dueAt = GetDueAt(settings, now);

            return new clsBackupStatus
            {
                LastBackupDate = settings.LastBackupDate,
                LastAttemptDate = settings.LastAttemptDate,
                LastAttemptSucceeded = settings.LastAttemptSucceeded,
                LastAttemptError = settings.LastAttemptError,
                LastVerifyDate = settings.LastVerifyDate,
                LastVerifyOk = settings.LastVerifyOk,
                LastVerifyMessage = settings.LastVerifyMessage,
                DueAt = dueAt,
                IsOverdue = settings.AutomaticBackupEnabled
                            && dueAt.HasValue
                            && now >= dueAt.Value
                            && (!settings.LastAttemptSucceeded || IsDue(settings, now))
            };
        }

        /// <summary>ميعاد النسخة الجاية حسب التكرار والوقت المحفوظين.</summary>
        private static DateTime? GetDueAt(clsBackupSettings settings, DateTime now)
        {
            if (!settings.AutomaticBackupEnabled)
                return null;

            var dueToday = now.Date.Add(settings.BackupTime);

            string repetition = settings.BackupRepetition ?? "يومي";

            if (!settings.LastBackupDate.HasValue)
                return dueToday;

            var last = settings.LastBackupDate.Value;

            if (repetition == "أسبوعي")
                return last.AddDays(7);

            if (repetition == "شهري")
                return last.AddMonths(1);

            return dueToday;
        }

        private static bool IsDue(clsBackupSettings settings, DateTime now)
        {
            var dueAt = GetDueAt(settings, now);

            if (!dueAt.HasValue)
                return false;

            return now >= dueAt.Value;
        }

        private static async void Tick(object? state)
        {
            if (Interlocked.Exchange(ref _tickRunning, 1) == 1)
                return;

            try
            {
                var settings = clsBackupSettings.Load();

                if (!settings.AutomaticBackupEnabled)
                    return;

                var now = DateTime.Now;

                if (!IsDue(settings, now))
                    return;

                await RunBackupAsync(settings);
            }
            catch (Exception ex)
            {
                // مش بنكتم أي استثناء: بيتسجل في اللوج وبيظهر كحالة فشل على الشاشة.
                clsLogger.Error(ex, "clsBackupScheduler.Tick");
            }
            finally
            {
                Interlocked.Exchange(ref _tickRunning, 0);
            }
        }

        private static async System.Threading.Tasks.Task RunBackupAsync(clsBackupSettings settings)
        {
            string folder = settings.BackupLocation ?? string.Empty;

            if (string.IsNullOrWhiteSpace(folder))
            {
                var defaultResult = _business.GetDefaultBackupFolder();

                folder = defaultResult;
            }

            settings.LastAttemptDate = DateTime.Now;

            try
            {
                Directory.CreateDirectory(folder);

                var result = await System.Threading.Tasks.Task.Run(
                    () => _business.CreateBackup(folder));

                if (result == null || !result.Success || result.Data == null)
                {
                    settings.LastAttemptSucceeded = false;
                    settings.LastAttemptError =
                        result?.Message ?? "فشل غير معروف في إنشاء النسخة الاحتياطية.";

                    clsLogger.Error(
                        new InvalidOperationException(settings.LastAttemptError),
                        "clsBackupScheduler.RunBackupAsync");
                }
                else
                {
                    settings.LastAttemptSucceeded = true;
                    settings.LastAttemptError = null;
                    settings.LastBackupDate = DateTime.Now;
                    settings.LastBackupFile = result.Data.FilePath;

                    // اختبار استرجاع دوري: بنتأكد إن آخر نسخة قابلة للاسترجاع فعلًا،
                    // مش بس إن فيه ملف على الجهاز.
                    VerifyLastBackup(settings);
                }
            }
            catch (Exception ex)
            {
                settings.LastAttemptSucceeded = false;
                settings.LastAttemptError = ex.Message;

                clsLogger.Error(ex, "clsBackupScheduler.RunBackupAsync");
            }
            finally
            {
                settings.Save(out _);
                LastRunAt = DateTime.Now;

                try
                {
                    StatusChanged?.Invoke(null, EventArgs.Empty);
                }
                catch
                {
                    // مستمع الشاشة لو فشل مش مشكلة العامل.
                }
            }
        }

        private static void VerifyLastBackup(clsBackupSettings settings)
        {
            try
            {
                string? file = settings.LastBackupFile;

                if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
                {
                    settings.LastVerifyDate = DateTime.Now;
                    settings.LastVerifyOk = false;
                    settings.LastVerifyMessage = "ملف آخر نسخة غير موجود على الجهاز.";

                    return;
                }

                var verify = _business.VerifyBackup(file);

                settings.LastVerifyDate = DateTime.Now;
                settings.LastVerifyOk = verify != null && verify.Success;
                settings.LastVerifyMessage = verify?.Message;
            }
            catch (Exception ex)
            {
                settings.LastVerifyDate = DateTime.Now;
                settings.LastVerifyOk = false;
                settings.LastVerifyMessage = ex.Message;

                clsLogger.Error(ex, "clsBackupScheduler.VerifyLastBackup");
            }
        }
    }
}
