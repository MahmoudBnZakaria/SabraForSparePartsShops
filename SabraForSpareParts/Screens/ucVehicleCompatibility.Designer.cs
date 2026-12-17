namespace SabraForSpareParts.Screens
{
    partial class ucVehicleCompatibility
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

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
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lblAlertsCount = new SabraLabel();
            sbtnAddCompatability = new SabraButton();
            spnlDataGridViewOPtions = new SabraPanel();
            sabraLabel2 = new SabraLabel();
            stxbPartInfo = new SabraTextBox();
            stxbYear = new SabraTextBox();
            sabraLabel1 = new SabraLabel();
            scbxBrand = new SabraComboBox();
            btnSearch = new SabraButton();
            stxbxModel = new SabraTextBox();
            sabraDataGridView1 = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            spnlDataGridViewOPtions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sabraDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lblAlertsCount);
            sabraPanel1.Controls.Add(sbtnAddCompatability);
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
            sabraPanel1.Size = new Size(1663, 111);
            sabraPanel1.TabIndex = 1;
            // 
            // icnDecreasedParts
            // 
            icnDecreasedParts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.Car;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1569, 25);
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
            slblTitleOfTopPanel.Location = new Point(1328, 10);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(235, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "تواقف السيارات";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAlertsCount
            // 
            lblAlertsCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAlertsCount.AutoSize = true;
            lblAlertsCount.BackColor = Color.Transparent;
            lblAlertsCount.Font = clsTheme.Font(12F);
            lblAlertsCount.ForeColor = SystemColors.WindowFrame;
            lblAlertsCount.Location = new Point(1373, 66);
            lblAlertsCount.Name = "lblAlertsCount";
            lblAlertsCount.RightToLeft = RightToLeft.Yes;
            lblAlertsCount.Size = new Size(175, 37);
            lblAlertsCount.TabIndex = 16;
            lblAlertsCount.Text = "ربط القطع بالسيارات";
            lblAlertsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sbtnAddCompatability
            // 
            sbtnAddCompatability.BackColor = clsTheme.AccentRoyal;
            sbtnAddCompatability.BorderColor = clsTheme.AccentDodger;
            sbtnAddCompatability.BorderRadius = 20;
            sbtnAddCompatability.BorderSize = 0;
            sbtnAddCompatability.FlatAppearance.BorderSize = 0;
            sbtnAddCompatability.FlatStyle = FlatStyle.Flat;
            sbtnAddCompatability.Font = clsTheme.Font(12F, FontStyle.Bold);
            sbtnAddCompatability.ForeColor = clsTheme.Surface;
            sbtnAddCompatability.HoverColor = clsTheme.AccentSoft;
            sbtnAddCompatability.IconChar = FontAwesome.Sharp.IconChar.None;
            sbtnAddCompatability.IconColor = clsTheme.TextStrong;
            sbtnAddCompatability.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddCompatability.Location = new Point(25, 25);
            sbtnAddCompatability.Name = "sbtnAddCompatability";
            sbtnAddCompatability.NormalColor = clsTheme.AccentRoyal;
            sbtnAddCompatability.Size = new Size(175, 50);
            sbtnAddCompatability.TabIndex = 17;
            sbtnAddCompatability.Text = "إضافة توافق";
            sbtnAddCompatability.UseVisualStyleBackColor = false;
            sbtnAddCompatability.Click += sbtnAddCompatability_Click;
            // 
            // spnlDataGridViewOPtions
            // 
            spnlDataGridViewOPtions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            spnlDataGridViewOPtions.BackColor = clsTheme.Surface;
            spnlDataGridViewOPtions.BorderColor = clsTheme.BorderGray;
            spnlDataGridViewOPtions.BorderRadius = 15;
            spnlDataGridViewOPtions.BorderSize = 1;
            spnlDataGridViewOPtions.Controls.Add(sabraLabel2);
            spnlDataGridViewOPtions.Controls.Add(stxbPartInfo);
            spnlDataGridViewOPtions.Controls.Add(stxbYear);
            spnlDataGridViewOPtions.Controls.Add(sabraLabel1);
            spnlDataGridViewOPtions.Controls.Add(scbxBrand);
            spnlDataGridViewOPtions.Controls.Add(btnSearch);
            spnlDataGridViewOPtions.Controls.Add(stxbxModel);
            spnlDataGridViewOPtions.EnableHover = true;
            spnlDataGridViewOPtions.ForeColor = clsTheme.TextStrong;
            spnlDataGridViewOPtions.GradientAngle = 90F;
            spnlDataGridViewOPtions.GradientBottomColor = clsTheme.Surface;
            spnlDataGridViewOPtions.GradientTopColor = clsTheme.Surface;
            spnlDataGridViewOPtions.HoverBackColor = clsTheme.SurfaceTint;
            spnlDataGridViewOPtions.HoverBorderColor = clsTheme.Primary;
            spnlDataGridViewOPtions.HoverBorderSize = 2;
            spnlDataGridViewOPtions.Location = new Point(7, 144);
            spnlDataGridViewOPtions.Margin = new Padding(20);
            spnlDataGridViewOPtions.Name = "spnlDataGridViewOPtions";
            spnlDataGridViewOPtions.Size = new Size(1663, 112);
            spnlDataGridViewOPtions.TabIndex = 12;
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(12F);
            sabraLabel2.ForeColor = SystemColors.WindowText;
            sabraLabel2.Location = new Point(596, 36);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(136, 37);
            sabraLabel2.TabIndex = 20;
            sabraLabel2.Text = ":  بحث بالقطعة";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stxbPartInfo
            // 
            stxbPartInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbPartInfo.BackColor = clsTheme.SurfaceSoft;
            stxbPartInfo.BorderRadius = 15;
            stxbPartInfo.BorderSize = 2;
            stxbPartInfo.Font = clsTheme.Font(10F);
            stxbPartInfo.ForeColor = clsTheme.TextBody;
            stxbPartInfo.Location = new Point(278, 35);
            stxbPartInfo.Name = "stxbPartInfo";
            stxbPartInfo.Padding = new Padding(10, 7, 25, 7);
            stxbPartInfo.PlaceholderText = "اسم / باركود / رقم فني..";
            stxbPartInfo.RightToLeft = RightToLeft.Yes;
            stxbPartInfo.SelectedText = "";
            stxbPartInfo.SelectionLength = 0;
            stxbPartInfo.SelectionStart = 0;
            stxbPartInfo.Size = new Size(312, 47);
            stxbPartInfo.TabIndex = 19;
            stxbPartInfo.TabStop = false;
            stxbPartInfo.Texts = "";
            // 
            // stxbYear
            // 
            stxbYear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbYear.BackColor = clsTheme.SurfaceSoft;
            stxbYear.BorderSize = 2;
            stxbYear.Font = clsTheme.Font(10F);
            stxbYear.ForeColor = clsTheme.TextBody;
            stxbYear.Location = new Point(898, 37);
            stxbYear.Name = "stxbYear";
            stxbYear.Padding = new Padding(10, 7, 25, 7);
            stxbYear.PlaceholderText = "السنة    ";
            stxbYear.RightToLeft = RightToLeft.Yes;
            stxbYear.SelectedText = "";
            stxbYear.SelectionLength = 0;
            stxbYear.SelectionStart = 0;
            stxbYear.Size = new Size(144, 47);
            stxbYear.TabIndex = 18;
            stxbYear.TabStop = false;
            stxbYear.Texts = "";
            stxbYear.TextChanged += stxbYear_TextChanged;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(12F);
            sabraLabel1.ForeColor = SystemColors.WindowText;
            sabraLabel1.Location = new Point(1519, 37);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(125, 37);
            sabraLabel1.TabIndex = 17;
            sabraLabel1.Text = ": بحث بالسيارة";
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
            scbxBrand.Location = new Point(1331, 38);
            scbxBrand.Name = "scbxBrand";
            scbxBrand.RightToLeft = RightToLeft.Yes;
            scbxBrand.Size = new Size(182, 36);
            scbxBrand.TabIndex = 13;
            scbxBrand.SelectedIndexChanged += scbxBrand_SelectedIndexChanged;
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
            btnSearch.Location = new Point(49, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = clsTheme.AccentRoyal;
            btnSearch.Size = new Size(129, 43);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "بحث";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // stxbxModel
            // 
            stxbxModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stxbxModel.BackColor = clsTheme.SurfaceSoft;
            stxbxModel.BorderSize = 2;
            stxbxModel.Font = clsTheme.Font(10F);
            stxbxModel.ForeColor = clsTheme.TextBody;
            stxbxModel.Location = new Point(1063, 38);
            stxbxModel.Name = "stxbxModel";
            stxbxModel.Padding = new Padding(10, 7, 25, 7);
            stxbxModel.PlaceholderText = "الموديل...";
            stxbxModel.RightToLeft = RightToLeft.Yes;
            stxbxModel.SelectedText = "";
            stxbxModel.SelectionLength = 0;
            stxbxModel.SelectionStart = 0;
            stxbxModel.Size = new Size(253, 47);
            stxbxModel.TabIndex = 12;
            stxbxModel.TabStop = false;
            stxbxModel.Texts = "";
            stxbxModel.TextChanged += stxbxModel_TextChanged;
            // 
            // sabraDataGridView1
            // 
            sabraDataGridView1.AllowUserToAddRows = false;
            sabraDataGridView1.AllowUserToDeleteRows = false;
            sabraDataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            sabraDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            sabraDataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            sabraDataGridView1.BackgroundColor = clsTheme.Surface;
            sabraDataGridView1.BorderStyle = BorderStyle.None;
            sabraDataGridView1.ButtonBackColor = clsTheme.Surface;
            sabraDataGridView1.ButtonForeColor = clsTheme.SlateMid;
            sabraDataGridView1.ButtonHoverColor = clsTheme.PrimaryTint;
            sabraDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            sabraDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            sabraDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            sabraDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            sabraDataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            sabraDataGridView1.EditableCellBackColor = clsTheme.Surface;
            sabraDataGridView1.EditableCellBorderColor = clsTheme.BorderStrong;
            sabraDataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            sabraDataGridView1.EnableHeadersVisualStyles = false;
            sabraDataGridView1.Font = clsTheme.Font(10F);
            sabraDataGridView1.GridColor = clsTheme.Border;
            sabraDataGridView1.GridLineCustomColor = clsTheme.Border;
            sabraDataGridView1.HeaderBackColor = clsTheme.SurfaceAlt;
            sabraDataGridView1.HeaderForeColor = clsTheme.SlateStrong;
            sabraDataGridView1.HeaderHeight = 4;
            sabraDataGridView1.HoverBackColor = clsTheme.SlatePale;
            sabraDataGridView1.Location = new Point(10, 279);
            sabraDataGridView1.MultiSelect = false;
            sabraDataGridView1.Name = "sabraDataGridView1";
            sabraDataGridView1.ReadOnly = true;
            sabraDataGridView1.RightToLeft = RightToLeft.Yes;
            sabraDataGridView1.RowAlternateBackColor = clsTheme.SurfaceAlt;
            sabraDataGridView1.RowBackColor = clsTheme.Surface;
            sabraDataGridView1.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            sabraDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            sabraDataGridView1.RowHeadersVisible = false;
            sabraDataGridView1.RowHeadersWidth = 51;
            sabraDataGridView1.RowTemplate.Height = 42;
            sabraDataGridView1.SelectionBackColor = clsTheme.PrimaryDark;
            sabraDataGridView1.SelectionForeColor = clsTheme.Surface;
            sabraDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            sabraDataGridView1.Size = new Size(1663, 673);
            sabraDataGridView1.TabIndex = 13;
            sabraDataGridView1.CellContentClick += sabraDataGridView1_CellContentClick;
            // 
            // ucVehicleCompatibility
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(sabraDataGridView1);
            Controls.Add(spnlDataGridViewOPtions);
            Controls.Add(sabraPanel1);
            Name = "ucVehicleCompatibility";
            Size = new Size(1683, 1016);
            Load += ucVehicleCompatibility_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            spnlDataGridViewOPtions.ResumeLayout(false);
            spnlDataGridViewOPtions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)sabraDataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblAlertsCount;
        private SabraButton sbtnAddCompatability;
        private SabraPanel spnlDataGridViewOPtions;
        private SabraButton btnSearch;
        private SabraComboBox scbxBrand;
        private SabraTextBox stxbxModel;
        private SabraLabel sabraLabel1;
        private SabraTextBox stxbYear;
        private SabraLabel sabraLabel2;
        private SabraTextBox stxbPartInfo;
        private SabraDataGridView sabraDataGridView1;
    }
}
