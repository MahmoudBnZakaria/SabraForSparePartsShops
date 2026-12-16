using System.Text.Json;

namespace SabraForSpareParts
{
    /// <summary>
    /// بيانات المتجر المشتركة: اسم المحل والعنوان والتليفون والسجل التجاري.
    ///
    /// قبل كده كانت محفوظة في ملف JSON وتتقري في شاشة الإعدادات بس، ومحدش بيستخدمها،
    /// فكانت كل التقارير المطبوعة بتطلع بترويسة مكتوب فيها "اسم الشركة" حرفياً.
    /// دلوقتي الطباعة والتصدير بيقروا من هنا.
    ///
    /// الملف: %LOCALAPPDATA%\SabraForSpareParts\store-settings.json
    /// </summary>
    public class clsStoreSettings
    {
        public string StoreName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string MainEmail { get; set; } = string.Empty;
        public string CommercialRegistrationNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>عدد الأيام اللي بعدها القطعة تعتبر راكدة.</summary>
        public int NumberOfDaysForDeadStock { get; set; } = 90;

        public static string SettingsPath { get; } = Path.Combine(
            Sabra.DataLayer.clsConnectionManager.LocalAppDataFolder,
            "store-settings.json");

        private static clsStoreSettings? _current;

        /// <summary>الإعدادات الحالية (بتتقري من الملف أول مرة، وبعدها من الكاش).</summary>
        public static clsStoreSettings Current
        {
            get
            {
                _current ??= Load();
                return _current;
            }
        }

        /// <summary>حالة قراءة ملف الإعدادات.</summary>
        public enum LoadState
        {
            /// <summary>الملف موجود ومقروء.</summary>
            Ok,

            /// <summary>مفيش ملف — أول تشغيل، الافتراضيات مقبولة.</summary>
            Missing,

            /// <summary>الملف موجود بس مش مقروء أو بايظ — الافتراضيات هنا مضللة.</summary>
            Invalid
        }

        /// <summary>
        /// بيقرا الإعدادات ومعاها حالة القراءة. قبل كده كان الملف التالف بيرجع كائن فاضي
        /// بنفس شكل أول تشغيل، فالشاشة كانت بتملا الحقول بقيم افتراضية وتخبّي إن
        /// اسم المحل وبيانات الطباعة ضاعوا.
        /// </summary>
        public static clsStoreSettings Load(out LoadState state)
        {
            state = LoadState.Missing;

            if (!File.Exists(SettingsPath))
                return new clsStoreSettings();

            try
            {
                var json = File.ReadAllText(SettingsPath);

                var loaded = JsonSerializer.Deserialize<clsStoreSettings>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (loaded == null)
                {
                    state = LoadState.Invalid;
                    return new clsStoreSettings();
                }

                state = LoadState.Ok;
                return loaded;
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "clsStoreSettings.Load");

                // بنجرب نسخة الاسترجاع قبل ما نعلن إن الملف بايظ.
                try
                {
                    var backupPath = SettingsPath + ".bak";

                    if (File.Exists(backupPath))
                    {
                        var json = File.ReadAllText(backupPath);

                        var loaded = JsonSerializer.Deserialize<clsStoreSettings>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (loaded != null)
                        {
                            state = LoadState.Ok;
                            return loaded;
                        }
                    }
                }
                catch (Exception backupEx)
                {
                    Sabra.DataLayer.clsLogger.Error(backupEx, "clsStoreSettings.Load(backup)");
                }

                state = LoadState.Invalid;
                return new clsStoreSettings();
            }
        }

        /// <summary>قراءة مختصرة من غير حالة (للطباعة والتقارير).</summary>
        public static clsStoreSettings Load() => Load(out _);

        /// <summary>بيحفظ الإعدادات. بيرجع false مع رسالة لو الحفظ فشل.</summary>
        public bool Save(out string? error)
        {
            error = null;
            string? temporaryPath = null;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);

                // اسم مؤقت فريد: نسختين بيحفظوا في نفس اللحظة ما بيدوسوش على بعض.
                temporaryPath = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";

                File.WriteAllText(temporaryPath,
                    JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));

                if (File.Exists(SettingsPath))
                {
                    // استبدال ذري في خطوة واحدة، مع الاحتفاظ بنسخة استرجاع.
                    // القديم ما بيتمسحش قبل ما البديل يتكتب بالكامل، فمفيش لحظة
                    // يبقى فيها البرنامج من غير إعداداته.
                    File.Replace(temporaryPath, SettingsPath, SettingsPath + ".bak", true);
                }
                else
                {
                    File.Move(temporaryPath, SettingsPath);
                }

                temporaryPath = null;

                _current = this;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Sabra.DataLayer.clsLogger.Error(ex, "clsStoreSettings.Save");
                return false;
            }
            finally
            {
                if (temporaryPath != null)
                {
                    try
                    {
                        if (File.Exists(temporaryPath))
                            File.Delete(temporaryPath);
                    }
                    catch
                    {
                        // ملف مؤقت فاضل مش مشكلة تستاهل توقف الحفظ.
                    }
                }
            }
        }

        /// <summary>سطر بيانات المتجر اللي بيتطبع تحت الاسم في ترويسة أي تقرير.</summary>
        public string ContactLine()
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Address)) parts.Add(Address.Trim());
            if (!string.IsNullOrWhiteSpace(PhoneNumber)) parts.Add("ت: " + PhoneNumber.Trim());
            if (!string.IsNullOrWhiteSpace(CommercialRegistrationNumber))
                parts.Add("س.ت: " + CommercialRegistrationNumber.Trim());
            if (!string.IsNullOrWhiteSpace(MainEmail)) parts.Add(MainEmail.Trim());

            return string.Join("  |  ", parts);
        }

        /// <summary>الاسم اللي بيتطبع في الترويسة — لو مش متسجل بنستخدم اسم البرنامج بدل نص ثابت مضلل.</summary>
        public string DisplayName =>
            string.IsNullOrWhiteSpace(StoreName) ? "برنامج صبرة لقطع غيار السيارات" : StoreName.Trim();
    }
}
