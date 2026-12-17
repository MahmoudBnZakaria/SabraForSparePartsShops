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
    public partial class ucInvoicesList : SabraUserControl
    {
        private Font _boldFont;


        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadInvoices();

            // "من البداية" = أول تاريخ فاتورة موجود فعلاً، وبيتظبط بعد التحميل
            // عشان الفلتر مايقفلش على تاريخ النهاردة ويخفي الفواتير القديمة.
            dtpFrom.Value = EarliestInvoiceDate();

            BindGrid(_allInvoices);
            UpdateSummaryCards();
        }

        #region Models & Enums

        private enum InvoicePaymentStatus
        {
            Paid,       // مسدد بالكامل
            Partial,    // مدفوع جزئي
            Deferred    // آجل
        }

        private enum PeriodFilter
        {
            All = 0,
            Today = 1,
            ThisWeek = 2,
            ThisMonth = 3
        }

        private class InvoiceModel
        {
            public int InvoiceID { get; set; }
            public string InvoiceNumber { get; set; }
            public DateTime Date { get; set; }
            public string CustomerName { get; set; }
            public string EmployeeName { get; set; }
            public decimal NetAmount { get; set; }
            public decimal PaidAmount { get; set; }
            public decimal RemainingAmount => NetAmount - PaidAmount;
            public InvoicePaymentStatus Status { get; set; }
        }

        #endregion

        #region Fields

        // البيانات بتيجي من clsSalesInvoiceBusiness (LoadInvoices) — مفيش بيانات وهمية هنا.
        private List<InvoiceModel> _allInvoices = new();
        private readonly clsSalesInvoiceBusiness _invoiceBusiness = new();
        private readonly clsReturnsBusiness _returnsBusiness = new();

        // أسماء أعمدة الأزرار في الجدول
        private const string ColView = "colView";
        private const string ColPrint = "colPrint";
        private const string ColAction = "colAction"; // دفعة أو مرتجع حسب حالة الفاتورة

        // عشان منمنعش الفلاتر إنها تشتغل قبل ما التحميل الأولي يخلص
        private bool _isInitialized = false;

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        /// <summary>شريط الفلاتر المفعّلة (شيبس) — صف في هيكل الشاشة.</summary>
        private Panel _chipsStrip;

        /// <summary>هيدر الشاشة الجديد.</summary>
        private clsScreenHeader _header;

        // كروت الإحصائيات الجديدة + حاويتها.
        private clsStatCardView[] _statCards;
        private TableLayoutPanel _cardsRow;

        /// <summary>بينقل خانة البحث من الهيدر القديم لصف الفلاتر (الأحداث بتفضل مربوطة).</summary>
        private void MoveSearchIntoFilters()
        {
            if (stxbxInvoiceNumber == null || spnlDataGridViewOPtions == null)
                return;

            if (stxbxInvoiceNumber.Parent != null)
                stxbxInvoiceNumber.Parent.Controls.Remove(stxbxInvoiceNumber);

            stxbxInvoiceNumber.Dock = DockStyle.None;
            stxbxInvoiceNumber.Location = new Point(0, 0);
            stxbxInvoiceNumber.Size = new Size(260, 36);
            stxbxInvoiceNumber.MinimumSize = new Size(180, 32);

            spnlDataGridViewOPtions.Controls.Add(stxbxInvoiceNumber);
        }

        // حاوية الصفوف: كل صف بياخد عرضه منها بدل الإحداثيات الثابتة.
        private TableLayoutPanel _rootLayout;

        #endregion

        public ucInvoicesList()
        {
            InitializeComponent();

            // كل الهيكل (هيدر / كروت / فلاتر / شيبس / جدول) بيتبني هنا من الأول،
            // وصف الفلاتر بيتعمل على بانل جديد جوه BuildRootLayout.
            BuildRootLayout();

            AttachActiveFilters();

            this.Load += ucInvoicesList_Load;
        }

        /// <summary>
        /// الشاشة كانت أبناؤها بإحداثيات ثابتة (x=10 وعرض ١٦٠٨)، فلما المساحة
        /// المتاحة تبقى أقل من كده المحتوى يتقص من ناحية ويسيب فراغ من ناحية.
        /// هنا كل صف بقى خلية في جدول واحد بياخد عرضه من الحاوية: الهيدر،
        /// كروت الإجماليات، صف الفلاتر، شريط الفلاتر المفعّلة، والجدول.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
        /// <summary>
        /// البانل اللي بتتحط فيه كنترولات الديزاينر القديمة بعد ما تتشال من الشجرة.
        /// مش متضاف للشاشة خالص، فمالوش أي تأثير على التخطيط، وبيسيب الأزرار
        /// والليبلات عايشة (PerformClick على الأزرار القديمة، ونصوص الكروت).
        /// </summary>
        private readonly Panel _parking = new Panel { Size = new Size(1, 1) };

        /// <summary>بيشيل كنترول من الشجرة ويحطه في البانل المخزّن (من غير عرض).</summary>
        private void Park(Control control)
        {
            if (control == null || control.Parent == _parking)
                return;

            _parking.Controls.Add(control);
        }

        /// <summary>
        /// الشاشة اتبنت من الأول على هيكل clsScreenRows (نفس شاشة المخزون):
        /// هيدر / كروت / فلاتر / شيبس / جدول، كل صف خلية في جدول واحد بياخد
        /// عرضه من الشاشة. الهيدر القديم وجدول الكروت القديم وصف الفلاتر القديم
        /// اتشالوا من الشجرة بالكامل — مش مخفيين، مش موجودين.
        /// </summary>
        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            // الهيدر القديم (sabraPanel1) وجدول الكروت القديم (tableLayoutPanel1)
            // بيخرجوا من الشجرة خالص. أزرارهم وليبلاتهم بتفضل عايشة في البانل المخزّن.
            Park(sabraPanel1);
            Park(tableLayoutPanel1);

            // صف الفلاتر: بانل جديد بيتبني في الكود، والحقول بتتنقل له،
            // والبانل القديم spnlDataGridViewOPtions بيتشال من الشجرة.
            // نفس شكل كارت الفلاتر القديم (سطح أبيض بإطار رمادي مدوّر) بس بانل
            // جديد — القديم كان بإحداثيات مطلقة وعرض ١٦٠٨ فبيخرج عن الشاشة.
            var filters = new SabraPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RightToLeft = RightToLeft.Yes,
                BackColor = clsTheme.Surface,
                ForeColor = clsTheme.TextStrong,
                BorderColor = clsTheme.BorderGray,
                BorderRadius = 15,
                BorderSize = 1,
                EnableHover = true,
                GradientAngle = 90F,
                GradientTopColor = clsTheme.Surface,
                GradientBottomColor = clsTheme.Surface,
                HoverBackColor = clsTheme.SurfaceTint
            };

            if (spnlDataGridViewOPtions != null)
            {
                var fields = spnlDataGridViewOPtions.Controls.Cast<Control>().ToList();

                foreach (Control field in fields)
                    filters.Controls.Add(field);

                Park(spnlDataGridViewOPtions);
            }

            clsFilterRow.Build(filters, searchPlaceholder: "ابحث برقم الفاتورة");

            // صف الفلاتر بياخد ارتفاعه الفعلي (صف واحد أو سطرين بعد اللف).
            if (clsFilterRow.LastBuiltHeight > 0)
                filters.MinimumSize = new Size(0, clsFilterRow.LastBuiltHeight);

            // شريط الفلاتر المفعّلة (شيبس).
            _chipsStrip = clsActiveFilters.CreateStrip();
            _chipsStrip.Dock = DockStyle.Fill;
            _chipsStrip.Margin = new Padding(0);

            // كروت الإحصائيات الجديدة (أيقونة + قيمة + تسمية + وحدة).
            _statCards = new[]
            {
                NewCard("إجمالي المبيعات", "\u25A3", clsTheme.Primary, "ج.م"),
                NewCard("المحصّل", "\u25B2", clsTheme.SuccessInk, "ج.م"),
                NewCard("المتأخرات", "\u25CF", clsTheme.Danger, "ج.م"),
                NewCard("عدد الفواتير", "\u25A0", clsTheme.SlateSoft, "فاتورة"),
                NewCard("متوسط الفاتورة", "$", clsTheme.WarningInk, "ج.م")
            };

            _cardsRow = clsStatCards.Build(_statCards).Control;
            _cardsRow.Dock = DockStyle.Fill;
            _cardsRow.Margin = new Padding(0);

            dgvInvoicesList.Dock = DockStyle.Fill;
            dgvInvoicesList.Margin = new Padding(0);

            // هيدر الشاشة الجديد (عنوان + سطر فرعي + أزرار). الأزرار القديمة
            // بتتنادى بـPerformClick فكل المنطق القديم شغال زي ما هو.
            _header = clsScreenHeader.Build(
                "الفواتير",
                "آخر تحديث " + DateTime.Now.ToString("HH:mm"),
                clsScreenHeaderAction.Primary("فاتورة جديدة", () => sbtnAddNewInvoice?.PerformClick()),
                clsScreenHeaderAction.Success("تصدير Excel", () => sbtnExportAsExcel?.PerformClick()),
                clsScreenHeaderAction.Neutral("طباعة", () => sbtnPrint?.PerformClick()));

            _rootLayout = clsScreenRows.Build(this)
                .AddRow(_header.Control, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .Cards(_cardsRow)
                .Filters(filters)
                .Chips(_chipsStrip)
                .Grid(dgvInvoicesList)
                .Apply();
        }

        private void ucInvoicesList_Load(object sender, EventArgs e)
        {
            _searchDebounce.Tick += (_, _) =>
            {
                _searchDebounce.Stop();
                ApplyFilters();
            };

            SetupGridColumns();
            SetupDatePickers();
            SetupFilters();
            LoadInvoices();

            // "من البداية" = أول تاريخ فاتورة موجود فعلاً، وبيتظبط بعد التحميل
            // عشان الفلتر مايقفلش على تاريخ النهاردة ويخفي الفواتير القديمة.
            dtpFrom.Value = EarliestInvoiceDate();

            BindGrid(_allInvoices);
            UpdateSummaryCards();

            _isInitialized = true;
        }

        private void LoadInvoices()
        {
            LoadInvoicesAsync();
        }

        // الفترة اللي البيانات المحمّلة بتخصها — لو التقويم اتغير، بنعيد التحميل من السيرفر.
        private DateTime? _loadedFrom;
        private DateTime? _loadedTo;

        /// <summary>
        /// التحميل بقى غير متزامن: الاستعلام على خيط تاني، والربط على خيط الواجهة،
        /// وأي فشل اتصال بيبقى بانر جوه الشاشة مع زرار إعادة المحاولة.
        /// </summary>
        private async void LoadInvoicesAsync()
        {
            DateTime? from = dtpFrom?.Value.Date;
            DateTime? to = dtpTo?.Value.Date;

            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    // الفترة بتتبعت لـSQL بدل ما كل تاريخ المتجر يتحمل ويتفلتر في الذاكرة.
                    var result = await clsBusy.FetchAsync(() =>
                        from.HasValue && to.HasValue
                            ? _invoiceBusiness.GetAll(from.Value, to.Value)
                            : _invoiceBusiness.GetAll());

                    if (IsDisposed)
                        return;

                    ApplyLoadedInvoices(result, from, to);
                },
                "جارٍ تحميل الفواتير...",
                "ucInvoicesList.LoadInvoices",
                retry: LoadInvoices);
        }

        private void ApplyLoadedInvoices(
            Sabra.LogicLayer.OperationResult<System.Collections.Generic.List<SalesInvoice>> result,
            DateTime? from,
            DateTime? to)
        {
            _loadedFrom = from;
            _loadedTo = to;

            if (result == null || !result.Success)
            {
                _allInvoices.Clear();

                clsScreenLoader.ShowBanner(
                    this,
                    new InvalidOperationException(result?.Message ?? "تعذر تحميل الفواتير"),
                    LoadInvoices);

                return;
            }

            _allInvoices = (result.Data ?? new List<SalesInvoice>())
                .Select(invoice => new InvoiceModel
                {
                    InvoiceID = invoice.InvoiceID,
                    InvoiceNumber = $"INV-{invoice.InvoiceID:D6}",
                    Date = invoice.DateTime,
                    CustomerName = string.IsNullOrWhiteSpace(invoice.CustomerName) ? "عميل نقدي" : invoice.CustomerName,
                    EmployeeName = invoice.EmployeeName,
                    NetAmount = invoice.FinalAmount,
                    PaidAmount = invoice.PaidAmount,
                    Status = invoice.RemainingBalance <= 0
                        ? InvoicePaymentStatus.Paid
                        : invoice.PaidAmount > 0 ? InvoicePaymentStatus.Partial : InvoicePaymentStatus.Deferred
                })
                .ToList();
        }

        #region Grid Setup

        private void SetupGridColumns()
        {
            dgvInvoicesList.Columns.Clear();
            dgvInvoicesList.AutoGenerateColumns = false;
            dgvInvoicesList.RightToLeft = RightToLeft.Yes;
            dgvInvoicesList.AllowUserToAddRows = false;
            dgvInvoicesList.AllowUserToDeleteRows = false;
            dgvInvoicesList.ReadOnly = true;
            dgvInvoicesList.RowHeadersVisible = false;
            dgvInvoicesList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoicesList.MultiSelect = false;

            // شكل الجريد زي المواصفات: هيدر ٤٤ من غير لف، صف ٤٢،
            // وعروض أعمدة ثابتة مع سكرول أفقي بدل ما العناوين تتقطع.
            dgvInvoicesList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInvoicesList.ColumnHeadersHeight = 44;
            dgvInvoicesList.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvInvoicesList.ColumnHeadersDefaultCellStyle.Font = clsTheme.FontExact(11F, FontStyle.Bold);
            dgvInvoicesList.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgvInvoicesList.AllowUserToResizeColumns = true;
            dgvInvoicesList.DefaultCellStyle.Font = clsTheme.Type.GridCell;
            dgvInvoicesList.RowTemplate.Height = 42;
            dgvInvoicesList.ScrollBars = ScrollBars.Both;

            dgvInvoicesList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colInvoiceNumber",
                Width = 140,
                HeaderText = "رقم الفاتورة"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                Width = 110,
                HeaderText = "التاريخ"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCustomer",
                Width = 180,
                HeaderText = "العميل"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmployee",
                Width = 150,
                HeaderText = "الموظف"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNet",
                Width = 110,
                HeaderText = "الصافي"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPaid",
                Width = 110,
                HeaderText = "المدفوع"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRemaining",
                Width = 110,
                HeaderText = "المتبقي"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                Width = 110,
                HeaderText = "الحالة"
            });
            dgvInvoicesList.Columns.Add(new DataGridViewButtonColumn
            {
                Name = ColView,
                Width = 80,
                HeaderText = "",
                Text = "عرض",
                UseColumnTextForButtonValue = true
            });
            dgvInvoicesList.Columns.Add(new DataGridViewButtonColumn
            {
                Name = ColPrint,
                Width = 90,
                HeaderText = "",
                Text = "طباعة",
                UseColumnTextForButtonValue = true
            });
            dgvInvoicesList.Columns.Add(new DataGridViewButtonColumn
            {
                Name = ColAction,
                Width = 110,
                HeaderText = "الإجراءات",
                UseColumnTextForButtonValue = false // النص هيتحدد لكل صف حسب حالته (دفعة / مرتجع)
            });

            dgvInvoicesList.CellFormatting += DgvInvoicesList_CellFormatting;
        }

        private void DgvInvoicesList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInvoicesList.Columns[e.ColumnIndex].Name != "colStatus") return;
            if (e.Value == null) return;

            var text = e.Value.ToString();
            if (clsStatusNames.Is(text, clsStatusNames.Paid))
                e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);   // أخضر
            else if (text == "جزئي")
                e.CellStyle.ForeColor = Color.FromArgb(237, 108, 2);   // برتقالي
            else if (text == "آجل")
                e.CellStyle.ForeColor = Color.FromArgb(211, 47, 47);   // أحمر

            // الخط بيتخزن مرة واحدة — new Font جوه CellFormatting بيعمل خط جديد لكل خلية في كل رسم.
            if (_boldFont == null || _boldFont.FontFamily != dgvInvoicesList.Font.FontFamily || _boldFont.Size != dgvInvoicesList.Font.Size)
                _boldFont = new Font(dgvInvoicesList.Font, FontStyle.Bold);

            e.CellStyle.Font = _boldFont;
        }

        private void BindGrid(List<InvoiceModel> invoices)
        {
            // بنحفظ رقم الفاتورة المختارة ونرجّعها بعد إعادة البناء.
            int? selectedID = (dgvInvoicesList.CurrentRow?.Tag as InvoiceModel)?.InvoiceID;

            dgvInvoicesList.SuspendLayout();

            try
            {
            dgvInvoicesList.Rows.Clear();

            foreach (var inv in invoices.OrderByDescending(i => i.Date).ThenByDescending(i => i.InvoiceID))
            {
                int rowIndex = dgvInvoicesList.Rows.Add();
                var row = dgvInvoicesList.Rows[rowIndex];

                row.Cells["colInvoiceNumber"].Value = inv.InvoiceNumber;
                row.Cells["colDate"].Value = inv.Date.ToString("HH:mm dd/M/yyyy", CultureInfo.InvariantCulture);
                row.Cells["colCustomer"].Value = inv.CustomerName;
                row.Cells["colEmployee"].Value = inv.EmployeeName;
                row.Cells["colNet"].Value = inv.NetAmount.ToString("N0", CultureInfo.InvariantCulture) + " ج";
                row.Cells["colPaid"].Value = inv.PaidAmount.ToString("N0", CultureInfo.InvariantCulture) + " ج";
                row.Cells["colRemaining"].Value = inv.RemainingAmount > 0
                    ? inv.RemainingAmount.ToString("N0", CultureInfo.InvariantCulture) + " ج"
                    : "0";
                row.Cells["colStatus"].Value = GetStatusText(inv.Status);
                row.Cells[ColAction].Value = inv.Status == InvoicePaymentStatus.Paid ? "مرتجع" : "+ دفعة";

                row.Tag = inv; // نربط الصف بالكائن الأصلي عشان نستخدمه في أحداث أزرار الإجراءات

                if (selectedID.HasValue && inv.InvoiceID == selectedID.Value)
                    row.Selected = true;
            }
            }
            finally
            {
                dgvInvoicesList.ResumeLayout();
            }
        }

        private string GetStatusText(InvoicePaymentStatus status)
        {
            switch (status)
            {
                case InvoicePaymentStatus.Paid: return "مسدد";
                case InvoicePaymentStatus.Partial: return "جزئي";
                case InvoicePaymentStatus.Deferred: return "آجل";
                default: return "";
            }
        }

        #endregion

        #region Filters Setup

        private void SetupFilters()
        {
            smbxPeriod.Items.Clear();
            smbxPeriod.Items.AddRange(new object[]
            {
                "كل الفترات",
                "اليوم",
                "هذا الإسبوع",
                "هذا الشهر"
            });
            smbxPeriod.SelectedIndex = 0;

            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.AddRange(new object[]
            {
                "كل الحالات",
                "مدفوع بالكامل",
                "مدفوع جزئي",
                "آجل"
            });
            cmbPaymentStatus.SelectedIndex = 0;
        }

        private void SetupDatePickers()
        {
            // القيمة الافتراضية بتتظبط بعد تحميل الفواتير في ucInvoicesList_Load

            dtpFrom.Value = EarliestInvoiceDate();
            dtpTo.Value = DateTime.Now;
        }

        #endregion

        #region Filtering Logic

        private void ApplyFilters()
        {
            if (!_isInitialized || _allInvoices == null) return;

            // لو المستخدم غيّر الفترة، بنجيبها من الداتابيز الأول بدل فلترة اللي في الذاكرة.
            var fromValue = dtpFrom?.Value.Date;
            var toValue = dtpTo?.Value.Date;

            if (fromValue.HasValue && toValue.HasValue &&
                (fromValue != _loadedFrom || toValue != _loadedTo))
            {
                LoadInvoices();

                return;
            }

            IEnumerable<InvoiceModel> query = _allInvoices;

            // فلترة النص (رقم فاتورة أو اسم عميل)
            var searchText = stxbxInvoiceNumber.Text != null ? stxbxInvoiceNumber.Text.Trim() : string.Empty;
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(i =>
                    i.InvoiceNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    i.CustomerName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // فلترة المدى الزمني (بيتحدد تلقائيًا من اختيار "الفترة" أو يدويًا من التقويمين)
            var fromDate = dtpFrom.Value.Date;
            var toDate = dtpTo.Value.Date;
            query = query.Where(i => i.Date.Date >= fromDate && i.Date.Date <= toDate);

            // فلترة الحالة
            var statusIndex = cmbPaymentStatus.SelectedIndex;
            if (statusIndex > 0)
            {
                InvoicePaymentStatus selectedStatus;
                switch (statusIndex)
                {
                    case 1: selectedStatus = InvoicePaymentStatus.Paid; break;
                    case 2: selectedStatus = InvoicePaymentStatus.Partial; break;
                    case 3: selectedStatus = InvoicePaymentStatus.Deferred; break;
                    default: selectedStatus = InvoicePaymentStatus.Paid; break;
                }
                query = query.Where(i => i.Status == selectedStatus);
            }

            BindGrid(query.ToList());

            // الشيبس بتتظبط بعد الفلترة عشان تعكس اللي مفعّل دلوقتي.
            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط فوق الجدول بيعرض الفلاتر الشغالة دلوقتي. كل شيب بيتشال لوحده،
        /// و«مسح الكل» بيرجّع الشاشة لكل الفواتير.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvInvoicesList == null)
                return;

            // الشريط اتعمل في BuildRootLayout وبقى صف في الهيكل.
            Panel strip = _chipsStrip ?? clsActiveFilters.CreateStrip();

            if (_chipsStrip == null)
            {
                strip.Dock = DockStyle.Fill;
                Controls.Add(strip);
                strip.BringToFront();
            }

            _activeFilters = clsActiveFilters
                .Attach(strip, ApplyFilters)
                .Add("بحث",
                    () => stxbxInvoiceNumber.Text.Trim(),
                    () => stxbxInvoiceNumber.Text = string.Empty)
                .Add("الفترة",
                    () => smbxPeriod.SelectedIndex > 0 ? smbxPeriod.Text : string.Empty,
                    () => smbxPeriod.SelectedIndex = 0)
                .Add("الحالة",
                    () => cmbPaymentStatus.SelectedIndex > 0 ? cmbPaymentStatus.Text : string.Empty,
                    () => cmbPaymentStatus.SelectedIndex = 0);
        }

        private void ApplyPeriodToDatePickers(PeriodFilter period)
        {
            var today = DateTime.Now.Date;
            switch (period)
            {
                case PeriodFilter.Today:
                    dtpFrom.Value = today;
                    dtpTo.Value = today;
                    break;
                case PeriodFilter.ThisWeek:
                    var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                    dtpFrom.Value = startOfWeek;
                    dtpTo.Value = today;
                    break;
                case PeriodFilter.ThisMonth:
                    dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
                    dtpTo.Value = today;
                    break;
                case PeriodFilter.All:
                default:
                    dtpFrom.Value = EarliestInvoiceDate();
                    dtpTo.Value = today;
                    break;
            }
        }

        #endregion

        #region Summary Cards

        /// <summary>
        /// أول تاريخ فاتورة موجود في الداتابيز، بدل تاريخ ثابت 2000/1/1.
        /// لو مفيش فواتير خالص بنرجع النهاردة.
        /// </summary>
        private DateTime EarliestInvoiceDate()
        {
            if (_allInvoices != null && _allInvoices.Count > 0)
                return _allInvoices.Min(invoice => invoice.Date);

            return DateTime.Today;
        }

        private void UpdateSummaryCards()
        {
            lblOutstandingDebts.Text = _allInvoices.Sum(i => i.RemainingAmount).ToString("N0", CultureInfo.InvariantCulture);
            lblCollected.Text = _allInvoices.Sum(i => i.PaidAmount).ToString("N0", CultureInfo.InvariantCulture);
            lblTotalSales.Text = _allInvoices.Sum(i => i.NetAmount).ToString("N0", CultureInfo.InvariantCulture);
            lblTotalInvoice.Text = _allInvoices.Count.ToString("N0", CultureInfo.InvariantCulture);

            // عدّاد الهيدر كان "إجمالي 1084 فاتورة" مكتوب في الديزاينر ومحدش بيحدّثه.
            if (lblNumberOfInvoices != null)
                lblNumberOfInvoices.Text = $"إجمالي {_allInvoices.Count:N0} فاتورة";

            SyncStatCards();
        }

        /// <summary>بيقرا أرقام الكروت من اللابلز اللي بتتحدث، فمفيش منطق مكرر.</summary>
        private void SyncStatCards()
        {
            if (_statCards == null || _statCards.Length < 5)
                return;

            decimal average = _allInvoices.Count == 0
                ? 0m
                : _allInvoices.Sum(i => i.NetAmount) / _allInvoices.Count;

            _statCards[0].SetData("إجمالي المبيعات", lblTotalSales?.Text, "ج.م", "كل الفواتير المحملة", null, true, "\u25A3", clsTheme.Primary);
            _statCards[1].SetData("المحصّل", lblCollected?.Text, "ج.م", "المبالغ اللي دخلت", null, true, "\u25B2", clsTheme.SuccessInk);
            _statCards[2].SetData("المتأخرات", lblOutstandingDebts?.Text, "ج.م", "متبقي على العملاء", null, false, "\u25CF", clsTheme.Danger);
            _statCards[3].SetData("عدد الفواتير", lblTotalInvoice?.Text, "فاتورة", "خلال الفترة المحددة", null, true, "\u25A0", clsTheme.SlateSoft);
            _statCards[4].SetData("متوسط الفاتورة", average.ToString("N0", CultureInfo.InvariantCulture), "ج.م", "متوسط قيمة الفاتورة", null, true, "$", clsTheme.WarningInk);
        }

        private static clsStatCardView NewCard(string label, string icon, Color accent, string unit)
        {
            var card = new clsStatCardView { CardHeight = 112 };

            card.SetData(label, "—", unit, null, null, true, icon, accent);

            return card;
        }

        #endregion

        #region Event Handlers

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(
                dgvInvoicesList,
                "قائمة الفواتير");
        }

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                dgvInvoicesList,
                "InvoicesList",
                "قائمة الفواتير");
        }

        private void sbtnAddNewInvoice_Click(object sender, EventArgs e)
        {
            using var form = new Form
            {
                Text = "فاتورة بيع جديدة",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized
            };
            form.Controls.Add(new ucNewInvoice { Dock = DockStyle.Fill });
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadInvoices();
                ApplyFilters();
                UpdateSummaryCards();
            }
        }

        // الضغط على كارت "المديونيات" -> يفلتر على الفواتير الآجلة
        private void lblOutstandingDebts_Click(object sender, EventArgs e)
        {
            cmbPaymentStatus.SelectedIndex = 3; // آجل
        }

        // الضغط على كارت "المحصل" -> يفلتر على الفواتير المدفوعة بالكامل
        private void lblCollected_Click(object sender, EventArgs e)
        {
            cmbPaymentStatus.SelectedIndex = 1; // مدفوع بالكامل
        }

        // الضغط على كارت "إجمالي المبيعات" -> يرجّع كل الفلاتر لوضعها الافتراضي
        private void lblTotalSales_Click(object sender, EventArgs e)
        {
            cmbPaymentStatus.SelectedIndex = 0;
            smbxPeriod.SelectedIndex = 0;
        }

        // الضغط على كارت "إجمالي الفواتير" -> يعرض كل الفواتير من غير أي فلتر
        private void lblTotalInvoice_Click(object sender, EventArgs e)
        {
            stxbxInvoiceNumber.Text = string.Empty;
            cmbPaymentStatus.SelectedIndex = 0;
            smbxPeriod.SelectedIndex = 0;
            ApplyFilters();
        }

        // مؤقت البحث: بيمنع إعادة فلترة/تحميل مع كل حرف.
        private readonly System.Windows.Forms.Timer _searchDebounce =
            new System.Windows.Forms.Timer { Interval = 350 };

        private void stxbxInvoiceNumber_TextChanged(object sender, EventArgs e)
        {
            _searchDebounce.Stop();
            _searchDebounce.Start();
        }

        private void smbxPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitialized) return;

            var period = (PeriodFilter)smbxPeriod.SelectedIndex;
            ApplyPeriodToDatePickers(period);
            ApplyFilters();
        }

        private void cmbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void dgvInvoicesList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dgvInvoicesList.Rows[e.RowIndex];
            var invoice = row.Tag as InvoiceModel;
            if (invoice == null) return;

            var columnName = dgvInvoicesList.Columns[e.ColumnIndex].Name;

            if (columnName == ColView)
            {
                ShowInvoiceDetails(invoice);
            }
            else if (columnName == ColPrint)
            {
                ShowInvoiceDetails(invoice);
            }
            else if (columnName == ColAction)
            {
                if (invoice.Status == InvoicePaymentStatus.Paid)
                {
                    var confirm = SabraDialogs.Confirm("تأكيد المرتجع", "هل أنت متأكد من عمل مرتجع للفاتورة رقم " + invoice.InvoiceNumber + "؟");

                    if (confirm)
                        ProcessInvoiceReturn(invoice);
                }
                else
                {
                    CollectInvoicePayment(invoice);
                }
            }
        }

        private void ShowInvoiceDetails(InvoiceModel invoice)
        {
            var result = _invoiceBusiness.GetByID(invoice.InvoiceID);
            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(result.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var data = result.Data;
            string details = string.Join(Environment.NewLine, data.Details.Select(item =>
                $"• {item.PartName}: {item.Quantity} × {item.UnitPrice:N2} = {item.LineTotal:N2}"));
            MessageBox.Show($"الفاتورة: {invoice.InvoiceNumber}\nالتاريخ: {data.DateTime:yyyy-MM-dd HH:mm}\n" +
                $"العميل: {data.CustomerName ?? "عميل نقدي"}\nالموظف: {data.EmployeeName}\n" +
                $"الإجمالي: {data.TotalAmount:N2}\nالخصم: {data.Discount:N2}\n" +
                $"الصافي: {data.FinalAmount:N2}\nالمدفوع: {data.PaidAmount:N2}\n" +
                $"المتبقي: {data.RemainingBalance:N2}\n\n{details}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CollectInvoicePayment(InvoiceModel invoice)
        {
            var methods = clsLookupCache.PaymentMethods;
            if (methods == null || methods.Count == 0)
            {
                MessageBox.Show(clsSystemNames.NoPaymentMethods, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new Form
            {
                Text = $"تحصيل فاتورة {invoice.InvoiceNumber}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 420,
                Height = 190,
                RightToLeft = RightToLeft.Yes
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            var amount = new NumericUpDown { Minimum = 0.01m, Maximum = Math.Max(invoice.RemainingAmount, 0.01m), DecimalPlaces = 2, Dock = DockStyle.Left };
            var method = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = methods, DisplayMember = "MethodName", ValueMember = "PaymentMethodID", Dock = DockStyle.Fill };
            var save = new Button { Text = "تسجيل الدفعة", Width = 100 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = $"المتبقي: {invoice.RemainingAmount:N2}", AutoSize = true }, 0, 0);
            layout.SetColumnSpan(layout.GetControlFromPosition(0, 0), 2);
            clsTableLayoutSafe.Place(layout, new Label { Text = "المبلغ", AutoSize = true }, 0, 1);
            clsTableLayoutSafe.Place(layout, amount, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "طريقة الدفع", AutoSize = true }, 0, 2);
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
                if (!int.TryParse(method.SelectedValue?.ToString(), out int methodID)) return;
                var result = _invoiceBusiness.CollectPayment(invoice.InvoiceID, amount.Value, methodID);
                SabraToast.Success(this, result.Message);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadInvoices();
                ApplyFilters();
                UpdateSummaryCards();
            }
        }

        private void ProcessInvoiceReturn(InvoiceModel invoice)
        {
            var invoiceResult = _invoiceBusiness.GetByID(invoice.InvoiceID);
            var statusesResult = _returnsBusiness.GetItemStatuses();
            if (!invoiceResult.Success || invoiceResult.Data == null ||
                !statusesResult.Success || statusesResult.Data == null)
            {
                MessageBox.Show(invoiceResult.Success ? statusesResult.Message : invoiceResult.Message,
                    "تعذر تجهيز المرتجع", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var items = invoiceResult.Data.Details;
            if (items.Count == 0) return;

            using var form = new Form
            {
                Text = $"مرتجع فاتورة {invoice.InvoiceNumber}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 520,
                Height = 300,
                RightToLeft = RightToLeft.Yes
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 5 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            var item = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = items, DisplayMember = "PartName", Dock = DockStyle.Fill };
            var quantity = new NumericUpDown { Minimum = 1, Maximum = items[0].Quantity, Value = 1, Dock = DockStyle.Left };
            var reason = new TextBox { Dock = DockStyle.Fill };
            var status = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = statusesResult.Data, DisplayMember = "StatusName", ValueMember = "StatusID", Dock = DockStyle.Fill };
            item.SelectedValueChanged += (_, _) =>
            {
                if (item.SelectedItem is InvoiceDetail selected)
                {
                    quantity.Maximum = Math.Max(1, selected.Quantity);
                    quantity.Value = 1;
                }
            };
            var save = new Button { Text = "تسجيل المرتجع", Width = 110 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = "القطعة", AutoSize = true }, 0, 0);
            clsTableLayoutSafe.Place(layout, item, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الكمية", AutoSize = true }, 0, 1);
            clsTableLayoutSafe.Place(layout, quantity, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الحالة", AutoSize = true }, 0, 2);
            clsTableLayoutSafe.Place(layout, status, 1, 2);
            clsTableLayoutSafe.Place(layout, new Label { Text = "السبب", AutoSize = true }, 0, 3);
            clsTableLayoutSafe.Place(layout, reason, 1, 3);
            clsTableLayoutSafe.Place(layout, buttons, 0, 4);
            layout.SetColumnSpan(buttons, 2);
            layout.RowCount = 5;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            form.Controls.Add(layout);
            form.CancelButton = cancel;
            save.Click += (_, _) =>
            {
                if (item.SelectedItem is not InvoiceDetail selected ||
                    !int.TryParse(status.SelectedValue?.ToString(), out int statusID)) return;
                var result = _returnsBusiness.ProcessReturn(new Sabra.DataLayer.Models.Return
                {
                    InvoiceID = invoice.InvoiceID,
                    PartID = selected.PartID,
                    Quantity = (int)quantity.Value,
                    Reason = reason.Text,
                    StatusID = statusID,
                    ReturnDate = DateTime.Today
                });
                SabraToast.Success(this, result.Message);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadInvoices();
                ApplyFilters();
                UpdateSummaryCards();
            }
        }

        #endregion

    }
}