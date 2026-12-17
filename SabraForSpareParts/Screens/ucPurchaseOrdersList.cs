using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucPurchaseOrdersList : SabraUserControl // تأكد من وراثة الكنترول الصحيح لمشروعك
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadPurchaseOrders();
        }

        private readonly clsPurchaseOrderBusiness _purchaseOrderBusiness = new();
        private List<PurchaseOrder> _purchaseOrders = new();

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public ucPurchaseOrdersList()
        {
            InitializeComponent();

            BuildShell();

            // ربط حدث التنسيق لتلوين الخلايا (الحالة والمتبقي)
            if (dgvPurchaseOrdars != null)
            {
                dgvPurchaseOrdars.CellFormatting += DgvPurchaseOrdars_CellFormatting;
            }
        }

        private void ucPurchaseOrdersList_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadPurchaseOrders();
        }

        // إعداد أعمدة الجدول برمجياً لتطابق الصورة
        private void SetupDataGridView()
        {
            dgvPurchaseOrdars.AutoGenerateColumns = false;
            dgvPurchaseOrdars.Columns.Clear();
            dgvPurchaseOrdars.AllowUserToAddRows = false;
            dgvPurchaseOrdars.RowTemplate.Height = 40;
            dgvPurchaseOrdars.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPurchaseOrdars.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "POID", HeaderText = "رقم أمر الشراء", DataPropertyName = "POID", Width = 120 });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Supplier", HeaderText = "المورد", DataPropertyName = "SupplierName", Width = 180 });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "التاريخ", DataPropertyName = "OrderDate", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "الإجمالي", DataPropertyName = "TotalAmount", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Paid", HeaderText = "المدفوع", DataPropertyName = "PaidAmount", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });

            // عمود المتبقي سيتم تلوينه في حدث CellFormatting
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Remaining", HeaderText = "المتبقي", DataPropertyName = "Remaining", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });

            // عمود الحالة سيتم تلوينه أيضاً
            dgvPurchaseOrdars.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "الحالة", DataPropertyName = "StatusName", Width = 120 });

            // أزرار الإجراءات
            dgvPurchaseOrdars.Columns.Add(new DataGridViewButtonColumn { Name = "btnView", HeaderText = "الإجراءات", Text = "عرض", UseColumnTextForButtonValue = true, Width = 60 });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewButtonColumn { Name = "btnReceive", HeaderText = "", Text = "استلام", UseColumnTextForButtonValue = true, Width = 60 });
            dgvPurchaseOrdars.Columns.Add(new DataGridViewButtonColumn { Name = "btnPay", HeaderText = "", Text = "دفع", UseColumnTextForButtonValue = true, Width = 60 });
        }

        /// <summary>
        /// الشاشة كانت هيدر فوق وجدول بإحداثيات ثابتة، فبينهم فراغ ثابت
        /// والجدول مش بياخد المساحة المتاحة. بقت حاوية واحدة بصفوف.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvPurchaseOrdars);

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

            Control[] rows = { sabraPanel1,  dgvPurchaseOrdars };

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

        private readonly BindingSource _poSource = new BindingSource();

        private void LoadPurchaseOrders()
        {
            var result = _purchaseOrderBusiness.GetAll();
            if (!result.Success)
            {
                _purchaseOrders.Clear();
                dgvPurchaseOrdars.DataSource = null;
                lblNumberOfInvoices.Text = "تعذر تحميل أوامر الشراء";
                MessageBox.Show(result.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // بنحفظ أمر الشراء المختار ونرجّعه بعد التحديث، والربط على مصدر واحد
            // بدل ما الجدول يتبني من الأول (DataSource = null) مع كل تحميل.
            int? selectedPOID = (dgvPurchaseOrdars.CurrentRow?.DataBoundItem as PurchaseOrder)?.POID;

            _purchaseOrders = result.Data ?? new List<PurchaseOrder>();

            if (dgvPurchaseOrdars.DataSource != _poSource)
                dgvPurchaseOrdars.DataSource = _poSource;

            _poSource.DataSource = _purchaseOrders;
            _poSource.ResetBindings(false);

            if (selectedPOID.HasValue)
            {
                foreach (DataGridViewRow row in dgvPurchaseOrdars.Rows)
                {
                    if (row.DataBoundItem is PurchaseOrder po && po.POID == selectedPOID.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            lblNumberOfInvoices.Text = $"عدد أوامر الشراء: {_purchaseOrders.Count}";
        }

        // تلوين الحالات والأرقام المتبقية بناءً على القيمة
        private void DgvPurchaseOrdars_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string columnName = dgvPurchaseOrdars.Columns[e.ColumnIndex].Name;
            var row = dgvPurchaseOrdars.Rows[e.RowIndex];
            string status = row.Cells["Status"].Value?.ToString();

            if (columnName == "btnReceive" && status == "مستلم بالكامل")
            {
                e.Value = "";
            }

            // تلوين عمود المتبقي
            if (columnName == "Remaining")
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal remaining) && remaining > 0)
                    e.CellStyle.ForeColor = clsTheme.DangerBright;
                else
                    e.CellStyle.ForeColor = clsTheme.TextStrong;

                e.CellStyle.Font = new Font(dgvPurchaseOrdars.Font, FontStyle.Bold);
            }

            // تلوين عمود الحالة
            if (columnName == "Status")
            {
                e.CellStyle.Font = new Font(dgvPurchaseOrdars.Font, FontStyle.Bold);

                if (e.Value.ToString() == "مستلم بالكامل")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = clsTheme.SuccessDeep;
                }
                else
                {
                    e.CellStyle.BackColor = Color.Moccasin;
                    e.CellStyle.ForeColor = Color.DarkOrange;
                }
            }
        }

        // تفاعل المستخدم مع أزرار الجدول (عرض، استلام، دفع)
        private void dgvPurchaseOrdars_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvPurchaseOrdars.Rows[e.RowIndex].DataBoundItem is PurchaseOrder order)
            {
                string colName = dgvPurchaseOrdars.Columns[e.ColumnIndex].Name;

                if (colName == "btnView")
                {
                    ShowPurchaseOrder(order);
                }
                else if (colName == "btnReceive" && order.StatusName != "مستلم بالكامل")
                {
                    if (!SabraDialogs.Confirm("استلام البضاعة", $"تأكيد استلام أمر الشراء رقم {order.POID} بالكامل؟"))
                        return;

                    var result = _purchaseOrderBusiness.ReceiveGoods(order.POID);
                    SabraToast.Success(this, result.Message);
                    if (result.Success) LoadPurchaseOrders();
                }
                else if (colName == "btnPay" && order.Remaining > 0)
                {
                    PaySupplier(order);
                }
            }
        }

        // أحداث الأزرار العلوية
        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(dgvPurchaseOrdars, "قائمة أوامر الشراء");
        }

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(dgvPurchaseOrdars,"PO", "قائمة أوامر الشراء");
        }

        private void sbtnNewPurchaseOrder_Click(object sender, EventArgs e)
        {
            using var form = new Form
            {
                Text = "أمر شراء جديد",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized
            };
            form.Controls.Add(new ucNewPurchaseOrder { Dock = DockStyle.Fill });
            form.ShowDialog(this);
            LoadPurchaseOrders();
        }

        private void lblNumberOfInvoices_Click(object sender, EventArgs e)
        {
            if (dgvPurchaseOrdars != null)
                lblNumberOfInvoices.Text = $"عدد أوامر الشراء: {dgvPurchaseOrdars.Rows.Count}";
        }

        /// <summary>
        /// تفاصيل أمر الشراء بتتجاب في الخلفية، فالنافذة مش بتتجمّد وقت القراءة.
        /// </summary>
        private async void ShowPurchaseOrder(PurchaseOrder order)
        {
            OperationResult<PurchaseOrder> result = null;

            clsBusy.Begin(this);

            try
            {
                result = await Task.Run(() => _purchaseOrderBusiness.GetByID(order.POID));
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucPurchaseOrdersList.ShowPurchaseOrder");
            }
            finally
            {
                clsBusy.End(this);
            }

            if (IsDisposed)
                return;

            if (result == null || !result.Success || result.Data == null)
            {
                MessageBox.Show(result?.Message ?? "تعذر تحميل تفاصيل أمر الشراء", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            var details = result.Data;
            string lines = string.Join(Environment.NewLine, details.Details.Select(item =>
                $"• {item.PartName}: {item.Quantity} × {item.UnitPrice:N2} = {item.LineTotal:N2}"));

            MessageBox.Show($"أمر الشراء: {details.POID}\nالمورد: {details.SupplierName}\n" +
                $"التاريخ: {details.OrderDate:yyyy-MM-dd}\nالحالة: {details.StatusName}\n" +
                $"الإجمالي: {details.TotalAmount:N2}\nالمدفوع: {details.PaidAmount:N2}\n" +
                $"المتبقي: {details.Remaining:N2}\n\n{lines}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PaySupplier(PurchaseOrder order)
        {
            var methods = clsLookupCache.PaymentMethods;
            if (methods == null || methods.Count == 0)
            {
                MessageBox.Show(clsSystemNames.NoPaymentMethods, "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new Form
            {
                Text = $"سداد أمر الشراء رقم {order.POID}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 420,
                Height = 220,
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            var amount = new NumericUpDown { Minimum = 0.01m, Maximum = Math.Max(order.Remaining, 0.01m), DecimalPlaces = 2, Increment = 1, Dock = DockStyle.Left };
            var method = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = methods, DisplayMember = "MethodName", ValueMember = "PaymentMethodID", Dock = DockStyle.Fill };
            var save = new Button { Text = "تسجيل السداد", Width = 110 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = $"المتبقي: {order.Remaining:N2}", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.SetColumnSpan(layout.GetControlFromPosition(0, 0), 2);
            clsTableLayoutSafe.Place(layout, new Label { Text = "المبلغ", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            clsTableLayoutSafe.Place(layout, amount, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "طريقة الدفع", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            clsTableLayoutSafe.Place(layout, method, 1, 2);
            clsTableLayoutSafe.Place(layout, buttons, 0, 3);
            layout.SetColumnSpan(buttons, 2);
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            form.Controls.Add(layout);
            form.CancelButton = cancel;

            save.Click += (_, _) =>
            {
                if (method.SelectedValue == null || !int.TryParse(method.SelectedValue.ToString(), out int methodID))
                    return;
                var result = _purchaseOrderBusiness.PaySupplier(order.POID, amount.Value, methodID);
                SabraToast.Success(this, result.Message);
                if (result.Success)
                {
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadPurchaseOrders();
        }
    }
}