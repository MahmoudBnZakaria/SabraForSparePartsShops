namespace SabraForSpareParts.Screens
{
    partial class ucGoodsReceipt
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
            lblNumberAndtheSupplierOfTheOrder = new SabraLabel();
            sbtnNewPurchaseOrder = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            sabraPanel2 = new SabraPanel();
            dgvPurchaseOrderDetails = new SabraDataGridView();
            lblNewPurchaseOrderReciveDate = new SabraLabel();
            lblNewPurchaseOrderSupplier = new SabraLabel();
            lblNewPurchaseOrderNumber = new SabraLabel();
            sabraLabel3 = new SabraLabel();
            sabraLabel2 = new SabraLabel();
            sabraLabel1 = new SabraLabel();
            panel1 = new Panel();
            slblBasicInfoTitle = new SabraLabel();
            sabraPanel3 = new SabraPanel();
            scbtnCancel = new SabraButton();
            sabraButton1 = new SabraButton();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            sabraPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrderDetails).BeginInit();
            sabraPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(lblNumberAndtheSupplierOfTheOrder);
            sabraPanel1.Controls.Add(sbtnNewPurchaseOrder);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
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
            sabraPanel1.Size = new Size(1502, 117);
            sabraPanel1.TabIndex = 5;
            // 
            // lblNumberAndtheSupplierOfTheOrder
            // 
            lblNumberAndtheSupplierOfTheOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNumberAndtheSupplierOfTheOrder.AutoSize = true;
            lblNumberAndtheSupplierOfTheOrder.BackColor = Color.Transparent;
            lblNumberAndtheSupplierOfTheOrder.Font = clsTheme.Font(12F);
            lblNumberAndtheSupplierOfTheOrder.ForeColor = SystemColors.WindowFrame;
            lblNumberAndtheSupplierOfTheOrder.Location = new Point(1134, 67);
            lblNumberAndtheSupplierOfTheOrder.Name = "lblNumberAndtheSupplierOfTheOrder";
            lblNumberAndtheSupplierOfTheOrder.RightToLeft = RightToLeft.Yes;
            lblNumberAndtheSupplierOfTheOrder.Size = new Size(257, 37);
            lblNumberAndtheSupplierOfTheOrder.TabIndex = 20;
            lblNumberAndtheSupplierOfTheOrder.Text = "";
            lblNumberAndtheSupplierOfTheOrder.TextAlign = ContentAlignment.MiddleRight;
            lblNumberAndtheSupplierOfTheOrder.Click += lblNumberAndtheSupplierOfTheOrder_Click;
            // 
            // sbtnNewPurchaseOrder
            // 
            sbtnNewPurchaseOrder.BackColor = clsTheme.AccentRoyal;
            sbtnNewPurchaseOrder.BorderColor = clsTheme.AccentDodger;
            sbtnNewPurchaseOrder.BorderRadius = 15;
            sbtnNewPurchaseOrder.BorderSize = 0;
            sbtnNewPurchaseOrder.FlatAppearance.BorderSize = 0;
            sbtnNewPurchaseOrder.FlatStyle = FlatStyle.Flat;
            sbtnNewPurchaseOrder.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnNewPurchaseOrder.ForeColor = clsTheme.Surface;
            sbtnNewPurchaseOrder.HoverColor = clsTheme.AccentSoft;
            sbtnNewPurchaseOrder.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnNewPurchaseOrder.IconColor = clsTheme.Surface;
            sbtnNewPurchaseOrder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnNewPurchaseOrder.IconSize = 30;
            sbtnNewPurchaseOrder.ImageAlign = ContentAlignment.MiddleRight;
            sbtnNewPurchaseOrder.Location = new Point(49, 23);
            sbtnNewPurchaseOrder.Name = "sbtnNewPurchaseOrder";
            sbtnNewPurchaseOrder.NormalColor = clsTheme.AccentRoyal;
            sbtnNewPurchaseOrder.Size = new Size(151, 64);
            sbtnNewPurchaseOrder.TabIndex = 19;
            sbtnNewPurchaseOrder.Text = "أمر شراء جديد";
            sbtnNewPurchaseOrder.TextAlign = ContentAlignment.MiddleLeft;
            sbtnNewPurchaseOrder.UseVisualStyleBackColor = false;
            sbtnNewPurchaseOrder.Click += sbtnNewPurchaseOrder_Click;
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
            // icnDecreasedParts
            // 
            icnDecreasedParts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = SystemColors.Highlight;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            icnDecreasedParts.IconColor = SystemColors.Highlight;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1407, 28);
            icnDecreasedParts.Name = "icnDecreasedParts";
            icnDecreasedParts.Size = new Size(72, 65);
            icnDecreasedParts.SizeMode = PictureBoxSizeMode.Zoom;
            icnDecreasedParts.TabIndex = 14;
            icnDecreasedParts.TabStop = false;
            // 
            // slblTitleOfTopPanel
            // 
            slblTitleOfTopPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblTitleOfTopPanel.AutoSize = true;
            slblTitleOfTopPanel.BackColor = Color.Transparent;
            slblTitleOfTopPanel.Font = clsTheme.Font(18F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextBodySoft;
            slblTitleOfTopPanel.Location = new Point(1153, 11);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(203, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "استلام بضاعة";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel2
            // 
            sabraPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel2.BackColor = clsTheme.Surface;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 15;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(dgvPurchaseOrderDetails);
            sabraPanel2.Controls.Add(lblNewPurchaseOrderReciveDate);
            sabraPanel2.Controls.Add(lblNewPurchaseOrderSupplier);
            sabraPanel2.Controls.Add(lblNewPurchaseOrderNumber);
            sabraPanel2.Controls.Add(sabraLabel3);
            sabraPanel2.Controls.Add(sabraLabel2);
            sabraPanel2.Controls.Add(sabraLabel1);
            sabraPanel2.Controls.Add(panel1);
            sabraPanel2.Controls.Add(slblBasicInfoTitle);
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(10, 159);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(1479, 661);
            sabraPanel2.TabIndex = 6;
            // 
            // dgvPurchaseOrderDetails
            // 
            dgvPurchaseOrderDetails.AllowUserToAddRows = false;
            dgvPurchaseOrderDetails.AllowUserToDeleteRows = false;
            dgvPurchaseOrderDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPurchaseOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPurchaseOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseOrderDetails.BackgroundColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.BorderStyle = BorderStyle.None;
            dgvPurchaseOrderDetails.ButtonBackColor = clsTheme.SlatePale;
            dgvPurchaseOrderDetails.ButtonForeColor = clsTheme.SlateMid;
            dgvPurchaseOrderDetails.ButtonHoverColor = clsTheme.Border;
            dgvPurchaseOrderDetails.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvPurchaseOrderDetails.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPurchaseOrderDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPurchaseOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPurchaseOrderDetails.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPurchaseOrderDetails.EditableCellBackColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvPurchaseOrderDetails.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvPurchaseOrderDetails.EnableHeadersVisualStyles = false;
            dgvPurchaseOrderDetails.Font = clsTheme.Font(10F);
            dgvPurchaseOrderDetails.GridColor = clsTheme.Border;
            dgvPurchaseOrderDetails.GridLineCustomColor = clsTheme.Border;
            dgvPurchaseOrderDetails.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvPurchaseOrderDetails.HeaderForeColor = clsTheme.SlateStrong;
            dgvPurchaseOrderDetails.HeaderHeight = 4;
            dgvPurchaseOrderDetails.HoverBackColor = clsTheme.SlatePale;
            dgvPurchaseOrderDetails.Location = new Point(28, 213);
            dgvPurchaseOrderDetails.MultiSelect = false;
            dgvPurchaseOrderDetails.Name = "dgvPurchaseOrderDetails";
            dgvPurchaseOrderDetails.RightToLeft = RightToLeft.Yes;
            dgvPurchaseOrderDetails.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvPurchaseOrderDetails.RowBackColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvPurchaseOrderDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvPurchaseOrderDetails.RowHeadersVisible = false;
            dgvPurchaseOrderDetails.RowHeadersWidth = 51;
            dgvPurchaseOrderDetails.RowTemplate.Height = 42;
            dgvPurchaseOrderDetails.SelectionBackColor = clsTheme.PrimaryDark;
            dgvPurchaseOrderDetails.SelectionForeColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseOrderDetails.Size = new Size(1434, 412);
            dgvPurchaseOrderDetails.TabIndex = 28;
            dgvPurchaseOrderDetails.CellContentClick += dgvPurchaseOrderDetails_CellContentClick;
            // 
            // lblNewPurchaseOrderReciveDate
            // 
            lblNewPurchaseOrderReciveDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNewPurchaseOrderReciveDate.BackColor = clsTheme.Surface;
            lblNewPurchaseOrderReciveDate.BorderColor = clsTheme.TextDim;
            lblNewPurchaseOrderReciveDate.BorderSize = 3;
            lblNewPurchaseOrderReciveDate.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblNewPurchaseOrderReciveDate.ForeColor = clsTheme.TextDim;
            lblNewPurchaseOrderReciveDate.Location = new Point(74, 143);
            lblNewPurchaseOrderReciveDate.Name = "lblNewPurchaseOrderReciveDate";
            lblNewPurchaseOrderReciveDate.RightToLeft = RightToLeft.Yes;
            lblNewPurchaseOrderReciveDate.Size = new Size(268, 40);
            lblNewPurchaseOrderReciveDate.TabIndex = 27;
            lblNewPurchaseOrderReciveDate.Text = "PO-0046 ";
            lblNewPurchaseOrderReciveDate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNewPurchaseOrderSupplier
            // 
            lblNewPurchaseOrderSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNewPurchaseOrderSupplier.BackColor = clsTheme.Surface;
            lblNewPurchaseOrderSupplier.BorderColor = clsTheme.TextDim;
            lblNewPurchaseOrderSupplier.BorderSize = 3;
            lblNewPurchaseOrderSupplier.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblNewPurchaseOrderSupplier.ForeColor = clsTheme.TextDim;
            lblNewPurchaseOrderSupplier.Location = new Point(401, 143);
            lblNewPurchaseOrderSupplier.Name = "lblNewPurchaseOrderSupplier";
            lblNewPurchaseOrderSupplier.RightToLeft = RightToLeft.Yes;
            lblNewPurchaseOrderSupplier.Size = new Size(787, 40);
            lblNewPurchaseOrderSupplier.TabIndex = 26;
            lblNewPurchaseOrderSupplier.Text = "PO-0046 ";
            lblNewPurchaseOrderSupplier.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNewPurchaseOrderNumber
            // 
            lblNewPurchaseOrderNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNewPurchaseOrderNumber.BackColor = clsTheme.Surface;
            lblNewPurchaseOrderNumber.BorderColor = clsTheme.TextDim;
            lblNewPurchaseOrderNumber.BorderSize = 3;
            lblNewPurchaseOrderNumber.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblNewPurchaseOrderNumber.ForeColor = clsTheme.TextDim;
            lblNewPurchaseOrderNumber.Location = new Point(1261, 143);
            lblNewPurchaseOrderNumber.Name = "lblNewPurchaseOrderNumber";
            lblNewPurchaseOrderNumber.RightToLeft = RightToLeft.Yes;
            lblNewPurchaseOrderNumber.Size = new Size(201, 40);
            lblNewPurchaseOrderNumber.TabIndex = 25;
            lblNewPurchaseOrderNumber.Text = "PO-0046 ";
            lblNewPurchaseOrderNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sabraLabel3
            // 
            sabraLabel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel3.AutoSize = true;
            sabraLabel3.BackColor = Color.Transparent;
            sabraLabel3.Font = clsTheme.Font(12F);
            sabraLabel3.ForeColor = SystemColors.WindowFrame;
            sabraLabel3.Location = new Point(218, 106);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(124, 37);
            sabraLabel3.TabIndex = 23;
            sabraLabel3.Text = "تاريخ الاستلام";
            sabraLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(12F);
            sabraLabel2.ForeColor = SystemColors.WindowFrame;
            sabraLabel2.Location = new Point(1119, 106);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(69, 37);
            sabraLabel2.TabIndex = 22;
            sabraLabel2.Text = "المورد";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(12F);
            sabraLabel1.ForeColor = SystemColors.WindowFrame;
            sabraLabel1.Location = new Point(1333, 106);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(129, 37);
            sabraLabel1.TabIndex = 21;
            sabraLabel1.Text = "رقم أمر الشراء";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = clsTheme.BorderGray;
            panel1.Location = new Point(3, 79);
            panel1.Name = "panel1";
            panel1.Size = new Size(1459, 1);
            panel1.TabIndex = 7;
            // 
            // slblBasicInfoTitle
            // 
            slblBasicInfoTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblBasicInfoTitle.AutoSize = true;
            slblBasicInfoTitle.BackColor = Color.Transparent;
            slblBasicInfoTitle.Font = clsTheme.Font(13F, FontStyle.Bold);
            slblBasicInfoTitle.ForeColor = clsTheme.TextBody;
            slblBasicInfoTitle.Location = new Point(1283, 18);
            slblBasicInfoTitle.Name = "slblBasicInfoTitle";
            slblBasicInfoTitle.RightToLeft = RightToLeft.Yes;
            slblBasicInfoTitle.Size = new Size(179, 42);
            slblBasicInfoTitle.TabIndex = 6;
            slblBasicInfoTitle.Text = "تفاصيل الاستلام";
            slblBasicInfoTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel3
            // 
            sabraPanel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel3.BackColor = clsTheme.Surface;
            sabraPanel3.BorderColor = clsTheme.BorderGray;
            sabraPanel3.BorderRadius = 15;
            sabraPanel3.BorderSize = 1;
            sabraPanel3.Controls.Add(scbtnCancel);
            sabraPanel3.Controls.Add(sabraButton1);
            sabraPanel3.EnableHover = true;
            sabraPanel3.ForeColor = clsTheme.TextStrong;
            sabraPanel3.GradientAngle = 90F;
            sabraPanel3.GradientBottomColor = clsTheme.Surface;
            sabraPanel3.GradientTopColor = clsTheme.Surface;
            sabraPanel3.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel3.HoverBorderColor = clsTheme.Primary;
            sabraPanel3.HoverBorderSize = 2;
            sabraPanel3.Location = new Point(0, 903);
            sabraPanel3.Name = "sabraPanel3";
            sabraPanel3.Size = new Size(1502, 142);
            sabraPanel3.TabIndex = 7;
            // 
            // scbtnCancel
            // 
            scbtnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbtnCancel.BackColor = clsTheme.DangerDeep;
            scbtnCancel.BorderColor = clsTheme.AccentDodger;
            scbtnCancel.BorderRadius = 20;
            scbtnCancel.BorderSize = 0;
            scbtnCancel.FlatAppearance.BorderSize = 0;
            scbtnCancel.FlatStyle = FlatStyle.Flat;
            scbtnCancel.Font = clsTheme.Font(10F, FontStyle.Bold);
            scbtnCancel.ForeColor = clsTheme.Surface;
            scbtnCancel.HoverColor = Color.Crimson;
            scbtnCancel.IconChar = FontAwesome.Sharp.IconChar.None;
            scbtnCancel.IconColor = clsTheme.SurfaceCream;
            scbtnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            scbtnCancel.IconSize = 30;
            scbtnCancel.ImageAlign = ContentAlignment.MiddleRight;
            scbtnCancel.Location = new Point(1014, 42);
            scbtnCancel.Name = "scbtnCancel";
            scbtnCancel.NormalColor = clsTheme.DangerDeep;
            scbtnCancel.Padding = new Padding(10, 0, 10, 0);
            scbtnCancel.Size = new Size(143, 57);
            scbtnCancel.TabIndex = 22;
            scbtnCancel.Text = "إلغاء";
            scbtnCancel.UseVisualStyleBackColor = false;
            scbtnCancel.Click += scbtnCancel_Click;
            // 
            // sabraButton1
            // 
            sabraButton1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraButton1.BackColor = clsTheme.Success;
            sabraButton1.BorderColor = clsTheme.AccentDodger;
            sabraButton1.BorderRadius = 20;
            sabraButton1.BorderSize = 0;
            sabraButton1.FlatAppearance.BorderSize = 0;
            sabraButton1.FlatStyle = FlatStyle.Flat;
            sabraButton1.Font = clsTheme.Font(10F, FontStyle.Bold);
            sabraButton1.ForeColor = clsTheme.Surface;
            sabraButton1.HoverColor = clsTheme.AccentSoft;
            sabraButton1.IconChar = FontAwesome.Sharp.IconChar.FileSignature;
            sabraButton1.IconColor = clsTheme.SurfaceCream;
            sabraButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sabraButton1.IconSize = 30;
            sabraButton1.ImageAlign = ContentAlignment.MiddleRight;
            sabraButton1.Location = new Point(1163, 34);
            sabraButton1.Name = "sabraButton1";
            sabraButton1.NormalColor = clsTheme.Success;
            sabraButton1.Padding = new Padding(10, 0, 10, 0);
            sabraButton1.Size = new Size(326, 72);
            sabraButton1.TabIndex = 18;
            sabraButton1.Text = "تأكيد الاستلام و تحديث المخزون";
            sabraButton1.TextAlign = ContentAlignment.MiddleLeft;
            sabraButton1.UseVisualStyleBackColor = false;
            sabraButton1.Click += sabraButton1_Click;
            // 
            // ucGoodsReceipt
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(sabraPanel3);
            Controls.Add(sabraPanel2);
            Controls.Add(sabraPanel1);
            Name = "ucGoodsReceipt";
            Load += ucGoodsReceipt_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrderDetails).EndInit();
            sabraPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraButton sbtnNewPurchaseOrder;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraPanel sabraPanel2;
        private SabraLabel lblNumberAndtheSupplierOfTheOrder;
        private SabraLabel sabraLabel3;
        private SabraLabel sabraLabel2;
        private SabraLabel sabraLabel1;
        private Panel panel1;
        private SabraLabel slblBasicInfoTitle;
        private SabraLabel lblNewPurchaseOrderNumber;
        private SabraLabel lblNewPurchaseOrderReciveDate;
        private SabraLabel lblNewPurchaseOrderSupplier;
        private SabraDataGridView dgvPurchaseOrderDetails;
        private SabraPanel sabraPanel3;
        private SabraButton sabraButton1;
        private SabraButton scbtnCancel;
    }
}
