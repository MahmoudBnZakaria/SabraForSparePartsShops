namespace SabraForSpareParts.Screens
{
    partial class ucCustomers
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
            lblNumberOfCustomers = new SabraLabel();
            stbxSearchForCustomer = new SabraTextBox();
            sbtnAddCustomer = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            dgvCustomers = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnSearch);
            sabraPanel1.Controls.Add(lblNumberOfCustomers);
            sabraPanel1.Controls.Add(stbxSearchForCustomer);
            sabraPanel1.Controls.Add(sbtnAddCustomer);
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
            sabraPanel1.Size = new Size(1502, 119);
            sabraPanel1.TabIndex = 6;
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
            sbtnSearch.Location = new Point(576, 27);
            sbtnSearch.Name = "sbtnSearch";
            sbtnSearch.NormalColor = clsTheme.AccentRoyal;
            sbtnSearch.Padding = new Padding(10, 0, 10, 0);
            sbtnSearch.Size = new Size(65, 61);
            sbtnSearch.TabIndex = 22;
            sbtnSearch.TextAlign = ContentAlignment.MiddleLeft;
            sbtnSearch.UseVisualStyleBackColor = false;
            sbtnSearch.Click += sbtnSearch_Click;
            // 
            // lblNumberOfCustomers
            // 
            lblNumberOfCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNumberOfCustomers.AutoSize = true;
            lblNumberOfCustomers.BackColor = Color.Transparent;
            lblNumberOfCustomers.Font = clsTheme.Font(12F);
            lblNumberOfCustomers.ForeColor = SystemColors.WindowFrame;
            lblNumberOfCustomers.Location = new Point(1252, 63);
            lblNumberOfCustomers.Name = "lblNumberOfCustomers";
            lblNumberOfCustomers.RightToLeft = RightToLeft.Yes;
            lblNumberOfCustomers.Size = new Size(149, 37);
            lblNumberOfCustomers.TabIndex = 20;
            lblNumberOfCustomers.Text = "87 عميل مسجل";
            lblNumberOfCustomers.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxSearchForCustomer
            // 
            stbxSearchForCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stbxSearchForCustomer.AutoSize = true;
            stbxSearchForCustomer.BackColor = clsTheme.Surface;
            stbxSearchForCustomer.Font = clsTheme.Font(15F);
            stbxSearchForCustomer.ForeColor = clsTheme.TextBody;
            stbxSearchForCustomer.Location = new Point(647, 26);
            stbxSearchForCustomer.Name = "stbxSearchForCustomer";
            stbxSearchForCustomer.Padding = new Padding(10, 7, 25, 7);
            stbxSearchForCustomer.PlaceholderText = "بحث عن عميل..";
            stbxSearchForCustomer.Required = true;
            stbxSearchForCustomer.RightToLeft = RightToLeft.Yes;
            stbxSearchForCustomer.SelectedText = "";
            stbxSearchForCustomer.SelectionLength = 0;
            stbxSearchForCustomer.SelectionStart = 0;
            stbxSearchForCustomer.Size = new Size(444, 62);
            stbxSearchForCustomer.TabIndex = 21;
            stbxSearchForCustomer.Texts = "";
            // 
            // sbtnAddCustomer
            // 
            sbtnAddCustomer.BackColor = clsTheme.AccentRoyal;
            sbtnAddCustomer.BorderColor = clsTheme.AccentDodger;
            sbtnAddCustomer.BorderRadius = 15;
            sbtnAddCustomer.BorderSize = 0;
            sbtnAddCustomer.FlatAppearance.BorderSize = 0;
            sbtnAddCustomer.FlatStyle = FlatStyle.Flat;
            sbtnAddCustomer.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddCustomer.ForeColor = clsTheme.Surface;
            sbtnAddCustomer.HoverColor = clsTheme.AccentSoft;
            sbtnAddCustomer.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnAddCustomer.IconColor = clsTheme.Surface;
            sbtnAddCustomer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddCustomer.IconSize = 30;
            sbtnAddCustomer.ImageAlign = ContentAlignment.MiddleRight;
            sbtnAddCustomer.Location = new Point(49, 23);
            sbtnAddCustomer.Name = "sbtnAddCustomer";
            sbtnAddCustomer.NormalColor = clsTheme.AccentRoyal;
            sbtnAddCustomer.Size = new Size(151, 64);
            sbtnAddCustomer.TabIndex = 19;
            sbtnAddCustomer.Text = "إضافة عميل";
            sbtnAddCustomer.TextAlign = ContentAlignment.MiddleLeft;
            sbtnAddCustomer.UseVisualStyleBackColor = false;
            sbtnAddCustomer.Click += sbtnAddCustomer_Click;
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
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.PeopleGroup;
            icnDecreasedParts.IconColor = SystemColors.Highlight;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1407, 23);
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
            slblTitleOfTopPanel.Location = new Point(1263, 7);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(123, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "العملاء";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvCustomers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = clsTheme.Surface;
            dgvCustomers.BorderStyle = BorderStyle.Fixed3D;
            dgvCustomers.ButtonBackColor = clsTheme.SlatePale;
            dgvCustomers.ButtonForeColor = clsTheme.SlateMid;
            dgvCustomers.ButtonHoverColor = clsTheme.Border;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCustomers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCustomers.EditableCellBackColor = clsTheme.Surface;
            dgvCustomers.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvCustomers.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.Font = clsTheme.Font(10F);
            dgvCustomers.GridColor = clsTheme.Border;
            dgvCustomers.GridLineCustomColor = clsTheme.Border;
            dgvCustomers.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvCustomers.HeaderForeColor = clsTheme.SlateStrong;
            dgvCustomers.HeaderHeight = 4;
            dgvCustomers.HoverBackColor = clsTheme.SlatePale;
            dgvCustomers.Location = new Point(13, 152);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RightToLeft = RightToLeft.Yes;
            dgvCustomers.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvCustomers.RowBackColor = clsTheme.Surface;
            dgvCustomers.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvCustomers.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.RowTemplate.Height = 42;
            dgvCustomers.SelectionBackColor = clsTheme.PrimaryDark;
            dgvCustomers.SelectionForeColor = clsTheme.Surface;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1476, 838);
            dgvCustomers.TabIndex = 7;
            dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
            // 
            // ucCustomers
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvCustomers);
            Controls.Add(sabraPanel1);
            Name = "ucCustomers";
            Load += ucCustomers_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraLabel lblNumberOfCustomers;
        private SabraButton sbtnAddCustomer;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraDataGridView dgvCustomers;
        private SabraButton sbtnSearch;
        private SabraTextBox stbxSearchForCustomer;
    }
}
