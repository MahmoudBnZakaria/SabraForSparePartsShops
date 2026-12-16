using Sabra.DataLayer;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;

namespace SabraForSpareParts
{
    /// <summary>
    /// خط Cairo بيجي مع البرنامج نفسه (مجلد Fonts جانب الملف التنفيذي)،
    /// فمش معتمدين على إنه متسطب على ويندوز.
    ///
    /// بنحمّله للعملية الحالية بـAddFontResourceEx مع FR_PRIVATE، وده معناه:
    /// - كل new Font("Cairo", ...) في الشاشات بيلاقيه.
    /// - من غير صلاحيات أدمن.
    /// - مش بنغيّر حاجة على جهاز العميل (الخط مش بيتسطب في ويندوز).
    /// </summary>
    internal static class clsAppFonts
    {
        public const string FamilyName = "Cairo";

        /// <summary>عائلة Cairo SemiBold اسمها في الملف "Cairo SemiBold" مش "Cairo".</summary>
        public const string SemiBoldFamilyName = "Cairo SemiBold";

        private const int FR_PRIVATE = 0x10;

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int AddFontResourceEx(string lpszFilename, int fl, IntPtr pdv);

        private static bool _attempted;
        private static int _loadedCount;

        public static int LoadedCount => _loadedCount;

        /// <summary>
        /// بتحمّل كل ملفات الخطوط اللي في مجلد Fonts. آمنة تتنادى أكتر من مرة.
        /// لازم تتنادى قبل إنشاء أي فورم.
        /// </summary>
        public static void EnsureLoaded()
        {
            if (_attempted)
                return;

            _attempted = true;

            try
            {
                string folder = Path.Combine(AppContext.BaseDirectory, "Fonts");

                if (!Directory.Exists(folder))
                {
                    clsLogger.Warning($"مجلد الخطوط مش موجود: {folder}", "fonts");
                    return;
                }

                foreach (string file in Directory.GetFiles(folder, "*.ttf"))
                {
                    // AddFontResourceEx بترجع عدد الملفات اللي اتحملت (0 = فشل)
                    if (AddFontResourceEx(file, FR_PRIVATE, IntPtr.Zero) > 0)
                        _loadedCount++;
                    else
                        clsLogger.Warning($"تعذر تحميل الخط: {Path.GetFileName(file)}", "fonts");
                }

                clsLogger.Info($"خطوط البرنامج اتحملت: {_loadedCount} ملف من {folder}", "fonts");
            }
            catch (Exception ex)
            {
                clsLogger.Warning("خطأ أثناء تحميل خطوط البرنامج: " + ex.Message, "fonts");
            }
        }

        /// <summary>هل العائلة متاحة للرسم دلوقتي (سواء من مجلد البرنامج أو متسطبة)؟</summary>
        public static bool IsAvailable(string family)
        {
            try
            {
                using var probe = new FontFamily(family);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>هل الخط متسطب في ويندوز نفسه؟ (مش ضروري، بس مفيد في اللوج)</summary>
        public static bool IsInstalled(string family)
        {
            try
            {
                using var installed = new InstalledFontCollection();

                foreach (FontFamily candidate in installed.Families)
                {
                    if (string.Equals(candidate.Name, family, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch
            {
                // تجاهل: الفحص ده معلوماتي بس
            }

            return false;
        }
    }
}
