using System;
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
    public partial class ucNewPurchaseOrder : SabraUserControl, IUnsavedState
    {
        #region Models

        private class PurchaseOrderLine : INotifyPropertyChanged
        {
            private int requiredQuantity;
            private decimal unitPrice;

            public int PartID { get; set; }

            public string PartName { get; set; }

            public int RequiredQuantity
            {
                get => requiredQuantity;

                set
                {
                    if (requiredQuantity == value)
                        return;

                    requiredQuantity = value;

                    OnPropertyChanged(nameof(RequiredQuantity));
                    OnPropertyChanged(nameof(LineTotal));
                }

            }

            public decimal UnitPrice
            {
                get => unitPrice;

                set
                {
                    if (unitPrice == value)
                        return;

                    unitPrice = value;

                    OnPropertyChanged(nameof(UnitPrice));
                    OnPropertyChanged(nameof(LineTotal));
                }
            }

            public decimal LineTotal =>
                RequiredQuantity * UnitPrice;

            public event PropertyChangedEventHandler PropertyChanged;

            private void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(propertyName)
                );
            }
        }

        #endregion


        private readonly clsInventoryBusiness _inventoryBusiness = new();
        private readonly clsSupplierBusiness _supplierBusiness = new();
        private readonly clsPurchaseOrderBusiness _purchaseOrderBusiness = new();
        private List<InventoryItem> _partsCatalog = new();
        private readonly BindingList<PurchaseOrderLine> _orderLines =
            new BindingList<PurchaseOrderLine>();


        #region Constructor

        /// <summary>أمر شراء فيه سطور لسه متحفظش — تغيير الزووم مينفعش يضيّعه.</summary>
        public bool HasUnsavedInput => _orderLines != null && _orderLines.Count > 0;

        public ucNewPurchaseOrder()
        {
            InitializeComponent();

            // صف الإدخال بيتضخم مع الخط فينزل على رأس الجدول — بنتأكد إن الجدول بعد آخر كنترول فيه.
            EnsureGridStartsBelowInputRow();

            // خانة الكمية أرقام بس.
            stbxAmount?.RestrictToNumbers();

            // وبعد ما الشاشة تتحمل (الخط بيتطبق ساعتها) بنعيد التأكد من الترتيب،
            // وكل ما يتغير تخطيط البانل (الخط/الحجم) بنراجع تاني.
            Load += (_, _) => EnsureGridStartsBelowInputRow();

            if (sabraPanel3 != null)
                sabraPanel3.Layout += (_, _) => EnsureGridStartsBelowInputRow();

            // الهيدر فوق وبعده الكروت بالترتيب، كله Dock مش إحداثيات.
            // الجدول بياخد صف لوحده، والحقول بتترتب في فلو (عنوان + حقل في خلية).
            if (dgvPurchaseOrderDetails != null && dgvPurchaseOrderDetails.Parent != null)
                dgvPurchaseOrderDetails.Parent.Controls.Remove(dgvPurchaseOrderDetails);

            var orderFlow = clsFormFlow.Build(sabraPanel1, sabraPanel3, pnlNotesPanel, spnlLastPanel);

            Control orderHeader = clsFormShell.HeaderControl(this, sabraPanel2);

            dgvPurchaseOrderDetails.Dock = DockStyle.Fill;
            dgvPurchaseOrderDetails.Margin = new Padding(0);

            TableLayoutPanel root = clsScreenRows.Build(this)
                .AddRow(orderHeader, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .AddRow(orderFlow.Body, 0.35, 170, 320)
                .Grid(dgvPurchaseOrderDetails)
                .Apply();

            ConfigureScreen();

            SetupGrid();

            SetupSupplierComboBox();
            LoadPartsCatalog();

            GenerateNewOrderNumber();

            dtpPurchaseOrderDate.Value = DateTime.Now;

            slblResponsibleEmployee.Text =
                clsAppSession.CurrentEmployee?.FullName ?? "المستخدم الحالي";

            stbxNotes.Text = string.Empty;

            RecalculateTotal();
        }

        #endregion


        #region Screen Configuration

        private void ConfigureScreen()
        {
            RightToLeft = RightToLeft.Yes;
        }

        #endregion


        #region Grid Setup

        private void SetupGrid()
        {
            dgvPurchaseOrderDetails.SuspendLayout();

            // ============================================
            // RTL
            // ============================================

            dgvPurchaseOrderDetails.RightToLeft =
                RightToLeft.Yes;


            // ============================================
            // Basic Settings
            // ============================================

            dgvPurchaseOrderDetails.AutoGenerateColumns = false;

            dgvPurchaseOrderDetails.Columns.Clear();

            dgvPurchaseOrderDetails.AllowUserToAddRows = false;

            dgvPurchaseOrderDetails.AllowUserToDeleteRows = false;

            dgvPurchaseOrderDetails.AllowUserToResizeRows = false;

            dgvPurchaseOrderDetails.RowHeadersVisible = false;

            dgvPurchaseOrderDetails.MultiSelect = false;

            dgvPurchaseOrderDetails.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPurchaseOrderDetails.EditMode =
                DataGridViewEditMode.EditOnKeystrokeOrF2;

            dgvPurchaseOrderDetails.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvPurchaseOrderDetails.RowTemplate.Height = 45;


            // ============================================
            // Header
            // ============================================

            dgvPurchaseOrderDetails.EnableHeadersVisualStyles = false;

            dgvPurchaseOrderDetails.ColumnHeadersHeight = 48;

            dgvPurchaseOrderDetails.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Alignment =
                        DataGridViewContentAlignment.MiddleCenter,

                    Font = clsTheme.Font(10F, FontStyle.Bold),

                    WrapMode =
                        DataGridViewTriState.False
                };


            // ============================================
            // Rows
            // ============================================

            dgvPurchaseOrderDetails.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Font = clsTheme.Font(9.5F),

                    Alignment =
                        DataGridViewContentAlignment.MiddleCenter,

                    SelectionBackColor =
                        Color.FromArgb(235, 241, 255),

                    SelectionForeColor =
                        clsTheme.TextStrong,

                    BackColor =
                        clsTheme.Surface,

                    ForeColor =
                        clsTheme.TextBodyDim,

                    Padding =
                        new Padding(5, 0, 5, 0)
                };


            dgvPurchaseOrderDetails.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(250, 251, 253)
                };


            // ============================================
            // 1. Part Name
            //
            // RTL:
            // أول عمود = أقصى اليمين
            // ============================================

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colPartName",

                    HeaderText = "القطعة",

                    DataPropertyName =
                        nameof(PurchaseOrderLine.PartName),

                    ReadOnly = true,

                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.Fill,

                    MinimumWidth = 250,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                }
            );


            // ============================================
            // 2. Quantity
            // ============================================

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colQuantity",

                    HeaderText = "الكمية",

                    DataPropertyName =
                        nameof(PurchaseOrderLine.RequiredQuantity),

                    ReadOnly = false,

                    Width = 170,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleCenter,

                            Format = "N0"
                        }
                }
            );


            // ============================================
            // 3. Unit Price
            // ============================================

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colUnitPrice",

                    HeaderText = "سعر الوحدة",

                    DataPropertyName =
                        nameof(PurchaseOrderLine.UnitPrice),

                    ReadOnly = false,

                    Width = 150,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleCenter,

                            Format = "N2"
                        }
                }
            );


            // ============================================
            // 4. Line Total
            // ============================================

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colLineTotal",

                    HeaderText = "الإجمالي",

                    DataPropertyName =
                        nameof(PurchaseOrderLine.LineTotal),

                    ReadOnly = true,

                    Width = 170,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleCenter,

                            Format = "N2"
                        }
                }
            );


            // ============================================
            // 5. Delete
            //
            // لأنه RTL وآخر عمود:
            // يظهر أقصى الشمال
            // ============================================

            dgvPurchaseOrderDetails.Columns.Add(
                new DataGridViewButtonColumn
                {
                    Name = "colDelete",

                    HeaderText = string.Empty,

                    Text = "حذف",

                    UseColumnTextForButtonValue = true,

                    Width = 75,

                    FlatStyle = FlatStyle.Flat,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleCenter,

                            ForeColor =
                                clsTheme.DangerDark,

                            SelectionForeColor =
                                clsTheme.DangerDark,

                            BackColor =
                                clsTheme.Surface,

                            SelectionBackColor =
                                Color.FromArgb(250, 250, 250),

                            Font = clsTheme.Font(8.5F, FontStyle.Bold)
                        }
                }
            );


            // ============================================
            // Data Source
            // ============================================

            dgvPurchaseOrderDetails.DataSource =
                _orderLines;

            // عنوان كل عمود بنفس محاذاة قيمه.
            AlignGridHeadersWithCells();


            // ============================================
            // Events
            // ============================================

            dgvPurchaseOrderDetails.CellValueChanged -=
                DgvPurchaseOrderDetails_CellValueChanged;

            dgvPurchaseOrderDetails.CellValueChanged +=
                DgvPurchaseOrderDetails_CellValueChanged;


            dgvPurchaseOrderDetails.CellContentClick -=
                dgvPurchaseOrderDetails_CellContentClick;

            dgvPurchaseOrderDetails.CellContentClick +=
                dgvPurchaseOrderDetails_CellContentClick;


            dgvPurchaseOrderDetails.CellValidating -=
                DgvPurchaseOrderDetails_CellValidating;

            dgvPurchaseOrderDetails.CellValidating +=
                DgvPurchaseOrderDetails_CellValidating;


            dgvPurchaseOrderDetails.DataError -=
                DgvPurchaseOrderDetails_DataError;

            dgvPurchaseOrderDetails.DataError +=
                DgvPurchaseOrderDetails_DataError;


            dgvPurchaseOrderDetails.CurrentCellDirtyStateChanged -=
                DgvPurchaseOrderDetails_CurrentCellDirtyStateChanged;

            dgvPurchaseOrderDetails.CurrentCellDirtyStateChanged +=
                DgvPurchaseOrderDetails_CurrentCellDirtyStateChanged;


            dgvPurchaseOrderDetails.CellPainting -=
                DgvPurchaseOrderDetails_CellPainting;

            dgvPurchaseOrderDetails.CellPainting +=
                DgvPurchaseOrderDetails_CellPainting;


            dgvPurchaseOrderDetails.ResumeLayout();
        }

        #endregion


        #region Grid Events

        private void DgvPurchaseOrderDetails_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex < 0)
                return;


            string columnName =
                dgvPurchaseOrderDetails
                    .Columns[e.ColumnIndex]
                    .Name;


            if (
                columnName == "colQuantity" ||
                columnName == "colUnitPrice"
            )
            {
                dgvPurchaseOrderDetails
                    .InvalidateRow(e.RowIndex);

                RecalculateTotal();
            }
        }


        private void DgvPurchaseOrderDetails_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (
                dgvPurchaseOrderDetails
                    .IsCurrentCellDirty
            )
            {
                dgvPurchaseOrderDetails.CommitEdit(
                    DataGridViewDataErrorContexts.Commit
                );
            }
        }


        private void DgvPurchaseOrderDetails_CellValidating(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            string columnName =
                dgvPurchaseOrderDetails
                    .Columns[e.ColumnIndex]
                    .Name;


            // ============================================
            // Quantity Validation
            // ============================================

            if (columnName == "colQuantity")
            {
                if (
                    !int.TryParse(
                        e.FormattedValue?.ToString(),
                        out int quantity
                    )
                    ||
                    quantity <= 0
                )
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "الكمية المطلوبة يجب أن تكون أكبر من صفر.",
                        "قيمة غير صحيحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }
            }


            // ============================================
            // Unit Price Validation
            // ============================================

            if (columnName == "colUnitPrice")
            {
                if (
                    !decimal.TryParse(
                        e.FormattedValue?.ToString(),
                        out decimal price
                    )
                    ||
                    price < 0
                )
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "سعر الوحدة غير صحيح.",
                        "قيمة غير صحيحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }


        private void DgvPurchaseOrderDetails_DataError(
            object sender,
            DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;

            SabraToast.Warning(this, "من فضلك أدخل قيمة رقمية صحيحة.");
        }


        private void dgvPurchaseOrderDetails_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            if (
                dgvPurchaseOrderDetails
                    .Columns[e.ColumnIndex]
                    .Name != "colDelete"
            )
            {
                return;
            }


            if (e.RowIndex >= _orderLines.Count)
                return;


            PurchaseOrderLine line =
                _orderLines[e.RowIndex];


            bool result = SabraDialogs.Confirm("تأكيد الحذف", $"هل تريد حذف \"{line.PartName}\" من أمر الشراء؟");


            if (!result)
                return;


            _orderLines.RemoveAt(e.RowIndex);

            RecalculateTotal();
        }


        private void DgvPurchaseOrderDetails_CellPainting(
            object sender,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            if (
                e.ColumnIndex >= 0 &&
                dgvPurchaseOrderDetails
                    .Columns[e.ColumnIndex]
                    .Name == "colDelete"
            )
            {
                e.PaintBackground(
                    e.CellBounds,
                    true
                );


                TextRenderer.DrawText(
                    e.Graphics,
                    "حذف",
                    clsTheme.Font(8.5F, FontStyle.Bold),
                    e.CellBounds,
                    clsTheme.DangerDark,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding
                );


                e.Handled = true;
            }
        }

        #endregion


        #region Search & Add Part

        private void stbxAddPart_Load(
            object sender,
            EventArgs e)
        {
            stbxAddPart.Text =
                string.Empty;
        }


        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            string searchTerm =
                stbxAddPart.Text?.Trim();


            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                SabraToast.Warning(this, "من فضلك اكتب اسم القطعة أو الباركود للبحث.");

                stbxAddPart.Focus();

                return;
            }


            List<InventoryItem> matches =
                _partsCatalog
                    .Where(
                        p =>
                            p.PartName.Contains(
                                searchTerm,
                                StringComparison.OrdinalIgnoreCase
                            )
                            ||
                            (p.Barcode?.Contains(
                                searchTerm,
                                StringComparison.OrdinalIgnoreCase
                            ) ?? false)
                            ||
                            (p.TechnicalNumber?.Contains(
                                searchTerm,
                                StringComparison.OrdinalIgnoreCase
                            ) ?? false)
                    )
                    .ToList();


            if (matches.Count == 0)
            {
                MessageBox.Show(
                    "لم يتم العثور على قطعة مطابقة.",
                    "بحث",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            InventoryItem selectedPart =
                matches.Count == 1
                    ? matches[0]
                    : PromptUserToChoosePart(matches);


            if (selectedPart == null)
                return;


            AddPartToOrder(selectedPart);


            stbxAddPart.Clear();

            stbxAddPart.Focus();
        }


        /// <summary>
        /// كتالوج الأصناف بيتحمّل في الخلفية، فالشاشة بتفتح على طول.
        /// والاقتراحات بتيجي من السيرفر بحد أقصى ٢٠ نتيجة بترتيب ثابت،
        /// مش بعد ما كل المطابقات ترجع للذاكرة.
        /// </summary>
        private async void LoadPartsCatalog()
        {
            // اقتراحات أسماء القطع من الداتابيز (قايمة مرسومة بشكل البرنامج).
            if (stbxAddPart != null)
            {
                clsSuggestPopup.Attach(
                    stbxAddPart,
                    text => (_inventoryBusiness.SearchPaged(keyword: text, pageNumber: 1, pageSize: 20).Data.Items
                                ?? new List<InventoryItem>())
                        .Select(p => p.PartName)
                        .Where(name => !string.IsNullOrWhiteSpace(name)));
            }

            OperationResult<List<InventoryItem>> result = null;

            try
            {
                result = await Task.Run(() => _inventoryBusiness.GetAll());
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucNewPurchaseOrder.LoadPartsCatalog");
            }

            if (result == null || !result.Success)
            {
                _partsCatalog.Clear();

                SabraToast.Warning(this, "تعذر تحميل الأصناف: " + (result?.Message ?? "خطأ غير معروف"));

                return;
            }

            _partsCatalog = result.Data ?? new List<InventoryItem>();
        }

        private InventoryItem PromptUserToChoosePart(
            List<InventoryItem> matches)
        {
            using Form form =
                new Form
                {
                    Text = "اختيار القطعة",

                    StartPosition =
                        FormStartPosition.CenterParent,

                    FormBorderStyle =
                        FormBorderStyle.FixedDialog,

                    MinimizeBox = false,

                    MaximizeBox = false,

                    Width = 500,

                    Height = 350,

                    RightToLeft =
                        RightToLeft.Yes,

                    RightToLeftLayout = true
                };


            ListBox listBox =
                new ListBox
                {
                    Dock = DockStyle.Top,

                    Height = 230,

                    Font = clsTheme.Font(10F),

                    DisplayMember =
                        nameof(InventoryItem.PartName),

                    DataSource = matches,

                    IntegralHeight = false
                };


            Button okButton =
                new Button
                {
                    Text = "اختيار",

                    Width = 90,

                    Height = 40,

                    Top = 250,

                    Left = 290,

                    DialogResult =
                        DialogResult.OK
                };


            Button cancelButton =
                new Button
                {
                    Text = "إلغاء",

                    Width = 90,

                    Height = 40,

                    Top = 250,

                    Left = 390,

                    DialogResult =
                        DialogResult.Cancel
                };


            form.Controls.Add(listBox);

            form.Controls.Add(okButton);

            form.Controls.Add(cancelButton);


            form.AcceptButton =
                okButton;

            form.CancelButton =
                cancelButton;


            return form.ShowDialog() ==
                   DialogResult.OK
                ? listBox.SelectedItem
                    as InventoryItem
                : null;
        }


        private void AddPartToOrder(
            InventoryItem part)
        {
            int quantity = ReadQuantityFromField();

            if (quantity <= 0)
            {
                SabraToast.Warning(this, "اكتب كمية صحيحة أكبر من صفر.");

                stbxAmount?.Focus();

                return;
            }

            PurchaseOrderLine existingLine =
                _orderLines.FirstOrDefault(
                    l => l.PartID == part.PartID
                );


            if (existingLine != null)
            {
                existingLine.RequiredQuantity += quantity;

                dgvPurchaseOrderDetails.Refresh();
            }
            else
            {
                _orderLines.Add(
                    new PurchaseOrderLine
                    {
                        PartID =
                            part.PartID,

                        PartName =
                            part.PartName,

                        RequiredQuantity =
                            quantity,

                        UnitPrice =
                            part.PurchasePrice
                    }
                );
            }


            // الخانة ترجع لـ1 عشان القطعة اللي بعدها.
            if (stbxAmount != null)
                stbxAmount.Text = "1";

            RecalculateTotal();
        }

        /// <summary>
        /// الكمية اللي المستخدم كتبها في الخانة. فاضي أو صفر أو نص مش رقم = -1 (يترفض).
        /// </summary>
        private int ReadQuantityFromField()
        {
            string text = stbxAmount?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(text))
                return -1;

            if (!int.TryParse(text, out int quantity) || quantity <= 0)
                return -1;

            return quantity;
        }

        #endregion


        #region Totals

        private void RecalculateTotal()
        {
            decimal total =
                _orderLines.Sum(
                    l => l.LineTotal
                );


            lblTotalPriceOfPurchaseOrders.Text =
                $"الإجمالي: {total:N2} ج";
        }

        #endregion


        #region Header Info

        private void GenerateNewOrderNumber()
        {
            const string orderNumber = "يُحدد بعد الحفظ";


            lblNewPurchaseOrderNumber.Text =
                orderNumber;


            lblNewPurchaseOrderNumber2.Text =
                orderNumber;
        }


        private void dtpPurchaseOrderDate_Load(
            object sender,
            EventArgs e)
        {
            dtpPurchaseOrderDate.Value =
                DateTime.Now;
        }


        private void slblResponsibleEmployee_Click(
            object sender,
            EventArgs e)
        {
            string newEmployee =
                ShowInputBox(
                    "اسم الموظف المسؤول:",
                    "تغيير الموظف المسؤول",
                    slblResponsibleEmployee.Text
                );


            if (!string.IsNullOrWhiteSpace(newEmployee))
            {
                slblResponsibleEmployee.Text =
                    newEmployee.Trim();
            }
        }


        private void stbxNotes_Load(
            object sender,
            EventArgs e)
        {
            stbxNotes.Text =
                string.Empty;
        }

        #endregion


        #region Supplier

        /// <summary>
        /// قايمة الموردين بتتجاب في الخلفية كمان، ففتح الشاشة مش بيستنى الداتابيز.
        /// </summary>
        private async void SetupSupplierComboBox()
        {
            OperationResult<List<Supplier>> result = null;

            try
            {
                result = await Task.Run(() => _supplierBusiness.GetAll());
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucNewPurchaseOrder.SetupSupplierComboBox");
            }

            if (IsDisposed)
                return;

            if (result == null || !result.Success)
            {
                scbxSupplier.DataSource = null;

                SabraToast.Warning(this, "تعذر تحميل الموردين: " + (result?.Message ?? "خطأ غير معروف"));

                return;
            }

            scbxSupplier.DataSource = result.Data;
            scbxSupplier.DisplayMember = "SupplierName";
            scbxSupplier.ValueMember = "SupplierID";
            scbxSupplier.SelectedIndex = result.Data?.Count > 0 ? 0 : -1;
        }


        /// <summary>بيختار المورد جاهز — بتتنادى لما تيجي من شاشة الموردين أو كشف الحساب.</summary>
        public void SelectSupplier(int supplierID)
        {
            if (supplierID <= 0)
                return;

            SetupSupplierComboBox();

            if (scbxSupplier.DataSource == null)
                return;

            scbxSupplier.SelectedValue = supplierID;
        }


        private void scbxSupplier_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // اختيار المورد كان معالجه فاضي؛ بقى بيعرض بيانات المورد المختار.
            if (scbxSupplier?.SelectedItem is Supplier supplier)
            {
                string phone = string.IsNullOrWhiteSpace(supplier.PhoneNumber)
                    ? "بدون رقم"
                    : supplier.PhoneNumber.Trim();

                SabraToast.Info(this,
                    $"{supplier.SupplierName} — {phone} — رصيد المورد: {supplier.SupplierBalance:N2} ج");
            }

            RecalculateTotal();
        }


        private void addSupplier_Click(
            object sender,
            EventArgs e)
        {
            string newSupplierName =
                ShowInputBox(
                    "اسم المورد الجديد:",
                    "إضافة مورد"
                );


            if (string.IsNullOrWhiteSpace(
                newSupplierName))
            {
                return;
            }


            newSupplierName =
                newSupplierName.Trim();


            var addResult = _supplierBusiness.Add(new Supplier
            {
                SupplierName = newSupplierName
            });
            if (!addResult.Success)
            {
                MessageBox.Show(addResult.Message, "تعذر إضافة المورد",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetupSupplierComboBox();
            scbxSupplier.SelectedValue = addResult.NewID;
        }

        #endregion


        #region Save / Cancel / Delete

        private bool ValidateOrderBeforeSave()
        {
            if (scbxSupplier.SelectedValue == null ||
                !int.TryParse(scbxSupplier.SelectedValue.ToString(), out int supplierID) || supplierID <= 0)
            {
                SabraToast.Warning(this, "من فضلك اختر المورد أولاً.");

                scbxSupplier.Focus();

                return false;
            }

            if (dtpPurchaseOrderDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("تاريخ أمر الشراء لا يمكن أن يكون في المستقبل.",
                    "تاريخ غير صحيح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (_orderLines.Count == 0)
            {
                SabraToast.Warning(this, "من فضلك أضف قطعة واحدة على الأقل.");

                stbxAddPart.Focus();

                return false;
            }


            if (
                _orderLines.Any(
                    l => l.RequiredQuantity <= 0
                )
            )
            {
                MessageBox.Show(
                    "الكمية المطلوبة يجب أن تكون أكبر من صفر.",
                    "بيانات غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }


            if (
                _orderLines.Any(
                    l => l.UnitPrice < 0
                )
            )
            {
                MessageBox.Show(
                    "سعر الوحدة لا يمكن أن يكون بالسالب.",
                    "بيانات غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }


            return true;
        }


        /// <summary>Ctrl+S: بيحفظ أمر الشراء زي زرار الحفظ.</summary>
        public override bool RequestSave()
        {
            SavePurchaseOrder();
            return true;
        }

        private void btnSaveAndSent_Click(
            object sender,
            EventArgs e)
        {
            SavePurchaseOrder();
        }


        private void btnSaveAsDraft_Click(
            object sender,
            EventArgs e)
        {
            // مفيش حالة «مسودة» في الداتابيز، فالمسودة هنا = أمر شراء بحالة «مفتوح»
            // (يعني محفوظ ومش مستلم). الزرار بيحفظ فعلًا بدل ما يقول إنه مش مدعوم.
            SavePurchaseOrder();
        }


        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            bool result = SabraDialogs.Confirm("تأكيد الإلغاء", "هل تريد إلغاء أمر الشراء؟ لن يتم حفظ أي بيانات.");


            if (!result)
                return;


            ClearOrder();
        }


        private void scbtnDeleteInvoice_Click(
            object sender,
            EventArgs e)
        {
            if (_orderLines.Count == 0)
                return;


            DialogResult result =
                MessageBox.Show(
                    "هل تريد حذف كل القطع من أمر الشراء؟",

                    "تأكيد الحذف",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                );


            if (result != DialogResult.Yes)
                return;


            _orderLines.Clear();

            RecalculateTotal();
        }


        private void ClearOrder()
        {
            _orderLines.Clear();

            stbxAddPart.Clear();

            stbxNotes.Clear();

            RecalculateTotal();

            GenerateNewOrderNumber();

            if (scbxSupplier.Items.Count > 0)
            {
                scbxSupplier.SelectedIndex = 0;
            }
        }

        private void SavePurchaseOrder()
        {
            dgvPurchaseOrderDetails.EndEdit();
            if (!ValidateOrderBeforeSave())
                return;

            int supplierID = Convert.ToInt32(scbxSupplier.SelectedValue);
            var order = new PurchaseOrder
            {
                SupplierID = supplierID,
                OrderDate = dtpPurchaseOrderDate.Value.Date,
                Notes = string.IsNullOrWhiteSpace(stbxNotes.Text) ? null : stbxNotes.Text.Trim(),
                Details = _orderLines.Select(line => new PurchaseOrderDetail
                {
                    PartID = line.PartID,
                    PartName = line.PartName,
                    Quantity = line.RequiredQuantity,
                    UnitPrice = line.UnitPrice
                }).ToList()
            };

            var result = _purchaseOrderBusiness.CreatePO(order);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر إنشاء أمر الشراء",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblNewPurchaseOrderNumber.Text = result.NewID.ToString();
            lblNewPurchaseOrderNumber2.Text = result.NewID.ToString();
            SabraToast.Success(this, $"تم إنشاء أمر الشراء رقم {result.NewID} بنجاح.");

            // ممنوع نقفل الشاشة الأب: FindForm() بترجع frmMain نفسها، لأن الشاشة
            // معروضة جوه pnlContent. ده كان بيقفل البرنامج كله بعد حفظ أمر الشراء.
            // بنفضّي الشاشة لأمر شراء جديد بدل كده.
            ClearOrder();
        }

        #endregion


        #region Print / Export

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            var options =
                new PrintDocumentOptions
                {
                    ReportTitle =
                        $"أمر شراء رقم " +
                        $"{lblNewPurchaseOrderNumber.Text} " +
                        $"- المورد: {scbxSupplier.Text}",

                    Notes =
                        stbxNotes.Text
                };


            options.Tables.Add(
                new PrintableTable(
                    dgvPurchaseOrderDetails,
                    "القطع المطلوبة"
                )
            );


            clsGlobalClass.PrintReport(
                options
            );
        }


        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            var tables =
                new List<PrintableTable>
                {
                    new PrintableTable(
                        dgvPurchaseOrderDetails,
                        "القطع المطلوبة"
                    )
                };


            clsGlobalClass.ExportToExcel(
                tables,

                $"PurchaseOrder_" +
                $"{lblNewPurchaseOrderNumber.Text}",

                stbxNotes.Text
            );
        }

        #endregion


        #region Input Box

        private static string ShowInputBox(
            string prompt,
            string title,
            string defaultValue = "")
        {
            using Form form =
                new Form
                {
                    Text = title,

                    StartPosition =
                        FormStartPosition.CenterParent,

                    FormBorderStyle =
                        FormBorderStyle.FixedDialog,

                    MinimizeBox = false,

                    MaximizeBox = false,

                    Width = 400,

                    Height = 190,

                    RightToLeft =
                        RightToLeft.Yes,

                    RightToLeftLayout = true
                };


            Label label =
                new Label
                {
                    Left = 20,

                    Top = 15,

                    Width = 340,

                    Height = 30,

                    Text = prompt,

                    Font = clsTheme.Font(9.5F)
                };


            TextBox textBox =
                new TextBox
                {
                    Left = 20,

                    Top = 50,

                    Width = 340,

                    Height = 30,

                    Text = defaultValue,

                    Font = clsTheme.Font(9.5F),

                    RightToLeft =
                        RightToLeft.Yes
                };


            Button okButton =
                new Button
                {
                    Text = "موافق",

                    Left = 180,

                    Width = 80,

                    Height = 35,

                    Top = 100,

                    DialogResult =
                        DialogResult.OK
                };


            Button cancelButton =
                new Button
                {
                    Text = "إلغاء",

                    Left = 280,

                    Width = 80,

                    Height = 35,

                    Top = 100,

                    DialogResult =
                        DialogResult.Cancel
                };


            form.Controls.Add(label);

            form.Controls.Add(textBox);

            form.Controls.Add(okButton);

            form.Controls.Add(cancelButton);


            form.AcceptButton =
                okButton;

            form.CancelButton =
                cancelButton;


            form.Shown +=
                (sender, e) =>
                {
                    textBox.Focus();

                    textBox.SelectAll();
                };


            return form.ShowDialog() ==
                   DialogResult.OK

                ? textBox.Text

                : null;
        }

        #endregion


        #region Designer Events

        #endregion

        /// <summary>
        /// صف إدخال القطعة (الكمية + البحث) بيتضخم مع خط Cairo، فكان بينزل على رأس الجدول.
        /// هنا بنتأكد إن الجدول بيبدأ بعد آخر كنترول في الصف فوقه.
        /// </summary>
        private bool _fixingInputRow;

        private void EnsureGridStartsBelowInputRow()
        {
            if (_fixingInputRow || sabraPanel3 == null || dgvPurchaseOrderDetails == null)
                return;

            int inputBottom = 0;

            foreach (Control control in sabraPanel3.Controls)
            {
                if (ReferenceEquals(control, dgvPurchaseOrderDetails))
                    continue;

                if (control.Top >= dgvPurchaseOrderDetails.Top)
                    continue;

                inputBottom = Math.Max(inputBottom, control.Bottom);
            }

            int neededTop = inputBottom + 8;

            if (dgvPurchaseOrderDetails.Top >= neededTop)
                return;

            int delta = neededTop - dgvPurchaseOrderDetails.Top;

            _fixingInputRow = true;

            try
            {
                dgvPurchaseOrderDetails.Top = neededTop;
                dgvPurchaseOrderDetails.Height = Math.Max(120, dgvPurchaseOrderDetails.Height - delta);
            }
            finally
            {
                _fixingInputRow = false;
            }
        }

        /// <summary>عنوان كل عمود ياخد نفس محاذاة خلاياه، فالعمود وقيمه يبانوا متحاذيين.</summary>
        private void AlignGridHeadersWithCells()
        {
            if (dgvPurchaseOrderDetails == null)
                return;

            foreach (DataGridViewColumn column in dgvPurchaseOrderDetails.Columns)
                column.HeaderCell.Style.Alignment = column.DefaultCellStyle.Alignment;
        }

    }
}
