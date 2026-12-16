using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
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
            LoadInventory();
            ApplyFilters();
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
            clsFilterRow.Build(spnlDataGridViewOPtions);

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

        private void ucInventory_Load(object sender, EventArgs e)
        {
            SetupGridColumns();

            // عمود «التصنيف / الماركة» بيتعبّى من القيمتين.
            sabraDataGridView1.CellFormatting -= InventoryGrid_CellFormatting;
            sabraDataGridView1.CellFormatting += InventoryGrid_CellFormatting;
            SetupGrid();
            LoadInventory();
            SetupFilters();
            ApplyFilters();
        }

        #region Setup

        private void SetupFilters()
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

        // حاوية الشاشة (كود بالكامل — مفيش اعتماد على أي ستايل من المصمم).
        private TableLayoutPanel _rootLayout;

        // صف الكروت: ٥ خلايا متساوية، كل كارت في خلية.
        private TableLayoutPanel _cardsRow;

        /// <summary>
        /// الشاشة بتتبني بالكود بالكامل:
        /// الهيدر Dock = Top بره الحاوية، وجوه الحاوية ٤ صفوف:
        /// كروت (Absolute بارتفاع أطول كارت + هوامشه) / فلاتر (AutoSize) /
        /// شيبس (Absolute ٣٤) / جدول (الباقي). الحاوية القديمة بتتشال من الشاشة.
        /// </summary>
        private void BuildRootLayout()
        {
            if (_rootLayout != null || sabraDataGridView1 == null)
                return;

            // الحاوية القديمة بتتشال خالص، وكل اللي جواها بيتنقل للحاوية الجديدة.
            if (sabraTableLayoutPanel1 != null)
                Controls.Remove(sabraTableLayoutPanel1);

            Control[] cards = { pnlUnpaidInvoices, sabraPanel1, pnlLowStock, pnlNetProfit, pnlSales };

            int tallest = 0;

            foreach (Control card in cards)
            {
                if (card != null)
                    tallest = Math.Max(tallest, card.Height);
            }

            if (tallest <= 0)
                tallest = clsMetrics.StatCardHeight;

            var cardMargin = new Padding(8);

            // صف الكروت: ٥ أعمدة متساوية.
            _cardsRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                // FixedSize صريحة: أي كنترول لازم يتحط في خلية موجودة،
                // فمفيش أعمدة بتتضاف لوحدها وبتضاعف الشبكة.
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                ColumnCount = cards.Length,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            for (int i = 0; i < _cardsRow.ColumnCount; i++)
                _cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / _cardsRow.ColumnCount));

            _cardsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            int column = 0;

            foreach (Control card in cards)
            {
                if (card == null)
                    continue;

                if (card.Parent != null)
                    card.Parent.Controls.Remove(card);

                card.Dock = DockStyle.Fill;
                card.Margin = cardMargin;

                _cardsRow.Controls.Add(card, column, 0);
                column++;
            }

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // كروت: ارتفاع أطول كارت + هوامشه.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, tallest + cardMargin.Vertical));
            // فلاتر: على قد محتواها.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // شريط الفلاتر المفعّلة.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsMetrics.ChipRowHeight));
            // الجدول: بياخد الباقي كله.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            if (spnlDataGridViewOPtions != null)
            {
                if (spnlDataGridViewOPtions.Parent != null)
                    spnlDataGridViewOPtions.Parent.Controls.Remove(spnlDataGridViewOPtions);

                spnlDataGridViewOPtions.Dock = DockStyle.Fill;
                spnlDataGridViewOPtions.Margin = clsMetrics.Row;
            }

            if (sabraDataGridView1.Parent != null)
                sabraDataGridView1.Parent.Controls.Remove(sabraDataGridView1);

            sabraDataGridView1.Dock = DockStyle.Fill;
            sabraDataGridView1.Margin = new Padding(0);

            _rootLayout.Controls.Add(_cardsRow, 0, 0);

            if (spnlDataGridViewOPtions != null)
                _rootLayout.Controls.Add(spnlDataGridViewOPtions, 0, 1);

            _rootLayout.Controls.Add(sabraDataGridView1, 0, 3);

            // الهيدر بره الحاوية فوق.
            if (spnlTopPanel != null)
            {
                if (spnlTopPanel.Parent != null)
                    spnlTopPanel.Parent.Controls.Remove(spnlTopPanel);

                spnlTopPanel.Dock = DockStyle.Top;
                spnlTopPanel.Margin = new Padding(0);
            }

            Controls.Add(_rootLayout);

            if (spnlTopPanel != null)
            {
                Controls.Add(spnlTopPanel);
                spnlTopPanel.BringToFront();
            }
        }

        private void SetupGrid()
        {
            sabraDataGridView1.AutoGenerateColumns = false;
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
                    MinimumWidth = 110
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
            var result = _inventoryBusiness.SearchPaged(pageNumber: 1, pageSize: PageSize);

            _allParts.Clear();

            if (!result.Success)
            {
                _bindingSource.DataSource = _allParts;
                MessageBox.Show(result.Message, "تعذر تحميل المخزون",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _allParts.AddRange(result.Data.Items);
            _totalMatchingParts = result.Data.TotalCount;
            _currentPage = 1;

            RefreshSummaryCards();
        }

        /// <summary>بيجيب الصفحة اللي بعدها لما المستخدم يوصل لآخر الجدول.</summary>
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
                    pageNumber: _currentPage + 1, pageSize: PageSize);

                if (!result.Success || result.Data.Items.Count == 0)
                    return;

                _currentPage++;
                _allParts.AddRange(result.Data.Items);
                _bindingSource.ResetBindings(false);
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
        private void RefreshSummaryCards()
        {
            // استعلام واحد للثلاث أرقام بدل ٣ رحلات للداتابيز مع كل فتح أو بحث.
            var summary = _inventoryBusiness.GetStockSummary();

            if (lblTotalParts != null)
                lblTotalParts.Text = summary.Success
                    ? summary.Data.Total.ToString("N0")
                    : _totalMatchingParts.ToString("N0");

            if (lblLowStock != null)
                lblLowStock.Text = summary.Success ? summary.Data.Low.ToString("N0") : "-";

            if (lblZeroStock != null)
                lblZeroStock.Text = summary.Success ? summary.Data.Zero.ToString("N0") : "-";
        }

        /// <summary>
        /// بحث في الداتابيز كلها (مش في الصفحة المحمّلة بس).
        /// بيتنادى من زرار «بحث» أو Enter في خانة البحث.
        /// </summary>
        private void SearchFromDatabase()
        {
            var result = _inventoryBusiness.SearchPaged(
                keyword: stxbxSearch.Text.Trim(),
                pageNumber: 1,
                pageSize: PageSize);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر البحث",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _allParts.Clear();
            _allParts.AddRange(result.Data.Items);
            _totalMatchingParts = result.Data.TotalCount;

            SetupFilters();
            ApplyFilters();
            RefreshSummaryCards();
        }

        #endregion

        #region Filters

        private void ApplyFilters()
        {
            IEnumerable<InventoryItem> filteredData = _allParts;

            string searchText = stxbxSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredData = filteredData.Where(part =>
                    ContainsText(part.PartName, searchText) ||
                    ContainsText(part.Barcode, searchText) ||
                    ContainsText(part.TechnicalNumber, searchText));
            }

            string selectedCategory =
                scbxClassification.SelectedItem?.ToString();

            if (!string.IsNullOrWhiteSpace(selectedCategory) &&
                selectedCategory != "كل التصنيفات")
            {
                filteredData = filteredData.Where(part =>
                    part.CategoryName == selectedCategory);
            }

            string selectedBrand =
                scbxBrand.SelectedItem?.ToString();

            if (!string.IsNullOrWhiteSpace(selectedBrand) &&
                selectedBrand != "كل الماركات")
            {
                filteredData = filteredData.Where(part =>
                    part.BrandName == selectedBrand);
            }

            string selectedStatus =
                cmbInventoryStatus.SelectedItem?.ToString();

            filteredData = selectedStatus switch
            {
                "نفد المخزون" =>
                    filteredData.Where(part => part.CurrentStock == 0),

                "مخزون منخفض" =>
                    filteredData.Where(part =>
                        part.CurrentStock > 0 &&
                        part.CurrentStock <= part.MinLimit),

                "متوفر" =>
                    filteredData.Where(part =>
                        part.CurrentStock > part.MinLimit),

                _ => filteredData
            };

            var result = filteredData.ToList();

            _bindingSource.DataSource = result;

            UpdateResultCount(result.Count);

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط صغير بين صف الفلاتر والجدول بيعرض الفلاتر الشغالة،
        /// وكل واحد بيتشال لوحده من غير ما المستخدم يفتح القوايم تاني.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || _rootLayout == null || sabraDataGridView1 == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            // شريط الفلاتر المفعّلة في صفه (الصف التالت: 0 كروت، 1 فلاتر، 2 شيبس، 3 جدول).
            _rootLayout.SetColumnSpan(strip, Math.Max(1, _rootLayout.ColumnCount));
            _rootLayout.Controls.Add(strip, 0, 2);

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
            stxbxSearch.Clear();

            scbxClassification.SelectedIndex = 0;
            scbxBrand.SelectedIndex = 0;
            cmbInventoryStatus.SelectedIndex = 0;

            ApplyFilters();
        }

        /// <summary>
        /// بيعرض المعروض من المطابق. لو المطابق أكتر من الصفحة المحمّلة،
        /// المستخدم بيدوس «بحث» عشان يجيب من الداتابيز كلها.
        /// </summary>
        private void UpdateResultCount(int count)
        {
            if (lblTotalParts != null && _totalMatchingParts > 0 && count < _totalMatchingParts)
                lblTotalParts.Text = $"{count:N0} / {_totalMatchingParts:N0}";
            else if (lblTotalParts != null)
                lblTotalParts.Text = _totalMatchingParts.ToString("N0");
        }

        #endregion

        #region Filter Events

        private void stxbxSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();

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
            ApplyFilters();
        }

        private void scbxBrand_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbInventoryStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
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

            layout.Controls.Add(new Label { Text = "اسم القطعة", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(nameBox, 1, 0);
            layout.Controls.Add(new Label { Text = "الباركود", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            layout.Controls.Add(barcodeBox, 1, 1);
            layout.Controls.Add(new Label { Text = "الرقم الفني", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            layout.Controls.Add(technicalBox, 1, 2);
            layout.Controls.Add(new Label { Text = "حد المخزون الأدنى", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            layout.Controls.Add(minLimitBox, 1, 3);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };
            var saveButton = new Button { Text = "حفظ", Width = 90, DialogResult = DialogResult.None };
            var cancelButton = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(saveButton);
            buttons.Controls.Add(cancelButton);
            layout.Controls.Add(buttons, 0, 4);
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

            layout.Controls.Add(new Label { Text = "الرصيد الجديد", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(stockBox, 1, 0);
            layout.Controls.Add(new Label { Text = "سبب التسوية", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            layout.Controls.Add(reasonBox, 1, 1);
            layout.Controls.Add(buttons, 0, 2);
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