using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using Sabra.DataLayer.DataAccess;
using Sabra.LogicLayer;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class usDashboard : SabraUserControl
    {
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        // هيدر الشاشة الجديد.
        private clsScreenHeader _header;

        // كروت الداشبورد الجديدة + حاويتها.
        private clsStatCardView[] _statCards;
        private TableLayoutPanel _cardsRow;

        private static clsStatCardView NewCard(string label, string icon, Color accent, string unit)
        {
            var card = new clsStatCardView { CardHeight = 176 };

            card.SetData(label, "—", unit, null, null, true, icon, accent);

            return card;
        }

        /// <summary>بيقرا أرقام الكروت من اللابلز اللي بتتحدث (مصدر واحد للبيانات).</summary>
        private void SyncStatCards()
        {
            if (_statCards == null || _statCards.Length < 4)
                return;

            _statCards[0].SetData("مبيعات اليوم", lblSales?.Text, "ج.م", "إجمالي مبيعات النهاردة", null, true, "\u25A3", clsTheme.Primary);
            _statCards[1].SetData("صافي الربح", lblNetProfit?.Text, "ج.م", "بعد تكلفة البضاعة", null, true, "\u25B2", clsTheme.SuccessInk);
            _statCards[2].SetData("فواتير غير مسددة", lblUnpaidInvoices?.Text, "فاتورة", "محتاجة متابعة", null, false, "\u25CF", clsTheme.WarningInk);
            _statCards[3].SetData("مخزون منخفض", lblLowStockCount?.Text, "صنف", "أقل من الحد الأدنى", null, false, "\u25A0", clsTheme.Danger);
        }



        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            // التحميل بقى غير متزامن جوّه LoadDashboardData نفسه (الاستعلامات على خيط تاني
            // والطبقة والأزرار بتتعطّل هناك)، فمفيش داعي لطبقة تانية هنا.
            LoadDashboardData();

            // «آخر تحديث» كان بيتحط مرة واحدة وبيفضل ثابت — بقى بيتحدث كل دقيقة.
            if (_refreshTimer == null)
            {
                _refreshTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
                _refreshTimer.Tick += (_, _) =>
                {
                    if (lblLastRefresh != null)
                        lblLastRefresh.Text = "آخر تحديث " + DateTime.Now.ToString("HH:mm");
                };
            }

            _refreshTimer.Start();
        }

        private clsReportsBusiness _reportsBusiness = new clsReportsBusiness();
        private clsSalesInvoiceBusiness _salesInvoiceBusiness = new clsSalesInvoiceBusiness();
        private clsPurchaseOrderBusiness _purchaseOrderBusiness = new clsPurchaseOrderBusiness();
        private clsLookupDAL _lookUpDAL = new clsLookupDAL();
        public usDashboard()
        {
            InitializeComponent();

            BuildRootLayout();



            LoadDashboardData();
        }

        /// <summary>
        /// اللوحة كانت هيدر فوق وجدول كروت/رسوم بمقاس ثابت؛ بقت صفوف في حاوية واحدة.
        /// </summary>
        /// <summary>
        /// بانل مش متضاف للشاشة: الكنترولات القديمة بتتحط فيه بعد ما تتشال من
        /// الشجرة — مالهاش أي تأثير على التخطيط، وبتفضل عايشة للـPerformClick
        /// ولتحديث النصوص.
        /// </summary>
        private readonly Panel _parking = new Panel { Size = new Size(1, 1) };

        private void Park(Control control)
        {
            if (control == null || control.Parent == _parking)
                return;

            _parking.Controls.Add(control);
        }

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            // هيكل واحد زي باقي الشاشات: هيدر بترتيبه التصميمي، والمحتوى
            // (كروت ورسوم) بياخد الباقي — الأبعاد من مساحة الشاشة مش أرقام مطلقة.
            spnlTopPanel.Dock = DockStyle.Fill;
            spnlTopPanel.Margin = new Padding(0);

            // جسم اللوحة: شبكة عمودين في الكود. الجدول القديم كان ١٢ عمود
            // بنسب وخلايا فارغة (الكروت القديمة اللي اتشالت)، فالمساحة كانت
            // بتتقسم على خلايا مش مستخدمة والرسوم تتضغط.
            TableLayoutPanel body = BuildBodyGrid();

            _header = clsScreenHeader.Build(
                "الرئيسية",
                DateTime.Now.ToString("dddd d MMMM yyyy", new System.Globalization.CultureInfo("ar-EG")),
                clsScreenHeaderAction.Neutral("تحديث", () => sbtnRefresh?.PerformClick(), 120));

            Park(spnlTopPanel);

            // كروت الداشبورد الجديدة بدل البانلات القديمة (بانلات بعرض ثابت جوه
            // لوحة مرنة كانت بتخرج عن الحدود على المقاسات الصغيرة).
            _statCards = new[]
            {
                NewCard("مبيعات اليوم", "\u25A3", clsTheme.Primary, "ج.م"),
                NewCard("صافي الربح", "\u25B2", clsTheme.SuccessInk, "ج.م"),
                NewCard("فواتير غير مسددة", "\u25CF", clsTheme.WarningInk, "فاتورة"),
                NewCard("مخزون منخفض", "\u25A0", clsTheme.Danger, "صنف")
            };

            foreach (Control legacy in new Control[] { pnlSales, pnlLowStock, pnlUnpaidInvoices, pnlNetProfit })
            {
                if (legacy == null)
                    continue;

                Park(legacy);
            }

            _cardsRow = clsStatCards.Build(_statCards).Control;
            _cardsRow.Dock = DockStyle.Fill;
            _cardsRow.Margin = new Padding(0);

            // الفلوهات جوه بانلات الرسوم كانت بعرض ثابت (٣٩٥ / ٣٩٩) جوه بانل ٢٦٠،
            // فبتخرج عن الحدود. بتتشال على البانل فتاخد عرضه الفعلي.
            foreach (Control chartPanel in new Control[] { sabraPanel4, sabraPanel5 })
            {
                if (chartPanel == null)
                    continue;

                foreach (Control child in chartPanel.Controls)
                {
                    if (child is FlowLayoutPanel flow)
                    {
                        flow.Dock = DockStyle.Fill;
                        flow.Margin = new Padding(0);
                        flow.WrapContents = false;
                    }
                }
            }

            _rootLayout = clsScreenRows.Build(this)
                .AddRow(_header.Control, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .Cards(_cardsRow)
                .Grid(body)
                .Apply();
        }

        /// <summary>
        /// جسم اللوحة: رسمين فوق، فواتير أخيرة + تنبيهات في النص،
        /// وأوامر شراء معلّقة تحت بعرض الشاشة.
        /// </summary>
        private TableLayoutPanel BuildBodyGrid()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes,
                ColumnCount = 2,
                RowCount = 3
            };

            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));

            Control[][] cells =
            {
                new Control[] { sabraPanel1, sabraPanel2 },
                new Control[] { sabraPanel3, sabraPanel4 },
                new Control[] { sabraPanel5 }
            };

            for (int row = 0; row < cells.Length; row++)
            {
                for (int column = 0; column < cells[row].Length; column++)
                {
                    Control panel = cells[row][column];

                    if (panel == null)
                        continue;

                    panel.Dock = DockStyle.Fill;
                    panel.Margin = new Padding(6);
                    panel.Padding = new Padding(12, 8, 12, 8);

                    // الرسوم والقوائم جوه البانلات كانت بمقاسات ثابتة
                    // (٧٦٠×٢٥٠ للرسم، ٣٩٥×١٩٠ للقوايم) جوه بانل أصغر،
                    // فبتخرج عن حدوده على ٨٠٠ و١٠٢٤. العنوان بيفضل فوق
                    // والمحتوى بياخد الباقي.
                    StretchContent(panel);

                    clsTableLayoutSafe.Place(grid, panel, column, row);
                }
            }

            // أوامر الشراء المعلّقة بتاخد الصف الأخير كله.
            if (sabraPanel5 != null)
            {
                grid.SetColumnSpan(sabraPanel5, 2);

                try
                {
                    grid.SetCellPosition(
                        sabraPanel5,
                        new TableLayoutPanelCellPosition(0, 2));
                }
                catch
                {
                }
            }

            // الجدول القديم بيتشال من الشجرة (كان لسه بيحجز خلايا فاضية).
            Park(tableLayoutPanel1);

            return grid;
        }

        /// <summary>العنوان فوق بارتفاع ثابت، وأي محتوى تاني بياخد باقي البانل.</summary>
        private static void StretchContent(Control panel)
        {
            if (panel == null || panel.Controls.Count == 0)
                return;

            foreach (Control child in panel.Controls.Cast<Control>().ToList())
            {
                if (child is Label label)
                {
                    label.Dock = DockStyle.Top;
                    label.AutoSize = false;
                    label.Height = 32;
                    label.TextAlign = ContentAlignment.MiddleRight;

                    continue;
                }

                if (child is FlowLayoutPanel flow)
                {
                    flow.WrapContents = false;
                    flow.AutoScroll = true;
                }

                child.AutoSize = false;
                child.Dock = DockStyle.Fill;
                child.Margin = new Padding(0);

                // كانفس Skia جوه الرسم بمقاس ثابت (١٣١٠×٨٦٤) ومش بيتبع أبوه،
                // فبيخرج عن حدود البانل. بنخلي الكانفس ياخد حجم الرسم.
                StretchCanvas(child);
            }
        }

        /// <summary>كانفس الرسم (MotionCanvas / SKControl) بيتظبط على حجم أبوه.</summary>
        private static void StretchCanvas(Control root)
        {
            if (root == null)
                return;

            foreach (Control child in root.Controls)
            {
                string type = child.GetType().Name;

                if (type == "MotionCanvas" || type == "SKControl" || type == "Canvas")
                {
                    child.Dock = DockStyle.Fill;
                    child.Margin = new Padding(0);

                    foreach (Control inner in child.Controls)
                    {
                        inner.Dock = DockStyle.Fill;
                        inner.Margin = new Padding(0);
                    }
                }

                if (child.Controls.Count > 0)
                    StretchCanvas(child);
            }
        }

        private System.Windows.Forms.Timer _refreshTimer;

        /// <summary>حماية من تحميلين متزامنين (الفتحة الأولى + زرار التحديث).</summary>
        private bool _loadingDashboard;

        /// <summary>
        /// تحميل اللوحة بقى غير متزامن: الاستعلامات بتتنفّذ على خيط تاني،
        /// والأزرار بتتعطّل والطبقة بتظهر، فالبرنامج مايتجمّدش وهو بيجيب الأرقام.
        /// </summary>
        private async void LoadDashboardData()
        {
            if (_loadingDashboard)
                return;

            _loadingDashboard = true;

            // أرقام الأرباح والمبيعات للتحليل مش للكاشير: بتظهر بس لصاحب صلاحية التقارير.
            // تنبيهات المخزون تفضل ظاهرة لأي حد، لأن الكاشير محتاج يعرف إن قطعة خلصت.
            bool canSeeProfit = clsAppSession.Has(Permission.Reports);

            clsBusy.Begin(this, "جارٍ تحميل بيانات اللوحة...");

            try
            {
                if (canSeeProfit)
                {
                    await LoadWeeklySalesChartAsync();
                    await LoadSalesDistributionChartAsync();
                }
                else
                {
                    HideProfitChart(sabraPanel1, "أرقام الأرباح متاحة لصاحب صلاحية التقارير.");
                    HideProfitChart(sabraPanel2, "الأصناف الأكثر بيعًا متاحة لصاحب صلاحية التقارير.");
                }

                if (IsDisposed)
                    return;

                await LoadRecentInvoicesAsync();
                await LoadUrgentAlertsAsync();
                await LoadPendingOrdersAsync();
                await LoadPanelsNumbersAsync(canSeeProfit);

                if (IsDisposed)
                    return;

                var culture = new System.Globalization.CultureInfo("ar-EG");

                lblDate.Text = DateTime.Now.ToString("dddd d MMMM yyyy", culture);

                lblLastRefresh.Text = "آخر تحديث " + DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "usDashboard.LoadDashboardData");
            }
            finally
            {
                _loadingDashboard = false;

                if (!IsDisposed)
                    clsBusy.End(this);
            }
        }


        private async System.Threading.Tasks.Task LoadWeeklySalesChartAsync()
        {
            var from = DateTime.Today.AddDays(-6);
            var to = DateTime.Today.AddDays(1);

            var result = await clsBusy.FetchAsync(() => _reportsBusiness.GetDailyProfits(from, to));

            if (IsDisposed || !result.Success || result.Data == null)
                return;

            var culture = new CultureInfo("ar-EG");

            var dailyData = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var date = DateTime.Today.AddDays(-6 + i);

                    var day = result.Data.FirstOrDefault(x =>
                        x.SaleDate.Date == date.Date);

                    return new
                    {
                        Date = date,
                        Sales = day?.TotalRevenue ?? 0
                    };
                })
                .ToList();

            var sales = dailyData
                .Select(x => (double)x.Sales)
                .ToArray();

            var labels = dailyData
                .Select(x =>
                    culture.DateTimeFormat.GetDayName(x.Date.DayOfWeek))
                .ToArray();

            cartesianChart1.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = sales
                }
            };

            cartesianChart1.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels
                }
            };

            cartesianChart1.YAxes = new Axis[]
            {
                new Axis()
            };

            cartesianChart1.LegendPosition = LegendPosition.Bottom;
        }

        private async System.Threading.Tasks.Task LoadSalesDistributionChartAsync()
        {
            var result = await clsBusy.FetchAsync(() => _reportsBusiness.GetTopSellingParts(5));

            if (IsDisposed || !result.Success || result.Data == null || !result.Data.Any())
                return;

            var series = result.Data.Select(part => new PieSeries<double>
            {
                Name = part.PartName,
                Values = new[] {
                        (double)part.TotalQtySold
                    },
                InnerRadius = 60,

            }).ToArray();

            pieChart1.Series = series;
            pieChart1.LegendPosition = LegendPosition.Right;
        }

        private async System.Threading.Tasks.Task LoadUrgentAlertsAsync()
        {
            var result = await clsBusy.FetchAsync(() => _reportsBusiness.GetLowStockSuggestions());

            if (IsDisposed || !result.Success || result.Data == null)
                return;

            PopulateFlowLayoutPanel(flpAlerts, result.Data, alert =>
            {
                var row = new ucAlertRow();

                // رقم القطعة بيتحفظ في الصف كمان، مش الاسم والنص بس.
                row.SetData(alert.PartName, alert.CurrentStock, alert.PartID);

                return row;
            }, 5);
        }


        private async System.Threading.Tasks.Task LoadRecentInvoicesAsync()
        {
            DateTime from = DateTime.Now.AddDays(-3);
            DateTime to = DateTime.Now;

            var invoices = await clsBusy.FetchAsync(() => _salesInvoiceBusiness.GetAll(from, to));

            if (IsDisposed)
                return;

            flpRecentInvoices.SuspendLayout();

            foreach (Control control in flpRecentInvoices.Controls)
            {
                control.Dispose();
            }
            flpRecentInvoices.Controls.Clear();

            if (invoices != null)
            {
                PopulateFlowLayoutPanel(flpRecentInvoices, invoices.Data, inv =>
                {
                    var row = new ucInvoiceRow();
                    row.SetData(inv.InvoiceID, inv.CustomerName, inv.FinalAmount, inv.PaymentStatus);
                    return row;
                }, 10);
            }


            flpRecentInvoices.ResumeLayout();
        }

        private async System.Threading.Tasks.Task LoadPendingOrdersAsync()
        {
            var POStatuses = await clsBusy.FetchAsync(() => _lookUpDAL.GetAllPOStatuses());

            if (IsDisposed || POStatuses == null)
                return;

            var status = POStatuses.FirstOrDefault(s => clsStatusNames.Is(s.StatusName, clsStatusNames.Pending));

            if (status == null)
            {
                // من غير معرّف الحالة، الاستعلام كان بيرجع كل الطلبات كأنها معلّقة.
                // الأفضل نقول إن الحالة مش معرّفة بدل ما نعرض أرقام غلط.
                SabraToast.Warning(this, "حالة «قيد التنفيذ» لأوامر الشراء مش معرّفة في البيانات المرجعية.");

                PopulateFlowLayoutPanel<Sabra.DataLayer.Models.PurchaseOrder>(flpPendingOrders, null, _ => new ucPendingPORow(), 5);

                return;
            }

            var pendingOrders = _purchaseOrderBusiness.GetAll(null, status.StatusID);

            if (pendingOrders != null)
            {

                PopulateFlowLayoutPanel(flpPendingOrders, pendingOrders.Data, po =>
                {
                    var row = new ucPendingPORow();
                    row.SetData(po.POID, po.SupplierName, po.TotalAmount);
                    return row;
                }, 5);
            }
        }

        /// <summary>
        /// بيرسم صفوف القائمة. العناصر القديمة بتتشال وتتعمل Dispose، والعرض بيتحسب
        /// من الجزء المرئي فعليًا (بعد الحشو وشريط التمرير) فمافيش قص ولا سكرول أفقي.
        /// </summary>
        private void PopulateFlowLayoutPanel<T>(
            FlowLayoutPanel panel,
            IEnumerable<T> data,
            Func<T, UserControl> controlCreator,
            int widthMargin,
            int maxRows = 0)
        {
            if (panel == null)
                return;

            panel.SuspendLayout();

            try
            {
                foreach (Control old in panel.Controls.Cast<Control>().ToList())
                {
                    panel.Controls.Remove(old);
                    old.Dispose();
                }

                int rowWidth = Math.Max(
                    panel.ClientSize.Width
                    - panel.Padding.Horizontal
                    - (panel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0)
                    - widthMargin,
                    160);

                var items = maxRows > 0
                    ? (data ?? Enumerable.Empty<T>()).Take(maxRows)
                    : (data ?? Enumerable.Empty<T>());

                foreach (var item in items)
                {
                    UserControl ctrl = controlCreator(item);

                    ctrl.Width = rowWidth;

                    panel.Controls.Add(ctrl);
                }
            }
            finally
            {
                panel.ResumeLayout();
            }
        }

        private async System.Threading.Tasks.Task LoadPanelsNumbersAsync(bool canSeeProfit)
        {
            var Info = await clsBusy.FetchAsync(() => _reportsBusiness.GetDashboardSummary());

            if (IsDisposed)
                return;

            if (Info == null || !Info.Success || Info.Data == null)
            {
                if (canSeeProfit) lblNetProfit.Text = "—";
                lblSales.Text = "—";
                lblLowStockCount.Text = "-";
                lblUnpaidInvoices.Text = "-";
                return;
            }

            lblSales.Text = clsFormat.Money(Info.Data.TodaySales);
            lblLowStockCount.Text = clsFormat.Quantity(Info.Data.LowStockCount);
            lblUnpaidInvoices.Text = clsFormat.Quantity(Info.Data.TodayInvoiceCount);

            // كارت «ربح اليوم» بيتشال بالكامل لحساب الكاشير بدل ما يفضل فاضي أو صفر.
            if (pnlNetProfit != null)
                pnlNetProfit.Visible = canSeeProfit;

            if (canSeeProfit)
                lblNetProfit.Text = clsFormat.Money(Info.Data.TodayNetProfit);

            SyncStatCards();
        }

        /// <summary>
        /// بتحط رسالة مكان الرسم البياني لحساب مش مسموح له يشوف الأرباح،
        /// بدل ما الرسم يبان فاضي أو مكسور.
        /// </summary>
        private void HideProfitChart(Control panel, string message)
        {
            if (panel == null)
                return;

            foreach (Control existing in panel.Controls)
            {
                if (existing is ProfitLockLabel profitLock)
                    return;
            }

            var notice = new ProfitLockLabel
            {
                Name = "lblProfitLocked",
                Text = message,

                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = clsTheme.TextDim,
                BackColor = clsTheme.Surface,
                RightToLeft = RightToLeft.Yes,
                Font = clsTheme.Font(10F, FontStyle.Regular)
            };

            panel.Controls.Add(notice);
            notice.BringToFront();
        }

        private void sbtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
    /// <summary>
    /// ليبل مخصص لرسالة قفل الأرباح، عشان نعرفه من نوعه بدل ما نستخدم
    /// Tag (اللي صفوف الجداول بتستخدمه لبياناتها).
    /// </summary>
    internal sealed class ProfitLockLabel : Label
    {
    }
    }
}