using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// هيكل صفوف واحد لكل الشاشات: صف هيدر، صف كروت (لو موجودة)، صف فلاتر،
    /// وصف جريد بياخد الباقي — بنفس ترتيب الموك أب.
    ///
    /// قبل كده كل شاشة كانت بتبني حاويتها بنفسها بأرقام مطلقة، فكل مقاس شاشة
    /// كان بيكسر حاجة: صف بيفضل فاضي، أو كارت بيتقص، أو الجريد بيطلع برة.
    ///
    /// القواعد:
    /// - كل صف واخد وزن (نسبة من مساحة الشاشة) + حد أدنى + حد أقصى.
    /// - الأوزان بتتحول لارتفاع فعلي مع كل تغيير في مقاس الشاشة أو الـDPI.
    /// - صف الجريد بياخد اللي فاضل بس، ومستحيل يقل عن حده الأدنى.
    /// - مفيش FlowLayoutPanel في الهيكل: صفوف بس.
    /// - على ٨٠٠×٦٠٠ الصفوف بتقرب لحدودها الدنيا والجريد بيسكرول جواه.
    ///
    /// ملاحظة: الملف clsScreenLayout موجود قبل كده وبيلف شاشات في سكرول،
    /// فالهيكل الجديد في كلاس منفصل عشان ما يتعارضش مع الشاشات اللي بتستخدمه.
    /// </summary>
    internal sealed class clsScreenRows
    {
        /// <summary>أقل ارتفاع لصف الجريد — تحت كده الجدول مالوش معنى.</summary>
        public const int MinGridHeight = 80;

        /// <summary>ارتفاع هيدر الشاشة — نفس ارتفاع clsScreenHeader بالظبط.</summary>
        public const int HeaderHeight = clsScreenHeader.Height;

        /// <summary>ارتفاع صف الفلاتر.</summary>
        public const int FiltersHeight = 48;

        /// <summary>حدود ارتفاع صف الكروت.</summary>
        public const int MinCardsHeight = 88;
        public const int MaxCardsHeight = 190;

        private readonly Control _host;
        private readonly TableLayoutPanel _panel;
        private readonly List<RowInfo> _rows = new List<RowInfo>();
        private readonly int _gap;
        private bool _recomputing;

        // لو الصفوف عمالة تعيد حساب نفسها بلا توقف (حلقة تخطيط) بنوقفها
        // وبنكتب في اللوج، بدل ما الشاشة تعلّق.
        private int _recomputeCount;
        private DateTime _recomputeWindowStart = DateTime.MinValue;
        private const int MaxRecomputesPerWindow = 200;

        private sealed class RowInfo
        {
            public Control Content;
            public double Weight;
            public int Min;
            public int Max;
            public bool Fill;
            public int Index;
            public bool AutoHeight;

            /// <summary>صف بيتطبق لارتفاع صفر لو محتواه قال إنه فاضي (شريط الشيبس).</summary>
            public bool Collapse;
        }

        private clsScreenRows(Control host, int gap)
        {
            _host = host;
            _gap = gap;

            _panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 0,
                Margin = new Padding(0),
                Padding = new Padding(clsTheme.Space16),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _panel.ColumnCount = 1;
            _panel.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
        }

        /// <summary>بيبدأ هيكل جديد جوه الحاوية. الصفوف بتتضاف بالترتيب.</summary>
        public static clsScreenRows Build(Control host, int gap = clsTheme.Space16)
        {
            if (host == null)
                throw new ArgumentNullException(nameof(host));

            return new clsScreenRows(host, gap);
        }

        /// <summary>صف الهيدر: ارتفاع ثابت زي الموك أب.</summary>
        public clsScreenRows Header(Control content)
            => AddRow(content, 0.09, HeaderHeight, HeaderHeight);

        /// <summary>صف الكروت: نسبة من المساحة بين حد أدنى وأقصى.</summary>
        public clsScreenRows Cards(Control content, double weight = 0.17)
            => AddRow(content, weight, MinCardsHeight, MaxCardsHeight);

        /// <summary>
        /// صف الفلاتر والشرائح. ارتفاعه بيتبع المحتوى: لو الحقول اتلفّت على
        /// سطرين، الصف بيكبر معاها بدل ما الزراير تتقطع من تحت.
        /// </summary>
        public clsScreenRows Filters(Control content, int height = FiltersHeight)
        {
            AddRow(content, 0.08, height, height + 16);

            _rows[_rows.Count - 1].AutoHeight = true;

            return this;
        }

        /// <summary>
        /// صف شريط الفلاتر المفعّلة: بيتطبق لصفر لما مفيش فلاتر، عشان ما ياخدش
        /// ٤٠ بكسل من الجدول على الشاشات الصغيرة.
        /// </summary>
        public clsScreenRows Chips(Control content, int height = 34)
        {
            AddRow(content, 0.06, height, height + 8);

            RowInfo row = _rows[_rows.Count - 1];

            row.AutoHeight = true;
            row.Collapse = true;

            return this;
        }

        /// <summary>صف بارتفاع مشدود بين حد أدنى وأقصى ووزن محدد.</summary>
        public clsScreenRows AddRow(Control content, double weight, int min, int max)
        {
            if (content == null)
                return this;

            _rows.Add(new RowInfo
            {
                Content = content,
                Weight = weight,
                Min = min,
                Max = Math.Max(min, max),
                Fill = false
            });

            return this;
        }

        /// <summary>صف الجريد: بياخد كل المساحة الفاضلة بعد الصفوف التانية.</summary>
        public clsScreenRows Grid(Control content)
        {
            if (content == null)
                return this;

            _rows.Add(new RowInfo
            {
                Content = content,
                Weight = 1,
                Min = MinGridHeight,
                Max = int.MaxValue,
                Fill = true
            });

            return this;
        }

        /// <summary>بيركّب الصفوف في الحاوية ويظبط الأبعاد. بعد إضافة كل الصفوف.</summary>
        public TableLayoutPanel Apply()
        {
            for (int i = 0; i < _rows.Count; i++)
            {
                RowInfo row = _rows[i];

                row.Index = i;

                _panel.RowCount = i + 1;
                _panel.RowStyles.Add(new RowStyle(SizeType.Absolute, row.Fill ? MinGridHeight : row.Min));

                if (row.Content.Parent != null)
                    row.Content.Parent.Controls.Remove(row.Content);

                row.Content.Dock = DockStyle.Fill;
                row.Content.Margin = new Padding(0, 0, 0, i < _rows.Count - 1 ? _gap : 0);

                clsTableLayoutSafe.Place(_panel, row.Content, 0, i);

                if (row.AutoHeight)
                {
                    row.Content.SizeChanged -= Content_SizeChanged;
                    row.Content.SizeChanged += Content_SizeChanged;
                }
            }

            _host.Controls.Add(_panel);
            _panel.BringToFront();

            _host.SizeChanged -= Host_SizeChanged;
            _host.SizeChanged += Host_SizeChanged;

            _panel.SizeChanged -= Host_SizeChanged;
            _panel.SizeChanged += Host_SizeChanged;

            Recompute();

            return _panel;
        }

        private void Host_SizeChanged(object sender, EventArgs e) => Recompute();

        /// <summary>
        /// محتوى صف بارتفاع تلقائي اتغير حجمه (الفلاتر أعادت اللف وطلبت ارتفاع
        /// أكبر) — بنعيد الحساب فورًا.
        /// </summary>
        private void Content_SizeChanged(object sender, EventArgs e) => Recompute();

        /// <summary>
        /// بيحسب ارتفاع كل صف من مساحة الحاوية الفعلية:
        /// الصفوف الثابتة = الوزن × المساحة مقصوصة بين الحد الأدنى والأقصى،
        /// وصف الجريد = الباقي.
        /// </summary>
        private void Recompute()
        {
            if (_panel == null || _panel.IsDisposed || _rows.Count == 0)
                return;

            // إعادة الحساب بتغيّر ارتفاعات الصفوف، وده بيغيّر حجم المحتوى اللي
            // بيرفع الحدث تاني — بنقفل الاستدعاء المتداخل عشان ما نلفّش على الفاضي.
            if (_recomputing)
                return;

            DateTime now = DateTime.UtcNow;

            if ((now - _recomputeWindowStart).TotalSeconds > 1)
            {
                _recomputeWindowStart = now;
                _recomputeCount = 0;
            }

            _recomputeCount++;

            if (_recomputeCount > MaxRecomputesPerWindow)
            {
                Sabra.DataLayer.clsLogger.Warning(
                    "إعادة حساب صفوف الشاشة اشتغلت بلا توقف — تم إيقافها مؤقتًا",
                    "clsScreenRows");

                return;
            }

            _recomputing = true;

            // الفراغ بين الصفوف بيتحسب جوه ارتفاع الصف نفسه (الكنترول عليه
            // Margin سفلي = _gap)، مش بيتخصم من المساحة. الخصم المزدوج كان
            // بيقص ١٦ بكسل من كل صف: الهيدر ٧٦ كان بيطلع ٦٠ فالسطر الفرعي
            // يخرج بره ببكسل، وكروت الإحصائيات كانت بتضيق وتلف بدري.
            int available = _panel.ClientSize.Height - _panel.Padding.Vertical;

            if (available <= 0)
                available = _rows.Sum(r => r.Min);

            var heights = new Dictionary<int, int>();
            int used = 0;

            foreach (RowInfo row in _rows.Where(r => !r.Fill))
            {
                int gap = row.Index < _rows.Count - 1 ? _gap : 0;

                if (row.AutoHeight)
                {
                    int wanted;

                    if (row.Collapse)
                    {
                        // المحتوى اللي بيقول «أنا فاضي» (MinimumSize = 0) بيتطبق.
                        int asked = row.Content?.MinimumSize.Height ?? 0;

                        wanted = asked <= 0 ? 0 : Math.Max(row.Min, asked);
                    }
                    else
                    {
                        wanted = Math.Max(
                            row.Min,
                            Math.Max(
                                row.Content?.MinimumSize.Height ?? 0,
                                row.Content?.PreferredSize.Height ?? 0));
                    }

                    heights[row.Index] = wanted > 0 ? wanted + gap : 0;
                    used += wanted > 0 ? wanted + gap : 0;

                    continue;
                }

                int height = (int)Math.Round(available * row.Weight);

                // حد الصف الأدنى الفعلي = حد الصف + الحد الأدنى اللي المحتوى نفسه بيطلبه
                // (صف الكروت مثلاً بيفضل سطرين على المقاسات الضيقة).
                int minHeight = Math.Max(row.Min, row.Content?.MinimumSize.Height ?? 0);

                height = Math.Max(minHeight, Math.Min(Math.Max(row.Max, minHeight), height));

                heights[row.Index] = height + gap;
                used += height + gap;
            }

            RowInfo fillRow = _rows.FirstOrDefault(r => r.Fill);

            if (fillRow != null)
            {
                int fillMin = Math.Max(fillRow.Min, fillRow.Content?.MinimumSize.Height ?? 0);

                heights[fillRow.Index] = Math.Max(fillMin, available - used);
            }

            _panel.SuspendLayout();

            try
            {
                foreach (RowInfo row in _rows)
                {
                    if (row.Index >= _panel.RowStyles.Count)
                        continue;

                    int height = heights.TryGetValue(row.Index, out int value) ? value : row.Min;

                    if (_panel.RowStyles[row.Index].SizeType == SizeType.Absolute &&
                        Math.Abs(_panel.RowStyles[row.Index].Height - height) < 0.5)
                    {
                        continue;
                    }

                    _panel.RowStyles[row.Index].SizeType = SizeType.Absolute;
                    _panel.RowStyles[row.Index].Height = height;
                }
            }
            finally
            {
                _panel.ResumeLayout(true);

                _recomputing = false;
            }
        }
    }
}
