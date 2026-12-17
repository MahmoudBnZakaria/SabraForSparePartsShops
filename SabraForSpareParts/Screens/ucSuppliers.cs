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
    public partial class ucSuppliers : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public override void OnScreenActivated()
        {
            LoadSuppliers();
        }

        #region Models

        /// <summary>صف واحد في القائمة: بيانات المورد + إجمالياته من التقارير.</summary>
        private class SupplierRow
        {
            public int ID { get; set; }
            public string Name { get; set; } = string.Empty;
            public string ContactPerson { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            /// <summary>null = الإجمالي مش متاح (فشل قراءة الأداء)، مش صفر.</summary>
            public decimal? TotalPurchases { get; set; }
            public decimal Debt { get; set; }
            public DateTime? LastOrderDate { get; set; }
            public int? TotalOrders { get; set; }
            public bool PerformanceAvailable { get; set; } = true;
        }

        public enum SupplierAction { Add, Statement, Order, Payment, Edit }

        public class SupplierEventArgs : EventArgs
        {
            public int SupplierID { get; }
            public SupplierAction Action { get; }

            public SupplierEventArgs(SupplierAction action, int supplierID = 0)
            {
                Action = action;
                SupplierID = supplierID;
            }
        }

        /// <summary>frmMain بيسمع الحدث ده ويفتح الشاشة المناسبة (كشف حساب / طلبية).</summary>
        public event EventHandler<SupplierEventArgs>? OpenScreenWithSupplierData;

        #endregion


        #region Fields

        private readonly clsSupplierBusiness _supplierBusiness = new clsSupplierBusiness();

        private List<SupplierRow> _suppliers = new List<SupplierRow>();

        #endregion


        #region Constructor

        public ucSuppliers()
        {
            InitializeComponent();

            BuildShell();

            ConfigureSuppliersGrid();

            dgvSuppliers.CellFormatting += dgvSuppliers_CellFormatting;

            dgvSuppliers.CellContentClick += dgvSuppliers_CellContentClick;

            // التحميل في حدث Load بعد ما الشاشة ترسم، مش في الـconstructor.
            Load += (_, _) => LoadScreenData();
        }

        private bool _dataLoaded;

        private async void LoadScreenData()
        {
            if (_dataLoaded)
                return;

            _dataLoaded = true;

            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    await Task.Yield();

                    LoadSuppliers();
                },
                "جارٍ تحميل الموردين...",
                "ucSuppliers.LoadScreenData",
                retry: () =>
                {
                    _dataLoaded = false;
                    LoadScreenData();
                });
        }

        #endregion


        #region Configure Grid

        private void ConfigureSuppliersGrid()
        {
            dgvSuppliers.AutoGenerateColumns = false;

            dgvSuppliers.Columns.Clear();

            dgvSuppliers.AllowUserToAddRows = false;
            dgvSuppliers.AllowUserToDeleteRows = false;
            dgvSuppliers.AllowUserToResizeRows = false;

            dgvSuppliers.ReadOnly = true;

            dgvSuppliers.MultiSelect = false;

            dgvSuppliers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSuppliers.RowHeadersVisible = false;

            dgvSuppliers.RightToLeft = RightToLeft.Yes;

            dgvSuppliers.BackgroundColor = clsTheme.Surface;

            dgvSuppliers.BorderStyle = BorderStyle.None;

            dgvSuppliers.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvSuppliers.GridColor =
                Color.FromArgb(230, 234, 238);

            dgvSuppliers.EnableHeadersVisualStyles = false;

            dgvSuppliers.ColumnHeadersHeight = 50;

            dgvSuppliers.RowTemplate.Height = 48;


            // Header

            dgvSuppliers.ColumnHeadersDefaultCellStyle.BackColor =
                clsTheme.SurfaceAlt;

            dgvSuppliers.ColumnHeadersDefaultCellStyle.ForeColor =
                clsTheme.TextHeading;

            dgvSuppliers.ColumnHeadersDefaultCellStyle.Font =
                clsTheme.Font(10F, FontStyle.Bold);

            dgvSuppliers.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // Cells

            dgvSuppliers.DefaultCellStyle.BackColor =
                clsTheme.Surface;

            dgvSuppliers.DefaultCellStyle.ForeColor =
                clsTheme.TextHeading;

            dgvSuppliers.DefaultCellStyle.Font =
                clsTheme.Font(9.5F);

            dgvSuppliers.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvSuppliers.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(247, 249, 252);

            dgvSuppliers.DefaultCellStyle.SelectionForeColor =
                clsTheme.TextHeading;


            // ==========================================
            // اسم المورد
            // ==========================================

            DataGridViewTextBoxColumn supplierName =
                new DataGridViewTextBoxColumn();

            supplierName.Name = "SupplierName";
            supplierName.HeaderText = "اسم المورد";
            supplierName.DataPropertyName = "Name";

            supplierName.FillWeight = 150;

            supplierName.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            supplierName.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            supplierName.DefaultCellStyle.Font =
                clsTheme.Font(9.5F, FontStyle.Bold);

            dgvSuppliers.Columns.Add(supplierName);


            // ==========================================
            // الشخص المسؤول
            // ==========================================

            DataGridViewTextBoxColumn contactPerson =
                new DataGridViewTextBoxColumn();

            contactPerson.Name = "ContactPerson";
            contactPerson.HeaderText = "الشخص المسؤول";
            contactPerson.DataPropertyName = "ContactPerson";

            contactPerson.FillWeight = 130;

            contactPerson.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvSuppliers.Columns.Add(contactPerson);


            // ==========================================
            // التليفون
            // ==========================================

            DataGridViewTextBoxColumn phone =
                new DataGridViewTextBoxColumn();

            phone.Name = "Phone";
            phone.HeaderText = "التليفون";
            phone.DataPropertyName = "Phone";

            phone.FillWeight = 110;

            phone.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvSuppliers.Columns.Add(phone);


            // ==========================================
            // إجمالي المشتريات
            // ==========================================

            DataGridViewTextBoxColumn totalPurchases =
                new DataGridViewTextBoxColumn();

            totalPurchases.Name = "TotalPurchases";
            totalPurchases.HeaderText = "إجمالي المشتريات";
            totalPurchases.DataPropertyName = "TotalPurchases";

            totalPurchases.FillWeight = 130;

            totalPurchases.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            totalPurchases.DefaultCellStyle.Format = "#,##0 ج";

            dgvSuppliers.Columns.Add(totalPurchases);


            // ==========================================
            // مديونيتنا
            // ==========================================

            DataGridViewTextBoxColumn debt =
                new DataGridViewTextBoxColumn();

            debt.Name = "Debt";
            debt.HeaderText = "مديونيتنا";
            debt.DataPropertyName = "Debt";

            debt.FillWeight = 110;

            debt.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            debt.DefaultCellStyle.Format = "#,##0 ج";

            dgvSuppliers.Columns.Add(debt);


            // ==========================================
            // آخر طلبية
            // ==========================================

            DataGridViewTextBoxColumn lastOrder =
                new DataGridViewTextBoxColumn();

            lastOrder.Name = "LastOrder";
            lastOrder.HeaderText = "آخر طلبية";
            lastOrder.DataPropertyName = "LastOrderDate";

            lastOrder.FillWeight = 110;

            lastOrder.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            lastOrder.DefaultCellStyle.Format = "d/M/yyyy";

            dgvSuppliers.Columns.Add(lastOrder);


            // ==========================================
            // الإجراءات
            // ==========================================

            DataGridViewButtonColumn accountColumn =
                new DataGridViewButtonColumn();

            accountColumn.Name = "Account";
            accountColumn.HeaderText = "الإجراءات";

            accountColumn.Text = "كشف حساب";

            accountColumn.UseColumnTextForButtonValue = true;

            accountColumn.FillWeight = 95;

            accountColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            accountColumn.FlatStyle = FlatStyle.Flat;

            accountColumn.DefaultCellStyle.BackColor =
                clsTheme.Surface;

            accountColumn.DefaultCellStyle.SelectionBackColor =
                clsTheme.Surface;

            accountColumn.DefaultCellStyle.ForeColor =
                clsTheme.SlateFaint;

            dgvSuppliers.Columns.Add(accountColumn);


            // ==========================================
            // طلبية
            // ==========================================

            DataGridViewButtonColumn orderColumn =
                new DataGridViewButtonColumn();

            orderColumn.Name = "Order";
            orderColumn.HeaderText = "";

            orderColumn.Text = "طلبية";

            orderColumn.UseColumnTextForButtonValue = true;

            orderColumn.FillWeight = 70;

            orderColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            orderColumn.FlatStyle = FlatStyle.Flat;

            orderColumn.DefaultCellStyle.BackColor =
                clsTheme.Surface;

            orderColumn.DefaultCellStyle.SelectionBackColor =
                clsTheme.Surface;

            orderColumn.DefaultCellStyle.ForeColor =
                clsTheme.SlateFaint;

            dgvSuppliers.Columns.Add(orderColumn);


            // ==========================================
            // دفع
            // ==========================================

            DataGridViewButtonColumn paymentColumn =
                new DataGridViewButtonColumn();

            paymentColumn.Name = "Payment";
            paymentColumn.HeaderText = "";

            paymentColumn.Text = "دفع";

            paymentColumn.UseColumnTextForButtonValue = true;

            paymentColumn.FillWeight = 65;

            paymentColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            paymentColumn.FlatStyle = FlatStyle.Flat;

            paymentColumn.DefaultCellStyle.BackColor =
                clsTheme.Surface;

            paymentColumn.DefaultCellStyle.SelectionBackColor =
                clsTheme.Surface;

            paymentColumn.DefaultCellStyle.ForeColor =
                clsTheme.SlateFaint;

            dgvSuppliers.Columns.Add(paymentColumn);
        }

        #endregion


        #region Load Suppliers

        /// <summary>
        /// بيحمّل الموردين من الداتابيز: بيانات المورد من GetAll، والإجماليات وآخر طلبية من GetPerformance.
        /// </summary>
        /// <summary>
        /// الشاشة كانت هيدر فوق وجدول بإحداثيات ثابتة، فبينهم فراغ ثابت والجدول مش بياخد المساحة. بقت حاوية واحدة بصفين.
        /// </summary>
        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { sabraPanel1, dgvSuppliers };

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

        private void LoadSuppliers()
        {
            clsBusy.Begin(this);

            try
            {
                LoadSuppliersCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private void LoadSuppliersCore()
        {
            try
            {
                var allResult = _supplierBusiness.GetAll();

                if (!allResult.Success)
                {
                    _suppliers = new List<SupplierRow>();
                    BindSuppliers();
                    UpdateSuppliersCount();

                    MessageBox.Show(
                        "تعذر تحميل قائمة الموردين.\n\n" + allResult.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                var performanceResult = _supplierBusiness.GetPerformance();

                // فشل قراءة الإجماليات مش صفر مشتريات: بنعلّم القيم إنها غير متاحة
                // بدل ما صاحب المحل يقيّم مورد على أساس أرقام ناقصة.
                bool performanceAvailable = performanceResult != null
                                            && performanceResult.Success
                                            && performanceResult.Data != null;

                var performanceById = performanceAvailable
                    ? performanceResult.Data.ToDictionary(p => p.SupplierID)
                    : new Dictionary<int, SupplierPerformanceView>();

                if (!performanceAvailable)
                {
                    SabraToast.Warning(this,
                        "إجماليات الموردين مش متاحة دلوقتي: " +
                        (performanceResult?.Message ?? "تعذر التحميل"));
                }

                _suppliers = (allResult.Data ?? new List<Supplier>())
                    .Select(supplier =>
                    {
                        performanceById.TryGetValue(supplier.SupplierID, out var perf);

                        return new SupplierRow
                        {
                            ID = supplier.SupplierID,
                            Name = supplier.SupplierName ?? string.Empty,
                            ContactPerson = supplier.ContactPerson ?? string.Empty,
                            Phone = supplier.PhoneNumber ?? string.Empty,
                            TotalPurchases = perf?.TotalPurchased,
                            Debt = perf?.CurrentBalance ?? supplier.SupplierBalance,
                            LastOrderDate = perf?.LastOrderDate,
                            TotalOrders = perf?.TotalOrders,
                            PerformanceAvailable = performanceAvailable
                        };
                    })
                    .OrderBy(row => row.Name)
                    .ToList();

                BindSuppliers();
                UpdateSuppliersCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حصل خطأ أثناء تحميل الموردين.\n\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>بيربط الصفوف اللي في الذاكرة بالجريد.</summary>
        private void BindSuppliers()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("ContactPerson", typeof(string));
            dt.Columns.Add("Phone", typeof(string));
            // العمود بيقبل نص كمان عشان نقدر نكتب «غير متاح» بدل صفر مضلل.
            dt.Columns.Add("TotalPurchases", typeof(object));
            dt.Columns.Add("Debt", typeof(decimal));
            dt.Columns.Add("LastOrderDate", typeof(DateTime));

            foreach (var supplier in _suppliers)
            {
                dt.Rows.Add(
                    supplier.ID,
                    supplier.Name,
                    supplier.ContactPerson,
                    supplier.Phone,
                    supplier.TotalPurchases.HasValue
                        ? (object)supplier.TotalPurchases.Value
                        : (supplier.PerformanceAvailable ? 0m : "غير متاح"),
                    supplier.Debt,
                    supplier.LastOrderDate.HasValue
                        ? (object)supplier.LastOrderDate.Value
                        : DBNull.Value);
            }

            dgvSuppliers.DataSource = dt;
        }

        #endregion


        #region Suppliers Count

        private void UpdateSuppliersCount()
        {
            if (lblNumberOfSuppliers == null)
                return;

            var totalDebt = _suppliers.Sum(row => row.Debt > 0 ? row.Debt : 0m);

            lblNumberOfSuppliers.Text = totalDebt > 0
                ? $"{_suppliers.Count} مورد مسجل — إجمالي المديونية {totalDebt:N0} ج"
                : $"{_suppliers.Count} مورد مسجل";
        }

        #endregion


        #region Add Supplier

        private void sbtnAddSupplier_Click(object sender, EventArgs e)
        {
            using var form = new frmSupplierEdit();

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            LoadSuppliers();

            OpenScreenWithSupplierData?.Invoke(
                this,
                new SupplierEventArgs(SupplierAction.Add, form.SavedSupplier?.SupplierID ?? 0));
        }

        #endregion


        #region Export Excel

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.Rows.Count == 0)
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
                dgvSuppliers,
                "",
                "قائمة الموردين"
            );
        }

        #endregion


        #region Print

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.Rows.Count == 0)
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
                dgvSuppliers,
                "قائمة الموردين"
            );
        }

        #endregion


        #region Supplier Count Click

        #endregion


        #region Cell Formatting

        private void dgvSuppliers_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            // اسم المورد

            if (dgvSuppliers.Columns[e.ColumnIndex].Name ==
                "SupplierName")
            {
                e.CellStyle.Font =
                    clsTheme.Font(9.5F, FontStyle.Bold);
            }


            // المديونية

            if (dgvSuppliers.Columns[e.ColumnIndex].Name ==
                "Debt")
            {
                if (e.Value != null &&
                    decimal.TryParse(
                        e.Value.ToString(),
                        out decimal debt))
                {
                    if (debt > 0)
                    {
                        e.CellStyle.ForeColor =
                            clsTheme.Danger;

                        e.CellStyle.Font =
                            clsTheme.Font(9F, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle.ForeColor =
                            Color.FromArgb(145, 160, 180);
                    }
                }
            }
        }

        #endregion


        #region Grid Actions

        private void dgvSuppliers_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var row = dgvSuppliers.Rows[e.RowIndex];

            if (row.Cells["ID"].Value == null ||
                !int.TryParse(row.Cells["ID"].Value.ToString(), out int supplierID) ||
                supplierID <= 0)
                return;

            string columnName = dgvSuppliers.Columns[e.ColumnIndex].Name;

            switch (columnName)
            {
                case "Account":
                    OpenSupplierStatement(supplierID);
                    break;

                case "Order":
                    CreateSupplierOrder(supplierID);
                    break;

                case "Payment":
                    PaySupplier(supplierID);
                    break;
            }
        }

        #endregion


        #region Supplier Statement

        private void OpenSupplierStatement(int supplierID)
        {
            OpenScreenWithSupplierData?.Invoke(
                this,
                new SupplierEventArgs(SupplierAction.Statement, supplierID));
        }

        #endregion


        #region Supplier Order

        private void CreateSupplierOrder(int supplierID)
        {
            OpenScreenWithSupplierData?.Invoke(
                this,
                new SupplierEventArgs(SupplierAction.Order, supplierID));
        }

        #endregion


        #region Supplier Payment

        /// <summary>
        /// دفع مستحقات مورد: بينقص مديونيتنا له بمقدار المبلغ، والحركة بتتسجل
        /// في سجل الأنشطة بسبب مكتوب. مش بيسمح بمبلغ أكبر من المديونية.
        /// </summary>
        private void PaySupplier(int supplierID)
        {
            var supplier = _suppliers.FirstOrDefault(row => row.ID == supplierID);

            if (supplier == null)
                return;

            if (supplier.Debt <= 0)
            {
                SabraToast.Success(this, "مفيش مديونية مستحقة للمورد ده.");

                return;
            }

            var input = SabraDialogs.PromptAmountAndReason(
                "دفع مستحقات مورد",
                $"المورد: {supplier.Name}\nالمديونية الحالية: {supplier.Debt:N2} ج",
                "المبلغ المدفوع");

            if (input == null)
                return;

            if (input.Amount <= 0)
            {
                MessageBox.Show("المبلغ لازم يكون أكبر من صفر.", "بيانات ناقصة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (input.Amount > supplier.Debt)
            {
                MessageBox.Show(
                    $"المبلغ أكبر من المديونية ({supplier.Debt:N2} ج). لو عايز تدفع زيادة كدفعة مقدمة، " +
                    "استخدم تسوية رصيد المورد.",
                    "المبلغ كبير",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // delta سالب = بينقص اللي علينا للمورد
            var result = _supplierBusiness.AdjustBalance(supplierID, -input.Amount, input.Reason);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر تسجيل الدفعة",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSuppliers();

            SabraToast.Success(this, $"تم تسجيل دفعة {input.Amount:N2} ج للمورد {supplier.Name}.");
        }

        #endregion

        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvSuppliers);

            // لو الباني المشترك ما قدرش يبني (شكل شاشة غير متوقع)، بنرجع
            // للهيكل القديم بدل ما الشاشة تفضل بإحداثيات المصمم.
            if (_shell != null)
                _rootLayout = _shell.ChipsHost;
            else
                BuildRootLayout();
        }

        private clsScreenShell _shell;
    }
}
