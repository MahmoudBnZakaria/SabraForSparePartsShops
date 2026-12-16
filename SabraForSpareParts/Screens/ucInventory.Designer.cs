namespace SabraForSpareParts.Screens
{
    partial class ucInventory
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            sabraTableLayoutPanel1 = new SabraTableLayoutPanel();
            spnlDataGridViewOPtions = new SabraPanel();
            scbtnDeleteFilters = new SabraButton();
            btnSearch = new SabraButton();
            cmbInventoryStatus = new SabraComboBox();
            scbxBrand = new SabraComboBox();
            scbxClassification = new SabraComboBox();
            stxbxSearch = new SabraTextBox();
            sabraDataGridView1 = new SabraDataGridView();
            dataGridViewButtonColumn1 = new DataGridViewButtonColumn();
            pnlUnpaidInvoices = new SabraPanel();
            lblUnpaidInvoicesDisc = new SabraLabel();
            lblTotalParts = new SabraLabel();
            icnUnpaidInvoices = new FontAwesome.Sharp.IconPictureBox();
            sabraPanel1 = new SabraPanel();
            sabraLabel1 = new SabraLabel();
            lblLowStock = new SabraLabel();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            pnlLowStock = new SabraPanel();
            lblLowStockPartsDisc = new SabraLabel();
            lblZeroStock = new SabraLabel();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            pnlNetProfit = new SabraPanel();
            sabraLabel2 = new SabraLabel();
            lblDiedStock = new SabraLabel();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            pnlSales = new SabraPanel();
            lblSalesDisc = new SabraLabel();
            lblInventoryValue = new SabraLabel();
            icSales = new FontAwesome.Sharp.IconPictureBox();
            dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
            spnlTopPanel = new SabraPanel();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            sbtnAddPart = new SabraButton();
            slblTitleOfTopPanel = new SabraLabel();
            sabraTableLayoutPanel1.SuspendLayout();
            spnlDataGridViewOPtions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sabraDataGridView1).BeginInit();
            pnlUnpaidInvoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnUnpaidInvoices).BeginInit();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            pnlNetProfit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            pnlSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icSales).BeginInit();
            spnlTopPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sabraTableLayoutPanel1
            // 
            sabraTableLayoutPanel1.AutoScroll = true;
            sabraTableLayoutPanel1.BackColor = Color.Transparent;
            sabraTableLayoutPanel1.ColumnCount = 12;
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.333333F));
            sabraTableLayoutPanel1.Controls.Add(spnlDataGridViewOPtions, 0, 1);
            sabraTableLayoutPanel1.Controls.Add(sabraDataGridView1, 0, 2);
            sabraTableLayoutPanel1.Controls.Add(pnlUnpaidInvoices, 0, 0);
            sabraTableLayoutPanel1.Controls.Add(sabraPanel1, 1, 0);
            sabraTableLayoutPanel1.Controls.Add(pnlLowStock, 2, 0);
            sabraTableLayoutPanel1.Controls.Add(pnlNetProfit, 3, 0);
            sabraTableLayoutPanel1.Controls.Add(pnlSales, 4, 0);
            sabraTableLayoutPanel1.Dock = DockStyle.Fill;
            sabraTableLayoutPanel1.ForeColor = clsTheme.TextBodySoft;
            sabraTableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            sabraTableLayoutPanel1.Location = new Point(10, 10);
            sabraTableLayoutPanel1.Margin = new Padding(0);
            sabraTableLayoutPanel1.Name = "sabraTableLayoutPanel1";
            sabraTableLayoutPanel1.Padding = new Padding(30);
            sabraTableLayoutPanel1.RightToLeft = RightToLeft.Yes;
            sabraTableLayoutPanel1.RowCount = 3;
            sabraTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            sabraTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sabraTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sabraTableLayoutPanel1.Rows = 8;
            sabraTableLayoutPanel1.Size = new Size(1608, 1025);
            sabraTableLayoutPanel1.TabIndex = 0;
            // 
            // spnlDataGridViewOPtions
            // 
            spnlDataGridViewOPtions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            spnlDataGridViewOPtions.BackColor = clsTheme.Surface;
            spnlDataGridViewOPtions.BorderColor = clsTheme.BorderGray;
            spnlDataGridViewOPtions.BorderRadius = 15;
            spnlDataGridViewOPtions.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(spnlDataGridViewOPtions, 12);
            spnlDataGridViewOPtions.Controls.Add(scbtnDeleteFilters);
            spnlDataGridViewOPtions.Controls.Add(btnSearch);
            spnlDataGridViewOPtions.Controls.Add(cmbInventoryStatus);
            spnlDataGridViewOPtions.Controls.Add(scbxBrand);
            spnlDataGridViewOPtions.Controls.Add(scbxClassification);
            spnlDataGridViewOPtions.Controls.Add(stxbxSearch);
            spnlDataGridViewOPtions.EnableHover = true;
            spnlDataGridViewOPtions.ForeColor = clsTheme.TextStrong;
            spnlDataGridViewOPtions.GradientAngle = 90F;
            spnlDataGridViewOPtions.GradientBottomColor = clsTheme.Surface;
            spnlDataGridViewOPtions.GradientTopColor = clsTheme.Surface;
            spnlDataGridViewOPtions.HoverBackColor = clsTheme.SurfaceTint;
            spnlDataGridViewOPtions.HoverBorderColor = clsTheme.Primary;
            spnlDataGridViewOPtions.HoverBorderSize = 2;
            spnlDataGridViewOPtions.Location = new Point(50, 290);
            spnlDataGridViewOPtions.Margin = new Padding(0, 20, 20, 20);
            spnlDataGridViewOPtions.Name = "spnlDataGridViewOPtions";
            spnlDataGridViewOPtions.Size = new Size(1528, 80);
            spnlDataGridViewOPtions.TabIndex = 11;
            // 
            // scbtnDeleteFilters
            // 
            scbtnDeleteFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbtnDeleteFilters.BackColor = clsTheme.TextDim;
            scbtnDeleteFilters.BorderColor = clsTheme.AccentDodger;
            scbtnDeleteFilters.BorderRadius = 20;
            scbtnDeleteFilters.BorderSize = 0;
            scbtnDeleteFilters.FlatAppearance.BorderSize = 0;
            scbtnDeleteFilters.FlatStyle = FlatStyle.Flat;
            scbtnDeleteFilters.Font = clsTheme.Font(10F, FontStyle.Bold);
            scbtnDeleteFilters.ForeColor = clsTheme.Surface;
            scbtnDeleteFilters.HoverColor = clsTheme.AccentSoft;
            scbtnDeleteFilters.IconChar = FontAwesome.Sharp.IconChar.DeleteLeft;
            scbtnDeleteFilters.IconColor = clsTheme.SurfaceCream;
            scbtnDeleteFilters.IconFont = FontAwesome.Sharp.IconFont.Auto;
            scbtnDeleteFilters.IconSize = 30;
            scbtnDeleteFilters.ImageAlign = ContentAlignment.MiddleRight;
            scbtnDeleteFilters.Location = new Point(124, 20);
            scbtnDeleteFilters.Name = "scbtnDeleteFilters";
            scbtnDeleteFilters.NormalColor = clsTheme.TextDim;
            scbtnDeleteFilters.Padding = new Padding(10, 0, 10, 0);
            scbtnDeleteFilters.Size = new Size(117, 41);
            scbtnDeleteFilters.TabIndex = 16;
            scbtnDeleteFilters.Text = "مسح";
            scbtnDeleteFilters.TextAlign = ContentAlignment.MiddleLeft;
            scbtnDeleteFilters.UseVisualStyleBackColor = false;
            scbtnDeleteFilters.Click += scbtnDeleteFilters_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = clsTheme.AccentRoyal;
            btnSearch.BorderColor = clsTheme.AccentDodger;
            btnSearch.BorderRadius = 20;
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
            btnSearch.Location = new Point(247, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = clsTheme.AccentRoyal;
            btnSearch.Size = new Size(90, 43);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "بحث";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbInventoryStatus
            // 
            cmbInventoryStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbInventoryStatus.BackColor = clsTheme.SurfaceSoft;
            cmbInventoryStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cmbInventoryStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInventoryStatus.FlatStyle = FlatStyle.Flat;
            cmbInventoryStatus.Font = clsTheme.Font(10F);
            cmbInventoryStatus.ForeColor = clsTheme.TextBody;
            cmbInventoryStatus.FormattingEnabled = true;
            cmbInventoryStatus.ItemHeight = 30;
            cmbInventoryStatus.Items.AddRange(new object[] { "كل التصنيفات", "فرامل", "بواجي", "تعليق" });
            cmbInventoryStatus.Location = new Point(394, 21);
            cmbInventoryStatus.Name = "cmbInventoryStatus";
            cmbInventoryStatus.RightToLeft = RightToLeft.Yes;
            cmbInventoryStatus.Size = new Size(254, 36);
            cmbInventoryStatus.TabIndex = 14;
            cmbInventoryStatus.SelectedIndexChanged += cmbInventoryStatus_SelectedIndexChanged;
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
            scbxBrand.Items.AddRange(new object[] { "كل التصنيفات", "فرامل", "بواجي", "تعليق" });
            scbxBrand.Location = new Point(675, 21);
            scbxBrand.Name = "scbxBrand";
            scbxBrand.RightToLeft = RightToLeft.Yes;
            scbxBrand.Size = new Size(254, 36);
            scbxBrand.TabIndex = 13;
            scbxBrand.SelectedIndexChanged += scbxBrand_SelectedIndexChanged;
            // 
            // scbxClassification
            // 
            scbxClassification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbxClassification.BackColor = clsTheme.SurfaceSoft;
            scbxClassification.DrawMode = DrawMode.OwnerDrawFixed;
            scbxClassification.DropDownStyle = ComboBoxStyle.DropDownList;
            scbxClassification.FlatStyle = FlatStyle.Flat;
            scbxClassification.Font = clsTheme.Font(10F);
            scbxClassification.ForeColor = clsTheme.TextBody;
            scbxClassification.FormattingEnabled = true;
            scbxClassification.ItemHeight = 30;
            scbxClassification.Items.AddRange(new object[] { "كل التصنيفات", "فرامل", "بواجي", "تعليق" });
            scbxClassification.Location = new Point(956, 21);
            scbxClassification.Name = "scbxClassification";
            scbxClassification.RightToLeft = RightToLeft.Yes;
            scbxClassification.Size = new Size(254, 36);
            scbxClassification.TabIndex = 12;
            scbxClassification.SelectedIndexChanged += scbxClassification_SelectedIndexChanged;
            // 
            // stxbxSearch
            // 
            stxbxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbxSearch.BackColor = clsTheme.SurfaceSoft;
            stxbxSearch.BorderSize = 2;
            stxbxSearch.Font = clsTheme.Font(10F);
            stxbxSearch.ForeColor = clsTheme.TextBody;
            stxbxSearch.Location = new Point(1226, 20);
            stxbxSearch.Name = "stxbxSearch";
            stxbxSearch.Padding = new Padding(10, 7, 25, 7);
            stxbxSearch.PlaceholderText = "اسم / باركود / رقم فني..";
            stxbxSearch.RightToLeft = RightToLeft.Yes;
            stxbxSearch.SelectedText = "";
            stxbxSearch.SelectionLength = 0;
            stxbxSearch.SelectionStart = 0;
            stxbxSearch.Size = new Size(284, 47);
            stxbxSearch.TabIndex = 12;
            stxbxSearch.TabStop = false;
            stxbxSearch.Texts = "";
            stxbxSearch.TextChanged += stxbxSearch_TextChanged;
            // 
            // sabraDataGridView1
            // 
            sabraDataGridView1.AllowUserToAddRows = false;
            sabraDataGridView1.AllowUserToDeleteRows = false;
            sabraDataGridView1.AllowUserToOrderColumns = true;
            sabraDataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            sabraDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            sabraDataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sabraDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            sabraDataGridView1.BackgroundColor = clsTheme.Surface;
            sabraDataGridView1.BorderStyle = BorderStyle.None;
            sabraDataGridView1.ButtonBackColor = clsTheme.SlatePale;
            sabraDataGridView1.ButtonForeColor = clsTheme.SlateMid;
            sabraDataGridView1.ButtonHoverColor = clsTheme.Border;
            sabraDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            sabraDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.Surface;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.Surface;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            sabraDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            sabraDataGridView1.ColumnHeadersHeight = 45;
            sabraDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            sabraDataGridView1.Columns.AddRange(new DataGridViewColumn[] { dataGridViewButtonColumn1 });
            sabraTableLayoutPanel1.SetColumnSpan(sabraDataGridView1, 12);
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = clsTheme.Surface;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            sabraDataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
            sabraDataGridView1.EditableCellBackColor = clsTheme.Surface;
            sabraDataGridView1.EditableCellBorderColor = clsTheme.BorderStrong;
            sabraDataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            sabraDataGridView1.EnableHeadersVisualStyles = false;
            sabraDataGridView1.Font = clsTheme.Font(10F);
            sabraDataGridView1.GridColor = clsTheme.Border;
            sabraDataGridView1.GridLineCustomColor = clsTheme.Border;
            sabraDataGridView1.HeaderBackColor = clsTheme.Surface;
            sabraDataGridView1.HeaderForeColor = clsTheme.TextBody;
            sabraDataGridView1.HeaderHeight = 45;
            sabraDataGridView1.HoverBackColor = clsTheme.SlatePale;
            sabraDataGridView1.Location = new Point(50, 410);
            sabraDataGridView1.Margin = new Padding(0, 20, 20, 20);
            sabraDataGridView1.MultiSelect = false;
            sabraDataGridView1.Name = "sabraDataGridView1";
            sabraDataGridView1.ReadOnly = true;
            sabraDataGridView1.RightToLeft = RightToLeft.Yes;
            sabraDataGridView1.RowAlternateBackColor = clsTheme.SurfaceAlt;
            sabraDataGridView1.RowBackColor = clsTheme.Surface;
            sabraDataGridView1.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = clsTheme.Font(10F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle5.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            sabraDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            sabraDataGridView1.RowHeadersVisible = false;
            sabraDataGridView1.RowHeadersWidth = 51;
            sabraDataGridView1.RowHeight = 40;
            sabraTableLayoutPanel1.SetRowSpan(sabraDataGridView1, 5);
            sabraDataGridView1.RowTemplate.Height = 40;
            sabraDataGridView1.SelectionBackColor = clsTheme.PrimaryDark;
            sabraDataGridView1.SelectionForeColor = clsTheme.Surface;
            sabraDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            sabraDataGridView1.Size = new Size(1528, 565);
            sabraDataGridView1.TabIndex = 10;
            sabraDataGridView1.CellContentClick += sabraDataGridView1_CellContentClick;
            // 
            // dataGridViewButtonColumn1
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.ForeColor = clsTheme.TextStrong;
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.Surface;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.TextStrong;
            dataGridViewButtonColumn1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewButtonColumn1.FlatStyle = FlatStyle.Flat;
            dataGridViewButtonColumn1.HeaderText = "الإجراءات";
            dataGridViewButtonColumn1.MinimumWidth = 6;
            dataGridViewButtonColumn1.Name = "dataGridViewButtonColumn1";
            dataGridViewButtonColumn1.ReadOnly = true;
            dataGridViewButtonColumn1.Text = "عرض  تعديل  حركة";
            dataGridViewButtonColumn1.UseColumnTextForButtonValue = true;
            // 
            // pnlUnpaidInvoices
            // 
            pnlUnpaidInvoices.BackColor = clsTheme.Surface;
            pnlUnpaidInvoices.BorderColor = clsTheme.BorderGray;
            pnlUnpaidInvoices.BorderRadius = 15;
            pnlUnpaidInvoices.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(pnlUnpaidInvoices, 2);
            pnlUnpaidInvoices.Controls.Add(lblUnpaidInvoicesDisc);
            pnlUnpaidInvoices.Controls.Add(lblTotalParts);
            pnlUnpaidInvoices.Controls.Add(icnUnpaidInvoices);
            pnlUnpaidInvoices.EnableHover = true;
            pnlUnpaidInvoices.ForeColor = clsTheme.TextStrong;
            pnlUnpaidInvoices.GradientAngle = 90F;
            pnlUnpaidInvoices.GradientBottomColor = clsTheme.Surface;
            pnlUnpaidInvoices.GradientTopColor = clsTheme.Surface;
            pnlUnpaidInvoices.HoverBackColor = clsTheme.SurfaceTint;
            pnlUnpaidInvoices.HoverBorderColor = clsTheme.Primary;
            pnlUnpaidInvoices.HoverBorderSize = 2;
            pnlUnpaidInvoices.Location = new Point(1354, 166);
            pnlUnpaidInvoices.Margin = new Padding(0, 16, 16, 16);
            pnlUnpaidInvoices.Name = "pnlUnpaidInvoices";
            pnlUnpaidInvoices.Size = new Size(224, 88);
            pnlUnpaidInvoices.TabIndex = 9;
            // 
            // lblUnpaidInvoicesDisc
            // 
            lblUnpaidInvoicesDisc.AutoSize = true;
            lblUnpaidInvoicesDisc.BackColor = Color.Transparent;
            lblUnpaidInvoicesDisc.Font = clsTheme.Font(10F);
            lblUnpaidInvoicesDisc.ForeColor = clsTheme.TextDim;
            lblUnpaidInvoicesDisc.Location = new Point(28, 52);
            lblUnpaidInvoicesDisc.Margin = new Padding(0);
            lblUnpaidInvoicesDisc.Name = "lblUnpaidInvoicesDisc";
            lblUnpaidInvoicesDisc.RightToLeft = RightToLeft.Yes;
            lblUnpaidInvoicesDisc.Size = new Size(110, 32);
            lblUnpaidInvoicesDisc.TabIndex = 2;
            lblUnpaidInvoicesDisc.Text = "إجمالي القطع";
            lblUnpaidInvoicesDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalParts
            // 
            lblTotalParts.AutoSize = true;
            lblTotalParts.BackColor = Color.Transparent;
            lblTotalParts.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblTotalParts.ForeColor = clsTheme.TextDim;
            lblTotalParts.IsTitle = true;
            lblTotalParts.Location = new Point(70, 16);
            lblTotalParts.Margin = new Padding(0);
            lblTotalParts.Name = "lblTotalParts";
            lblTotalParts.RightToLeft = RightToLeft.Yes;
            lblTotalParts.Size = new Size(28, 37);
            lblTotalParts.TabIndex = 2;
            lblTotalParts.Text = "—";
            lblTotalParts.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icnUnpaidInvoices
            // 
            icnUnpaidInvoices.BackColor = Color.Transparent;
            icnUnpaidInvoices.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnUnpaidInvoices.ForeColor = SystemColors.ActiveBorder;
            icnUnpaidInvoices.IconChar = FontAwesome.Sharp.IconChar.PuzzlePiece;
            icnUnpaidInvoices.IconColor = SystemColors.ActiveBorder;
            icnUnpaidInvoices.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnUnpaidInvoices.IconSize = 61;
            icnUnpaidInvoices.Location = new Point(141, 9);
            icnUnpaidInvoices.Name = "icnUnpaidInvoices";
            icnUnpaidInvoices.Size = new Size(61, 74);
            icnUnpaidInvoices.SizeMode = PictureBoxSizeMode.Zoom;
            icnUnpaidInvoices.TabIndex = 0;
            icnUnpaidInvoices.TabStop = false;
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(sabraPanel1, 2);
            sabraPanel1.Controls.Add(sabraLabel1);
            sabraPanel1.Controls.Add(lblLowStock);
            sabraPanel1.Controls.Add(iconPictureBox2);
            sabraPanel1.Dock = DockStyle.Fill;
            sabraPanel1.EnableHover = true;
            sabraPanel1.ForeColor = clsTheme.TextStrong;
            sabraPanel1.GradientAngle = 90F;
            sabraPanel1.GradientBottomColor = clsTheme.Surface;
            sabraPanel1.GradientTopColor = clsTheme.Surface;
            sabraPanel1.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel1.HoverBorderColor = clsTheme.Primary;
            sabraPanel1.HoverBorderSize = 2;
            sabraPanel1.Location = new Point(1081, 165);
            sabraPanel1.Margin = new Padding(15);
            sabraPanel1.Name = "sabraPanel1";
            sabraPanel1.Size = new Size(226, 90);
            sabraPanel1.TabIndex = 7;
            // 
            // sabraLabel1
            // 
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(10F);
            sabraLabel1.ForeColor = clsTheme.TextDim;
            sabraLabel1.Location = new Point(26, 53);
            sabraLabel1.Margin = new Padding(0);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(122, 32);
            sabraLabel1.TabIndex = 2;
            sabraLabel1.Text = "مخزون منخفض";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.BackColor = Color.Transparent;
            lblLowStock.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblLowStock.ForeColor = clsTheme.DangerDeep;
            lblLowStock.IsTitle = true;
            lblLowStock.Location = new Point(49, 19);
            lblLowStock.Margin = new Padding(0);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.RightToLeft = RightToLeft.Yes;
            lblLowStock.Size = new Size(72, 37);
            lblLowStock.TabIndex = 2;
            lblLowStock.Text = "—";
            lblLowStock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = Color.Transparent;
            iconPictureBox2.ForeColor = clsTheme.DangerDeep;
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.LongArrowDown;
            iconPictureBox2.IconColor = clsTheme.DangerDeep;
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 63;
            iconPictureBox2.Location = new Point(151, 10);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(63, 70);
            iconPictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox2.TabIndex = 0;
            iconPictureBox2.TabStop = false;
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = clsTheme.Surface;
            pnlLowStock.BorderColor = clsTheme.BorderGray;
            pnlLowStock.BorderRadius = 15;
            pnlLowStock.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(pnlLowStock, 2);
            pnlLowStock.Controls.Add(lblLowStockPartsDisc);
            pnlLowStock.Controls.Add(lblZeroStock);
            pnlLowStock.Controls.Add(icnDecreasedParts);
            pnlLowStock.EnableHover = true;
            pnlLowStock.ForeColor = clsTheme.TextStrong;
            pnlLowStock.GradientAngle = 90F;
            pnlLowStock.GradientBottomColor = clsTheme.Surface;
            pnlLowStock.GradientTopColor = clsTheme.Surface;
            pnlLowStock.HoverBackColor = clsTheme.SurfaceTint;
            pnlLowStock.HoverBorderColor = clsTheme.Primary;
            pnlLowStock.HoverBorderSize = 2;
            pnlLowStock.Location = new Point(825, 165);
            pnlLowStock.Margin = new Padding(15);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(226, 90);
            pnlLowStock.TabIndex = 8;
            // 
            // lblLowStockPartsDisc
            // 
            lblLowStockPartsDisc.AutoSize = true;
            lblLowStockPartsDisc.BackColor = Color.Transparent;
            lblLowStockPartsDisc.Font = clsTheme.Font(10F);
            lblLowStockPartsDisc.ForeColor = clsTheme.TextDim;
            lblLowStockPartsDisc.Location = new Point(40, 53);
            lblLowStockPartsDisc.Margin = new Padding(0);
            lblLowStockPartsDisc.Name = "lblLowStockPartsDisc";
            lblLowStockPartsDisc.RightToLeft = RightToLeft.Yes;
            lblLowStockPartsDisc.Size = new Size(94, 32);
            lblLowStockPartsDisc.TabIndex = 2;
            lblLowStockPartsDisc.Text = "مخزون صفر";
            lblLowStockPartsDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblZeroStock
            // 
            lblZeroStock.AutoSize = true;
            lblZeroStock.BackColor = Color.Transparent;
            lblZeroStock.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblZeroStock.ForeColor = Color.DarkRed;
            lblZeroStock.IsTitle = true;
            lblZeroStock.Location = new Point(72, 19);
            lblZeroStock.Margin = new Padding(0);
            lblZeroStock.Name = "lblZeroStock";
            lblZeroStock.RightToLeft = RightToLeft.Yes;
            lblZeroStock.Size = new Size(39, 37);
            lblZeroStock.TabIndex = 2;
            lblZeroStock.Text = "—";
            lblZeroStock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icnDecreasedParts
            // 
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = clsTheme.DangerBrown;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.Warning;
            icnDecreasedParts.IconColor = clsTheme.DangerBrown;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 60;
            icnDecreasedParts.Location = new Point(150, 10);
            icnDecreasedParts.Name = "icnDecreasedParts";
            icnDecreasedParts.Size = new Size(60, 75);
            icnDecreasedParts.SizeMode = PictureBoxSizeMode.Zoom;
            icnDecreasedParts.TabIndex = 0;
            icnDecreasedParts.TabStop = false;
            // 
            // pnlNetProfit
            // 
            pnlNetProfit.BackColor = clsTheme.Surface;
            pnlNetProfit.BorderColor = clsTheme.BorderGray;
            pnlNetProfit.BorderRadius = 15;
            pnlNetProfit.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(pnlNetProfit, 2);
            pnlNetProfit.Controls.Add(sabraLabel2);
            pnlNetProfit.Controls.Add(lblDiedStock);
            pnlNetProfit.Controls.Add(iconPictureBox1);
            pnlNetProfit.EnableHover = true;
            pnlNetProfit.ForeColor = clsTheme.TextStrong;
            pnlNetProfit.GradientAngle = 90F;
            pnlNetProfit.GradientBottomColor = clsTheme.Surface;
            pnlNetProfit.GradientTopColor = clsTheme.Surface;
            pnlNetProfit.HoverBackColor = clsTheme.SurfaceTint;
            pnlNetProfit.HoverBorderColor = clsTheme.Primary;
            pnlNetProfit.HoverBorderSize = 2;
            pnlNetProfit.Location = new Point(569, 165);
            pnlNetProfit.Margin = new Padding(15);
            pnlNetProfit.Name = "pnlNetProfit";
            pnlNetProfit.Size = new Size(226, 90);
            pnlNetProfit.TabIndex = 7;
            // 
            // sabraLabel2
            // 
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(10F);
            sabraLabel2.ForeColor = clsTheme.TextDim;
            sabraLabel2.Location = new Point(34, 53);
            sabraLabel2.Margin = new Padding(0);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(94, 32);
            sabraLabel2.TabIndex = 2;
            sabraLabel2.Text = "مخزون ميت";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiedStock
            // 
            lblDiedStock.AutoSize = true;
            lblDiedStock.BackColor = Color.Transparent;
            lblDiedStock.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblDiedStock.ForeColor = clsTheme.WarningDeep;
            lblDiedStock.IsTitle = true;
            lblDiedStock.Location = new Point(60, 19);
            lblDiedStock.Margin = new Padding(0);
            lblDiedStock.Name = "lblDiedStock";
            lblDiedStock.RightToLeft = RightToLeft.Yes;
            lblDiedStock.Size = new Size(50, 37);
            lblDiedStock.TabIndex = 2;
            lblDiedStock.Text = "—";
            lblDiedStock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.Transparent;
            iconPictureBox1.ForeColor = clsTheme.WarningDeep;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.PauseCircle;
            iconPictureBox1.IconColor = clsTheme.WarningDeep;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 63;
            iconPictureBox1.Location = new Point(148, 10);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(63, 72);
            iconPictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox1.TabIndex = 0;
            iconPictureBox1.TabStop = false;
            // 
            // pnlSales
            // 
            pnlSales.BackColor = clsTheme.Surface;
            pnlSales.BorderColor = clsTheme.BorderGray;
            pnlSales.BorderRadius = 15;
            pnlSales.BorderSize = 1;
            sabraTableLayoutPanel1.SetColumnSpan(pnlSales, 4);
            pnlSales.Controls.Add(lblSalesDisc);
            pnlSales.Controls.Add(lblInventoryValue);
            pnlSales.Controls.Add(icSales);
            pnlSales.EnableHover = true;
            pnlSales.ForeColor = clsTheme.TextStrong;
            pnlSales.GradientAngle = 90F;
            pnlSales.GradientBottomColor = clsTheme.Surface;
            pnlSales.GradientTopColor = clsTheme.Surface;
            pnlSales.HoverBackColor = clsTheme.SurfaceTint;
            pnlSales.HoverBorderColor = clsTheme.Primary;
            pnlSales.HoverBorderSize = 2;
            pnlSales.Location = new Point(45, 165);
            pnlSales.Margin = new Padding(15);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(494, 90);
            pnlSales.TabIndex = 6;
            // 
            // lblSalesDisc
            // 
            lblSalesDisc.AutoSize = true;
            lblSalesDisc.BackColor = Color.Transparent;
            lblSalesDisc.Font = clsTheme.Font(10F);
            lblSalesDisc.ForeColor = clsTheme.TextDim;
            lblSalesDisc.Location = new Point(147, 52);
            lblSalesDisc.Margin = new Padding(0);
            lblSalesDisc.Name = "lblSalesDisc";
            lblSalesDisc.RightToLeft = RightToLeft.Yes;
            lblSalesDisc.Size = new Size(114, 32);
            lblSalesDisc.TabIndex = 2;
            lblSalesDisc.Text = "قيمة المخزون ";
            lblSalesDisc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblInventoryValue
            // 
            lblInventoryValue.AutoSize = true;
            lblInventoryValue.BackColor = Color.Transparent;
            lblInventoryValue.Font = clsTheme.Font(12F, FontStyle.Bold);
            lblInventoryValue.ForeColor = clsTheme.AccentRoyal;
            lblInventoryValue.IsTitle = true;
            lblInventoryValue.Location = new Point(169, 15);
            lblInventoryValue.Margin = new Padding(0);
            lblInventoryValue.Name = "lblInventoryValue";
            lblInventoryValue.RightToLeft = RightToLeft.Yes;
            lblInventoryValue.Size = new Size(72, 37);
            lblInventoryValue.TabIndex = 2;
            lblInventoryValue.Text = "—";
            lblInventoryValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icSales
            // 
            icSales.BackColor = Color.Transparent;
            icSales.ForeColor = clsTheme.AccentRoyal;
            icSales.IconChar = FontAwesome.Sharp.IconChar.MoneyBill1Wave;
            icSales.IconColor = clsTheme.AccentRoyal;
            icSales.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icSales.IconSize = 72;
            icSales.Location = new Point(319, 10);
            icSales.Name = "icSales";
            icSales.Size = new Size(76, 72);
            icSales.SizeMode = PictureBoxSizeMode.Zoom;
            icSales.TabIndex = 0;
            icSales.TabStop = false;
            // 
            // dataGridViewButtonColumn2
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = clsTheme.Surface;
            dataGridViewCellStyle6.ForeColor = clsTheme.TextStrong;
            dataGridViewCellStyle6.SelectionBackColor = clsTheme.Surface;
            dataGridViewCellStyle6.SelectionForeColor = clsTheme.TextStrong;
            dataGridViewButtonColumn2.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewButtonColumn2.FlatStyle = FlatStyle.Flat;
            dataGridViewButtonColumn2.HeaderText = "الإجراءات";
            dataGridViewButtonColumn2.MinimumWidth = 6;
            dataGridViewButtonColumn2.Name = "dataGridViewButtonColumn2";
            dataGridViewButtonColumn2.ReadOnly = true;
            dataGridViewButtonColumn2.Text = "عرض  تعديل  حركة";
            dataGridViewButtonColumn2.UseColumnTextForButtonValue = true;
            dataGridViewButtonColumn2.Width = 125;
            // 
            // spnlTopPanel
            // 
            spnlTopPanel.BackColor = clsTheme.Surface;
            spnlTopPanel.BorderColor = clsTheme.BorderGray;
            spnlTopPanel.BorderRadius = 15;
            spnlTopPanel.BorderSize = 0;
            spnlTopPanel.Controls.Add(sbtnPrint);
            spnlTopPanel.Controls.Add(sbtnExportAsExcel);
            spnlTopPanel.Controls.Add(sbtnAddPart);
            spnlTopPanel.Controls.Add(slblTitleOfTopPanel);
            spnlTopPanel.Dock = DockStyle.Top;
            spnlTopPanel.EnableHover = true;
            spnlTopPanel.ForeColor = clsTheme.TextStrong;
            spnlTopPanel.GradientAngle = 90F;
            spnlTopPanel.GradientBottomColor = clsTheme.Surface;
            spnlTopPanel.GradientTopColor = clsTheme.Surface;
            spnlTopPanel.HoverBackColor = clsTheme.SurfaceTint;
            spnlTopPanel.HoverBorderColor = clsTheme.Primary;
            spnlTopPanel.HoverBorderSize = 2;
            spnlTopPanel.Location = new Point(10, 10);
            spnlTopPanel.Name = "spnlTopPanel";
            spnlTopPanel.Size = new Size(1608, 108);
            spnlTopPanel.TabIndex = 1;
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
            sbtnPrint.Location = new Point(411, 26);
            sbtnPrint.Name = "sbtnPrint";
            sbtnPrint.NormalColor = clsTheme.TextDim;
            sbtnPrint.Padding = new Padding(10, 0, 10, 0);
            sbtnPrint.Size = new Size(127, 41);
            sbtnPrint.TabIndex = 6;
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
            sbtnExportAsExcel.Location = new Point(240, 26);
            sbtnExportAsExcel.Name = "sbtnExportAsExcel";
            sbtnExportAsExcel.NormalColor = clsTheme.Success;
            sbtnExportAsExcel.Padding = new Padding(10, 0, 10, 0);
            sbtnExportAsExcel.Size = new Size(157, 41);
            sbtnExportAsExcel.TabIndex = 5;
            sbtnExportAsExcel.Text = "تصدير Excel";
            sbtnExportAsExcel.TextAlign = ContentAlignment.MiddleLeft;
            sbtnExportAsExcel.UseVisualStyleBackColor = false;
            sbtnExportAsExcel.Click += sbtnExportAsExcel_Click;
            // 
            // sbtnAddPart
            // 
            sbtnAddPart.BackColor = clsTheme.AccentRoyal;
            sbtnAddPart.BorderColor = clsTheme.AccentDodger;
            sbtnAddPart.BorderRadius = 20;
            sbtnAddPart.BorderSize = 0;
            sbtnAddPart.FlatAppearance.BorderSize = 0;
            sbtnAddPart.FlatStyle = FlatStyle.Flat;
            sbtnAddPart.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddPart.ForeColor = clsTheme.Surface;
            sbtnAddPart.HoverColor = clsTheme.AccentSoft;
            sbtnAddPart.IconChar = FontAwesome.Sharp.IconChar.None;
            sbtnAddPart.IconColor = clsTheme.TextStrong;
            sbtnAddPart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddPart.Location = new Point(22, 26);
            sbtnAddPart.Name = "sbtnAddPart";
            sbtnAddPart.NormalColor = clsTheme.AccentRoyal;
            sbtnAddPart.Size = new Size(204, 41);
            sbtnAddPart.TabIndex = 3;
            sbtnAddPart.Text = "  إضافة قطعة  + ";
            sbtnAddPart.UseVisualStyleBackColor = false;
            sbtnAddPart.Click += sbtnAddPart_Click;
            // 
            // slblTitleOfTopPanel
            // 
            slblTitleOfTopPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblTitleOfTopPanel.AutoSize = true;
            slblTitleOfTopPanel.BackColor = Color.Transparent;
            slblTitleOfTopPanel.BorderColor = clsTheme.TextStrong;
            slblTitleOfTopPanel.Font = clsTheme.Font(12F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextStrong;
            slblTitleOfTopPanel.IsTitle = true;
            slblTitleOfTopPanel.Location = new Point(1445, 30);
            slblTitleOfTopPanel.Margin = new Padding(0);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(144, 37);
            slblTitleOfTopPanel.TabIndex = 0;
            slblTitleOfTopPanel.Text = "قائمة المخزون";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ucInventory
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(spnlTopPanel);
            Controls.Add(sabraTableLayoutPanel1);
            Name = "ucInventory";
            Size = new Size(1628, 1045);
            Load += ucInventory_Load;
            sabraTableLayoutPanel1.ResumeLayout(false);
            spnlDataGridViewOPtions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)sabraDataGridView1).EndInit();
            pnlUnpaidInvoices.ResumeLayout(false);
            pnlUnpaidInvoices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnUnpaidInvoices).EndInit();
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            pnlNetProfit.ResumeLayout(false);
            pnlNetProfit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            pnlSales.ResumeLayout(false);
            pnlSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icSales).EndInit();
            spnlTopPanel.ResumeLayout(false);
            spnlTopPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SabraTableLayoutPanel sabraTableLayoutPanel1;
        private SabraPanel spnlTopPanel;
        private SabraButton sbtnAddPart;
        private SabraLabel slblTitleOfTopPanel;
        private SabraButton sbtnExportAsExcel;
        private SabraButton sbtnPrint;
        private SabraPanel sabraPanel1;
        private SabraLabel sabraLabel1;
        private SabraLabel lblLowStock;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private SabraPanel pnlLowStock;
        private SabraLabel lblLowStockPartsDisc;
        private SabraLabel lblZeroStock;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraPanel pnlNetProfit;
        private SabraLabel sabraLabel2;
        private SabraLabel lblDiedStock;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private SabraPanel pnlUnpaidInvoices;
        private SabraLabel lblUnpaidInvoicesDisc;
        private SabraLabel lblTotalParts;
        private FontAwesome.Sharp.IconPictureBox icnUnpaidInvoices;
        private SabraPanel pnlSales;
        private SabraLabel lblSalesDisc;
        private SabraLabel lblInventoryValue;
        private FontAwesome.Sharp.IconPictureBox icSales;
        private SabraPanel spnlDataGridViewOPtions;
        private SabraDataGridView sabraDataGridView1;
        private DataGridViewButtonColumn dataGridViewButtonColumn2;
        private DataGridViewButtonColumn dataGridViewButtonColumn1;
        private SabraTextBox stxbxSearch;
        private SabraComboBox scbxClassification;
        private SabraButton btnSearch;
        private SabraComboBox cmbInventoryStatus;
        private SabraComboBox scbxBrand;
        private SabraButton scbtnDeleteFilters;
    }
}
