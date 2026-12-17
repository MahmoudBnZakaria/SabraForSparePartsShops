using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucTreasury : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadTreasuryData();
        }

        private readonly List<TreasuryTransaction> _transactions =
            new List<TreasuryTransaction>();
        private readonly clsTreasuryBusiness _treasuryBusiness = new();

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;


        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;


        public ucTreasury()
        {
            InitializeComponent();

            // صف الإدخال في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(sabraPanel2);

            // لو الـ events مش مربوطة من الـ Designer
            this.Load += ucTreasury_Load;
            sbtnSearch.Click += sbtnSearch_Click;
            sbtnWithdrawal.Click += sbtnWithdrawal_Click;
            sbtnDeposit.Click += sbtnDeposit_Click;

            BuildShell();

            AttachActiveFilters();
        }

        /// <summary>
        /// الخزنة كانت: هيدر دوك، صف بحث دوك، لوحة جانبية دوك شمال، وجدول
        /// بإحداثيات ثابتة (٤٠٦، ٢٣٩). الارتفاع والموضع الثابتين هما اللي
        /// كانوا بيسيبوا فراغ ويمنعوا الجدول إنه ياخد المساحة.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية: فلاتر (AutoSize)، شيبس (Absolute ٣٤)،
        /// وجسم الشاشة (الجدول + اللوحة الجانبية) بياخد الباقي.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvTreasury);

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

            // الهيدر بره الحاوية.
            Controls.Remove(sabraPanel1);
            sabraPanel1.Dock = DockStyle.Top;
            sabraPanel1.Margin = new Padding(0);

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // فلاتر: ارتفاعها على قد محتواها.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // شريط الفلاتر المفعّلة.
            _rootLayout.RowStyles.Add(new RowStyle(
                SizeType.Absolute,
                clsMetrics.ChipRowHeight));

            // الجدول + اللوحة الجانبية: بياخدوا الباقي كله.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(_rootLayout);
            Controls.Add(sabraPanel1);
            sabraPanel1.BringToFront();

            Control[] rows = { sabraPanel2, null };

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

            // الصف الأخير: الجدول + اللوحة الجانبية.
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            // عمود الجدول بياخد المساحة الباقية، واللوحة الجانبية ليها حد أدنى
            // معقول بس مش ٣١٢ ثابتة: قبل كده الجدول كان بيتضغط على الشاشة الضيقة
            // أو مع زووم عالي.
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            body.ColumnStyles.Add(new ColumnStyle(
                SizeType.Absolute,
                Math.Clamp(sabraPanel3.Width + 12, 240, 360)));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Remove(dgvTreasury);
            Controls.Remove(sabraPanel3);

            // Dock بس من غير Anchor: الخلط بينهم كان بيحدد الأبعاد مرتين.
            dgvTreasury.Dock = DockStyle.Fill;
            dgvTreasury.Margin = new Padding(0, 0, 12, 0);

            sabraPanel3.Dock = DockStyle.Fill;
            sabraPanel3.Margin = new Padding(0);

            clsTableLayoutSafe.Place(body, dgvTreasury, 0, 0);
            clsTableLayoutSafe.Place(body, sabraPanel3, 1, 0);

            clsTableLayoutSafe.Place(_rootLayout, body, 0, 2);
        }

        private void ucTreasury_Load(object sender, EventArgs e)
        {
            InitializeTreasury();
        }

        private void InitializeTreasury()
        {
            SetupClassificationComboBox();
            SetupTreasuryGrid();

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            LoadTreasuryData();
        }

        #region ComboBox

        private void SetupClassificationComboBox()
        {
            smbxClassification.Items.Clear();

            smbxClassification.Items.Add("كل الحركات");
            smbxClassification.Items.Add("إيداع");
            smbxClassification.Items.Add("سحب");

            smbxClassification.SelectedIndex = 0;
        }

        #endregion

        #region DataGridView

        private void SetupTreasuryGrid()
        {
            dgvTreasury.AutoGenerateColumns = false;
            dgvTreasury.Columns.Clear();

            dgvTreasury.RightToLeft = RightToLeft.Yes;

            dgvTreasury.AllowUserToAddRows = false;
            dgvTreasury.AllowUserToDeleteRows = false;
            dgvTreasury.ReadOnly = true;

            dgvTreasury.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTreasury.MultiSelect = false;

            dgvTreasury.RowHeadersVisible = false;

            dgvTreasury.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTreasury.ColumnHeadersHeight = 45;
            dgvTreasury.RowTemplate.Height = 42;

            AddColumn(
                "colId",
                "م",
                "Id"
            );

            AddColumn(
                "colReference",
                "المرجع",
                "Reference"
            );

            AddColumn(
                "colDate",
                "التاريخ",
                "Date",
                "dd/MM/yyyy"
            );

            AddColumn(
                "colDescription",
                "البيان",
                "Description"
            );

            AddColumn(
                "colType",
                "نوع الحركة",
                "TypeText"
            );

            AddColumn(
                "colAmount",
                "المبلغ",
                "Amount",
                "N2"
            );

            AddColumn(
                "colEmployee",
                "الموظف المسؤول",
                "Employee"
            );
        }

        private void AddColumn(
            string name,
            string headerText,
            string dataProperty,
            string format = null)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.Name = name;
            column.HeaderText = headerText;
            column.DataPropertyName = dataProperty;

            if (!string.IsNullOrEmpty(format))
                column.DefaultCellStyle.Format = format;

            column.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            dgvTreasury.Columns.Add(column);
        }

        #endregion

        #region Load Data

        private void LoadTreasuryData()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

            // الفترة بتبعت للسيرفر (من + إلى) بدل ما كل حركات الخزنة تتحمل
            // وتتفلتر في الذاكرة؛ الرصيد الافتتاحي بيجي من استعلامه المستقل.
            var loadResult = _treasuryBusiness.GetAll(from: fromDate, to: toDate);
            if (!loadResult.Success)
            {
                _transactions.Clear();
                dgvTreasury.DataSource = null;
                MessageBox.Show(loadResult.Message, "تعذر تحميل الخزنة",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _transactions.Clear();
            _transactions.AddRange((loadResult.Data ?? new List<TreasuryLog>()).Select(transaction =>
                new TreasuryTransaction
                {
                    Id = transaction.TransactionID,
                    Date = transaction.ActionDate,
                    Type = transaction.Amount >= 0 ? TreasuryType.Deposit : TreasuryType.Withdrawal,
                    Description = transaction.TransactionSource ?? transaction.TransactionType,
                    Amount = Math.Abs(transaction.Amount),
                    Employee = transaction.CreatedByName ?? transaction.RelatedEmployee ?? string.Empty,
                    Reference = transaction.InvoiceID.HasValue ? $"INV-{transaction.InvoiceID}" :
                        transaction.POID.HasValue ? $"PO-{transaction.POID}" : $"TR-{transaction.TransactionID}"
                }));

            string classification =
                smbxClassification.SelectedItem?.ToString()
                ?? "كل الحركات";

            IEnumerable<TreasuryTransaction> query =
                _transactions.Where(x =>
                    x.Date >= fromDate &&
                    x.Date <= toDate);

            if (classification == "إيداع")
            {
                query = query.Where(x =>
                    x.Type == TreasuryType.Deposit);
            }
            else if (classification == "سحب")
            {
                query = query.Where(x =>
                    x.Type == TreasuryType.Withdrawal);
            }

            List<TreasuryTransaction> result =
                query
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .ToList();

            dgvTreasury.DataSource = null;
            dgvTreasury.DataSource = result;

            CalculateTreasurySummary(result);
        }

        #endregion

        #region Summary

        private void CalculateTreasurySummary(
            List<TreasuryTransaction> transactions)
        {
            decimal deposits =
                transactions
                    .Where(x => x.Type == TreasuryType.Deposit)
                    .Sum(x => x.Amount);

            decimal withdrawals =
                transactions
                    .Where(x => x.Type == TreasuryType.Withdrawal)
                    .Sum(x => x.Amount);

            decimal netBalance =
                deposits - withdrawals;

            // الرصيد السابق للحركات المعروضة
            DateTime fromDate = dtpFrom.Value.Date;

            decimal previousBalance =
                _transactions
                    .Where(x => x.Date < fromDate)
                    .Sum(x =>
                        x.Type == TreasuryType.Deposit
                            ? x.Amount
                            : -x.Amount);

            var balanceResult = _treasuryBusiness.GetCurrentBalance();
            decimal treasuryBalance = balanceResult.Success
                ? balanceResult.Data
                : previousBalance + netBalance;

            lblTotalDeposits.Text =
                deposits.ToString("N2") + " ج";

            TotalWithdrawals.Text =
                withdrawals.ToString("N2") + " ج";

            lblNetBalance.Text =
                netBalance.ToString("N2") + " ج";

            lblTreasuryBalance.Text =
                treasuryBalance.ToString("N2") + " ج";

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط الفلاتر المفعّلة: نوع الحركة (إيداع/سحب) لما يكون مختار.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvTreasury == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            if (_rootLayout != null)
                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 0);

            _activeFilters = clsActiveFilters
                .Attach(strip, LoadTreasuryData)
                .Add("نوع الحركة",
                    () => smbxClassification.SelectedIndex > 0 ? smbxClassification.Text : string.Empty,
                    () => smbxClassification.SelectedIndex = 0);
        }

        #endregion

        #region Search

        private void sbtnSearch_Click(object sender, EventArgs e)
        {
            LoadTreasuryData();
        }

        private void smbxClassification_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // فلترة مباشرة عند تغيير النوع
            if (IsHandleCreated)
                LoadTreasuryData();
        }

        #endregion

        #region Deposit

        private void sbtnDeposit_Click(object sender, EventArgs e)
        {
            CreateManualTransaction(isDeposit: true);
        }

        #endregion

        #region Withdrawal

        private void sbtnWithdrawal_Click(object sender, EventArgs e)
        {
            CreateManualTransaction(isDeposit: false);
        }

        #endregion

        #region Add Transaction

        private void CreateManualTransaction(bool isDeposit)
        {
            var methodsResult = _treasuryBusiness.GetPaymentMethods();
            if (!methodsResult.Success || methodsResult.Data == null || methodsResult.Data.Count == 0)
            {
                MessageBox.Show(methodsResult.Success ? clsSystemNames.NoPaymentMethods : methodsResult.Message,
                    "تعذر تحميل طرق الدفع", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new Form
            {
                Text = isDeposit ? "إيداع يدوي" : "سحب يدوي",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 430,
                Height = 250,
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            var amount = new NumericUpDown { Minimum = 0.01m, Maximum = 100000000m, DecimalPlaces = 2, Dock = DockStyle.Left };
            var method = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = methodsResult.Data, DisplayMember = "MethodName", ValueMember = "PaymentMethodID", Dock = DockStyle.Fill };
            var notes = new TextBox { Dock = DockStyle.Fill };
            var save = new Button { Text = "تأكيد", Width = 90 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = "المبلغ", AutoSize = true }, 0, 0);
            clsTableLayoutSafe.Place(layout, amount, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "طريقة الدفع", AutoSize = true }, 0, 1);
            clsTableLayoutSafe.Place(layout, method, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "السبب", AutoSize = true }, 0, 2);
            clsTableLayoutSafe.Place(layout, notes, 1, 2);
            clsTableLayoutSafe.Place(layout, buttons, 0, 3);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancel;

            save.Click += (_, _) =>
            {
                if (!int.TryParse(method.SelectedValue?.ToString(), out int methodID)) return;
                var result = isDeposit
                    ? _treasuryBusiness.ManualDeposit(amount.Value, methodID, notes.Text)
                    : _treasuryBusiness.ManualWithdraw(amount.Value, methodID, notes.Text);
                SabraToast.Success(this, result.Message);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadTreasuryData();
        }

        #endregion

        #region Events

        private void dgvTreasury_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(
                dgvTreasury,
                "Treasury Report"
            );
        }

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                dgvTreasury,
                "",
                "Treasury Report"
            );
        }

        #endregion
    }

    #region Treasury Transaction

    public class TreasuryTransaction
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public TreasuryType Type { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public string Employee { get; set; }

        public string Reference { get; set; }

        public string TypeText
        {
            get
            {
                return Type == TreasuryType.Deposit
                    ? "إيداع"
                    : "سحب";
            }
        }
    }

    public enum TreasuryType
    {
        Deposit,
        Withdrawal
    }

    #endregion
}