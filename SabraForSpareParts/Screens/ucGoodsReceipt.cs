using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucGoodsReceipt : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadAvailablePurchaseOrders();
        }

        private BindingList<ReceiptItemModel> _receiptItems;
        private readonly clsPurchaseOrderBusiness _purchaseOrderBusiness = new();
        private PurchaseOrder _selectedOrder;
        private bool _isSaved = false;

        private SabraDateTimePicker _receiptDatePicker;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public ucGoodsReceipt()
        {
            InitializeComponent();

            BuildReceiptDatePicker();

            BuildFormLayout();

            // مهم حتى لا يتكرر تحميل الصفحة أكثر من مرة
            this.Load += ucGoodsReceipt_Load;
        }

        /// <summary>
        /// الشاشة كانت: هيدر دوك، كارت الاستلام عند ١٥٩ بارتفاع ٦٦١، وشريط
        /// الأزرار عند ٩٠٣ — يعني بعد الكارت بشريط فراغ، والشاشة أطول من محتواها.
        /// بقت حاوية واحدة: هيدر، كارت الاستلام (بيمتد)، وشريط الأزرار بارتفاعه.
        /// </summary>
        /// <summary>
        /// الإيصال: هيدر / بيانات الرأس (عنوان كل حقل مع حقله) / جدول الأصناف /
        /// أزرار الحفظ ثابتة تحت.
        /// </summary>
        private void BuildFormLayout()
        {
            if (_rootLayout != null)
                return;

            // الجدول بياخد صف لوحده بدل ما يكون جوه بانل التفاصيل.
            if (dgvPurchaseOrderDetails != null && dgvPurchaseOrderDetails.Parent != null)
                dgvPurchaseOrderDetails.Parent.Controls.Remove(dgvPurchaseOrderDetails);

            var flow = clsFormFlow.Build(sabraPanel2);

            Control header = clsFormShell.HeaderControl(this, sabraPanel1);

            dgvPurchaseOrderDetails.Dock = DockStyle.Fill;
            dgvPurchaseOrderDetails.Margin = new Padding(0);

            sabraPanel3.Dock = DockStyle.Fill;
            sabraPanel3.Margin = new Padding(0);

            clsFormFlow.ArrangeButtons(sabraPanel3);

            _rootLayout = clsScreenRows.Build(this)
                .AddRow(header, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .AddRow(flow.Body, 0.3, 130, 260)
                .Grid(dgvPurchaseOrderDetails)
                .AddRow(sabraPanel3, 0, 64, 72)
                .Apply();
        }

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsScreenHeader.Height + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel3.Height), 200) + clsMetrics.RowGap));

            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            // الهيدر القديم بيتشال وبيتبني مكانه الهيدر الموحّد (نفس الأزرار).
            Control[] rows = { clsFormShell.HeaderControl(this, sabraPanel1), sabraPanel2, sabraPanel3 };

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

        #region Load

        private void ucGoodsReceipt_Load(object sender, EventArgs e)
        {
            InitializeReceipt();
        }

        private void InitializeReceipt()
        {
            SetupDataGridView();
            SetupButtons();
            LoadAvailablePurchaseOrders();
        }

        #endregion

        #region Header

        private void SetupHeader()
        {
            if (_selectedOrder == null)
            {
                lblNewPurchaseOrderNumber.Text = "—";
                lblNewPurchaseOrderSupplier.Text = "لا يوجد أمر شراء محدد";
                lblNewPurchaseOrderReciveDate.Text = "—";
                lblNumberAndtheSupplierOfTheOrder.Text = "اختر أمر شراء للاستلام";
                return;
            }

            lblNewPurchaseOrderNumber.Text = _selectedOrder.POID.ToString();
            lblNewPurchaseOrderSupplier.Text = _selectedOrder.SupplierName;
            lblNewPurchaseOrderReciveDate.Text = DateTime.Today.ToString(clsFormat.DatePattern);
            lblNumberAndtheSupplierOfTheOrder.Text =
                $"أمر شراء رقم {_selectedOrder.POID} — {_selectedOrder.SupplierName}";
        }

        #endregion

        #region DataGridView Setup

        private void SetupDataGridView()
        {
            if (dgvPurchaseOrderDetails == null)
                return;

            dgvPurchaseOrderDetails.DataSource = null;
            dgvPurchaseOrderDetails.Columns.Clear();

            dgvPurchaseOrderDetails.AutoGenerateColumns = false;
            dgvPurchaseOrderDetails.AllowUserToAddRows = false;
            dgvPurchaseOrderDetails.AllowUserToDeleteRows = false;
            dgvPurchaseOrderDetails.AllowUserToResizeRows = false;

            dgvPurchaseOrderDetails.RowHeadersVisible = false;

            dgvPurchaseOrderDetails.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            dgvPurchaseOrderDetails.MultiSelect = false;

            dgvPurchaseOrderDetails.EditMode =
                DataGridViewEditMode.EditOnKeystrokeOrF2;

            dgvPurchaseOrderDetails.RightToLeft =
                RightToLeft.Yes;

            dgvPurchaseOrderDetails.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPurchaseOrderDetails.RowTemplate.Height = 45;

            dgvPurchaseOrderDetails.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvPurchaseOrderDetails.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            dgvPurchaseOrderDetails.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvPurchaseOrderDetails.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvPurchaseOrderDetails.ColumnHeadersHeight = 48;

            // منع تغيير حجم الأعمدة
            foreach (DataGridViewColumn column in dgvPurchaseOrderDetails.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            #region Item Name

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ItemName",
                    HeaderText = "اسم القطعة",
                    DataPropertyName = "ItemName",
                    ReadOnly = true,
                    FillWeight = 30
                });

            #endregion

            #region Required Quantity

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RequiredQuantity",
                    HeaderText = "الكمية المطلوبة",
                    DataPropertyName = "RequiredQuantity",
                    ReadOnly = true,
                    FillWeight = 14
                });

            #endregion

            #region Previously Received

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PreviouslyReceived",
                    HeaderText = "المستلم سابقاً",
                    DataPropertyName = "PreviouslyReceived",
                    ReadOnly = true,
                    FillWeight = 14
                });

            #endregion

            #region Remaining Quantity

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RemainingQuantity",
                    HeaderText = "المتبقي",
                    DataPropertyName = "RemainingQuantity",
                    ReadOnly = true,
                    FillWeight = 14
                });

            #endregion

            #region Received Today

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ReceivedToday",
                    HeaderText = "الكمية المستلمة اليوم",
                    DataPropertyName = "ReceivedToday",
                    ReadOnly = true,
                    FillWeight = 18
                });

            #endregion

            #region Note

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Note",
                    HeaderText = "ملاحظة",
                    DataPropertyName = "Note",
                    ReadOnly = false,
                    FillWeight = 20
                });

            #endregion

            dgvPurchaseOrderDetails.CellValidating -=
                dgvPurchaseOrderDetails_CellValidating;

            dgvPurchaseOrderDetails.CellValidating +=
                dgvPurchaseOrderDetails_CellValidating;

            dgvPurchaseOrderDetails.CellValueChanged -=
                dgvPurchaseOrderDetails_CellValueChanged;

            dgvPurchaseOrderDetails.CellValueChanged +=
                dgvPurchaseOrderDetails_CellValueChanged;

            dgvPurchaseOrderDetails.DataError -=
                dgvPurchaseOrderDetails_DataError;

            dgvPurchaseOrderDetails.DataError +=
                dgvPurchaseOrderDetails_DataError;
        }

        #endregion

        private void LoadAvailablePurchaseOrders()
        {
            var result = _purchaseOrderBusiness.GetAll();
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر تحميل أوامر الشراء",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // الأهلية بالمعرّف مش بالنص العربي: لو نص الحالة اتغير،
            // طلب مقفول كان ممكن يظهر كأنه قابل للاستلام.
            int fullyReceivedID = clsLookupCache.POStatusID(clsSystemNames.POFullyReceived);
            int cancelledID = clsLookupCache.POStatusID(clsSystemNames.POCancelled);

            var openOrders = (result.Data ?? new List<PurchaseOrder>())
                .Where(order => !IsClosedStatus(order, fullyReceivedID, cancelledID))
                .ToList();

            if (openOrders.Count == 0)
            {
                _selectedOrder = null;
                _receiptItems = new BindingList<ReceiptItemModel>();
                dgvPurchaseOrderDetails.DataSource = _receiptItems;
                SetupHeader();
                return;
            }

            var selected = ChoosePurchaseOrder(openOrders);
            if (selected == null)
                return;

            LoadPurchaseOrder(selected.POID);
        }

        private static bool IsClosedStatus(PurchaseOrder order, int fullyReceivedID, int cancelledID)
        {
            if (order == null)
                return true;

            if (order.StatusID > 0 && (order.StatusID == fullyReceivedID || order.StatusID == cancelledID))
                return true;

            // احتياطي لما البيانات المرجعية ناقصة: نفس الأسماء المعتمدة في النظام.
            return order.StatusName == clsSystemNames.POFullyReceived
                   || order.StatusName == clsSystemNames.POCancelled;
        }

        private PurchaseOrder ChoosePurchaseOrder(List<PurchaseOrder> orders)
        {
            // حتى لو فيه طلب واحد بس، بنأكده بدل ما نختاره في السكات:
            // الاختيار التلقائي كان ممكن يحمّل طلب مش اللي المستخدم قصده.
            if (orders.Count == 1)
            {
                var only = orders[0];

                bool confirmed = SabraDialogs.Confirm(
                    "استلام بضاعة",
                    $"فيه أمر شراء واحد مفتوح: #{only.POID} — {only.SupplierName} — {only.StatusName}." +
                    Environment.NewLine + Environment.NewLine + "تحمّله؟");

                return confirmed ? only : null;
            }

            using var form = new Form
            {
                Text = "اختيار أمر الشراء",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 600,
                Height = 400,
                RightToLeft = RightToLeft.Yes
            };

            var list = new ListBox
            {
                Dock = DockStyle.Fill,
                DataSource = orders,
                DisplayMember = "SupplierName"
            };
            list.Format += (_, e) =>
            {
                if (e.ListItem is PurchaseOrder order)
                    e.Value = $"#{order.POID} — {order.SupplierName} — {order.OrderDate:yyyy-MM-dd} — {order.StatusName}";
            };

            var choose = new Button { Text = "اختيار", DialogResult = DialogResult.OK, Dock = DockStyle.Right, Width = 100 };
            var cancel = new Button { Text = "إلغاء", DialogResult = DialogResult.Cancel, Dock = DockStyle.Left, Width = 100 };
            var buttons = new Panel { Dock = DockStyle.Bottom, Height = 45 };
            buttons.Controls.Add(choose);
            buttons.Controls.Add(cancel);
            form.Controls.Add(list);
            form.Controls.Add(buttons);
            form.AcceptButton = choose;
            form.CancelButton = cancel;

            return form.ShowDialog(this) == DialogResult.OK ? list.SelectedItem as PurchaseOrder : null;
        }

        private void LoadPurchaseOrder(int poID)
        {
            var result = _purchaseOrderBusiness.GetByID(poID);
            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(result.Message, "تعذر تحميل أمر الشراء",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedOrder = result.Data;
            _receiptItems = new BindingList<ReceiptItemModel>(_selectedOrder.Details.Select(detail =>
            {
                int previouslyReceived = detail.ReceivedQuantity;
                int remaining = Math.Max(0, detail.Quantity - previouslyReceived);
                return new ReceiptItemModel
                {
                    ItemId = detail.PartID,
                    ItemName = detail.PartName,
                    RequiredQuantity = detail.Quantity,
                    PreviouslyReceived = previouslyReceived,
                    ReceivedToday = remaining,
                    Note = string.Empty
                };
            }).ToList());

            dgvPurchaseOrderDetails.DataSource = _receiptItems;
            SetupHeader();
            CalculateReceiptSummary();
        }

        /// <summary>
        /// تاريخ الاستلام كان ليبل ثابت على النهارده. بقى بيكر (SabraDateTimePicker)
        /// في نفس مكانه، وقيمته هي اللي بتتبعت للداتابيز.
        /// </summary>
        private void BuildReceiptDatePicker()
        {
            if (sabraPanel2 == null || _receiptDatePicker != null)
                return;

            _receiptDatePicker = new SabraDateTimePicker
            {
                Location = new Point(74, 143),
                Size = new Size(268, 40),
                Font = clsTheme.Font(12F),
                Value = DateTime.Today,
                RightToLeft = RightToLeft.Yes,
                TabIndex = 0
            };

            sabraPanel2.Controls.Add(_receiptDatePicker);
            _receiptDatePicker.BringToFront();

            // الليبل القديم كان بيعرض النهارده ثابت — بنخفيه عشان مفيش رقمين متعارضين.
            if (lblNewPurchaseOrderReciveDate != null)
                lblNewPurchaseOrderReciveDate.Visible = false;

            _receiptDatePicker.ValueChanged += (_, _) =>
                lblNewPurchaseOrderReciveDate.Text = _receiptDatePicker.Value.ToString(clsFormat.DatePattern);
        }

        #region Buttons

        private void SetupButtons()
        {
            // لا يوجد شيء إجباري هنا.
            // الأحداث مرتبطة من الـ Designer بالأسماء الموجودة عندك.
        }

        #endregion

        #region Grid Validation

        private void dgvPurchaseOrderDetails_CellValidating(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPurchaseOrderDetails.Columns[e.ColumnIndex].Name !=
                "ReceivedToday")
                return;

            string value = e.FormattedValue?.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "يجب إدخال الكمية المستلمة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!int.TryParse(value, out int quantity))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "الكمية يجب أن تكون رقمًا صحيحًا.",
                    "قيمة غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (quantity < 0)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "لا يمكن أن تكون الكمية أقل من صفر.",
                    "قيمة غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var item =
                dgvPurchaseOrderDetails.Rows[e.RowIndex]
                .DataBoundItem as ReceiptItemModel;

            if (item == null)
                return;

            int maxAllowed =
                item.RequiredQuantity -
                item.PreviouslyReceived;

            if (quantity > maxAllowed)
            {
                e.Cancel = true;

                MessageBox.Show(
                    $"الكمية المستلمة لا يمكن أن تتجاوز الكمية المتبقية.\n\n" +
                    $"الكمية المطلوبة: {item.RequiredQuantity}\n" +
                    $"المستلم سابقاً: {item.PreviouslyReceived}\n" +
                    $"المتبقي: {maxAllowed}",
                    "كمية غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvPurchaseOrderDetails_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPurchaseOrderDetails.Columns[e.ColumnIndex].Name !=
                "ReceivedToday")
                return;

            var item =
                dgvPurchaseOrderDetails.Rows[e.RowIndex]
                .DataBoundItem as ReceiptItemModel;

            if (item == null)
                return;

            item.CalculateRemaining();

            CalculateReceiptSummary();
        }

        private void dgvPurchaseOrderDetails_DataError(
            object sender,
            DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;

            MessageBox.Show(
                "حدث خطأ في قيمة تم إدخالها داخل الجدول.",
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        #endregion

        #region Receipt Calculations

        private void CalculateReceiptSummary()
        {
            if (_receiptItems == null)
                return;

            foreach (var item in _receiptItems)
            {
                item.CalculateRemaining();
            }

            // لو عندك Labels للملخص تقدر تعرض البيانات فيها هنا.
            //
            // مثال:
            //
            // lblTotalItems.Text =
            //     _receiptItems.Count.ToString();
            //
            // lblTotalRequired.Text =
            //     _receiptItems.Sum(x => x.RequiredQuantity).ToString();
            //
            // lblTotalReceived.Text =
            //     _receiptItems.Sum(x => x.ReceivedToday).ToString();
            //
            // lblTotalRemaining.Text =
            //     _receiptItems.Sum(x => x.RemainingQuantity).ToString();
        }

        #endregion

        #region Save

        private void sabraButton1_Click(object sender, EventArgs e)
        {
            SaveReceipt();
        }

        private void SaveReceipt()
        {
            if (_selectedOrder == null || _receiptItems == null ||
                _receiptItems.Count == 0)
            {
                MessageBox.Show(
                    "مفيش أصناف في أمر الشراء.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // إنهاء أي تعديل حالي في الخلية
            dgvPurchaseOrderDetails.EndEdit();

            // تحديث البيانات
            CalculateReceiptSummary();

            int totalReceived =
                _receiptItems.Sum(x => x.ReceivedToday);

            if (totalReceived == 0)
            {
                MessageBox.Show(
                    "لم يتم إدخال أي كمية مستلمة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // إعادة تحقق من حالة الطلب قبل الحفظ: ممكن حد يكون استلمه بالكامل
            // أو ألغاه من جهاز تاني والشاشة لسه مفتوحة على نفس البيانات.
            var currentOrder = _purchaseOrderBusiness.GetByID(_selectedOrder.POID);

            if (currentOrder == null || !currentOrder.Success || currentOrder.Data == null)
            {
                MessageBox.Show(
                    "تعذر التأكد من حالة أمر الشراء، فما اتحفظش حاجة." + Environment.NewLine +
                    (currentOrder?.Message ?? string.Empty),
                    "حالة أمر الشراء غير مؤكدة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int fullyReceivedID = clsLookupCache.POStatusID(clsSystemNames.POFullyReceived);
            int cancelledID = clsLookupCache.POStatusID(clsSystemNames.POCancelled);

            if (IsClosedStatus(currentOrder.Data, fullyReceivedID, cancelledID))
            {
                MessageBox.Show(
                    $"أمر الشراء #{currentOrder.Data.POID} حالته بقت «{currentOrder.Data.StatusName}»، فمينفعش يستلم تاني.",
                    "أمر شراء مقفول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                LoadPurchaseOrder(currentOrder.Data.POID);

                return;
            }

            bool result = SabraDialogs.Confirm("تأكيد الاستلام", "هل أنت متأكد من حفظ عملية استلام البضاعة؟");

            if (!result)
                return;

            // بنبعت الكمية اللي المستخدم كتبها لكل سطر، والتاريخ اللي اختاره.
            var lines = _receiptItems
                .Where(item => item.ReceivedToday > 0)
                .Select(item => (item.ItemId, item.ReceivedToday))
                .ToList();

            DateTime? receivedAt = _receiptDatePicker?.Value.Date;

            var (receiveResult, missingProcedure) =
                _purchaseOrderBusiness.ReceiveGoodsPartial(_selectedOrder.POID, lines, receivedAt);

            // لو سكربت 08 مش متشغّل على الداتابيز، بنرجع للسلوك القديم بدل ما نرمي استثناء.
            if (missingProcedure)
            {
                DialogResult fallback = MessageBox.Show(
                    receiveResult.Message + "\n\nهل تريد الاستلام بالطريقة القديمة (استلام الأمر بالكامل)؟",
                    "الاستلام الجزئي غير متاح",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (fallback != DialogResult.Yes)
                    return;

                receiveResult = _purchaseOrderBusiness.ReceiveGoods(_selectedOrder.POID);
            }

            MessageBox.Show(receiveResult.Success
                    ? $"{receiveResult.Message}\nإجمالي الكمية المستلمة: {totalReceived}"
                    : receiveResult.Message, "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (receiveResult.Success)
            {
                _isSaved = true;
                LoadPurchaseOrder(_selectedOrder.POID);
            }
        }

        #endregion

        #region Cancel

        private void scbtnCancel_Click(object sender, EventArgs e)
        {
            bool result = SabraDialogs.Confirm("إلغاء الاستلام", "هل أنت متأكد من إلغاء عملية الاستلام؟\n\n" +
                "سيتم تجاهل التعديلات الحالية.");

            if (!result)
                return;

            ResetReceipt();
        }

        private void ResetReceipt()
        {
            _isSaved = false;

            LoadAvailablePurchaseOrders();

            SabraToast.Success(this, "تم إلغاء العملية وإعادة البيانات.");
        }

        #endregion

        #region New Purchase Order

        private void sbtnNewPurchaseOrder_Click(object sender, EventArgs e)
        {
            bool result = SabraDialogs.Confirm("عملية استلام جديدة", "هل تريد إنشاء عملية استلام جديدة؟\n\n" +
                "سيتم فقد أي تعديلات غير محفوظة.");

            if (!result)
                return;

            _isSaved = false;
            using var form = new Form
            {
                Text = "أمر شراء جديد",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized
            };
            form.Controls.Add(new ucNewPurchaseOrder { Dock = DockStyle.Fill });
            if (form.ShowDialog(this) == DialogResult.OK)
                LoadAvailablePurchaseOrders();
        }

        #endregion

        #region Export

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            if (dgvPurchaseOrderDetails.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات لتصديرها.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                dgvPurchaseOrderDetails.EndEdit();

                clsGlobalClass.ExportDataGridViewToExcel(
                    dgvPurchaseOrderDetails,
                    "GoodsReceipt",
                    "تقرير استلام البضائع");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تصدير البيانات.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Print

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvPurchaseOrderDetails.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات للطباعة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                dgvPurchaseOrderDetails.EndEdit();

                clsGlobalClass.PrintDataGridView(
                    dgvPurchaseOrderDetails,
                    "تقرير استلام البضائع");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء الطباعة.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Existing Events

        private void lblNumberAndtheSupplierOfTheOrder_Click(
            object sender,
            EventArgs e)
        {
            LoadAvailablePurchaseOrders();
        }

        private void dgvPurchaseOrderDetails_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        #endregion
    }

    #region Receipt Item Model

    public class ReceiptItemModel
    {
        public int ItemId { get; set; }

        public string ItemName { get; set; }

        public int RequiredQuantity { get; set; }

        public int PreviouslyReceived { get; set; }

        public int RemainingQuantity { get; set; }

        public int ReceivedToday { get; set; }

        public string Note { get; set; }

        public void CalculateRemaining()
        {
            RemainingQuantity =
                Math.Max(
                    0,
                    RequiredQuantity -
                    PreviouslyReceived -
                    ReceivedToday);
        }
    }

    #endregion
}
