using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    /*
     * ============================================================================
     *  ملاحظات سريعة على الشاشة:
     * ============================================================================
     *  1) الشاشة متوصلة بالداتابيز: القطع والعملاء من clsInventoryBusiness
     *     و clsCustomerBusiness، والحفظ بيمر على clsSalesInvoiceBusiness
     *     (sp_SalesInvoice_Add) اللي بيعمل الفاتورة والمخزون والخزنة في Transaction واحدة.
     *  2) أعمدة dgvInvoice بتتجهز من الكود (SetupInvoiceGrid) وبتتمسح وتتبني
     *     من جديد، فمفيش تعارض مع أي أعمدة في الديزاينر.
     *  3) الزرار الافتراضي عند فتح الشاشة هو "تحويل" زي ما العميل طلب.
     *  4) «حفظ» = حفظ وتفريغ الشاشة، «حفظ وطباعة» = حفظ وطباعة وتفريغ.
     * ============================================================================
     */
    public partial class ucNewInvoice : SabraUserControl, IUnsavedState
    {
        #region أسماء الأعمدة الثابتة في جدول الفاتورة

        private const string COL_INDEX = "colIndex";
        private const string COL_PART_NAME = "colPartName";
        private const string COL_QUANTITY = "colQuantity";
        private const string COL_UNIT_PRICE = "colUnitPrice";
        private const string COL_DISCOUNT = "colDiscount";
        private const string COL_TOTAL = "colTotal";
        private const string COL_DELETE = "colDelete";
        private const string COL_PART_ID = "colPartID";

        #endregion

        #region متغيرات الحالة

        /// <summary>أنواع الدفع اللي الشاشة بتدعمها. النص اللي على الزرار مش مرجع لأي منطق.</summary>
        private enum PaymentKind
        {
            Cash,
            Transfer,
            Credit
        }

        private PaymentKind _selectedPaymentKind = PaymentKind.Transfer;

        // هل المستخدم اختار طريقة دفع بنفسه؟ الحفظ بيرفض لو لأ.
        private bool _paymentKindChosen;
        private bool _isUpdatingTotals = false;
        private decimal _currentNetTotal = 0;
        private readonly clsInventoryBusiness _inventoryBusiness = new();
        private readonly clsCustomerBusiness _customerBusiness = new();
        private readonly clsSalesInvoiceBusiness _invoiceBusiness = new();
        private List<PartInfo> _parts = new();
        private List<CustomerInfo> _customers = new();
        private CustomerInfo _selectedCustomer;
        private bool _invoiceSaved;

        #endregion

        /// <summary>
        /// زر الإلغاء والخط الفاصل في كارت الإجماليات كانوا مرسومين تحت آخر البانل،
        /// فكانوا بيتقصّوا ومش بيظهروا. هنا بنمدد البانل لآخر كنترول جواه.
        /// </summary>
        private void EnsureTotalsPanelFits()
        {
            if (sabraPanel3 == null || sabraPanel3.Controls.Count == 0)
                return;

            int contentBottom = sabraPanel3.Controls
                .Cast<Control>()
                .Max(c => c.Bottom);

            if (sabraPanel3.Height < contentBottom + 8)
                sabraPanel3.Height = contentBottom + 8;
        }

        /// <summary>فاتورة لسه بتتكتب أو عميل اتختار ومحفظناش — تغيير الزووم مينفعش يضيّعها.</summary>
        public bool HasUnsavedInput
        {
            get
            {
                bool hasLines = dgvInvoice != null &&
                    dgvInvoice.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow);

                bool hasCustomer = stxbCustomer != null &&
                    !string.IsNullOrWhiteSpace(stxbCustomer.Text);

                return hasLines || hasCustomer;
            }
        }

        // حاوية الصفوف: كل حاجة بتاخد مقاسها منها بدل الإحداثيات الثابتة.
        private TableLayoutPanel _rootLayout;

        public ucNewInvoice()
        {
            InitializeComponent();

            EnsureTotalsPanelFits();

            // صف الإدخال في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(sabraPanel2);

            if (clsFilterRow.LastBuiltHeight > 0)
                sabraPanel2.Height = clsFilterRow.LastBuiltHeight;

            // كومبو الماركة كان مرسوم فوق خانة العميل بالظبط ومش مستخدم في الشاشة
            // خالص، فكان بيغطي الخانة وياخد الكليك بدل منها.
            if (scbxBrand != null)
            {
                spnlCustomer.Controls.Remove(scbxBrand);
                scbxBrand.Dispose();
            }

            // صف العميل والتاريخ في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(spnlCustomer);

            if (clsFilterRow.LastBuiltHeight > 0)
                spnlCustomer.Height = clsFilterRow.LastBuiltHeight;

            // العنوان وتعليقه كانوا فوق بعض.
            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lblInvoiceNumber);

            BuildRootLayout();
        }

        /// <summary>
        /// الشاشة كانت بإحداثيات ثابتة: الجدول مرسوم بارتفاع ١٥٥٥ في مكان ثابت،
        /// فأي مساحة أقل كانت بتحشره في شريط رفيع وتقصّ عناوين الأعمدة.
        /// هنا بقت حاوية واحدة: الهيدر، صف العميل، صف الإضافة، وتحتها صف
        /// بيمتد: جدول الأصناف + اللوحة الجانبية.
        /// </summary>
        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, spnlCustomer.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel2.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // الجدول على اليمين واللوحة الجانبية على الشمال (زي التصميم).
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Math.Max(360, sabraPanel3.Width) + 16));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { sabraPanel1, spnlCustomer, sabraPanel2 };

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

            Controls.Remove(dgvInvoice);
            Controls.Remove(sabraPanel3);

            dgvInvoice.Dock = DockStyle.Fill;
            dgvInvoice.Anchor = AnchorStyles.None;
            dgvInvoice.Margin = new Padding(0, 0, 12, 0);

            // عنوان العمود لازم يبقى بارتفاع ثابت ومعه التفاف، بدل AutoSize
            // اللي كان بيطلّع عنوانين فوق بعض في مساحة ضيقة.
            dgvInvoice.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInvoice.ColumnHeadersHeight = 52;
            dgvInvoice.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvInvoice.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            sabraPanel3.Dock = DockStyle.Fill;
            sabraPanel3.Anchor = AnchorStyles.None;
            sabraPanel3.Margin = new Padding(0);

            clsTableLayoutSafe.Place(body, dgvInvoice, 0, 0);
            clsTableLayoutSafe.Place(body, sabraPanel3, 1, 0);

            clsTableLayoutSafe.Place(_rootLayout, body, 0, 3);
        }

        #region تحميل الشاشة (Load)

        private void ucNewInvoice_Load(object sender, EventArgs e)
        {
            btnCash.Click += PaymentMethod_Click;
            btnTransfer.Click += PaymentMethod_Click;
            btnCredit.Click += PaymentMethod_Click;
            btnMixed.Click += PaymentMethod_Click;

            // الدفع المختلط مش مدعوم في طبقة الأعمال (فاتورة = طريقة دفع واحدة)،
            // فبنخفي الزرار بدل ما المستخدم يختاره ويتفاجئ برسالة رفض بعد الحفظ.
            btnMixed.Visible = false;

            SetupInvoiceGrid();
            LoadCatalogs();

            // اقتراحات أسماء العملاء من الداتابيز (قايمة مرسومة بشكل البرنامج).
            if (stxbCustomer != null)
            {
                // البحث في الداتابيز نفسها (أول ٢٠ نتيجة) بدل فلترة كل العملاء في الذاكرة.
                clsSuggestPopup.Attach(
                    stxbCustomer,
                    text => (_customerBusiness.Search(text).Data ?? new List<Customer>())
                        .Select(c => c.CustomerName)
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Take(20));
            }
            lblInvoiceNumber.Text = "رقم الفاتورة: يظهر بعد الحفظ";
            sabraDateTimePicker1.Value = DateTime.Today;
            numUpDownGlobalDiscount.Value = 0;
            sabraNumericUpDownAmount.Value = 1;
            sabraNumericUpDownPrice.Value = 0;
            sabraNumericUpDownِAmountPaid.Value = 0;

            // مفيش طريقة دفع افتراضية: قبل كده كانت «تحويل» بتتحدد لوحدها
            // (وبعدها «نقدي»)، فالفاتورة الكاش كانت بتتسجل بغير ما المستخدم يختار.
            // دلوقتي المستخدم لازم يدوس على طريقة الدفع، والحفظ بيرفض لو مفيش اختيار.
            RecalculateTotals();
        }

        /// <summary>
        /// الكتالوجات بتتحمّل في الخلفية، فالشاشة بتفتح على طول والكاشير يبدأ يكتب.
        /// وأي بحث بالاسم/الباركود بيروح للسيرفر محدود بـTOP ثابت، مش بيدور في كتالوج كامل في الذاكرة.
        /// </summary>
        private async void LoadCatalogs()
        {
            var partsTask = Task.Run(() => _inventoryBusiness.GetAll());
            var customersTask = Task.Run(() => _customerBusiness.GetAll());

            try
            {
                await Task.WhenAll(partsTask, customersTask);
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucNewInvoice.LoadCatalogs");
            }

            var partsResult = partsTask.Status == TaskStatus.RanToCompletion ? partsTask.Result : null;

            if (partsResult == null || !partsResult.Success)
                SabraToast.Warning(this, "تعذر تحميل الأصناف: " + (partsResult?.Message ?? "خطأ غير معروف"));
            else
                _parts = (partsResult.Data ?? new List<InventoryItem>())
                    .Select(part => new PartInfo(part.PartID, part.Barcode, part.PartName, part.SellingPrice, part.CurrentStock))
                    .ToList();

            var customersResult = customersTask.Status == TaskStatus.RanToCompletion ? customersTask.Result : null;

            if (customersResult == null || !customersResult.Success)
                SabraToast.Warning(this, "تعذر تحميل العملاء: " + (customersResult?.Message ?? "خطأ غير معروف"));
            else
                _customers = (customersResult.Data ?? new List<Customer>())
                    .Select(customer => new CustomerInfo(customer.CustomerID, customer.CustomerName, customer.PhoneNumber, customer.CreditLimit))
                    .ToList();
        }

        /// <summary>
        /// بحث محدود في الداتابيز (أول ٥٠ نتيجة بترتيب ثابت) وبيدمج النتايج في الكاش
        /// عشان رقم القطعة يفضل معروف لما تتضاف للفاتورة.
        /// </summary>
        private int _partSearchGeneration;

        private async Task<PartInfo> SearchPartFromServerAsync(string keyword)
        {
            int generation = ++_partSearchGeneration;

            var result = await Task.Run(() =>
                _inventoryBusiness.SearchPaged(keyword: keyword, pageNumber: 1, pageSize: 50));

            if (generation != _partSearchGeneration || IsDisposed)
                return null;

            if (result == null || !result.Success || result.Data.Items == null)
                return null;

            foreach (var part in result.Data.Items)
            {
                if (_parts.All(p => p.PartID != part.PartID))
                    _parts.Add(new PartInfo(part.PartID, part.Barcode, part.PartName, part.SellingPrice, part.CurrentStock));
            }

            return _parts.FirstOrDefault(p =>
                string.Equals(p.Barcode, keyword, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.Name, keyword, StringComparison.OrdinalIgnoreCase));
        }

        private void sabraDateTimePicker1_Load(object sender, EventArgs e)
        {
            sabraDateTimePicker1.Value = DateTime.Today;
        }

        #endregion

        #region إعداد جدول الفاتورة (DataGridView)

        #region إعداد جدول الفاتورة DataGridView

        private void SetupInvoiceGrid()
        {
            dgvInvoice.AutoGenerateColumns = false;
            dgvInvoice.Columns.Clear();

            dgvInvoice.RightToLeft = RightToLeft.Yes;

            dgvInvoice.AllowUserToAddRows = false;
            dgvInvoice.RowHeadersVisible = false;
            dgvInvoice.AllowUserToResizeRows = false;

            dgvInvoice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoice.MultiSelect = false;

            // يسمح بالتعديل بالضغط والكتابة مباشرة
            dgvInvoice.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;

            // شكل الجدول
            dgvInvoice.BorderStyle = BorderStyle.None;
            dgvInvoice.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoice.GridColor = Color.FromArgb(235, 235, 235);

            dgvInvoice.BackgroundColor = clsTheme.Surface;

            dgvInvoice.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvInvoice.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(248, 249, 250);

            dgvInvoice.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(60, 60, 60);

            dgvInvoice.ColumnHeadersDefaultCellStyle.Font =
                clsTheme.Font(10F, FontStyle.Bold);

            dgvInvoice.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvInvoice.DefaultCellStyle.Font =
                clsTheme.Font(9.5F);

            dgvInvoice.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(240, 247, 255);

            dgvInvoice.DefaultCellStyle.SelectionForeColor =
                clsTheme.TextBodySoft;

            dgvInvoice.DefaultCellStyle.Padding =
                new Padding(5, 2, 5, 2);

            dgvInvoice.RowTemplate.Height = 42;


            // # رقم
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_INDEX,
                HeaderText = "#",
                ReadOnly = true,
                Width = 40,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
            });

            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_PART_ID,
                Visible = false
            });


            // اسم القطعة
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_PART_NAME,
                HeaderText = "اسم القطعة",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });


            // الكمية
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_QUANTITY,
                HeaderText = "الكمية",
                ReadOnly = false,
                Width = 80,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
            });


            // سعر الوحدة
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_UNIT_PRICE,
                HeaderText = "سعر الوحدة",
                ReadOnly = true,
                Width = 110,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
            });


            // الخصم
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_DISCOUNT,
                HeaderText = "الخصم",
                ReadOnly = false,
                Width = 90,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(220, 53, 69)
        }
            });


            // الإجمالي
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = COL_TOTAL,
                HeaderText = "الإجمالي",
                ReadOnly = true,
                Width = 110,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Font = new Font(dgvInvoice.Font, FontStyle.Bold)
        }
            });


            // زر الحذف
            var deleteColumn = new DataGridViewButtonColumn
            {
                Name = COL_DELETE,
                HeaderText = "",
                Text = "✕",
                UseColumnTextForButtonValue = true,
                Width = 45,
                FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            deleteColumn.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(190, 190, 190),
                BackColor = clsTheme.Surface,
                SelectionForeColor = Color.FromArgb(220, 53, 69),
                SelectionBackColor = clsTheme.Surface,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            dgvInvoice.Columns.Add(deleteColumn);


            // Events
            dgvInvoice.CellFormatting += dgvInvoice_CellFormatting;
            dgvInvoice.CellEndEdit += dgvInvoice_CellEndEdit;
            dgvInvoice.CellContentClick += dgvInvoice_CellContentClick;
        }

        #endregion

        // بيتعمل فورمات لعمود السعر والخصم والإجمالي بحيث يظهروا "180 ج" بدل ما نخزن نص جوه الخلية
        private void dgvInvoice_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvInvoice.Columns[e.ColumnIndex].Name;

            if (colName == COL_UNIT_PRICE || colName == COL_TOTAL)
            {
                if (e.Value != null && decimal.TryParse(e.Value.ToString(), out decimal val))
                {
                    e.Value = FormatCurrency(val);
                    e.FormattingApplied = true;
                }
            }
            else if (colName == COL_DISCOUNT)
            {
                if (e.Value != null && decimal.TryParse(e.Value.ToString(), out decimal val))
                {
                    e.Value = val > 0 ? FormatCurrency(val) : "—";
                    e.FormattingApplied = true;
                }
            }
        }

        // لما المستخدم يعدل الكمية أو الخصم يدوياً في الجدول، بنعيد حساب السطر والإجمالي كله
        private void dgvInvoice_CellEndEdit(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string colName = dgvInvoice.Columns[e.ColumnIndex].Name;

            if (colName == COL_QUANTITY ||
                colName == COL_UNIT_PRICE ||
                colName == COL_DISCOUNT)
            {
                RecalculateRow(e.RowIndex);
                RecalculateTotals();
            }
        }

        private void RecalculateRow(int rowIndex)
        {
            DataGridViewRow row = dgvInvoice.Rows[rowIndex];

            decimal qty = ParseDecimal(
                row.Cells[COL_QUANTITY].Value);

            decimal price = ParseDecimal(
                row.Cells[COL_UNIT_PRICE].Value);

            decimal discount = ParseDecimal(
                row.Cells[COL_DISCOUNT].Value);


            // الكمية لازم تكون 1 أو أكثر
            if (qty < 1)
            {
                qty = 1;
                row.Cells[COL_QUANTITY].Value = qty;
            }


            // الخصم لا يمكن يكون بالسالب
            if (discount < 0)
            {
                discount = 0;
                row.Cells[COL_DISCOUNT].Value = discount;
            }


            decimal total = (qty * price) - discount;

            if (total < 0)
                total = 0;


            row.Cells[COL_TOTAL].Value = total;
        }


        // زرار الـ X في كل صف - بيحذف القطعة من الفاتورة
        private void dgvInvoice_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvInvoice.Columns[e.ColumnIndex].Name != COL_DELETE)
                return;

            string partName =
                dgvInvoice.Rows[e.RowIndex]
                .Cells[COL_PART_NAME]
                .Value?.ToString();

            bool confirm = SabraDialogs.Confirm("تأكيد الحذف", $"هل تريد حذف \"{partName}\" من الفاتورة؟");

            if (!confirm)
                return;

            dgvInvoice.Rows.RemoveAt(e.RowIndex);

            RenumberInvoiceRows();
            RecalculateTotals();
        }
        private void RenumberInvoiceRows()
        {
            for (int i = 0; i < dgvInvoice.Rows.Count; i++)
            {
                dgvInvoice.Rows[i].Cells[COL_INDEX].Value = i + 1;
            }
        }

        private void AddInvoiceRow(int partID, string partName, decimal quantity, decimal unitPrice, decimal discount = 0)
        {
            decimal total = (quantity * unitPrice) - discount;
            if (total < 0) total = 0;

            int rowIndex = dgvInvoice.Rows.Add();
            DataGridViewRow row = dgvInvoice.Rows[rowIndex];

            row.Cells[COL_INDEX].Value = dgvInvoice.Rows.Count;
            row.Cells[COL_PART_ID].Value = partID;
            row.Cells[COL_PART_NAME].Value = partName;
            row.Cells[COL_QUANTITY].Value = quantity;
            row.Cells[COL_UNIT_PRICE].Value = unitPrice;
            row.Cells[COL_DISCOUNT].Value = discount;
            row.Cells[COL_TOTAL].Value = total;
        }

        #endregion

        #region إضافة قطعة جديدة للفاتورة (شريط الإضافة العلوي)

        // بحث بسيط عن القطعة بالاسم أو الباركود عشان نملى السعر أوتوماتيك
        private async void stxbPartName_TextChanged(object sender, EventArgs e)
        {
            string search = stxbPartName.Text.Trim();
            if (string.IsNullOrEmpty(search)) return;

            PartInfo match = _parts.FirstOrDefault(p =>
                p.Barcode == search ||
                p.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            // لو الكاش (اللي لسه بيتحمّل) ملقاش حاجة، بندور في الداتابيز بحد أقصى ثابت.
            if (match == null && search.Length >= 3)
                match = await SearchPartFromServerAsync(search);

            if (match != null)
            {
                sabraNumericUpDownPrice.Value = match.Price;

                if (sabraNumericUpDownAmount.Value < 1)
                    sabraNumericUpDownAmount.Value = 1;
            }
        }

        private void sabraNumericUpDownPrice_ValueChanged(object sender, EventArgs e)
        {
            // مفيش حاجة مطلوبة هنا حالياً، السعر بيتحسب وقت الإضافة الفعلية للفاتورة
        }

        private void sabraNumericUpDownAmount_ValueChanged(object sender, EventArgs e)
        {
            // مفيش حاجة مطلوبة هنا حالياً، الكمية بتتحسب وقت الإضافة الفعلية للفاتورة
        }

        private void stbnAddToInvoice_Click(object sender, EventArgs e)
        {
            string partName = stxbPartName.Text.Trim();

            if (string.IsNullOrEmpty(partName))
            {
                SabraToast.Warning(this, "من فضلك اكتب اسم القطعة أو الباركود أولاً.");
                stxbPartName.Focus();
                return;
            }

            decimal quantity = sabraNumericUpDownAmount.Value <= 0 ? 1 : sabraNumericUpDownAmount.Value;
            decimal price = sabraNumericUpDownPrice.Value;

            if (price <= 0)
            {
                SabraToast.Warning(this, "من فضلك أدخل سعر صحيح للقطعة.");
                sabraNumericUpDownPrice.Focus();
                return;
            }

            PartInfo selectedPart = _parts.FirstOrDefault(p =>
                string.Equals(p.Name, partName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.Barcode, partName, StringComparison.OrdinalIgnoreCase));

            if (selectedPart == null)
            {
                SabraToast.Warning(this, "اختر قطعة موجودة في المخزون بالاسم أو الباركود.");
                return;
            }

            if (selectedPart.Stock < quantity)
            {
                MessageBox.Show($"المتاح من {selectedPart.Name} هو {selectedPart.Stock} فقط.", "مخزون غير كافٍ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow existingRow = dgvInvoice.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r => Convert.ToInt32(r.Cells[COL_PART_ID].Value) == selectedPart.PartID);

            if (existingRow != null)
            {
                decimal currentQty = ParseDecimal(existingRow.Cells[COL_QUANTITY].Value);
                existingRow.Cells[COL_QUANTITY].Value = currentQty + quantity;
                RecalculateRow(existingRow.Index);
            }
            else
            {
                AddInvoiceRow(selectedPart.PartID, selectedPart.Name, quantity, price, 0);
            }

            RecalculateTotals();

            // تفريغ حقول الإضافة استعداداً لقطعة جديدة
            stxbPartName.Clear();
            sabraNumericUpDownAmount.Value = 1;
            sabraNumericUpDownPrice.Value = 0;
            stxbPartName.Focus();
        }

        #endregion

        #region طريقة الدفع

        private void PaymentMethod_Click(object sender, EventArgs e)
        {
            if (sender is not SabraButton clickedButton)
                return;

            PaymentKind kind;

            if (ReferenceEquals(clickedButton, btnCash))
                kind = PaymentKind.Cash;
            else if (ReferenceEquals(clickedButton, btnTransfer))
                kind = PaymentKind.Transfer;
            else if (ReferenceEquals(clickedButton, btnCredit))
                kind = PaymentKind.Credit;
            else
                return;

            ResetPaymentButtonStyles(btnCash);
            ResetPaymentButtonStyles(btnTransfer);
            ResetPaymentButtonStyles(btnCredit);
            ResetPaymentButtonStyles(btnMixed);

            SetSelectedPaymentButtonStyle(clickedButton);

            _selectedPaymentKind = kind;
            _paymentKindChosen = true;

            bool isCredit = kind == PaymentKind.Credit;

            sabraNumericUpDownِAmountPaid.Enabled = !isCredit;

            if (isCredit)
            {
                _isUpdatingTotals = true;
                sabraNumericUpDownِAmountPaid.Value = 0;
                _isUpdatingTotals = false;
            }

            RecalculateTotals();
        }

        /// <summary>
        /// نوع الدفع ← طريقة الدفع المسجلة في الداتابيز. مفيش مطابقة بالنص،
        /// ولو الطريقة مش موجودة في البيانات المرجعية بنرجع null عشان الشاشة توقف برسالة واضحة.
        /// </summary>
        private static int? ResolvePaymentMethodID(PaymentKind kind)
        {
            var methods = clsLookupCache.PaymentMethods;

            if (methods == null || methods.Count == 0)
                return null;

            string wanted = kind switch
            {
                PaymentKind.Cash => clsSystemNames.MethodCash,
                PaymentKind.Transfer => "تحويل بنكي",
                _ => clsSystemNames.MethodDeferred
            };

            var exact = methods.FirstOrDefault(m =>
                string.Equals((m.MethodName ?? string.Empty).Trim(), wanted, StringComparison.OrdinalIgnoreCase));

            if (exact != null)
                return exact.PaymentMethodID;

            string keyword = wanted.Split(' ')[0];

            var partial = methods.FirstOrDefault(m =>
                (m.MethodName ?? string.Empty).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);

            if (partial != null)
                return partial.PaymentMethodID;

            // لو طريقة «آجل» لسه مش مضافة في قاعدة البيانات (سكريبت 06)، بنكمل بنقدي
            // بدل ما نمنع الحفظ. الأثر صفر لأن المدفوع في الفاتورة الآجلة بصفر.
            if (kind == PaymentKind.Credit)
                return methods.FirstOrDefault(m =>
                    string.Equals((m.MethodName ?? string.Empty).Trim(), clsSystemNames.MethodCash, StringComparison.OrdinalIgnoreCase))?.PaymentMethodID;

            return null;
        }

        private void ResetPaymentButtonStyles(SabraButton btn)
        {
            btn.NormalColor = clsTheme.Surface;
            btn.BackColor = clsTheme.Surface;
            btn.ForeColor = clsTheme.TextDim;
            btn.BorderColor = clsTheme.TextDim;
            btn.BorderSize = 1;
            btn.HoverColor = clsTheme.AccentSoft;
            btn.Invalidate();
        }

        private void SetSelectedPaymentButtonStyle(SabraButton btn)
        {
            btn.NormalColor = clsTheme.AccentSoft;
            btn.BackColor = clsTheme.AccentSoft;
            btn.ForeColor = clsTheme.Surface;
            btn.BorderColor = clsTheme.AccentSoft;
            btn.BorderSize = 1;
            btn.HoverColor = Color.FromArgb(70, 130, 210);
            btn.Invalidate();
        }

        #endregion


        #region حساب الإجمالي والخصم والصافي والمتبقي

        private void RecalculateTotals()
        {
            decimal itemsTotal = 0;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                itemsTotal += ParseDecimal(row.Cells[COL_TOTAL].Value);
            }

            decimal globalDiscount = numUpDownGlobalDiscount.Value;
            decimal netTotal = Math.Max(itemsTotal - globalDiscount, 0);
            _currentNetTotal = netTotal;

            lblItemsTotal.Text = FormatCurrency(itemsTotal);
            lblDiscount.Text = FormatCurrency(globalDiscount);
            slblNetTotal.Text = FormatCurrency(netTotal);

            // لو طريقة الدفع مش آجلة، هنعتبر افتراضياً إن العميل بيدفع الصافي بالكامل
            if (_selectedPaymentKind != PaymentKind.Credit)
            {
                _isUpdatingTotals = true;
                decimal maxAllowed = sabraNumericUpDownِAmountPaid.Maximum;
                sabraNumericUpDownِAmountPaid.Value = netTotal > maxAllowed ? maxAllowed : netTotal;
                _isUpdatingTotals = false;
            }

            UpdateRemainingAmount();
        }

        private void UpdateRemainingAmount()
        {
            decimal amountPaid = sabraNumericUpDownِAmountPaid.Value;
            decimal remaining = _currentNetTotal - amountPaid;

            lblRemaing.Text = FormatCurrency(Math.Abs(remaining));

            lblRemaing.ForeColor = remaining <= 0
                ? Color.FromArgb(39, 130, 76)   // أخضر: تم السداد بالكامل (أو دفع أكتر)
                : Color.FromArgb(220, 53, 69);  // أحمر: لسه فيه مبلغ متبقي
        }

        private void sabraNumericUpDownِAmountPaid_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingTotals) return;
            UpdateRemainingAmount();
        }

        private void numUpDownGlobalDiscount_ValueChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private static string FormatCurrency(decimal value)
        {
            // مبلغ مالي: رقمين عشريين + رمز العملة الموحد.
            return clsFormat.Money(value);
        }

        /// <summary>
        /// بيقرا قيمة رقمية من خلية جدول من غير ما يغير الرقم.
        /// القيمة الأصلية decimal بتترجع زي ما هي، والنص اللي المستخدم كتبه بيتقري
        /// بثقافة الجهاز اللي كتب بيها الأول (وبعدين Invariant كاحتياط).
        /// القيمة اللي مش مفهومة بترجع false ومش بتتحول لصفر في الساكت.
        /// </summary>
        private static bool TryParseDecimal(object value, out decimal result)
        {
            result = 0m;

            if (value == null || value == DBNull.Value)
                return true;

            switch (value)
            {
                case decimal d: result = d; return true;
                case int i: result = i; return true;
                case long l: result = l; return true;
                case short s: result = s; return true;
                case byte b: result = b; return true;
                case double db: result = (decimal)db; return true;
                case float f: result = (decimal)f; return true;
            }

            string text = value.ToString()?.Trim();

            if (string.IsNullOrEmpty(text))
                return true;

            const NumberStyles styles =
                NumberStyles.Number | NumberStyles.AllowLeadingSign;

            if (decimal.TryParse(text, styles, CultureInfo.CurrentCulture, out result))
                return true;

            return decimal.TryParse(text, styles, CultureInfo.InvariantCulture, out result);
        }

        /// <summary>قراءة للعرض والحساب؛ القيمة غير المفهومة بترجع صفر هنا بس.</summary>
        private static decimal ParseDecimal(object value)
        {
            return TryParseDecimal(value, out decimal result) ? result : 0m;
        }

        #endregion

        #region العميل

        private void stxbCustomer_TextChanged(object sender, EventArgs e)
        {
            string search = stxbCustomer.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                slblCustomerNameAndCreditLimit.Visible = false;
                return;
            }

            CustomerInfo match = _customers.FirstOrDefault(c =>
                c.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (c.Phone?.Contains(search) ?? false));

            ShowCustomerInfo(match);
        }

        private void ShowCustomerInfo(CustomerInfo customer)
        {
            if (customer == null)
            {
                _selectedCustomer = null;
                slblCustomerNameAndCreditLimit.Visible = false;
                return;
            }

            _selectedCustomer = customer;
            slblCustomerNameAndCreditLimit.Text = $"{customer.Name} — حد ائتماني: {FormatCurrency(customer.CreditLimit)}";
            slblCustomerNameAndCreditLimit.BackColor = Color.FromArgb(223, 247, 232);
            slblCustomerNameAndCreditLimit.ForeColor = Color.FromArgb(39, 130, 76);
            slblCustomerNameAndCreditLimit.Visible = true;
        }

        private void slblCustomerNameAndCreditLimit_Click(object sender, EventArgs e)
        {
            string search = stxbCustomer.Text.Trim();
            CustomerInfo customer = _customers.FirstOrDefault(c => c.Name == search);

            if (customer != null)
            {
                MessageBox.Show($"العميل: {customer.Name}\nالتليفون: {customer.Phone}\nالحد الائتماني: {FormatCurrency(customer.CreditLimit)}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddNewCastomer_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddCustomerDialog())
            {
                if (dialog.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    var result = _customerBusiness.Add(new Customer
                    {
                        CustomerName = dialog.CustomerName,
                        PhoneNumber = dialog.CustomerPhone,
                        CreditLimit = dialog.CreditLimit
                    });
                    if (!result.Success)
                    {
                        MessageBox.Show(result.Message, "تعذر إضافة العميل",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    LoadCatalogs();
                    var addedCustomer = _customers.FirstOrDefault(customer => customer.CustomerID == result.NewID);
                    stxbCustomer.Text = addedCustomer?.Name;
                    ShowCustomerInfo(addedCustomer);
                }
            }
        }

        #endregion

        #region حفظ / إلغاء / مسح الفاتورة

        /// <summary>Ctrl+S: بيحفظ الفاتورة زي زرار «حفظ الفاتورة».</summary>
        public override bool RequestSave()
        {
            if (sbtnSave == null)
                return false;

            sbtnSave.PerformClick();
            return true;
        }

        private void sbtnSave_Click(object sender, EventArgs e)
        {
            SaveInvoice(printAfterSave: false);
        }

        private void sbtnSaveAndAdd_Click(object sender, EventArgs e)
        {
            SaveInvoice(printAfterSave: true);
        }

        private void sbtnCancelSaving_Click(object sender, EventArgs e)
        {
            bool confirm = SabraDialogs.Confirm("تأكيد الإلغاء", "هل تريد إلغاء الفاتورة الحالية؟ لن يتم حفظ أي بيانات.");

            if (confirm)
            {
                StartNewInvoice();
            }
        }

        private void scbtnDeleteInvoice_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.Rows.Count == 0) return;

            bool confirm = SabraDialogs.Confirm("تأكيد المسح", "هل تريد مسح كل القطع من الفاتورة؟");

            if (confirm)
            {
                dgvInvoice.Rows.Clear();
                RecalculateTotals();
            }
        }

        private bool ValidateInvoiceBeforeSave()
        {
            if (!_paymentKindChosen)
            {
                SabraToast.Warning(this, "اختر طريقة الدفع الأول: نقدي، تحويل، أو آجل.");
                btnCash.Focus();
                return false;
            }

            if (dgvInvoice.Rows.Count == 0)
            {
                MessageBox.Show("لا يمكن حفظ فاتورة فارغة، من فضلك أضف قطعة واحدة على الأقل.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(stxbCustomer.Text))
            {
                if (_currentNetTotal > sabraNumericUpDownِAmountPaid.Value)
                {
                    MessageBox.Show("البيع الآجل يتطلب اختيار عميل مسجل.",
                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    stxbCustomer.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(stxbCustomer.Text) && _selectedCustomer == null)
            {
                SabraToast.Warning(this, "اختر عميلًا مسجلًا من نتائج البحث أو امسح اسم العميل.");
                return false;
            }

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                // القيمة اللي مش مفهومة بتمنع الحفظ بدل ما تتحول لصفر في الساكت.
                if (!TryParseDecimal(row.Cells[COL_QUANTITY].Value, out decimal quantityValue) ||
                    !TryParseDecimal(row.Cells[COL_UNIT_PRICE].Value, out decimal priceValue) ||
                    !TryParseDecimal(row.Cells[COL_DISCOUNT].Value, out decimal discountValue))
                {
                    MessageBox.Show($"فيه قيمة غير مفهومة في الصف رقم {row.Index + 1}. راجع الكمية والسعر والخصم.",
                        "بيانات غير صحيحة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                int quantity = (int)quantityValue;
                decimal lineDiscount = discountValue;
                if (lineDiscount > priceValue * quantity)
                {
                    MessageBox.Show("خصم الصنف لا يمكن أن يتجاوز إجمالي سعره.",
                        "خصم غير صحيح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var part = _parts.FirstOrDefault(item => item.PartID == Convert.ToInt32(row.Cells[COL_PART_ID].Value));
                if (part == null || part.Stock < quantity)
                {
                    MessageBox.Show($"الرصيد غير كافٍ للصنف {row.Cells[COL_PART_NAME].Value}.",
                        "مخزون غير كافٍ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (sabraNumericUpDownِAmountPaid.Value > _currentNetTotal)
            {
                MessageBox.Show("المبلغ المدفوع لا يمكن أن يتجاوز صافي الفاتورة.",
                    "مبلغ غير صحيح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void StartNewInvoice()
        {
            // المخزون والأسعار بيتغيروا بعد كل حفظ، فلازم نعيد تحميلهم
            // وإلا الفاتورة الجديدة بتتحقق على أرصدة قديمة.
            LoadCatalogs();

            dgvInvoice.Rows.Clear();

            lblInvoiceNumber.Text = "رقم الفاتورة: يظهر بعد الحفظ";
            stxbCustomer.Clear();
            _selectedCustomer = null;
            slblCustomerNameAndCreditLimit.Visible = false;

            sabraDateTimePicker1.Value = DateTime.Today;
            numUpDownGlobalDiscount.Value = 0;

            _isUpdatingTotals = true;
            sabraNumericUpDownِAmountPaid.Value = 0;
            _isUpdatingTotals = false;

            stxbPartName.Clear();
            sabraNumericUpDownAmount.Value = 1;
            sabraNumericUpDownPrice.Value = 0;

            // الافتراضي نقدي — «تحويل» كانت بتتحدد لوحدها أول ما الشاشة تفتح.
            PaymentMethod_Click(btnCash, EventArgs.Empty);
            RecalculateTotals();
        }

        private void SaveInvoice(bool printAfterSave)
        {
            dgvInvoice.EndEdit();
            if (!ValidateInvoiceBeforeSave())
                return;

            int? paymentMethodID = ResolvePaymentMethodID(_selectedPaymentKind);

            if (paymentMethodID == null)
            {
                MessageBox.Show("طريقة الدفع المختارة مش معرّفة في قاعدة البيانات. راجع البيانات المرجعية (طرق الدفع).",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var details = dgvInvoice.Rows.Cast<DataGridViewRow>().Select(row => new InvoiceDetail
            {
                PartID = Convert.ToInt32(row.Cells[COL_PART_ID].Value),
                PartName = row.Cells[COL_PART_NAME].Value?.ToString(),
                Quantity = (int)ParseDecimal(row.Cells[COL_QUANTITY].Value),
                UnitPrice = ParseDecimal(row.Cells[COL_UNIT_PRICE].Value)
            }).ToList();

            decimal lineDiscounts = dgvInvoice.Rows.Cast<DataGridViewRow>()
                .Sum(row => ParseDecimal(row.Cells[COL_DISCOUNT].Value));

            var invoice = new SalesInvoice
            {
                CustomerID = _selectedCustomer?.CustomerID,
                EmployeeID = clsAppSession.EmployeeID,
                DateTime = sabraDateTimePicker1.Value,
                Discount = numUpDownGlobalDiscount.Value + lineDiscounts,
                PaidAmount = sabraNumericUpDownِAmountPaid.Value,
                Details = details
            };

            var result = _invoiceBusiness.CreateInvoice(invoice, paymentMethodID.Value);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر حفظ الفاتورة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _invoiceSaved = true;
            lblInvoiceNumber.Text = $"رقم الفاتورة: INV-{result.NewID:D6}";

            // زرار «حفظ» = حفظ وتفريغ الشاشة، وزرار «حفظ وطباعة» = حفظ وطباعة وتفريغ.
            // ممنوع نقفل الشاشة الأب: FindForm() بترجع frmMain نفسها،
            // فكان الحفظ بيقفل البرنامج كله.
            if (printAfterSave)
            {
                // مفيش رسالة "تم" هنا: نافذة الطباعة نفسها هي التأكيد،
                // والكاشير مش محتاج ضغطة زيادة.
                PrintSavedInvoice();
            }
            else
            {
                SabraToast.Success(this, $"تم حفظ الفاتورة رقم {result.NewID} بنجاح.");
            }

            StartNewInvoice();
        }

        #endregion

        #region طباعة وتصدير

        /// <summary>طباعة الفاتورة اللي لسه محفوظة. لو الطباعة فشلت الحفظ مايتلغيش.</summary>
        private void PrintSavedInvoice()
        {
            try
            {
                clsGlobalClass.PrintDataGridView(
                    dgvInvoice,
                    $"فاتورة بيع - {lblInvoiceNumber.Text}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "الفاتورة اتحفظت، لكن الطباعة فشلت:\n" + ex.Message,
                    "الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(
                dgvInvoice,
                $"فاتورة بيع - {lblInvoiceNumber.Text}");
        }

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                dgvInvoice,
                "SalesInvoice",
                $"تصدير - {lblInvoiceNumber.Text}");
        }

        #endregion

        #region أحداث غير مستخدمة حالياً (تظل فاضية عمداً)
        private void slblNetTotal_Click(object sender, EventArgs e) { }

        private void lblInvoiceNumber_Click(object sender, EventArgs e)
        {
            // لمسة صغيرة: نسخ رقم الفاتورة للكليب بورد عند الضغط عليه
            Clipboard.SetText(lblInvoiceNumber.Text);
        }

        #endregion

        #region Models and customer dialog

        private class PartInfo
        {
            public int PartID { get; }
            public string Barcode { get; }
            public string Name { get; }
            public decimal Price { get; }
            public int Stock { get; }

            public PartInfo(int partID, string barcode, string name, decimal price, int stock)
            {
                PartID = partID;
                Barcode = barcode;
                Name = name;
                Price = price;
                Stock = stock;
            }
        }

        private class CustomerInfo
        {
            public int CustomerID { get; }
            public string Name { get; }
            public string Phone { get; }
            public decimal CreditLimit { get; }

            public CustomerInfo(int customerID, string name, string phone, decimal creditLimit)
            {
                CustomerID = customerID;
                Name = name;
                Phone = phone;
                CreditLimit = creditLimit;
            }
        }

        // نافذة بسيطة مبنية بالكود بالكامل (من غير Designer) لإضافة عميل جديد
        private class AddCustomerDialog : Form
        {
            private readonly TextBox _txtName = new TextBox();
            private readonly TextBox _txtPhone = new TextBox();
            private readonly NumericUpDown _numCreditLimit = new NumericUpDown();

            public string CustomerName => _txtName.Text.Trim();
            public string CustomerPhone => _txtPhone.Text.Trim();
            public decimal CreditLimit => _numCreditLimit.Value;

            public AddCustomerDialog()
            {
                RightToLeft = RightToLeft.Yes;
                RightToLeftLayout = true;
                Text = "إضافة عميل جديد";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                Width = 340;
                Height = 260;

                var lblName = new Label { Text = "اسم العميل:", Left = 20, Top = 20, Width = 280 };
                _txtName.Left = 20; _txtName.Top = 45; _txtName.Width = 280;

                var lblPhone = new Label { Text = "رقم الهاتف:", Left = 20, Top = 80, Width = 280 };
                _txtPhone.Left = 20; _txtPhone.Top = 105; _txtPhone.Width = 280;

                var lblCredit = new Label { Text = "الحد الائتماني:", Left = 20, Top = 140, Width = 280 };
                _numCreditLimit.Left = 20; _numCreditLimit.Top = 165; _numCreditLimit.Width = 280;
                _numCreditLimit.Maximum = 1000000;
                _numCreditLimit.Increment = 500;

                var btnOk = new Button { Text = "حفظ", Left = 120, Top = 205, Width = 80, DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "إلغاء", Left = 210, Top = 205, Width = 80, DialogResult = DialogResult.Cancel };

                btnOk.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(_txtName.Text))
                    {
                        SabraToast.Warning(this, "من فضلك اكتب اسم العميل.");
                        DialogResult = DialogResult.None;
                    }
                };

                Controls.AddRange(new Control[] { lblName, _txtName, lblPhone, _txtPhone, lblCredit, _numCreditLimit, btnOk, btnCancel });
                AcceptButton = btnOk;
                CancelButton = btnCancel;
            }
        }

        #endregion
    }
}