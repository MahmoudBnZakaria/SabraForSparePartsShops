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
    public partial class ucSupplierStatement : SabraUserControl
    {
        #region Fields

        private readonly clsSupplierBusiness _supplierBusiness = new clsSupplierBusiness();

        private List<SupplierStatementView> _statement = new List<SupplierStatementView>();

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;


        private int _supplierID;

        private string _supplierName = string.Empty;

        #endregion


        #region Constructor

        public ucSupplierStatement()
        {
            InitializeComponent();

            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lblSupplierName);

            AttachActiveFilters();

            ConfigureGrid();

            LoadOrders();

            UpdateStatementSummary();

            dgvSupplierStatement.CellFormatting +=
                dgvSupplierStatement_CellFormatting;

            dgvSupplierStatement.CellContentClick +=
                dgvSupplierStatement_CellContentClick;

            if (sbtnSearch != null)
                sbtnSearch.Click += (_, _) => SearchSupplier();

            if (stbxSearchForCustomer != null)
                stbxSearchForCustomer.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;
                    e.SuppressKeyPress = true;
                    SearchSupplier();
                };
        }

        #endregion


        /// <summary>المورد المعروض حالياً (0 لو مفيش).</summary>
        public int CurrentSupplierID => _supplierID;

        public string CurrentSupplierName => _supplierName;

        #region Load Supplier

        /// <summary>بيحمّل كشف حساب مورد من الداتابيز. بتتنادى من شاشة الموردين أو من البحث.</summary>
        public void LoadSupplier(int supplierID)
        {
            if (supplierID <= 0)
                return;

            var supplierResult = _supplierBusiness.GetByID(supplierID);

            if (!supplierResult.Success)
            {
                MessageBox.Show(supplierResult.Message, "تعذر تحميل المورد",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _supplierID = supplierID;
            _supplierName = supplierResult.Data?.SupplierName ?? string.Empty;

            var statementResult = _supplierBusiness.GetStatement(supplierID);

            if (!statementResult.Success)
            {
                _statement = new List<SupplierStatementView>();
                LoadOrders();
                UpdateStatementSummary();

                MessageBox.Show(statementResult.Message, "تعذر تحميل كشف الحساب",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // صف واحد لكل أمر شراء. المورد اللي لسه مالوش أوامر بيرجع صف بأمر شراء فاضي.
            _statement = (statementResult.Data ?? new List<SupplierStatementView>())
                .Where(row => row.POID.HasValue)
                .OrderByDescending(row => row.OrderDate)
                .ToList();

            LoadOrders();
            UpdateStatementSummary();

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط بيعرض المورد اللي كشف حسابه معروض، و✕ بترجّع الشاشة فاضية.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvSupplierStatement == null)
                return;

            FlowLayoutPanel strip = clsActiveFilters.PlaceAbove(dgvSupplierStatement);

            _activeFilters = clsActiveFilters
                .Attach(strip, () => { })
                .Add("المورد",
                    () => _supplierName ?? string.Empty,
                    () => ClearSupplierData());
        }

        /// <summary>تفريغ كشف المورد من غير أي تأثير على الداتابيز.</summary>
        private void ClearSupplierData()
        {
            _supplierID = 0;
            _supplierName = string.Empty;
            _statement = new List<SupplierStatementView>();

            if (stbxSearchForCustomer != null)
                stbxSearchForCustomer.Text = string.Empty;

            LoadOrders();
            UpdateStatementSummary();
        }

        /// <summary>بحث بالاسم: لو النتيجة واحدة بيفتحها، ولو أكتر بيعرض اختيار.</summary>
        private void SearchSupplier()
        {
            var keyword = stbxSearchForCustomer?.Text?.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                var all = _supplierBusiness.GetAll();

                if (!all.Success || all.Data == null || all.Data.Count == 0)
                {
                    SabraToast.Success(this, "مفيش موردين مسجلين.");
                    return;
                }

                var picked = SabraDialogs.PickFromList(
                    "اختيار مورد",
                    "اختار المورد من القائمة:",
                    all.Data.OrderBy(x => x.SupplierName).Select(x => x.SupplierName));

                if (string.IsNullOrWhiteSpace(picked))
                    return;

                var match = all.Data.FirstOrDefault(x => x.SupplierName == picked);
                if (match != null)
                {
                    stbxSearchForCustomer.Text = match.SupplierName;
                    LoadSupplier(match.SupplierID);
                }

                return;
            }

            var result = _supplierBusiness.Search(keyword);

            if (!result.Success || result.Data == null || result.Data.Count == 0)
            {
                SabraToast.Success(this, $"مفيش مورد اسمه فيه «{keyword}».");
                return;
            }

            if (result.Data.Count == 1)
            {
                stbxSearchForCustomer.Text = result.Data[0].SupplierName;
                LoadSupplier(result.Data[0].SupplierID);
                return;
            }

            var chosen = SabraDialogs.PickFromList(
                "اختيار مورد",
                $"{result.Data.Count} مورد فيه «{keyword}». اختار واحد:",
                result.Data.OrderBy(x => x.SupplierName).Select(x => x.SupplierName));

            if (string.IsNullOrWhiteSpace(chosen))
                return;

            var selected = result.Data.FirstOrDefault(x => x.SupplierName == chosen);
            if (selected == null)
                return;

            stbxSearchForCustomer.Text = selected.SupplierName;
            LoadSupplier(selected.SupplierID);
        }

        #endregion


        #region Configure Grid

        private void ConfigureGrid()
        {
            dgvSupplierStatement.AutoGenerateColumns = false;

            dgvSupplierStatement.Columns.Clear();

            dgvSupplierStatement.AllowUserToAddRows = false;
            dgvSupplierStatement.AllowUserToDeleteRows = false;
            dgvSupplierStatement.AllowUserToResizeRows = false;

            dgvSupplierStatement.ReadOnly = true;

            dgvSupplierStatement.MultiSelect = false;

            dgvSupplierStatement.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSupplierStatement.RowHeadersVisible = false;

            dgvSupplierStatement.RightToLeft =
                RightToLeft.Yes;

            dgvSupplierStatement.BackgroundColor =
                Color.White;

            dgvSupplierStatement.BorderStyle =
                BorderStyle.None;

            dgvSupplierStatement.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvSupplierStatement.GridColor =
                Color.FromArgb(230, 234, 238);

            dgvSupplierStatement.EnableHeadersVisualStyles =
                false;

            dgvSupplierStatement.ColumnHeadersHeight =
                50;

            dgvSupplierStatement.RowTemplate.Height =
                48;


            // ==========================================
            // Header
            // ==========================================

            dgvSupplierStatement.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvSupplierStatement.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(40, 50, 65);

            dgvSupplierStatement.ColumnHeadersDefaultCellStyle.Font =
                new Font("Cairo", 10, FontStyle.Bold);

            dgvSupplierStatement.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // ==========================================
            // Cells
            // ==========================================

            dgvSupplierStatement.DefaultCellStyle.BackColor =
                Color.White;

            dgvSupplierStatement.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 50, 65);

            dgvSupplierStatement.DefaultCellStyle.Font =
                new Font("Cairo", 9.5f);

            dgvSupplierStatement.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvSupplierStatement.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(247, 249, 252);

            dgvSupplierStatement.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(40, 50, 65);


            // ==========================================
            // رقم أمر الشراء
            // ==========================================

            DataGridViewTextBoxColumn purchaseOrderColumn =
                new DataGridViewTextBoxColumn();

            purchaseOrderColumn.Name =
                "PurchaseOrderNumber";

            purchaseOrderColumn.HeaderText =
                "رقم أمر الشراء";

            purchaseOrderColumn.DataPropertyName =
                "PurchaseOrderNumber";

            purchaseOrderColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            purchaseOrderColumn.FillWeight =
                110;

            purchaseOrderColumn.DefaultCellStyle.Font =
                new Font("Cairo", 9.5f, FontStyle.Bold);

            dgvSupplierStatement.Columns.Add(
                purchaseOrderColumn
            );


            // ==========================================
            // التاريخ
            // ==========================================

            DataGridViewTextBoxColumn dateColumn =
                new DataGridViewTextBoxColumn();

            dateColumn.Name = "Date";

            dateColumn.HeaderText =
                "التاريخ";

            dateColumn.DataPropertyName =
                "Date";

            dateColumn.DefaultCellStyle.Format =
                "d/M/yyyy";

            dateColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dateColumn.FillWeight =
                100;

            dgvSupplierStatement.Columns.Add(
                dateColumn
            );


            // ==========================================
            // الإجمالي
            // ==========================================

            DataGridViewTextBoxColumn totalColumn =
                new DataGridViewTextBoxColumn();

            totalColumn.Name =
                "Total";

            totalColumn.HeaderText =
                "الإجمالي";

            totalColumn.DataPropertyName =
                "Total";

            totalColumn.DefaultCellStyle.Format =
                "#,##0 ج";

            totalColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            totalColumn.FillWeight =
                105;

            dgvSupplierStatement.Columns.Add(
                totalColumn
            );


            // ==========================================
            // المدفوع
            // ==========================================

            DataGridViewTextBoxColumn paidColumn =
                new DataGridViewTextBoxColumn();

            paidColumn.Name =
                "Paid";

            paidColumn.HeaderText =
                "المدفوع";

            paidColumn.DataPropertyName =
                "Paid";

            paidColumn.DefaultCellStyle.Format =
                "#,##0 ج";

            paidColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            paidColumn.FillWeight =
                105;

            dgvSupplierStatement.Columns.Add(
                paidColumn
            );


            // ==========================================
            // المتبقي
            // ==========================================

            DataGridViewTextBoxColumn remainingColumn =
                new DataGridViewTextBoxColumn();

            remainingColumn.Name =
                "Remaining";

            remainingColumn.HeaderText =
                "المتبقي";

            remainingColumn.DataPropertyName =
                "Remaining";

            remainingColumn.DefaultCellStyle.Format =
                "#,##0 ج";

            remainingColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            remainingColumn.FillWeight =
                105;

            dgvSupplierStatement.Columns.Add(
                remainingColumn
            );


            // ==========================================
            // الحالة
            // ==========================================

            DataGridViewTextBoxColumn statusColumn =
                new DataGridViewTextBoxColumn();

            statusColumn.Name =
                "Status";

            statusColumn.HeaderText =
                "الحالة";

            statusColumn.DataPropertyName =
                "Status";

            statusColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            statusColumn.FillWeight =
                115;

            dgvSupplierStatement.Columns.Add(
                statusColumn
            );


            // ==========================================
            // عرض
            // ==========================================

            DataGridViewButtonColumn viewColumn =
                new DataGridViewButtonColumn();

            viewColumn.Name =
                "View";

            viewColumn.HeaderText =
                "الإجراءات";

            viewColumn.Text =
                "عرض";

            viewColumn.UseColumnTextForButtonValue =
                true;

            viewColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            viewColumn.FillWeight =
                70;

            viewColumn.FlatStyle =
                FlatStyle.Flat;

            viewColumn.DefaultCellStyle.BackColor =
                Color.White;

            viewColumn.DefaultCellStyle.SelectionBackColor =
                Color.White;

            viewColumn.DefaultCellStyle.ForeColor =
                Color.FromArgb(75, 90, 110);

            dgvSupplierStatement.Columns.Add(
                viewColumn
            );


            // ==========================================
            // دفع
            // ==========================================

            DataGridViewButtonColumn paymentColumn =
                new DataGridViewButtonColumn();

            paymentColumn.Name =
                "Payment";

            paymentColumn.HeaderText =
                "";

            paymentColumn.Text =
                "دفع";

            paymentColumn.UseColumnTextForButtonValue =
                true;

            paymentColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            paymentColumn.FillWeight =
                65;

            paymentColumn.FlatStyle =
                FlatStyle.Flat;

            paymentColumn.DefaultCellStyle.BackColor =
                Color.White;

            paymentColumn.DefaultCellStyle.SelectionBackColor =
                Color.White;

            paymentColumn.DefaultCellStyle.ForeColor =
                Color.FromArgb(75, 90, 110);

            dgvSupplierStatement.Columns.Add(
                paymentColumn
            );
        }

        #endregion


        #region Load Orders

        private void LoadOrders()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("PurchaseOrderNumber", typeof(string));
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("Total", typeof(decimal));
            dt.Columns.Add("Paid", typeof(decimal));
            dt.Columns.Add("Remaining", typeof(decimal));
            dt.Columns.Add("Status", typeof(string));

            foreach (var order in _statement)
            {
                dt.Rows.Add(
                    order.POID ?? 0,
                    $"PO-{order.POID:0000}",
                    order.OrderDate ?? DateTime.MinValue,
                    order.TotalAmount,
                    order.PaidAmount,
                    order.Remaining,
                    order.POStatus ?? string.Empty);
            }

            dgvSupplierStatement.DataSource = dt;
        }

        #endregion


        #region Update Summary

        private void UpdateStatementSummary()
        {
            var first = _statement.FirstOrDefault();

            decimal totalPurchases = first?.LifetimePurchases ?? 0m;
            decimal totalPaid = first?.LifetimePaid ?? 0m;
            decimal debitBalance = first?.CurrentTotalDebt ?? 0m;
            int numberOfOrders = first?.TotalOrders ?? 0;

            if (lblSupplierName != null)
                lblSupplierName.Text = string.IsNullOrWhiteSpace(_supplierName)
                    ? "اختار مورد"
                    : _supplierName;

            if (lblTotalPurchases != null)
                lblTotalPurchases.Text = $"{totalPurchases:N0} ج";

            if (lblTotalPaid != null)
                lblTotalPaid.Text = $"{totalPaid:N0} ج";

            if (lblDebitBalance != null)
                lblDebitBalance.Text = $"{debitBalance:N0} ج";

            if (lblNumberOfOrdars != null)
                lblNumberOfOrdars.Text = numberOfOrders.ToString("N0");
        }

        #endregion


        #region Labels

        #endregion


        #region Panel Paint

        #endregion


        #region Print

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            if (dgvSupplierStatement.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات للطباعة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            clsGlobalClass.PrintDataGridView(
                dgvSupplierStatement,
                $"كشف حساب المورد - {_supplierName}"
            );
        }

        #endregion


        #region Export Excel

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            if (dgvSupplierStatement.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات لتصديرها.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            clsGlobalClass.ExportDataGridViewToExcel(
                dgvSupplierStatement,
                "",
                $"كشف حساب المورد - {_supplierName}"
            );
        }

        #endregion


        #region Grid Formatting

        private void dgvSupplierStatement_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            string columnName =
                dgvSupplierStatement
                    .Columns[e.ColumnIndex]
                    .Name;


            // ==========================================
            // المتبقي
            // ==========================================

            if (columnName == "Remaining")
            {
                if (e.Value != null &&
                    decimal.TryParse(
                        e.Value.ToString(),
                        out decimal remaining))
                {
                    if (remaining > 0)
                    {
                        e.CellStyle.ForeColor =
                            Color.FromArgb(220, 38, 38);

                        e.CellStyle.Font =
                            new Font(
                                "Cairo",
                                9,
                                FontStyle.Bold
                            );
                    }
                    else
                    {
                        e.CellStyle.ForeColor =
                            Color.FromArgb(145, 160, 180);
                    }
                }
            }


            // ==========================================
            // الحالة
            // ==========================================

            if (columnName == "Status")
            {
                string status =
                    e.Value?.ToString();


                if (status == "مستلم بالكامل")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(37, 99, 235);

                    e.CellStyle.BackColor =
                        Color.FromArgb(239, 246, 255);

                    e.CellStyle.Font =
                        new Font(
                            "Cairo",
                            9,
                            FontStyle.Bold
                        );
                }
                else if (status == "مسدد")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(22, 163, 74);

                    e.CellStyle.BackColor =
                        Color.FromArgb(240, 253, 244);

                    e.CellStyle.Font =
                        new Font(
                            "Cairo",
                            9,
                            FontStyle.Bold
                        );
                }
                else if (status == "جزئي")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(217, 119, 6);

                    e.CellStyle.BackColor =
                        Color.FromArgb(255, 251, 235);

                    e.CellStyle.Font =
                        new Font(
                            "Cairo",
                            9,
                            FontStyle.Bold
                        );
                }
            }
        }

        #endregion


        #region Grid Actions

        private void dgvSupplierStatement_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var row = dgvSupplierStatement.Rows[e.RowIndex];

            if (row.Cells["ID"].Value == null ||
                !int.TryParse(row.Cells["ID"].Value.ToString(), out int poID) ||
                poID <= 0)
                return;

            var order = _statement.FirstOrDefault(x => x.POID == poID);

            if (order == null)
                return;

            switch (dgvSupplierStatement.Columns[e.ColumnIndex].Name)
            {
                case "View":
                    ShowPurchaseOrder(order);
                    break;

                case "Payment":
                    PayPurchaseOrder(order);
                    break;
            }
        }

        #endregion


        #region Show Purchase Order

        private void ShowPurchaseOrder(SupplierStatementView order)
        {
            if (order == null)
                return;

            MessageBox.Show($"أمر الشراء: PO-{order.POID:0000}\n\n" +
                $"المورد: {_supplierName}\n\n" +
                $"التاريخ: {order.OrderDate:d/M/yyyy}\n\n" +
                $"الإجمالي: {order.TotalAmount:N2} ج\n\n" +
                $"المدفوع: {order.PaidAmount:N2} ج\n\n" +
                $"المتبقي: {order.Remaining:N2} ج\n\n" +
                $"الحالة: {order.POStatus}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion


        #region Pay Purchase Order

        /// <summary>
        /// دفع مستحقات أمر شراء معيّن. الحركة بتتسجل على رصيد المورد
        /// والسبب فيها رقم أمر الشراء، فبتظهر في سجل الأنشطة.
        /// </summary>
        private void PayPurchaseOrder(SupplierStatementView order)
        {
            if (order == null || _supplierID <= 0)
                return;

            if (order.Remaining <= 0)
            {
                SabraToast.Success(this, "أمر الشراء ده مسدد بالكامل.");
                return;
            }

            var input = SabraDialogs.PromptAmountAndReason(
                "دفع مستحقات مورد",
                $"أمر الشراء: PO-{order.POID:0000}\n" +
                $"المورد: {_supplierName}\n" +
                $"المستحق على أمر الشراء: {order.Remaining:N2} ج",
                "المبلغ المدفوع");

            if (input == null)
                return;

            if (input.Amount <= 0)
            {
                MessageBox.Show("المبلغ لازم يكون أكبر من صفر.", "بيانات ناقصة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (input.Amount > order.Remaining)
            {
                MessageBox.Show(
                    $"المبلغ أكبر من المتبقي على أمر الشراء ({order.Remaining:N2} ج).",
                    "المبلغ كبير",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var reason = $"{input.Reason} — دفع على أمر الشراء PO-{order.POID:0000}";

            var result = _supplierBusiness.AdjustBalance(_supplierID, -input.Amount, reason);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر تسجيل الدفعة",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSupplier(_supplierID);

            SabraToast.Success(this, $"تم تسجيل دفعة {input.Amount:N2} ج على أمر الشراء PO-{order.POID:0000}.");
        }

        #endregion


        #region New Purchase Order

        public event EventHandler? NewPurchaseOrderRequested;

        private void sbtnPurchaseOrder_Click(
            object sender,
            EventArgs e)
        {
            if (_supplierID <= 0)
            {
                SabraToast.Success(this, "اختار مورد الأول عشان تعمل أمر شراء.");
                return;
            }

            NewPurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}
