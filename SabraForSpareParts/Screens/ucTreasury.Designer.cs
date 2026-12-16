namespace SabraForSpareParts.Screens
{
    partial class ucTreasury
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
            lblNumberOfInvoices = new SabraLabel();
            slblTitleOfTopPanel = new SabraLabel();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            sbtnExportAsExcel = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnWithdrawal = new SabraButton();
            sbtnDeposit = new SabraButton();
            sabraPanel1 = new SabraPanel();
            sabraPanel2 = new SabraPanel();
            sbtnSearch = new SabraButton();
            sabraLabel4 = new SabraLabel();
            sabraLabel3 = new SabraLabel();
            dtpTo = new SabraDateTimePicker();
            dtpFrom = new SabraDateTimePicker();
            smbxClassification = new SabraComboBox();
            sabraPanel3 = new SabraPanel();
            lblNetBalance = new SabraLabel();
            TotalWithdrawals = new SabraLabel();
            lblTotalDeposits = new SabraLabel();
            sabraLabel6 = new SabraLabel();
            sabraLabel5 = new SabraLabel();
            panel2 = new Panel();
            sabraLabel2 = new SabraLabel();
            panel1 = new Panel();
            sabraLabel7 = new SabraLabel();
            pnlTreasuryBalance = new SabraPanel();
            lblTreasuryBalance = new SabraLabel();
            sabraLabel1 = new SabraLabel();
            dgvTreasury = new SabraDataGridView();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            sabraPanel1.SuspendLayout();
            sabraPanel2.SuspendLayout();
            sabraPanel3.SuspendLayout();
            pnlTreasuryBalance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTreasury).BeginInit();
            SuspendLayout();
            // 
            // lblNumberOfInvoices
            // 
            lblNumberOfInvoices.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNumberOfInvoices.AutoSize = true;
            lblNumberOfInvoices.BackColor = Color.Transparent;
            lblNumberOfInvoices.Font = clsTheme.Font(12F);
            lblNumberOfInvoices.ForeColor = SystemColors.WindowFrame;
            lblNumberOfInvoices.Location = new Point(1218, 63);
            lblNumberOfInvoices.Name = "lblNumberOfInvoices";
            lblNumberOfInvoices.RightToLeft = RightToLeft.Yes;
            lblNumberOfInvoices.Size = new Size(163, 37);
            lblNumberOfInvoices.TabIndex = 16;
            lblNumberOfInvoices.Text = "كل حركات المالية ";
            lblNumberOfInvoices.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slblTitleOfTopPanel
            // 
            slblTitleOfTopPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblTitleOfTopPanel.AutoSize = true;
            slblTitleOfTopPanel.BackColor = Color.Transparent;
            slblTitleOfTopPanel.Font = clsTheme.Font(18F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextBodySoft;
            slblTitleOfTopPanel.Location = new Point(1271, 9);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(110, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "الخزانة";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icnDecreasedParts
            // 
            icnDecreasedParts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.MoneyBillTrendUp;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1398, 35);
            icnDecreasedParts.Name = "icnDecreasedParts";
            icnDecreasedParts.Size = new Size(72, 65);
            icnDecreasedParts.SizeMode = PictureBoxSizeMode.Zoom;
            icnDecreasedParts.TabIndex = 14;
            icnDecreasedParts.TabStop = false;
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
            sbtnExportAsExcel.HoverColor = Color.Lime;
            sbtnExportAsExcel.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            sbtnExportAsExcel.IconColor = clsTheme.SurfaceCream;
            sbtnExportAsExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnExportAsExcel.IconSize = 30;
            sbtnExportAsExcel.ImageAlign = ContentAlignment.MiddleRight;
            sbtnExportAsExcel.Location = new Point(315, 63);
            sbtnExportAsExcel.Name = "sbtnExportAsExcel";
            sbtnExportAsExcel.NormalColor = clsTheme.Success;
            sbtnExportAsExcel.Padding = new Padding(10, 0, 10, 0);
            sbtnExportAsExcel.Size = new Size(157, 56);
            sbtnExportAsExcel.TabIndex = 17;
            sbtnExportAsExcel.Text = "تصدير Excel";
            sbtnExportAsExcel.TextAlign = ContentAlignment.MiddleLeft;
            sbtnExportAsExcel.UseVisualStyleBackColor = false;
            sbtnExportAsExcel.Click += sbtnExportAsExcel_Click;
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
            sbtnPrint.Location = new Point(329, 16);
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
            // sbtnWithdrawal
            // 
            sbtnWithdrawal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sbtnWithdrawal.BackColor = clsTheme.DangerBrown;
            sbtnWithdrawal.BorderColor = clsTheme.AccentDodger;
            sbtnWithdrawal.BorderRadius = 20;
            sbtnWithdrawal.BorderSize = 0;
            sbtnWithdrawal.FlatAppearance.BorderSize = 0;
            sbtnWithdrawal.FlatStyle = FlatStyle.Flat;
            sbtnWithdrawal.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnWithdrawal.ForeColor = clsTheme.Surface;
            sbtnWithdrawal.HoverColor = clsTheme.DangerBright;
            sbtnWithdrawal.IconChar = FontAwesome.Sharp.IconChar.Subtract;
            sbtnWithdrawal.IconColor = clsTheme.Surface;
            sbtnWithdrawal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnWithdrawal.IconSize = 30;
            sbtnWithdrawal.ImageAlign = ContentAlignment.MiddleRight;
            sbtnWithdrawal.Location = new Point(153, 35);
            sbtnWithdrawal.Name = "sbtnWithdrawal";
            sbtnWithdrawal.NormalColor = clsTheme.DangerBrown;
            sbtnWithdrawal.Size = new Size(103, 57);
            sbtnWithdrawal.TabIndex = 19;
            sbtnWithdrawal.Text = "سحب";
            sbtnWithdrawal.TextAlign = ContentAlignment.MiddleLeft;
            sbtnWithdrawal.UseVisualStyleBackColor = false;
            sbtnWithdrawal.Click += sbtnWithdrawal_Click;
            // 
            // sbtnDeposit
            // 
            sbtnDeposit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sbtnDeposit.BackColor = clsTheme.SuccessDeep;
            sbtnDeposit.BorderColor = clsTheme.AccentDodger;
            sbtnDeposit.BorderRadius = 20;
            sbtnDeposit.BorderSize = 0;
            sbtnDeposit.FlatAppearance.BorderSize = 0;
            sbtnDeposit.FlatStyle = FlatStyle.Flat;
            sbtnDeposit.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnDeposit.ForeColor = clsTheme.Surface;
            sbtnDeposit.HoverColor = Color.Lime;
            sbtnDeposit.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnDeposit.IconColor = clsTheme.Surface;
            sbtnDeposit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnDeposit.IconSize = 30;
            sbtnDeposit.ImageAlign = ContentAlignment.MiddleRight;
            sbtnDeposit.Location = new Point(25, 35);
            sbtnDeposit.Name = "sbtnDeposit";
            sbtnDeposit.NormalColor = clsTheme.SuccessDeep;
            sbtnDeposit.Size = new Size(108, 57);
            sbtnDeposit.TabIndex = 20;
            sbtnDeposit.Text = "إيداع";
            sbtnDeposit.TextAlign = ContentAlignment.MiddleLeft;
            sbtnDeposit.UseVisualStyleBackColor = false;
            sbtnDeposit.Click += sbtnDeposit_Click;
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnDeposit);
            sabraPanel1.Controls.Add(sbtnWithdrawal);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lblNumberOfInvoices);
            sabraPanel1.Dock = DockStyle.Top;
            sabraPanel1.EnableHover = true;
            sabraPanel1.ForeColor = clsTheme.TextStrong;
            sabraPanel1.GradientAngle = 90F;
            sabraPanel1.GradientBottomColor = clsTheme.Surface;
            sabraPanel1.GradientTopColor = clsTheme.Surface;
            sabraPanel1.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel1.HoverBorderColor = clsTheme.TextBody;
            sabraPanel1.HoverBorderSize = 2;
            sabraPanel1.Location = new Point(10, 10);
            sabraPanel1.Name = "sabraPanel1";
            sabraPanel1.Size = new Size(1502, 131);
            sabraPanel1.TabIndex = 5;
            // 
            // sabraPanel2
            // 
            sabraPanel2.BackColor = SystemColors.Window;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 10;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(sbtnSearch);
            sabraPanel2.Controls.Add(sabraLabel4);
            sabraPanel2.Controls.Add(sabraLabel3);
            sabraPanel2.Controls.Add(dtpTo);
            sabraPanel2.Controls.Add(dtpFrom);
            sabraPanel2.Controls.Add(smbxClassification);
            sabraPanel2.Dock = DockStyle.Top;
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.TextBody;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(406, 141);
            sabraPanel2.Margin = new Padding(20);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(1106, 98);
            sabraPanel2.TabIndex = 30;
            // 
            // sbtnSearch
            // 
            sbtnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            sbtnSearch.Location = new Point(71, 16);
            sbtnSearch.Name = "sbtnSearch";
            sbtnSearch.NormalColor = clsTheme.AccentRoyal;
            sbtnSearch.Padding = new Padding(10, 0, 10, 0);
            sbtnSearch.Size = new Size(58, 61);
            sbtnSearch.TabIndex = 27;
            sbtnSearch.TextAlign = ContentAlignment.MiddleLeft;
            sbtnSearch.UseVisualStyleBackColor = false;
            sbtnSearch.Click += sbtnSearch_Click;
            // 
            // sabraLabel4
            // 
            sabraLabel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel4.AutoSize = true;
            sabraLabel4.BackColor = Color.Transparent;
            sabraLabel4.Font = clsTheme.FontBlack(10.2F, FontStyle.Bold);
            sabraLabel4.ForeColor = clsTheme.TextDim;
            sabraLabel4.Location = new Point(773, 27);
            sabraLabel4.Margin = new Padding(0);
            sabraLabel4.Name = "sabraLabel4";
            sabraLabel4.RightToLeft = RightToLeft.Yes;
            sabraLabel4.Size = new Size(42, 32);
            sabraLabel4.TabIndex = 26;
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
            sabraLabel3.Location = new Point(435, 27);
            sabraLabel3.Margin = new Padding(0);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(40, 32);
            sabraLabel3.TabIndex = 25;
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
            dtpTo.Location = new Point(157, 23);
            dtpTo.MinimumSize = new Size(180, 45);
            dtpTo.Name = "dtpTo";
            dtpTo.RightToLeft = RightToLeft.Yes;
            dtpTo.ShowCheckBox = false;
            dtpTo.Size = new Size(275, 45);
            dtpTo.SkinColor = clsTheme.Surface;
            dtpTo.TabIndex = 24;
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
            dtpFrom.Location = new Point(495, 23);
            dtpFrom.MinimumSize = new Size(180, 45);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.RightToLeft = RightToLeft.Yes;
            dtpFrom.ShowCheckBox = false;
            dtpFrom.Size = new Size(275, 45);
            dtpFrom.SkinColor = clsTheme.Surface;
            dtpFrom.TabIndex = 22;
            dtpFrom.TextColor = clsTheme.TextBodyDim;
            dtpFrom.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            // 
            // smbxClassification
            // 
            smbxClassification.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            smbxClassification.BackColor = clsTheme.SurfaceSoft;
            smbxClassification.DrawMode = DrawMode.OwnerDrawFixed;
            smbxClassification.DropDownStyle = ComboBoxStyle.DropDownList;
            smbxClassification.FlatStyle = FlatStyle.Flat;
            smbxClassification.Font = clsTheme.Font(10F);
            smbxClassification.ForeColor = clsTheme.TextBody;
            smbxClassification.FormattingEnabled = true;
            smbxClassification.ItemHeight = 30;
            smbxClassification.Items.AddRange(new object[] { "كل الحركات", "صادر", "وراد" });
            smbxClassification.Location = new Point(844, 27);
            smbxClassification.Name = "smbxClassification";
            smbxClassification.RightToLeft = RightToLeft.Yes;
            smbxClassification.Size = new Size(252, 36);
            smbxClassification.TabIndex = 23;
            smbxClassification.SelectedIndexChanged += smbxClassification_SelectedIndexChanged;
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
            sabraPanel3.Controls.Add(lblNetBalance);
            sabraPanel3.Controls.Add(TotalWithdrawals);
            sabraPanel3.Controls.Add(lblTotalDeposits);
            sabraPanel3.Controls.Add(sabraLabel6);
            sabraPanel3.Controls.Add(sabraLabel5);
            sabraPanel3.Controls.Add(panel2);
            sabraPanel3.Controls.Add(sabraLabel2);
            sabraPanel3.Controls.Add(panel1);
            sabraPanel3.Controls.Add(sabraLabel7);
            sabraPanel3.Controls.Add(pnlTreasuryBalance);
            sabraPanel3.Dock = DockStyle.Left;
            sabraPanel3.EnableHover = true;
            sabraPanel3.ForeColor = clsTheme.TextStrong;
            sabraPanel3.GradientAngle = 90F;
            sabraPanel3.GradientBottomColor = clsTheme.Surface;
            sabraPanel3.GradientTopColor = clsTheme.Surface;
            sabraPanel3.HoverBackColor = clsTheme.Surface;
            sabraPanel3.HoverBorderColor = clsTheme.TextBody;
            sabraPanel3.HoverBorderSize = 0;
            sabraPanel3.Location = new Point(10, 141);
            sabraPanel3.Margin = new Padding(30);
            sabraPanel3.Name = "sabraPanel3";
            sabraPanel3.Padding = new Padding(0, 0, 0, 30);
            sabraPanel3.Size = new Size(396, 894);
            sabraPanel3.TabIndex = 29;
            // 
            // lblNetBalance
            // 
            lblNetBalance.AutoSize = true;
            lblNetBalance.BackColor = Color.Transparent;
            lblNetBalance.Font = clsTheme.Font(12F);
            lblNetBalance.ForeColor = clsTheme.Success;
            lblNetBalance.Location = new Point(5, 384);
            lblNetBalance.Name = "lblNetBalance";
            lblNetBalance.RightToLeft = RightToLeft.Yes;
            lblNetBalance.Size = new Size(93, 37);
            lblNetBalance.TabIndex = 37;
            lblNetBalance.Text = "—";
            lblNetBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // TotalWithdrawals
            // 
            TotalWithdrawals.AutoSize = true;
            TotalWithdrawals.BackColor = Color.Transparent;
            TotalWithdrawals.Font = clsTheme.Font(12F);
            TotalWithdrawals.ForeColor = clsTheme.DangerBright;
            TotalWithdrawals.Location = new Point(5, 328);
            TotalWithdrawals.Name = "TotalWithdrawals";
            TotalWithdrawals.RightToLeft = RightToLeft.Yes;
            TotalWithdrawals.Size = new Size(93, 37);
            TotalWithdrawals.TabIndex = 36;
            TotalWithdrawals.Text = "—";
            TotalWithdrawals.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalDeposits
            // 
            lblTotalDeposits.AutoSize = true;
            lblTotalDeposits.BackColor = Color.Transparent;
            lblTotalDeposits.Font = clsTheme.Font(12F);
            lblTotalDeposits.ForeColor = clsTheme.Success;
            lblTotalDeposits.Location = new Point(5, 270);
            lblTotalDeposits.Name = "lblTotalDeposits";
            lblTotalDeposits.RightToLeft = RightToLeft.Yes;
            lblTotalDeposits.Size = new Size(93, 37);
            lblTotalDeposits.TabIndex = 35;
            lblTotalDeposits.Text = "—";
            lblTotalDeposits.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel6
            // 
            sabraLabel6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraLabel6.AutoSize = true;
            sabraLabel6.BackColor = Color.Transparent;
            sabraLabel6.Font = new Font("Cairo ExtraBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sabraLabel6.ForeColor = SystemColors.WindowFrame;
            sabraLabel6.Location = new Point(137, 187);
            sabraLabel6.Name = "sabraLabel6";
            sabraLabel6.RightToLeft = RightToLeft.Yes;
            sabraLabel6.Size = new Size(110, 37);
            sabraLabel6.TabIndex = 34;
            sabraLabel6.Text = "هذا الشهر";
            sabraLabel6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel5
            // 
            sabraLabel5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel5.AutoSize = true;
            sabraLabel5.BackColor = Color.Transparent;
            sabraLabel5.Font = new Font("Cairo ExtraBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sabraLabel5.ForeColor = SystemColors.WindowFrame;
            sabraLabel5.Location = new Point(287, 384);
            sabraLabel5.Name = "sabraLabel5";
            sabraLabel5.RightToLeft = RightToLeft.Yes;
            sabraLabel5.Size = new Size(96, 37);
            sabraLabel5.TabIndex = 33;
            sabraLabel5.Text = "الصافي : ";
            sabraLabel5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = clsTheme.BorderGray;
            panel2.Location = new Point(-11, 368);
            panel2.Name = "panel2";
            panel2.Size = new Size(415, 1);
            panel2.TabIndex = 32;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(12F);
            sabraLabel2.ForeColor = SystemColors.WindowFrame;
            sabraLabel2.Location = new Point(249, 328);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(134, 37);
            sabraLabel2.TabIndex = 31;
            sabraLabel2.Text = "إجمالي الصادر: ";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = clsTheme.BorderGray;
            panel1.Location = new Point(-11, 310);
            panel1.Name = "panel1";
            panel1.Size = new Size(415, 1);
            panel1.TabIndex = 30;
            // 
            // sabraLabel7
            // 
            sabraLabel7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel7.AutoSize = true;
            sabraLabel7.BackColor = Color.Transparent;
            sabraLabel7.Font = clsTheme.Font(12F);
            sabraLabel7.ForeColor = SystemColors.WindowFrame;
            sabraLabel7.Location = new Point(255, 270);
            sabraLabel7.Name = "sabraLabel7";
            sabraLabel7.RightToLeft = RightToLeft.Yes;
            sabraLabel7.Size = new Size(128, 37);
            sabraLabel7.TabIndex = 29;
            sabraLabel7.Text = "إجمالي الوارد: ";
            sabraLabel7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlTreasuryBalance
            // 
            pnlTreasuryBalance.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTreasuryBalance.BackColor = clsTheme.AccentRoyal;
            pnlTreasuryBalance.BorderColor = clsTheme.BorderGray;
            pnlTreasuryBalance.BorderRadius = 15;
            pnlTreasuryBalance.BorderSize = 0;
            pnlTreasuryBalance.Controls.Add(lblTreasuryBalance);
            pnlTreasuryBalance.Controls.Add(sabraLabel1);
            pnlTreasuryBalance.EnableHover = true;
            pnlTreasuryBalance.ForeColor = clsTheme.TextStrong;
            pnlTreasuryBalance.GradientAngle = 90F;
            pnlTreasuryBalance.GradientBottomColor = clsTheme.AccentRoyal;
            pnlTreasuryBalance.GradientTopColor = Color.Transparent;
            pnlTreasuryBalance.HoverBackColor = clsTheme.AccentRoyal;
            pnlTreasuryBalance.HoverBorderColor = clsTheme.Primary;
            pnlTreasuryBalance.HoverBorderSize = 2;
            pnlTreasuryBalance.Location = new Point(25, 27);
            pnlTreasuryBalance.Name = "pnlTreasuryBalance";
            pnlTreasuryBalance.Size = new Size(336, 136);
            pnlTreasuryBalance.TabIndex = 0;
            // 
            // lblTreasuryBalance
            // 
            lblTreasuryBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTreasuryBalance.BackColor = Color.Transparent;
            lblTreasuryBalance.Font = clsTheme.Font(18F, FontStyle.Bold);
            lblTreasuryBalance.ForeColor = clsTheme.Surface;
            lblTreasuryBalance.Location = new Point(3, 61);
            lblTreasuryBalance.Name = "lblTreasuryBalance";
            lblTreasuryBalance.RightToLeft = RightToLeft.Yes;
            lblTreasuryBalance.Size = new Size(330, 56);
            lblTreasuryBalance.TabIndex = 18;
            lblTreasuryBalance.Text = "—";
            lblTreasuryBalance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(12F);
            sabraLabel1.ForeColor = SystemColors.Window;
            sabraLabel1.Location = new Point(82, 13);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(163, 37);
            sabraLabel1.TabIndex = 17;
            sabraLabel1.Text = "رصيد الخزانة الحالي";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvTreasury
            // 
            dgvTreasury.AllowUserToAddRows = false;
            dgvTreasury.AllowUserToDeleteRows = false;
            dgvTreasury.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvTreasury.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTreasury.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTreasury.BackgroundColor = clsTheme.Surface;
            dgvTreasury.BorderStyle = BorderStyle.None;
            dgvTreasury.ButtonBackColor = clsTheme.SlatePale;
            dgvTreasury.ButtonForeColor = clsTheme.SlateMid;
            dgvTreasury.ButtonHoverColor = clsTheme.Border;
            dgvTreasury.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvTreasury.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTreasury.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTreasury.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTreasury.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTreasury.Dock = DockStyle.Fill;
            dgvTreasury.EditableCellBackColor = clsTheme.Surface;
            dgvTreasury.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvTreasury.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvTreasury.EnableHeadersVisualStyles = false;
            dgvTreasury.Font = clsTheme.Font(10F);
            dgvTreasury.GridColor = clsTheme.Border;
            dgvTreasury.GridLineCustomColor = clsTheme.Border;
            dgvTreasury.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvTreasury.HeaderForeColor = clsTheme.SlateStrong;
            dgvTreasury.HeaderHeight = 4;
            dgvTreasury.HoverBackColor = clsTheme.SlatePale;
            dgvTreasury.Location = new Point(406, 239);
            dgvTreasury.Margin = new Padding(30);
            dgvTreasury.MultiSelect = false;
            dgvTreasury.Name = "dgvTreasury";
            dgvTreasury.RightToLeft = RightToLeft.Yes;
            dgvTreasury.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvTreasury.RowBackColor = clsTheme.Surface;
            dgvTreasury.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvTreasury.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvTreasury.RowHeadersVisible = false;
            dgvTreasury.RowHeadersWidth = 51;
            dgvTreasury.RowTemplate.Height = 42;
            dgvTreasury.SelectionBackColor = clsTheme.PrimaryDark;
            dgvTreasury.SelectionForeColor = clsTheme.Surface;
            dgvTreasury.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTreasury.Size = new Size(1106, 796);
            dgvTreasury.TabIndex = 0;
            dgvTreasury.CellContentClick += dgvTreasury_CellContentClick;
            // 
            // ucTreasury
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvTreasury);
            Controls.Add(sabraPanel2);
            Controls.Add(sabraPanel3);
            Controls.Add(sabraPanel1);
            Name = "ucTreasury";
            Load += ucTreasury_Load;
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            sabraPanel3.ResumeLayout(false);
            sabraPanel3.PerformLayout();
            pnlTreasuryBalance.ResumeLayout(false);
            pnlTreasuryBalance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTreasury).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraLabel lblNumberOfInvoices;
        private SabraLabel slblTitleOfTopPanel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraButton sbtnExportAsExcel;
        private SabraButton sbtnPrint;
        private SabraButton sbtnWithdrawal;
        private SabraButton sbtnDeposit;
        private SabraPanel sabraPanel1;
        private SabraPanel sabraPanel2;
        private SabraPanel sabraPanel3;
        private SabraDataGridView dgvTreasury;
        private SabraLabel sabraLabel4;
        private SabraLabel sabraLabel3;
        private SabraDateTimePicker dtpTo;
        private SabraDateTimePicker dtpFrom;
        private SabraComboBox smbxClassification;
        private SabraButton sbtnSearch;
        private SabraPanel pnlTreasuryBalance;
        private SabraLabel lblTreasuryBalance;
        private SabraLabel sabraLabel1;
        private SabraLabel sabraLabel6;
        private SabraLabel sabraLabel5;
        private Panel panel2;
        private SabraLabel sabraLabel2;
        private Panel panel1;
        private SabraLabel sabraLabel7;
        private SabraLabel lblNetBalance;
        private SabraLabel TotalWithdrawals;
        private SabraLabel lblTotalDeposits;
    }
}
