namespace SabraForSpareParts.Screens
{
    partial class ucEmployees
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
            lblNumberOfEmployees = new SabraLabel();
            sbtnAddEmployee = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            dgvEmployee = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(lblNumberOfEmployees);
            sabraPanel1.Controls.Add(sbtnAddEmployee);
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
            sabraPanel1.TabIndex = 7;
            // 
            // lblNumberOfEmployees
            // 
            lblNumberOfEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNumberOfEmployees.BackColor = Color.Transparent;
            lblNumberOfEmployees.Font = clsTheme.Font(12F);
            lblNumberOfEmployees.ForeColor = SystemColors.WindowFrame;
            lblNumberOfEmployees.Location = new Point(1197, 63);
            lblNumberOfEmployees.Name = "lblNumberOfEmployees";
            lblNumberOfEmployees.RightToLeft = RightToLeft.Yes;
            lblNumberOfEmployees.Size = new Size(202, 37);
            lblNumberOfEmployees.TabIndex = 20;
            lblNumberOfEmployees.Text = "3 موظفين";
            lblNumberOfEmployees.TextAlign = ContentAlignment.MiddleRight;
            lblNumberOfEmployees.Click += lblNumberOfEmployees_Click;
            // 
            // sbtnAddEmployee
            // 
            sbtnAddEmployee.BackColor = clsTheme.AccentRoyal;
            sbtnAddEmployee.BorderColor = clsTheme.AccentDodger;
            sbtnAddEmployee.BorderRadius = 15;
            sbtnAddEmployee.BorderSize = 0;
            sbtnAddEmployee.FlatAppearance.BorderSize = 0;
            sbtnAddEmployee.FlatStyle = FlatStyle.Flat;
            sbtnAddEmployee.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddEmployee.ForeColor = clsTheme.Surface;
            sbtnAddEmployee.HoverColor = clsTheme.AccentSoft;
            sbtnAddEmployee.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnAddEmployee.IconColor = clsTheme.Surface;
            sbtnAddEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddEmployee.IconSize = 30;
            sbtnAddEmployee.ImageAlign = ContentAlignment.MiddleRight;
            sbtnAddEmployee.Location = new Point(49, 23);
            sbtnAddEmployee.Name = "sbtnAddEmployee";
            sbtnAddEmployee.NormalColor = clsTheme.AccentRoyal;
            sbtnAddEmployee.Size = new Size(151, 64);
            sbtnAddEmployee.TabIndex = 19;
            sbtnAddEmployee.Text = "إضافة موظف";
            sbtnAddEmployee.TextAlign = ContentAlignment.MiddleLeft;
            sbtnAddEmployee.UseVisualStyleBackColor = false;
            sbtnAddEmployee.Click += sbtnAddEmployee_Click;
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
            icnDecreasedParts.ForeColor = clsTheme.TextDim;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.PeopleGroup;
            icnDecreasedParts.IconColor = clsTheme.TextDim;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 74;
            icnDecreasedParts.Location = new Point(1405, 23);
            icnDecreasedParts.Name = "icnDecreasedParts";
            icnDecreasedParts.Size = new Size(74, 77);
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
            slblTitleOfTopPanel.Location = new Point(1239, 7);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(160, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "الموظفين";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvEmployee
            // 
            dgvEmployee.AllowUserToAddRows = false;
            dgvEmployee.AllowUserToDeleteRows = false;
            dgvEmployee.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvEmployee.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployee.BackgroundColor = clsTheme.Surface;
            dgvEmployee.BorderStyle = BorderStyle.None;
            dgvEmployee.ButtonBackColor = clsTheme.SlatePale;
            dgvEmployee.ButtonForeColor = clsTheme.SlateMid;
            dgvEmployee.ButtonHoverColor = clsTheme.Border;
            dgvEmployee.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvEmployee.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvEmployee.DefaultCellStyle = dataGridViewCellStyle3;
            dgvEmployee.EditableCellBackColor = clsTheme.Surface;
            dgvEmployee.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvEmployee.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvEmployee.EnableHeadersVisualStyles = false;
            dgvEmployee.Font = clsTheme.Font(10F);
            dgvEmployee.GridColor = clsTheme.Border;
            dgvEmployee.GridLineCustomColor = clsTheme.Border;
            dgvEmployee.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvEmployee.HeaderForeColor = clsTheme.SlateStrong;
            dgvEmployee.HeaderHeight = 4;
            dgvEmployee.HoverBackColor = clsTheme.SlatePale;
            dgvEmployee.Location = new Point(10, 156);
            dgvEmployee.MultiSelect = false;
            dgvEmployee.Name = "dgvEmployee";
            dgvEmployee.RightToLeft = RightToLeft.Yes;
            dgvEmployee.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvEmployee.RowBackColor = clsTheme.Surface;
            dgvEmployee.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvEmployee.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvEmployee.RowHeadersVisible = false;
            dgvEmployee.RowHeadersWidth = 51;
            dgvEmployee.RowTemplate.Height = 42;
            dgvEmployee.SelectionBackColor = clsTheme.PrimaryDark;
            dgvEmployee.SelectionForeColor = clsTheme.Surface;
            dgvEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployee.Size = new Size(1479, 813);
            dgvEmployee.TabIndex = 21;
            dgvEmployee.CellContentClick += dgvEmployee_CellContentClick;
            // 
            // ucEmployees
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvEmployee);
            Controls.Add(sabraPanel1);
            Name = "ucEmployees";
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraLabel lblNumberOfEmployees;
        private SabraButton sbtnAddEmployee;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraDataGridView dgvEmployee;
    }
}
