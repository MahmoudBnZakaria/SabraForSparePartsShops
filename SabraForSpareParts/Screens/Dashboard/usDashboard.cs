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



        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            // التحميل متزامن على خيط الواجهة، فبنعرض مؤشر انتظار بدل ما البرنامج يبان معلّق.
            clsBusy.Begin(this, "جارٍ تحميل بيانات اللوحة...");

            try
            {
                LoadDashboardData();

            // «آخر تحديث» كان بيتحط مرة واحدة وبيفضل ثابت — بقى بيتحدث كل دقيقة.
            _refreshTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
            _refreshTimer.Tick += (_, _) =>
            {
                if (lblLastRefresh != null)
                    lblLastRefresh.Text = "آخر تحديث " + DateTime.Now.ToString("HH:mm");
            };
            _refreshTimer.Start();
            }
            finally
            {
                clsBusy.End(this);
            }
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
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, spnlTopPanel.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { spnlTopPanel, tableLayoutPanel1 };

            for (int i = 0; i < rows.Length; i++)
            {
                Control child = rows[i];

                if (child == null)
                    continue;

                Controls.Remove(child);

                child.Dock = DockStyle.Fill;
                child.Anchor = AnchorStyles.None;
                child.Margin = clsMetrics.Row;

                _rootLayout.Controls.Add(child, 0, i);
            }
        }

        private System.Windows.Forms.Timer _refreshTimer;

        private void LoadDashboardData()
        {
            // أرقام الأرباح والمبيعات للتحليل مش للكاشير: بتظهر بس لصاحب صلاحية التقارير.
            // تنبيهات المخزون تفضل ظاهرة لأي حد، لأن الكاشير محتاج يعرف إن قطعة خلصت.
            bool canSeeProfit = clsAppSession.Has(Permission.Reports);

            if (canSeeProfit)
            {
                LoadWeeklySalesChart();
                LoadSalesDistributionChart();
            }
            else
            {
                HideProfitChart(sabraPanel1, "أرقام الأرباح متاحة لصاحب صلاحية التقارير.");
                HideProfitChart(sabraPanel2, "الأصناف الأكثر بيعًا متاحة لصاحب صلاحية التقارير.");
            }

            LoadRecentInvoices();
            LoadUrgentAlerts();
            LoadPendingOrders();
            LoadPanelsNumbers(canSeeProfit);

            var culture = new System.Globalization.CultureInfo("ar-EG");

            lblDate.Text = DateTime.Now.ToString("dddd d MMMM yyyy", culture);

            lblLastRefresh.Text = "آخر تحديث " + DateTime.Now.ToString("HH:mm");
        }


        private void LoadWeeklySalesChart()
        {
            var from = DateTime.Today.AddDays(-6);
            var to = DateTime.Today.AddDays(1);

            var result = _reportsBusiness.GetDailyProfits(from, to);

            if (!result.Success || result.Data == null)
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

        private void LoadSalesDistributionChart()
        {
            var result = _reportsBusiness.GetTopSellingParts(5);
            if (!result.Success || result.Data == null || !result.Data.Any())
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

        private void LoadUrgentAlerts()
        {
            var result = _reportsBusiness.GetLowStockSuggestions();
            if (!result.Success || result.Data == null)
                return;

            PopulateFlowLayoutPanel(flpAlerts, result.Data, alert =>
            {
                var row = new ucAlertRow();

                // رقم القطعة بيتحفظ في الصف كمان، مش الاسم والنص بس.
                row.SetData(alert.PartName, alert.CurrentStock, alert.PartID);

                return row;
            }, 5);
        }


        private void LoadRecentInvoices()
        {
            flpRecentInvoices.SuspendLayout();

            foreach (Control control in flpRecentInvoices.Controls)
            {
                control.Dispose();
            }
            flpRecentInvoices.Controls.Clear();

            var invoices = _salesInvoiceBusiness.GetAll(DateTime.Now.AddDays(-3), DateTime.Now);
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

        private void LoadPendingOrders()
        {
            var POStatuses = _lookUpDAL.GetAllPOStatuses();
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

        private void LoadPanelsNumbers(bool canSeeProfit)
        {
            var Info = _reportsBusiness.GetDashboardSummary();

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