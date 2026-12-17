using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// هيدر الشاشة الموحّد (زي الموك أب): عنوان كبير + سطر فرعي تحته على اليمين،
    /// وأزرار الإجراءات على الشمال. الارتفاع ٦٤ ثابت.
    ///
    /// قبل كده كل شاشة كان عندها بانل هيدر بارتفاع مختلف (٩٧ / ١٠٨ / ١١١)
    /// وفيه البحث كمان، فالمساحة كانت بتتاكل والجريد بيبقى قصير على الشاشات الصغيرة.
    /// </summary>
    internal sealed class clsScreenHeader
    {
        public const int Height = 76;

        public enum Kind
        {
            /// <summary>أزرق ممتلئ: الإجراء الأساسي (إضافة).</summary>
            Primary,

            /// <summary>أخضر فاتح بإطار: تصدير.</summary>
            Success,

            /// <summary>أبيض بإطار رمادي: إجراء ثانوي (طباعة).</summary>
            Neutral
        }

        private readonly Panel _root;
        private readonly Label _subtitle;

        private clsScreenHeader(string title, string subtitle)
        {
            _root = new Panel
            {
                Dock = DockStyle.Fill,
                Height = Height,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var titles = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            titles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var titleLabel = new Label
            {
                Dock = DockStyle.None,
                AutoSize = true,
                MaximumSize = new Size(0, 0),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.ScreenTitle,
                ForeColor = clsTheme.TextHeading,
                Margin = new Padding(0),
                Text = title
            };

            _subtitle = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.Subtitle,
                ForeColor = clsTheme.TextMuted,
                Margin = new Padding(0),
                Text = subtitle ?? string.Empty
            };

            titles.Controls.Add(titleLabel, 0, 0);
            titles.Controls.Add(_subtitle, 0, 1);

            layout.Controls.Add(titles, 0, 0);

            _root.Controls.Add(layout);

            _layout = layout;
        }

        private readonly TableLayoutPanel _layout;

        /// <summary>الكنترول اللي بيتحط في صف الهيدر.</summary>
        public Control Control => _root;

        /// <summary>تحديث السطر الفرعي (آخر تحديث / عدد الأصناف).</summary>
        public void SetSubtitle(string text)
        {
            if (_subtitle != null && !_subtitle.IsDisposed)
                _subtitle.Text = text ?? string.Empty;
        }

        public static clsScreenHeader Build(string title, string subtitle, params clsScreenHeaderAction[] actions)
        {
            var header = new clsScreenHeader(title, subtitle);

            if (actions == null || actions.Length == 0)
                return header;

            var buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = actions.Length,
                RowCount = 1,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(clsTheme.Space16, 0, 0, 0),
                Padding = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            for (int i = 0; i < actions.Length; i++)
                buttons.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            for (int i = 0; i < actions.Length; i++)
            {
                Button button = CreateButton(actions[i]);

                button.Margin = new Padding(i == 0 ? 0 : clsTheme.Space8, 0, 0, 0);

                buttons.Controls.Add(button, i, 0);
            }

            header._layout.Controls.Add(buttons, 1, 0);

            return header;
        }

        private static Button CreateButton(clsScreenHeaderAction action)
        {
            var button = new Button
            {
                Text = action.Text,
                AutoSize = false,
                Width = action.Width,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                Font = clsTheme.Type.Button,
                RightToLeft = RightToLeft.Yes,
                Cursor = Cursors.Hand,
                Margin = new Padding(0),
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 1;

            switch (action.Kind)
            {
                case Kind.Primary:
                    button.BackColor = clsTheme.Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = clsTheme.Primary;
                    button.FlatAppearance.MouseOverBackColor = clsTheme.PrimaryDeep;
                    break;

                case Kind.Success:
                    button.BackColor = clsTheme.SuccessSurface;
                    button.ForeColor = clsTheme.SuccessInk;
                    button.FlatAppearance.BorderColor = clsTheme.SuccessBorder;
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
                    break;

                default:
                    button.BackColor = Color.White;
                    button.ForeColor = clsTheme.SlateSoft;
                    button.FlatAppearance.BorderColor = clsTheme.FieldBorder;
                    button.FlatAppearance.MouseOverBackColor = clsTheme.SlatePale;
                    break;
            }

            if (action.Click != null)
                button.Click += (_, _) => action.Click();

            return button;
        }
    }

    /// <summary>إجراء في هيدر الشاشة: نص + شكل + دالة التنفيذ.</summary>
    internal sealed class clsScreenHeaderAction
    {
        public string Text;
        public int Width = 150;
        public clsScreenHeader.Kind Kind = clsScreenHeader.Kind.Neutral;
        public Action Click;

        public static clsScreenHeaderAction Primary(string text, Action click, int width = 160)
            => new clsScreenHeaderAction { Text = text, Click = click, Kind = clsScreenHeader.Kind.Primary, Width = width };

        public static clsScreenHeaderAction Success(string text, Action click, int width = 150)
            => new clsScreenHeaderAction { Text = text, Click = click, Kind = clsScreenHeader.Kind.Success, Width = width };

        public static clsScreenHeaderAction Neutral(string text, Action click, int width = 110)
            => new clsScreenHeaderAction { Text = text, Click = click, Kind = clsScreenHeader.Kind.Neutral, Width = width };
    }
}
