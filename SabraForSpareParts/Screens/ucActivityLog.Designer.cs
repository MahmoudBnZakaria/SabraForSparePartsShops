namespace SabraForSpareParts.Screens
{
    partial class ucActivityLog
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
            label = new SabraLabel();
            spnlDataGridViewOPtions = new SabraPanel();
            sabraLabel2 = new SabraLabel();
            sabraLabel1 = new SabraLabel();
            sabraDateTimePickerTo = new SabraDateTimePicker();
            sabraDateTimePickerFrom = new SabraDateTimePicker();
            scbtnRestFilters = new SabraButton();
            btnSearch = new SabraButton();
            cmbxAllTransations = new SabraComboBox();
            cstbxUsers = new SabraComboBox();
            dgvLogActivity = new SabraDataGridView();
            dataGridViewButtonColumn1 = new DataGridViewButtonColumn();
            sabraPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).BeginInit();
            spnlDataGridViewOPtions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogActivity).BeginInit();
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
            sabraPanel1.Controls.Add(label);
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
            sbtnPrint.Location = new Point(202, 39);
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
            sbtnExportAsExcel.Location = new Point(31, 39);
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
            icnDecreasedParts.IconChar = FontAwesome.Sharp.IconChar.Archive;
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
            slblTitleOfTopPanel.Location = new Point(1192, 10);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(209, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "سجل الأنشطة";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label
            // 
            label.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Font = clsTheme.Font(12F);
            label.ForeColor = SystemColors.WindowFrame;
            label.Location = new Point(1238, 53);
            label.Name = "label";
            label.RightToLeft = RightToLeft.Yes;
            label.Size = new Size(163, 37);
            label.TabIndex = 16;
            label.Text = "كل عمليات النظام";
            label.TextAlign = ContentAlignment.MiddleRight;
            // 
            // spnlDataGridViewOPtions
            // 
            spnlDataGridViewOPtions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            spnlDataGridViewOPtions.BackColor = clsTheme.Surface;
            spnlDataGridViewOPtions.BorderColor = clsTheme.BorderGray;
            spnlDataGridViewOPtions.BorderRadius = 15;
            spnlDataGridViewOPtions.BorderSize = 1;
            spnlDataGridViewOPtions.Controls.Add(sabraLabel2);
            spnlDataGridViewOPtions.Controls.Add(sabraLabel1);
            spnlDataGridViewOPtions.Controls.Add(sabraDateTimePickerTo);
            spnlDataGridViewOPtions.Controls.Add(sabraDateTimePickerFrom);
            spnlDataGridViewOPtions.Controls.Add(scbtnRestFilters);
            spnlDataGridViewOPtions.Controls.Add(btnSearch);
            spnlDataGridViewOPtions.Controls.Add(cmbxAllTransations);
            spnlDataGridViewOPtions.Controls.Add(cstbxUsers);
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
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(12F);
            sabraLabel2.ForeColor = SystemColors.WindowFrame;
            sabraLabel2.Location = new Point(594, 38);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(42, 37);
            sabraLabel2.TabIndex = 23;
            sabraLabel2.Text = "إلى";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(12F);
            sabraLabel1.ForeColor = SystemColors.WindowFrame;
            sabraLabel1.Location = new Point(933, 38);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(44, 37);
            sabraLabel1.TabIndex = 22;
            sabraLabel1.Text = "من";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraDateTimePickerTo
            // 
            sabraDateTimePickerTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraDateTimePickerTo.BackColor = Color.Transparent;
            sabraDateTimePickerTo.BorderColor = clsTheme.BorderSoft;
            sabraDateTimePickerTo.BorderRadius = 12;
            sabraDateTimePickerTo.BorderSize = 1;
            sabraDateTimePickerTo.Checked = true;
            sabraDateTimePickerTo.DateFormat = "dddd، dd MMMM yyyy";
            sabraDateTimePickerTo.FocusedBorderColor = clsTheme.AccentBlue;
            sabraDateTimePickerTo.Font = clsTheme.Font(10F);
            sabraDateTimePickerTo.Location = new Point(333, 33);
            sabraDateTimePickerTo.MinimumSize = new Size(180, 45);
            sabraDateTimePickerTo.Name = "sabraDateTimePickerTo";
            sabraDateTimePickerTo.RightToLeft = RightToLeft.Yes;
            sabraDateTimePickerTo.ShowCheckBox = false;
            sabraDateTimePickerTo.Size = new Size(275, 45);
            sabraDateTimePickerTo.SkinColor = clsTheme.Surface;
            sabraDateTimePickerTo.TabIndex = 21;
            sabraDateTimePickerTo.TextColor = clsTheme.TextBodyDim;
            sabraDateTimePickerTo.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
            // 
            // sabraDateTimePickerFrom
            // 
            sabraDateTimePickerFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraDateTimePickerFrom.BackColor = Color.Transparent;
            sabraDateTimePickerFrom.BorderColor = clsTheme.BorderSoft;
            sabraDateTimePickerFrom.BorderRadius = 12;
            sabraDateTimePickerFrom.BorderSize = 1;
            sabraDateTimePickerFrom.Checked = true;
            sabraDateTimePickerFrom.DateFormat = "dddd، dd MMMM yyyy";
            sabraDateTimePickerFrom.FocusedBorderColor = clsTheme.AccentBlue;
            sabraDateTimePickerFrom.Font = clsTheme.Font(10F);
            sabraDateTimePickerFrom.Location = new Point(652, 33);
            sabraDateTimePickerFrom.MinimumSize = new Size(180, 45);
            sabraDateTimePickerFrom.Name = "sabraDateTimePickerFrom";
            sabraDateTimePickerFrom.RightToLeft = RightToLeft.Yes;
            sabraDateTimePickerFrom.ShowCheckBox = false;
            sabraDateTimePickerFrom.Size = new Size(275, 45);
            sabraDateTimePickerFrom.SkinColor = clsTheme.Surface;
            sabraDateTimePickerFrom.TabIndex = 15;
            sabraDateTimePickerFrom.TextColor = clsTheme.TextBodyDim;
            sabraDateTimePickerFrom.Value = new DateTime(2026, 8, 30, 0, 0, 0, 0);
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
            // cmbxAllTransations
            // 
            cmbxAllTransations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cmbxAllTransations.BackColor = clsTheme.SurfaceSoft;
            cmbxAllTransations.DrawMode = DrawMode.OwnerDrawFixed;
            cmbxAllTransations.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxAllTransations.FlatStyle = FlatStyle.Flat;
            cmbxAllTransations.Font = clsTheme.Font(10F);
            cmbxAllTransations.ForeColor = clsTheme.TextBody;
            cmbxAllTransations.FormattingEnabled = true;
            cmbxAllTransations.ItemHeight = 44;
            cmbxAllTransations.Items.AddRange(new object[] { "كل التصنيفات", "فرامل", "بواجي", "تعليق" });
            cmbxAllTransations.Location = new Point(990, 33);
            cmbxAllTransations.Name = "cmbxAllTransations";
            cmbxAllTransations.RightToLeft = RightToLeft.Yes;
            cmbxAllTransations.Size = new Size(216, 50);
            cmbxAllTransations.TabIndex = 17;
            cmbxAllTransations.SelectedIndexChanged += cmbxAllTransations_SelectedIndexChanged;
            // 
            // cstbxUsers
            // 
            cstbxUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cstbxUsers.BackColor = clsTheme.SurfaceSoft;
            cstbxUsers.DrawMode = DrawMode.OwnerDrawFixed;
            cstbxUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cstbxUsers.FlatStyle = FlatStyle.Flat;
            cstbxUsers.Font = clsTheme.Font(10F);
            cstbxUsers.ForeColor = clsTheme.TextBody;
            cstbxUsers.FormattingEnabled = true;
            cstbxUsers.ItemHeight = 44;
            cstbxUsers.Items.AddRange(new object[] { "كل الحركات", "بيع", "مرتجع", "شراء", "تعديل يدوي" });
            cstbxUsers.Location = new Point(1238, 33);
            cstbxUsers.Name = "cstbxUsers";
            cstbxUsers.RightToLeft = RightToLeft.Yes;
            cstbxUsers.Size = new Size(205, 50);
            cstbxUsers.TabIndex = 14;
            cstbxUsers.SelectedIndexChanged += cstbxUsers_SelectedIndexChanged;
            // 
            // dgvLogActivity
            // 
            dgvLogActivity.AllowUserToAddRows = false;
            dgvLogActivity.AllowUserToDeleteRows = false;
            dgvLogActivity.AllowUserToOrderColumns = true;
            dgvLogActivity.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = clsTheme.SurfaceAlt;
            dataGridViewCellStyle1.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle1.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle1.SelectionForeColor = clsTheme.Surface;
            dgvLogActivity.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLogActivity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLogActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogActivity.BackgroundColor = clsTheme.Surface;
            dgvLogActivity.BorderStyle = BorderStyle.None;
            dgvLogActivity.ButtonBackColor = clsTheme.Surface;
            dgvLogActivity.ButtonForeColor = clsTheme.SlateMid;
            dgvLogActivity.ButtonHoverColor = clsTheme.PrimaryTint;
            dgvLogActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLogActivity.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = clsTheme.Surface;
            dataGridViewCellStyle2.Font = clsTheme.Font(10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = clsTheme.Surface;
            dataGridViewCellStyle2.SelectionForeColor = clsTheme.TextBody;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLogActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLogActivity.ColumnHeadersHeight = 45;
            dgvLogActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLogActivity.Columns.AddRange(new DataGridViewColumn[] { dataGridViewButtonColumn1 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = clsTheme.Surface;
            dataGridViewCellStyle4.Font = clsTheme.Font(10F);
            dataGridViewCellStyle4.ForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle4.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvLogActivity.DefaultCellStyle = dataGridViewCellStyle4;
            dgvLogActivity.EditableCellBackColor = clsTheme.Surface;
            dgvLogActivity.EditableCellBorderColor = clsTheme.BorderStrong;
            dgvLogActivity.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvLogActivity.EnableHeadersVisualStyles = false;
            dgvLogActivity.Font = clsTheme.Font(10F);
            dgvLogActivity.GridColor = clsTheme.Border;
            dgvLogActivity.GridLineCustomColor = clsTheme.Border;
            dgvLogActivity.HeaderBackColor = clsTheme.Surface;
            dgvLogActivity.HeaderForeColor = clsTheme.TextBody;
            dgvLogActivity.HeaderHeight = 45;
            dgvLogActivity.HoverBackColor = clsTheme.SlatePale;
            dgvLogActivity.Location = new Point(10, 287);
            dgvLogActivity.Margin = new Padding(20);
            dgvLogActivity.MultiSelect = false;
            dgvLogActivity.Name = "dgvLogActivity";
            dgvLogActivity.ReadOnly = true;
            dgvLogActivity.RightToLeft = RightToLeft.Yes;
            dgvLogActivity.RowAlternateBackColor = clsTheme.SurfaceAlt;
            dgvLogActivity.RowBackColor = clsTheme.Surface;
            dgvLogActivity.RowForeColor = clsTheme.SlateMid;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = clsTheme.Font(10F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = clsTheme.PrimaryDark;
            dataGridViewCellStyle5.SelectionForeColor = clsTheme.Surface;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvLogActivity.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvLogActivity.RowHeadersVisible = false;
            dgvLogActivity.RowHeadersWidth = 51;
            dgvLogActivity.RowHeight = 40;
            dgvLogActivity.RowTemplate.Height = 40;
            dgvLogActivity.SelectionBackColor = clsTheme.PrimaryDark;
            dgvLogActivity.SelectionForeColor = clsTheme.Surface;
            dgvLogActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogActivity.Size = new Size(1475, 607);
            dgvLogActivity.TabIndex = 14;
            dgvLogActivity.CellContentClick += dgvLogActivity_CellContentClick;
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
            // ucActivityLog
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvLogActivity);
            Controls.Add(spnlDataGridViewOPtions);
            Controls.Add(sabraPanel1);
            Name = "ucActivityLog";
            Load += ucActivityLog_Load;
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icnDecreasedParts).EndInit();
            spnlDataGridViewOPtions.ResumeLayout(false);
            spnlDataGridViewOPtions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogActivity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private FontAwesome.Sharp.IconPictureBox icnDecreasedParts;
        private SabraLabel slblTitleOfTopPanel;
        private SabraLabel label;
        private SabraButton sbtnPrint;
        private SabraButton sbtnExportAsExcel;
        private SabraPanel spnlDataGridViewOPtions;
        private SabraComboBox cstbxUsers;
        private SabraComboBox cmbxAllTransations;
        private SabraButton btnSearch;
        private SabraDataGridView dgvLogActivity;
        private DataGridViewButtonColumn dataGridViewButtonColumn1;
        private SabraButton scbtnRestFilters;
        private SabraDateTimePicker sabraDateTimePickerFrom;
        private SabraDateTimePicker sabraDateTimePickerTo;
        private SabraLabel sabraLabel2;
        private SabraLabel sabraLabel1;
    }
}
