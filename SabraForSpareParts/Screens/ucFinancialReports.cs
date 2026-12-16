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
        private readonly clsReportsBusiness _reportsBusiness = new();

        public ucFinancialReports()
        {
            InitializeComponent();

            BuildRootLayout();




            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lblMonthAndYear);

            // لا نحمل البيانات داخل Constructor
            // حتى لا يسبب مشاكل مع WinForms Designer
        }

        /// <summary>
        /// نفس حالة التدفق النقدي: جدول بمقاس ثابت ونسب صفوف محسوبة من الارتفاع الثابت.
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
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { sabraPanel1, tableLayoutPanel1 };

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

            var monthlyResult = _reportsBusiness.GetMonthlyProfits(periodStart.Year);
            if (!monthlyResult.Success)
            {
                MessageBox.Show(monthlyResult.Message, "تعذر تحميل التقرير",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var monthlyData = monthlyResult.Data ?? new List<MonthlyProfitView>();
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
            lblTotalSales.Text = totalSales.ToString("N0", CultureInfo.InvariantCulture) + " ج";
            lblGrossProfit.Text = grossProfit.ToString("N0", CultureInfo.InvariantCulture) + " ج";
            lblTotalExpenses.Text = expenses.ToString("N0", CultureInfo.InvariantCulture) + " ج";
            lblNetProfit.Text = netProfit.ToString("N0", CultureInfo.InvariantCulture) + " ج";

            var dailyResult = _reportsBusiness.GetDailyProfits(periodStart, periodEnd);
            if (dailyResult.Success)
            {
                var daily = dailyResult.Data ?? new List<DailyProfitView>();
                LoadColumnChart(
                    daily.Select(item => item.SaleDate.ToString("dd/MM")).ToArray(),
                    daily.Select(item => (double)item.TotalRevenue).ToArray());
            }

            LoadDistribution(expenses, netProfit);

            var topPartsResult = _reportsBusiness.GetTopSellingParts(5);
            if (topPartsResult.Success)
            {
                LoadBestSellingItems((topPartsResult.Data ?? new List<TopSellingPartView>())
                    .Select(item => new BestSellingItem(item.PartName, item.TotalQtySold))
                    .ToList());
            }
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

        private void LoadBestSellingItems(
            List<BestSellingItem> items)
        {
            sabraFlowLayoutPanelBestSellingItems.SuspendLayout();

            try
            {
                sabraFlowLayoutPanelBestSellingItems.Controls.Clear();

                foreach (var item in items)
                {
                    var row =
                        new ucItemsRow();

                    row.ItemName = item.Name;
                    row.SoldUnits = item.Units;

                    row.Width =
                        sabraFlowLayoutPanelBestSellingItems.ClientSize.Width - 5;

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