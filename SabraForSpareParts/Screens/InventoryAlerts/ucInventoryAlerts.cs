using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens.InventoryAlerts
{
    public partial class ucInventoryAlerts : SabraUserControl
    {
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;



        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadData();
        }

        private int _alertCount = 0;
        private readonly clsReportsBusiness _Reports = new clsReportsBusiness();
        public event EventHandler CreatePurchaseOrderRequested;

        public ucInventoryAlerts()
        {
            InitializeComponent();

            BuildRootLayout();

            // التحميل بقى بعد أول رسم للشاشة بدل ما يعلّق فتحها.
            Load += (_, _) => LoadData();
        }

        /// <summary>
        /// الهيدر وقائمة التنبيهات كانوا بإحداثيات ثابتة (٣٠، ١٦٠)؛ بقوا صفوف في حاوية واحدة والتنبيهات بتاخد الباقي.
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

            Control[] rows = { sabraPanel1, sabraFlowLayoutPanel1 };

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

        private void sabraFlowLayoutPanel1_SizeChanged(object sender, EventArgs e)
        {
            int width = Math.Max(
                sabraFlowLayoutPanel1.ClientSize.Width
                - sabraFlowLayoutPanel1.Padding.Horizontal
                - (sabraFlowLayoutPanel1.VerticalScroll.Visible
                    ? SystemInformation.VerticalScrollBarWidth
                    : 0)
                - 2,
                200);

            foreach (Control ctrl in sabraFlowLayoutPanel1.Controls)
                ctrl.Width = width - ctrl.Margin.Horizontal;
        }

        private void LoadData()
        {
            _alertCount = 0;

            sabraFlowLayoutPanel1.SuspendLayout();

            foreach (Control control in sabraFlowLayoutPanel1.Controls)
            {
                control.Dispose();
            }
            sabraFlowLayoutPanel1.Controls.Clear();

            var lowStockSuggestion = _Reports.GetLowStockSuggestions();

            if (lowStockSuggestion == null || !lowStockSuggestion.Success)
            {
                // فشل الاستعلام ≠ مفيش تنبيهات: بنقولها صريحة بدل ما تبان كصفر نتايج.
                sabraFlowLayoutPanel1.ResumeLayout();

                lblAlertsCount.Text = "(تعذر التحميل)";

                SabraToast.Warning(this,
                    "تعذر تحميل تنبيهات المخزون: " +
                    (lowStockSuggestion?.Message ?? "خطأ غير معروف"));

                return;
            }

            foreach (var alert in lowStockSuggestion.Data ?? new List<Sabra.DataLayer.Models.LowStockView>())
            {
                var alertType = alert.CurrentStock == 0
                    ? ucInventoryAlertRow.AlertType.OutOfStock
                    : ucInventoryAlertRow.AlertType.LowStock;

                AddAlert(
                    alert.PartID,
                    alert.PartName,
                    alert.CurrentStock,
                    alert.MinLimit,
                    alertType);
            }

            sabraFlowLayoutPanel1.ResumeLayout();

            lblAlertsCount.Text = $"({_alertCount} أصناف)";
        }

        private void AddAlert(
            int partID,
            string partName,
            int currentStock,
            int minimumStock,
            ucInventoryAlertRow.AlertType alertType)
        {
            ucInventoryAlertRow alertRow = new ucInventoryAlertRow();

            alertRow.Margin = new Padding(10);

            // العرض من الجزء المرئي بعد الحشو وشريط التمرير، بحد أدنى معقول.
            int dynamicWidth = Math.Max(
                sabraFlowLayoutPanel1.ClientSize.Width
                - sabraFlowLayoutPanel1.Padding.Horizontal
                - (sabraFlowLayoutPanel1.VerticalScroll.Visible
                    ? SystemInformation.VerticalScrollBarWidth
                    : 0)
                - alertRow.Margin.Horizontal
                - 2,
                200);

            alertRow.Size = new Size(dynamicWidth, 97);

            alertRow.Tag = partID;
            alertRow.PartID = partID;

            alertRow.SetAlert(
                partName,
                currentStock,
                minimumStock,
                alertType);

            alertRow.PurchaseOrderButtonClicked += AlertRow_PurchaseOrderButtonClicked;

            sabraFlowLayoutPanel1.Controls.Add(alertRow);
            _alertCount++;
        }

        private void AlertRow_PurchaseOrderButtonClicked(object sender, EventArgs e)
        {
            // بنمرر رقم القطعة اللي اتضغط عليها، بدل حدث فاضي من غير هوية.
            int partID = sender is Control control && control.Tag is int id ? id : 0;

            LastRequestedPartID = partID;

            CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>رقم القطعة المطلوب فتح أمر شراء لها (0 = من غير تحديد).</summary>
        public int LastRequestedPartID { get; private set; }

        #region Print & Export Logic

        /// <summary>
        /// إنشاء DataGridView مؤقت في الذاكرة لتمريره لنظام الطباعة والتصدير
        /// </summary>
        private DataGridView BuildAlertsDataGridView()
        {
            var dgv = new DataGridView();

            // تعريف أعمدة الجدول
            dgv.Columns.Add("PartName", "اسم القطعة");
            dgv.Columns.Add("CurrentStock", "الرصيد الحالي");
            dgv.Columns.Add("MinLimit", "الحد الأدنى");
            dgv.Columns.Add("Status", "حالة المخزون");

            // جلب البيانات من طبقة الأعمال
            var lowStockSuggestion = _Reports.GetLowStockSuggestions();

            if (lowStockSuggestion?.Data != null)
            {
                foreach (var alert in lowStockSuggestion.Data)
                {
                    string status = alert.CurrentStock == 0 ? "نفذت الكمية" : "مخزون منخفض";
                    dgv.Rows.Add(alert.PartName, alert.CurrentStock, alert.MinLimit, status);
                }
            }

            return dgv;
        }

        private void sbtnPrint_Click(object sender, EventArgs e)
        {
            using (var dgv = BuildAlertsDataGridView())
            {
                var options = new PrintDocumentOptions
                {
                    ReportTitle = "تقرير تنبيهات المخزون والنواقص",
                    Notes = "تم استخراج هذا التقرير بناءً على الحد الأدنى للمخزون المعتمد.",
                    ShowDate = true,
                    ShowPageNumbers = true
                };

                options.Tables.Add(new PrintableTable(dgv, "قائمة القطعة المطلوبة"));

                clsGlobalClass.PrintReport(options);
            }
        }

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            using (var dgv = BuildAlertsDataGridView())
            {
                var tables = new List<PrintableTable>
                {
                    new PrintableTable(dgv, "تنبيهات المخزون")
                };

                clsGlobalClass.ExportToExcel(tables, "Inventory_Alerts", "تقرير تنبيهات المخزون والأصناف المطلوبة");
            }
        }

        #endregion
    }
}