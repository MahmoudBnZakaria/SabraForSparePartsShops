using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// قايمة اقتراحات مرسومة بشكل البرنامج (مش قايمة ويندوز الافتراضية):
    /// خط Cairo، صفوف مريحة، اتجاه عربي، الصف المختار بأزرق البرنامج ونص أبيض،
    /// وبتظهر تحت الحقل وبتقلب فوقه لو مفيش مكان.
    /// كلاس واحد بيستخدمه أي حقل عايز اقتراحات.
    /// </summary>
    internal sealed class clsSuggestPopup
    {
        private const int MaxVisibleRows = 8;
        private const int RowHeight = 34;
        private const int MinWidth = 220;
        private const int MinChars = 2;

        private static readonly Color AccentColor = clsTheme.Primary;

        /// <summary>مفتوحة حاليًا؟ (فلتر الكيبورد بيستخدمها عشان Enter يختار مش ينقل).</summary>
        public static bool AnyOpen { get; private set; }

        private readonly SabraTextBox _box;
        private readonly Func<string, IEnumerable<string>> _provider;
        private readonly ListBox _list;
        private readonly SuggestForm _popup;
        private readonly System.Windows.Forms.Timer _timer;

        private bool _suppress;

        private bool _hasMore;

        private clsSuggestPopup(SabraTextBox box, Func<string, IEnumerable<string>> provider)
        {
            _box = box;
            _provider = provider;

            _list = new ListBox
            {
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = RowHeight,
                BorderStyle = BorderStyle.None,
                Font = clsTheme.Font(10F),
                RightToLeft = RightToLeft.Yes,
                IntegralHeight = false,
                BackColor = clsTheme.Surface
            };

            _list.DrawItem += DrawItem;
            _list.Click += (_, _) => Commit();

            // الكتابة مستمرة: أي كليك أو حركة ماوس على القايمة مش بتسحب التركيز من الخانة.
            _list.MouseMove += (_, _) => { };

            // نافذة من غير تفعيل: الكتابة تفضل في الخانة والقايمة مفتوحة.
            _popup = new SuggestForm();
            _popup.Controls.Add(_list);
            _popup.Deactivate += (_, _) => Hide();

            // القايمة كانت بتفضل مفتوحة فوق الشاشة بعد ما الحقل يفقد التركيز،
            // لأن الإغلاق كان معتمد على Deactivate بس.
            box.LostFocus += (_, _) => Hide();

            _timer = new System.Windows.Forms.Timer { Interval = 180 };
            _timer.Tick += (_, _) =>
            {
                _timer.Stop();
                Suggest();
            };

            box.TextChanged += (_, _) =>
            {
                if (_suppress)
                    return;

                _timer.Stop();
                _timer.Start();
            };

            box.InnerKeyDown += OnBoxKeyDown;

            // لو الخانة فقدت التركيز فعلاً (مش بسبب القايمة) القايمة تتقفل.
            box.Leave += (_, _) =>
            {
                var closer = new System.Windows.Forms.Timer { Interval = 250 };

                closer.Tick += (_, _) =>
                {
                    closer.Stop();
                    closer.Dispose();

                    if (!_box.Focused)
                        Hide();
                };

                closer.Start();
            };
        }

        public static clsSuggestPopup Attach(SabraTextBox box, Func<string, IEnumerable<string>> provider)
        {
            return box == null || provider == null ? null : new clsSuggestPopup(box, provider);
        }

        private void OnBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (!_popup.Visible)
                return;

            switch (e.KeyCode)
            {
                case Keys.Down:
                    MoveSelection(1);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                    MoveSelection(-1);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Enter:
                    Commit();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Escape:
                    Hide();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void MoveSelection(int delta)
        {
            if (_list.Items.Count == 0)
                return;

            int index = _list.SelectedIndex + delta;

            if (index < 0)
                index = 0;

            if (index >= _list.Items.Count)
                index = _list.Items.Count - 1;

            _list.SelectedIndex = index;
        }

        /// <summary>رقم آخر طلب اقتراحات — أي رد من طلب أقدم بيتجاهل.</summary>
        private int _suggestGeneration;

        /// <summary>أقصى عدد اقتراحات بيتعرض (المصدر نفسه بقى محدود، وده سقف تاني).</summary>
        private const int MaxSuggestions = 20;

        private async void Suggest()
        {
            // لو المستخدم ساب الخانة خلاص، مفيش داعي نبحث ولا نعرض.
            if (!_box.Focused)
            {
                Hide();
                return;
            }

            string text = _box.Text?.Trim() ?? string.Empty;

            if (text.Length < MinChars)
            {
                Hide();
                return;
            }

            int generation = ++_suggestGeneration;

            // الاستعلام بيروح لخيط خلفي: قبل كده كان بيشتغل على خيط الواجهة
            // والكتابة كانت بتتلخبط لما البحث ياخد وقت.
            List<string> all;

            try
            {
                all = await Task.Run(() => _provider(text)?
                    .Where(item => !string.IsNullOrWhiteSpace(item))
                    .Distinct()
                    .Take(MaxSuggestions)
                    .ToList() ?? new List<string>());
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning(
                    "تعذر تحميل الاقتراحات: " + ex.Message, "suggest");

                Hide();

                return;
            }

            // رد قديم أو الحقل اتقفل: بنتجاهل النتيجة.
            if (generation != _suggestGeneration || _box.IsDisposed || !_box.Focused)
                return;

            // اللي بيبدأ بكلمة البحث الأول، وبعده اللي فيه الكلمة في النص.
            var matches = all
                .OrderByDescending(item => item.StartsWith(text, StringComparison.OrdinalIgnoreCase))
                .ThenBy(item => item.Length)
                .Take(200)
                .ToList();

            _hasMore = all.Count > matches.Count;

            if (matches.Count == 0)
            {
                Hide();
                return;
            }

            _list.BeginUpdate();
            _list.Items.Clear();

            foreach (string match in matches)
                _list.Items.Add(match);

            _list.EndUpdate();

            _list.SelectedIndex = 0;

            ShowPopup(matches.Count);
        }

        private void ShowPopup(int count)
        {
            int rows = Math.Min(count, MaxVisibleRows);

            _list.Width = Math.Max(_box.Width, MinWidth);
            _list.Height = (rows * RowHeight) + 2;

            _popup.Size = new Size(_list.Width + 2, _list.Height + 2);
            _list.Dock = DockStyle.Fill;

            Point below = _box.PointToScreen(new Point(0, _box.Height + 2));
            Rectangle area = Screen.FromControl(_box).WorkingArea;

            int y = below.Y;

            if (y + _popup.Height > area.Bottom)
                y = _box.PointToScreen(Point.Empty).Y - _popup.Height - 2;

            // في RTL القايمة بتتحاذى مع حد الحقل اليمين مش الشمال.
            int x = _box.PointToScreen(new Point(_box.Width, 0)).X - _popup.Width;

            if (x + _popup.Width > area.Right)
                x = area.Right - _popup.Width;

            if (x < area.Left)
                x = area.Left;

            if (y < area.Top)
                y = area.Top;

            _popup.Location = new Point(x, y);

            if (!_popup.Visible)
            {
                // ShowWithoutActivation: التركيز يفضل في خانة الكتابة.
                _popup.Show();
                AnyOpen = true;
            }
        }

        private void Commit()
        {
            if (!_popup.Visible || _list.SelectedItem == null)
                return;

            _suppress = true;

            try
            {
                _box.Text = _list.SelectedItem.ToString();

                // Text setter بيرجّع المؤشر لأول الخانة، فبنحطه في الآخر.
                _box.FocusInnerAtEnd();
            }
            finally
            {
                _suppress = false;
                Hide();
            }
        }

        private void Hide()
        {
            if (_popup.Visible)
                _popup.Hide();

            AnyOpen = false;
        }

        /// <summary>
        /// نافذة القايمة: من غير إطار، ومن غير ما تاخد التركيز من خانة الكتابة
        /// (WS_EX_NOACTIVATE + ShowWithoutActivation).
        /// </summary>
        private sealed class SuggestForm : Form
        {
            private const int WS_EX_NOACTIVATE = 0x08000000;
            private const int WS_EX_TOOLWINDOW = 0x00000080;

            public SuggestForm()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                BackColor = clsTheme.Border;
                Padding = new Padding(1);
                TopMost = false;
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                    return cp;
                }
            }
        }

        private void DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var back = new SolidBrush(selected ? AccentColor : clsTheme.Surface))
                e.Graphics.FillRectangle(back, e.Bounds);

            string text = _list.Items[e.Index]?.ToString() ?? string.Empty;

            var flags = TextFormatFlags.Right | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

            var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                text,
                _list.Font,
                rect,
                selected ? clsTheme.Surface : Color.FromArgb(33, 41, 54),
                flags);
        }
    }
}
