namespace SabraForSpareParts.Screens
{
    partial class ucInventoryTransactions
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
            sabraPanel1 = new SabraPanel();
            sbtnPrint = new SabraButton();
            sbtnExportAsExcel = new SabraButton();
            icnDecreasedParts = new FontAwesome.Sharp.IconPictureBox();
            slblTitleOfTopPanel = new SabraLabel();
            lblAlertsCount = new SabraLabel();
            spnlDataGridViewOPtions = new SabraPanel();
            sabraDateTimePicker1 = new SabraDateTimePicker();
            scbtnRestFilters = new SabraButton();
            btnSearch = new SabraButton();
            smbxAllUsers = new SabraComboBox();
            cstbxMovements = new SabraComboBox();
            stxbxPartName = new SabraTextBox();
            dgvInventoryTransactions = new SabraDataGridView();
            dataGridViewButtonColumn1 = new DataGridViewButtonColumn();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            spnlDataGridViewOPtions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventoryTransactions).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sbtnPrint);
            sabraPanel1.Controls.Add(sbtnExportAsExcel);
            sabraPanel1.Controls.Add(icnDecreasedParts);
            sabraPanel1.Controls.Add(slblTitleOfTopPanel);
            sabraPanel1.Controls.Add(lblAlertsCount);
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
            sabraPanel1.TabIndex = 2;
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
            sbtnPrint.Location = new Point(211, 23);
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
            sbtnExportAsExcel.Location = new Point(40, 23);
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
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.ArrowRightArrowLeft;
            icnDecreasedParts.IconColor = clsTheme.AccentRoyal;
            icnDecreasedParts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icnDecreasedParts.IconSize = 65;
            icnDecreasedParts.Location = new Point(1407, 25);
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
            slblTitleOfTopPanel.Location = new Point(1105, 10);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(281, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "سجل حركة المخزون";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAlertsCount
            // 
            lblAlertsCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAlertsCount.AutoSize = true;
            lblAlertsCount.BackColor = Color.Transparent;
            lblAlertsCount.Font = clsTheme.Font(12F);
            lblAlertsCount.ForeColor = SystemColors.WindowFrame;
            lblAlertsCount.Location = new Point(1211, 66);
            lblAlertsCount.Name = "lblAlertsCount";
            lblAlertsCount.RightToLeft = RightToLeft.Yes;
            lblAlertsCount.Size = new Size(178, 37);
            lblAlertsCount.TabIndex = 16;
            lblAlertsCount.Text = "كل تغير في الكميات";
            lblAlertsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // spnlDataGridViewOPtions
            // 
            spnlDataGridViewOPtions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            spnlDataGridViewOPtions.BackColor = clsTheme.Surface;
            spnlDataGridViewOPtions.BorderColor = clsTheme.BorderGray;
            spnlDataGridViewOPtions.BorderRadius = 15;
            spnlDataGridViewOPtions.BorderSize = 1;
            spnlDataGridViewOPtions.Controls.Add(sabraDateTimePicker1);
            spnlDataGridViewOPtions.Controls.Add(scbtnRestFilters);
            spnlDataGridViewOPtions.Controls.Add(btnSearch);
            spnlDataGridViewOPtions.Controls.Add(smbxAllUsers);
            spnlDataGridViewOPtions.Controls.Add(cstbxMovements);
            spnlDataGridViewOPtions.Controls.Add(stxbxPartName);
            spnlDataGridViewOPtions.EnableHover = true;
            spnlDataGridViewOPtions.ForeColor = clsTheme.TextStrong;
            spnlDataGridViewOPtions.GradientAngle = 90F;
            spnlDataGridViewOPtions.GradientBottomColor = clsTheme.Surface;
            spnlDataGridViewOPtions.GradientTopColor = clsTheme.Surface;
            spnlDataGridViewOPtions.HoverBackColor = clsTheme.SurfaceTint;
            spnlDataGridViewOPtions.HoverBorderColor = clsTheme.Primary;
            spnlDataGridViewOPtions.HoverBorderSize = 2;
            spnlDataGridViewOPtions.Location = new Point(10, 144);
            spnlDataGridViewOPtions.Margin = new Padding(20);
            spnlDataGridViewOPtions.Name = "spnlDataGridViewOPtions";
            spnlDataGridViewOPtions.Size = new Size(1479, 112);
            spnlDataGridViewOPtions.TabIndex = 13;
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
            sabraDateTimePicker1.Location = new Point(647, 33);
            sabraDateTimePicker1.MinimumSize = new Size(180, 45);
            sabraDateTimePicker1.Name = "sabraDateTimePicker1";
            sabraDateTimePicker1.RightToLeft = RightToLeft.Yes;
            sabraDateTimePicker1.ShowCheckBox = false;
            sabraDateTimePicker1.Size = new Size(275, 45);
            sabraDateTimePicker1.SkinColor = clsTheme.Surface;
            sabraDateTimePicker1.TabIndex = 15;
            sabraDateTimePicker1.TextColor = clsTheme.TextBodyDim;
            sabraDateTimePicker1.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            // 
            // scbtnRestFilters
            // 
            scbtnRestFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scbtnRestFilters.BackColor = clsTheme.TextDim;
            scbtnRestFilters.BorderColor = clsTheme.AccentDodger;
            scbtnRestFilters.BorderRadius = 20;
            scbtnRestFilters.BorderSize = 0;
            scbtnRestFilters.FlatAppearance.BorderSize = 0;
            scbtnRestFilters.FlatStyle = FlatStyle.Flat;
            scbtnRestFilters.Font = clsTheme.Font(10F, FontStyle.Bold);
            scbtnRestFilters.ForeColor = clsTheme.Surface;
            scbtnRestFilters.HoverColor = clsTheme.AccentSoft;
            scbtnRestFilters.IconChar = FontAwesome.Sharp.IconChar.DeleteLeft;
            scbtnRestFilters.IconColor = clsTheme.SurfaceCream;
            scbtnRestFilters.IconFont = FontAwesome.Sharp.IconFont.Auto;
            scbtnRestFilters.IconSize = 30;
            scbtnRestFilters.ImageAlign = ContentAlignment.MiddleRight;
            scbtnRestFilters.Location = new Point(175, 32);
            scbtnRestFilters.Name = "scbtnRestFilters";
            scbtnRestFilters.NormalColor = clsTheme.TextDim;
            scbtnRestFilters.Padding = new Padding(10, 0, 10, 0);
            scbtnRestFilters.Size = new Size(117, 41);
            scbtnRestFilters.TabIndex = 20;
            scbtnRestFilters.Text = "مسح";
            scbtnRestFilters.TextAlign = ContentAlignment.MiddleLeft;
            scbtnRestFilters.UseVisualStyleBackColor = false;
            scbtnRestFilters.Click += scbtnRestFilters_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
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
            btnSearch.Location = new Point(40, 28);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = clsTheme.AccentRoyal;
            btnSearch.Size = new Size(129, 43);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "بحث";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // smbxAllUsers
            // 
            smbxAllUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            smbxAllUsers.BackColor = clsTheme.SurfaceSoft;
            smbxAllUsers.DrawMode = DrawMode.OwnerDrawFixed;
            smbxAllUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            smbxAllUsers.FlatStyle = FlatStyle.Flat;
            smbxAllUsers.Font = clsTheme.Font(10F);
            smbxAllUsers.ForeColor = clsTheme.TextBody;
            smbxAllUsers.FormattingEnabled = true;
            smbxAllUsers.ItemHeight = 30;
            smbxAllUsers.Items.AddRange(new object[] { "كل التصنيفات", "فرامل", "بواجي", "تعليق" });
            smbxAllUsers.Location = new Point(351, 37);
            smbxAllUsers.Name = "smbxAllUsers";
            smbxAllUsers.RightToLeft = RightToLeft.Yes;
            smbxAllUsers.Size = new Size(278, 36);
            smbxAllUsers.TabIndex = 17;
            smbxAllUsers.SelectedIndexChanged += smbxAllUsers_SelectedIndexChanged;
            // 
            // cstbxMovements
            // 
            cstbxMovements.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cstbxMovements.BackColor = clsTheme.SurfaceSoft;
            cstbxMovements.DrawMode = DrawMode.OwnerDrawFixed;
            cstbxMovements.DropDownStyle = ComboBoxStyle.DropDownList;
            cstbxMovements.FlatStyle = FlatStyle.Flat;
            cstbxMovements.Font = clsTheme.Font(10F);
            cstbxMovements.ForeColor = clsTheme.TextBody;
            cstbxMovements.FormattingEnabled = true;
            cstbxMovements.ItemHeight = 30;
            cstbxMovements.Items.AddRange(new object[] { "كل الحركات", "بيع", "مرتجع", "شراء", "تعديل يدوي" });
            cstbxMovements.Location = new Point(940, 37);
            cstbxMovements.Name = "cstbxMovements";
            cstbxMovements.RightToLeft = RightToLeft.Yes;
            cstbxMovements.Size = new Size(234, 36);
            cstbxMovements.TabIndex = 14;
            cstbxMovements.SelectedIndexChanged += cstbxMovements_SelectedIndexChanged;
            // 
            // stxbxPartName
            // 
            stxbxPartName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            stxbxPartName.BackColor = clsTheme.SurfaceSoft;
            stxbxPartName.BorderSize = 2;
            stxbxPartName.Font = clsTheme.Font(10F);
            stxbxPartName.ForeColor = clsTheme.TextBody;
            stxbxPartName.Location = new Point(1192, 34);
            stxbxPartName.Name = "stxbxPartName";
            stxbxPartName.Padding = new Padding(10, 7, 25, 7);
            stxbxPartName.PlaceholderText = "اسم القعطة";
            stxbxPartName.RightToLeft = RightToLeft.Yes;
            stxbxPartName.SelectedText = "";
            stxbxPartName.SelectionLength = 0;
            stxbxPartName.SelectionStart = 0;
            stxbxPartName.Size = new Size(243, 47);
            stxbxPartName.TabIndex = 15;
            stxbxPartName.TabStop = false;
            stxbxPartName.Texts = "";
            stxbxPartName.TextChanged += stxbxPartName_TextChanged;
            // 
            // dgvInventoryTransactions
            // 
            dgvInventoryTransactions.AllowUserToAddRows = false;
            dgvInventoryTransactions.AllowUserToDeleteRows = false;
            dgvInventoryTransactions.AllowUserToOrderColumns = true;
            dgvInventoryTransactions.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvInventoryTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventoryTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInventoryTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventoryTransactions.BackgroundColor = clsTheme.Surface;
            dgvInventoryTransactions.BorderStyle = BorderStyle.None;
            dgvInventoryTransactions.ButtonBackColor = clsTheme.Surface;
            dgvInventoryTransactions.ButtonForeColor = clsTheme.SlateMid;
            dgvInventoryTransactions.ButtonHoverColor = clsTheme.PrimaryTint;
            dgvInventoryTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInventoryTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.Surface;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.Surface;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInventoryTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInventoryTransactions.ColumnHeadersHeight = 45;
            dgvInventoryTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInventoryTransactions.Columns.AddRange(new DataGridViewColumn[] { dataGridViewButtonColumn1 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = clsTheme.Surface;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvInventoryTransactions.DefaultCellStyle = dataGridViewCellStyle4;
            dgvInventoryTransactions.EditableCellBackColor = clsTheme.Surface;
            dgvInventoryTransactions.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvInventoryTransactions.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvInventoryTransactions.EnableHeadersVisualStyles = false;
            dgvInventoryTransactions.Font = clsTheme.Font(10F);
            dgvInventoryTransactions.GridColor = clsTheme.Border;
            dgvInventoryTransactions.GridLineCustomColor = clsTheme.Border;
            dgvInventoryTransactions.HeaderBackColor = clsTheme.Surface;
            dgvInventoryTransactions.HeaderForeColor = clsTheme.TextBody;
            dgvInventoryTransactions.HeaderHeight = 45;
            dgvInventoryTransactions.HoverBackColor = clsTheme.SlatePale;
            dgvInventoryTransactions.Location = new Point(10, 287);
            dgvInventoryTransactions.Margin = new Padding(20);
            dgvInventoryTransactions.MultiSelect = false;
            dgvInventoryTransactions.Name = "dgvInventoryTransactions";
            dgvInventoryTransactions.ReadOnly = true;
            dgvInventoryTransactions.RightToLeft = RightToLeft.Yes;
            dgvInventoryTransactions.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvInventoryTransactions.RowBackColor = clsTheme.Surface;
            dgvInventoryTransactions.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = clsTheme.Font(10F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle5.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvInventoryTransactions.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvInventoryTransactions.RowHeadersVisible = false;
            dgvInventoryTransactions.RowHeadersWidth = 51;
            dgvInventoryTransactions.RowHeight = 40;
            dgvInventoryTransactions.RowTemplate.Height = 40;
            dgvInventoryTransactions.SelectionBackColor = clsTheme.PrimaryDark;
            dgvInventoryTransactions.SelectionForeColor = clsTheme.Surface;
            dgvInventoryTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventoryTransactions.Size = new Size(1475, 607);
            dgvInventoryTransactions.TabIndex = 14;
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
            // ucInventoryTransactions
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvInventoryTransactions);
            Controls.Add(spnlDataGridViewOPtions);
            Controls.Add(sabraPanel1);
            Name = "ucInventoryTransactions";
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            spnlDataGridViewOPtions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventoryTransactions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel lblAlertsCount;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private SabraPanel spnlDataGridViewOPtions;
        private SabraComboBox cstbxMovements;
        private SabraTextBox stxbxPartName;
        private SabraComboBox smbxAllUsers;
        private SabraButton btnSearch;
        private SabraDataGridView dgvInventoryTransactions;
        private DataGridViewButtonColumn dataGridViewButtonColumn1;
        private SabraButton scbtnRestFilters;
        private SabraDateTimePicker sabraDateTimePicker1;
    }
}
