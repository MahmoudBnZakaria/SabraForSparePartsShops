namespace SabraForSpareParts.Screens
{
    partial class ucNewPurchaseOrder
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
            sabraLabel3 = new SabraLabel();
            dtpPurchaseOrderDate = new SabraDateTimePicker();
            slblResponsibleEmployee = new SabraLabel();
            lblNewPurchaseOrderNumber2 = new SabraLabel();
            addSupplier = new FontAwesome.Sharp.IconButton();
            scbxSupplier = new SabraComboBox();
            sabraLabel7 = new SabraLabel();
            sabraLabel5 = new SabraLabel();
            sabraLabel1 = new SabraLabel();
            panel1 = new Panel();
            slblBasicInfoTitle = new SabraLabel();
            sabraPanel2 = new SabraPanel();
            scbtnDeleteInvoice = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lblNewPurchaseOrderNumber = new SabraLabel();
            sabraPanel3 = new SabraPanel();
            sabraLabel6 = new SabraLabel();
            stbxAmount = new SabraTextBox();
            dgvPurchaseOrderDetails = new SabraDataGridView();
            lblTotalPriceOfPurchaseOrders = new SabraLabel();
            btnSearch = new SabraButton();
            stbxAddPart = new SabraTextBox();
            sabraLabel10 = new SabraLabel();
            panel2 = new Panel();
            sabraLabel11 = new SabraLabel();
            spnlLastPanel = new SabraPanel();
            sbtnSaveAndSent = new SabraButton();
            btnCancel = new SabraButton();
            btnSaveAsDraft = new SabraButton();
            pnlNotesPanel = new SabraPanel();
            stbxNotes = new SabraTextBox();
            sabraLabel2 = new SabraLabel();
            sabraPanel1.SuspendLayout();
            sabraPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            sabraPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrderDetails).BeginInit();
            spnlLastPanel.SuspendLayout();
            pnlNotesPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.TextDim;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sabraLabel3);
            sabraPanel1.Controls.Add(dtpPurchaseOrderDate);
            sabraPanel1.Controls.Add(slblResponsibleEmployee);
            sabraPanel1.Controls.Add(lblNewPurchaseOrderNumber2);
            sabraPanel1.Controls.Add(addSupplier);
            sabraPanel1.Controls.Add(scbxSupplier);
            sabraPanel1.Controls.Add(sabraLabel7);
            sabraPanel1.Controls.Add(sabraLabel5);
            sabraPanel1.Controls.Add(sabraLabel1);
            sabraPanel1.Controls.Add(panel1);
            sabraPanel1.Controls.Add(slblBasicInfoTitle);
            sabraPanel1.EnableHover = true;
            sabraPanel1.ForeColor = clsTheme.TextStrong;
            sabraPanel1.GradientAngle = 90F;
            sabraPanel1.GradientBottomColor = clsTheme.Surface;
            sabraPanel1.GradientTopColor = clsTheme.Surface;
            sabraPanel1.HoverBackColor = clsTheme.Surface;
            sabraPanel1.HoverBorderColor = clsTheme.TextDim;
            sabraPanel1.HoverBorderSize = 2;
            sabraPanel1.Location = new Point(18, 144);
            sabraPanel1.Margin = new Padding(20);
            sabraPanel1.Name = "sabraPanel1";
            sabraPanel1.Size = new Size(1579, 209);
            sabraPanel1.TabIndex = 4;
            // 
            // sabraLabel3
            // 
            sabraLabel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel3.AutoSize = true;
            sabraLabel3.BackColor = Color.Transparent;
            sabraLabel3.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel3.ForeColor = clsTheme.TextDim;
            sabraLabel3.Location = new Point(859, 96);
            sabraLabel3.Margin = new Padding(0);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.Required = true;
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(105, 32);
            sabraLabel3.TabIndex = 27;
            sabraLabel3.Text = "تاريخ الطلب";
            sabraLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpPurchaseOrderDate
            // 
            dtpPurchaseOrderDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpPurchaseOrderDate.BackColor = Color.Transparent;
            dtpPurchaseOrderDate.BorderColor = clsTheme.TextBody;
            dtpPurchaseOrderDate.BorderRadius = 12;
            dtpPurchaseOrderDate.BorderSize = 1;
            dtpPurchaseOrderDate.Checked = true;
            dtpPurchaseOrderDate.DateFormat = "dddd، dd MMMM yyyy";
            dtpPurchaseOrderDate.FocusedBorderColor = clsTheme.AccentBlue;
            dtpPurchaseOrderDate.Font = clsTheme.Font(10F);
            dtpPurchaseOrderDate.Location = new Point(689, 134);
            dtpPurchaseOrderDate.MinimumSize = new Size(180, 45);
            dtpPurchaseOrderDate.Name = "dtpPurchaseOrderDate";
            dtpPurchaseOrderDate.Required = true;
            dtpPurchaseOrderDate.RightToLeft = RightToLeft.Yes;
            dtpPurchaseOrderDate.ShowCheckBox = false;
            dtpPurchaseOrderDate.Size = new Size(275, 45);
            dtpPurchaseOrderDate.SkinColor = clsTheme.Surface;
            dtpPurchaseOrderDate.TabIndex = 26;
            dtpPurchaseOrderDate.TextColor = clsTheme.TextBodyDim;
            dtpPurchaseOrderDate.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            dtpPurchaseOrderDate.Load += dtpPurchaseOrderDate_Load;
            // 
            // slblResponsibleEmployee
            // 
            slblResponsibleEmployee.BackColor = clsTheme.Surface;
            slblResponsibleEmployee.BorderColor = clsTheme.TextDim;
            slblResponsibleEmployee.BorderSize = 3;
            slblResponsibleEmployee.Font = clsTheme.Font(12F, FontStyle.Bold);
            slblResponsibleEmployee.ForeColor = clsTheme.TextDim;
            slblResponsibleEmployee.Location = new Point(58, 130);
            slblResponsibleEmployee.Name = "slblResponsibleEmployee";
            slblResponsibleEmployee.RightToLeft = RightToLeft.Yes;
            slblResponsibleEmployee.Size = new Size(201, 51);
            slblResponsibleEmployee.TabIndex = 25;
            slblResponsibleEmployee.Text = "";
            slblResponsibleEmployee.TextAlign = ContentAlignment.MiddleCenter;
            slblResponsibleEmployee.Click += slblResponsibleEmployee_Click;
            // 
            // lblNewPurchaseOrderNumber2
            // 
            lblNewPurchaseOrderNumber2.BackColor = clsTheme.Surface;
            lblNewPurchaseOrderNumber2.BorderColor = clsTheme.TextDim;
            lblNewPurchaseOrderNumber2.BorderSize = 3;
            lblNewPurchaseOrderNumber2.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblNewPurchaseOrderNumber2.ForeColor = clsTheme.TextDim;
            lblNewPurchaseOrderNumber2.Location = new Point(299, 127);
            lblNewPurchaseOrderNumber2.Name = "lblNewPurchaseOrderNumber2";
            lblNewPurchaseOrderNumber2.RightToLeft = RightToLeft.Yes;
            lblNewPurchaseOrderNumber2.Size = new Size(201, 51);
            lblNewPurchaseOrderNumber2.TabIndex = 24;
            lblNewPurchaseOrderNumber2.Text = "PO-0046 ";
            lblNewPurchaseOrderNumber2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addSupplier
            // 
            addSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addSupplier.BackColor = clsTheme.SurfaceSoft;
            addSupplier.IconChar = FontAwesome.Sharp.IconChar.Add;
            addSupplier.IconColor = SystemColors.ButtonShadow;
            addSupplier.IconFont = FontAwesome.Sharp.IconFont.Auto;
            addSupplier.IconSize = 20;
            addSupplier.Location = new Point(1000, 138);
            addSupplier.Name = "addSupplier";
            addSupplier.Size = new Size(36, 36);
            addSupplier.TabIndex = 23;
            addSupplier.TextAlign = ContentAlignment.BottomLeft;
            addSupplier.UseVisualStyleBackColor = false;
            addSupplier.Click += addSupplier_Click;
            // 
            // scbxSupplier
            // 
            scbxSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbxSupplier.BackColor = clsTheme.SurfaceSoft;
            scbxSupplier.BorderRadius = 15;
            scbxSupplier.BorderSize = 2;
            scbxSupplier.DrawMode = DrawMode.OwnerDrawFixed;
            scbxSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            scbxSupplier.FlatStyle = FlatStyle.Flat;
            scbxSupplier.Font = clsTheme.Font(10F);
            scbxSupplier.ForeColor = clsTheme.TextBody;
            scbxSupplier.FormattingEnabled = true;
            scbxSupplier.ItemHeight = 30;
            scbxSupplier.Items.AddRange(new object[] { "فلاتر", "بواجي", "فرامل", "تعليق", "تيل وسوائل" });
            scbxSupplier.Location = new Point(1042, 138);
            scbxSupplier.Name = "scbxSupplier";
            scbxSupplier.Required = true;
            scbxSupplier.RightToLeft = RightToLeft.Yes;
            scbxSupplier.Size = new Size(510, 36);
            scbxSupplier.TabIndex = 22;
            scbxSupplier.Tag = "";
            scbxSupplier.SelectedIndexChanged += scbxSupplier_SelectedIndexChanged;
            // 
            // sabraLabel7
            // 
            sabraLabel7.AutoSize = true;
            sabraLabel7.BackColor = Color.Transparent;
            sabraLabel7.Font = clsTheme.FontMedium(10.2F, FontStyle.Bold);
            sabraLabel7.ForeColor = clsTheme.TextBody;
            sabraLabel7.Location = new Point(84, 92);
            sabraLabel7.Name = "sabraLabel7";
            sabraLabel7.RightToLeft = RightToLeft.Yes;
            sabraLabel7.Size = new Size(148, 32);
            sabraLabel7.TabIndex = 19;
            sabraLabel7.Text = "الموظف المسؤول";
            sabraLabel7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel5
            // 
            sabraLabel5.AutoSize = true;
            sabraLabel5.BackColor = Color.Transparent;
            sabraLabel5.Font = clsTheme.FontMedium(10.2F, FontStyle.Bold);
            sabraLabel5.ForeColor = clsTheme.TextBody;
            sabraLabel5.Location = new Point(345, 92);
            sabraLabel5.Name = "sabraLabel5";
            sabraLabel5.RightToLeft = RightToLeft.Yes;
            sabraLabel5.Size = new Size(113, 32);
            sabraLabel5.TabIndex = 16;
            sabraLabel5.Text = "رقم أمر الشراء";
            sabraLabel5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(10F);
            sabraLabel1.ForeColor = clsTheme.TextBody;
            sabraLabel1.Location = new Point(1481, 103);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.Required = true;
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(69, 32);
            sabraLabel1.TabIndex = 12;
            sabraLabel1.Text = "المـــورد";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = clsTheme.BorderGray;
            panel1.Location = new Point(0, 62);
            panel1.Name = "panel1";
            panel1.Size = new Size(2775, 2);
            panel1.TabIndex = 5;
            // 
            // slblBasicInfoTitle
            // 
            slblBasicInfoTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblBasicInfoTitle.AutoSize = true;
            slblBasicInfoTitle.BackColor = Color.Transparent;
            slblBasicInfoTitle.Font = clsTheme.Font(10F, FontStyle.Bold);
            slblBasicInfoTitle.ForeColor = clsTheme.TextBody;
            slblBasicInfoTitle.Location = new Point(1420, 15);
            slblBasicInfoTitle.Name = "slblBasicInfoTitle";
            slblBasicInfoTitle.RightToLeft = RightToLeft.Yes;
            slblBasicInfoTitle.Size = new Size(134, 32);
            slblBasicInfoTitle.TabIndex = 4;
            slblBasicInfoTitle.Text = "بيانات أمر الشراء";
            slblBasicInfoTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel2
            // 
            sabraPanel2.BackColor = clsTheme.Surface;
            sabraPanel2.BorderColor = clsTheme.TextDim;
            sabraPanel2.BorderRadius = 15;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(scbtnDeleteInvoice);
            sabraPanel2.Controls.Add(sbtnPrint);
            sabraPanel2.Controls.Add(sbtnExportAsExcel);
            sabraPanel2.Controls.Add(icnDecreasedParts);
            sabraPanel2.Controls.Add(slblTitleOfTopPanel);
            sabraPanel2.Controls.Add(lblNewPurchaseOrderNumber);
            sabraPanel2.Dock = DockStyle.Top;
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(10, 10);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(1587, 111);
            sabraPanel2.TabIndex = 5;
            // 
            // scbtnDeleteInvoice
            // 
            scbtnDeleteInvoice.BackColor = clsTheme.DangerDeep;
            scbtnDeleteInvoice.BorderColor = clsTheme.AccentDodger;
            scbtnDeleteInvoice.BorderRadius = 20;
            scbtnDeleteInvoice.BorderSize = 0;
            scbtnDeleteInvoice.FlatAppearance.BorderSize = 0;
            scbtnDeleteInvoice.FlatStyle = FlatStyle.Flat;
            scbtnDeleteInvoice.Font = clsTheme.Font(10F, FontStyle.Bold);
            scbtnDeleteInvoice.ForeColor = clsTheme.Surface;
            scbtnDeleteInvoice.HoverColor = Color.Crimson;
            scbtnDeleteInvoice.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            scbtnDeleteInvoice.IconColor = clsTheme.SurfaceCream;
            scbtnDeleteInvoice.IconFont = FontAwesome.Sharp.IconFont.Auto;
            scbtnDeleteInvoice.IconSize = 30;
            scbtnDeleteInvoice.ImageAlign = ContentAlignment.MiddleRight;
            scbtnDeleteInvoice.Location = new Point(31, 34);
            scbtnDeleteInvoice.Name = "scbtnDeleteInvoice";
            scbtnDeleteInvoice.NormalColor = clsTheme.DangerDeep;
            scbtnDeleteInvoice.Padding = new Padding(10, 0, 10, 0);
            scbtnDeleteInvoice.Size = new Size(164, 41);
            scbtnDeleteInvoice.TabIndex = 21;
            scbtnDeleteInvoice.Text = "مسح الكل";
            scbtnDeleteInvoice.TextAlign = ContentAlignment.MiddleLeft;
            scbtnDeleteInvoice.UseVisualStyleBackColor = false;
            scbtnDeleteInvoice.Click += scbtnDeleteInvoice_Click;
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
            sbtnPrint.HoverColor = clsTheme.TextSlate;
            sbtnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            sbtnPrint.IconColor = clsTheme.SurfaceCream;
            sbtnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnPrint.IconSize = 30;
            sbtnPrint.ImageAlign = ContentAlignment.MiddleRight;
            sbtnPrint.Location = new Point(372, 34);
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
            sbtnExportAsExcel.HoverColor = clsTheme.SuccessDeep;
            sbtnExportAsExcel.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            sbtnExportAsExcel.IconColor = clsTheme.SurfaceCream;
            sbtnExportAsExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnExportAsExcel.IconSize = 30;
            sbtnExportAsExcel.ImageAlign = ContentAlignment.MiddleRight;
            sbtnExportAsExcel.Location = new Point(201, 34);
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
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.MousePointer;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1499, 21);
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
            slblTitleOfTopPanel.Location = new Point(1289, 6);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(204, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "أمر شراء جديد";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNewPurchaseOrderNumber
            // 
            lblNewPurchaseOrderNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNewPurchaseOrderNumber.BackColor = Color.Transparent;
            lblNewPurchaseOrderNumber.Font = clsTheme.Font(12F);
            lblNewPurchaseOrderNumber.ForeColor = SystemColors.WindowFrame;
            lblNewPurchaseOrderNumber.Location = new Point(1140, 62);
            lblNewPurchaseOrderNumber.Name = "lblNewPurchaseOrderNumber";
            lblNewPurchaseOrderNumber.RightToLeft = RightToLeft.Yes;
            lblNewPurchaseOrderNumber.Size = new Size(353, 37);
            lblNewPurchaseOrderNumber.TabIndex = 16;
            lblNewPurchaseOrderNumber.Text = "PO-0046 : رقم";
            lblNewPurchaseOrderNumber.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel3
            // 
            sabraPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel3.BackColor = clsTheme.Surface;
            sabraPanel3.BorderColor = clsTheme.TextDim;
            sabraPanel3.BorderRadius = 15;
            sabraPanel3.BorderSize = 1;
            sabraPanel3.Controls.Add(sabraLabel6);
            sabraPanel3.Controls.Add(stbxAmount);
            sabraPanel3.Controls.Add(dgvPurchaseOrderDetails);
            sabraPanel3.Controls.Add(lblTotalPriceOfPurchaseOrders);
            sabraPanel3.Controls.Add(btnSearch);
            sabraPanel3.Controls.Add(stbxAddPart);
            sabraPanel3.Controls.Add(sabraLabel10);
            sabraPanel3.Controls.Add(panel2);
            sabraPanel3.Controls.Add(sabraLabel11);
            sabraPanel3.EnableHover = true;
            sabraPanel3.ForeColor = clsTheme.TextStrong;
            sabraPanel3.GradientAngle = 90F;
            sabraPanel3.GradientBottomColor = clsTheme.Surface;
            sabraPanel3.GradientTopColor = clsTheme.Surface;
            sabraPanel3.HoverBackColor = clsTheme.Surface;
            sabraPanel3.HoverBorderColor = clsTheme.TextDim;
            sabraPanel3.HoverBorderSize = 2;
            sabraPanel3.Location = new Point(20, 369);
            sabraPanel3.Margin = new Padding(20);
            sabraPanel3.Name = "sabraPanel3";
            sabraPanel3.Size = new Size(1577, 537);
            sabraPanel3.TabIndex = 6;
            // 
            // sabraLabel6
            // 
            sabraLabel6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel6.AutoSize = true;
            sabraLabel6.BackColor = Color.Transparent;
            sabraLabel6.Font = clsTheme.Font(10F);
            sabraLabel6.ForeColor = clsTheme.TextBody;
            sabraLabel6.Location = new Point(608, 79);
            sabraLabel6.Name = "sabraLabel6";
            sabraLabel6.RightToLeft = RightToLeft.Yes;
            sabraLabel6.Size = new Size(61, 32);
            sabraLabel6.TabIndex = 24;
            sabraLabel6.Text = "الكمية";
            sabraLabel6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxAmount
            // 
            stbxAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stbxAmount.BackColor = clsTheme.Surface;
            stbxAmount.BorderColor = clsTheme.TextDim;
            stbxAmount.Font = clsTheme.Font(10F);
            stbxAmount.ForeColor = clsTheme.TextBody;
            stbxAmount.Location = new Point(593, 114);
            stbxAmount.Name = "stbxAmount";
            stbxAmount.Padding = new Padding(10, 7, 25, 7);
            stbxAmount.Required = true;
            stbxAmount.RightToLeft = RightToLeft.Yes;
            stbxAmount.SelectedText = "";
            stbxAmount.SelectionLength = 0;
            stbxAmount.SelectionStart = 0;
            stbxAmount.Size = new Size(96, 47);
            stbxAmount.TabIndex = 23;
            stbxAmount.TextAlign = HorizontalAlignment.Center;
            stbxAmount.Texts = "";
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
            dgvPurchaseOrderDetails.ButtonBackColor = clsTheme.Surface;
            dgvPurchaseOrderDetails.ButtonForeColor = clsTheme.SlateMid;
            dgvPurchaseOrderDetails.ButtonHoverColor = clsTheme.PrimaryTint;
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
            dgvPurchaseOrderDetails.Location = new Point(21, 188);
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
            dgvPurchaseOrderDetails.Size = new Size(1527, 274);
            dgvPurchaseOrderDetails.TabIndex = 22;
            // 
            // lblTotalPriceOfPurchaseOrders
            // 
            lblTotalPriceOfPurchaseOrders.BackColor = Color.Transparent;
            lblTotalPriceOfPurchaseOrders.Font = clsTheme.FontBlack(12F, FontStyle.Bold);
            lblTotalPriceOfPurchaseOrders.ForeColor = clsTheme.AccentRoyal;
            lblTotalPriceOfPurchaseOrders.Location = new Point(27, 465);
            lblTotalPriceOfPurchaseOrders.Name = "lblTotalPriceOfPurchaseOrders";
            lblTotalPriceOfPurchaseOrders.RightToLeft = RightToLeft.Yes;
            lblTotalPriceOfPurchaseOrders.Size = new Size(184, 51);
            lblTotalPriceOfPurchaseOrders.TabIndex = 21;
            lblTotalPriceOfPurchaseOrders.Text = "الإجمالي: 1,720 ج";
            lblTotalPriceOfPurchaseOrders.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = clsTheme.AccentRoyal;
            btnSearch.BorderColor = clsTheme.AccentDodger;
            btnSearch.BorderRadius = 10;
            btnSearch.BorderSize = 0;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnSearch.ForeColor = clsTheme.Surface;
            btnSearch.HoverColor = clsTheme.AccentSoft;
            btnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnSearch.IconColor = clsTheme.Surface;
            btnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSearch.IconSize = 30;
            btnSearch.ImageAlign = ContentAlignment.MiddleRight;
            btnSearch.Location = new Point(392, 114);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = clsTheme.AccentRoyal;
            btnSearch.Size = new Size(149, 47);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "بحث";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // stbxAddPart
            // 
            stbxAddPart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stbxAddPart.BackColor = clsTheme.Surface;
            stbxAddPart.BorderColor = clsTheme.TextDim;
            stbxAddPart.Font = clsTheme.Font(10F);
            stbxAddPart.ForeColor = clsTheme.TextBody;
            stbxAddPart.Location = new Point(764, 114);
            stbxAddPart.Name = "stbxAddPart";
            stbxAddPart.Padding = new Padding(10, 7, 25, 7);
            stbxAddPart.PlaceholderText = "أبحث بأسم أو باركود";
            stbxAddPart.Required = true;
            stbxAddPart.RightToLeft = RightToLeft.Yes;
            stbxAddPart.SelectedText = "";
            stbxAddPart.SelectionLength = 0;
            stbxAddPart.SelectionStart = 0;
            stbxAddPart.Size = new Size(790, 47);
            stbxAddPart.TabIndex = 13;
            stbxAddPart.TextAlign = HorizontalAlignment.Center;
            stbxAddPart.Texts = "";
            stbxAddPart.Load += stbxAddPart_Load;
            // 
            // sabraLabel10
            // 
            sabraLabel10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel10.AutoSize = true;
            sabraLabel10.BackColor = Color.Transparent;
            sabraLabel10.Font = clsTheme.Font(10F);
            sabraLabel10.ForeColor = clsTheme.TextBody;
            sabraLabel10.Location = new Point(1444, 79);
            sabraLabel10.Name = "sabraLabel10";
            sabraLabel10.RightToLeft = RightToLeft.Yes;
            sabraLabel10.Size = new Size(106, 32);
            sabraLabel10.TabIndex = 12;
            sabraLabel10.Text = "إضافة قعطة";
            sabraLabel10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = clsTheme.BorderGray;
            panel2.Location = new Point(0, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(4181, 1);
            panel2.TabIndex = 5;
            // 
            // sabraLabel11
            // 
            sabraLabel11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel11.AutoSize = true;
            sabraLabel11.BackColor = Color.Transparent;
            sabraLabel11.Font = clsTheme.Font(10F, FontStyle.Bold);
            sabraLabel11.ForeColor = clsTheme.TextBody;
            sabraLabel11.Location = new Point(1420, 15);
            sabraLabel11.Name = "sabraLabel11";
            sabraLabel11.RightToLeft = RightToLeft.Yes;
            sabraLabel11.Size = new Size(133, 32);
            sabraLabel11.TabIndex = 4;
            sabraLabel11.Text = "القطع المطلوبة";
            sabraLabel11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // spnlLastPanel
            // 
            spnlLastPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            spnlLastPanel.BackColor = clsTheme.Surface;
            spnlLastPanel.BorderColor = clsTheme.TextDim;
            spnlLastPanel.BorderRadius = 15;
            spnlLastPanel.BorderSize = 1;
            spnlLastPanel.Controls.Add(sbtnSaveAndSent);
            spnlLastPanel.Controls.Add(btnCancel);
            spnlLastPanel.Controls.Add(btnSaveAsDraft);
            spnlLastPanel.EnableHover = true;
            spnlLastPanel.ForeColor = clsTheme.TextStrong;
            spnlLastPanel.GradientAngle = 90F;
            spnlLastPanel.GradientBottomColor = clsTheme.Surface;
            spnlLastPanel.GradientTopColor = clsTheme.Surface;
            spnlLastPanel.HoverBackColor = clsTheme.Surface;
            spnlLastPanel.HoverBorderColor = clsTheme.TextStrong;
            spnlLastPanel.HoverBorderSize = 2;
            spnlLastPanel.Location = new Point(13, 1222);
            spnlLastPanel.Name = "spnlLastPanel";
            spnlLastPanel.Size = new Size(1587, 122);
            spnlLastPanel.TabIndex = 7;
            // 
            // sbtnSaveAndSent
            // 
            sbtnSaveAndSent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sbtnSaveAndSent.BackColor = clsTheme.Success;
            sbtnSaveAndSent.BorderColor = clsTheme.AccentDodger;
            sbtnSaveAndSent.BorderRadius = 20;
            sbtnSaveAndSent.BorderSize = 0;
            sbtnSaveAndSent.FlatAppearance.BorderSize = 0;
            sbtnSaveAndSent.FlatStyle = FlatStyle.Flat;
            sbtnSaveAndSent.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnSaveAndSent.ForeColor = clsTheme.Surface;
            sbtnSaveAndSent.HoverColor = clsTheme.SuccessDeep;
            sbtnSaveAndSent.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            sbtnSaveAndSent.IconColor = clsTheme.SurfaceCream;
            sbtnSaveAndSent.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnSaveAndSent.IconSize = 30;
            sbtnSaveAndSent.ImageAlign = ContentAlignment.MiddleRight;
            sbtnSaveAndSent.Location = new Point(1353, 18);
            sbtnSaveAndSent.Name = "sbtnSaveAndSent";
            sbtnSaveAndSent.NormalColor = clsTheme.Success;
            sbtnSaveAndSent.Padding = new Padding(10, 0, 10, 0);
            sbtnSaveAndSent.Size = new Size(218, 78);
            sbtnSaveAndSent.TabIndex = 22;
            sbtnSaveAndSent.Text = "حفظ وإرسال";
            sbtnSaveAndSent.TextAlign = ContentAlignment.MiddleLeft;
            sbtnSaveAndSent.UseVisualStyleBackColor = false;
            sbtnSaveAndSent.Click += btnSaveAndSent_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = clsTheme.DangerDeep;
            btnCancel.BorderColor = clsTheme.AccentDodger;
            btnCancel.BorderRadius = 20;
            btnCancel.BorderSize = 0;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnCancel.ForeColor = clsTheme.Surface;
            btnCancel.HoverColor = Color.Crimson;
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            btnCancel.IconColor = clsTheme.SurfaceCream;
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 30;
            btnCancel.ImageAlign = ContentAlignment.MiddleRight;
            btnCancel.Location = new Point(928, 28);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = clsTheme.DangerDeep;
            btnCancel.Padding = new Padding(10, 0, 10, 0);
            btnCancel.Size = new Size(169, 59);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSaveAsDraft
            // 
            btnSaveAsDraft.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveAsDraft.BackColor = clsTheme.AccentRoyal;
            btnSaveAsDraft.BorderColor = clsTheme.AccentDodger;
            btnSaveAsDraft.BorderRadius = 20;
            btnSaveAsDraft.BorderSize = 0;
            btnSaveAsDraft.FlatAppearance.BorderSize = 0;
            btnSaveAsDraft.FlatStyle = FlatStyle.Flat;
            btnSaveAsDraft.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnSaveAsDraft.ForeColor = clsTheme.Surface;
            btnSaveAsDraft.HoverColor = clsTheme.AccentDodger;
            btnSaveAsDraft.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            btnSaveAsDraft.IconColor = clsTheme.SurfaceCream;
            btnSaveAsDraft.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSaveAsDraft.IconSize = 30;
            btnSaveAsDraft.ImageAlign = ContentAlignment.MiddleRight;
            btnSaveAsDraft.Location = new Point(1116, 18);
            btnSaveAsDraft.Name = "btnSaveAsDraft";
            btnSaveAsDraft.NormalColor = clsTheme.AccentRoyal;
            btnSaveAsDraft.Padding = new Padding(10, 0, 10, 0);
            btnSaveAsDraft.Size = new Size(218, 78);
            btnSaveAsDraft.TabIndex = 17;
            btnSaveAsDraft.Text = "حفظ مسودة";
            btnSaveAsDraft.TextAlign = ContentAlignment.MiddleLeft;
            btnSaveAsDraft.UseVisualStyleBackColor = false;
            btnSaveAsDraft.Click += btnSaveAsDraft_Click;
            // 
            // pnlNotesPanel
            // 
            pnlNotesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlNotesPanel.BackColor = clsTheme.Surface;
            pnlNotesPanel.BorderColor = clsTheme.TextDim;
            pnlNotesPanel.BorderRadius = 15;
            pnlNotesPanel.BorderSize = 0;
            pnlNotesPanel.Controls.Add(stbxNotes);
            pnlNotesPanel.Controls.Add(sabraLabel2);
            pnlNotesPanel.EnableHover = true;
            pnlNotesPanel.ForeColor = clsTheme.TextStrong;
            pnlNotesPanel.GradientAngle = 90F;
            pnlNotesPanel.GradientBottomColor = clsTheme.Surface;
            pnlNotesPanel.GradientTopColor = clsTheme.Surface;
            pnlNotesPanel.HoverBackColor = clsTheme.Surface;
            pnlNotesPanel.HoverBorderColor = clsTheme.TextDim;
            pnlNotesPanel.HoverBorderSize = 2;
            pnlNotesPanel.Location = new Point(20, 929);
            pnlNotesPanel.Margin = new Padding(3, 30, 3, 30);
            pnlNotesPanel.Name = "pnlNotesPanel";
            pnlNotesPanel.Size = new Size(1574, 260);
            pnlNotesPanel.TabIndex = 8;
            // 
            // stbxNotes
            // 
            stbxNotes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stbxNotes.AutoScroll = true;
            stbxNotes.BackColor = clsTheme.Surface;
            stbxNotes.BorderColor = clsTheme.TextDim;
            stbxNotes.Font = clsTheme.Font(10F);
            stbxNotes.ForeColor = clsTheme.TextBody;
            stbxNotes.Location = new Point(29, 56);
            stbxNotes.Multiline = true;
            stbxNotes.Name = "stbxNotes";
            stbxNotes.Padding = new Padding(10, 7, 25, 7);
            stbxNotes.RightToLeft = RightToLeft.Yes;
            stbxNotes.SelectedText = "";
            stbxNotes.SelectionLength = 0;
            stbxNotes.SelectionStart = 0;
            stbxNotes.Size = new Size(1525, 147);
            stbxNotes.TabIndex = 14;
            stbxNotes.Texts = "";
            stbxNotes.Load += stbxNotes_Load;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(10F, FontStyle.Bold);
            sabraLabel2.ForeColor = clsTheme.TextBody;
            sabraLabel2.Location = new Point(1457, 21);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(93, 32);
            sabraLabel2.TabIndex = 5;
            sabraLabel2.Text = "مـــلاحظات";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucNewPurchaseOrder
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoSize = true;
            Controls.Add(spnlLastPanel);
            Controls.Add(pnlNotesPanel);
            Controls.Add(sabraPanel3);
            Controls.Add(sabraPanel2);
            Controls.Add(sabraPanel1);
            MinimumSize = new Size(900, 1420);
            Name = "ucNewPurchaseOrder";
            Size = new Size(1607, 1420);
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            sabraPanel3.ResumeLayout(false);
            sabraPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrderDetails).EndInit();
            spnlLastPanel.ResumeLayout(false);
            pnlNotesPanel.ResumeLayout(false);
            pnlNotesPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private FontAwesome.Sharp.IconButton addSupplier;
        private SabraLabel sabraLabel7;
        private SabraLabel sabraLabel5;
        private SabraComboBox scbxSupplier;
        private Panel panel1;
        private SabraLabel slblBasicInfoTitle;
        private SabraPanel sabraPanel2;
        private SabraButton scbtnDeleteInvoice;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblNewPurchaseOrderNumber;
        private SabraLabel lblNewPurchaseOrderNumber2;
        private SabraLabel slblResponsibleEmployee;
        private SabraLabel sabraLabel3;
        private SabraDateTimePicker dtpPurchaseOrderDate;
        private SabraLabel sabraLabel1;
        private SabraPanel sabraPanel3;
        private SabraLabel sabraLabel10;
        private Panel panel2;
        private SabraLabel sabraLabel11;
        private SabraTextBox stbxAddPart;
        private SabraLabel lblTotalPriceOfPurchaseOrders;
        private SabraButton btnSearch;
        private SabraButton btnSaveAsDraft;
        private SabraButton btnCancel;
        private SabraPanel pnlNotesPanel;
        private SabraTextBox stbxNotes;
        private SabraLabel sabraLabel2;
        private SabraButton sbtnSaveAndSent;
        private SabraPanel spnlLastPanel;
        private SabraDataGridView dgvPurchaseOrderDetails;
        private SabraLabel sabraLabel6;
        private SabraTextBox stbxAmount;
    }
}
