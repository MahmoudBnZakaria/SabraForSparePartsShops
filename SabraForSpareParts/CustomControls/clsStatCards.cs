using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// صف الكروت: خمسة كروت متساوية، ولو المساحة ضيقة بتتقلّب سطرين
    /// (٣ + ٢) بدل ما الكارت يتشرشح أو يخرج برة الشاشة.
    ///
    /// الحاوية بتعيد ترتيب نفسها لوحدها مع أي تغيير في العرض، فمفيش رقم سحري
    /// في الشاشات ومفيش كارت بيتقطع على ٨٠٠×٦٠٠.
    /// </summary>
    internal sealed class clsStatCards
    {
        /// <summary>تحت العرض ده الكروت بتتقلّب سطرين.</summary>
        public const int NarrowWidth = 1100;

        private readonly TableLayoutPanel _panel;
        private readonly List<Control> _cards;
        private int _columns;
        private bool _narrow;

        private clsStatCards(TableLayoutPanel panel, List<Control> cards)
        {
            _panel = panel;
            _cards = cards;
        }

        public TableLayoutPanel Control => _panel;

        public static clsStatCards Build(params Control[] cards)
        {
            var list = (cards ?? Array.Empty<Control>()).Where(c => c != null).ToList();

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            var result = new clsStatCards(panel, list);

            result.Layout(5);

            panel.SizeChanged += (_, _) => result.Reflow();

            return result;
        }

        /// <summary>إعادة حساب عدد الأعمدة حسب العرض المتاح.</summary>
        public void Reflow()
        {
            int width = _panel.ClientSize.Width;

            if (width <= 0)
                return;

            int columns = width < NarrowWidth ? 3 : 5;

            if (columns == _columns && _panel.Controls.Count == _cards.Count)
                return;

            Layout(columns);
        }

        private void Layout(int columns)
        {
            _columns = columns;
            _narrow = columns < 5;

            int rows = (int)Math.Ceiling(_cards.Count / (double)columns);

            _panel.SuspendLayout();

            try
            {
                _panel.ColumnStyles.Clear();
                _panel.RowStyles.Clear();
                _panel.Controls.Clear();

                _panel.ColumnCount = columns;
                _panel.RowCount = rows;

                for (int i = 0; i < columns; i++)
                    _panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));

                for (int i = 0; i < rows; i++)
                    _panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));

                for (int i = 0; i < _cards.Count; i++)
                {
                    Control card = _cards[i];

                    card.Dock = DockStyle.Fill;
                    card.Margin = new Padding(clsTheme.Space8);

                    clsTableLayoutSafe.Place(_panel, card, i % columns, i / columns);
                }
            }
            finally
            {
                // الجدول لازم يعرف ارتفاعه الكلي قبل ما الكروت تتحط، وإلا الصف التاني
                // بيركب على الأول لما نتقلب ٣+٢.
                _panel.MinimumSize = new Size(0, (rows * 112) + (rows * clsTheme.Space8));

                _panel.ResumeLayout(true);

                _panel.Parent?.PerformLayout();
            }
        }
    }
}
