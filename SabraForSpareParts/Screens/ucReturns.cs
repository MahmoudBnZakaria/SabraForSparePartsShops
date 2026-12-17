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
    public partial class ucReturns : SabraUserControl
    {
        private Font _boldFont;


        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadReturns();
            BindGrid(_allReturns);

            BuildSearchBox();

            // مفيش أعمدة أزرار في الجدول، فحدث CellContentClick مكانش بيتنادى أصلاً.
            // التفاصيل بقت على الدبل كليك.
            sdgvReturns.CellDoubleClick -= sdgvReturns_CellContentClick;
            sdgvReturns.CellDoubleClick += sdgvReturns_CellContentClick;
        }

        /// <summary>
        /// الشاشة مكانش فيها بحث خالص. الخانة بتتحط في مساحة فاضية في كارت العنوان
        /// (بين الأزرار على الشمال والعنوان على اليمين) وبتفلتر القايمة وانت بتكتب.
        /// </summary>
        private void BuildSearchBox()
        {
            if (sabraPanel1 == null || _searchBox != null)
                return;

            _searchBox = new SabraTextBox
            {
                Location = new Point(560, 33),
                Size = new Size(560, 46),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                PlaceholderText = "ابحث برقم المرتجع / الفاتورة / العميل / القطعة",
                TabIndex = 0
            };

            _searchBox.TextChanged += (_, _) => ApplySearch();

            sabraPanel1.Controls.Add(_searchBox);
            _searchBox.BringToFront();
        }

        private void ApplySearch()
        {
            string term = _searchBox?.Text?.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                BindGrid(_allReturns);
                return;
            }

            var filtered = _allReturns.Where(r =>
                    (r.ReturnNumber ?? string.Empty).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.InvoiceNumber ?? string.Empty).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.CustomerName ?? string.Empty).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.PartName ?? string.Empty).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.Reason ?? string.Empty).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            BindGrid(filtered);
        }

        #region Models & Enums

        private enum PartStatus
        {
            BackToStock, // ترجع للمخزون
            Damaged      // تالفة
        }

        private class ReturnModel
        {
            public string ReturnNumber { get; set; }
            public string InvoiceNumber { get; set; }
            public string CustomerName { get; set; }
            public string PartName { get; set; }
            public int Quantity { get; set; }
            public string Reason { get; set; }
            public PartStatus Status { get; set; }
            public DateTime Date { get; set; }
        }

        #endregion

        #region Fields

        // المرتجعات بتتحمّل من الداتابيز عن طريق clsReturnsBusiness (مفيش بيانات وهمية).
        private List<ReturnModel> _allReturns = new();

        private SabraTextBox _searchBox;
        private readonly clsReturnsBusiness _returnsBusiness = new();

        #endregion

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public ucReturns()
        {
            InitializeComponent();

            BuildShell();

            // العنوان والتعليق كانوا فوق بعض في نفس المكان.
            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lbl);
            this.Load += ucReturns_Load;
        }

        private void ucReturns_Load(object sender, EventArgs e)
        {
            SetupGridColumns();
            LoadReturns();
            BindGrid(_allReturns);
        }

        /// <summary>
        /// الشاشة كانت هيدر فوق وجدول بإحداثيات ثابتة، فبينهم فراغ ثابت
        /// والجدول مش بياخد المساحة المتاحة. بقت حاوية واحدة بصفين.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, sdgvReturns);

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

            Control[] rows = { sabraPanel1, sdgvReturns };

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

        private void LoadReturns()
        {
            clsBusy.Begin(this);

            try
            {
                LoadReturnsCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private async void LoadReturnsCore()
        {
            clsBusy.Begin(this);

            OperationResult<List<Sabra.DataLayer.Models.Return>> result = null;

            try
            {
                result = await Task.Run(() => _returnsBusiness.GetAll());
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucReturns.LoadReturnsCore");
            }
            finally
            {
                clsBusy.End(this);
            }

            if (IsDisposed)
                return;

            if (result == null || !result.Success)
            {
                _allReturns.Clear();
                MessageBox.Show(result?.Message ?? "تعذر تحميل المرتجعات", "تعذر تحميل المرتجعات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _allReturns = (result.Data ?? new List<Sabra.DataLayer.Models.Return>())
                .Select(ret => new ReturnModel
                {
                    ReturnNumber = $"RET-{ret.ReturnID:D6}",
                    InvoiceNumber = $"INV-{ret.InvoiceID:D6}",
                    // البيع النقدي من غير عميل مسجل بيرجع NULL من الداتابيز.
                    CustomerName = string.IsNullOrWhiteSpace(ret.CustomerName)
                        ? "عميل نقدي"
                        : ret.CustomerName,
                    PartName = ret.PartName,
                    Quantity = ret.Quantity,
                    Reason = ret.Reason,
                    Status = clsStatusNames.Is(ret.StatusName, clsStatusNames.Damaged)
                        ? PartStatus.Damaged
                        : PartStatus.BackToStock,
                    Date = ret.ReturnDate
                })
                .ToList();
        }

        #region Grid Setup

        private void SetupGridColumns()
        {
            sdgvReturns.Columns.Clear();
            sdgvReturns.AutoGenerateColumns = false;
            sdgvReturns.RightToLeft = RightToLeft.Yes;
            sdgvReturns.AllowUserToAddRows = false;
            sdgvReturns.AllowUserToDeleteRows = false;
            sdgvReturns.ReadOnly = true;
            sdgvReturns.RowHeadersVisible = false;
            sdgvReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            sdgvReturns.MultiSelect = false;
            sdgvReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colReturnNumber",
                HeaderText = "رقم المرتجع"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colInvoiceNumber",
                HeaderText = "رقم الفاتورة"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCustomer",
                HeaderText = "العميل"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPart",
                HeaderText = "القطعة"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "الكمية"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colReason",
                HeaderText = "السبب"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "حالة القطعة"
            });
            sdgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                HeaderText = "التاريخ"
            });

            sdgvReturns.CellFormatting += SdgvReturns_CellFormatting;
        }

        private void SdgvReturns_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sdgvReturns.Columns[e.ColumnIndex].Name != "colStatus") return;
            if (e.Value == null) return;

            var text = e.Value.ToString();
            if (text == "ترجع للمخزون")
                e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);   // أخضر
            else if (text == "تالفة")
                e.CellStyle.ForeColor = Color.FromArgb(211, 47, 47);   // أحمر

            // الخط بيتخزن مرة واحدة — new Font جوه CellFormatting بيعمل خط جديد لكل خلية في كل رسم.
            if (_boldFont == null || _boldFont.FontFamily != sdgvReturns.Font.FontFamily || _boldFont.Size != sdgvReturns.Font.Size)
                _boldFont = new Font(sdgvReturns.Font, FontStyle.Bold);

            e.CellStyle.Font = _boldFont;
        }

        private void BindGrid(List<ReturnModel> returns)
        {
            sdgvReturns.Rows.Clear();

            foreach (var ret in returns.OrderByDescending(r => r.Date))
            {
                int rowIndex = sdgvReturns.Rows.Add();
                var row = sdgvReturns.Rows[rowIndex];

                row.Cells["colReturnNumber"].Value = ret.ReturnNumber;
                row.Cells["colInvoiceNumber"].Value = ret.InvoiceNumber;
                row.Cells["colCustomer"].Value = ret.CustomerName;
                row.Cells["colPart"].Value = ret.PartName;
                row.Cells["colQuantity"].Value = ret.Quantity.ToString(CultureInfo.InvariantCulture);
                row.Cells["colReason"].Value = ret.Reason;
                row.Cells["colStatus"].Value = GetStatusText(ret.Status);
                row.Cells["colDate"].Value = ret.Date.ToString("d/M/yyyy", CultureInfo.InvariantCulture);

                row.Tag = ret; // نربط الصف بالكائن الأصلي عشان نستخدمه لو حبينا نعرض تفاصيل
            }
        }

        private string GetStatusText(PartStatus status)
        {
            switch (status)
            {
                case PartStatus.BackToStock: return "ترجع للمخزون";
                case PartStatus.Damaged: return "تالفة";
                default: return "";
            }
        }

        #endregion

        #region Event Handlers

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(sdgvReturns, "قائمة المرتجعات");
        }

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                sdgvReturns,
                "ReturnsList",
                "قائمة المرتجعات");
        }

        private void sbtnAddNewReturn_Click(object sender, EventArgs e)
        {
            // الزرار كان بيقول رسالة بس. دلوقتي بينقل المستخدم على قائمة الفواتير
            // اللي منها بيتسجل المرتجع (مربوط بفاتورة أصلية).
            SabraToast.Info(this, "اختار الفاتورة من قائمة الفواتير واضغط (مرتجع) لتسجيل المرتجع.");
            RequestNavigation(MenuScreen.InvoicesList);
        }

        private void sdgvReturns_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = sdgvReturns.Rows[e.RowIndex];
            var ret = row.Tag as ReturnModel;
            if (ret == null) return;

            MessageBox.Show("مرتجع رقم " + ret.ReturnNumber +
                "\nالفاتورة: " + ret.InvoiceNumber +
                "\nالعميل: " + ret.CustomerName +
                "\nالقطعة: " + ret.PartName + " (الكمية: " + ret.Quantity + ")" +
                "\nالسبب: " + ret.Reason +
                "\nحالة القطعة: " + GetStatusText(ret.Status), "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}