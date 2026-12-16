namespace SabraForSpareParts.Screens
{
    partial class ucSupplierStatement
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            sabraPanel1 = new SabraPanel();
            sbtnSearch = new SabraButton();
            stbxSearchForCustomer = new SabraTextBox();
            sbtnPurchaseOrder = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            slblTitleOfTopPanel = new SabraLabel();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            lblSupplierName = new SabraLabel();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlUnpaidInvoices = new SabraPanel();
            lblUnpaidInvoicesDisc = new SabraLabel();
            lblTotalPurchases = new SabraLabel();
            sabraPanel2 = new SabraPanel();
            sabraLabel1 = new SabraLabel();
            lblNumberOfOrdars = new SabraLabel();
            pnlLowStock = new SabraPanel();
            lblLowStockPartsDisc = new SabraLabel();
            lblTotalPaid = new SabraLabel();
            pnlNetProfit = new SabraPanel();
            sabraLabel2 = new SabraLabel();
            lblDebitBalance = new SabraLabel();
            dgvSupplierStatement = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            pnlUnpaidInvoices.SuspendLayout();
            sabraPanel2.SuspendLayout();
            pnlLowStock.SuspendLayout();
            pnlNetProfit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSupplierStatement).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnSearch);
            sabraPanel1.Controls.Add(stbxSearchForCustomer);
            sabraPanel1.Controls.Add(sbtnPurchaseOrder);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(lblSupplierName);
            sabraPanel1.Dock = DockStyle.Top;
            sabraPanel1.EnableHover = true;
            sabraPanel1.ForeColor = clsTheme.TextStrong;
            sabraPanel1.GradientAngle = 90F;
            sabraPanel1.GradientBottomColor = clsTheme.Surface;
            sabraPanel1.GradientTopColor = clsTheme.Surface;
            sabraPanel1.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel1.HoverBorderColor = clsTheme.Primary;
            sabraPanel1.HoverBorderSize = 2;
            sabraPanel1.Location = new Point(10, 10);
            sabraPanel1.Name = "sabraPanel1";
            sabraPanel1.Size = new Size(1502, 111);
            sabraPanel1.TabIndex = 4;
            // 
            // sbtnSearch
            // 
            sbtnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sbtnSearch.BackColor = clsTheme.AccentRoyal;
            sbtnSearch.BorderColor = clsTheme.AccentDodger;
            sbtnSearch.BorderRadius = 10;
            sbtnSearch.BorderSize = 0;
            sbtnSearch.FlatAppearance.BorderSize = 0;
            sbtnSearch.FlatStyle = FlatStyle.Flat;
            sbtnSearch.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnSearch.ForeColor = clsTheme.Surface;
            sbtnSearch.HoverColor = clsTheme.AccentSoft;
            sbtnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            sbtnSearch.IconColor = clsTheme.SurfaceCream;
            sbtnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnSearch.IconSize = 30;
            sbtnSearch.ImageAlign = ContentAlignment.MiddleRight;
            sbtnSearch.Location = new Point(564, 24);
            sbtnSearch.Name = "sbtnSearch";
            sbtnSearch.NormalColor = clsTheme.AccentRoyal;
            sbtnSearch.Padding = new Padding(10, 0, 10, 0);
            sbtnSearch.Size = new Size(65, 61);
            sbtnSearch.TabIndex = 22;
            sbtnSearch.TextAlign = ContentAlignment.MiddleLeft;
            sbtnSearch.UseVisualStyleBackColor = false;
            // 
            // stbxSearchForCustomer
            // 
            stbxSearchForCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stbxSearchForCustomer.AutoSize = true;
            stbxSearchForCustomer.BackColor = clsTheme.Surface;
            stbxSearchForCustomer.Font = clsTheme.Font(15F);
            stbxSearchForCustomer.ForeColor = clsTheme.TextBody;
            stbxSearchForCustomer.Location = new Point(635, 23);
            stbxSearchForCustomer.Name = "stbxSearchForCustomer";
            stbxSearchForCustomer.Padding = new Padding(10, 7, 25, 7);
            stbxSearchForCustomer.PlaceholderText = "بحث عن مورد ";
            stbxSearchForCustomer.Required = true;
            stbxSearchForCustomer.RightToLeft = RightToLeft.Yes;
            stbxSearchForCustomer.SelectedText = "";
            stbxSearchForCustomer.SelectionLength = 0;
            stbxSearchForCustomer.SelectionStart = 0;
            stbxSearchForCustomer.Size = new Size(444, 62);
            stbxSearchForCustomer.TabIndex = 21;
            stbxSearchForCustomer.Texts = "بحث عن مورد ...";
            // 
            // sbtnPurchaseOrder
            // 
            sbtnPurchaseOrder.BackColor = clsTheme.AccentRoyal;
            sbtnPurchaseOrder.BorderColor = clsTheme.AccentDodger;
            sbtnPurchaseOrder.BorderRadius = 20;
            sbtnPurchaseOrder.BorderSize = 0;
            sbtnPurchaseOrder.FlatAppearance.BorderSize = 0;
            sbtnPurchaseOrder.FlatStyle = FlatStyle.Flat;
            sbtnPurchaseOrder.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnPurchaseOrder.ForeColor = clsTheme.Surface;
            sbtnPurchaseOrder.HoverColor = clsTheme.AccentSoft;
            sbtnPurchaseOrder.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnPurchaseOrder.IconColor = clsTheme.Surface;
            sbtnPurchaseOrder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnPurchaseOrder.IconSize = 30;
            sbtnPurchaseOrder.ImageAlign = ContentAlignment.MiddleRight;
            sbtnPurchaseOrder.Location = new Point(32, 20);
            sbtnPurchaseOrder.Name = "sbtnPurchaseOrder";
            sbtnPurchaseOrder.NormalColor = clsTheme.AccentRoyal;
            sbtnPurchaseOrder.Size = new Size(166, 62);
            sbtnPurchaseOrder.TabIndex = 19;
            sbtnPurchaseOrder.Text = "طلب شراء جديد";
            sbtnPurchaseOrder.TextAlign = ContentAlignment.MiddleLeft;
            sbtnPurchaseOrder.UseVisualStyleBackColor = false;
            sbtnPurchaseOrder.Click += sbtnPurchaseOrder_Click;
            // 
            // sbtnPrint
            // 
            sbtnPrint.BackColor = clsTheme.TextDim;
            sbtnPrint.BorderColor = clsTheme.AccentDodger;
            sbtnPrint.BorderRadius = 20;
            sbtnPrint.BorderSize = 0;
            sbtnPrint.FlatAppearance.BorderSize = 0;
            sbtnPrint.FlatStyle = FlatStyle.Flat;
            sbtnPrint.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnPrint.ForeColor = clsTheme.Surface;
            sbtnPrint.HoverColor = clsTheme.AccentSoft;
            sbtnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            sbtnPrint.IconColor = clsTheme.SurfaceCream;
            sbtnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnPrint.IconSize = 30;
            sbtnPrint.ImageAlign = ContentAlignment.MiddleRight;
            sbtnPrint.Location = new Point(389, 35);
            sbtnPrint.Name = "sbtnPrint";
            sbtnPrint.NormalColor = clsTheme.TextDim;
            sbtnPrint.Padding = new Padding(10, 0, 10, 0);
            sbtnPrint.Size = new Size(127, 41);
            sbtnPrint.TabIndex = 18;
            sbtnPrint.Text = "طباعة";
            sbtnPrint.TextAlign = ContentAlignment.MiddleLeft;
            sbtnPrint.UseVisualStyleBackColor = false;
            sbtnPrint.Click += sbtnPrint_Click;
            // 
            // sbtnExportAsExcel
            // 
            sbtnExportAsExcel.BackColor = clsTheme.Success;
            sbtnExportAsExcel.BorderColor = clsTheme.AccentDodger;
            sbtnExportAsExcel.BorderRadius = 20;
            sbtnExportAsExcel.BorderSize = 0;
            sbtnExportAsExcel.FlatAppearance.BorderSize = 0;
            sbtnExportAsExcel.FlatStyle = FlatStyle.Flat;
            sbtnExportAsExcel.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnExportAsExcel.ForeColor = clsTheme.Surface;
            sbtnExportAsExcel.HoverColor = clsTheme.AccentSoft;
            sbtnExportAsExcel.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            sbtnExportAsExcel.IconColor = clsTheme.SurfaceCream;
            sbtnExportAsExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnExportAsExcel.IconSize = 30;
            sbtnExportAsExcel.ImageAlign = ContentAlignment.MiddleRight;
            sbtnExportAsExcel.Location = new Point(218, 35);
            sbtnExportAsExcel.Name = "sbtnExportAsExcel";
            sbtnExportAsExcel.NormalColor = clsTheme.Success;
            sbtnExportAsExcel.Padding = new Padding(10, 0, 10, 0);
            sbtnExportAsExcel.Size = new Size(157, 41);
            sbtnExportAsExcel.TabIndex = 17;
            sbtnExportAsExcel.Text = "تصدير Excel";
            sbtnExportAsExcel.TextAlign = ContentAlignment.MiddleLeft;
            sbtnExportAsExcel.UseVisualStyleBackColor = false;
            sbtnExportAsExcel.Click += sbtnExportAsExcel_Click;
            // 
            // slblTitleOfTopPanel
            // 
            slblTitleOfTopPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblTitleOfTopPanel.AutoSize = true;
            slblTitleOfTopPanel.BackColor = Color.Transparent;
            slblTitleOfTopPanel.Font = clsTheme.Font(18F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextBodySoft;
            slblTitleOfTopPanel.Location = new Point(1139, 13);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(262, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "كشف حساب مورد";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icnDecreasedParts
            // 
            icnDecreasedParts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.FileCircleCheck;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1407, 20);
            icnDecreasedParts.Name = "icnDecreasedParts";
            icnDecreasedParts.Size = new Size(72, 65);
            icnDecreasedParts.SizeMode = PictureBoxSizeMode.Zoom;
            icnDecreasedParts.TabIndex = 14;
            icnDecreasedParts.TabStop = false;
            // 
            // lblSupplierName
            // 
            lblSupplierName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSupplierName.BackColor = Color.Transparent;
            lblSupplierName.Font = clsTheme.Font(12F);
            lblSupplierName.ForeColor = SystemColors.WindowFrame;
            lblSupplierName.Location = new Point(1168, 58);
            lblSupplierName.Name = "lblSupplierName";
            lblSupplierName.RightToLeft = RightToLeft.Yes;
            lblSupplierName.Size = new Size(233, 37);
            lblSupplierName.TabIndex = 16;
            lblSupplierName.Text = "ورشة النيل";
            lblSupplierName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(pnlUnpaidInvoices, 0, 0);
            tableLayoutPanel1.Controls.Add(sabraPanel2, 3, 0);
            tableLayoutPanel1.Controls.Add(pnlLowStock, 1, 0);
            tableLayoutPanel1.Controls.Add(pnlNetProfit, 2, 0);
            tableLayoutPanel1.Location = new Point(10, 159);
            tableLayoutPanel1.Margin = new Padding(30);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(20, 0, 0, 0);
            tableLayoutPanel1.RowCount = 1;
            // صف الكروت بارتفاع ثابت يكفي الأيقونة والرقم والوصف،
            // مش نسبة من المساحة (كان بينضغط لما النافذة تقصر).
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            tableLayoutPanel1.Size = new Size(1479, 96);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // pnlUnpaidInvoices
            // 
            pnlUnpaidInvoices.BackColor = clsTheme.Surface;
            pnlUnpaidInvoices.BorderColor = clsTheme.BorderGray;
            pnlUnpaidInvoices.BorderRadius = 15;
            pnlUnpaidInvoices.BorderSize = 1;
            pnlUnpaidInvoices.Controls.Add(lblUnpaidInvoicesDisc);
            pnlUnpaidInvoices.Controls.Add(lblTotalPurchases);
            pnlUnpaidInvoices.EnableHover = true;
            pnlUnpaidInvoices.ForeColor = clsTheme.TextStrong;
            pnlUnpaidInvoices.GradientAngle = 90F;
            pnlUnpaidInvoices.GradientBottomColor = clsTheme.Surface;
            pnlUnpaidInvoices.GradientTopColor = clsTheme.Surface;
            pnlUnpaidInvoices.HoverBackColor = clsTheme.SurfaceTint;
            pnlUnpaidInvoices.HoverBorderColor = clsTheme.Primary;
            pnlUnpaidInvoices.HoverBorderSize = 2;
            pnlUnpaidInvoices.Location = new Point(1151, 16);
            pnlUnpaidInvoices.Margin = new Padding(16);
            pnlUnpaidInvoices.Name = "pnlUnpaidInvoices";
            pnlUnpaidInvoices.Size = new Size(312, 96);
            pnlUnpaidInvoices.TabIndex = 18;
            // 
            // lblUnpaidInvoicesDisc
            // 
            lblUnpaidInvoicesDisc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUnpaidInvoicesDisc.AutoSize = true;
            lblUnpaidInvoicesDisc.BackColor = Color.Transparent;
            lblUnpaidInvoicesDisc.Font = new Font("Cairo ExtraBold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnpaidInvoicesDisc.ForeColor = clsTheme.TextDim;
            lblUnpaidInvoicesDisc.Location = new Point(104, 54);
            lblUnpaidInvoicesDisc.Margin = new Padding(0);
            lblUnpaidInvoicesDisc.Name = "lblUnpaidInvoicesDisc";
            lblUnpaidInvoicesDisc.RightToLeft = RightToLeft.Yes;
            lblUnpaidInvoicesDisc.Size = new Size(179, 32);
            lblUnpaidInvoicesDisc.TabIndex = 2;
            lblUnpaidInvoicesDisc.Text = "إجمالي المشتريات (ج)";
            lblUnpaidInvoicesDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalPurchases
            // 
            lblTotalPurchases.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalPurchases.BackColor = Color.Transparent;
            lblTotalPurchases.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblTotalPurchases.ForeColor = clsTheme.AccentRoyal;
            lblTotalPurchases.IsTitle = true;
            lblTotalPurchases.Location = new Point(17, 4);
            lblTotalPurchases.Margin = new Padding(0);
            lblTotalPurchases.Name = "lblTotalPurchases";
            lblTotalPurchases.RightToLeft = RightToLeft.Yes;
            lblTotalPurchases.Size = new Size(266, 50);
            lblTotalPurchases.TabIndex = 2;
            lblTotalPurchases.Text = "—";
            lblTotalPurchases.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel2
            // 
            sabraPanel2.BackColor = clsTheme.Surface;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 15;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(sabraLabel1);
            sabraPanel2.Controls.Add(lblNumberOfOrdars);
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(60, 15);
            sabraPanel2.Margin = new Padding(15);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(312, 97);
            sabraPanel2.TabIndex = 18;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel1.ForeColor = clsTheme.TextDim;
            sabraLabel1.Location = new Point(175, 55);
            sabraLabel1.Margin = new Padding(0);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(116, 32);
            sabraLabel1.TabIndex = 2;
            sabraLabel1.Text = "عدد الطلبيات";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNumberOfOrdars
            // 
            lblNumberOfOrdars.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNumberOfOrdars.BackColor = Color.Transparent;
            lblNumberOfOrdars.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblNumberOfOrdars.ForeColor = clsTheme.TextStrong;
            lblNumberOfOrdars.IsTitle = true;
            lblNumberOfOrdars.Location = new Point(0, 1);
            lblNumberOfOrdars.Margin = new Padding(0);
            lblNumberOfOrdars.Name = "lblNumberOfOrdars";
            lblNumberOfOrdars.RightToLeft = RightToLeft.Yes;
            lblNumberOfOrdars.Size = new Size(278, 54);
            lblNumberOfOrdars.TabIndex = 2;
            lblNumberOfOrdars.Text = "—";
            lblNumberOfOrdars.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = clsTheme.Surface;
            pnlLowStock.BorderColor = clsTheme.BorderGray;
            pnlLowStock.BorderRadius = 15;
            pnlLowStock.BorderSize = 1;
            pnlLowStock.Controls.Add(lblLowStockPartsDisc);
            pnlLowStock.Controls.Add(lblTotalPaid);
            pnlLowStock.EnableHover = true;
            pnlLowStock.ForeColor = clsTheme.TextStrong;
            pnlLowStock.GradientAngle = 90F;
            pnlLowStock.GradientBottomColor = clsTheme.Surface;
            pnlLowStock.GradientTopColor = clsTheme.Surface;
            pnlLowStock.HoverBackColor = clsTheme.SurfaceTint;
            pnlLowStock.HoverBorderColor = clsTheme.Primary;
            pnlLowStock.HoverBorderSize = 2;
            pnlLowStock.Location = new Point(788, 15);
            pnlLowStock.Margin = new Padding(15);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(312, 97);
            pnlLowStock.TabIndex = 17;
            // 
            // lblLowStockPartsDisc
            // 
            lblLowStockPartsDisc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLowStockPartsDisc.AutoSize = true;
            lblLowStockPartsDisc.BackColor = Color.Transparent;
            lblLowStockPartsDisc.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            lblLowStockPartsDisc.ForeColor = clsTheme.TextDim;
            lblLowStockPartsDisc.Location = new Point(117, 55);
            lblLowStockPartsDisc.Margin = new Padding(0);
            lblLowStockPartsDisc.Name = "lblLowStockPartsDisc";
            lblLowStockPartsDisc.RightToLeft = RightToLeft.Yes;
            lblLowStockPartsDisc.Size = new Size(163, 32);
            lblLowStockPartsDisc.TabIndex = 2;
            lblLowStockPartsDisc.Text = "إجمالي المدفوع (ح)";
            lblLowStockPartsDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalPaid.BackColor = Color.Transparent;
            lblTotalPaid.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblTotalPaid.ForeColor = clsTheme.Success;
            lblTotalPaid.IsTitle = true;
            lblTotalPaid.Location = new Point(0, 1);
            lblTotalPaid.Margin = new Padding(0);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.RightToLeft = RightToLeft.Yes;
            lblTotalPaid.Size = new Size(280, 54);
            lblTotalPaid.TabIndex = 2;
            lblTotalPaid.Text = "—";
            lblTotalPaid.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlNetProfit
            // 
            pnlNetProfit.BackColor = clsTheme.Surface;
            pnlNetProfit.BorderColor = clsTheme.BorderGray;
            pnlNetProfit.BorderRadius = 15;
            pnlNetProfit.BorderSize = 1;
            pnlNetProfit.Controls.Add(sabraLabel2);
            pnlNetProfit.Controls.Add(lblDebitBalance);
            pnlNetProfit.EnableHover = true;
            pnlNetProfit.ForeColor = clsTheme.TextStrong;
            pnlNetProfit.GradientAngle = 90F;
            pnlNetProfit.GradientBottomColor = clsTheme.Surface;
            pnlNetProfit.GradientTopColor = clsTheme.Surface;
            pnlNetProfit.HoverBackColor = clsTheme.SurfaceTint;
            pnlNetProfit.HoverBorderColor = clsTheme.Primary;
            pnlNetProfit.HoverBorderSize = 2;
            pnlNetProfit.Location = new Point(424, 15);
            pnlNetProfit.Margin = new Padding(15);
            pnlNetProfit.Name = "pnlNetProfit";
            pnlNetProfit.Size = new Size(312, 97);
            pnlNetProfit.TabIndex = 16;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel2.ForeColor = clsTheme.TextDim;
            sabraLabel2.Location = new Point(127, 55);
            sabraLabel2.Margin = new Padding(0);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(155, 32);
            sabraLabel2.TabIndex = 5;
            sabraLabel2.Text = "مديونيتنا عنده (ج)";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDebitBalance
            // 
            lblDebitBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDebitBalance.BackColor = Color.Transparent;
            lblDebitBalance.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblDebitBalance.ForeColor = clsTheme.DangerBright;
            lblDebitBalance.IsTitle = true;
            lblDebitBalance.Location = new Point(0, 1);
            lblDebitBalance.Margin = new Padding(0);
            lblDebitBalance.Name = "lblDebitBalance";
            lblDebitBalance.RightToLeft = RightToLeft.Yes;
            lblDebitBalance.Size = new Size(277, 50);
            lblDebitBalance.TabIndex = 4;
            lblDebitBalance.Text = "—";
            lblDebitBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvSupplierStatement
            // 
            dgvSupplierStatement.AllowUserToAddRows = false;
            dgvSupplierStatement.AllowUserToDeleteRows = false;
            dgvSupplierStatement.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvSupplierStatement.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSupplierStatement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvSupplierStatement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSupplierStatement.BackgroundColor = clsTheme.Surface;
            dgvSupplierStatement.BorderStyle = BorderStyle.None;
            dgvSupplierStatement.ButtonBackColor = clsTheme.SlatePale;
            dgvSupplierStatement.ButtonForeColor = clsTheme.SlateMid;
            dgvSupplierStatement.ButtonHoverColor = clsTheme.Border;
            dgvSupplierStatement.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvSupplierStatement.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSupplierStatement.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSupplierStatement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSupplierStatement.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSupplierStatement.EditableCellBackColor = clsTheme.Surface;
            dgvSupplierStatement.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvSupplierStatement.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvSupplierStatement.EnableHeadersVisualStyles = false;
            dgvSupplierStatement.Font = clsTheme.Font(10F);
            dgvSupplierStatement.GridColor = clsTheme.Border;
            dgvSupplierStatement.GridLineCustomColor = clsTheme.Border;
            dgvSupplierStatement.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvSupplierStatement.HeaderForeColor = clsTheme.SlateStrong;
            dgvSupplierStatement.HeaderHeight = 4;
            dgvSupplierStatement.HoverBackColor = clsTheme.SlatePale;
            dgvSupplierStatement.Location = new Point(17, 320);
            dgvSupplierStatement.MultiSelect = false;
            dgvSupplierStatement.Name = "dgvSupplierStatement";
            dgvSupplierStatement.RightToLeft = RightToLeft.Yes;
            dgvSupplierStatement.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvSupplierStatement.RowBackColor = clsTheme.Surface;
            dgvSupplierStatement.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvSupplierStatement.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvSupplierStatement.RowHeadersVisible = false;
            dgvSupplierStatement.RowHeadersWidth = 51;
            dgvSupplierStatement.RowTemplate.Height = 42;
            dgvSupplierStatement.SelectionBackColor = clsTheme.PrimaryDark;
            dgvSupplierStatement.SelectionForeColor = clsTheme.Surface;
            dgvSupplierStatement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSupplierStatement.Size = new Size(1472, 522);
            dgvSupplierStatement.TabIndex = 6;
            dgvSupplierStatement.CellContentClick += dgvSupplierStatement_CellContentClick;
            // 
            // ucSupplierStatement
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvSupplierStatement);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(sabraPanel1);
            Name = "ucSupplierStatement";
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            pnlUnpaidInvoices.ResumeLayout(false);
            pnlUnpaidInvoices.PerformLayout();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            pnlNetProfit.ResumeLayout(false);
            pnlNetProfit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSupplierStatement).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraButton sbtnPurchaseOrder;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblSupplierName;
        private TableLayoutPanel tableLayoutPanel1;
        private SabraPanel pnlUnpaidInvoices;
        private SabraLabel lblUnpaidInvoicesDisc;
        private SabraLabel lblTotalPurchases;
        private SabraPanel sabraPanel2;
        private SabraLabel sabraLabel1;
        private SabraLabel lblNumberOfOrdars;
        private SabraPanel pnlLowStock;
        private SabraLabel lblLowStockPartsDisc;
        private SabraLabel lblTotalPaid;
        private SabraPanel pnlNetProfit;
        private SabraLabel sabraLabel2;
        private SabraLabel lblDebitBalance;
        private SabraDataGridView dgvSupplierStatement;
        private SabraButton sbtnSearch;
        private SabraTextBox stbxSearchForCustomer;
    }
}
