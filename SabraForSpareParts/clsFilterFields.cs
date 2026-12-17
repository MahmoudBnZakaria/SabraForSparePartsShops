using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// ضبط أحجام حقول صف الفلاتر بعد بنائه: كل كومبو/خانة/زرار بياخد عرض ثابت
    /// وحد أدنى وأقصى، وممنوع Dock = Fill — لأن النسب كانت بتشرشح الكومبو لحد
    /// ما يبقى ١٥ بكسل والنص جواه يتقطع.
    /// </summary>
    internal static class clsFilterFields
    {
        public const int FieldWidth = 170;
        public const int FieldHeight = 34;
        public const int SearchWidth = 260;

        public static void Enforce(Control panel)
        {
            if (panel == null || panel.IsDisposed)
                return;

            foreach (Control control in All(panel))
            {
                if (control is Label)
                    continue;

                bool isSearch = IsSearch(control);

                int width = isSearch ? SearchWidth : FieldWidth;

                control.Dock = DockStyle.None;

                control.MinimumSize = new Size(width, FieldHeight);
                control.MaximumSize = new Size(width * 2, FieldHeight);

                if (control.Width < width)
                    control.Width = width;

                if (control.Height < FieldHeight)
                    control.Height = FieldHeight;

                control.Anchor = isSearch
                    ? AnchorStyles.Top | AnchorStyles.Bottom
                    : AnchorStyles.Top | AnchorStyles.Bottom;
            }
        }

        private static bool IsSearch(Control control)
        {
            Control current = control;

            for (int depth = 0; current != null && depth < 3; depth++)
            {
                string name = current.Name ?? string.Empty;

                if (name.IndexOf("search", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("stxbx", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        private static IEnumerable<Control> All(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;

                foreach (Control nested in All(child))
                    yield return nested;
            }
        }
    }
}
