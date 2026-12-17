namespace SabraForSpareParts.Screens
{
    partial class ucNewInvoice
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
            scbtnDeleteInvoice = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lblInvoiceNumber = new SabraLabel();
            spnlCustomer = new SabraPanel();
            sabraLabel3 = new SabraLabel();
            sabraDateTimePicker1 = new SabraDateTimePicker();
            slblCustomerNameAndCreditLimit = new SabraLabel();
            sabraLabel2 = new SabraLabel();
            stxbCustomer = new SabraTextBox();
            sabraLabel1 = new SabraLabel();
            scbxBrand = new SabraComboBox();
            btnAddNewCastomer = new SabraButton();
            sabraPanel2 = new SabraPanel();
            stbnAddToInvoice = new SabraButton();
            sabraNumericUpDownPrice = new SabraNumericUpDown();
            sabraLabel6 = new SabraLabel();
            sabraNumericUpDownAmount = new SabraNumericUpDown();
            sabraLabel5 = new SabraLabel();
            sabraLabel4 = new SabraLabel();
            stxbPartName = new SabraTextBox();
            sabraPanel3 = new SabraPanel();
            panel4 = new Panel();
            btnMixed = new SabraButton();
            btnCredit = new SabraButton();
            btnTransfer = new SabraButton();
            btnCash = new SabraButton();
            slblNetTotal = new SabraLabel();
            lblDiscount = new SabraLabel();
            lblItemsTotal = new SabraLabel();
            sbtnCancelSaving = new SabraButton();
            sbtnSave = new SabraButton();
            sbtnSaveAndAdd = new SabraButton();
            numUpDownGlobalDiscount = new SabraNumericUpDown();
            sabraLabel13 = new SabraLabel();
            lblRemaing = new SabraLabel();
            panel2 = new Panel();
            sabraNumericUpDownِAmountPaid = new SabraNumericUpDown();
            sabraLabel11 = new SabraLabel();
            panel3 = new Panel();
            sabraLabel10 = new SabraLabel();
            sabraLabel9 = new SabraLabel();
            panel1 = new Panel();
            sabraLabel8 = new SabraLabel();
            sabraLabel7 = new SabraLabel();
            dgvInvoice = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            spnlCustomer.SuspendLayout();
            sabraPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownAmount).BeginInit();
            sabraPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownGlobalDiscount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownِAmountPaid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoice).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(scbtnDeleteInvoice);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lblInvoiceNumber);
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
            sabraPanel1.TabIndex = 3;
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
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.MoneyBill1Wave;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1380, 23);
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
            slblTitleOfTopPanel.Location = new Point(1125, 8);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(249, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "فاتورة بيع جديدة";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInvoiceNumber.BackColor = Color.Transparent;
            lblInvoiceNumber.Font = clsTheme.Font(12F);
            lblInvoiceNumber.ForeColor = SystemColors.WindowFrame;
            lblInvoiceNumber.Location = new Point(1012, 64);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.RightToLeft = RightToLeft.Yes;
            lblInvoiceNumber.Size = new Size(353, 37);
            lblInvoiceNumber.TabIndex = 16;
            lblInvoiceNumber.Text = " INV-1085  : رقم الفاتورة";
            lblInvoiceNumber.TextAlign = ContentAlignment.MiddleRight;
            lblInvoiceNumber.Click += lblInvoiceNumber_Click;
            // 
            // spnlCustomer
            // 
            spnlCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            spnlCustomer.BackColor = clsTheme.Surface;
            spnlCustomer.BorderColor = clsTheme.BorderGray;
            spnlCustomer.BorderRadius = 10;
            spnlCustomer.BorderSize = 1;
            spnlCustomer.Controls.Add(sabraLabel3);
            spnlCustomer.Controls.Add(sabraDateTimePicker1);
            spnlCustomer.Controls.Add(slblCustomerNameAndCreditLimit);
            spnlCustomer.Controls.Add(sabraLabel2);
            spnlCustomer.Controls.Add(stxbCustomer);
            spnlCustomer.Controls.Add(sabraLabel1);
            spnlCustomer.Controls.Add(scbxBrand);
            spnlCustomer.Controls.Add(btnAddNewCastomer);
            spnlCustomer.EnableHover = true;
            spnlCustomer.ForeColor = clsTheme.TextStrong;
            spnlCustomer.GradientAngle = 90F;
            spnlCustomer.GradientBottomColor = clsTheme.Surface;
            spnlCustomer.GradientTopColor = clsTheme.Surface;
            spnlCustomer.HoverBackColor = clsTheme.SurfaceTint;
            spnlCustomer.HoverBorderColor = clsTheme.Primary;
            spnlCustomer.HoverBorderSize = 2;
            spnlCustomer.Location = new Point(10, 131);
            spnlCustomer.Margin = new Padding(20);
            spnlCustomer.Name = "spnlCustomer";
            spnlCustomer.Size = new Size(1477, 98);
            spnlCustomer.TabIndex = 13;
            // 
            // sabraLabel3
            // 
            sabraLabel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel3.AutoSize = true;
            sabraLabel3.BackColor = Color.Transparent;
            sabraLabel3.Font = clsTheme.Font(12F);
            sabraLabel3.ForeColor = SystemColors.WindowText;
            sabraLabel3.Location = new Point(306, 30);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(65, 37);
            sabraLabel3.TabIndex = 22;
            sabraLabel3.Text = "التاريخ";
            sabraLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraDateTimePicker1
            // 
            sabraDateTimePicker1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraDateTimePicker1.BackColor = Color.Transparent;
            sabraDateTimePicker1.BorderColor = clsTheme.BorderSoft;
            sabraDateTimePicker1.BorderRadius = 12;
            sabraDateTimePicker1.BorderSize = 1;
            sabraDateTimePicker1.Checked = true;
            sabraDateTimePicker1.DateFormat = "dddd، dd MMMM yyyy";
            sabraDateTimePicker1.FocusedBorderColor = clsTheme.AccentBlue;
            sabraDateTimePicker1.Font = clsTheme.Font(10F);
            sabraDateTimePicker1.Location = new Point(16, 27);
            sabraDateTimePicker1.MinimumSize = new Size(180, 45);
            sabraDateTimePicker1.Name = "sabraDateTimePicker1";
            sabraDateTimePicker1.RightToLeft = RightToLeft.Yes;
            sabraDateTimePicker1.ShowCheckBox = false;
            sabraDateTimePicker1.Size = new Size(275, 45);
            sabraDateTimePicker1.SkinColor = clsTheme.Surface;
            sabraDateTimePicker1.TabIndex = 21;
            sabraDateTimePicker1.TextColor = clsTheme.TextBodyDim;
            sabraDateTimePicker1.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            sabraDateTimePicker1.Load += sabraDateTimePicker1_Load;
            // 
            // slblCustomerNameAndCreditLimit
            // 
            slblCustomerNameAndCreditLimit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            slblCustomerNameAndCreditLimit.AutoSize = true;
            slblCustomerNameAndCreditLimit.BackColor = clsTheme.SuccessTint;
            slblCustomerNameAndCreditLimit.BorderColor = clsTheme.Success;
            slblCustomerNameAndCreditLimit.BorderRadius = 20;
            slblCustomerNameAndCreditLimit.BorderSize = 1;
            slblCustomerNameAndCreditLimit.Font = clsTheme.Font(15F);
            slblCustomerNameAndCreditLimit.ForeColor = clsTheme.Success;
            slblCustomerNameAndCreditLimit.Location = new Point(508, 24);
            slblCustomerNameAndCreditLimit.Name = "slblCustomerNameAndCreditLimit";
            slblCustomerNameAndCreditLimit.RightToLeft = RightToLeft.Yes;
            slblCustomerNameAndCreditLimit.Size = new Size(375, 47);
            slblCustomerNameAndCreditLimit.TabIndex = 14;
            slblCustomerNameAndCreditLimit.Text = "ورشة النيل — حد ائتماني: 10,000 ج";
            slblCustomerNameAndCreditLimit.TextAlign = ContentAlignment.MiddleCenter;
            slblCustomerNameAndCreditLimit.Click += slblCustomerNameAndCreditLimit_Click;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(12F);
            sabraLabel2.ForeColor = SystemColors.WindowText;
            sabraLabel2.Location = new Point(1362, 30);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(75, 37);
            sabraLabel2.TabIndex = 20;
            sabraLabel2.Text = "العميل";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stxbCustomer
            // 
            stxbCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbCustomer.BackColor = clsTheme.SurfaceSoft;
            stxbCustomer.BorderRadius = 15;
            stxbCustomer.BorderSize = 3;
            stxbCustomer.Font = clsTheme.Font(15F);
            stxbCustomer.ForeColor = clsTheme.TextBody;
            stxbCustomer.Location = new Point(1047, 25);
            stxbCustomer.Name = "stxbCustomer";
            stxbCustomer.Padding = new Padding(10, 7, 25, 7);
            stxbCustomer.PlaceholderText = "ابحث باسم أو تليفون";
            stxbCustomer.RightToLeft = RightToLeft.Yes;
            stxbCustomer.SelectedText = "";
            stxbCustomer.SelectionLength = 0;
            stxbCustomer.SelectionStart = 0;
            stxbCustomer.Size = new Size(312, 62);
            stxbCustomer.TabIndex = 19;
            stxbCustomer.TabStop = false;
            stxbCustomer.Texts = "";
            stxbCustomer.TextChanged += stxbCustomer_TextChanged;
            // 
            // sabraLabel1
            // 
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(10F);
            sabraLabel1.ForeColor = clsTheme.TextBody;
            sabraLabel1.Location = new Point(0, 0);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(120, 32);
            sabraLabel1.TabIndex = 23;
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // scbxBrand
            // 
            scbxBrand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbxBrand.BackColor = clsTheme.SurfaceSoft;
            scbxBrand.DrawMode = DrawMode.OwnerDrawFixed;
            scbxBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            scbxBrand.FlatStyle = FlatStyle.Flat;
            scbxBrand.Font = clsTheme.Font(10F);
            scbxBrand.ForeColor = clsTheme.TextBody;
            scbxBrand.FormattingEnabled = true;
            scbxBrand.ItemHeight = 30;
            scbxBrand.Items.AddRange(new object[] { "Toyota", "Kia", "Hyundai" });
            scbxBrand.Location = new Point(1097, 32);
            scbxBrand.Name = "scbxBrand";
            scbxBrand.RightToLeft = RightToLeft.Yes;
            scbxBrand.Size = new Size(182, 36);
            scbxBrand.TabIndex = 13;
            // 
            // btnAddNewCastomer
            // 
            btnAddNewCastomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNewCastomer.BackColor = clsTheme.Surface;
            btnAddNewCastomer.BorderColor = clsTheme.TextDim;
            btnAddNewCastomer.BorderRadius = 20;
            btnAddNewCastomer.BorderSize = 1;
            btnAddNewCastomer.FlatAppearance.BorderSize = 0;
            btnAddNewCastomer.FlatStyle = FlatStyle.Flat;
            btnAddNewCastomer.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnAddNewCastomer.ForeColor = clsTheme.TextDim;
            btnAddNewCastomer.HoverColor = clsTheme.AccentSoft;
            btnAddNewCastomer.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnAddNewCastomer.IconColor = clsTheme.TextStrong;
            btnAddNewCastomer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAddNewCastomer.IconSize = 30;
            btnAddNewCastomer.ImageAlign = ContentAlignment.MiddleRight;
            btnAddNewCastomer.Location = new Point(912, 27);
            btnAddNewCastomer.Name = "btnAddNewCastomer";
            btnAddNewCastomer.NormalColor = clsTheme.Surface;
            btnAddNewCastomer.Size = new Size(129, 43);
            btnAddNewCastomer.TabIndex = 15;
            btnAddNewCastomer.Text = "عميل جديد";
            btnAddNewCastomer.TextAlign = ContentAlignment.MiddleLeft;
            btnAddNewCastomer.UseVisualStyleBackColor = false;
            btnAddNewCastomer.Click += btnAddNewCastomer_Click;
            // 
            // sabraPanel2
            // 
            sabraPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel2.BackColor = SystemColors.Window;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 10;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(stbnAddToInvoice);
            sabraPanel2.Controls.Add(sabraNumericUpDownPrice);
            sabraPanel2.Controls.Add(sabraLabel6);
            sabraPanel2.Controls.Add(sabraNumericUpDownAmount);
            sabraPanel2.Controls.Add(sabraLabel5);
            sabraPanel2.Controls.Add(sabraLabel4);
            sabraPanel2.Controls.Add(stxbPartName);
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(10, 246);
            sabraPanel2.Margin = new Padding(20);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(1477, 98);
            sabraPanel2.TabIndex = 23;
            // 
            // stbnAddToInvoice
            // 
            stbnAddToInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stbnAddToInvoice.BackColor = clsTheme.AccentRoyal;
            stbnAddToInvoice.BorderColor = clsTheme.TextDim;
            stbnAddToInvoice.BorderRadius = 20;
            stbnAddToInvoice.BorderSize = 1;
            stbnAddToInvoice.FlatAppearance.BorderSize = 0;
            stbnAddToInvoice.FlatStyle = FlatStyle.Flat;
            stbnAddToInvoice.Font = clsTheme.Font(10F, FontStyle.Bold);
            stbnAddToInvoice.ForeColor = clsTheme.Surface;
            stbnAddToInvoice.HoverColor = clsTheme.AccentSoft;
            stbnAddToInvoice.IconChar = FontAwesome.Sharp.IconChar.Add;
            stbnAddToInvoice.IconColor = clsTheme.Surface;
            stbnAddToInvoice.IconFont = FontAwesome.Sharp.IconFont.Auto;
            stbnAddToInvoice.IconSize = 30;
            stbnAddToInvoice.ImageAlign = ContentAlignment.MiddleRight;
            stbnAddToInvoice.Location = new Point(208, 26);
            stbnAddToInvoice.Name = "stbnAddToInvoice";
            stbnAddToInvoice.NormalColor = clsTheme.AccentRoyal;
            stbnAddToInvoice.Size = new Size(200, 43);
            stbnAddToInvoice.TabIndex = 27;
            stbnAddToInvoice.Text = "إضافة للفاتورة";
            stbnAddToInvoice.TextAlign = ContentAlignment.MiddleLeft;
            stbnAddToInvoice.UseVisualStyleBackColor = false;
            stbnAddToInvoice.Click += stbnAddToInvoice_Click;
            // 
            // sabraNumericUpDownPrice
            // 
            sabraNumericUpDownPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraNumericUpDownPrice.BackColor = clsTheme.Surface;
            sabraNumericUpDownPrice.BorderColor = clsTheme.BorderLight;
            sabraNumericUpDownPrice.BorderFocusColor = clsTheme.AccentSky;
            sabraNumericUpDownPrice.Font = new Font("Segoe UI", 13.5F);
            sabraNumericUpDownPrice.ForeColor = clsTheme.TextBody;
            sabraNumericUpDownPrice.Location = new Point(430, 29);
            sabraNumericUpDownPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            sabraNumericUpDownPrice.Name = "sabraNumericUpDownPrice";
            sabraNumericUpDownPrice.Size = new Size(137, 37);
            sabraNumericUpDownPrice.TabIndex = 26;
            sabraNumericUpDownPrice.ValueChanged += sabraNumericUpDownPrice_ValueChanged;
            // 
            // sabraLabel6
            // 
            sabraLabel6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel6.AutoSize = true;
            sabraLabel6.BackColor = Color.Transparent;
            sabraLabel6.Font = clsTheme.Font(12F);
            sabraLabel6.ForeColor = SystemColors.WindowText;
            sabraLabel6.Location = new Point(573, 29);
            sabraLabel6.Name = "sabraLabel6";
            sabraLabel6.RightToLeft = RightToLeft.Yes;
            sabraLabel6.Size = new Size(97, 37);
            sabraLabel6.TabIndex = 25;
            sabraLabel6.Text = "سعر البيع ";
            sabraLabel6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraNumericUpDownAmount
            // 
            sabraNumericUpDownAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraNumericUpDownAmount.BackColor = clsTheme.Surface;
            sabraNumericUpDownAmount.BorderColor = clsTheme.BorderLight;
            sabraNumericUpDownAmount.BorderFocusColor = clsTheme.AccentSky;
            sabraNumericUpDownAmount.Font = new Font("Segoe UI", 13.5F);
            sabraNumericUpDownAmount.ForeColor = clsTheme.TextBody;
            sabraNumericUpDownAmount.Location = new Point(698, 29);
            sabraNumericUpDownAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            sabraNumericUpDownAmount.Name = "sabraNumericUpDownAmount";
            sabraNumericUpDownAmount.Size = new Size(137, 37);
            sabraNumericUpDownAmount.TabIndex = 24;
            sabraNumericUpDownAmount.ValueChanged += sabraNumericUpDownAmount_ValueChanged;
            // 
            // sabraLabel5
            // 
            sabraLabel5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel5.AutoSize = true;
            sabraLabel5.BackColor = Color.Transparent;
            sabraLabel5.Font = clsTheme.Font(12F);
            sabraLabel5.ForeColor = SystemColors.WindowText;
            sabraLabel5.Location = new Point(841, 29);
            sabraLabel5.Name = "sabraLabel5";
            sabraLabel5.RightToLeft = RightToLeft.Yes;
            sabraLabel5.Size = new Size(85, 37);
            sabraLabel5.TabIndex = 23;
            sabraLabel5.Text = ": الكمية ";
            sabraLabel5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel4
            // 
            sabraLabel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel4.AutoSize = true;
            sabraLabel4.BackColor = Color.Transparent;
            sabraLabel4.Font = clsTheme.Font(12F);
            sabraLabel4.ForeColor = SystemColors.WindowText;
            sabraLabel4.Location = new Point(1305, 29);
            sabraLabel4.Name = "sabraLabel4";
            sabraLabel4.RightToLeft = RightToLeft.Yes;
            sabraLabel4.Size = new Size(132, 37);
            sabraLabel4.TabIndex = 22;
            sabraLabel4.Text = ": إضافة قطعة";
            sabraLabel4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stxbPartName
            // 
            stxbPartName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbPartName.BackColor = clsTheme.SurfaceSoft;
            stxbPartName.BorderRadius = 15;
            stxbPartName.BorderSize = 3;
            stxbPartName.Font = clsTheme.Font(15F);
            stxbPartName.ForeColor = clsTheme.TextBody;
            stxbPartName.Location = new Point(987, 22);
            stxbPartName.Name = "stxbPartName";
            stxbPartName.Padding = new Padding(10, 7, 25, 7);
            stxbPartName.PlaceholderText = "باركود أو سم أو رقم فني";
            stxbPartName.RightToLeft = RightToLeft.Yes;
            stxbPartName.SelectedText = "";
            stxbPartName.SelectionLength = 0;
            stxbPartName.SelectionStart = 0;
            stxbPartName.Size = new Size(312, 62);
            stxbPartName.TabIndex = 21;
            stxbPartName.TabStop = false;
            stxbPartName.Texts = "";
            stxbPartName.TextChanged += stxbPartName_TextChanged;
            // 
            // sabraPanel3
            // 
            sabraPanel3.AutoScroll = true;
            sabraPanel3.AutoScrollMargin = new Size(1, 0);
            sabraPanel3.AutoScrollMinSize = new Size(1, 0);
            sabraPanel3.BackColor = clsTheme.Surface;
            sabraPanel3.BorderColor = clsTheme.BorderGray;
            sabraPanel3.BorderRadius = 7;
            sabraPanel3.BorderSize = 1;
            sabraPanel3.Controls.Add(panel4);
            sabraPanel3.Controls.Add(btnMixed);
            sabraPanel3.Controls.Add(btnCredit);
            sabraPanel3.Controls.Add(btnTransfer);
            sabraPanel3.Controls.Add(btnCash);
            sabraPanel3.Controls.Add(slblNetTotal);
            sabraPanel3.Controls.Add(lblDiscount);
            sabraPanel3.Controls.Add(lblItemsTotal);
            sabraPanel3.Controls.Add(sbtnCancelSaving);
            sabraPanel3.Controls.Add(sbtnSave);
            sabraPanel3.Controls.Add(sbtnSaveAndAdd);
            sabraPanel3.Controls.Add(numUpDownGlobalDiscount);
            sabraPanel3.Controls.Add(sabraLabel13);
            sabraPanel3.Controls.Add(lblRemaing);
            sabraPanel3.Controls.Add(panel2);
            sabraPanel3.Controls.Add(sabraNumericUpDownِAmountPaid);
            sabraPanel3.Controls.Add(sabraLabel11);
            sabraPanel3.Controls.Add(panel3);
            sabraPanel3.Controls.Add(sabraLabel10);
            sabraPanel3.Controls.Add(sabraLabel9);
            sabraPanel3.Controls.Add(panel1);
            sabraPanel3.Controls.Add(sabraLabel8);
            sabraPanel3.Controls.Add(sabraLabel7);
            sabraPanel3.EnableHover = true;
            sabraPanel3.ForeColor = clsTheme.TextStrong;
            sabraPanel3.GradientAngle = 90F;
            sabraPanel3.GradientBottomColor = clsTheme.Surface;
            sabraPanel3.GradientTopColor = clsTheme.Surface;
            sabraPanel3.HoverBackColor = clsTheme.Surface;
            sabraPanel3.HoverBorderColor = clsTheme.Surface;
            sabraPanel3.HoverBorderSize = 0;
            sabraPanel3.Location = new Point(6, 376);
            sabraPanel3.Margin = new Padding(0);
            sabraPanel3.Name = "sabraPanel3";
            sabraPanel3.Size = new Size(440, 799);
            sabraPanel3.TabIndex = 28;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = clsTheme.BorderGray;
            panel4.Location = new Point(1, 900);
            panel4.Name = "panel4";
            panel4.Size = new Size(415, 1);
            panel4.TabIndex = 50;
            // 
            // btnMixed
            // 
            btnMixed.BackColor = clsTheme.Surface;
            btnMixed.BorderColor = clsTheme.TextDim;
            btnMixed.BorderRadius = 20;
            btnMixed.BorderSize = 1;
            btnMixed.FlatAppearance.BorderSize = 0;
            btnMixed.FlatStyle = FlatStyle.Flat;
            btnMixed.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnMixed.ForeColor = clsTheme.TextDim;
            btnMixed.HoverColor = clsTheme.AccentSoft;
            btnMixed.IconChar = FontAwesome.Sharp.IconChar.None;
            btnMixed.IconColor = clsTheme.SurfaceCream;
            btnMixed.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMixed.IconSize = 30;
            btnMixed.ImageAlign = ContentAlignment.MiddleRight;
            btnMixed.Location = new Point(129, 306);
            btnMixed.Name = "btnMixed";
            btnMixed.NormalColor = clsTheme.Surface;
            btnMixed.Padding = new Padding(10, 0, 10, 0);
            btnMixed.Size = new Size(102, 41);
            btnMixed.TabIndex = 49;
            btnMixed.Text = "مختلط";
            btnMixed.TextAlign = ContentAlignment.TopCenter;
            btnMixed.UseVisualStyleBackColor = false;
            // 
            // btnCredit
            // 
            btnCredit.BackColor = clsTheme.Surface;
            btnCredit.BorderColor = clsTheme.TextDim;
            btnCredit.BorderRadius = 20;
            btnCredit.BorderSize = 1;
            btnCredit.FlatAppearance.BorderSize = 0;
            btnCredit.FlatStyle = FlatStyle.Flat;
            btnCredit.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnCredit.ForeColor = clsTheme.TextDim;
            btnCredit.HoverColor = clsTheme.AccentSoft;
            btnCredit.IconChar = FontAwesome.Sharp.IconChar.None;
            btnCredit.IconColor = clsTheme.SurfaceCream;
            btnCredit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCredit.IconSize = 30;
            btnCredit.ImageAlign = ContentAlignment.MiddleRight;
            btnCredit.Location = new Point(21, 247);
            btnCredit.Name = "btnCredit";
            btnCredit.NormalColor = clsTheme.Surface;
            btnCredit.Padding = new Padding(10, 0, 10, 0);
            btnCredit.Size = new Size(102, 41);
            btnCredit.TabIndex = 48;
            btnCredit.Text = "آجل";
            btnCredit.TextAlign = ContentAlignment.TopCenter;
            btnCredit.UseVisualStyleBackColor = false;
            btnCredit.Click += PaymentMethod_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = clsTheme.Surface;
            btnTransfer.BorderColor = clsTheme.TextDim;
            btnTransfer.BorderRadius = 20;
            btnTransfer.BorderSize = 1;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnTransfer.ForeColor = clsTheme.TextDim;
            btnTransfer.HoverColor = clsTheme.AccentSoft;
            btnTransfer.IconChar = FontAwesome.Sharp.IconChar.None;
            btnTransfer.IconColor = clsTheme.SurfaceCream;
            btnTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTransfer.IconSize = 30;
            btnTransfer.ImageAlign = ContentAlignment.MiddleRight;
            btnTransfer.Location = new Point(129, 247);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.NormalColor = clsTheme.Surface;
            btnTransfer.Padding = new Padding(10, 0, 10, 0);
            btnTransfer.Size = new Size(102, 41);
            btnTransfer.TabIndex = 47;
            btnTransfer.Text = "تحويل";
            btnTransfer.TextAlign = ContentAlignment.TopCenter;
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += PaymentMethod_Click;
            // 
            // btnCash
            // 
            btnCash.BackColor = clsTheme.Surface;
            btnCash.BorderColor = clsTheme.TextDim;
            btnCash.BorderRadius = 20;
            btnCash.BorderSize = 1;
            btnCash.FlatAppearance.BorderSize = 0;
            btnCash.FlatStyle = FlatStyle.Flat;
            btnCash.Font = clsTheme.Font(10F, FontStyle.Bold);
            btnCash.ForeColor = clsTheme.TextDim;
            btnCash.HoverColor = clsTheme.AccentSoft;
            btnCash.IconChar = FontAwesome.Sharp.IconChar.None;
            btnCash.IconColor = clsTheme.SurfaceCream;
            btnCash.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCash.IconSize = 30;
            btnCash.ImageAlign = ContentAlignment.MiddleRight;
            btnCash.Location = new Point(237, 247);
            btnCash.Name = "btnCash";
            btnCash.NormalColor = clsTheme.Surface;
            btnCash.Padding = new Padding(10, 0, 10, 0);
            btnCash.Size = new Size(102, 41);
            btnCash.TabIndex = 46;
            btnCash.Text = "كاش";
            btnCash.TextAlign = ContentAlignment.TopCenter;
            btnCash.UseVisualStyleBackColor = false;
            btnCash.Click += PaymentMethod_Click;
            // 
            // slblNetTotal
            // 
            slblNetTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblNetTotal.AutoSize = true;
            slblNetTotal.BackColor = Color.Transparent;
            slblNetTotal.Font = clsTheme.Font(12F, FontStyle.Bold);
            slblNetTotal.ForeColor = SystemColors.WindowText;
            slblNetTotal.Location = new Point(37, 141);
            slblNetTotal.Name = "slblNetTotal";
            slblNetTotal.RightToLeft = RightToLeft.Yes;
            slblNetTotal.Size = new Size(91, 37);
            slblNetTotal.TabIndex = 45;
            slblNetTotal.Text = ": الصافي";
            slblNetTotal.TextAlign = ContentAlignment.MiddleRight;
            slblNetTotal.Click += PaymentMethod_Click;
            // 
            // lblDiscount
            // 
            lblDiscount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiscount.AutoSize = true;
            lblDiscount.BackColor = Color.Transparent;
            lblDiscount.Font = clsTheme.Font(12F);
            lblDiscount.ForeColor = clsTheme.DangerBright;
            lblDiscount.Location = new Point(37, 74);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.RightToLeft = RightToLeft.Yes;
            lblDiscount.Size = new Size(137, 37);
            lblDiscount.TabIndex = 44;
            lblDiscount.Text = ": إجمالي القطع";
            lblDiscount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblItemsTotal
            // 
            lblItemsTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblItemsTotal.AutoSize = true;
            lblItemsTotal.BackColor = Color.Transparent;
            lblItemsTotal.Font = clsTheme.Font(12F);
            lblItemsTotal.ForeColor = SystemColors.WindowFrame;
            lblItemsTotal.Location = new Point(37, 26);
            lblItemsTotal.Name = "lblItemsTotal";
            lblItemsTotal.RightToLeft = RightToLeft.Yes;
            lblItemsTotal.Size = new Size(55, 37);
            lblItemsTotal.TabIndex = 43;
            lblItemsTotal.Text = "ج 50";
            lblItemsTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sbtnCancelSaving
            // 
            sbtnCancelSaving.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sbtnCancelSaving.BackColor = clsTheme.Surface;
            sbtnCancelSaving.BorderColor = SystemColors.ControlLight;
            sbtnCancelSaving.BorderRadius = 20;
            sbtnCancelSaving.BorderSize = 3;
            sbtnCancelSaving.FlatAppearance.BorderSize = 0;
            sbtnCancelSaving.FlatStyle = FlatStyle.Flat;
            sbtnCancelSaving.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnCancelSaving.ForeColor = SystemColors.ControlDarkDark;
            sbtnCancelSaving.HoverColor = clsTheme.AccentSoft;
            sbtnCancelSaving.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            sbtnCancelSaving.IconColor = SystemColors.ControlDarkDark;
            sbtnCancelSaving.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnCancelSaving.IconSize = 30;
            sbtnCancelSaving.ImageAlign = ContentAlignment.MiddleRight;
            sbtnCancelSaving.Location = new Point(110, 833);
            sbtnCancelSaving.Margin = new Padding(60);
            sbtnCancelSaving.Name = "sbtnCancelSaving";
            sbtnCancelSaving.NormalColor = clsTheme.Surface;
            sbtnCancelSaving.Padding = new Padding(10, 0, 10, 0);
            sbtnCancelSaving.Size = new Size(164, 41);
            sbtnCancelSaving.TabIndex = 42;
            sbtnCancelSaving.Text = "إلغـــاء";
            sbtnCancelSaving.UseVisualStyleBackColor = false;
            sbtnCancelSaving.Click += sbtnCancelSaving_Click;
            // 
            // sbtnSave
            // 
            sbtnSave.BackColor = clsTheme.Success;
            sbtnSave.BorderColor = clsTheme.AccentDodger;
            sbtnSave.BorderRadius = 20;
            sbtnSave.BorderSize = 0;
            sbtnSave.FlatAppearance.BorderSize = 0;
            sbtnSave.FlatStyle = FlatStyle.Flat;
            sbtnSave.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnSave.ForeColor = clsTheme.Surface;
            sbtnSave.HoverColor = clsTheme.AccentSoft;
            sbtnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            sbtnSave.IconColor = clsTheme.SurfaceCream;
            sbtnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnSave.IconSize = 30;
            sbtnSave.ImageAlign = ContentAlignment.MiddleRight;
            sbtnSave.Location = new Point(73, 657);
            sbtnSave.Name = "sbtnSave";
            sbtnSave.NormalColor = clsTheme.Success;
            sbtnSave.Padding = new Padding(10, 0, 10, 0);
            sbtnSave.Size = new Size(235, 58);
            sbtnSave.TabIndex = 41;
            sbtnSave.Text = "حفظ الفاتورة";
            sbtnSave.UseVisualStyleBackColor = false;
            sbtnSave.Click += sbtnSave_Click;
            // 
            // sbtnSaveAndAdd
            // 
            sbtnSaveAndAdd.BackColor = clsTheme.AccentRoyal;
            sbtnSaveAndAdd.BorderColor = clsTheme.AccentDodger;
            sbtnSaveAndAdd.BorderRadius = 14;
            sbtnSaveAndAdd.BorderSize = 0;
            sbtnSaveAndAdd.FlatAppearance.BorderSize = 0;
            sbtnSaveAndAdd.FlatStyle = FlatStyle.Flat;
            sbtnSaveAndAdd.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnSaveAndAdd.ForeColor = clsTheme.Surface;
            sbtnSaveAndAdd.HoverColor = clsTheme.AccentSoft;
            sbtnSaveAndAdd.IconChar = FontAwesome.Sharp.IconChar.ArrowRotateLeft;
            sbtnSaveAndAdd.IconColor = clsTheme.Surface;
            sbtnSaveAndAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnSaveAndAdd.ImageAlign = ContentAlignment.MiddleRight;
            sbtnSaveAndAdd.Location = new Point(73, 741);
            sbtnSaveAndAdd.Name = "sbtnSaveAndAdd";
            sbtnSaveAndAdd.NormalColor = clsTheme.AccentRoyal;
            sbtnSaveAndAdd.Size = new Size(235, 59);
            sbtnSaveAndAdd.TabIndex = 40;
            sbtnSaveAndAdd.Text = "حفظ و طباعة الفاتورة";
            sbtnSaveAndAdd.TextAlign = ContentAlignment.MiddleLeft;
            sbtnSaveAndAdd.UseVisualStyleBackColor = false;
            sbtnSaveAndAdd.Click += sbtnSaveAndAdd_Click;
            // 
            // numUpDownGlobalDiscount
            // 
            numUpDownGlobalDiscount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numUpDownGlobalDiscount.BackColor = clsTheme.Surface;
            numUpDownGlobalDiscount.BorderColor = clsTheme.BorderLight;
            numUpDownGlobalDiscount.BorderFocusColor = clsTheme.AccentSky;
            numUpDownGlobalDiscount.Font = new Font("Segoe UI", 13.5F);
            numUpDownGlobalDiscount.ForeColor = clsTheme.TextBody;
            numUpDownGlobalDiscount.Location = new Point(62, 586);
            numUpDownGlobalDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numUpDownGlobalDiscount.Name = "numUpDownGlobalDiscount";
            numUpDownGlobalDiscount.Size = new Size(285, 37);
            numUpDownGlobalDiscount.TabIndex = 36;
            numUpDownGlobalDiscount.ValueChanged += numUpDownGlobalDiscount_ValueChanged;
            // 
            // sabraLabel13
            // 
            sabraLabel13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel13.AutoSize = true;
            sabraLabel13.BackColor = Color.Transparent;
            sabraLabel13.Font = clsTheme.Font(10F);
            sabraLabel13.ForeColor = SystemColors.WindowFrame;
            sabraLabel13.Location = new Point(278, 540);
            sabraLabel13.Name = "sabraLabel13";
            sabraLabel13.RightToLeft = RightToLeft.Yes;
            sabraLabel13.Size = new Size(107, 32);
            sabraLabel13.TabIndex = 35;
            sabraLabel13.Text = ": خصم إجمالي";
            sabraLabel13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRemaing
            // 
            lblRemaing.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRemaing.BackColor = clsTheme.SuccessTint;
            lblRemaing.BorderColor = clsTheme.Success;
            lblRemaing.BorderRadius = 20;
            lblRemaing.BorderSize = 1;
            lblRemaing.Font = clsTheme.Font(15F);
            lblRemaing.ForeColor = clsTheme.Success;
            lblRemaing.Location = new Point(54, 479);
            lblRemaing.Name = "lblRemaing";
            lblRemaing.RightToLeft = RightToLeft.Yes;
            lblRemaing.Size = new Size(285, 48);
            lblRemaing.TabIndex = 34;
            lblRemaing.Text = "المتبقي:   ج";
            lblRemaing.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = clsTheme.BorderGray;
            panel2.Location = new Point(3, 190);
            panel2.Name = "panel2";
            panel2.Size = new Size(404, 1);
            panel2.TabIndex = 39;
            // 
            // sabraNumericUpDownِAmountPaid
            // 
            sabraNumericUpDownِAmountPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraNumericUpDownِAmountPaid.BackColor = clsTheme.Surface;
            sabraNumericUpDownِAmountPaid.BorderColor = clsTheme.BorderLight;
            sabraNumericUpDownِAmountPaid.BorderFocusColor = clsTheme.AccentSky;
            sabraNumericUpDownِAmountPaid.Font = new Font("Segoe UI", 13.5F);
            sabraNumericUpDownِAmountPaid.ForeColor = clsTheme.TextBody;
            sabraNumericUpDownِAmountPaid.Location = new Point(54, 427);
            sabraNumericUpDownِAmountPaid.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            sabraNumericUpDownِAmountPaid.Name = "sabraNumericUpDownِAmountPaid";
            sabraNumericUpDownِAmountPaid.Size = new Size(285, 37);
            sabraNumericUpDownِAmountPaid.TabIndex = 33;
            sabraNumericUpDownِAmountPaid.ValueChanged += sabraNumericUpDownِAmountPaid_ValueChanged;
            // 
            // sabraLabel11
            // 
            sabraLabel11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel11.AutoSize = true;
            sabraLabel11.BackColor = Color.Transparent;
            sabraLabel11.Font = clsTheme.Font(10F);
            sabraLabel11.ForeColor = SystemColors.WindowFrame;
            sabraLabel11.Location = new Point(258, 376);
            sabraLabel11.Name = "sabraLabel11";
            sabraLabel11.RightToLeft = RightToLeft.Yes;
            sabraLabel11.Size = new Size(127, 32);
            sabraLabel11.TabIndex = 32;
            sabraLabel11.Text = ": المبلغ المدفوع";
            sabraLabel11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = clsTheme.BorderGray;
            panel3.Location = new Point(1, 357);
            panel3.Name = "panel3";
            panel3.Size = new Size(415, 1);
            panel3.TabIndex = 31;
            // 
            // sabraLabel10
            // 
            sabraLabel10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel10.AutoSize = true;
            sabraLabel10.BackColor = Color.Transparent;
            sabraLabel10.Font = clsTheme.Font(10F);
            sabraLabel10.ForeColor = SystemColors.WindowFrame;
            sabraLabel10.Location = new Point(278, 212);
            sabraLabel10.Name = "sabraLabel10";
            sabraLabel10.RightToLeft = RightToLeft.Yes;
            sabraLabel10.Size = new Size(111, 32);
            sabraLabel10.TabIndex = 30;
            sabraLabel10.Text = ": طريقة الدفع";
            sabraLabel10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel9
            // 
            sabraLabel9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel9.AutoSize = true;
            sabraLabel9.BackColor = Color.Transparent;
            sabraLabel9.Font = clsTheme.Font(12F, FontStyle.Bold);
            sabraLabel9.ForeColor = SystemColors.WindowText;
            sabraLabel9.Location = new Point(298, 141);
            sabraLabel9.Name = "sabraLabel9";
            sabraLabel9.RightToLeft = RightToLeft.Yes;
            sabraLabel9.Size = new Size(91, 37);
            sabraLabel9.TabIndex = 29;
            sabraLabel9.Text = ": الصافي";
            sabraLabel9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = clsTheme.BorderGray;
            panel1.Location = new Point(4, 127);
            panel1.Name = "panel1";
            panel1.Size = new Size(415, 1);
            panel1.TabIndex = 28;
            // 
            // sabraLabel8
            // 
            sabraLabel8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel8.AutoSize = true;
            sabraLabel8.BackColor = Color.Transparent;
            sabraLabel8.Font = clsTheme.Font(12F);
            sabraLabel8.ForeColor = SystemColors.WindowFrame;
            sabraLabel8.Location = new Point(311, 74);
            sabraLabel8.Name = "sabraLabel8";
            sabraLabel8.RightToLeft = RightToLeft.Yes;
            sabraLabel8.Size = new Size(78, 37);
            sabraLabel8.TabIndex = 27;
            sabraLabel8.Text = ": الخصم";
            sabraLabel8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel7
            // 
            sabraLabel7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel7.AutoSize = true;
            sabraLabel7.BackColor = Color.Transparent;
            sabraLabel7.Font = clsTheme.Font(12F);
            sabraLabel7.ForeColor = SystemColors.WindowFrame;
            sabraLabel7.Location = new Point(260, 26);
            sabraLabel7.Name = "sabraLabel7";
            sabraLabel7.RightToLeft = RightToLeft.Yes;
            sabraLabel7.Size = new Size(137, 37);
            sabraLabel7.TabIndex = 26;
            sabraLabel7.Text = ": إجمالي القطع";
            sabraLabel7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvInvoice
            // 
            dgvInvoice.AllowUserToAddRows = false;
            dgvInvoice.AllowUserToDeleteRows = false;
            dgvInvoice.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvInvoice.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoice.BackgroundColor = clsTheme.Surface;
            dgvInvoice.BorderStyle = BorderStyle.None;
            dgvInvoice.ButtonBackColor = clsTheme.Surface;
            dgvInvoice.ButtonForeColor = clsTheme.SlateMid;
            dgvInvoice.ButtonHoverColor = clsTheme.PrimaryTint;
            dgvInvoice.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvInvoice.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvInvoice.DefaultCellStyle = dataGridViewCellStyle3;
            dgvInvoice.EditableCellBackColor = clsTheme.Surface;
            dgvInvoice.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvInvoice.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvInvoice.EnableHeadersVisualStyles = false;
            dgvInvoice.Font = clsTheme.Font(10F);
            dgvInvoice.GridColor = clsTheme.Border;
            dgvInvoice.GridLineCustomColor = clsTheme.Border;
            dgvInvoice.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvInvoice.HeaderForeColor = clsTheme.SlateStrong;
            dgvInvoice.HeaderHeight = 4;
            dgvInvoice.HoverBackColor = clsTheme.SlatePale;
            dgvInvoice.Location = new Point(462, 376);
            dgvInvoice.MultiSelect = false;
            dgvInvoice.Name = "dgvInvoice";
            dgvInvoice.ReadOnly = true;
            dgvInvoice.RightToLeft = RightToLeft.Yes;
            dgvInvoice.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvInvoice.RowBackColor = clsTheme.Surface;
            dgvInvoice.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvInvoice.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvInvoice.RowHeadersVisible = false;
            dgvInvoice.RowHeadersWidth = 51;
            dgvInvoice.RowTemplate.Height = 42;
            dgvInvoice.SelectionBackColor = clsTheme.PrimaryDark;
            dgvInvoice.SelectionForeColor = clsTheme.Surface;
            dgvInvoice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoice.Size = new Size(1025, 1555);
            dgvInvoice.TabIndex = 29;
            dgvInvoice.CellContentClick += dgvInvoice_CellContentClick;
            // 
            // ucNewInvoice
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvInvoice);
            Controls.Add(sabraPanel3);
            Controls.Add(sabraPanel2);
            Controls.Add(spnlCustomer);
            Controls.Add(sabraPanel1);
            Name = "ucNewInvoice";
            Size = new Size(1376, 919);
            Load += ucNewInvoice_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            spnlCustomer.ResumeLayout(false);
            spnlCustomer.PerformLayout();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownAmount).EndInit();
            sabraPanel3.ResumeLayout(false);
            sabraPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUpDownGlobalDiscount).EndInit();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownِAmountPaid).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoice).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblInvoiceNumber;
        private SabraButton scbtnDeleteInvoice;
        private SabraPanel spnlCustomer;
        private SabraLabel sabraLabel2;
        private SabraTextBox stxbCustomer;
        private SabraLabel sabraLabel1;
        private SabraComboBox scbxBrand;
        private SabraButton btnAddNewCastomer;
        private SabraLabel slblCustomerNameAndCreditLimit;
        private SabraLabel sabraLabel3;
        private SabraDateTimePicker sabraDateTimePicker1;
        private SabraPanel sabraPanel2;
        private SabraLabel sabraLabel4;
        private SabraTextBox stxbPartName;
        private SabraLabel sabraLabel5;
        private SabraNumericUpDown sabraNumericUpDownAmount;
        private SabraButton stbnAddToInvoice;
        private SabraNumericUpDown sabraNumericUpDownPrice;
        private SabraLabel sabraLabel6;
        private SabraPanel sabraPanel3;
        private SabraDataGridView dgvInvoice;
        private SabraLabel sabraLabel8;
        private SabraLabel sabraLabel7;
        private Panel panel1;
        private SabraLabel sabraLabel9;
        private SabraNumericUpDown sabraNumericUpDownِAmountPaid;
        private SabraLabel sabraLabel11;
        private Panel panel3;
        private SabraLabel sabraLabel10;
        private SabraNumericUpDown numUpDownGlobalDiscount;
        private SabraLabel sabraLabel13;
        private SabraLabel lblRemaing;
        private Panel panel2;
        private SabraButton sbtnCancelSaving;
        private SabraButton sbtnSave;
        private SabraButton sbtnSaveAndAdd;
        private SabraLabel slblNetTotal;
        private SabraLabel lblDiscount;
        private SabraLabel lblItemsTotal;
        private SabraButton btnCash;
        private SabraButton btnMixed;
        private SabraButton btnCredit;
        private SabraButton btnTransfer;
        private Panel panel4;
    }
}
