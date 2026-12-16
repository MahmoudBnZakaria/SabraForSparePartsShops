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

        public ucTreasury()
        {
            InitializeComponent();

            // لو الـ events مش مربوطة من الـ Designer
            this.Load += ucTreasury_Load;
            sbtnSearch.Click += sbtnSearch_Click;
            sbtnWithdrawal.Click += sbtnWithdrawal_Click;
            sbtnDeposit.Click += sbtnDeposit_Click;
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

            var loadResult = _treasuryBusiness.GetAll(to: toDate);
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
                MessageBox.Show(methodsResult.Success ? "لا توجد طرق دفع معرفة." : methodsResult.Message,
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
            layout.Controls.Add(new Label { Text = "المبلغ", AutoSize = true }, 0, 0);
            layout.Controls.Add(amount, 1, 0);
            layout.Controls.Add(new Label { Text = "طريقة الدفع", AutoSize = true }, 0, 1);
            layout.Controls.Add(method, 1, 1);
            layout.Controls.Add(new Label { Text = "السبب", AutoSize = true }, 0, 2);
            layout.Controls.Add(notes, 1, 2);
            layout.Controls.Add(buttons, 0, 3);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancel;

            save.Click += (_, _) =>
            {
                if (!int.TryParse(method.SelectedValue?.ToString(), out int methodID)) return;
                var result = isDeposit
                    ? _treasuryBusiness.ManualDeposit(amount.Value, methodID, notes.Text)
                    : _treasuryBusiness.ManualWithdraw(amount.Value, methodID, notes.Text);
                MessageBox.Show(result.Message, result.Success ? "تمت العملية" : "تعذر التنفيذ",
                    MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadTreasuryData();
        }

        #endregion

        #region Events

        private void sabraPanel2_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void dgvTreasury_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void dtpTo_Load(
            object sender,
            EventArgs e)
        {
        }

        private void dtpFrom_Load(
            object sender,
            EventArgs e)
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

        private void lblTreasuryBalance_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblTotalDeposits_Click(
            object sender,
            EventArgs e)
        {
        }

        private void TotalWithdrawals_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblNetBalance_Click(
            object sender,
            EventArgs e)
        {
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