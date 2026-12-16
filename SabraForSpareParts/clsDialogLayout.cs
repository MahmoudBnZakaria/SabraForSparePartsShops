using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// ضبط نوافذ الحوار: النوافذ كانت بمقاس ثابت (FixedDialog) وبارتفاع محسوب مرة واحدة،
    /// فالنص الطويل بيتقص أو يطلع بره الشاشة على شاشة صغيرة أو تكبير 150%.
    ///
    /// القاعدة هنا: تقدر تتكبر (Sizable)، ليها حد أدنى بحجمها الحالي، ومقاسها الأولي
    /// محدود بمساحة الشاشة المتاحة.
    /// </summary>
    public static class clsDialogLayout
    {
        public static void MakeResizable(Form form)
        {
            if (form == null)
                return;

            var workingArea = Screen.FromControl(form).WorkingArea;

            int width = Math.Min(form.Width <= 0 ? 600 : form.Width, workingArea.Width - 40);
            int height = Math.Min(form.Height <= 0 ? 400 : form.Height, workingArea.Height - 40);

            form.FormBorderStyle = FormBorderStyle.Sizable;

            form.MinimumSize = new Size(
                Math.Min(width, workingArea.Width - 40),
                Math.Min(height, workingArea.Height - 40));

            form.MaximumSize = new Size(workingArea.Width, workingArea.Height);
            form.Size = new Size(width, height);
        }
    }
}
