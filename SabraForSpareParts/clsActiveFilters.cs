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

        private readonly FlowLayoutPanel _strip;
        private readonly Action _onChanged;
        private readonly List<Item> _items = new List<Item>();

        // بنمنع إعادة بناء الشيبس وهو بيتشال أو بيتعمل، عشان مايحصلش
        // إن كنترول يتشال وهو لسه بيرسم.
        private bool _busy;

        private clsActiveFilters(FlowLayoutPanel strip, Action onChanged)
        {
            _strip = strip;
            _onChanged = onChanged;
        }

        /// <summary>
        /// بيحط الشريط فوق الجدول مباشرة وينزّل الجدول بمقداره،
        /// عشان الشريط مايتغطاش ولا يغطي أول صف في الجدول.
        /// </summary>
        public static FlowLayoutPanel PlaceAbove(Control grid, int gap = 4, int height = 30)
        {
            FlowLayoutPanel strip = CreateStrip();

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

        /// <summary>بينشئ الشريط الفاضي (بمكانه في الشاشة) ويرجّع مديره.</summary>
        public static clsActiveFilters Attach(FlowLayoutPanel strip, Action onChanged)
        {
            var manager = new clsActiveFilters(strip, onChanged);
            manager.Refresh();
            return manager;
        }

        /// <summary>شريط جاهز بشكل موحّد لكل الشاشات.</summary>
        public static FlowLayoutPanel CreateStrip()
        {
            return new FlowLayoutPanel
            {
                AutoSize = false,
                AutoScroll = false,
                WrapContents = false,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = new Padding(0, 2, 0, 2),
                RightToLeft = RightToLeft.Yes
            };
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
            if (_strip == null || _strip.IsDisposed || _busy)
                return;

            _busy = true;

            try
            {
                var active = new List<Item>();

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
                        active.Add(item);
                }

                _strip.SuspendLayout();

                foreach (Control old in _strip.Controls.Cast<Control>().ToList())
                {
                    _strip.Controls.Remove(old);
                    old.Dispose();
                }

                if (active.Count == 0)
                {
                    _strip.Controls.Add(CreateHint());
                }
                else
                {
                    foreach (Item item in active)
                    {
                        Item captured = item;
                        _strip.Controls.Add(CreateChip(
                            $"{captured.Label}: {captured.Current()}",
                            () =>
                            {
                                Run(() => captured.Clear());
                            }));
                    }

                    _strip.Controls.Add(CreateClearAll());
                }

                _strip.ResumeLayout();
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

        private Control CreateHint()
        {
            return new Label
            {
                Text = "مفيش فلاتر مفعّلة",
                AutoSize = true,
                Font = new Font(clsAppFonts.FamilyName, 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Margin = new Padding(4, 6, 4, 0)
            };
        }

        private Control CreateChip(string text, Action onClick)
        {
            var chip = new Button
            {
                Text = text + "  ✕",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(232, 240, 254),
                ForeColor = Color.FromArgb(29, 78, 216),
                Font = new Font(clsAppFonts.FamilyName, 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 3, 4, 3),
                Padding = new Padding(8, 0, 8, 0),
                Height = 26,
                TabStop = false,
                UseVisualStyleBackColor = false
            };

            chip.FlatAppearance.BorderSize = 0;
            chip.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 226, 252);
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
                BackColor = Color.FromArgb(254, 226, 226),
                ForeColor = Color.FromArgb(185, 28, 28),
                Font = new Font(clsAppFonts.FamilyName, 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(12, 3, 4, 3),
                Padding = new Padding(8, 0, 8, 0),
                Height = 26,
                TabStop = false,
                UseVisualStyleBackColor = false
            };

            clearAll.FlatAppearance.BorderSize = 0;
            clearAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 210, 210);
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
    }
}
