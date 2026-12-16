namespace SabraForSpareParts.Screens
{
    partial class ucSettings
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
            sabraPanel1 = new SabraPanel();
            sabraLabel8 = new SabraLabel();
            stbxMainEmail = new SabraTextBox();
            sabraLabel6 = new SabraLabel();
            stbxPhoneNumber = new SabraTextBox();
            sabraLabel5 = new SabraLabel();
            stbxAddressOfStore = new SabraTextBox();
            sabraLabel4 = new SabraLabel();
            sabraTextBoxCommercialregistrationnumber = new SabraTextBox();
            sabraLabel2 = new SabraLabel();
            stbxTheNameOfStore = new SabraTextBox();
            panel1 = new Panel();
            slblBasicInfoTitle = new SabraLabel();
            sabraPanel2 = new SabraPanel();
            stbSaveSettings = new SabraButton();
            slblTitleOfTopPanel = new SabraLabel();
            sabraPanel3 = new SabraPanel();
            sabraNumericUpDownNumberOfDaysForDeadStock = new SabraNumericUpDown();
            sabraLabel1 = new SabraLabel();
            panel2 = new Panel();
            sabraLabel3 = new SabraLabel();
            sabraPanel1.SuspendLayout();
            sabraPanel2.SuspendLayout();
            sabraPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownNumberOfDaysForDeadStock).BeginInit();
            SuspendLayout();
            // 
            // sabraPanel1
            // 
            sabraPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel1.BackColor = clsTheme.Surface;
            sabraPanel1.BorderColor = clsTheme.BorderGray;
            sabraPanel1.BorderRadius = 15;
            sabraPanel1.BorderSize = 1;
            sabraPanel1.Controls.Add(sabraLabel8);
            sabraPanel1.Controls.Add(stbxMainEmail);
            sabraPanel1.Controls.Add(sabraLabel6);
            sabraPanel1.Controls.Add(stbxPhoneNumber);
            sabraPanel1.Controls.Add(sabraLabel5);
            sabraPanel1.Controls.Add(stbxAddressOfStore);
            sabraPanel1.Controls.Add(sabraLabel4);
            sabraPanel1.Controls.Add(sabraTextBoxCommercialregistrationnumber);
            sabraPanel1.Controls.Add(sabraLabel2);
            sabraPanel1.Controls.Add(stbxTheNameOfStore);
            sabraPanel1.Controls.Add(panel1);
            sabraPanel1.Controls.Add(slblBasicInfoTitle);
            sabraPanel1.EnableHover = true;
            sabraPanel1.ForeColor = clsTheme.TextStrong;
            sabraPanel1.GradientAngle = 90F;
            sabraPanel1.GradientBottomColor = clsTheme.Surface;
            sabraPanel1.GradientTopColor = clsTheme.Surface;
            sabraPanel1.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel1.HoverBorderColor = clsTheme.Primary;
            sabraPanel1.HoverBorderSize = 2;
            sabraPanel1.Location = new Point(44, 144);
            sabraPanel1.Margin = new Padding(20);
            sabraPanel1.Name = "sabraPanel1";
            sabraPanel1.Size = new Size(1445, 369);
            sabraPanel1.TabIndex = 4;
            // 
            // sabraLabel8
            // 
            sabraLabel8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel8.AutoSize = true;
            sabraLabel8.BackColor = Color.Transparent;
            sabraLabel8.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel8.ForeColor = clsTheme.TextBody;
            sabraLabel8.Location = new Point(1237, 264);
            sabraLabel8.Name = "sabraLabel8";
            sabraLabel8.RightToLeft = RightToLeft.Yes;
            sabraLabel8.Size = new Size(176, 32);
            sabraLabel8.TabIndex = 28;
            sabraLabel8.Text = "الإيميل الأساسي للمحل";
            sabraLabel8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxMainEmail
            // 
            stbxMainEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stbxMainEmail.BackColor = clsTheme.Surface;
            stbxMainEmail.BorderColor = clsTheme.TextDim;
            stbxMainEmail.Font = clsTheme.Font(10F);
            stbxMainEmail.ForeColor = clsTheme.TextBody;
            stbxMainEmail.Location = new Point(412, 299);
            stbxMainEmail.Name = "stbxMainEmail";
            stbxMainEmail.Padding = new Padding(10, 7, 25, 7);
            stbxMainEmail.RightToLeft = RightToLeft.Yes;
            stbxMainEmail.SelectedText = "";
            stbxMainEmail.SelectionLength = 0;
            stbxMainEmail.SelectionStart = 0;
            stbxMainEmail.Size = new Size(1018, 47);
            stbxMainEmail.TabIndex = 27;
            stbxMainEmail.Texts = "";
            // 
            // sabraLabel6
            // 
            sabraLabel6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel6.AutoSize = true;
            sabraLabel6.BackColor = Color.Transparent;
            sabraLabel6.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel6.ForeColor = clsTheme.TextBody;
            sabraLabel6.Location = new Point(332, 171);
            sabraLabel6.Name = "sabraLabel6";
            sabraLabel6.Required = true;
            sabraLabel6.RightToLeft = RightToLeft.Yes;
            sabraLabel6.Size = new Size(66, 32);
            sabraLabel6.TabIndex = 26;
            sabraLabel6.Text = "التلفون";
            sabraLabel6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxPhoneNumber
            // 
            stbxPhoneNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stbxPhoneNumber.BackColor = clsTheme.Surface;
            stbxPhoneNumber.BorderColor = clsTheme.TextDim;
            stbxPhoneNumber.Font = clsTheme.Font(10F);
            stbxPhoneNumber.ForeColor = clsTheme.TextBody;
            stbxPhoneNumber.Location = new Point(41, 206);
            stbxPhoneNumber.Name = "stbxPhoneNumber";
            stbxPhoneNumber.Padding = new Padding(10, 7, 25, 7);
            stbxPhoneNumber.RightToLeft = RightToLeft.Yes;
            stbxPhoneNumber.SelectedText = "";
            stbxPhoneNumber.SelectionLength = 0;
            stbxPhoneNumber.SelectionStart = 0;
            stbxPhoneNumber.Size = new Size(357, 47);
            stbxPhoneNumber.TabIndex = 25;
            stbxPhoneNumber.Texts = "";
            // 
            // sabraLabel5
            // 
            sabraLabel5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel5.AutoSize = true;
            sabraLabel5.BackColor = Color.Transparent;
            sabraLabel5.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel5.ForeColor = clsTheme.TextBody;
            sabraLabel5.Location = new Point(1347, 171);
            sabraLabel5.Name = "sabraLabel5";
            sabraLabel5.RightToLeft = RightToLeft.Yes;
            sabraLabel5.Size = new Size(66, 32);
            sabraLabel5.TabIndex = 24;
            sabraLabel5.Text = "العنوان";
            sabraLabel5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxAddressOfStore
            // 
            stbxAddressOfStore.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stbxAddressOfStore.BackColor = clsTheme.Surface;
            stbxAddressOfStore.BorderColor = clsTheme.TextDim;
            stbxAddressOfStore.Font = clsTheme.Font(10F);
            stbxAddressOfStore.ForeColor = clsTheme.TextBody;
            stbxAddressOfStore.Location = new Point(416, 206);
            stbxAddressOfStore.Name = "stbxAddressOfStore";
            stbxAddressOfStore.Padding = new Padding(10, 7, 25, 7);
            stbxAddressOfStore.RightToLeft = RightToLeft.Yes;
            stbxAddressOfStore.SelectedText = "";
            stbxAddressOfStore.SelectionLength = 0;
            stbxAddressOfStore.SelectionStart = 0;
            stbxAddressOfStore.Size = new Size(1018, 47);
            stbxAddressOfStore.TabIndex = 23;
            stbxAddressOfStore.Texts = "اوسيم ";
            // 
            // sabraLabel4
            // 
            sabraLabel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel4.AutoSize = true;
            sabraLabel4.BackColor = Color.Transparent;
            sabraLabel4.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel4.ForeColor = clsTheme.TextBody;
            sabraLabel4.Location = new Point(255, 72);
            sabraLabel4.Name = "sabraLabel4";
            sabraLabel4.RightToLeft = RightToLeft.Yes;
            sabraLabel4.Size = new Size(143, 32);
            sabraLabel4.TabIndex = 22;
            sabraLabel4.Text = "رقم السجل التجاري";
            sabraLabel4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraTextBoxCommercialregistrationnumber
            // 
            sabraTextBoxCommercialregistrationnumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraTextBoxCommercialregistrationnumber.BackColor = clsTheme.Surface;
            sabraTextBoxCommercialregistrationnumber.BorderColor = clsTheme.TextDim;
            sabraTextBoxCommercialregistrationnumber.Font = clsTheme.Font(10F);
            sabraTextBoxCommercialregistrationnumber.ForeColor = clsTheme.TextBody;
            sabraTextBoxCommercialregistrationnumber.Location = new Point(41, 107);
            sabraTextBoxCommercialregistrationnumber.Name = "sabraTextBoxCommercialregistrationnumber";
            sabraTextBoxCommercialregistrationnumber.Padding = new Padding(10, 7, 25, 7);
            sabraTextBoxCommercialregistrationnumber.RightToLeft = RightToLeft.Yes;
            sabraTextBoxCommercialregistrationnumber.SelectedText = "";
            sabraTextBoxCommercialregistrationnumber.SelectionLength = 0;
            sabraTextBoxCommercialregistrationnumber.SelectionStart = 0;
            sabraTextBoxCommercialregistrationnumber.Size = new Size(357, 47);
            sabraTextBoxCommercialregistrationnumber.TabIndex = 21;
            sabraTextBoxCommercialregistrationnumber.Texts = "";
            // 
            // sabraLabel2
            // 
            sabraLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel2.AutoSize = true;
            sabraLabel2.BackColor = Color.Transparent;
            sabraLabel2.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel2.ForeColor = clsTheme.TextBody;
            sabraLabel2.Location = new Point(1322, 72);
            sabraLabel2.Name = "sabraLabel2";
            sabraLabel2.Required = true;
            sabraLabel2.RightToLeft = RightToLeft.Yes;
            sabraLabel2.Size = new Size(91, 32);
            sabraLabel2.TabIndex = 20;
            sabraLabel2.Text = "اسم المحل";
            sabraLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxTheNameOfStore
            // 
            stbxTheNameOfStore.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stbxTheNameOfStore.BackColor = clsTheme.Surface;
            stbxTheNameOfStore.BorderColor = clsTheme.TextDim;
            stbxTheNameOfStore.Font = clsTheme.Font(10F);
            stbxTheNameOfStore.ForeColor = clsTheme.TextBody;
            stbxTheNameOfStore.Location = new Point(416, 107);
            stbxTheNameOfStore.Name = "stbxTheNameOfStore";
            stbxTheNameOfStore.Padding = new Padding(10, 7, 25, 7);
            stbxTheNameOfStore.RightToLeft = RightToLeft.Yes;
            stbxTheNameOfStore.SelectedText = "";
            stbxTheNameOfStore.SelectionLength = 0;
            stbxTheNameOfStore.SelectionStart = 0;
            stbxTheNameOfStore.Size = new Size(1018, 47);
            stbxTheNameOfStore.TabIndex = 19;
            stbxTheNameOfStore.Texts = "صبره 2 لقطع غيار السيارات";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = clsTheme.BorderGray;
            panel1.Location = new Point(-11, 57);
            panel1.Name = "panel1";
            panel1.Size = new Size(2668, 1);
            panel1.TabIndex = 5;
            // 
            // slblBasicInfoTitle
            // 
            slblBasicInfoTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblBasicInfoTitle.AutoSize = true;
            slblBasicInfoTitle.BackColor = Color.Transparent;
            slblBasicInfoTitle.Font = clsTheme.Font(10F, FontStyle.Bold);
            slblBasicInfoTitle.ForeColor = clsTheme.TextBody;
            slblBasicInfoTitle.Location = new Point(1324, 22);
            slblBasicInfoTitle.Name = "slblBasicInfoTitle";
            slblBasicInfoTitle.RightToLeft = RightToLeft.Yes;
            slblBasicInfoTitle.Size = new Size(106, 32);
            slblBasicInfoTitle.TabIndex = 4;
            slblBasicInfoTitle.Text = "بيانات المحل";
            slblBasicInfoTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel2
            // 
            sabraPanel2.BackColor = clsTheme.Surface;
            sabraPanel2.BorderColor = clsTheme.BorderGray;
            sabraPanel2.BorderRadius = 15;
            sabraPanel2.BorderSize = 1;
            sabraPanel2.Controls.Add(stbSaveSettings);
            sabraPanel2.Controls.Add(slblTitleOfTopPanel);
            sabraPanel2.Dock = DockStyle.Top;
            sabraPanel2.EnableHover = true;
            sabraPanel2.ForeColor = clsTheme.TextStrong;
            sabraPanel2.GradientAngle = 90F;
            sabraPanel2.GradientBottomColor = clsTheme.Surface;
            sabraPanel2.GradientTopColor = clsTheme.Surface;
            sabraPanel2.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel2.HoverBorderColor = clsTheme.Primary;
            sabraPanel2.HoverBorderSize = 2;
            sabraPanel2.Location = new Point(10, 10);
            sabraPanel2.Name = "sabraPanel2";
            sabraPanel2.Size = new Size(1502, 111);
            sabraPanel2.TabIndex = 5;
            // 
            // stbSaveSettings
            // 
            stbSaveSettings.BackColor = clsTheme.AccentRoyal;
            stbSaveSettings.BorderColor = clsTheme.AccentDodger;
            stbSaveSettings.BorderRadius = 20;
            stbSaveSettings.BorderSize = 0;
            stbSaveSettings.FlatAppearance.BorderSize = 0;
            stbSaveSettings.FlatStyle = FlatStyle.Flat;
            stbSaveSettings.Font = clsTheme.Font(10F, FontStyle.Bold);
            stbSaveSettings.ForeColor = clsTheme.Surface;
            stbSaveSettings.HoverColor = clsTheme.AccentSoft;
            stbSaveSettings.IconChar = FontAwesome.Sharp.IconChar.Save;
            stbSaveSettings.IconColor = clsTheme.Surface;
            stbSaveSettings.IconFont = FontAwesome.Sharp.IconFont.Auto;
            stbSaveSettings.IconSize = 30;
            stbSaveSettings.ImageAlign = ContentAlignment.MiddleRight;
            stbSaveSettings.Location = new Point(34, 24);
            stbSaveSettings.Name = "stbSaveSettings";
            stbSaveSettings.NormalColor = clsTheme.AccentRoyal;
            stbSaveSettings.Size = new Size(171, 62);
            stbSaveSettings.TabIndex = 20;
            stbSaveSettings.Text = "حفظ التغييرات";
            stbSaveSettings.TextAlign = ContentAlignment.MiddleLeft;
            stbSaveSettings.UseVisualStyleBackColor = false;
            stbSaveSettings.Click += stbSaveSettings_Click;
            // 
            // slblTitleOfTopPanel
            // 
            slblTitleOfTopPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            slblTitleOfTopPanel.AutoSize = true;
            slblTitleOfTopPanel.BackColor = Color.Transparent;
            slblTitleOfTopPanel.Font = clsTheme.Font(18F, FontStyle.Bold);
            slblTitleOfTopPanel.ForeColor = clsTheme.TextBodySoft;
            slblTitleOfTopPanel.Location = new Point(1231, 22);
            slblTitleOfTopPanel.Name = "slblTitleOfTopPanel";
            slblTitleOfTopPanel.RightToLeft = RightToLeft.Yes;
            slblTitleOfTopPanel.Size = new Size(248, 56);
            slblTitleOfTopPanel.TabIndex = 15;
            slblTitleOfTopPanel.Text = "الإعدادات العامة ";
            slblTitleOfTopPanel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sabraPanel3
            // 
            sabraPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sabraPanel3.BackColor = clsTheme.Surface;
            sabraPanel3.BorderColor = clsTheme.BorderGray;
            sabraPanel3.BorderRadius = 15;
            sabraPanel3.BorderSize = 1;
            sabraPanel3.Controls.Add(sabraNumericUpDownNumberOfDaysForDeadStock);
            sabraPanel3.Controls.Add(sabraLabel1);
            sabraPanel3.Controls.Add(panel2);
            sabraPanel3.Controls.Add(sabraLabel3);
            sabraPanel3.EnableHover = true;
            sabraPanel3.ForeColor = clsTheme.TextStrong;
            sabraPanel3.GradientAngle = 90F;
            sabraPanel3.GradientBottomColor = clsTheme.Surface;
            sabraPanel3.GradientTopColor = clsTheme.Surface;
            sabraPanel3.HoverBackColor = clsTheme.SurfaceTint;
            sabraPanel3.HoverBorderColor = clsTheme.Primary;
            sabraPanel3.HoverBorderSize = 2;
            sabraPanel3.Location = new Point(44, 553);
            sabraPanel3.Margin = new Padding(20);
            sabraPanel3.Name = "sabraPanel3";
            sabraPanel3.Size = new Size(1445, 176);
            sabraPanel3.TabIndex = 6;
            // 
            // sabraNumericUpDownNumberOfDaysForDeadStock
            // 
            sabraNumericUpDownNumberOfDaysForDeadStock.BackColor = clsTheme.Surface;
            sabraNumericUpDownNumberOfDaysForDeadStock.BorderColor = clsTheme.BorderLight;
            sabraNumericUpDownNumberOfDaysForDeadStock.BorderFocusColor = clsTheme.AccentSky;
            sabraNumericUpDownNumberOfDaysForDeadStock.Font = new Font("Segoe UI", 10.5F);
            sabraNumericUpDownNumberOfDaysForDeadStock.ForeColor = clsTheme.TextBody;
            sabraNumericUpDownNumberOfDaysForDeadStock.Location = new Point(1192, 111);
            sabraNumericUpDownNumberOfDaysForDeadStock.Name = "sabraNumericUpDownNumberOfDaysForDeadStock";
            sabraNumericUpDownNumberOfDaysForDeadStock.Size = new Size(191, 31);
            sabraNumericUpDownNumberOfDaysForDeadStock.TabIndex = 21;
            sabraNumericUpDownNumberOfDaysForDeadStock.ValueChanged += sabraNumericUpDownNumberOfDaysForDeadStock_ValueChanged;
            // 
            // sabraLabel1
            // 
            sabraLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel1.AutoSize = true;
            sabraLabel1.BackColor = Color.Transparent;
            sabraLabel1.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            sabraLabel1.ForeColor = clsTheme.TextBody;
            sabraLabel1.Location = new Point(1241, 72);
            sabraLabel1.Name = "sabraLabel1";
            sabraLabel1.RightToLeft = RightToLeft.Yes;
            sabraLabel1.Size = new Size(183, 32);
            sabraLabel1.TabIndex = 18;
            sabraLabel1.Text = "المخزون الميت بعد (يوم)";
            sabraLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = clsTheme.BorderGray;
            panel2.Location = new Point(-11, 57);
            panel2.Name = "panel2";
            panel2.Size = new Size(3878, 1);
            panel2.TabIndex = 5;
            // 
            // sabraLabel3
            // 
            sabraLabel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sabraLabel3.AutoSize = true;
            sabraLabel3.BackColor = Color.Transparent;
            sabraLabel3.Font = clsTheme.Font(10F, FontStyle.Bold);
            sabraLabel3.ForeColor = clsTheme.TextBody;
            sabraLabel3.Location = new Point(1289, 13);
            sabraLabel3.Name = "sabraLabel3";
            sabraLabel3.RightToLeft = RightToLeft.Yes;
            sabraLabel3.Size = new Size(135, 32);
            sabraLabel3.TabIndex = 4;
            sabraLabel3.Text = "إعدادات المخزون";
            sabraLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucSettings
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(sabraPanel3);
            Controls.Add(sabraPanel2);
            Controls.Add(sabraPanel1);
            Name = "ucSettings";
            Size = new Size(1502, 1433);
            sabraPanel1.ResumeLayout(false);
            sabraPanel1.PerformLayout();
            sabraPanel2.ResumeLayout(false);
            sabraPanel2.PerformLayout();
            sabraPanel3.ResumeLayout(false);
            sabraPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)sabraNumericUpDownNumberOfDaysForDeadStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SabraPanel sabraPanel1;
        private Panel panel1;
        private SabraLabel slblBasicInfoTitle;
        private SabraPanel sabraPanel2;
        private SabraLabel slblTitleOfTopPanel;
        private SabraPanel sabraPanel3;
        private SabraLabel sabraLabel1;
        private Panel panel2;
        private SabraLabel sabraLabel3;
        private SabraLabel sabraLabel4;
        private SabraTextBox sabraTextBoxCommercialregistrationnumber;
        private SabraLabel sabraLabel2;
        private SabraTextBox stbxTheNameOfStore;
        private SabraLabel sabraLabel6;
        private SabraTextBox stbxPhoneNumber;
        private SabraLabel sabraLabel5;
        private SabraTextBox stbxAddressOfStore;
        private SabraLabel sabraLabel8;
        private SabraTextBox stbxMainEmail;
        private SabraNumericUpDown sabraNumericUpDownNumberOfDaysForDeadStock;
        private SabraButton stbSaveSettings;
    }
}
