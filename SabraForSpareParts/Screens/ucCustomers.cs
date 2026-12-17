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
    public partial class ucCustomers : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadCustomers();
        }

        #region Fields


        private readonly clsCustomerBusiness _customerBusiness =
            new clsCustomerBusiness();

        // مؤقت البحث: بيمنع طلب للداتابيز مع كل حرف.
        private readonly System.Windows.Forms.Timer _searchTimer = new System.Windows.Forms.Timer { Interval = 400 };

        private readonly BindingSource _customerSource = new BindingSource();

        private List<Customer> _customers =
            new List<Customer>();

        private bool _isLoading;

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public enum CustomerAction { Add, Statement, Invoice, Payment, Edit }

        public class CustomerEventArgs : EventArgs
        {

            public int CustomerID { get; }

            public CustomerAction Action { get; }
            public CustomerEventArgs(CustomerAction action, int customerID = 0)
            {
                Action = action;
                CustomerID = customerID;
            }
        }
        public event EventHandler<CustomerEventArgs> OpenScreenWithCustomerData;
        #endregion


        #region Constructor

        public ucCustomers()
        {
            InitializeComponent();

            ConfigureDataGridView();

            BuildShell();

            AttachActiveFilters();

            // Enter في خانة البحث = بحث فوراً (كيبورد فقط)
            if (stbxSearchForCustomer != null)
            {
                stbxSearchForCustomer.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;
                    e.SuppressKeyPress = true;
                    _searchTimer.Stop();
                    sbtnSearch?.PerformClick();
                };

                // البحث في الداتابيز بعد ما الكتابة تهدى، مش مع كل حرف.
                stbxSearchForCustomer.TextChanged += (_, _) =>
                {
                    _searchTimer.Stop();
                    _searchTimer.Start();
                };
            }
        }

        #endregion


        #region Load

        private void ucCustomers_Load(
            object sender,
            EventArgs e)
        {
            _searchTimer.Tick += (_, _) =>
            {
                _searchTimer.Stop();
                LoadCustomers();
            };

            LoadCustomers();
        }

        #endregion


        #region DataGridView Setup

        private void ConfigureDataGridView()
        {
            if (dgvCustomers == null)
                return;


            dgvCustomers.SuspendLayout();

            try
            {
                dgvCustomers.Columns.Clear();

                dgvCustomers.AutoGenerateColumns = false;

                dgvCustomers.AllowUserToAddRows = false;

                dgvCustomers.AllowUserToDeleteRows = false;

                dgvCustomers.ReadOnly = true;

                dgvCustomers.MultiSelect = false;

                dgvCustomers.RightToLeft =
                    RightToLeft.Yes;

                dgvCustomers.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvCustomers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvCustomers.RowTemplate.Height = 45;

                dgvCustomers.BackgroundColor =
                    clsTheme.Surface;

                dgvCustomers.BorderStyle =
                    BorderStyle.None;

                dgvCustomers.CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal;

                dgvCustomers.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

                dgvCustomers.EnableHeadersVisualStyles = false;

                dgvCustomers.ColumnHeadersHeight = 60;


                // Customer ID
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "CustomerID",
                        HeaderText = "رقم العميل",
                        DataPropertyName = "CustomerID",
                        FillWeight = 55,
                        Visible = false
                    });


                // اسم العميل
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "CustomerName",
                        HeaderText = "اسم العميل",
                        DataPropertyName = "CustomerName",
                        FillWeight = 150
                    });


                // الهاتف
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "Phone",
                        HeaderText = "التليفون",
                        DataPropertyName = "PhoneNumber",
                        FillWeight = 110
                    });


                // نوع العميل
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "CustomerType",
                        HeaderText = "نوع العميل",
                        DataPropertyName = "CustomerType",
                        FillWeight = 90
                    });


                // الرصيد المدين
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "DebitBalance",
                        HeaderText = "الرصيد",
                        DataPropertyName = "TotalBalance",
                        FillWeight = 90
                    });


                // الحد الائتماني
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "CreditLimit",
                        HeaderText = "الحد الائتماني",
                        DataPropertyName = "CreditLimit",
                        FillWeight = 90
                    });


                // آخر دفعة
                dgvCustomers.Columns.Add(
                    new DataGridViewTextBoxColumn
                    {
                        Name = "LastPaymentDate",
                        HeaderText = "آخر دفعة",
                        DataPropertyName = "LastPaymentDate",
                        FillWeight = 90
                    });


                // كشف الحساب
                dgvCustomers.Columns.Add(
                    new DataGridViewButtonColumn
                    {
                        Name = "btnStatement",
                        HeaderText = "كشف حساب",
                        Text = "كشف حساب",
                        UseColumnTextForButtonValue = true,
                        Width = 110,
                        MinimumWidth = 110,
                        FillWeight = 150,
                        FlatStyle = FlatStyle.Flat
                    });


                // فاتورة
                dgvCustomers.Columns.Add(
                    new DataGridViewButtonColumn
                    {
                        Name = "btnInvoice",
                        HeaderText = "فاتورة",
                        Text = "فاتورة",
                        UseColumnTextForButtonValue = true,
                        Width = 90,
                        MinimumWidth = 90,
                        FillWeight = 65,
                        FlatStyle = FlatStyle.Flat
                    });



                dgvCustomers.CellFormatting -=
                    dgvCustomers_CellFormatting;

                dgvCustomers.CellFormatting +=
                    dgvCustomers_CellFormatting;


                dgvCustomers.CellContentClick -=
                    dgvCustomers_CellContentClick;

                dgvCustomers.CellContentClick +=
                    dgvCustomers_CellContentClick;


                dgvCustomers.DataBindingComplete -=
                    dgvCustomers_DataBindingComplete;

                dgvCustomers.DataBindingComplete +=
                    dgvCustomers_DataBindingComplete;
            }
            finally
            {
                dgvCustomers.ResumeLayout();
            }
        }

        #endregion


        /// <summary>
        /// الشاشة كانت هيدر فوق وجدول بإحداثيات ثابتة، فبينهم فراغ ثابت
        /// والجدول مش بياخد المساحة المتاحة. بقت حاوية واحدة بصفوف.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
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
                RowCount = 2,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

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

            Control[] rows = { null, dgvCustomers };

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

        /// <summary>
        /// شريط فوق الجدول بيعرض الفلتر الشغال دلوقتي (البحث) مع زرار مسح،
        /// عشان المستخدم يعرف ليه القايمة قصيرة.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvCustomers == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            // الشريط بياخد صف في الحاوية بدل ما يتحط بإحداثيات فوق الجدول.
            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            if (_rootLayout != null)
                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 0);
            else
            {
                strip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                Controls.Add(strip);
                strip.BringToFront();
            }

            _activeFilters = clsActiveFilters
                .Attach(strip, LoadCustomers)
                .Add("بحث",
                    () => stbxSearchForCustomer.Text.Trim(),
                    () => stbxSearchForCustomer.Text = string.Empty);
        }

        #region Load Customers
        private void LoadCustomers()
        {
            clsBusy.Begin(this);

            try
            {
                LoadCustomersCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private void LoadCustomersCore()
        {
            if (_isLoading)
                return;

            _isLoading = true;

            try
            {

                OperationResult<List<Customer>> result;

                string searchText = stbxSearchForCustomer.Text.Trim();

                if (!string.IsNullOrEmpty(searchText))
                {
                    result = _customerBusiness.Search(searchText);
                }
                else
                {
                    result = _customerBusiness.GetAll();
                }

                if (result == null)
                {
                    ShowError("تعذر الحصول على بيانات العملاء.");
                    return;
                }

                if (!result.Success)
                {
                    ShowError(result.Message);
                    return;
                }

                _customers = result.Data ?? new List<Customer>();

                if (_customers.Count == 0)
                {
                    lblNumberOfCustomers.Text = "لا يوجد أي عميل مسجل";
                }
                else
                {
                    lblNumberOfCustomers.Text = $"{_customers.Count} عميل مسجل";
                }

                BindCustomers();

                _activeFilters?.Refresh();
            }
            catch (Exception ex)
            {
                ShowError($"حدث خطأ أثناء تحميل العملاء:\n\n{ex.Message}");
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void BindCustomers()
        {
            // بنحفظ العميل المختار ونرجّعه بعد التحديث، وبيربط على مصدر واحد
            // بدل ما الجدول يتبني من الأول مع كل بحث.
            int? selectedID = null;

            if (dgvCustomers.CurrentRow?.DataBoundItem is Customer selected)
                selectedID = selected.CustomerID;

            if (dgvCustomers.DataSource != _customerSource)
                dgvCustomers.DataSource = _customerSource;

            _customerSource.DataSource = _customers;
            _customerSource.ResetBindings(false);

            if (!selectedID.HasValue)
                return;

            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.DataBoundItem is Customer customer && customer.CustomerID == selectedID.Value)
                {
                    row.Selected = true;
                    break;
                }
            }
        }

        #endregion



        #region DataGrid Formatting

        private void dgvCustomers_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;


            string columnName =
                dgvCustomers
                    .Columns[e.ColumnIndex]
                    .Name;


            // =========================
            // الرصيد
            // =========================

            if (columnName == "DebitBalance")
            {
                decimal balance =
                    GetDecimalValue(e.Value);


                e.Value =
                    $"{balance:N0} ج";


                if (balance > 0)
                {
                    e.CellStyle.ForeColor =
                        clsTheme.DangerBright;

                    e.CellStyle.Font =
                        new Font(
                            dgvCustomers.Font,
                            FontStyle.Bold);
                }
                else if (balance < 0)
                {
                    e.CellStyle.ForeColor =
                        clsTheme.Success;

                    e.CellStyle.Font =
                        new Font(
                            dgvCustomers.Font,
                            FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor =
                        Color.Silver;
                }


                return;
            }


            // =========================
            // الحد الائتماني
            // =========================

            if (columnName == "CreditLimit")
            {
                decimal creditLimit =
                    GetDecimalValue(e.Value);


                if (creditLimit <= 0)
                {
                    e.Value =
                        "غير محدد";

                    e.CellStyle.ForeColor =
                        clsTheme.TextGray;
                }
                else
                {
                    e.Value =
                        $"{creditLimit:N0} ج";
                }


                return;
            }


            // =========================
            // آخر دفعة
            // =========================

            if (columnName == "LastPaymentDate")
            {
                if (e.Value == null ||
                    e.Value == DBNull.Value)
                {
                    e.Value =
                        "مفيش";

                    e.CellStyle.ForeColor =
                        Color.Silver;

                    return;
                }


                if (DateTime.TryParse(
                    e.Value.ToString(),
                    out DateTime date))
                {
                    e.Value =
                        date.ToString(
                            "dd/MM/yyyy");
                }


                return;
            }


            // =========================
            // نوع العميل
            // =========================

            if (columnName == "CustomerType")
            {
                e.CellStyle.ForeColor =
                    clsTheme.AccentRoyal;

                e.CellStyle.Font =
                    new Font(
                        dgvCustomers.Font,
                        FontStyle.Bold);
            }
        }


        private decimal GetDecimalValue(
            object value)
        {
            if (value == null ||
                value == DBNull.Value)
                return 0m;


            if (decimal.TryParse(
                value.ToString(),
                out decimal result))
            {
                return result;
            }


            return 0m;
        }

        #endregion


        #region Data Binding Complete

        private void dgvCustomers_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row
                    in dgvCustomers.Rows)
                {

                    row.Height = 45;
                }
            }
            catch (Exception ex)
            {
                // مش هنوقف الشاشة عشان تنسيق صف، بس بنسيب أثر بدل ما نبلع الخطأ.
                Sabra.DataLayer.clsLogger.Error(ex, "ucCustomers.DataBindingComplete");
            }
        }

        #endregion


        #region Grid Buttons

        private void dgvCustomers_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;


            if (!(dgvCustomers.Columns[e.ColumnIndex]
                is DataGridViewButtonColumn))
                return;


            var customer =
                GetCustomerFromRow(e.RowIndex);


            if (customer == null)
                return;


            string columnName =
                dgvCustomers
                    .Columns[e.ColumnIndex]
                    .Name;


            switch (columnName)
            {
                case "btnStatement":

                    OpenCustomerStatement(
                        customer);

                    break;


                case "btnInvoice":

                    CreateCustomerInvoice(
                        customer);

                    break;

            }
        }


        private Customer GetCustomerFromRow(
            int rowIndex)
        {
            if (rowIndex < 0 ||
                rowIndex >= dgvCustomers.Rows.Count)
                return null;


            var row =
                dgvCustomers.Rows[rowIndex];


            return row.DataBoundItem as Customer;
        }

        #endregion



        #region Print

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                clsGlobalClass.PrintDataGridView(
                    dgvCustomers,
                    "العملاء");
            }
            catch (Exception ex)
            {
                ShowError(
                    $"حدث خطأ أثناء الطباعة:\n\n{ex.Message}");
            }
        }

        #endregion


        #region Excel

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                clsGlobalClass.ExportDataGridViewToExcel(
                    dgvCustomers,
                    "العملاء",
                    "Customers");
            }
            catch (Exception ex)
            {
                ShowError(
                    $"حدث خطأ أثناء تصدير البيانات:\n\n{ex.Message}");
            }
        }

        #endregion


        #region Helpers

        private void ShowError(
            string message)
        {
            MessageBox.Show(
                message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        #endregion



        #region Customer Actions

        private void OpenCustomerStatement(
            Customer customer)
        {
            if (customer == null)
                return;

            OpenScreenWithCustomerData?.Invoke(this, new CustomerEventArgs(CustomerAction.Statement, customer.CustomerID));

        }


        private void CreateCustomerInvoice(
            Customer customer)
        {
            if (customer == null)
                return;
            OpenScreenWithCustomerData?.Invoke(this, new CustomerEventArgs(CustomerAction.Invoice, customer.CustomerID));

        }


        #endregion


        #region Add Customer

        private void sbtnAddCustomer_Click(
            object sender,
            EventArgs e)
        {
            OpenScreenWithCustomerData?.Invoke(this, new CustomerEventArgs(CustomerAction.Add, 0));

        }

        #endregion

        private void sbtnSearch_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }


        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvCustomers);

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

