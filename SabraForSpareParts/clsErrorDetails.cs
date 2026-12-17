using System;
using System.Text;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// بيبني نص تفاصيل أي خطأ بشكل واحد في البرنامج كله، عشان المستخدم
    /// يقدر ينسخه ويبعته بدل ما يوصف الرسالة بكلامه.
    ///
    /// النص فيه: الوقت، الشاشة اللي حصل فيها، إصدار البرنامج، المستخدم،
    /// مسار اللوج، نوع الاستثناء، رسالته، والـstack trace (والأخطاء الداخلية).
    /// </summary>
    internal static class clsErrorDetails
    {
        /// <summary>أقصى عدد أخطاء داخلية بنطبعها — منعاً لنص ضخم بلا فايدة.</summary>
        private const int MaxInnerErrors = 5;

        public static string Build(Exception error, string context = null)
        {
            var text = new StringBuilder();

            text.AppendLine("التاريخ: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            text.AppendLine("المكان: " + (string.IsNullOrWhiteSpace(context) ? "غير محدد" : context.Trim()));
            text.AppendLine("إصدار البرنامج: " + Application.ProductVersion);
            text.AppendLine("المستخدم: " + CurrentUser());
            text.AppendLine("ملف اللوج: " + LogPath());
            text.AppendLine();

            if (error == null)
            {
                text.AppendLine("مفيش تفاصيل استثناء متاحة.");
                return text.ToString().TrimEnd();
            }

            Exception current = error;
            int depth = 0;

            while (current != null && depth < MaxInnerErrors)
            {
                if (depth == 0)
                {
                    text.AppendLine("نوع الخطأ: " + current.GetType().FullName);
                }
                else
                {
                    text.AppendLine("خطأ داخلي " + depth + ": " + current.GetType().FullName);
                }

                text.AppendLine("الرسالة: " + current.Message);
                text.AppendLine("التتبّع:");

                string stack = current.StackTrace;

                text.AppendLine(string.IsNullOrWhiteSpace(stack) ? "(مفيش تتبّع متاح)" : stack.Trim());
                text.AppendLine();

                current = current.InnerException;
                depth++;
            }

            return text.ToString().TrimEnd();
        }

        /// <summary>بينسخ النص للـclipboard وبيرجّع false لو النسخ فشل (clipboard مقفول).</summary>
        public static bool Copy(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            try
            {
                Clipboard.SetText(text);

                return true;
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning("تعذر نسخ تفاصيل الخطأ: " + ex.Message, "clsErrorDetails.Copy");

                return false;
            }
        }

        public static string LogPath()
        {
            try
            {
                return Sabra.DataLayer.clsLogger.CurrentLogFile;
            }
            catch
            {
                return "غير متاح";
            }
        }

        private static string CurrentUser()
        {
            try
            {
                return Sabra.DataLayer.clsAppSessionLite.IsLoggedIn
                    ? Sabra.DataLayer.clsAppSessionLite.Username
                    : "غير معروف";
            }
            catch
            {
                return "غير معروف";
            }
        }
    }
}
