namespace SabraForSpareParts.Screens
{
    partial class ucExpenses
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
            sbtnAddNewExpense = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lblNameOfTheMonthAndYear = new SabraLabel();
            spnlDataGridViewOPtions = new SabraPanel();
            cmbClassification = new SabraComboBox();
            sabraLabel4 = new SabraLabel();
            sabraLabel3 = new SabraLabel();
            dtpTo = new SabraDateTimePicker();
            dtpFrom = new SabraDateTimePicker();
            btnSearch = new SabraButton();
            smbxPeriod = new SabraComboBox();
            pnlUnpaidInvoices = new SabraPanel();
            iconPictureBox4 = new FontAwesome.Sharp.IconPictureBox();
            lblUnpaidInvoicesDisc = new SabraLabel();
            lblTotalExpenses = new SabraLabel();
            pnlLowStock = new SabraPanel();
            lblLowStockPartsDisc = new SabraLabel();
            lblReleaseFees = new SabraLabel();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            pnlNetProfit = new SabraPanel();
            sabraLabel2 = new SabraLabel();
            lblElectricityAndWater = new SabraLabel();
            iconPictureBox3 = new FontAwesome.Sharp.IconPictureBox();
            sabraPanel2 = new SabraPanel();
            sabraLabel1 = new SabraLabel();
            lblOtherExpenses = new SabraLabel();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvExpenses = new SabraDataGridView();
            sabraContextMenu1 = new SabraForSpareParts.Controls.SabraContextMenu();
            Edit = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            Delete = new ToolStripMenuItem();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            spnlDataGridViewOPtions.SuspendLayout();
            pnlUnpaidInvoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox4).BeginInit();
            pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            pnlNetProfit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).BeginInit();
            sabraPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            sabraContextMenu1.SuspendLayout();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnAddNewExpense);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lblNameOfTheMonthAndYear);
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
            sabraPanel1.Size = new Size(1608, 111);
            sabraPanel1.TabIndex = 3;
            // 
            // sbtnAddNewExpense
            // 
            sbtnAddNewExpense.BackColor = clsTheme.AccentRoyal;
            sbtnAddNewExpense.BorderColor = clsTheme.AccentDodger;
            sbtnAddNewExpense.BorderRadius = 20;
            sbtnAddNewExpense.BorderSize = 0;
            sbtnAddNewExpense.FlatAppearance.BorderSize = 0;
            sbtnAddNewExpense.FlatStyle = FlatStyle.Flat;
            sbtnAddNewExpense.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddNewExpense.ForeColor = clsTheme.Surface;
            sbtnAddNewExpense.HoverColor = clsTheme.AccentSoft;
            sbtnAddNewExpense.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnAddNewExpense.IconColor = clsTheme.Surface;
            sbtnAddNewExpense.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddNewExpense.IconSize = 30;
            sbtnAddNewExpense.ImageAlign = ContentAlignment.MiddleRight;
            sbtnAddNewExpense.Location = new Point(47, 20);
            sbtnAddNewExpense.Name = "sbtnAddNewExpense";
            sbtnAddNewExpense.NormalColor = clsTheme.AccentRoyal;
            sbtnAddNewExpense.Size = new Size(165, 70);
            sbtnAddNewExpense.TabIndex = 19;
            sbtnAddNewExpense.Text = "إضافة مصروف";
            sbtnAddNewExpense.TextAlign = ContentAlignment.MiddleLeft;
            sbtnAddNewExpense.UseVisualStyleBackColor = false;
            sbtnAddNewExpense.Click += sbtnAddNewExpense_Click;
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
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1523, 23);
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
            slblTitleOfTopPanel.Location = new Point(1325, 8);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(171, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "المصروفات";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNameOfTheMonthAndYear
            // 
            lblNameOfTheMonthAndYear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNameOfTheMonthAndYear.BackColor = Color.Transparent;
            lblNameOfTheMonthAndYear.Font = clsTheme.Font(12F);
            lblNameOfTheMonthAndYear.ForeColor = SystemColors.WindowFrame;
            lblNameOfTheMonthAndYear.Location = new Point(1227, 64);
            lblNameOfTheMonthAndYear.Name = "lblNameOfTheMonthAndYear";
            lblNameOfTheMonthAndYear.RightToLeft = RightToLeft.Yes;
            lblNameOfTheMonthAndYear.Size = new Size(269, 37);
            lblNameOfTheMonthAndYear.TabIndex = 16;
            lblNameOfTheMonthAndYear.Text = "يناير 2025";
            lblNameOfTheMonthAndYear.TextAlign = ContentAlignment.MiddleRight;
            // 
            // spnlDataGridViewOPtions
            // 
            spnlDataGridViewOPtions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            spnlDataGridViewOPtions.BackColor = clsTheme.Surface;
            spnlDataGridViewOPtions.BorderColor = clsTheme.BorderGray;
            spnlDataGridViewOPtions.BorderRadius = 15;
            spnlDataGridViewOPtions.BorderSize = 1;
            spnlDataGridViewOPtions.Controls.Add(cmbClassification);
            spnlDataGridViewOPtions.Controls.Add(sabraLabel4);
            spnlDataGridViewOPtions.Controls.Add(sabraLabel3);
            spnlDataGridViewOPtions.Controls.Add(dtpTo);
            spnlDataGridViewOPtions.Controls.Add(dtpFrom);
            spnlDataGridViewOPtions.Controls.Add(btnSearch);
            spnlDataGridViewOPtions.Controls.Add(smbxPeriod);
            spnlDataGridViewOPtions.EnableHover = true;
            spnlDataGridViewOPtions.ForeColor = clsTheme.TextStrong;
            spnlDataGridViewOPtions.GradientAngle = 90F;
            spnlDataGridViewOPtions.GradientBottomColor = clsTheme.Surface;
            spnlDataGridViewOPtions.GradientTopColor = clsTheme.Surface;
            spnlDataGridViewOPtions.HoverBackColor = clsTheme.SurfaceTint;
            spnlDataGridViewOPtions.HoverBorderColor = clsTheme.Primary;
            spnlDataGridViewOPtions.HoverBorderSize = 2;
            spnlDataGridViewOPtions.Location = new Point(10, 271);
            spnlDataGridViewOPtions.Margin = new Padding(20);
            spnlDataGridViewOPtions.Name = "spnlDataGridViewOPtions";
            spnlDataGridViewOPtions.Size = new Size(1608, 130);
            spnlDataGridViewOPtions.TabIndex = 14;
            // 
            // cmbClassification
            // 
            cmbClassification.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cmbClassification.BackColor = clsTheme.SurfaceSoft;
            cmbClassification.DrawMode = DrawMode.OwnerDrawFixed;
            cmbClassification.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClassification.FlatStyle = FlatStyle.Flat;
            cmbClassification.Font = clsTheme.Font(10F);
            cmbClassification.ForeColor = clsTheme.TextBody;
            cmbClassification.FormattingEnabled = true;
            cmbClassification.ItemHeight = 30;
            cmbClassification.Items.AddRange(new object[] { "كل التصنيفات", "الكهرباء", "الماء", "الإيجار", "صيانة" });
            cmbClassification.Location = new Point(379, 46);
            cmbClassification.Name = "cmbClassification";
            cmbClassification.RightToLeft = RightToLeft.Yes;
            cmbClassification.Size = new Size(202, 36);
            cmbClassification.TabIndex = 22;
            cmbClassification.SelectedIndexChanged += cmbClassification_SelectedIndexChanged;
            // 
            // sabraLabel4
            // 
            sabraLabel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel4.AutoSize = true;
            sabraLabel4.BackColor = Color.Transparent;
            sabraLabel4.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel4.ForeColor = clsTheme.TextDim;
            sabraLabel4.Location = new Point(1212, 49);
            sabraLabel4.Margin = new Padding(0);
            sabraLabel4.Name = "sabraLabel4";
            sabraLabel4.RightToLeft = RightToLeft.Yes;
            sabraLabel4.Size = new Size(42, 32);
            sabraLabel4.TabIndex = 21;
            sabraLabel4.Text = "من ";
            sabraLabel4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel3
            // 
            sabraLabel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel3.AutoSize = true;
            sabraLabel3.BackColor = Color.Transparent;
            sabraLabel3.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel3.ForeColor = clsTheme.TextDim;
            sabraLabel3.Location = new Point(874, 49);
            sabraLabel3.Margin = new Padding(0);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(40, 32);
            sabraLabel3.TabIndex = 20;
            sabraLabel3.Text = "إلى";
            sabraLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            dtpTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpTo.BackColor = Color.Transparent;
            dtpTo.BorderColor = clsTheme.BorderSoft;
            dtpTo.BorderRadius = 12;
            dtpTo.BorderSize = 1;
            dtpTo.Checked = true;
            dtpTo.DateFormat = "dddd، dd MMMM yyyy";
            dtpTo.FocusedBorderColor = clsTheme.AccentBlue;
            dtpTo.Font = clsTheme.Font(10F);
            dtpTo.Location = new Point(596, 45);
            dtpTo.MinimumSize = new Size(180, 45);
            dtpTo.Name = "dtpTo";
            dtpTo.RightToLeft = RightToLeft.Yes;
            dtpTo.ShowCheckBox = false;
            dtpTo.Size = new Size(275, 45);
            dtpTo.SkinColor = clsTheme.Surface;
            dtpTo.TabIndex = 19;
            dtpTo.TextColor = clsTheme.TextBodyDim;
            dtpTo.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            // 
            // dtpFrom
            // 
            dtpFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpFrom.BackColor = Color.Transparent;
            dtpFrom.BorderColor = clsTheme.BorderSoft;
            dtpFrom.BorderRadius = 12;
            dtpFrom.BorderSize = 1;
            dtpFrom.Checked = true;
            dtpFrom.DateFormat = "dddd، dd MMMM yyyy";
            dtpFrom.FocusedBorderColor = clsTheme.AccentBlue;
            dtpFrom.Font = clsTheme.Font(10F);
            dtpFrom.Location = new Point(934, 45);
            dtpFrom.MinimumSize = new Size(180, 45);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.RightToLeft = RightToLeft.Yes;
            dtpFrom.ShowCheckBox = false;
            dtpFrom.Size = new Size(275, 45);
            dtpFrom.SkinColor = clsTheme.Surface;
            dtpFrom.TabIndex = 15;
            dtpFrom.TextColor = clsTheme.TextBodyDim;
            dtpFrom.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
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
            btnSearch.Location = new Point(13, 31);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = clsTheme.AccentRoyal;
            btnSearch.Size = new Size(117, 70);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "بحث";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // smbxPeriod
            // 
            smbxPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            smbxPeriod.BackColor = clsTheme.SurfaceSoft;
            smbxPeriod.DrawMode = DrawMode.OwnerDrawFixed;
            smbxPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            smbxPeriod.FlatStyle = FlatStyle.Flat;
            smbxPeriod.Font = clsTheme.Font(10F);
            smbxPeriod.ForeColor = clsTheme.TextBody;
            smbxPeriod.FormattingEnabled = true;
            smbxPeriod.ItemHeight = 30;
            smbxPeriod.Items.AddRange(new object[] { "هذا الشهر", "الشهر الماضي", "هذا العام" });
            smbxPeriod.Location = new Point(1314, 46);
            smbxPeriod.Name = "smbxPeriod";
            smbxPeriod.RightToLeft = RightToLeft.Yes;
            smbxPeriod.Size = new Size(278, 36);
            smbxPeriod.TabIndex = 17;
            smbxPeriod.SelectedIndexChanged += smbxPeriod_SelectedIndexChanged;
            // 
            // pnlUnpaidInvoices
            // 
            pnlUnpaidInvoices.BackColor = clsTheme.Surface;
            pnlUnpaidInvoices.BorderColor = clsTheme.BorderGray;
            pnlUnpaidInvoices.BorderRadius = 15;
            pnlUnpaidInvoices.BorderSize = 1;
            pnlUnpaidInvoices.Controls.Add(iconPictureBox4);
            pnlUnpaidInvoices.Controls.Add(lblUnpaidInvoicesDisc);
            pnlUnpaidInvoices.Controls.Add(lblTotalExpenses);
            pnlUnpaidInvoices.EnableHover = true;
            pnlUnpaidInvoices.ForeColor = clsTheme.TextStrong;
            pnlUnpaidInvoices.GradientAngle = 90F;
            pnlUnpaidInvoices.GradientBottomColor = clsTheme.Surface;
            pnlUnpaidInvoices.GradientTopColor = clsTheme.Surface;
            pnlUnpaidInvoices.HoverBackColor = clsTheme.SurfaceTint;
            pnlUnpaidInvoices.HoverBorderColor = clsTheme.Primary;
            pnlUnpaidInvoices.HoverBorderSize = 2;
            pnlUnpaidInvoices.Location = new Point(1280, 16);
            pnlUnpaidInvoices.Margin = new Padding(16);
            pnlUnpaidInvoices.Name = "pnlUnpaidInvoices";
            pnlUnpaidInvoices.Size = new Size(312, 88);
            pnlUnpaidInvoices.TabIndex = 18;
            // 
            // iconPictureBox4
            // 
            iconPictureBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconPictureBox4.BackColor = Color.Transparent;
            iconPictureBox4.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            iconPictureBox4.ForeColor = clsTheme.DangerBrown;
            iconPictureBox4.IconChar = FontAwesome.Sharp.IconChar.MoneyCheckDollar;
            iconPictureBox4.IconColor = clsTheme.DangerBrown;
            iconPictureBox4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox4.IconSize = 65;
            iconPictureBox4.Location = new Point(227, 12);
            iconPictureBox4.Name = "iconPictureBox4";
            iconPictureBox4.Size = new Size(72, 65);
            iconPictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox4.TabIndex = 15;
            iconPictureBox4.TabStop = false;
            // 
            // lblUnpaidInvoicesDisc
            // 
            lblUnpaidInvoicesDisc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUnpaidInvoicesDisc.AutoSize = true;
            lblUnpaidInvoicesDisc.BackColor = Color.Transparent;
            lblUnpaidInvoicesDisc.Font = clsTheme.Font(10F);
            lblUnpaidInvoicesDisc.ForeColor = clsTheme.TextDim;
            lblUnpaidInvoicesDisc.Location = new Point(65, 46);
            lblUnpaidInvoicesDisc.Margin = new Padding(0);
            lblUnpaidInvoicesDisc.Name = "lblUnpaidInvoicesDisc";
            lblUnpaidInvoicesDisc.RightToLeft = RightToLeft.Yes;
            lblUnpaidInvoicesDisc.Size = new Size(150, 32);
            lblUnpaidInvoicesDisc.TabIndex = 2;
            lblUnpaidInvoicesDisc.Text = "مصروفات الشهر (ج)";
            lblUnpaidInvoicesDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalExpenses
            // 
            lblTotalExpenses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalExpenses.BackColor = Color.Transparent;
            lblTotalExpenses.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblTotalExpenses.ForeColor = clsTheme.DangerBrown;
            lblTotalExpenses.IsTitle = true;
            lblTotalExpenses.Location = new Point(45, 13);
            lblTotalExpenses.Margin = new Padding(0);
            lblTotalExpenses.Name = "lblTotalExpenses";
            lblTotalExpenses.RightToLeft = RightToLeft.Yes;
            lblTotalExpenses.Size = new Size(168, 37);
            lblTotalExpenses.TabIndex = 2;
            lblTotalExpenses.Text = "—";
            lblTotalExpenses.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = clsTheme.Surface;
            pnlLowStock.BorderColor = clsTheme.BorderGray;
            pnlLowStock.BorderRadius = 15;
            pnlLowStock.BorderSize = 1;
            pnlLowStock.Controls.Add(lblLowStockPartsDisc);
            pnlLowStock.Controls.Add(lblReleaseFees);
            pnlLowStock.Controls.Add(iconPictureBox1);
            pnlLowStock.EnableHover = true;
            pnlLowStock.ForeColor = clsTheme.TextStrong;
            pnlLowStock.GradientAngle = 90F;
            pnlLowStock.GradientBottomColor = clsTheme.Surface;
            pnlLowStock.GradientTopColor = clsTheme.Surface;
            pnlLowStock.HoverBackColor = clsTheme.SurfaceTint;
            pnlLowStock.HoverBorderColor = clsTheme.Primary;
            pnlLowStock.HoverBorderSize = 2;
            pnlLowStock.Location = new Point(884, 15);
            pnlLowStock.Margin = new Padding(15);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(312, 90);
            pnlLowStock.TabIndex = 17;
            // 
            // lblLowStockPartsDisc
            // 
            lblLowStockPartsDisc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLowStockPartsDisc.AutoSize = true;
            lblLowStockPartsDisc.BackColor = Color.Transparent;
            lblLowStockPartsDisc.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            lblLowStockPartsDisc.ForeColor = clsTheme.TextDim;
            lblLowStockPartsDisc.Location = new Point(173, 46);
            lblLowStockPartsDisc.Margin = new Padding(0);
            lblLowStockPartsDisc.Name = "lblLowStockPartsDisc";
            lblLowStockPartsDisc.RightToLeft = RightToLeft.Yes;
            lblLowStockPartsDisc.Size = new Size(50, 32);
            lblLowStockPartsDisc.TabIndex = 2;
            lblLowStockPartsDisc.Text = "إيجار";
            lblLowStockPartsDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblReleaseFees
            // 
            lblReleaseFees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblReleaseFees.BackColor = Color.Transparent;
            lblReleaseFees.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblReleaseFees.ForeColor = SystemColors.GrayText;
            lblReleaseFees.IsTitle = true;
            lblReleaseFees.Location = new Point(59, 14);
            lblReleaseFees.Margin = new Padding(0);
            lblReleaseFees.Name = "lblReleaseFees";
            lblReleaseFees.RightToLeft = RightToLeft.Yes;
            lblReleaseFees.Size = new Size(164, 37);
            lblReleaseFees.TabIndex = 2;
            lblReleaseFees.Text = "—";
            lblReleaseFees.TextAlign = ContentAlignment.MiddleRight;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconPictureBox1.BackColor = Color.Transparent;
            iconPictureBox1.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            iconPictureBox1.ForeColor = SystemColors.GrayText;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.MoneyBills;
            iconPictureBox1.IconColor = SystemColors.GrayText;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 60;
            iconPictureBox1.Location = new Point(237, 7);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(60, 75);
            iconPictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox1.TabIndex = 0;
            iconPictureBox1.TabStop = false;
            // 
            // pnlNetProfit
            // 
            pnlNetProfit.BackColor = clsTheme.Surface;
            pnlNetProfit.BorderColor = clsTheme.BorderGray;
            pnlNetProfit.BorderRadius = 15;
            pnlNetProfit.BorderSize = 1;
            pnlNetProfit.Controls.Add(sabraLabel2);
            pnlNetProfit.Controls.Add(lblElectricityAndWater);
            pnlNetProfit.Controls.Add(iconPictureBox3);
            pnlNetProfit.EnableHover = true;
            pnlNetProfit.ForeColor = clsTheme.TextStrong;
            pnlNetProfit.GradientAngle = 90F;
            pnlNetProfit.GradientBottomColor = clsTheme.Surface;
            pnlNetProfit.GradientTopColor = clsTheme.Surface;
            pnlNetProfit.HoverBackColor = clsTheme.SurfaceTint;
            pnlNetProfit.HoverBorderColor = clsTheme.Primary;
            pnlNetProfit.HoverBorderSize = 2;
            pnlNetProfit.Location = new Point(487, 15);
            pnlNetProfit.Margin = new Padding(15);
            pnlNetProfit.Name = "pnlNetProfit";
            pnlNetProfit.Size = new Size(312, 90);
            pnlNetProfit.TabIndex = 16;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel2.ForeColor = clsTheme.TextDim;
            sabraLabel2.Location = new Point(112, 47);
            sabraLabel2.Margin = new Padding(0);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(108, 32);
            sabraLabel2.TabIndex = 5;
            sabraLabel2.Text = "كهرباء وماء";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblElectricityAndWater
            // 
            lblElectricityAndWater.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblElectricityAndWater.BackColor = Color.Transparent;
            lblElectricityAndWater.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblElectricityAndWater.ForeColor = clsTheme.TextDim;
            lblElectricityAndWater.IsTitle = true;
            lblElectricityAndWater.Location = new Point(63, 14);
            lblElectricityAndWater.Margin = new Padding(0);
            lblElectricityAndWater.Name = "lblElectricityAndWater";
            lblElectricityAndWater.RightToLeft = RightToLeft.Yes;
            lblElectricityAndWater.Size = new Size(157, 37);
            lblElectricityAndWater.TabIndex = 4;
            lblElectricityAndWater.Text = "—";
            lblElectricityAndWater.TextAlign = ContentAlignment.MiddleRight;
            // 
            // iconPictureBox3
            // 
            iconPictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconPictureBox3.BackColor = Color.Transparent;
            iconPictureBox3.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            iconPictureBox3.ForeColor = clsTheme.TextSlate;
            iconPictureBox3.IconChar = FontAwesome.Sharp.IconChar.MoneyBill1;
            iconPictureBox3.IconColor = clsTheme.TextSlate;
            iconPictureBox3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox3.IconSize = 60;
            iconPictureBox3.Location = new Point(240, 7);
            iconPictureBox3.Name = "iconPictureBox3";
            iconPictureBox3.Size = new Size(60, 75);
            iconPictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox3.TabIndex = 3;
            iconPictureBox3.TabStop = false;
            // 
            // sabraPanel2
            // 
            sabraPanel2.BackColor = clsTheme.Surface;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 15;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(sabraLabel1);
            sabraPanel2.Controls.Add(lblOtherExpenses);
            sabraPanel2.Controls.Add(iconPictureBox2);
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(90, 15);
            sabraPanel2.Margin = new Padding(15);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(312, 90);
            sabraPanel2.TabIndex = 18;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel1.ForeColor = clsTheme.TextDim;
            sabraLabel1.Location = new Point(171, 46);
            sabraLabel1.Margin = new Padding(0);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(54, 32);
            sabraLabel1.TabIndex = 2;
            sabraLabel1.Text = "آخرى";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOtherExpenses
            // 
            lblOtherExpenses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOtherExpenses.BackColor = Color.Transparent;
            lblOtherExpenses.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblOtherExpenses.ForeColor = Color.DarkRed;
            lblOtherExpenses.IsTitle = true;
            lblOtherExpenses.Location = new Point(83, 13);
            lblOtherExpenses.Margin = new Padding(0);
            lblOtherExpenses.Name = "lblOtherExpenses";
            lblOtherExpenses.RightToLeft = RightToLeft.Yes;
            lblOtherExpenses.Size = new Size(142, 37);
            lblOtherExpenses.TabIndex = 2;
            lblOtherExpenses.Text = "—";
            lblOtherExpenses.TextAlign = ContentAlignment.MiddleRight;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconPictureBox2.BackColor = Color.Transparent;
            iconPictureBox2.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            iconPictureBox2.ForeColor = clsTheme.DangerBrown;
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.MoneyBillWheat;
            iconPictureBox2.IconColor = clsTheme.DangerBrown;
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 60;
            iconPictureBox2.Location = new Point(240, 7);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(60, 75);
            iconPictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox2.TabIndex = 0;
            iconPictureBox2.TabStop = false;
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
            tableLayoutPanel1.Location = new Point(10, 131);
            tableLayoutPanel1.Margin = new Padding(30);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(20, 0, 0, 0);
            tableLayoutPanel1.RowCount = 1;
            // صف الكروت بارتفاع ثابت يكفي الأيقونة والرقم والوصف،
            // مش نسبة من المساحة (كان بينضغط لما النافذة تقصر).
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            tableLayoutPanel1.Size = new Size(1608, 96);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvExpenses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvExpenses.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = clsTheme.Surface;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dgvExpenses.ButtonBackColor = clsTheme.Surface;
            dgvExpenses.ButtonForeColor = clsTheme.SlateMid;
            dgvExpenses.ButtonHoverColor = clsTheme.PrimaryTint;
            dgvExpenses.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvExpenses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle3;
            dgvExpenses.EditableCellBackColor = clsTheme.Surface;
            dgvExpenses.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvExpenses.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Font = clsTheme.Font(10F);
            dgvExpenses.GridColor = clsTheme.Border;
            dgvExpenses.GridLineCustomColor = clsTheme.Border;
            dgvExpenses.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvExpenses.HeaderForeColor = clsTheme.SlateStrong;
            dgvExpenses.HeaderHeight = 4;
            dgvExpenses.HoverBackColor = clsTheme.SlatePale;
            dgvExpenses.Location = new Point(10, 424);
            dgvExpenses.MultiSelect = false;
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RightToLeft = RightToLeft.Yes;
            dgvExpenses.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvExpenses.RowBackColor = clsTheme.Surface;
            dgvExpenses.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvExpenses.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.RowTemplate.Height = 42;
            dgvExpenses.SelectionBackColor = clsTheme.PrimaryDark;
            dgvExpenses.SelectionForeColor = clsTheme.Surface;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(1608, 603);
            dgvExpenses.TabIndex = 15;
            dgvExpenses.CellMouseDown += dgvExpenses_CellMouseDown;
            // 
            // sabraContextMenu1
            // 
            sabraContextMenu1.AccentColor = Color.FromArgb(35, 105, 170);
            sabraContextMenu1.BackColor = clsTheme.Surface;
            sabraContextMenu1.BorderColor = Color.FromArgb(225, 228, 233);
            sabraContextMenu1.Font = clsTheme.Font(10F);
            sabraContextMenu1.ForeColor = clsTheme.TextBodyDim;
            sabraContextMenu1.HoverColor = Color.FromArgb(235, 242, 250);
            sabraContextMenu1.ImageScalingSize = new Size(20, 20);
            sabraContextMenu1.Items.AddRange(new ToolStripItem[] { Edit, toolStripSeparator1, Delete });
            sabraContextMenu1.MenuBackColor = clsTheme.Surface;
            sabraContextMenu1.MenuTextColor = clsTheme.TextBodyDim;
            sabraContextMenu1.Name = "sabraContextMenu1";
            sabraContextMenu1.PressedColor = Color.FromArgb(225, 235, 245);
            sabraContextMenu1.RightToLeft = RightToLeft.Yes;
            sabraContextMenu1.ShowCheckMargin = true;
            sabraContextMenu1.Size = new Size(153, 82);
            // 
            // Edit
            // 
            Edit.Name = "Edit";
            Edit.Size = new Size(152, 36);
            Edit.Text = "تعديل";
            Edit.Click += Edit_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(149, 6);
            // 
            // Delete
            // 
            Delete.Name = "Delete";
            Delete.Size = new Size(152, 36);
            Delete.Text = "حذف";
            Delete.Click += Delete_Click;
            // 
            // ucExpenses
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvExpenses);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(spnlDataGridViewOPtions);
            Controls.Add(sabraPanel1);
            Name = "ucExpenses";
            Size = new Size(1628, 1045);
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            spnlDataGridViewOPtions.ResumeLayout(false);
            spnlDataGridViewOPtions.PerformLayout();
            pnlUnpaidInvoices.ResumeLayout(false);
            pnlUnpaidInvoices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox4).EndInit();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            pnlNetProfit.ResumeLayout(false);
            pnlNetProfit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).EndInit();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            sabraContextMenu1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblNameOfTheMonthAndYear;
        private SabraButton sbtnAddNewExpense;
        private SabraPanel spnlDataGridViewOPtions;
        private SabraDateTimePicker dtpFrom;
        private SabraButton btnSearch;
        private SabraComboBox smbxPeriod;
        private SabraPanel pnlUnpaidInvoices;
        private SabraLabel lblTotalExpenses;
        private SabraPanel pnlLowStock;
        private SabraLabel lblLowStockPartsDisc;
        private SabraLabel lblReleaseFees;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private SabraPanel pnlNetProfit;
        private SabraPanel sabraPanel2;
        private SabraLabel sabraLabel1;
        private SabraLabel lblOtherExpenses;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private SabraLabel lblUnpaidInvoicesDisc;
        private TableLayoutPanel tableLayoutPanel1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox4;
        private SabraLabel sabraLabel2;
        private SabraLabel lblElectricityAndWater;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox3;
        private SabraDateTimePicker dtpTo;
        private SabraComboBox cmbClassification;
        private SabraLabel sabraLabel4;
        private SabraLabel sabraLabel3;
        private SabraDataGridView dgvExpenses;
        private Controls.SabraContextMenu sabraContextMenu1;
        private ToolStripMenuItem Edit;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem Delete;
    }
}
