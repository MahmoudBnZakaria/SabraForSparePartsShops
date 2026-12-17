using Sabra.DataLayer;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucExpenses : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadExpenses();
        }

        #region Fields

        private readonly clsExpenseBusiness _expenseBusiness =
            new clsExpenseBusiness();

        private readonly clsEmployeeBusiness _employeeBusiness =
            new clsEmployeeBusiness();

        // الفترة اللي البيانات المعروضة بتخصها فعلاً. لو تحميل جديد فشل،
        // الفلاتر بترجع للفترة دي بدل ما تاريخ جديد يبان فوق أرقام قديمة.
        private DateTime? _shownFrom;
        private DateTime? _shownTo;

        private bool _restoringRange;

        private List<Expense> _expenses =
            new List<Expense>();

        private List<ExpenseCategory> _categories =
            new List<ExpenseCategory>();

        private List<PaymentMethod> _paymentMethods =
            new List<PaymentMethod>();

        private List<Employee> _employees =
            new List<Employee>();

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;



        #endregion


        #region Constructor

        public ucExpenses()
        {
            InitializeComponent();

            // صف الفلاتر في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(spnlDataGridViewOPtions);

            // التعليقين كانوا فوق بعض في كارت المخزون المنخفض.
            clsCardLayout.StackPair(pnlLowStock, lblLowStockPartsDisc, lblReleaseFees);

            // الحاوية الأول، وإلا شريط الفلاتر المفعّلة بيتعمل ومحدش بيحطه في مكانه.
            BuildShell();

            AttachActiveFilters();

            Load += ucExpenses_Load;

            btnSearch.Click +=
                btnSearch_Click;

            smbxPeriod.SelectedIndexChanged +=
                smbxPeriod_SelectedIndexChanged;

            cmbClassification.SelectedIndexChanged +=
                cmbClassification_SelectedIndexChanged;
        }

        #endregion


        #region Load

        private void ucExpenses_Load(
            object sender,
            EventArgs e)
        {
            SetupScreen();
        }


        private void SetupScreen()
        {
            SetupPeriodFilter();

            SetupGrid();

            LoadCategories();

            LoadPaymentMethods();

            LoadEmployees();

            dtpFrom.Value =
                DateTime.Today.AddDays(-30);

            dtpTo.Value =
                DateTime.Today;

            smbxPeriod.SelectedIndex =
                0;

            LoadExpenses();
        }

        #endregion


        #region Categories

        private void LoadCategories()
        {
            var result =
                _expenseBusiness
                    .GetCategories();


            if (!result.Success)
            {
                ShowError(
                    result.Message);

                return;
            }


            _categories =
                result.Data ??
                new List<ExpenseCategory>();


            cmbClassification.Items.Clear();


            cmbClassification.Items.Add(
                new ExpenseCategory
                {
                    CategoryID = 0,

                    CategoryName =
                        "كل التصنيفات"
                });


            foreach (var category in _categories)
            {
                cmbClassification.Items.Add(
                    category);
            }


            cmbClassification.DisplayMember =
                "CategoryName";

            cmbClassification.ValueMember =
                "CategoryID";


            if (cmbClassification.Items.Count > 0)
            {
                cmbClassification.SelectedIndex =
                    0;
            }
        }

        #endregion


        #region Payment Methods

        private void LoadPaymentMethods()
        {
            var result =
                _expenseBusiness
                    .GetPaymentMethods();


            if (!result.Success)
            {
                ShowError(
                    result.Message);

                return;
            }


            _paymentMethods =
                result.Data ??
                new List<PaymentMethod>();
        }

        #endregion


        #region Employees

        private void LoadEmployees()
        {
            var result =
                _employeeBusiness
                    .GetAll(true);


            if (!result.Success)
            {
                ShowError(
                    result.Message);

                return;
            }


            _employees =
                result.Data ??
                new List<Employee>();
        }

        #endregion


        #region Period

        private void SetupPeriodFilter()
        {
            smbxPeriod.Items.Clear();

            smbxPeriod.Items.Add(
                "كل الفترات");

            smbxPeriod.Items.Add(
                "اليوم");

            smbxPeriod.Items.Add(
                "هذا الأسبوع");

            smbxPeriod.Items.Add(
                "هذا الشهر");
        }


        private void ApplyPeriodFilter()
        {
            if (!IsHandleCreated)
                return;

            string period =
                smbxPeriod.SelectedItem
                    ?.ToString();


            if (string.IsNullOrWhiteSpace(
                period))
            {
                return;
            }


            DateTime today =
                DateTime.Today;


            switch (period)
            {
                case "اليوم":

                    dtpFrom.Value =
                        today;

                    dtpTo.Value =
                        today;

                    break;


                case "هذا الأسبوع":

                    int difference =
                        (7 +
                         (today.DayOfWeek -
                          DayOfWeek.Saturday))
                        % 7;


                    dtpFrom.Value =
                        today.AddDays(
                            -difference);

                    dtpTo.Value =
                        today;

                    break;


                case "هذا الشهر":

                    dtpFrom.Value =
                        new DateTime(
                            today.Year,
                            today.Month,
                            1);

                    dtpTo.Value =
                        today;

                    break;
            }


            LoadExpenses();
        }

        #endregion


        #region Grid

        private void SetupGrid()
        {
            dgvExpenses.AutoGenerateColumns =
                false;

            dgvExpenses.Columns.Clear();

            dgvExpenses.RightToLeft =
                RightToLeft.Yes;

            dgvExpenses.AllowUserToAddRows =
                false;

            dgvExpenses.AllowUserToDeleteRows =
                false;

            dgvExpenses.ReadOnly =
                true;

            dgvExpenses.RowHeadersVisible =
                false;

            dgvExpenses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvExpenses.MultiSelect =
                false;

            dgvExpenses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvExpenses.ColumnHeadersHeight =
                45;

            dgvExpenses.RowTemplate.Height =
                48;

            dgvExpenses.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvExpenses.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvExpenses.DefaultCellStyle.Font =
                clsTheme.Font(10F);

            dgvExpenses.ColumnHeadersDefaultCellStyle.Font =
                clsTheme.Font(10F, FontStyle.Bold);


            AddTextColumn(
                "colDate",
                "التاريخ",
                "ExpenseDate",
                "dd/MM/yyyy");


            AddTextColumn(
                "colClassification",
                "التصنيف",
                "CategoryName");


            AddTextColumn(
                "colAmount",
                "المبلغ",
                "Amount",
                "N2");


            AddTextColumn(
                "colPaidBy",
                "دفع بواسطة",
                "PaidByName");


            AddTextColumn(
                "colNotes",
                "ملاحظات",
                "Notes");


            dgvExpenses.CellMouseDown -=
                dgvExpenses_CellMouseDown;

            dgvExpenses.CellMouseDown +=
                dgvExpenses_CellMouseDown;
        }


        private void AddTextColumn(
            string name,
            string header,
            string property,
            string format = null)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();


            column.Name =
                name;

            column.HeaderText =
                header;

            column.DataPropertyName =
                property;

            column.SortMode =
                DataGridViewColumnSortMode.NotSortable;


            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format =
                    format;
            }


            dgvExpenses.Columns.Add(
                column);
        }

        #endregion


        #region Load Expenses

        private void LoadExpenses()
        {
            clsBusy.Begin(this);

            try
            {
                LoadExpensesCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private void LoadExpensesCore()
        {
            DateTime from =
                dtpFrom.Value.Date;


            DateTime to =
                dtpTo.Value.Date;


            if (from > to)
            {
                ShowWarning(
                    "تاريخ البداية لا يمكن أن يكون بعد تاريخ النهاية.");

                RestoreShownRange();

                return;
            }


            int? categoryID =
                GetSelectedCategoryID();


            var result =
                _expenseBusiness.GetAll(
                    from,
                    to,
                    categoryID);


            if (!result.Success)
            {
                ShowError(
                    result.Message);

                // الجدول لسه فيه بيانات فترة قديمة، فالفلاتر بترجع لنفس الفترة
                // عشان ما يتقريش إجمالي قديم تحت تاريخ جديد.
                RestoreShownRange();

                return;
            }


            _expenses =
                result.Data ??
                new List<Expense>();

            _shownFrom = from;
            _shownTo = to;


            _expenses =
                _expenses
                    .OrderByDescending(
                        x => x.ExpenseDate)
                    .ThenByDescending(
                        x => x.ExpenseID)
                    .ToList();


            dgvExpenses.DataSource =
                null;

            dgvExpenses.DataSource =
                _expenses;


            UpdateSummary(
                _expenses);

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط الفلاتر المفعّلة: التصنيف والفترة، وكل واحد بيتشال لوحده.
        /// </summary>
        /// <summary>
        /// المصروفات كانت زي الفواتير قبل الإصلاح: كروت وفلاتر وجدول
        /// بإحداثيات ثابتة، فبينهم فراغات ثابتة والجدول مش بياخد المساحة.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvExpenses);

            // لو الباني المشترك ما قدرش يبني (شكل شاشة غير متوقع)، بنرجع
            // للهيكل القديم بدل ما الشاشة تفضل بإحداثيات المصمم.
            if (_shell != null)
                _rootLayout = _shell.ChipsHost;
            else
                BuildRootLayout();
        }

        private clsScreenShell _shell;

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            // الهيدر بره الحاوية، زي شاشة المخزون.
            Controls.Remove(sabraPanel1);
            sabraPanel1.Dock = DockStyle.Top;
            sabraPanel1.Margin = new Padding(0);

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
            _rootLayout.RowStyles.Add(new RowStyle(
                SizeType.Absolute,
                Math.Max(clsMetrics.StatCardRow, tableLayoutPanel1.Height + clsMetrics.RowGap)));

            // فلاتر: ارتفاعها على قد محتواها.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // شريط الفلاتر المفعّلة.
            _rootLayout.RowStyles.Add(new RowStyle(
                SizeType.Absolute,
                clsMetrics.ChipRowHeight));

            // الجدول: بياخد الباقي كله.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ترتيب الإضافة مهم: الهيدر لازم يبقى أول كنترول في الشاشة
            // عشان يترص فوق والحاوية تاخد الباقي.
            Controls.Add(_rootLayout);
            Controls.Add(sabraPanel1);
            sabraPanel1.BringToFront();

            Control[] rows = { tableLayoutPanel1, spnlDataGridViewOPtions, null, dgvExpenses };

            for (int i = 0; i < rows.Length; i++)
            {
                Control child = rows[i];

                if (child == null)
                    continue;

                Controls.Remove(child);

                child.Dock = DockStyle.Fill;
                child.Anchor = AnchorStyles.None;
                child.Margin = clsMetrics.Row;

                clsTableLayoutSafe.Place(_rootLayout, child, 0, i);
            }
        }

        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvExpenses == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            if (_rootLayout != null)
                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 0);

            _activeFilters = clsActiveFilters
                .Attach(strip, LoadExpenses)
                .Add("التصنيف",
                    () => cmbClassification.SelectedItem is ExpenseCategory category && category.CategoryID > 0
                        ? category.CategoryName
                        : string.Empty,
                    () => cmbClassification.SelectedIndex = 0)
                .Add("الفترة",
                    () => smbxPeriod.SelectedIndex > 0 ? smbxPeriod.Text : string.Empty,
                    () => smbxPeriod.SelectedIndex = 0);
        }


        private int? GetSelectedCategoryID()
        {
            if (cmbClassification.SelectedItem
                is ExpenseCategory category)
            {
                if (category.CategoryID <= 0)
                    return null;


                return category.CategoryID;
            }


            return null;
        }

        #endregion


        #region Summary

        private void UpdateSummary(
            List<Expense> expenses)
        {
            decimal total =
                expenses.Sum(
                    x => x.Amount);


            decimal rent =
                expenses
                    .Where(
                        x => x.CategoryName ==
                             "إيجار")
                    .Sum(
                        x => x.Amount);


            decimal electricity =
                expenses
                    .Where(
                        x => x.CategoryName ==
                             "كهرباء")
                    .Sum(
                        x => x.Amount);


            decimal other =
                expenses
                    .Where(
                        x =>
                            x.CategoryName !=
                                "إيجار"
                            &&
                            x.CategoryName !=
                                "كهرباء")
                    .Sum(
                        x => x.Amount);


            lblTotalExpenses.Text =
                total.ToString("N2") +
                " ج";


            lblReleaseFees.Text =
                rent.ToString("N2") +
                " ج";


            lblElectricityAndWater.Text =
                electricity.ToString("N2") +
                " ج";


            lblOtherExpenses.Text =
                other.ToString("N2") +
                " ج";


            lblNameOfTheMonthAndYear.Text =
                GetPeriodTitle();
        }


        private string GetPeriodTitle()
        {
            string period =
                smbxPeriod.SelectedItem
                    ?.ToString();


            if (period == "اليوم")
            {
                return DateTime.Today
                    .ToString(clsFormat.DatePattern);
            }


            if (period == "هذا الأسبوع")
            {
                return "هذا الأسبوع";
            }


            if (period == "هذا الشهر")
            {
                return DateTime.Today
                    .ToString("MMMM yyyy");
            }


            return
                dtpFrom.Value
                    .ToString(clsFormat.DatePattern)
                +
                " - "
                +
                dtpTo.Value
                    .ToString(clsFormat.DatePattern);
        }

        #endregion


        #region Search

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            LoadExpenses();
        }


        private void smbxPeriod_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // أثناء بناء الشاشة الكنترول لسه مالوش مقبض — أي تحميل هنا بيبقى
            // استعلام داتابيز متزامن جوه الـconstructor.
            if (!IsHandleCreated)
                return;

            ApplyPeriodFilter();
        }


        private void cmbClassification_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (IsHandleCreated)
            {
                LoadExpenses();
            }
        }

        #endregion


        #region Add

        private void sbtnAddNewExpense_Click(
            object sender,
            EventArgs e)
        {
            ShowExpenseForm(
                null);
        }

        #endregion


        #region Edit

        private void EditExpense(
            Expense expense)
        {
            ShowExpenseForm(
                expense);
        }

        #endregion


        #region Expense Form

        private void ShowExpenseForm(
            Expense expense)
        {
            using (var frm = new frmAddExpense(expense, _categories, _employees, _paymentMethods, _expenseBusiness))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadExpenses();
                }
            }
        }

        #endregion


        #region Grid Actions


        private void dgvExpenses_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (Control.MouseButtons == MouseButtons.Right)
            {
                dgvExpenses.Rows[e.RowIndex].Selected = true;
                sabraContextMenu1.Show(dgvExpenses, dgvExpenses.PointToClient(Cursor.Position));
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            Expense expense = GetSelectedExpense();
            if (expense == null) return;

            EditExpense(expense);
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            Expense expense = GetSelectedExpense();
            if (expense == null) return;

            DeleteExpense(expense);
        }

        private Expense GetSelectedExpense()
        {
            if (dgvExpenses.CurrentRow == null)
                return null;

            return dgvExpenses.CurrentRow.DataBoundItem as Expense;
        }

        #endregion

        #region Delete

        private void DeleteExpense(Expense expense)
        {
            if (expense == null) return;

            string confirmMessage = $"هل أنت متأكد من حذف المصروف؟\n\n" +
                                   $"التصنيف: {expense.CategoryName}\n" +
                                   $"المبلغ: {expense.Amount:N2} ج\n" +
                                   $"التاريخ: {expense.ExpenseDate:dd/MM/yyyy}";

            DialogResult result = MessageBox.Show(
                confirmMessage,
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            var deleteResult = _expenseBusiness.Delete(expense.ExpenseID);

            if (!deleteResult.Success)
            {
                ShowError(deleteResult.Message);
                return;
            }

            SabraToast.Success(this, deleteResult.Message);

            LoadExpenses();
        }

        #endregion


        #region Helpers

        private Label CreateLabel(
            string text)
        {
            return new Label
            {
                Text =
                    text,

                AutoSize =
                    true,

                Font =
                    clsTheme.Font(10F, FontStyle.Bold),

                ForeColor =
                    Color.FromArgb(
                        55,
                        65,
                        81)
            };
        }


        private TextBox CreateTextBox()
        {
            return new TextBox
            {
                Font =
                    clsTheme.Font(10F),

                Height =
                    35,

                BorderStyle =
                    BorderStyle.FixedSingle
            };
        }


        private void ShowError(
            string message)
        {
            MessageBox.Show(
                message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }


        private void ShowWarning(
            string message)
        {
            MessageBox.Show(
                message,
                "تنبيه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        #endregion


        /// <summary>
        /// بيتأكد إن الفترة المختارة هي نفس فترة البيانات المعروضة قبل الطباعة أو التصدير.
        /// </summary>
        private bool IsShownRangeCurrent()
        {
            if (!_shownFrom.HasValue || !_shownTo.HasValue)
                return true;

            if (dtpFrom.Value.Date == _shownFrom.Value.Date &&
                dtpTo.Value.Date == _shownTo.Value.Date)
                return true;

            ShowWarning("الفترة المختارة مش هي نفس فترة البيانات المعروضة، اضغط «بحث» الأول.");

            return false;
        }

        /// <summary>بيرجّع اختيار الفترة للفترة اللي البيانات المعروضة بتخصها.</summary>
        private void RestoreShownRange()
        {
            if (!_shownFrom.HasValue || !_shownTo.HasValue)
                return;

            _restoringRange = true;

            try
            {
                dtpFrom.Value = _shownFrom.Value;
                dtpTo.Value = _shownTo.Value;
            }
            finally
            {
                _restoringRange = false;
            }
        }

        #region Export

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            if (!IsShownRangeCurrent())
                return;

            if (dgvExpenses.Rows.Count == 0)
            {
                ShowWarning(
                    "مفيش بيانات للتصدير.");

                return;
            }


            clsGlobalClass
                .ExportDataGridViewToExcel(
                    dgvExpenses,
                    "",
                    "Expenses Report");
        }


        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            if (!IsShownRangeCurrent())
                return;

            if (dgvExpenses.Rows.Count == 0)
            {
                ShowWarning(
                    "مفيش بيانات للطباعة.");

                return;
            }


            clsGlobalClass.PrintDataGridView(
                dgvExpenses,
                "Expenses Report");
        }

        #endregion


        #region Existing Designer Events

        #endregion



    }

}
