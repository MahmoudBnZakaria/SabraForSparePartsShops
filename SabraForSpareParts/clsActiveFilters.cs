using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// شريط «الفلاتر المفعّلة»: بيعرض كل فلتر شغال دلوقتي في شيب صغير،
    /// وكل شيب فيه ✕ يشيل الفلتر ده لوحده، وجنبه زرار «مسح الكل».
    ///
    /// الفكرة إن المستخدم يشوف سبب إن الجدول فيه سطور أقل، من غير ما يفتكر
    /// إن البيانات ناقصة، ومن غير ما يفتح كل قايمة ويعرف مين مفعّل.
    /// </summary>
    internal sealed class clsActiveFilters
    {
        private sealed class Item
        {
            public string Label = string.Empty;
            public Func<string> Current = () => string.Empty;
            public Action Clear = () => { };
        }

        // الحاوية: بتحتوي الشيبس أو نص «مفيش فلاتر مفعّلة»، واحد منهم بس ظاهر.
        private readonly Panel _host;

        private readonly FlowLayoutPanel _chips;
        private readonly Label _emptyHint;
        private readonly Action _onChanged;
        private readonly List<Item> _items = new List<Item>();

        // بنمنع إعادة بناء الشيبس وهو بيتشال أو بيتعمل، عشان مايحصلش
        // إن كنترول يتشال وهو لسه بيرسم.
        private bool _busy;

        private clsActiveFilters(Panel host, FlowLayoutPanel chips, Label emptyHint, Action onChanged)
        {
            _host = host;
            _chips = chips;
            _emptyHint = emptyHint;
            _onChanged = onChanged;
        }

        /// <summary>بينشئ الشريط الفاضي (بمكانه في الشاشة) ويرجّع مديره.</summary>
        public static clsActiveFilters Attach(Panel host, Action onChanged)
        {
            var chips = host.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();
            var hint = host.Controls.OfType<Label>().FirstOrDefault();

            var manager = new clsActiveFilters(host, chips, hint, onChanged);

            manager.Refresh();

            return manager;
        }

        /// <summary>شريط جاهز بشكل موحّد لكل الشاشات.</summary>
        public static Panel CreateStrip()
        {
            var host = new Panel
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = new Padding(0, 2, 0, 2),
                RightToLeft = RightToLeft.Yes
            };

            var chips = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoScroll = false,

                // اللف بيتفعّل عشان آخر شيب وزر «مسح الكل» ما يخرجوش بره الشريط
                // في الشاشة الضيقة أو مع بحث طويل.
                WrapContents = true,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                RightToLeft = RightToLeft.Yes
            };

            var hint = new Label
            {
                Dock = DockStyle.Fill,
                Text = "مفيش فلاتر مفعّلة",
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Font = clsTheme.Font(9F, FontStyle.Regular),
                ForeColor = clsTheme.TextMutedLight,
                BackColor = Color.Transparent,
                Padding = new Padding(4, 0, 8, 0),
                RightToLeft = RightToLeft.Yes
            };

            host.Controls.Add(chips);
            host.Controls.Add(hint);

            return host;
        }

        public clsActiveFilters Add(string label, Func<string> current, Action clear)
        {
            _items.Add(new Item
            {
                Label = label,
                Current = current,
                Clear = clear
            });

            return this;
        }

        /// <summary>بيعيد بناء الشيبس على حسب الفلاتر المفعّلة دلوقتي.</summary>
        public void Refresh()
        {
            if (_host == null || _host.IsDisposed || _busy)
                return;

            _busy = true;

            try
            {
                // القيم بتتقرا مرة واحدة ونحتفظ بيها: قبل كده كانت بتتقرا تاني
                // وقت بناء الشيب، ولو القراءة التانية رجعت فراغ كان الشيب بيطلع غلط.
                var active = new List<(Item Item, string Value)>();

                foreach (Item item in _items)
                {
                    string value = string.Empty;

                    try
                    {
                        value = item.Current?.Invoke() ?? string.Empty;
                    }
                    catch
                    {
                        value = string.Empty;
                    }

                    if (!string.IsNullOrWhiteSpace(value))
                        active.Add((item, value));
                }

                _chips.SuspendLayout();

                try
                {
                    foreach (Control old in _chips.Controls.Cast<Control>().ToList())
                    {
                        _chips.Controls.Remove(old);
                        old.Dispose();
                    }

                    foreach (var entry in active)
                    {
                        Item captured = entry.Item;

                        _chips.Controls.Add(CreateChip(
                            $"{captured.Label}: {entry.Value}",
                            () => Run(() => captured.Clear())));
                    }

                    if (active.Count > 0)
                        _chips.Controls.Add(CreateClearAll());
                }
                finally
                {
                    // ResumeLayout في finally: أي استثناء جوه البناء كان بيسيب
                    // الشريط معلّق في SuspendLayout.
                    _chips.ResumeLayout();
                }

                // مفيش فلاتر = الشريط كله بيتطبق (ارتفاع ٠) بدل ما ياخد ٤٠ بكسل
                // من الجدول على شاشة ٨٠٠. الشيبس والنص الافتراضي الاتنين بيتخفوا.
                _chips.Visible = active.Count > 0;
                _emptyHint.Visible = false;

                // الارتفاع بيتظبط على الشريط نفسه وعلى حاوية الصف مع بعض،
                // وإلا الشريط يفضل ٣٤ جوه صف مطبوق فيقع عند Y سالب.
                int stripHeight = active.Count > 0 ? 34 : 0;

                Control strip = _chips.Parent;

                if (strip != null)
                {
                    strip.MinimumSize = new Size(0, stripHeight);

                    if (strip.Parent != null)
                        strip.Parent.MinimumSize = new Size(0, stripHeight);
                }
            }
            finally
            {
                _busy = false;
            }
        }

        /// <summary>بينفّذ مسح فلتر واحد أو كلهم، وبعدها يطبّق الفلترة مرة واحدة.</summary>
        private void Run(Action clear)
        {
            if (_busy)
                return;

            _busy = true;

            try
            {
                clear?.Invoke();
                _onChanged?.Invoke();
            }
            finally
            {
                _busy = false;
            }

            Refresh();
        }

        private Control CreateChip(string text, Action onClick)
        {
            var chip = new Button
            {
                Text = text + "  ✕",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlatStyle = FlatStyle.Flat,
                BackColor = clsTheme.PrimaryTint,
                ForeColor = clsTheme.PrimaryDark,
                Font = clsTheme.Font(9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 3, 4, 3),
                Padding = new Padding(8, 0, 8, 0),
                Height = 26,

                // أزرار الشيبس والمسح كانت TabStop=false، فمفيش وصول بالكيبورد.
                TabStop = true,
                AccessibleName = "مسح الفلتر " + text,
                UseVisualStyleBackColor = false
            };

            chip.FlatAppearance.BorderSize = 0;
            chip.FlatAppearance.MouseOverBackColor = clsTheme.BorderStrong;
            chip.Click += (_, _) => onClick();

            return chip;
        }

        private Control CreateClearAll()
        {
            var clearAll = new Button
            {
                Text = "مسح الكل",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlatStyle = FlatStyle.Flat,
                BackColor = clsTheme.DangerTint,
                ForeColor = clsTheme.DangerDark,
                Font = clsTheme.Font(9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(12, 3, 4, 3),
                Padding = new Padding(8, 0, 8, 0),
                Height = 26,
                TabStop = true,
                AccessibleName = "مسح كل الفلاتر",
                UseVisualStyleBackColor = false
            };

            clearAll.FlatAppearance.BorderSize = 0;
            clearAll.FlatAppearance.MouseOverBackColor = clsTheme.BorderSoft;
            clearAll.Click += (_, _) => Run(() =>
            {
                foreach (Item item in _items)
                {
                    try
                    {
                        item.Clear?.Invoke();
                    }
                    catch
                    {
                        // فلتر واحد فشل مش يوقف مسح الباقي.
                    }
                }
            });

            return clearAll;
        }

        /// <summary>
        /// بيحط الشريط فوق الجدول مباشرة وينزّل الجدول بمقداره،
        /// عشان الشريط مايتغطاش ولا يغطي أول صف في الجدول.
        /// </summary>
        public static Panel PlaceAbove(Control grid, int gap = 4, int height = 30)
        {
            Panel strip = CreateStrip();

            if (grid == null || grid.Parent == null)
                return strip;

            strip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            strip.SetBounds(grid.Left, grid.Top, grid.Width, height);

            grid.Top += height + gap;
            grid.Height = Math.Max(140, grid.Height - (height + gap));

            grid.Parent.Controls.Add(strip);
            strip.BringToFront();

            return strip;
        }
    }
}
