using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;

using SkiaSharp;

namespace SabraForSpareParts.Screens
{
    public partial class ucFinancialReports : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadReportData();
        }

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        private bool _isLoading;

        // التقرير مكتمل بس لو كل أجزاؤه اتحملت بنجاح.
        private bool _reportComplete;
        private readonly clsReportsBusiness _reportsBusiness = new();

        public ucFinancialReports()
        {
            InitializeComponent();

            BuildBodyLayout();




            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lblMonthAndYear);

            // لا نحمل البيانات داخل Constructor
            // حتى لا يسبب مشاكل مع WinForms Designer
        }

        /// <summary>
        /// نفس حالة التدفق النقدي: جدول بمقاس ثابت ونسب صفوف محسوبة من الارتفاع الثابت.
        /// </summary>

        /// <summary>
        /// التقارير المالية: هيدر + كروت + رسمين في سطر + الأصناف الأكثر بيعًا.
        /// </summary>
        private void BuildBodyLayout()
        {
            if (_rootLayout != null)
                return;

            Control header = clsScreenShell.HeaderFromScreen(this);

            Control cards = clsScreenShell.BuildCards(this);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes,
                ColumnCount = 2,
                RowCount = 2
            };

            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));

            string salesTitle = sabraLabel4 != null ? sabraLabel4.Text : "المبيعات";
            string bestTitle = sabraLabel5 != null ? sabraLabel5.Text : "الأكثر بيعًا";

            Control salesCard = clsScreenShell.Card(salesTitle, cartesianChart1);
            Control pieCard = clsScreenShell.Card("توزيع", pieChart1);
            Control bestCard = clsScreenShell.Card(bestTitle, sabraFlowLayoutPanelBestSellingItems);

            clsTableLayoutSafe.Place(body, salesCard, 0, 0);
            clsTableLayoutSafe.Place(body, pieCard, 1, 0);
            clsTableLayoutSafe.Place(body, bestCard, 0, 1, 2, 1);

            if (tableLayoutPanel1 != null)
                tableLayoutPanel1.Parent?.Controls.Remove(tableLayoutPanel1);

            Control filters = clsScreenShell.BuildFilters(this, header, body, cards);

            clsScreenRows rows = clsScreenRows.Build(this)
                .AddRow(header, 0, clsScreenHeader.Height, clsScreenHeader.Height);

            if (cards != null)
                rows = rows.Cards(cards);

            if (filters != null)
                rows = rows.Filters(filters);

            _rootLayout = rows.Grid(body).Apply();

            // أي كنترول قديم لسه على الشاشة بيتشال من العرض.
            clsScreenShell.ParkAll(this, _rootLayout);
        }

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
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsScreenHeader.Height + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { clsFormShell.HeaderControl(this, sabraPanel1), tableLayoutPanel1 };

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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
                return;

            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                InitializeReport();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void InitializeReport()
        {
            if (sabraFlowLayoutPanelBestSellingItems != null)
                sabraFlowLayoutPanelBestSellingItems.SizeChanged += BestSellingPanel_SizeChanged;

            cmbPeriod.SelectedIndexChanged -= cmbPeriod_SelectedIndexChanged;

            if (cmbPeriod.Items.Count == 0)
            {
                cmbPeriod.Items.Add("هذا الشهر");
                cmbPeriod.Items.Add("الشهر الماضي");
                cmbPeriod.Items.Add("هذا العام");
            }

            if (cmbPeriod.SelectedIndex < 0)
                cmbPeriod.SelectedIndex = 0;

            cmbPeriod.SelectedIndexChanged += cmbPeriod_SelectedIndexChanged;

            LoadReportData();
        }

        #endregion

        #region Main Report

        private void LoadReportData()
        {
            if (DesignMode)
                return;

            DateTime today = DateTime.Today;
            DateTime periodStart = cmbPeriod.SelectedIndex switch
            {
                1 => new DateTime(today.Year, today.Month, 1).AddMonths(-1),
                2 => new DateTime(today.Year, 1, 1),
                _ => new DateTime(today.Year, today.Month, 1)
            };
            DateTime periodEnd = cmbPeriod.SelectedIndex switch
            {
                1 => new DateTime(today.Year, today.Month, 1).AddDays(-1),
                2 => new DateTime(today.Year, 12, 31),
                _ => today
            };

            // كل أجزاء التقرير لازم تشتغل على نفس الفترة. لو جزء فشل، التقرير كله
            // بيتعلّم إنه مش موثوق: الكروت والرسوم بتتفضّى، والطباعة والتصدير بيتقفلوا،
            // عشان ما يتطبعش جزء من فترة قديمة كأنه جديد.
            var failedSections = new List<string>();

            var monthlyResult = _reportsBusiness.GetMonthlyProfits(periodStart.Year);

            if (monthlyResult == null || !monthlyResult.Success)
            {
                failedSections.Add("أرباح الشهور: " + (monthlyResult?.Message ?? "تعذر التحميل"));
            }

            var monthlyData = monthlyResult != null && monthlyResult.Success
                ? monthlyResult.Data ?? new List<MonthlyProfitView>()
                : new List<MonthlyProfitView>();

            var selectedMonths = cmbPeriod.SelectedIndex == 2
                ? monthlyData
                : monthlyData.Where(item => IsMonth(item.MonthYear, periodStart)).ToList();

            decimal totalSales = selectedMonths.Sum(item => item.TotalRevenue);
            decimal grossProfit = selectedMonths.Sum(item => item.GrossProfit);
            decimal expenses = selectedMonths.Sum(item => item.TotalExpenses + item.TotalPayroll);
            decimal netProfit = selectedMonths.Sum(item => item.NetProfitAfterExpenses);

            lblMonthAndYear.Text = cmbPeriod.SelectedIndex switch
            {
                1 => periodStart.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("ar-EG")),
                2 => periodStart.Year.ToString(),
                _ => today.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("ar-EG"))
            };

            if (failedSections.Count == 0)
            {
                lblTotalSales.Text = totalSales.ToString("N0", CultureInfo.InvariantCulture) + " ج";
                lblGrossProfit.Text = grossProfit.ToString("N0", CultureInfo.InvariantCulture) + " ج";
                lblTotalExpenses.Text = expenses.ToString("N0", CultureInfo.InvariantCulture) + " ج";
                lblNetProfit.Text = netProfit.ToString("N0", CultureInfo.InvariantCulture) + " ج";
            }
            else
            {
                lblTotalSales.Text = "غير متاح";
                lblGrossProfit.Text = "غير متاح";
                lblTotalExpenses.Text = "غير متاح";
                lblNetProfit.Text = "غير متاح";
            }

            var dailyResult = _reportsBusiness.GetDailyProfits(periodStart, periodEnd);

            if (dailyResult != null && dailyResult.Success)
            {
                var daily = dailyResult.Data ?? new List<DailyProfitView>();
                LoadColumnChart(
                    daily.Select(item => item.SaleDate.ToString("dd/MM")).ToArray(),
                    daily.Select(item => (double)item.TotalRevenue).ToArray());
            }
            else
            {
                // رسم فاضي بدل رسم فترة تانية لسه معروض من تحميل سابق.
                LoadColumnChart(Array.Empty<string>(), Array.Empty<double>());

                failedSections.Add("المبيعات اليومية: " + (dailyResult?.Message ?? "تعذر التحميل"));
            }

            if (failedSections.Count == 0)
                LoadDistribution(expenses, netProfit);
            else
                LoadDistribution(0, 0);

            var topPartsResult = _reportsBusiness.GetTopSellingParts(5, periodStart, periodEnd);

            if (topPartsResult != null && topPartsResult.Success)
            {
                LoadBestSellingItems((topPartsResult.Data ?? new List<TopSellingPartView>())
                    .Select(item => new BestSellingItem(item.PartName, item.TotalQtySold))
                    .ToList());
            }
            else
            {
                LoadBestSellingItems(new List<BestSellingItem>());

                failedSections.Add("الأكثر مبيعًا: " + (topPartsResult?.Message ?? "تعذر التحميل"));
            }

            _reportComplete = failedSections.Count == 0;

            SetReportActionsEnabled(_reportComplete);

            if (!_reportComplete)
            {
                MessageBox.Show(
                    "جزء من التقرير مش قادر يتحمل، فالأرقام المعروضة ناقصة ومش هينفع تطبع أو تصدّر.\n\n"
                    + string.Join("\n", failedSections),
                    "تقرير غير مكتمل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SetReportActionsEnabled(bool enabled)
        {
            if (sbtnPrint != null)
                sbtnPrint.Enabled = enabled;

            if (sbtnExportAsExcel != null)
                sbtnExportAsExcel.Enabled = enabled;
        }

        private static bool IsMonth(string monthYear, DateTime month)
        {
            if (string.IsNullOrWhiteSpace(monthYear))
                return false;

            if (monthYear.Contains(month.ToString("yyyy-MM"), StringComparison.OrdinalIgnoreCase))
                return true;

            return DateTime.TryParse(monthYear, CultureInfo.InvariantCulture,
                       DateTimeStyles.None, out DateTime parsed) &&
                   parsed.Year == month.Year && parsed.Month == month.Month;
        }

        private void LoadDistribution(decimal expenses, decimal netProfit)
        {
            pieChart1.Series = new ISeries[]
            {
                new PieSeries<double> { Name = "المصروفات", Values = new[] { (double)Math.Max(0, expenses) }, InnerRadius = 60 },
                new PieSeries<double> { Name = "صافي الربح", Values = new[] { (double)Math.Max(0, netProfit) }, InnerRadius = 60 }
            };
            pieChart1.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
        }

        #endregion

        #region Weekly Sales Chart
        private void LoadColumnChart(
            string[] labels,
            double[] values)
        {
            cartesianChart1.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "المبيعات",
                    Values = values,

                    Stroke = null,

                    DataLabelsSize = 0
                }
            };

            cartesianChart1.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels,

                    LabelsRotation = 0,

                    TextSize = 13,

                    SeparatorsPaint =
                        new SolidColorPaint(
                            new SKColor(220, 225, 232)
                        )
                }
            };

            cartesianChart1.YAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value =>
                        $"{value:N0} ج",

                    TextSize = 12,

                    SeparatorsPaint =
                        new SolidColorPaint(
                            new SKColor(220, 225, 232)
                        )
                }
            };

            cartesianChart1.LegendPosition =
                LiveChartsCore.Measure.LegendPosition.Bottom;
        }

        #endregion

        #region Year Sales Chart
        #endregion

        #region Sales Distribution
        #endregion

        #region Best Selling Items

        private class BestSellingItem
        {
            public string Name { get; set; }

            public int Units { get; set; }

            public BestSellingItem(
                string name,
                int units)
            {
                Name = name;
                Units = units;
            }
        }

        /// <summary>
        /// عرض صف الأكثر مبيعًا = عرض الجزء المرئي ناقص شريط التمرير والحشو،
        /// عشان الصف ما يتقصش في العرض الصغير ولا يظهر سكرول أفقي.
        /// </summary>
        private int GetBestSellingRowWidth()
        {
            var panel = sabraFlowLayoutPanelBestSellingItems;

            int width = panel.ClientSize.Width
                        - panel.Padding.Horizontal
                        - (panel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0)
                        - 2;

            return Math.Max(width, 200);
        }

        private void LoadBestSellingItems(
            List<BestSellingItem> items)
        {
            sabraFlowLayoutPanelBestSellingItems.SuspendLayout();

            try
            {
                // الصفوف القديمة بتتشال وتتعمل Dispose — Clear لوحدها كانت بتسيبها معلّقة.
                foreach (Control old in sabraFlowLayoutPanelBestSellingItems.Controls.Cast<Control>().ToList())
                {
                    sabraFlowLayoutPanelBestSellingItems.Controls.Remove(old);
                    old.Dispose();
                }

                foreach (var item in items)
                {
                    var row =
                        new ucItemsRow();

                    row.ItemName = item.Name;
                    row.SoldUnits = item.Units;

                    row.Width = GetBestSellingRowWidth();

                    row.Dock = DockStyle.Top;

                    row.Margin = new Padding(0);

                    row.RowClicked +=
                        BestSellingItem_RowClicked;

                    sabraFlowLayoutPanelBestSellingItems.Controls.Add(row);
                }
            }
            finally
            {
                sabraFlowLayoutPanelBestSellingItems.ResumeLayout();
            }
        }

        private void BestSellingPanel_SizeChanged(object sender, EventArgs e)
        {
            if (sabraFlowLayoutPanelBestSellingItems == null)
                return;

            int width = GetBestSellingRowWidth();

            foreach (Control row in sabraFlowLayoutPanelBestSellingItems.Controls)
                row.Width = width;
        }

        private void BestSellingItem_RowClicked(
            object sender,
            EventArgs e)
        {
            if (sender is not ucItemsRow row)
                return;

            MessageBox.Show($"الصنف: {row.ItemName}\n" +
                $"عدد الوحدات المباعة: {row.SoldUnits:N0} وحدة", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Period

        private void cmbPeriod_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoading)
                return;

            LoadReportData();
        }

        #endregion

        #region Print

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            if (!_reportComplete)
            {
                MessageBox.Show("التقرير ناقص، فمش هينفع يطبع.", "تقرير غير مكتمل",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using DataGridView dgv =
                    CreateReportDataGridView();

                clsGlobalClass.PrintDataGridView(
                    dgv,
                    $"Financial Reports - {lblMonthAndYear.Text}"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء الطباعة:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Export Excel

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            if (!_reportComplete)
            {
                MessageBox.Show("التقرير ناقص، فمش هينفع يتصدّر.", "تقرير غير مكتمل",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using DataGridView dgv =
                    CreateReportDataGridView();

                clsGlobalClass.ExportDataGridViewToExcel(
                    dgv,
                    "",
                    $"Financial Reports - {lblMonthAndYear.Text}"
                );

                SabraToast.Success(this, "تم تصدير التقرير إلى Excel بنجاح.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء التصدير:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Report DataGridView

        private DataGridView CreateReportDataGridView()
        {
            DataGridView dgv = new DataGridView();

            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;

            dgv.Columns.Add(
                "Item",
                "البيان"
            );

            dgv.Columns.Add(
                "Value",
                "القيمة"
            );

            dgv.Rows.Add(
                "إجمالي المبيعات",
                lblTotalSales.Text
            );

            dgv.Rows.Add(
                "إجمالي الأرباح",
                lblGrossProfit.Text
            );

            dgv.Rows.Add(
                "إجمالي المصروفات",
                lblTotalExpenses.Text
            );

            dgv.Rows.Add(
                "صافي الربح",
                lblNetProfit.Text
            );

            dgv.Rows.Add(
                "الفترة",
                lblMonthAndYear.Text
            );

            return dgv;
        }

        #endregion

        #region Existing Events

        private void pieChart1_Load(
            object sender,
            EventArgs e)
        {
            // البيانات يتم تحميلها من InitializeReport
        }

        private void cartesianChart1_Load(
            object sender,
            EventArgs e)
        {
            // البيانات يتم تحميلها من InitializeReport
        }

        #endregion
    }
}