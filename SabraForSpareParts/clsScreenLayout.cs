using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// ترتيب شاشة من غير أي إحداثيات ثابتة: هيدر فوق، وبعده الكروت تحت بعض
    /// بترتيبها، وآخر صف مساحة مرنة. كل حاجة Dock = Fill والمسافات من Margin،
    /// والسكرول على الشاشة نفسها. الكروت بتحتفظ بتخطيطها الداخلي زي ما هو.
    /// </summary>
    internal static class clsScreenLayout
    {
        public static void Stack(UserControl host, Control header, params Control[] cards)
        {
            StackInternal(host, header, false, cards);
        }

        /// <summary>
        /// نفس الترتيب، بس الشاشة بتسكرول لو المحتوى أكبر من مساحتها
        /// (الكروت بتحتفظ بأقل ارتفاع ليها بدل ما تتقص).
        /// </summary>
        public static void StackScrollable(UserControl host, Control header, params Control[] cards)
        {
            StackInternal(host, header, true, cards);
        }

        private static void StackInternal(UserControl host, Control header, bool scrollable, Control[] cards)
        {
            if (host == null)
                return;

            host.SuspendLayout();

            try
            {
                if (scrollable)
                    host.AutoScroll = true;

                var root = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    ColumnCount = 1,
                    Margin = new Padding(0),
                    // حشو صغير: المحتوى يبدأ من فوق مباشرة بدل الفراغ الكبير.
                    Padding = new Padding(16, 4, 16, 4),
                    BackColor = Color.Transparent
                };

                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                // الأطوال بتتقاس من ارتفاع كل كنترول وقت البناء، والصفوف بتتحدد
                // بأرقام صريحة. قبل كده كانت AutoSize مع Dock=Top جوه حاوية
                // بسكرول، وده اللي كان بيطلّع سكرول زيادة ويسيب فراغ فوق.
                int totalHeight = 16;

                if (header != null)
                {
                    int headerHeight = Math.Max(header.Height, 60);

                    host.Controls.Remove(header);

                    header.Dock = DockStyle.Fill;
                    header.Margin = new Padding(0, 0, 0, 10);

                    root.RowStyles.Add(new RowStyle(SizeType.Absolute, headerHeight + 10));
                    root.Controls.Add(header, 0, root.RowStyles.Count - 1);

                    totalHeight += headerHeight + 10;
                }

                if (cards != null)
                {
                    foreach (Control card in cards)
                    {
                        if (card == null)
                            continue;

                        int cardHeight = Math.Max(card.Height, 80);

                        host.Controls.Remove(card);

                        card.Dock = DockStyle.Fill;
                        card.Margin = new Padding(0, 0, 0, 14);

                        root.RowStyles.Add(new RowStyle(SizeType.Absolute, cardHeight + 14));
                        root.Controls.Add(card, 0, root.RowStyles.Count - 1);

                        totalHeight += cardHeight + 14;
                    }
                }

                if (!scrollable && cards != null)
                    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                root.RowCount = root.RowStyles.Count;

                // الارتفاع على قد المحتوى بالظبط، فمفيش سكرول مش محتاجه.
                if (scrollable)
                    root.Height = totalHeight;

                host.Controls.Add(root);
                root.BringToFront();
            }
            finally
            {
                host.ResumeLayout(true);
            }
        }
    }
}

    /// <summary>
    /// قياس محتوى أي حاوية من إحداثيات التصميم: أطول ابن + حشو.
    /// ده اللي بيمنع الصفوف إنها تاخد ارتفاع أكبر من اللي جواها.
    /// </summary>
    internal static class clsMeasure
    {
        public static int ContentHeight(Control container, int padding = 8)
        {
            if (container == null)
                return 0;

            int bottom = 0;

            foreach (Control child in container.Controls)
            {
                if (!child.Visible && child.Dock == DockStyle.None)
                    continue;

                int childBottom = child.Dock == DockStyle.None
                    ? child.Top + child.Height
                    : container.Height;

                bottom = Math.Max(bottom, childBottom);
            }

            if (bottom <= 0)
                bottom = container.Height;

            return bottom + padding;
        }
    }

namespace SabraForSpareParts
{
    /// <summary>
    /// ترتيب صف/كارت صغير كان مرسوم بإحداثيات مطلقة: بيجمع الكنترولز في صفوف
    /// حسب موضعها الرأسي، وكل صف بيتحول لجدول بنسب من عرض التصميم الأصلي.
    /// بيستخدم مقاييس clsMetrics عشان المسافات تبقى واحدة في كل الكروت.
    /// </summary>
    internal static class clsAutoGrid
    {
        public static bool Build(Control host, int tolerance = 12)
        {
            if (host == null || host.Controls.Count < 2)
                return false;

            if (host.Controls.OfType<TableLayoutPanel>().Any())
                return false;

            var children = host.Controls.Cast<Control>().ToList();

            var rows = new List<List<Control>>();

            foreach (Control child in children.OrderBy(c => c.Top).ThenByDescending(c => c.Right))
            {
                List<Control> row = rows.LastOrDefault();

                if (row == null || child.Top - row.Min(c => c.Top) > tolerance)
                {
                    row = new List<Control>();
                    rows.Add(row);
                }

                row.Add(child);
            }

            if (rows.Count == 0)
                return false;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = rows.Count,
                Margin = new Padding(0),
                Padding = new Padding(clsMetrics.CardPadding),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            host.Controls.Clear();

            foreach (List<Control> row in rows)
            {
                int rowHeight = Math.Max(1, row.Max(c => c.Height));

                root.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight + clsMetrics.RowGap / 2));

                if (row.Count == 1)
                {
                    Control single = row[0];
                    single.Dock = DockStyle.Fill;
                    single.Margin = new Padding(0);
                    root.Controls.Add(single, 0, root.RowStyles.Count - 1);
                    continue;
                }

                var line = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = row.Count,
                    RowCount = 1,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    BackColor = Color.Transparent,
                    RightToLeft = RightToLeft.Yes
                };

                line.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                // نِسب الأعمدة من عرض التصميم الأصلي، عشان ترتيب الكارت مايتغيرش.
                float total = row.Sum(c => Math.Max(c.Width, 40));

                foreach (Control child in row.OrderByDescending(c => c.Right))
                {
                    float percent = Math.Max(10F, (Math.Max(child.Width, 40) / total) * 100F);
                    line.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));

                    child.Dock = DockStyle.Fill;
                    child.Margin = new Padding(0, 0, clsMetrics.RowGap / 2, 0);
                    line.Controls.Add(child);
                }

                root.Controls.Add(line, 0, root.RowStyles.Count - 1);
            }

            host.Controls.Add(root);

            // لو المحتوى أطول من الكارت، الكارت بيكبر على قد محتواه
            // بدل ما الصفوف تتقص من تحت.
            int needed = root.Padding.Vertical;

            foreach (RowStyle style in root.RowStyles)
                needed += (int)style.Height;

            if (host.Height < needed)
                host.Height = needed;

            return true;
        }
    }

    /// <summary>
    /// ترتيب كنترولين كانوا محطوطين فوق بعض في نفس المكان (زي عنوان الشاشة
    /// وتعليقه): بيتحطوا في جدول صفين فوق بعض في نفس الموضع، فمستحيل يتقاطعوا
    /// وباقي الشاشة ما بتتغيرش.
    /// </summary>
    internal static class clsCardLayout
    {
        public static void StackPair(Control parent, Control top, Control bottom)
        {
            if (parent == null || top == null || bottom == null)
                return;

            Rectangle union = Rectangle.Union(top.Bounds, bottom.Bounds);

            const int gap = 4;

            var table = new TableLayoutPanel
            {
                Location = union.Location,
                Size = new Size(union.Width, top.Height + bottom.Height + gap),
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                Anchor = top.Anchor
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            parent.Controls.Remove(top);
            parent.Controls.Remove(bottom);

            top.Dock = DockStyle.Fill;
            top.Margin = new Padding(0);

            bottom.Dock = DockStyle.Fill;
            bottom.Margin = new Padding(0);

            table.Controls.Add(top, 0, 0);
            table.Controls.Add(bottom, 0, 1);

            parent.Controls.Add(table);
            table.BringToFront();
        }
    }
}
