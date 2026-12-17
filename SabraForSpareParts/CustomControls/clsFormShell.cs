using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// هيكل شاشات النماذج (فاتورة جديدة، أمر شراء، إيصال استلام، إضافة قطعة):
    /// هيدر موحّد فوق، وجسم واحد بيسكرول تحته.
    ///
    /// النماذج مش زي الجداول: الحقول فيها مترتبة بمنطق (عميل / أصناف / إجمالي)،
    /// وإعادة ترتيبها صفوف آليًا بتكسر المنطق ده. فالتغيير هنا محدود:
    /// ١) الهيدر القديم بيتشال وبيتبني هيدر واحد موحّد بأزراره.
    /// ٢) باقي المحتوى بيتنقل لجسم واحد بيسكرول، بإحداثيات منسوخة لأصل جديد
    ///    (أصغر إحداثي في الشاشة = ٨)، فالترتيب الداخلي بيفضل زي ما هو بالحرف.
    /// ٣) الجسم بيملأ باقي الشاشة، فمفيش حقل بيخرج بره الشاشة — اللي مش داخل
    ///    بيتوصل بسكرول.
    /// </summary>
    internal static class clsFormShell
    {
        public const string RootName = "sabraFormRoot";

        private static readonly List<Panel> _parkingLots = new List<Panel>();

        public static bool Build(Control screen, string title = null, string subtitle = null)
        {
            if (screen == null || screen.IsDisposed)
                return false;

            if (screen.Controls.Count == 1 && screen.Controls[0].Name == RootName)
                return false;

            List<Control> children = screen.Controls.Cast<Control>().ToList();

            if (children.Count < 2)
                return false;

            // ١) عنوان الشاشة وأزرارها من القديم.
            Label oldTitle = Find(screen, "slblTitleOfTopPanel") as Label;

            string headerTitle = FirstNonEmpty(oldTitle?.Text, title, screen.Name);

            if (string.IsNullOrWhiteSpace(headerTitle))
                headerTitle = "الشاشة";

            var actions = new List<clsScreenHeaderAction>();

            foreach (Button button in Descendants(screen).OfType<Button>())
            {
                if (!button.Visible)
                    continue;

                string text = (button.Text ?? string.Empty).Trim();

                if (text.Length == 0)
                    continue;

                Action click = () =>
                {
                    try
                    {
                        button.PerformClick();
                    }
                    catch
                    {
                    }
                };

                string key = ((button.Name ?? string.Empty) + " " + text).ToLowerInvariant();

                if (key.Contains("export") || key.Contains("تصدير"))
                    actions.Add(clsScreenHeaderAction.Success(text, click));
                else if (key.Contains("print") || key.Contains("طباعة"))
                    actions.Add(clsScreenHeaderAction.Neutral(text, click));
                else if (key.Contains("cancel") || key.Contains("إلغاء") || key.Contains("رجوع"))
                    actions.Add(clsScreenHeaderAction.Neutral(text, click));
                else if (key.Contains("save") || key.Contains("حفظ") || key.Contains("add") ||
                         key.Contains("إضافة") || key.Contains("جديد") || key.Contains("new"))
                    actions.Add(clsScreenHeaderAction.Primary(text, click));
            }

            clsScreenHeader header = clsScreenHeader.Build(
                headerTitle,
                subtitle ?? ("آخر تحديث " + DateTime.Now.ToString("HH:mm")),
                actions.ToArray());

            // ٢) جسم واحد بيسكرول، والمحتوى بيتنقل له بإزاحة توحّد نقطة البداية.
            var body = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            int left = children.Min(c => c.Left);
            int top = children.Min(c => c.Top);
            int right = children.Max(c => c.Right);
            int bottom = children.Max(c => c.Bottom);

            foreach (Control child in children)
            {
                int x = child.Left - left + 8;
                int y = child.Top - top + 8;

                screen.Controls.Remove(child);
                body.Controls.Add(child);

                child.Location = new Point(x, y);
            }

            body.AutoScrollMinSize = new Size(
                Math.Max(0, right - left + 16),
                Math.Max(0, bottom - top + 16));

            // ٣) الصفوف: هيدر ثابت + جسم بياخد الباقي.
            TableLayoutPanel root = clsScreenRows.Build(screen)
                .AddRow(header.Control, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .Grid(body)
                .Apply();

            root.Name = RootName;

            return true;
        }

        /// <summary>
        /// بيبني هيدر موحّد من بانل الهيدر القديم (عنوان + أزرار) وبيشيل البانل
        /// القديم من الشجرة. الشاشات اللي عندها صفوف جاهزة بتحط الناتج في الصف الأول.
        /// </summary>
        public static Control HeaderControl(Control screen, Control oldHeader)
        {
            if (screen == null)
                return null;

            Label oldTitle = Find(screen, "slblTitleOfTopPanel") as Label;

            string headerTitle = FirstNonEmpty(oldTitle?.Text, screen.Name);

            if (string.IsNullOrWhiteSpace(headerTitle))
                headerTitle = "الشاشة";

            var actions = new List<clsScreenHeaderAction>();

            if (oldHeader != null)
            {
                foreach (Button button in Descendants(oldHeader).OfType<Button>())
                {
                    if (!button.Visible)
                        continue;

                    string text = (button.Text ?? string.Empty).Trim();

                    if (text.Length == 0)
                        continue;

                    Action click = () =>
                    {
                        try
                        {
                            button.PerformClick();
                        }
                        catch
                        {
                        }
                    };

                    string key = ((button.Name ?? string.Empty) + " " + text).ToLowerInvariant();

                    // «مسح النموذج» مكانه شريط الأزرار تحت، مش الهيدر.
                    if (key.Contains("clear") || key.Contains("مسح") || key.Contains("تفريغ"))
                        continue;

                    if (key.Contains("export") || key.Contains("تصدير"))
                        actions.Add(clsScreenHeaderAction.Success(text, click));
                    else if (key.Contains("print") || key.Contains("طباعة"))
                        actions.Add(clsScreenHeaderAction.Neutral(text, click));
                    else if (key.Contains("cancel") || key.Contains("إلغاء") || key.Contains("رجوع"))
                        actions.Add(clsScreenHeaderAction.Neutral(text, click));
                    else
                        actions.Add(clsScreenHeaderAction.Primary(text, click));
                }
            }

            clsScreenHeader header = clsScreenHeader.Build(
                headerTitle,
                "آخر تحديث " + DateTime.Now.ToString("HH:mm"),
                actions.ToArray());

            if (oldHeader != null)
            {
                var lot = new Panel { Size = new Size(1, 1) };

                _parkingLots.Add(lot);
                lot.Controls.Add(oldHeader);
            }

            header.Control.Dock = DockStyle.Fill;
            header.Control.Margin = new Padding(0);

            return header.Control;
        }

        private static string FirstNonEmpty(params string[] values)
            => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

        private static Control Find(Control parent, string name)
        {
            if (parent == null)
                return null;

            if (parent.Name == name)
                return parent;

            foreach (Control child in parent.Controls)
            {
                Control hit = Find(child, name);

                if (hit != null)
                    return hit;
            }

            return null;
        }

        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control deep in Descendants(child))
                    yield return deep;
            }
        }
    }
}
