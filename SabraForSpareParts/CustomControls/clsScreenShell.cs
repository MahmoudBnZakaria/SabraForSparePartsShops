using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// تطبيق هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول) على أي شاشة
    /// كانت مبنية بإحداثيات مطلقة في المصمم.
    ///
    /// الفكرة: الشاشات القديمة كلها نفس الشكل — بانل علوي فيه العنوان والأزرار،
    /// بانلات كروت فيها أرقام، بانل فلاتر فيه حقول، وجدول. الدالة دي بتتعرف
    /// على الأربعة دول من الشجرة، وبتشيل القديم من العرض (مع الحفاظ عليه حي
    /// عشان الأزرار والنصوص تشتغل زي ما هي)، وبتعيد بناء الشاشة على clsScreenRows.
    ///
    /// الأزرار القديمة بتتنادى بـPerformClick، وأرقام الكروت بتتنسخ من نفس
    /// الليبلات القديمة بأحداث TextChanged — يعني مفيش منطق مكرر ولا احتمال
    /// إن الرقم في الكارت يختلف عن الرقم اللي في الكود.
    /// </summary>
    internal sealed class clsScreenShell
    {
        /// <summary>حاوية الصفوف اللي اتبنت.</summary>
        public TableLayoutPanel Root { get; private set; }

        /// <summary>
        /// حاوية شريط الفلاتر المفعّلة — الشاشة بتحط الشريط فيها من
        /// AttachActiveFilters، والصف بيتطبق لوحده لما الشريط يبقى فاضي.
        /// </summary>
        public TableLayoutPanel ChipsHost { get; private set; }

        /// <summary>اسم حاوية الصفوف — بيمنع البناء مرتين.</summary>
        public const string RootName = "sabraShellRoot";

        /// <summary>
        /// بانلات تخزين الكنترولات القديمة. مش متضافة لأي شاشة، فمالهاش أي
        /// تأثير على التخطيط، وبس بتمنع الكنترولات من إنها تتمسح وتفضل حية.
        /// </summary>
        private static readonly List<Panel> _parkingLots = new List<Panel>();

        private static Panel Park(Control control)
        {
            if (control == null)
                return null;

            var lot = new Panel { Size = new Size(1, 1) };

            _parkingLots.Add(lot);

            lot.Controls.Add(control);

            return lot;
        }

        /// <summary>
        /// بيبني هيكل الشاشة. بيرجع false لو الشاشة مش من النوع اللي بيتحول
        /// (مفيش جدول، أو اتبنت قبل كده).
        /// </summary>
        public static clsScreenShell Build(Control screen, DataGridView grid, string title = null, string subtitle = null)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                clsLogger_Info("بدء بناء هيكل «" + screen?.Name + "»", "clsScreenShell");

                clsScreenShell result = BuildCore(screen, grid, title, subtitle);

                clsLogger_Info(
                    "انتهى بناء هيكل «" + screen?.Name + "» في " + watch.ElapsedMilliseconds + " مللي — " +
                    (result == null ? "بدون تغيير" : "تم"),
                    "clsScreenShell");

                return result;
            }
            catch (Exception ex)
            {
                // الشاشة بترجع لهيكلها القديم بدل ما تفتح ناقصة.
                Sabra.DataLayer.clsLogger.Warning(
                    "تعذر بناء هيكل الشاشة «" + screen?.Name + "» بعد " +
                    watch.ElapsedMilliseconds + " مللي: " + ex.Message,
                    "clsScreenShell");

                return null;
            }
        }

        /// <summary>سطر لوج بسيط — بيتكتب في نفس ملف اللوج بتاع البرنامج.</summary>
        private static void clsLogger_Info(string message, string tag)
        {
            try
            {
                Sabra.DataLayer.clsLogger.Info(message, tag);
            }
            catch
            {
            }
        }

        private static clsScreenShell BuildCore(Control screen, DataGridView grid, string title, string subtitle)
        {
            if (screen == null || grid == null || grid.IsDisposed)
                return null;

            if (screen.Controls.Count == 1 && screen.Controls[0].Name == RootName)
                return null;

            List<Control> top = screen.Controls.Cast<Control>().ToList();

            if (top.Count < 2)
                return null;

            // ١) بانل الفلاتر: أي حاوية فيها حقلين على الأقل.
            Control filterPanel = top
                .Where(c => c != grid && !Contains(c, grid))
                .FirstOrDefault(c => Fields(c).Count() >= 1);

            // ٢) بانلات الكروت: بانلات فيها ليبلين على الأقل ومفيش حقول.
            //    الشاشات القديمة بتحط الكروت في بانلات، وبعضها بيحطها جوه جدول.
            List<Control> statPanels = Descendants(screen)
                .OfType<SabraPanel>()
                .Where(c => c != filterPanel && !Contains(c, grid))
                .Where(c => Find(c, "slblTitleOfTopPanel") == null)
                .Where(c => Fields(c).Count() == 0 && Labels(c).Count() >= 2)
                .Where(c => !Descendants(screen).OfType<SabraPanel>().Any(other => other != c && Contains(other, c)))
                .Cast<Control>()
                .ToList();

            // عنوان الشاشة: ليبل العنوان القديم (سواء كان جوه بانل أو على الشاشة
            // مباشرة — معظم الشاشات بتحط العنوان والأزرار كأبناء مباشرين).
            Label oldTitle = Find(screen, "slblTitleOfTopPanel") as Label;

            string headerTitle = FirstNonEmpty(
                oldTitle?.Text,
                title,
                screen.Name);

            if (string.IsNullOrWhiteSpace(headerTitle))
                headerTitle = "الشاشة";

            // ٣) أزرار الهيدر: كل زرار ظاهر بره صف الفلاتر وبره الكروت والجدول.
            var actions = new List<clsScreenHeaderAction>();

            foreach (Button button in Buttons(screen))
            {
                if (filterPanel != null && Contains(filterPanel, button))
                    continue;

                if (statPanels.Any(panel => Contains(panel, button)))
                    continue;

                if (Contains(grid, button))
                    continue;

                string text = (button.Text ?? string.Empty).Trim();

                if (text.Length == 0)
                    continue;

                // البحث والمسح مكانهم صف الفلاتر جنب الحقول، مش الهيدر.
                if (IsFilterButton(button))
                    continue;

                string key = (button.Name ?? string.Empty) + " " + text;

                clsScreenHeaderAction action = Classify(key, text, button);

                if (action != null)
                    actions.Add(action);
            }

            clsScreenHeader header = clsScreenHeader.Build(
                headerTitle,
                subtitle ?? ("آخر تحديث " + DateTime.Now.ToString("HH:mm")),
                actions.ToArray());

            // ٥) الكروت الجديدة مربوطة بليبلاتها القديمة.
            var cards = new List<Control>();

            foreach (Control panel in statPanels)
            {
                clsStatCardView card = BuildCard(panel);

                if (card != null)
                    cards.Add(card);
            }

            // ٦) صف الفلاتر: البانل القديم نفسه لو موجود، وإلا بانل جديد
            //    بيتجمع فيه الحقول اللي كانت مرمية على الشاشة.
            Control filters = filterPanel;

            // حقول مرمية على الشاشة بره أي بانل (زي تواريخ وحالة في الخزنة)
            // بتتنقل لصف الفلاتر، وإلا كانت هتتشال من العرض خالص.
            List<Control> looseFields = Descendants(screen)
                .Where(c => c != grid && !Contains(c, grid))
                .Where(c => filterPanel == null || !Contains(filterPanel, c))
                .Where(c => !statPanels.Any(panel => Contains(panel, c)))
                .Where(c => c is ComboBox || c is DateTimePicker || c is TextBoxBase ||
                            (c is Button b && IsFilterButton(b)))
                .ToList();

            if (filters == null && looseFields.Count >= 1)
            {
                filters = new SabraPanel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    RightToLeft = RightToLeft.Yes,
                    BackColor = clsTheme.Surface,
                    BorderColor = clsTheme.BorderGray,
                    BorderRadius = 15,
                    BorderSize = 1
                };
            }

            if (filters != null)
            {
                foreach (Control field in looseFields)
                {
                    if (field.Parent != null)
                        field.Parent.Controls.Remove(field);

                    filters.Controls.Add(field);
                }
            }

            if (filters != null)
            {
                filters.Dock = DockStyle.Fill;
                filters.Margin = new Padding(0);

                TextBoxBase search = Fields(filters).OfType<TextBoxBase>().FirstOrDefault();

                clsFilterRow.Build(
                    filters,
                    searchPlaceholder: search == null ? null : "ابحث...");
            }

            // ٧) القديم كله بيتشال من العرض (وبيفضل حي للـPerformClick والنصوص).
            // صف الفلاتر لازم يبقى ابن مباشر للشاشة قبل ما نشيل القديم،
            // وإلا بيتشال مع الحاوية اللي كان جواها.
            if (filters != null && filters.Parent != screen)
            {
                filters.Parent?.Controls.Remove(filters);
                screen.Controls.Add(filters);
            }

            foreach (Control legacy in screen.Controls.Cast<Control>().ToList())
            {
                if (legacy == grid || legacy == filters)
                    continue;

                Park(legacy);
            }

            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0);

            // ٨) حاوية شريط الفلاتر المفعّلة (الشاشة بتحط الشريط فيها).
            var chipsHost = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                ColumnCount = 1,
                RowCount = 1,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            chipsHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chipsHost.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ٩) الصفوف.
            clsScreenRows rows = clsScreenRows.Build(screen)
                .AddRow(header.Control, 0, clsScreenHeader.Height, clsScreenHeader.Height);

            if (cards.Count > 0)
                rows = rows.Cards(clsStatCards.Build(cards.ToArray()).Control);

            if (filters != null)
                rows = rows.Filters(filters);

            rows = rows.Chips(chipsHost).Grid(grid);

            TableLayoutPanel root = rows.Apply();

            root.Name = RootName;

            // أي كنترول لسه ابن مباشر للشاشة بعد التركيب (شاشة بتحط بانل تاني
            // في حدث Load مثلًا) بيتشال من العرض، وإلا يقع فوق الجدول.
            foreach (Control leftover in screen.Controls.Cast<Control>().ToList())
            {
                if (leftover != root)
                    Park(leftover);
            }

            // السطر الفرعي بيتبع اسم العميل/المورد لو موجود — الشاشات دي بتكتب
            // الاسم في ليبل جوه كارت، وده مكانه الطبيعي تحت عنوان الشاشة.
            Label nameLabel = (Find(screen, "lblCustomerName") ?? Find(screen, "lblSupplierName")) as Label;

            if (nameLabel != null)
            {
                header.SetSubtitle(nameLabel.Text);

                nameLabel.TextChanged += (_, _) =>
                {
                    if (!header.Control.IsDisposed)
                        header.SetSubtitle(nameLabel.Text);
                };
            }

            return new clsScreenShell { Root = root, ChipsHost = chipsHost };
        }

        /// <summary>بيصنّف الزرار القديم كإجراء في الهيدر.</summary>
        private static clsScreenHeaderAction Classify(string key, string text, Button button)
        {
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

            string lower = key.ToLowerInvariant();

            if (lower.Contains("export") || lower.Contains("تصدير"))
                return clsScreenHeaderAction.Success(text, click);

            if (lower.Contains("print") || lower.Contains("طباعة"))
                return clsScreenHeaderAction.Neutral(text, click);

            if (lower.Contains("add") || lower.Contains("new") || lower.Contains("إضافة") ||
                lower.Contains("جديد") || lower.Contains("deposit") || lower.Contains("withdraw") ||
                lower.Contains("save") || lower.Contains("search") || lower.Contains("بحث") ||
                lower.Contains("إيداع") || lower.Contains("سحب"))
            {
                return clsScreenHeaderAction.Primary(text, click);
            }

            return null;
        }

        /// <summary>كارت جديد مربوط بليبلات البانل القديم.</summary>
        /// <summary>
        /// بيبني صف كروت من بانلات الإحصائيات اللي في الشاشة (بانل فيه ليبلين
        /// أو أكتر ومفيش حقول)، بيربط كل كارت بليبل الرقم بتاعه، وبيشيل
        /// البانلات القديمة من العرض. بيرجع null لو مفيش بانلات كروت.
        /// </summary>
        public static Control BuildCards(Control screen)
        {
            if (screen == null)
                return null;

            List<Control> panels = Descendants(screen)
                .OfType<SabraPanel>()
                .Where(c => Find(c, "slblTitleOfTopPanel") == null)
                .Where(c => Fields(c).Count == 0 && Labels(c).Count() >= 2)
                .Where(c => !Descendants(screen).OfType<SabraPanel>().Any(other => other != c && Contains(other, c)))
                .Cast<Control>()
                .ToList();

            var cards = new List<Control>();

            foreach (Control panel in panels)
            {
                clsStatCardView card = BuildCard(panel);

                if (card != null)
                    cards.Add(card);
            }

            if (cards.Count == 0)
                return null;

            foreach (Control panel in panels)
                Park(panel);

            return clsStatCards.Build(cards.ToArray()).Control;
        }

        /// <summary>
        /// بيشيل من الشاشة كل كنترول لسه معلّق عليها غير الجذر — وإلا القديم
        /// (عناوين وأزرار وبانلات) يفضل طايف فوق الهيكل الجديد.
        /// </summary>
        public static void ParkAll(Control screen, Control keep)
        {
            if (screen == null)
                return;

            foreach (Control leftover in screen.Controls.Cast<Control>().ToList())
            {
                if (leftover == keep)
                    continue;

                Park(leftover);
            }
        }

        /// <summary>
        /// بيلم أي حقول/أزرار فلترة لسه معلّقة على الشاشة (زي اللي بتتعمل في
        /// الكود بعد الهيكل: بحث، كومبو حالة، زرار تحديث) ويحطها في صف فلاتر.
        /// بيرجع null لو مفيش حاجة تستاهل.
        /// </summary>
        public static Control BuildFilters(Control screen, params Control[] exclude)
        {
            if (screen == null)
                return null;

            var skip = new HashSet<Control>(exclude.Where(c => c != null));

            List<Control> fields = screen.Controls
                .Cast<Control>()
                .Where(c => !skip.Contains(c))
                .Where(c => c is ComboBox || c is TextBoxBase ||
                            (c is Button b && (IsFilterButton(b) || (b.Name ?? string.Empty)
                                .IndexOf("refresh", StringComparison.OrdinalIgnoreCase) >= 0)))
                .ToList();

            if (fields.Count == 0)
                return null;

            var panel = new SabraPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RightToLeft = RightToLeft.Yes,
                BackColor = clsTheme.Surface,
                ForeColor = clsTheme.TextStrong,
                BorderColor = clsTheme.BorderGray,
                BorderRadius = 15,
                BorderSize = 1
            };

            foreach (Control field in fields)
            {
                field.Parent?.Controls.Remove(field);
                panel.Controls.Add(field);
            }

            clsFilterRow.Build(panel);

            return panel;
        }

        /// <summary>
        /// هيدر من الشاشة نفسها: العنوان من ليبل العنوان، والأزرار من كل زرار
        /// ظاهر على الشاشة (سواء كان ابن مباشر أو جوه بانل الهيدر القديم) —
        /// الشاشات دي بتحط أزرارها على الشاشة مباشرة مش جوه بانل.
        /// </summary>
        public static Control HeaderFromScreen(Control screen, string fallbackTitle = null)
        {
            if (screen == null)
                return null;

            Label title = Find(screen, "slblTitleOfTopPanel") as Label;

            string headerTitle = title != null && !string.IsNullOrWhiteSpace(title.Text)
                ? title.Text
                : (fallbackTitle ?? screen.Name);

            var buttons = new List<Button>();

            foreach (Control child in screen.Controls)
            {
                if (child is Button top)
                    buttons.Add(top);

                buttons.AddRange(Descendants(child).OfType<Button>());
            }

            var actions = new List<clsScreenHeaderAction>();

            foreach (Button button in buttons.Where(b => b.Visible).Distinct())
            {
                if (IsFilterButton(button))
                    continue;

                string text = (button.Text ?? string.Empty).Trim();

                if (text.Length == 0)
                    continue;

                Button captured = button;

                Action click = () =>
                {
                    try
                    {
                        captured.PerformClick();
                    }
                    catch
                    {
                    }
                };

                string key = ((button.Name ?? string.Empty) + " " + text).ToLowerInvariant();

                if (key.Contains("export") || key.Contains("تصدير"))
                    actions.Add(clsScreenHeaderAction.Success(text, click));
                else if (key.Contains("print") || key.Contains("طباعة") || key.Contains("cancel") || key.Contains("إلغاء"))
                    actions.Add(clsScreenHeaderAction.Neutral(text, click));
                else
                    actions.Add(clsScreenHeaderAction.Primary(text, click));
            }

            clsScreenHeader header = clsScreenHeader.Build(
                headerTitle,
                "آخر تحديث " + DateTime.Now.ToString("HH:mm"),
                actions.ToArray());

            header.Control.Dock = DockStyle.Fill;
            header.Control.Margin = new Padding(0);

            return header.Control;
        }

        /// <summary>كارت بعنوان فوقه ومحتواه تحته (رسوم/قوايم).</summary>
        public static Control Card(string title, Control content)
        {
            var panel = new SabraPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(12, 8, 12, 8),
                BackColor = clsTheme.Surface,
                BorderColor = clsTheme.BorderGray,
                BorderRadius = 15,
                BorderSize = 1,
                ForeColor = clsTheme.TextStrong,
                RightToLeft = RightToLeft.Yes
            };

            // المحتوى بيتضاف الأول (بياخد الباقي)، والعنوان بعده (بيرص فوق).
            if (content != null)
            {
                content.Dock = DockStyle.Fill;
                content.Margin = new Padding(0);
                content.AutoSize = false;

                panel.Controls.Add(content);
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                var label = new Label
                {
                    Text = title,
                    Dock = DockStyle.Top,
                    Height = 28,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = clsTheme.Font(10F, FontStyle.Bold),
                    ForeColor = clsTheme.TextBody,
                    BackColor = Color.Transparent,
                    Margin = new Padding(0),
                    RightToLeft = RightToLeft.Yes
                };

                panel.Controls.Add(label);
                label.BringToFront();
            }

            return panel;
        }

        private static clsStatCardView BuildCard(Control panel)
        {
            List<Label> labels = Labels(panel).ToList();

            if (labels.Count == 0)
                return null;

            // الرقم = الليبل بأكبر خط، والتسمية = الليبل الأصغر.
            Label value = labels.OrderByDescending(l => l.Font.SizeInPoints).First();

            Label caption = labels
                .Where(l => l != value)
                .OrderByDescending(l => (l.Text ?? string.Empty).Length)
                .FirstOrDefault();

            string title = caption == null
                ? CleanName(panel.Name)
                : (caption.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(title))
                title = CleanName(panel.Name);

            var card = new clsStatCardView { CardHeight = 112 };

            card.SetData(title, value.Text, null, null, null, true, "\u25A3", clsTheme.Primary);

            // الرقم بيتحدّث مع الليبل القديم — نفس المصدر، فمفيش اختلاف.
            Label source = value;

            source.TextChanged += (_, _) =>
            {
                if (!card.IsDisposed)
                    card.SetData(title, source.Text, null, null, null, true, "\u25A3", clsTheme.Primary);
            };

            return card;
        }

        private static string CleanName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "قيمة";

            return name
                .Replace("pnl", string.Empty)
                .Replace("sabraPanel", string.Empty)
                .Trim();
        }

        /// <summary>زرار بحث أو مسح فلاتر — مكانه صف الفلاتر.</summary>
        private static bool IsFilterButton(Button button)
        {
            if (button == null)
                return false;

            string key = ((button.Name ?? string.Empty) + " " + (button.Text ?? string.Empty))
                .ToLowerInvariant();

            return key.Contains("search") || key.Contains("بحث") ||
                   key.Contains("clear") || key.Contains("rest") ||
                   key.Contains("مسح") || key.Contains("تصفير");
        }

        private static string FirstNonEmpty(params string[] values)
            => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

        private static bool Contains(Control parent, Control child)
        {
            if (parent == null || child == null)
                return false;

            for (Control c = child.Parent; c != null; c = c.Parent)
            {
                if (c == parent)
                    return true;
            }

            return false;
        }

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

        /// <summary>حقول الفلترة جوه بانل (بما فيها اللي جوه حاويات).</summary>
        private static List<Control> Fields(Control panel)
            => Descendants(panel)
                .Where(c => c is ComboBox || c is DateTimePicker || c is TextBoxBase ||
                            (c is Button b && IsFilterButton(b)))
                .ToList();

        private static IEnumerable<Label> Labels(Control panel)
            => Descendants(panel).OfType<Label>().Where(l => !string.IsNullOrWhiteSpace(l.Text));

        private static IEnumerable<Button> Buttons(Control panel)
            => Descendants(panel).OfType<Button>().Where(b => b.Visible);
    }
}
