using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;


namespace SabraForSpareParts.Screens
{
    public partial class ucInventory : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            // ApplyFilters بيجيب أول صفحة بالاستعلام الحالي، فمش محتاجين تحميل مزدوج.
            ApplyFilters();

            RefreshSummaryCards();
        }

        private readonly clsInventoryBusiness _inventoryBusiness = new();
        private readonly List<InventoryItem> _allParts = new();

        /// <summary>أقصى عدد أصناف بيتحمّل في المرة — الباقي بيتجاب بالبحث في الداتابيز.</summary>
        private const int PageSize = 500;

        /// <summary>عدد الأصناف المطابقة في الداتابيز (مش عدد المعروض على الشاشة).</summary>
        private int _totalMatchingParts;

        // صفحات المخزون: الشاشة بتحمّل صفحة صفحة، والسكرول لآخر الجدول بيجيب اللي بعدها.
        private int _currentPage = 1;
        private bool _loadingNextPage;

        // استعلام واحد typed للبحث: نفس الفلاتر بتتبعت لكل صفحة،
        // فالصفحة التانية ما بقتش تيجي من استعلام مختلف عن الأول.
        private sealed class InventoryQuery
        {
            public string Keyword = string.Empty;
            public int? CategoryID;
            public int? BrandID;

            /// <summary>'low' | 'zero' | null</summary>
            public string? StockFilter;
        }

        private InventoryQuery _query = new InventoryQuery();

        // أي تغيير في الفلاتر بيعمل طلب للداتابيز، فبنمنع الطلبات المتداخلة
        // وقت تجهيز الشاشة أو تصفير الفلاتر.
        private bool _suppressFilterEvents;

        /// <summary>عدد النتائج المطابقة لآخر بحث (بيتعرض في تلميح على كارت الإجمالي).</summary>
        private int _lastResultCount;

        private readonly ToolTip _resultToolTip = new ToolTip();
        private readonly BindingSource _bindingSource = new();

        // بحث في الداتابيز بعد ما المستخدم يبطّل كتابة، بدل ما يفضل يفلتر
        // الصفحة المحمّلة بس ويحسب إن القطعة مش موجودة.
        private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 400 };

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        public ucInventory()
        {
            InitializeComponent();

            // صف الفلاتر في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(
                spnlDataGridViewOPtions,
                searchPlaceholder: "ابحث بالباركود أو اسم القطعة");

            // صف الفلاتر بياخد ارتفاعه الفعلي (صف واحد أو سطرين بعد اللف)،
            // وإلا الصف التاني بيتقص.
            if (clsFilterRow.LastBuiltHeight > 0)
                spnlDataGridViewOPtions.MinimumSize = new Size(0, clsFilterRow.LastBuiltHeight);

            // الحاوية الجديدة (كروت/فلاتر/شيبس/جدول) بتتبني بالكود.
            BuildRootLayout();

            AttachActiveFilters();

            Load += ucInventory_Load;

            _searchTimer.Tick += (_, _) =>
            {
                _searchTimer.Stop();
                SearchFromDatabase();
            };

            // Enter في خانة البحث = بحث فوراً (كيبورد فقط)
            if (stxbxSearch != null)
            {
                stxbxSearch.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;
                    e.SuppressKeyPress = true;
                    btnSearch?.PerformClick();
                };
            }
        }

        /// <summary>
        /// بينقل خانة البحث من الهيدر القديم لصف الفلاتر. الأحداث كلها بتفضل مربوطة
        /// بالشاشة، فالبحث التلقائي وEnter شغالين زي ما هما.
        /// </summary>
        private void MoveSearchIntoFilters()
        {
            if (stxbxSearch == null || spnlDataGridViewOPtions == null)
                return;

            if (stxbxSearch.Parent != null)
                stxbxSearch.Parent.Controls.Remove(stxbxSearch);

            stxbxSearch.Dock = DockStyle.None;
            stxbxSearch.Location = new Point(0, 0);
            stxbxSearch.Size = new Size(260, 36);
            stxbxSearch.MinimumSize = new Size(180, 32);

            spnlDataGridViewOPtions.Controls.Add(stxbxSearch);
        }

        private async void ucInventory_Load(object sender, EventArgs e)
        {
            SetupGridColumns();

            // عمود «التصنيف / الماركة» بيتعبّى من القيمتين.
            sabraDataGridView1.CellFormatting -= InventoryGrid_CellFormatting;
            sabraDataGridView1.CellFormatting += InventoryGrid_CellFormatting;
            SetupGrid();

            // الشاشة بتفتح الأول، والبيانات بتتجاب بعدها على خيط تاني.
            // أي فشل اتصال بيبقى بانر جوه الشاشة مع زرار إعادة المحاولة.
            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    await ApplyFiltersAsync();

                    if (IsDisposed)
                        return;

                    SetupFilters();

                    await RefreshSummaryCardsAsync();
                },
                "جارٍ تحميل المخزون...",
                "ucInventory.Load",
                retry: () => ucInventory_Load(this, EventArgs.Empty));
        }

        #region Setup

        private void SetupFilters()
        {
            _suppressFilterEvents = true;

            try
            {
            scbxClassification.Items.Clear();
            scbxBrand.Items.Clear();
            cmbInventoryStatus.Items.Clear();

            scbxClassification.Items.Add("كل التصنيفات");
            scbxClassification.Items.AddRange(_allParts
                .Select(part => part.CategoryName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .OrderBy(name => name)
                .Cast<object>()
                .ToArray());

            scbxBrand.Items.Add("كل الماركات");
            scbxBrand.Items.AddRange(_allParts
                .Select(part => part.BrandName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .OrderBy(name => name)
                .Cast<object>()
                .ToArray());

            cmbInventoryStatus.Items.AddRange(new object[]
            {
                "كل الحالات",
                "متوفر",
                "مخزون منخفض",
                "نفد المخزون"
            });

            scbxClassification.SelectedIndex = 0;
            scbxBrand.SelectedIndex = 0;
            cmbInventoryStatus.SelectedIndex = 0;
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }

        // حاوية الشاشة (كود بالكامل — مفيش اعتماد على أي ستايل من المصمم).
        private TableLayoutPanel _rootLayout;

        // صف الكروت: ٥ خلايا متساوية، كل كارت في خلية.
        private TableLayoutPanel _cardsRow;

        // شريط الفلاتر المفعّلة (شيبس) — صف في هيكل الشاشة.
        private Panel _chipsStrip;

        // هيدر الشاشة الجديد (عنوان + سطر فرعي + أزرار).
        private clsScreenHeader _header;

        /// <summary>
        /// بانل مش متضاف للشاشة: بنحط فيه كنترولات الديزاينر القديمة بعد ما تتشال
        /// من الشجرة. مش بياخد أي مساحة، والأزرار جواه بتفضل قابلة للـPerformClick.
        /// </summary>
        private readonly Panel _parking = new Panel { Size = new Size(1, 1) };

        private void Park(Control control)
        {
            if (control == null || control.Parent == _parking)
                return;

            _parking.Controls.Add(control);
        }

        // كروت الإحصائيات الجديدة.
        private clsStatCardView[] _statCards;

        private static clsStatCardView NewCard(string label, string icon, Color accent, string unit)
        {
            var card = new clsStatCardView { CardHeight = 112 };

            card.SetData(label, "—", unit, null, null, true, icon, accent);

            return card;
        }

        /// <summary>
        /// بينقل أرقام الكروت من اللابلز القديمة للكروت الجديدة.
        /// المصدر واحد (نفس اللابل اللي بيتحدث)، فمفيش منطق مكرر ومفيش احتمال اختلاف.
        /// </summary>
        private void SyncStatCards()
        {
            if (_statCards == null)
                return;

            SetCard(0, lblTotalParts?.Text, _totalMatchingParts > 0
                ? $"{_totalMatchingParts:N0} مطابق للبحث"
                : "إجمالي الأصناف المسجلة");

            SetCard(1, lblLowStock?.Text, "أقل من الحد الأدنى");
            SetCard(2, lblZeroStock?.Text, "محتاجة إعادة طلب فوراً");
            SetCard(3, lblDiedStock?.Text, "بدون حركة خلال ٩٠ يوم");
            SetCard(4, lblInventoryValue?.Text, "بسعر البيع");
        }

        private void SetCard(int index, string value, string hint)
        {
            if (_statCards == null || index < 0 || index >= _statCards.Length)
                return;

            clsStatCardView card = _statCards[index];

            if (card == null || card.IsDisposed)
                return;

            string label = index switch
            {
                0 => "إجمالي القطع",
                1 => "مخزون منخفض",
                2 => "مخزون صفر",
                3 => "مخزون ميت",
                _ => "قيمة المخزون"
            };

            string unit = index == 4 ? "ج.م" : index == 0 ? "قطعة" : "صنف";

            Color accent = index switch
            {
                0 => clsTheme.Primary,
                1 => clsTheme.WarningInk,
                2 => clsTheme.Danger,
                3 => clsTheme.SlateSoft,
                _ => clsTheme.SuccessInk
            };

            string icon = index switch
            {
                0 => "\u25A3",
                1 => "\u25B2",
                2 => "\u25CF",
                3 => "\u25A0",
                _ => "$"
            };

            card.SetData(label, value, unit, hint, null, true, icon, accent);
        }

        /// <summary>
        /// الشاشة بتبني بالكود بالكامل على هيكل clsScreenRows الواحد:
        /// هيدر (بارتفاعه التصميمي) / كروت / فلاتر / شيبس / جدول بياخد الباقي.
        /// الأبعاد بتتحسب من مساحة الشاشة مع حدود دنيا وقصوى، مش أرقام مطلقة.
        /// </summary>
        private void BuildRootLayout()
        {
            if (_rootLayout != null || sabraDataGridView1 == null)
                return;

            // الحاوية القديمة بتتشال خالص، وكل اللي جواها بيتنقل للحاوية الجديدة.
            Park(sabraTableLayoutPanel1);

            Control[] legacyCards = { pnlUnpaidInvoices, sabraPanel1, pnlLowStock, pnlNetProfit, pnlSales };

            // الكروت الجديدة (أيقونة + قيمة + تسمية + تلميح) بدل بانلات الديزاينر.
            // البانلات القديمة بتتشال من العرض وبياناتها لسه بتتحدث ونحن بنقرا منها.
            _statCards = new[]
            {
                NewCard("إجمالي القطع", "\u25A3", clsTheme.Primary, "قطعة"),
                NewCard("مخزون منخفض", "\u25B2", clsTheme.WarningInk, "صنف"),
                NewCard("مخزون صفر", "\u25CF", clsTheme.Danger, "صنف"),
                NewCard("مخزون ميت", "\u25A0", clsTheme.SlateSoft, "صنف"),
                NewCard("قيمة المخزون", "$", clsTheme.SuccessInk, "ج.م")
            };

            foreach (Control legacy in legacyCards)
            {
                if (legacy != null)
                    legacy.Visible = false;
            }

            _cardsRow = clsStatCards.Build(_statCards).Control;

            if (spnlDataGridViewOPtions != null)
            {
                spnlDataGridViewOPtions.Dock = DockStyle.Fill;
                spnlDataGridViewOPtions.Margin = new Padding(0);
            }

            sabraDataGridView1.Dock = DockStyle.Fill;
            sabraDataGridView1.Margin = new Padding(0);

            // شريط الشيبس بيتعمل هنا عشان يبقى صف في الهيكل من الأول.
            _chipsStrip = clsActiveFilters.CreateStrip();
            _chipsStrip.Dock = DockStyle.Fill;
            _chipsStrip.Margin = new Padding(0);

            // الهيدر الجديد: عنوان + سطر فرعي + أزرار الإجراءات (ارتفاع ٦٤).
            // الأزرار القديمة بتتنادى عن طريق PerformClick، فكل الصلاحيات
            // والمنطق القديم شغال زي ما هو.
            _header = clsScreenHeader.Build(
                "قائمة المخزون",
                "آخر تحديث " + DateTime.Now.ToString("HH:mm"),
                clsScreenHeaderAction.Primary("إضافة قطعة", () => sbtnAddPart?.PerformClick()),
                clsScreenHeaderAction.Success("تصدير Excel", () => sbtnExportAsExcel?.PerformClick()),
                clsScreenHeaderAction.Neutral("طباعة", () => sbtnPrint?.PerformClick()));

            // الهيدر القديم بيتشال من العرض — أزراره بتفضل عايشة للـPerformClick.
            // الهيدر القديم بيتشال من الشجرة خالص: مخفي بس كان لسه محجوز بمقاسه
            // القديم (١٦٢٨) وبيأثر على حسابات الحاوية. أزراره بتفضل عايشة للـPerformClick.
            Park(spnlTopPanel);

            _rootLayout = clsScreenRows.Build(this)
                .AddRow(_header.Control, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .Cards(_cardsRow)
                .Filters(spnlDataGridViewOPtions)
                .Chips(_chipsStrip)
                .Grid(sabraDataGridView1)
                .Apply();
        }

        private void SetupGrid()
        {
            sabraDataGridView1.AutoGenerateColumns = false;

            // شكل الجريد زي المواصفات: هيدر ٤٤ من غير لف، صف ٤٢،
            // وعروض الأعمدة ثابتة مع سكرول أفقي بدل ما العناوين تتقطع.
            sabraDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            sabraDataGridView1.ColumnHeadersHeight = 44;
            sabraDataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            sabraDataGridView1.ColumnHeadersDefaultCellStyle.Font = clsTheme.FontExact(11F, FontStyle.Bold);
            sabraDataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            sabraDataGridView1.AllowUserToResizeColumns = true;
            sabraDataGridView1.DefaultCellStyle.Font = clsTheme.Type.GridCell;
            sabraDataGridView1.RowTemplate.Height = 42;
            sabraDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            sabraDataGridView1.ScrollBars = ScrollBars.Both;

            sabraDataGridView1.DataSource = _bindingSource;

            sabraDataGridView1.AllowUserToAddRows = false;

            // أول ما المستخدم ينزل لآخر الجدول بنجيب الصفحة اللي بعدها.
            sabraDataGridView1.Scroll += (_, _) => LoadNextPageIfNeeded();
            sabraDataGridView1.AllowUserToDeleteRows = false;
            sabraDataGridView1.ReadOnly = true;
            sabraDataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            sabraDataGridView1.MultiSelect = false;

            sabraDataGridView1.CellContentClick -=
                sabraDataGridView1_CellContentClick;

            sabraDataGridView1.CellContentClick +=
                sabraDataGridView1_CellContentClick;
        }

        private void SetupGridColumns()
        {
            sabraDataGridView1.Columns.Clear();

            sabraDataGridView1.Columns.Add(
                CreateTextColumn(
                    "Barcode",
                    "Barcode",
                    "الباركود",
                    12F));

            sabraDataGridView1.Columns.Add(
                CreateTextColumn(
                    "TechnicalNumber",
                    "TechnicalNumber",
                    "الرقم الفني",
                    12F));

            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PartName",
                    DataPropertyName = "PartName",
                    HeaderText = "اسم القطعة",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 24F,
                    MinimumWidth = 120
                });

            // بند ٦٥: التصنيف والماركة في عمود واحد بدل عمودين.
            // القيمتين بيتجمعوا في حدث CellFormatting.
            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "CategoryBrand",
                    DataPropertyName = "CategoryName",
                    HeaderText = "التصنيف / الماركة",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 20F,
                    MinimumWidth = 160
                });

            sabraDataGridView1.Columns.Add(
                CreateTextColumn(
                    "CurrentStock",
                    "CurrentStock",
                    "الكمية",
                    9F));

            sabraDataGridView1.Columns.Add(
                CreateTextColumn(
                    "MinLimit",
                    "MinLimit",
                    "الحد الأدنى",
                    9F));

            sabraDataGridView1.Columns.Add(
                CreateTextColumn(
                    "SellingPrice",
                    "SellingPrice",
                    "سعر البيع",
                    11F));

            sabraDataGridView1.Columns["SellingPrice"].DefaultCellStyle.Format = "N2";

            // بند ٦٥: الأزرار التلاتة أيقونات صغيرة بعرض ثابت بدل نص طويل بياكل الجدول.
            sabraDataGridView1.Columns.Add(CreateIconColumn("btnView", "\u25C9", "عرض"));
            sabraDataGridView1.Columns.Add(CreateIconColumn("btnEdit", "\u270E", "تعديل"));
            sabraDataGridView1.Columns.Add(CreateIconColumn("btnMovement", "\u21C4", "تسوية"));

            // عروض الأعمدة من ملف المواصفات — النص المرن (اسم القطعة/التصنيف) بيفضل مرن.
            SetColumnWidth("Barcode", 176);
            SetColumnWidth("TechnicalNumber", 132);
            SetColumnWidth("CurrentStock", 88);
            SetColumnWidth("MinLimit", 118);
            SetColumnWidth("SellingPrice", 124);
        }

        /// <summary>عرض ثابت لعمود (مع حد أدنى معقول) عشان العنوان ما يتلفّش.</summary>
        private void SetColumnWidth(string columnName, int width)
        {
            if (sabraDataGridView1.Columns[columnName] is not DataGridViewColumn column)
                return;

            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = width;
            column.MinimumWidth = Math.Min(width, 80);
        }

        /// <summary>عمود زرار بشكل أيقونة صغيرة بعرض ثابت (بند ٦٥).</summary>
        private static DataGridViewButtonColumn CreateIconColumn(string name, string icon, string tooltip)
        {
            var column = new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = string.Empty,
                Text = icon,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 40,
                MinimumWidth = 36,
                Resizable = DataGridViewTriState.False
            };

            column.CellTemplate.ToolTipText = tooltip;

            return column;
        }

        private DataGridViewTextBoxColumn CreateTextColumn(
            string name,
            string dataPropertyName,
            string headerText,
            float fillWeight = 10F)
        {
            // كل الأعمدة Fill بأوزان، فمفيش سكرول أفقي ومفيش عمود بيتقص.
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = dataPropertyName,
                HeaderText = headerText,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = fillWeight,
                MinimumWidth = 70
            };
        }

        private DataGridViewButtonColumn CreateButtonColumn(
            string name,
            string headerText,
            string text)
        {
            return new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = headerText,
                Text = text,
                UseColumnTextForButtonValue = true,
                AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells
            };
        }

        #endregion

        #region Data

        private void LoadInventory()
        {
            clsBusy.Begin(this);

            try
            {
                LoadInventoryCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private void LoadInventoryCore()
        {
            // أول صفحة بس: الشاشة مش بتحمّل كل المخزون في الذاكرة.
            ApplyFilters();
        }

        /// <summary>
        /// بيبني الاستعلام من الفلاتر الحالية، وبيجيب أول صفحة منه من الداتابيز.
        /// كل تغيير في البحث أو الفلاتر بيمرّ من هنا، فأول صفحة دايمًا مطابقة للفلاتر.
        /// </summary>
        private void ApplyFilters() => _ = ApplyFiltersAsync();

        /// <summary>
        /// البحث بيجيب النتيجة على خيط تاني والربط بيتعمل على خيط الواجهة،
        /// فالواجهة مايتجمّدش أثناء الاستعلام.
        /// </summary>
        private async Task ApplyFiltersAsync()
        {
            if (_suppressFilterEvents)
                return;

            _query = BuildQueryFromUI();

            var query = _query;

            var result = await clsBusy.FetchAsync(() => _inventoryBusiness.SearchPaged(
                keyword: query.Keyword,
                categoryID: query.CategoryID,
                brandID: query.BrandID,
                stockFilter: query.StockFilter,
                pageNumber: 1,
                pageSize: PageSize));

            if (IsDisposed)
                return;

            _allParts.Clear();
            _currentPage = 1;

            if (result == null || !result.Success)
            {
                _totalMatchingParts = 0;

                // الجدول بيتفضّى بدل ما يفضل فيه نتايج الاستعلام القديم.
                BindParts();

                MessageBox.Show(result?.Message ?? "تعذر تحميل المخزون", "تعذر البحث",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                UpdateResultCount(0);
                _activeFilters?.Refresh();

                return;
            }

            _allParts.AddRange(result.Data.Items ?? new List<InventoryItem>());
            _totalMatchingParts = result.Data.TotalCount;

            BindParts();

            UpdateResultCount(_allParts.Count);

            _activeFilters?.Refresh();
        }

        private InventoryQuery BuildQueryFromUI()
        {
            var query = new InventoryQuery
            {
                Keyword = stxbxSearch?.Text?.Trim() ?? string.Empty
            };

            // التصنيف والماركة بيتحولوا لمعرّفات من الأصناف المحمّلة،
            // ولو القيمة مش موجودة في الصفحة الحالية بنسيب المعرّف اللي اتخزن قبل كده.
            string? category = scbxClassification?.SelectedIndex > 0
                ? scbxClassification.SelectedItem?.ToString()
                : null;

            if (!string.IsNullOrWhiteSpace(category))
            {
                query.CategoryID = _allParts
                    .FirstOrDefault(part => part.CategoryName == category)?.CategoryID
                    ?? _query.CategoryID;
            }

            string? brand = scbxBrand?.SelectedIndex > 0
                ? scbxBrand.SelectedItem?.ToString()
                : null;

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query.BrandID = _allParts
                    .FirstOrDefault(part => part.BrandName == brand)?.BrandID
                    ?? _query.BrandID;
            }

            query.StockFilter = cmbInventoryStatus?.SelectedItem?.ToString() switch
            {
                "نفد المخزون" => "zero",
                "مخزون منخفض" => "low",
                _ => null
            };

            return query;
        }

        /// <summary>بيربط نفس القايمة المحمّلة بالجدول (مش نسخة منها) عشان الإضافة تبان.</summary>
        private void BindParts()
        {
            _bindingSource.DataSource = _allParts;
            _bindingSource.ResetBindings(false);
        }

        /// <summary>بيجيب الصفحة اللي بعدها بنفس استعلام الصفحة الأولى.</summary>
        private void LoadNextPageIfNeeded()
        {
            if (_loadingNextPage || _allParts.Count >= _totalMatchingParts)
                return;

            if (sabraDataGridView1.Rows.Count == 0)
                return;

            int lastVisible = sabraDataGridView1.FirstDisplayedScrollingRowIndex +
                              sabraDataGridView1.DisplayedRowCount(false);

            if (lastVisible < sabraDataGridView1.Rows.Count - 3)
                return;

            _loadingNextPage = true;

            try
            {
                var result = _inventoryBusiness.SearchPaged(
                    keyword: _query.Keyword,
                    categoryID: _query.CategoryID,
                    brandID: _query.BrandID,
                    stockFilter: _query.StockFilter,
                    pageNumber: _currentPage + 1,
                    pageSize: PageSize);

                if (result == null || !result.Success || result.Data.Items == null ||
                    result.Data.Items.Count == 0)
                    return;

                _currentPage++;
                _allParts.AddRange(result.Data.Items);
                _totalMatchingParts = result.Data.TotalCount;

                BindParts();

                UpdateResultCount(_allParts.Count);
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucInventory.LoadNextPageIfNeeded");
            }
            finally
            {
                _loadingNextPage = false;
            }
        }

        /// <summary>
        /// كروت فوق الشاشة (إجمالي القطع، مخزون منخفض، مخزون صفر) كانت أرقام ثابتة
        /// في الديزاينر (1 و20000 و22) ومبتتحسبش من الداتابيز أبداً.
        /// </summary>
        private void RefreshSummaryCards() => _ = RefreshSummaryCardsAsync();

        private async Task RefreshSummaryCardsAsync()
        {
            // استعلام واحد للثلاث أرقام بدل ٣ رحلات للداتابيز مع كل فتح أو بحث.
            var summary = await clsBusy.FetchAsync(() => _inventoryBusiness.GetStockSummary());

            if (IsDisposed)
                return;

            if (lblTotalParts != null)
                lblTotalParts.Text = summary.Success
                    ? summary.Data.Total.ToString("N0")
                    : _totalMatchingParts.ToString("N0");

            if (lblLowStock != null)
                lblLowStock.Text = summary.Success ? summary.Data.Low.ToString("N0") : "-";

            if (lblZeroStock != null)
                lblZeroStock.Text = summary.Success ? summary.Data.Zero.ToString("N0") : "-";

            SyncStatCards();
        }

        /// <summary>
        /// بحث في الداتابيز كلها (مش في الصفحة المحمّلة بس).
        /// بيتنادى من زرار «بحث» أو Enter في خانة البحث.
        /// </summary>
        private void SearchFromDatabase()
        {
            ApplyFilters();

            RefreshSummaryCards();
        }

        #endregion

        #region Filters

        /// <summary>
        /// معاينة محلية سريعة أثناء الكتابة: بتبيّن المطابق من الصفحة المحمّلة
        /// لحد ما البحث في الداتابيز يرجع بالنتيجة الكاملة.
        /// </summary>
        private void PreviewLocalMatches()
        {
            string searchText = stxbxSearch?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(searchText))
            {
                BindParts();
                UpdateResultCount(_allParts.Count);

                return;
            }

            var preview = _allParts
                .Where(part =>
                    ContainsText(part.PartName, searchText) ||
                    ContainsText(part.Barcode, searchText) ||
                    ContainsText(part.TechnicalNumber, searchText))
                .ToList();

            _bindingSource.DataSource = preview;
            _bindingSource.ResetBindings(false);

            UpdateResultCount(preview.Count);
        }

        /// <summary>
        /// شريط صغير بين صف الفلاتر والجدول بيعرض الفلاتر الشغالة،
        /// وكل واحد بيتشال لوحده من غير ما المستخدم يفتح القوايم تاني.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || _chipsStrip == null || sabraDataGridView1 == null)
                return;

            // الشريط اتعمل في BuildRootLayout وبقى صف في الهيكل.
            Panel strip = _chipsStrip;

            _activeFilters = clsActiveFilters
                .Attach(strip, ApplyFilters)
                .Add("بحث",
                    () => stxbxSearch.Text.Trim(),
                    () => stxbxSearch.Text = string.Empty)
                .Add("التصنيف",
                    () => scbxClassification.SelectedIndex > 0 ? scbxClassification.Text : string.Empty,
                    () => scbxClassification.SelectedIndex = 0)
                .Add("الماركة",
                    () => scbxBrand.SelectedIndex > 0 ? scbxBrand.Text : string.Empty,
                    () => scbxBrand.SelectedIndex = 0)
                .Add("الحالة",
                    () => cmbInventoryStatus.SelectedIndex > 0 ? cmbInventoryStatus.Text : string.Empty,
                    () => cmbInventoryStatus.SelectedIndex = 0);
        }

        private bool ContainsText(
            string source,
            string searchText)
        {
            return source?.IndexOf(
                searchText,
                StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void ResetFilters()
        {
            // منغير كل فلتر لوحده عشان ما يتعملش طلب للداتابيز مع كل كنترول.
            _suppressFilterEvents = true;

            try
            {
                stxbxSearch.Clear();

                scbxClassification.SelectedIndex = 0;
                scbxBrand.SelectedIndex = 0;
                cmbInventoryStatus.SelectedIndex = 0;
            }
            finally
            {
                _suppressFilterEvents = false;
            }

            ApplyFilters();
        }

        /// <summary>
        /// بيعرض المعروض من المطابق. لو المطابق أكتر من الصفحة المحمّلة،
        /// المستخدم بيدوس «بحث» عشان يجيب من الداتابيز كلها.
        /// </summary>
        /// <summary>
        /// كارت «إجمالي القطع» بيعرض إجمالي المخزون من استعلامه هو، ومش بيتكتب عليه
        /// عدد نتائج البحث (قبل كده كان الملصق الواحد بياخد قيمتين مختلفتين).
        /// عدد النتائج بيتعرض في تلميح على نفس الكارت.
        /// </summary>
        private void UpdateResultCount(int count)
        {
            if (lblTotalParts == null)
                return;

            _lastResultCount = count;

            string text = _totalMatchingParts > 0 && count < _totalMatchingParts
                ? $"المعروض {count:N0} من {_totalMatchingParts:N0} نتيجة مطابقة"
                : $"{count:N0} نتيجة مطابقة";

            _resultToolTip.SetToolTip(lblTotalParts, text);
            _resultToolTip.SetToolTip(_cardsRow, text);
        }

        #endregion

        #region Filter Events

        private void stxbxSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            if (_suppressFilterEvents)
                return;

            // معاينة فورية من المحمّل، والبحث في الداتابيز بعد ما الكتابة تهدى.
            PreviewLocalMatches();

            string keyword = stxbxSearch.Text.Trim();

            _searchTimer.Stop();

            // حرف واحد مش مستاهل ضربة للداتابيز، لكن مسح الخانة لازم يرجّع القايمة كلها.
            if (keyword.Length >= 2 || keyword.Length == 0)
                _searchTimer.Start();
        }

        private void scbxClassification_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_suppressFilterEvents)
                return;

            ApplyFilters();
        }

        private void scbxBrand_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_suppressFilterEvents)
                return;

            ApplyFilters();
        }

        private void cmbInventoryStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_suppressFilterEvents)
                return;

            ApplyFilters();
        }

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            SearchFromDatabase();
        }

        private void scbtnDeleteFilters_Click(
            object sender,
            EventArgs e)
        {
            ResetFilters();
        }

        #endregion

        #region Grid Actions

        private void sabraDataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName =
                sabraDataGridView1.Columns[e.ColumnIndex].Name;

            if (columnName != "btnView" &&
                columnName != "btnEdit" &&
                columnName != "btnMovement")
                return;

            if (sabraDataGridView1.Rows[e.RowIndex].DataBoundItem
                is not InventoryItem part)
                return;

            switch (columnName)
            {
                case "btnView":

                    ShowPartDetails(part);
                    break;

                case "btnEdit":

                    EditPart(part);
                    break;

                case "btnMovement":

                    ShowPartMovement(part);
                    break;
            }
        }

        private void ShowPartDetails(InventoryItem part)
        {
            MessageBox.Show($"اسم القطعة: {part.PartName}\n" +
                $"الباركود: {part.Barcode}\n" +
                $"الرقم الفني: {part.TechnicalNumber}\n" +
                $"التصنيف: {part.CategoryName}\n" +
                $"الماركة: {part.BrandName}\n" +
                $"المورد: {part.SupplierName}\n" +
                $"الوحدة: {part.UnitName}\n" +
                $"الكمية: {part.CurrentStock}\n" +
                $"الحد الأدنى: {part.MinLimit}\n" +
                $"سعر الشراء: {part.PurchasePrice:N2}\n" +
                $"سعر البيع: {part.SellingPrice:N2}\n" +
                $"ملاحظات: {part.Notes}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EditPart(InventoryItem part)
        {
            using var form = new Form
            {
                Text = "تعديل بيانات القطعة",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 440,
                Height = 300,
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 5
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            var nameBox = new TextBox { Text = part.PartName, Dock = DockStyle.Fill };
            var barcodeBox = new TextBox { Text = part.Barcode, Dock = DockStyle.Fill };
            var technicalBox = new TextBox { Text = part.TechnicalNumber, Dock = DockStyle.Fill };
            var minLimitBox = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 1000000,
                Value = Math.Min(part.MinLimit, 1000000),
                Dock = DockStyle.Left
            };

            clsTableLayoutSafe.Place(layout, new Label { Text = "اسم القطعة", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            clsTableLayoutSafe.Place(layout, nameBox, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الباركود", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            clsTableLayoutSafe.Place(layout, barcodeBox, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الرقم الفني", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            clsTableLayoutSafe.Place(layout, technicalBox, 1, 2);
            clsTableLayoutSafe.Place(layout, new Label { Text = "حد المخزون الأدنى", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            clsTableLayoutSafe.Place(layout, minLimitBox, 1, 3);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };
            var saveButton = new Button { Text = "حفظ", Width = 90, DialogResult = DialogResult.None };
            var cancelButton = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(saveButton);
            buttons.Controls.Add(cancelButton);
            clsTableLayoutSafe.Place(layout, buttons, 0, 4);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancelButton;

            saveButton.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    // تحقق من خانة: تنبيه جنب الخانة نفسها مش رسالة خطأ.
                    SabraToast.Warning(form, "اسم القطعة مطلوب.");
                    nameBox.Focus();
                    return;
                }

                var latest = _inventoryBusiness.GetByID(part.PartID);
                if (!latest.Success || latest.Data == null)
                {
                    MessageBox.Show(latest.Message, "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                latest.Data.PartName = nameBox.Text.Trim();
                latest.Data.Barcode = string.IsNullOrWhiteSpace(barcodeBox.Text) ? null : barcodeBox.Text.Trim();
                latest.Data.TechnicalNumber = string.IsNullOrWhiteSpace(technicalBox.Text) ? null : technicalBox.Text.Trim();
                latest.Data.MinLimit = (int)minLimitBox.Value;

                var updateResult = _inventoryBusiness.UpdatePart(latest.Data);
                if (!updateResult.Success)
                {
                    MessageBox.Show(updateResult.Message, "تعذر تحديث القطعة",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadInventory();
                ApplyFilters();
            }
        }

        private void ShowPartMovement(InventoryItem part)
        {
            using var form = new Form
            {
                Text = "تسوية المخزون",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 420,
                Height = 220,
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 3
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

            var stockBox = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 1000000,
                Value = Math.Min(part.CurrentStock, 1000000),
                Dock = DockStyle.Left
            };
            var reasonBox = new TextBox { Dock = DockStyle.Fill };
            var saveButton = new Button { Text = "حفظ التسوية", Width = 110 };
            var cancelButton = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(saveButton);
            buttons.Controls.Add(cancelButton);

            clsTableLayoutSafe.Place(layout, new Label { Text = "الرصيد الجديد", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            clsTableLayoutSafe.Place(layout, stockBox, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "سبب التسوية", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            clsTableLayoutSafe.Place(layout, reasonBox, 1, 1);
            clsTableLayoutSafe.Place(layout, buttons, 0, 2);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancelButton;

            saveButton.Click += (_, _) =>
            {
                var result = _inventoryBusiness.AdjustStock(
                    part.PartID, (int)stockBox.Value, reasonBox.Text);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "تعذر تسوية المخزون",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SabraToast.Success(this, result.Message);
                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadInventory();
                ApplyFilters();
            }
        }

        #endregion

        #region Buttons

        private void sbtnAddPart_Click(
            object sender,
            EventArgs e)
        {
            using var form = new Form
            {
                Text = "إضافة قطعة",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized
            };
            form.Controls.Add(new ucAddPart { Dock = DockStyle.Fill });
            form.ShowDialog(this);
            LoadInventory();
            SetupFilters();
            ApplyFilters();
        }


        #endregion


        private void sbtnPrint_Click(
    object sender,
    EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(
                sabraDataGridView1,
                "تقرير المخزون");
        }
        private void sbtnExportAsExcel_Click(
    object sender,
    EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                sabraDataGridView1,
                "Inventory",
                "المخزون");
        }

        /// <summary>تعبئة عمود «التصنيف / الماركة» من التصنيف والماركة.</summary>
        private void InventoryGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (sabraDataGridView1.Columns[e.ColumnIndex].Name != "CategoryBrand")
                return;

            if (sabraDataGridView1.Rows[e.RowIndex].DataBoundItem is not InventoryItem item)
                return;

            string category = item.CategoryName ?? string.Empty;
            string brand = item.BrandName ?? string.Empty;

            e.Value = string.IsNullOrWhiteSpace(brand)
                ? category
                : string.IsNullOrWhiteSpace(category)
                    ? brand
                    : $"{category} / {brand}";

            e.FormattingApplied = true;
        }
    }

}