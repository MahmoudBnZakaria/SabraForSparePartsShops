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

        /// <summary>بيقرا الإعدادات من الملف. لو الملف مش موجود أو بايظ بيرجع قيم فاضية مش استثناء.</summary>
        public static clsStoreSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsPath))
                    return new clsStoreSettings();

                var json = File.ReadAllText(SettingsPath);

                var loaded = JsonSerializer.Deserialize<clsStoreSettings>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return loaded ?? new clsStoreSettings();
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "clsStoreSettings.Load");
                return new clsStoreSettings();
            }
        }

        /// <summary>بيحفظ الإعدادات. بيرجع false مع رسالة لو الحفظ فشل.</summary>
        public bool Save(out string? error)
        {
            error = null;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);

                var temporaryPath = SettingsPath + ".tmp";

                File.WriteAllText(temporaryPath,
                    JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));

                if (File.Exists(SettingsPath))
                    File.Delete(SettingsPath);

                File.Move(temporaryPath, SettingsPath);

                _current = this;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Sabra.DataLayer.clsLogger.Error(ex, "clsStoreSettings.Save");
                return false;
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
