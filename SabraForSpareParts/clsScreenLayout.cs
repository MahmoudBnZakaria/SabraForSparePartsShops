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

namespace SabraForSpareParts
{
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
