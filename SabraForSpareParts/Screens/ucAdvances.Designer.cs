namespace SabraForSpareParts.Screens
{
    partial class ucAdvances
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
            lblDescription = new SabraLabel();
            sbtnAddAdvance = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            dgvAdvances = new SabraDataGridView();
            AdvanceOptions = new SabraForSpareParts.Controls.SabraContextMenu();
            ctmApprove = new ToolStripMenuItem();
            ctmReject = new ToolStripMenuItem();
            ctmCancelRequest = new ToolStripMenuItem();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAdvances).BeginInit();
            AdvanceOptions.SuspendLayout();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(lblDescription);
            sabraPanel1.Controls.Add(sbtnAddAdvance);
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
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = clsTheme.Font(12F);
            lblDescription.ForeColor = SystemColors.WindowFrame;
            lblDescription.Location = new Point(1222, 63);
            lblDescription.Name = "lblDescription";
            lblDescription.RightToLeft = RightToLeft.Yes;
            lblDescription.Size = new Size(150, 37);
            lblDescription.TabIndex = 20;
            lblDescription.Text = "سلف الموظفين";
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sbtnAddAdvance
            // 
            sbtnAddAdvance.BackColor = clsTheme.AccentRoyal;
            sbtnAddAdvance.BorderColor = clsTheme.AccentDodger;
            sbtnAddAdvance.BorderRadius = 15;
            sbtnAddAdvance.BorderSize = 0;
            sbtnAddAdvance.FlatAppearance.BorderSize = 0;
            sbtnAddAdvance.FlatStyle = FlatStyle.Flat;
            sbtnAddAdvance.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddAdvance.ForeColor = clsTheme.Surface;
            sbtnAddAdvance.HoverColor = clsTheme.AccentSoft;
            sbtnAddAdvance.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnAddAdvance.IconColor = clsTheme.Surface;
            sbtnAddAdvance.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddAdvance.IconSize = 30;
            sbtnAddAdvance.ImageAlign = ContentAlignment.MiddleRight;
            sbtnAddAdvance.Location = new Point(49, 23);
            sbtnAddAdvance.Name = "sbtnAddAdvance";
            sbtnAddAdvance.NormalColor = clsTheme.AccentRoyal;
            sbtnAddAdvance.Size = new Size(151, 64);
            sbtnAddAdvance.TabIndex = 19;
            sbtnAddAdvance.Text = "سلفة جديدة";
            sbtnAddAdvance.TextAlign = ContentAlignment.MiddleLeft;
            sbtnAddAdvance.UseVisualStyleBackColor = false;
            sbtnAddAdvance.Click += sbtnAddAdvance_Click;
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
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.PersonCirclePlus;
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
            slblTitleOfTopPanel.Location = new Point(1258, 7);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(114, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "السلف";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvAdvances
            // 
            dgvAdvances.AllowUserToAddRows = false;
            dgvAdvances.AllowUserToDeleteRows = false;
            dgvAdvances.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvAdvances.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAdvances.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAdvances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdvances.BackgroundColor = clsTheme.Surface;
            dgvAdvances.BorderStyle = BorderStyle.None;
            dgvAdvances.ButtonBackColor = clsTheme.SlatePale;
            dgvAdvances.ButtonForeColor = clsTheme.SlateMid;
            dgvAdvances.ButtonHoverColor = clsTheme.Border;
            dgvAdvances.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvAdvances.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAdvances.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAdvances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAdvances.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAdvances.EditableCellBackColor = clsTheme.Surface;
            dgvAdvances.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvAdvances.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvAdvances.EnableHeadersVisualStyles = false;
            dgvAdvances.Font = clsTheme.Font(10F);
            dgvAdvances.GridColor = clsTheme.Border;
            dgvAdvances.GridLineCustomColor = clsTheme.Border;
            dgvAdvances.HeaderBackColor = clsTheme.SurfaceAlt;
            dgvAdvances.HeaderForeColor = clsTheme.SlateStrong;
            dgvAdvances.HeaderHeight = 4;
            dgvAdvances.HoverBackColor = clsTheme.SlatePale;
            dgvAdvances.Location = new Point(10, 156);
            dgvAdvances.MultiSelect = false;
            dgvAdvances.Name = "dgvAdvances";
            dgvAdvances.RightToLeft = RightToLeft.Yes;
            dgvAdvances.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvAdvances.RowBackColor = clsTheme.Surface;
            dgvAdvances.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvAdvances.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvAdvances.RowHeadersVisible = false;
            dgvAdvances.RowHeadersWidth = 51;
            dgvAdvances.RowTemplate.Height = 42;
            dgvAdvances.SelectionBackColor = clsTheme.PrimaryDark;
            dgvAdvances.SelectionForeColor = clsTheme.Surface;
            dgvAdvances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdvances.Size = new Size(1479, 813);
            dgvAdvances.TabIndex = 21;
            dgvAdvances.CellMouseDown += dgvAdvances_CellMouseDown;
            // 
            // AdvanceOptions
            // 
            AdvanceOptions.AccentColor = Color.FromArgb(35, 105, 170);
            AdvanceOptions.BackColor = clsTheme.Surface;
            AdvanceOptions.BorderColor = Color.Silver;
            AdvanceOptions.Font = new Font("Cairo SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AdvanceOptions.ForeColor = clsTheme.TextBodyDim;
            AdvanceOptions.HoverColor = Color.Gainsboro;
            AdvanceOptions.ImageScalingSize = new Size(20, 20);
            AdvanceOptions.Items.AddRange(new ToolStripItem[] { ctmApprove, ctmReject, ctmCancelRequest });
            AdvanceOptions.MenuBackColor = clsTheme.Surface;
            AdvanceOptions.MenuTextColor = clsTheme.TextBodyDim;
            AdvanceOptions.Name = "ctmCancel";
            AdvanceOptions.PressedColor = Color.FromArgb(225, 235, 245);
            AdvanceOptions.RightToLeft = RightToLeft.Yes;
            AdvanceOptions.ShowCheckMargin = true;
            AdvanceOptions.Size = new Size(200, 118);
            // 
            // ctmApprove
            // 
            ctmApprove.Name = "ctmApprove";
            ctmApprove.Size = new Size(199, 38);
            ctmApprove.Text = "موافقة";
            // 
            // ctmReject
            // 
            ctmReject.Name = "ctmReject";
            ctmReject.Size = new Size(199, 38);
            ctmReject.Text = "رفض";
            // 
            // ctmCancelRequest
            // 
            ctmCancelRequest.Name = "ctmCancelRequest";
            ctmCancelRequest.Size = new Size(199, 38);
            ctmCancelRequest.Text = "إلغاء الطلب";
            // 
            // ucAdvances
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvAdvances);
            Controls.Add(sabraPanel1);
            Name = "ucAdvances";
            Load += ucAdvances_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAdvances).EndInit();
            AdvanceOptions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraLabel lblDescription;
        private SabraButton sbtnAddAdvance;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraDataGridView dgvAdvances;
        private Controls.SabraContextMenu AdvanceOptions;
        private ToolStripMenuItem ctmApprove;
        private ToolStripMenuItem ctmReject;
        private ToolStripMenuItem ctmCancelRequest;
    }
}
