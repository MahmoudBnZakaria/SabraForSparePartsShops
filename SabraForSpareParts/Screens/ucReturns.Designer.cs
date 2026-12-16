namespace SabraForSpareParts.Screens
{
    partial class ucReturns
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
            sbtnAddNewReturn = new SabraButton();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lbl = new SabraLabel();
            sdgvReturns = new SabraDataGridView();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sdgvReturns).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnAddNewReturn);
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lbl);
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
            sabraPanel1.TabIndex = 4;
            // 
            // sbtnAddNewReturn
            // 
            sbtnAddNewReturn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sbtnAddNewReturn.BackColor = clsTheme.AccentRoyal;
            sbtnAddNewReturn.BorderColor = clsTheme.AccentDodger;
            sbtnAddNewReturn.BorderRadius = 20;
            sbtnAddNewReturn.BorderSize = 0;
            sbtnAddNewReturn.FlatAppearance.BorderSize = 0;
            sbtnAddNewReturn.FlatStyle = FlatStyle.Flat;
            sbtnAddNewReturn.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnAddNewReturn.ForeColor = clsTheme.Surface;
            sbtnAddNewReturn.HoverColor = clsTheme.AccentSoft;
            sbtnAddNewReturn.IconChar = FontAwesome.Sharp.IconChar.Add;
            sbtnAddNewReturn.IconColor = clsTheme.Surface;
            sbtnAddNewReturn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnAddNewReturn.IconSize = 30;
            sbtnAddNewReturn.ImageAlign = ContentAlignment.MiddleRight;
            sbtnAddNewReturn.Location = new Point(47, 35);
            sbtnAddNewReturn.Name = "sbtnAddNewReturn";
            sbtnAddNewReturn.NormalColor = clsTheme.AccentRoyal;
            sbtnAddNewReturn.Size = new Size(151, 41);
            sbtnAddNewReturn.TabIndex = 19;
            sbtnAddNewReturn.Text = "مرتجع جديد";
            sbtnAddNewReturn.TextAlign = ContentAlignment.MiddleRight;
            sbtnAddNewReturn.UseVisualStyleBackColor = false;
            sbtnAddNewReturn.Click += sbtnAddNewReturn_Click;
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
            sbtnPrint.TextAlign = ContentAlignment.MiddleRight;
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
            sbtnExportAsExcel.TextAlign = ContentAlignment.MiddleRight;
            sbtnExportAsExcel.UseVisualStyleBackColor = false;
            sbtnExportAsExcel.Click += sbtnExportAsExcel_Click;
            // 
            // icnDecreasedParts
            // 
            icnDecreasedParts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icnDecreasedParts.BackColor = Color.Transparent;
            icnDecreasedParts.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            icnDecreasedParts.ForeColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.Retweet;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1522, 25);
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
            slblTitleOfTopPanel.BorderColor = clsTheme.AccentDodger;
            slblTitleOfTopPanel.BorderRadius = 8;
            slblTitleOfTopPanel.BorderSize = 0;
            slblTitleOfTopPanel.Font = clsTheme.Font(18F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextBodySoft;
            slblTitleOfTopPanel.Location = new Point(1356, 20);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.Size = new Size(160, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "المرتجعات";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl
            // 
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbl.AutoSize = true;
            lbl.BackColor = Color.Transparent;
            lbl.BorderColor = clsTheme.AccentDodger;
            lbl.BorderRadius = 8;
            lbl.BorderSize = 0;
            lbl.Font = clsTheme.Font(12F);
            lbl.ForeColor = SystemColors.WindowFrame;
            lbl.Location = new Point(1353, 64);
            lbl.Name = "lbl";
            lbl.Size = new Size(163, 37);
            lbl.TabIndex = 16;
            lbl.Text = "تسجل إرجاع القطع";
            lbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sdgvReturns
            // 
            sdgvReturns.AllowUserToAddRows = false;
            sdgvReturns.AllowUserToDeleteRows = false;
            sdgvReturns.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            sdgvReturns.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            sdgvReturns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sdgvReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            sdgvReturns.BackgroundColor = clsTheme.Surface;
            sdgvReturns.BorderStyle = BorderStyle.None;
            sdgvReturns.ButtonBackColor = clsTheme.Surface;
            sdgvReturns.ButtonForeColor = clsTheme.SlateMid;
            sdgvReturns.ButtonHoverColor = clsTheme.PrimaryTint;
            sdgvReturns.CellBorderStyle = DataGridViewCellBorderStyle.None;
            sdgvReturns.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.SlateStrong;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            sdgvReturns.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            sdgvReturns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = clsTheme.Surface;
            dataGridViewCellStyle3.Font = clsTheme.Font(10F);
            dataGridViewCellStyle3.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle3.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            sdgvReturns.DefaultCellStyle = dataGridViewCellStyle3;
            sdgvReturns.EnableHeadersVisualStyles = false;
            sdgvReturns.Font = clsTheme.Font(10F);
            sdgvReturns.GridColor = clsTheme.Border;
            sdgvReturns.GridLineCustomColor = clsTheme.Border;
            sdgvReturns.HeaderBackColor = clsTheme.SurfaceAlt;
            sdgvReturns.HeaderForeColor = clsTheme.SlateStrong;
            sdgvReturns.HeaderHeight = 4;
            sdgvReturns.HoverBackColor = clsTheme.SlatePale;
            sdgvReturns.Location = new Point(10, 149);
            sdgvReturns.MultiSelect = false;
            sdgvReturns.Name = "sdgvReturns";
            sdgvReturns.ReadOnly = true;
            sdgvReturns.RightToLeft = RightToLeft.Yes;
            sdgvReturns.RowAlternateBackColor = clsTheme.SurfaceAlt;
            sdgvReturns.RowBackColor = clsTheme.Surface;
            sdgvReturns.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            sdgvReturns.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            sdgvReturns.RowHeadersVisible = false;
            sdgvReturns.RowHeadersWidth = 51;
            sdgvReturns.RowTemplate.Height = 42;
            sdgvReturns.SelectionBackColor = clsTheme.PrimaryDark;
            sdgvReturns.SelectionForeColor = clsTheme.Surface;
            sdgvReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            sdgvReturns.Size = new Size(1605, 768);
            sdgvReturns.TabIndex = 5;
            sdgvReturns.CellContentClick += sdgvReturns_CellContentClick;
            // 
            // ucReturns
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(sdgvReturns);
            Controls.Add(sabraPanel1);
            Name = "ucReturns";
            Size = new Size(1628, 1045);
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)sdgvReturns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private SabraButton sbtnAddNewReturn;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lbl;
        private SabraDataGridView sdgvReturns;
    }
}
