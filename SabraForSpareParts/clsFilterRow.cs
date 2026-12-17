using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// صف الفلاتر اللي فوق الجدول: الحقول بتترص بإحداثيات محسوبة في الكود
    /// (من اليمين للشمال) جوه البانل مباشرة.
    ///
    /// ليه مش TableLayoutPanel؟ لأن أعمدة الجدول مشتركة بين السطور: عمود بياخد
    /// عرض أوسع حقل فيه، فسطر تاني كان بيمد عموده ويطلع بره البانل (كان بيحصل
    /// مع عنوان «إلى» لما التقويم جنبه بقى ٢٤٠). الحساب المباشر بيمنع ده تمامًا:
    /// كل حقل بيعرف مكانه من مجموعه هو بس.
    ///
    /// كل حقل بياخد شكله من هنا كمان: خلفية بيضاء، إطار #E2E8F0، ارتفاع ٣٤،
    /// ونص افتراضي واضح — الكومبو كان بيبان شريط فاضي بلون باهت من غير إطار.
    /// </summary>
    internal static class clsFilterRow
    {
        /// <summary>ارتفاع الحقل.</summary>
        public const int FieldHeight = 34;

        /// <summary>ارتفاع السطر (الحقل + فراغ فوق وتحت).</summary>
        private const int RowHeight = 60;

        private const int PaddingX = 16;
        private const int PaddingY = 8;

        /// <summary>الفراغ بين حقل وحقل.</summary>
        private const int GapX = 8;

        private const int LabelWidth = 70;
        private const int LabelGap = 4;
        private const int DateWidth = 280;
        private const int SearchWidth = 220;
        private const int DefaultWidth = 170;

        /// <summary>ارتفاع آخر صف اتبنى (بالبكسل) — الشاشات بتستخدمه تحدد ارتفاع الصف.</summary>
        public static int LastBuiltHeight { get; private set; }

        // حماية من حلقة تخطيط: لو إعادة الترتيب نادت نفسها (تغيير MinimumSize
        // بيرفع SizeChanged بيرجّعنا هنا) بنخرج فورًا، ولو الشاشة عمالة تعيد
        // الترتيب بلا توقف بنقفلها بعد حد معين وبنكتب في اللوج بدل ما الشاشة تعلّق.
        [ThreadStatic]
        private static bool _applying;

        private static int _applyCount;
        private static DateTime _applyWindowStart = DateTime.MinValue;

        private const int MaxAppliesPerWindow = 200;

        /// <summary>
        /// بيرتب حقول البانل في سطور من اليمين للشمال وبيظبط شكلها.
        /// <paramref name="searchPlaceholder"/> نص خانة البحث الافتراضي.
        /// </summary>
        public static bool Build(Control panel, int rowHeight = 0, int maxSpread = 25, string searchPlaceholder = null)
        {
            if (panel == null || panel.Controls.Count < 2)
                return false;

            // اتبنى قبل كده: بنعيد الترتيب بس، من غير ما نعيد التنسيق.
            if (panel.Tag is List<Control> built && built.Count == panel.Controls.Count)
            {
                Apply(panel, built);

                return true;
            }

            // الترتيب الأصلي من الديزاينر: من فوق لتحت، ومن اليمين للشمال.
            List<Control> children = panel.Controls
                .Cast<Control>()
                .OrderBy(c => c.Top)
                .ThenByDescending(c => c.Right)
                .ToList();

            foreach (Control child in children)
                Style(child, searchPlaceholder);

            // الحقول بتبقى أبناء مباشرين للبانل (مفيش جدول وسيط).
            panel.Controls.Clear();

            foreach (Control child in children)
                panel.Controls.Add(child);

            // الترتيب بيتحفظ عشان إعادة التوزيع بعد أي تغيير في المقاس.
            panel.Tag = children;

            Apply(panel, children);

            panel.SizeChanged -= Panel_SizeChanged;
            panel.SizeChanged += Panel_SizeChanged;

            if (panel.Parent != null)
            {
                panel.Parent.SizeChanged -= Panel_SizeChanged;
                panel.Parent.SizeChanged += Panel_SizeChanged;
            }

            return true;
        }

        private static void Panel_SizeChanged(object sender, EventArgs e)
        {
            if (sender is not Control panel)
                return;

            if (panel.Tag is not List<Control> children || children.Count == 0)
                return;

            if (children.Any(c => c.IsDisposed))
                return;

            Apply(panel, children);
        }

        /// <summary>وحدة عرض: عنوان (اختياري) + حقله، بيتحركوا مع بعض.</summary>
        private sealed class Unit
        {
            public Control Label;
            public Control Field;
            public int Rank;
            public int Right;
        }

        /// <summary>
        /// بيرص الحقول في جدول صريح: صف واحد بارتفاع ٦٠، عمود للبحث بنسبة،
        /// عمود لكل حقل بنسبة، وأعمدة ثابتة ١١٠ للأزرار. كل حقل Dock=Fill
        /// بهامش (٦,١٠,٦,١٠) فالمحتوى ٤٠ بكسل جوه صف ٦٠.
        ///
        /// قبل كده كان ترص بإحداثيات محسوبة: الكومبو كان بيطلع ١٢ بكسل،
        /// والحقل التالت كان بيمتد بره البانل ٢١٨ بكسل، والأزرار تدخل جوه
        /// الكومبوهات. الجدول بيمنع التداخل بالتصميم مهما كان عرض الشاشة.
        /// </summary>
        private static void Apply(Control panel, List<Control> children)
        {
            if (panel == null || panel.IsDisposed)
                return;

            if (_applying)
                return;

            DateTime now = DateTime.UtcNow;

            if ((now - _applyWindowStart).TotalSeconds > 1)
            {
                _applyWindowStart = now;
                _applyCount = 0;
            }

            _applyCount++;

            if (_applyCount > MaxAppliesPerWindow)
            {
                Sabra.DataLayer.clsLogger.Warning(
                    $"صف الفلاتر «{panel.Name}» بيعيد ترتيب نفسه بلا توقف — تم إيقافه عند {_applyCount} مرة",
                    "clsFilterRow");

                return;
            }

            _applying = true;

            try
            {
                List<Unit> units = BuildUnits(children);

                if (units.Count == 0)
                    return;

                // الأعمدة: أزرار بعرض ثابت، والباقي نسب.
                int buttonCount = units.Count(u => u.Field is Button);
                int flexCount = units.Count - buttonCount;

                var table = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    BackColor = Color.Transparent,
                    RightToLeft = RightToLeft.Yes,
                    ColumnCount = units.Count,
                    RowCount = 1,
                    GrowStyle = TableLayoutPanelGrowStyle.FixedSize
                };

                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                // البحث بياخد نسبة أكبر من باقي الحقول.
                bool hasSearch = units.Any(u => u.Field != null && RankOf(u.Field) == 10 && u.Field is not Button);
                float searchShare = hasSearch && flexCount > 1 ? 30F : 0F;
                float othersShare = flexCount - (searchShare > 0 ? 1 : 0) > 0
                    ? (100F - searchShare) / (flexCount - (searchShare > 0 ? 1 : 0))
                    : 0F;

                foreach (Unit unit in units)
                {
                    if (unit.Field is Button)
                    {
                        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));

                        continue;
                    }

                    bool isSearch = unit.Field != null && RankOf(unit.Field) == 10;

                    table.ColumnStyles.Add(new ColumnStyle(
                        SizeType.Percent,
                        isSearch && searchShare > 0 ? searchShare : Math.Max(8F, othersShare)));
                }

                int column = 0;

                foreach (Unit unit in units)
                {
                    Control cell = BuildCell(unit);

                    clsTableLayoutSafe.Place(table, cell, column, 0);

                    column++;
                }

                panel.SuspendLayout();

                try
                {
                    panel.Controls.Clear();
                    panel.Controls.Add(table);
                }
                finally
                {
                    panel.ResumeLayout(true);
                }

                LastBuiltHeight = RowHeight;

                var wanted = new Size(0, RowHeight);

                if (panel.MinimumSize != wanted)
                    panel.MinimumSize = wanted;

                // سطر لكل كنترول في اللوج: الأبعاد والأب — عشان أي تداخل يبان بالأرقام.
                foreach (Unit unit in units)
                {
                    if (unit.Field == null)
                        continue;

                    Rectangle bounds = unit.Field.Bounds;

                    Sabra.DataLayer.clsLogger.Info(
                        "فلتر: " + unit.Field.Name + " bounds=(" + bounds.X + "," + bounds.Y + "," +
                        bounds.Width + "," + bounds.Height + ") parent=" + (unit.Field.Parent?.GetType().Name ?? "-"),
                        "clsFilterRow");
                }
            }
            finally
            {
                _applying = false;
            }
        }

        /// <summary>خلية الحقل: العنوان (لو موجود) على اليمين والحقل بياخد الباقي.</summary>
        private static Control BuildCell(Unit unit)
        {
            var padding = new Padding(6, 10, 6, 10);

            // الكومبو بيتلف في حقل بإطار (ComboBox بيرسم نفسه فإطار الكلاس
            // بتاعه مش بيظهر).
            Control visual = unit.Field == null ? null : SabraComboField.Wrap(unit.Field);

            if (unit.Label == null)
            {
                if (visual != null)
                {
                    visual.Dock = DockStyle.Fill;
                    visual.Margin = padding;
                }

                return visual ?? new Panel { Margin = padding };
            }

            var cell = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = padding,
                Padding = new Padding(0),
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            cell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            if (visual != null)
            {
                visual.Dock = DockStyle.Fill;
                visual.Margin = new Padding(0);

                clsTableLayoutSafe.Place(cell, visual, 0, 0);
            }

            unit.Label.Dock = DockStyle.Fill;
            unit.Label.AutoSize = false;
            unit.Label.Margin = new Padding(0);

            if (unit.Label is Label label)
                label.TextAlign = ContentAlignment.MiddleRight;

            clsTableLayoutSafe.Place(cell, unit.Label, 1, 0);

            return cell;
        }

        /// <summary>كل عنوان بيتلزق بأقرب حقل ليه، والحقول بتترتب حسب معناها.</summary>
        private static List<Unit> BuildUnits(List<Control> children)
        {
            List<Control> fields = children.Where(c => c is not Label).ToList();
            List<Label> labels = children.OfType<Label>().ToList();

            var units = fields
                .Select(field => new Unit
                {
                    Field = field,
                    Rank = RankOf(field),
                    Right = field.Right
                })
                .ToList();

            foreach (Label label in labels)
            {
                Unit best = null;
                int bestDistance = int.MaxValue;

                foreach (Unit unit in units.Where(u => u.Label == null))
                {
                    int vertical = Math.Abs(unit.Field.Top - label.Top);

                    // عنوان بعيد رأسيًا أكتر من ٦٠ بكسل مش عنوان الحقل ده.
                    if (vertical > 60)
                        continue;

                    int distance = (vertical * 4) + Math.Abs(unit.Field.Left - label.Left);

                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = unit;
                    }
                }

                if (best != null)
                {
                    best.Label = label;
                    best.Right = Math.Max(best.Right, label.Right);
                }
                else
                {
                    units.Add(new Unit { Label = label, Rank = 100, Right = label.Right });
                }
            }

            return units
                .OrderBy(u => u.Rank)
                .ThenByDescending(u => u.Right)
                .ToList();
        }

        /// <summary>ترتيب الحقل في الصف حسب معناه.</summary>
        private static int RankOf(Control control)
        {
            string name = ((control.Name ?? string.Empty) + " " + (control.Text ?? string.Empty)).ToLowerInvariant();

            if (control is TextBoxBase)
                return name.Contains("search") || name.Contains("stxbx") || name.Contains("stbx") ? 10 : 40;

            if (control is DateTimePicker || control.GetType().Name.Contains("DateTimePicker"))
                return 20;

            if (control is ComboBox)
                return 30;

            if (control is Button)
            {
                return name.Contains("مسح") || name.Contains("clear") || name.Contains("rest")
                    ? 60
                    : 50;
            }

            return 45;
        }

        private static int LabelWidthOf(Control label)
        {
            if (string.IsNullOrEmpty(label.Text))
                return LabelWidth;

            return Math.Max(
                LabelWidth,
                TextRenderer.MeasureText(label.Text, label.Font).Width + 8);
        }

        /// <summary>بيوزع الوحدات على سطور بحسب العرض المتاح فعلاً.</summary>
        private static List<List<Unit>> Pack(List<Unit> units, int available)
        {
            var packed = new List<List<Unit>>();
            List<Unit> current = null;
            int used = 0;

            foreach (Unit unit in units)
            {
                int width = WidthOf(unit);

                if (current != null && used + width + GapX > available)
                    current = null;

                if (current == null)
                {
                    current = new List<Unit>();
                    packed.Add(current);
                    used = 0;
                }

                current.Add(unit);
                used += width + GapX;
            }

            return packed;
        }

        private static int WidthOf(Unit unit)
        {
            int width = 0;

            if (unit.Label != null)
                width += LabelWidthOf(unit.Label) + LabelGap;

            if (unit.Field != null)
                width += WidthOf(unit.Field);

            return width;
        }

        /// <summary>عرض الحقل حسب نوعه.</summary>
        private static int WidthOf(Control control)
        {
            if (control is Label)
                return LabelWidthOf(control);

            if (control is DateTimePicker || control.GetType().Name.Contains("DateTimePicker"))
                return DateWidth;

            string name = (control.Name ?? string.Empty) + " " + (control.Parent?.Name ?? string.Empty);

            bool isSearch = name.IndexOf("search", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("stxbx", StringComparison.OrdinalIgnoreCase) >= 0;

            return isSearch ? SearchWidth : DefaultWidth;
        }

        /// <summary>شكل الحقل الموحّد في صف الفلاتر.</summary>
        private static void Style(Control control, string searchPlaceholder)
        {
            control.Font = clsTheme.Font(10F);

            switch (control)
            {
                case SabraComboBox combo:
                    combo.BackColor = clsTheme.Surface;
                    combo.ForeColor = clsTheme.TextBody;
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.DropDownStyle = ComboBoxStyle.DropDownList;
                    combo.BorderColor = clsTheme.BorderField;
                    combo.BorderSize = 1;
                    combo.BorderRadius = 8;
                    combo.ArrowColor = clsTheme.TextMuted;
                    combo.ItemHeight = 28;

                    // مفيش اختيار = الحقل بيبان فاضي، فبنختار أول عنصر
                    // (وده «كل التصنيفات» / «كل الماركات» / «كل الحالات»).
                    if (combo.Items.Count > 0 && combo.SelectedIndex < 0)
                        combo.SelectedIndex = 0;

                    break;

                case SabraTextBox textBox:
                    textBox.BackColor = clsTheme.Surface;
                    textBox.ForeColor = clsTheme.TextBody;
                    textBox.BorderColor = clsTheme.BorderField;
                    textBox.BorderSize = 1;
                    textBox.BorderRadius = 8;

                    if (!string.IsNullOrWhiteSpace(searchPlaceholder) &&
                        string.IsNullOrWhiteSpace(textBox.Texts))
                    {
                        textBox.PlaceholderText = searchPlaceholder;
                    }

                    break;

                case SabraDateTimePicker picker:
                    picker.BackColor = clsTheme.Surface;
                    picker.ForeColor = clsTheme.TextBody;
                    picker.BorderColor = clsTheme.BorderField;
                    picker.BorderSize = 1;
                    picker.BorderRadius = 8;

                    break;

                case SabraButton button:
                    button.Height = FieldHeight;
                    break;
            }
        }
    }
}
