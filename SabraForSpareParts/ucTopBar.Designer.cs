namespace SabraForSpareParts
{
    partial class ucTopBar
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
            lblProgramName = new Label();
            AddNewPart = new FontAwesome.Sharp.IconButton();
            btnNewInvoice = new FontAwesome.Sharp.IconButton();
            btnInverntoryAlerts = new FontAwesome.Sharp.IconButton();
            fwPbxUserAvatar = new FontAwesome.Sharp.IconPictureBox();
            slblUsername = new SabraLabel();
            ((System.ComponentModel.ISupportInitialize)fwPbxUserAvatar).BeginInit();
            SuspendLayout();
            // 
            // lblProgramName
            // 
            lblProgramName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblProgramName.AutoSize = true;
            lblProgramName.BackColor = clsTheme.Surface;
            lblProgramName.Font = clsTheme.FontBlack(13.7999992F, FontStyle.Bold);
            lblProgramName.ForeColor = clsTheme.Navy;
            lblProgramName.Location = new Point(1213, 15);
            lblProgramName.Name = "lblProgramName";
            lblProgramName.Size = new Size(282, 43);
            lblProgramName.TabIndex = 0;
            lblProgramName.Text = "صبره لقطع غيار السيارات";
            // 
            // AddNewPart
            // 
            AddNewPart.BackColor = clsTheme.Surface;
            AddNewPart.ForeColor = Color.Violet;
            AddNewPart.IconChar = FontAwesome.Sharp.IconChar.Add;
            AddNewPart.IconColor = clsTheme.AccentRoyal;
            AddNewPart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddNewPart.Location = new Point(486, 9);
            AddNewPart.Name = "AddNewPart";
            AddNewPart.Size = new Size(52, 61);
            AddNewPart.TabIndex = 6;
            AddNewPart.UseVisualStyleBackColor = false;
            AddNewPart.Click += AddNewPart_Click;
            // 
            // btnNewInvoice
            // 
            btnNewInvoice.BackColor = clsTheme.Surface;
            btnNewInvoice.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            btnNewInvoice.IconColor = clsTheme.AccentRoyal;
            btnNewInvoice.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNewInvoice.Location = new Point(414, 9);
            btnNewInvoice.Name = "btnNewInvoice";
            btnNewInvoice.Size = new Size(52, 61);
            btnNewInvoice.TabIndex = 7;
            btnNewInvoice.UseVisualStyleBackColor = false;
            btnNewInvoice.Click += btnNewInvoice_Click;
            // 
            // btnInverntoryAlerts
            // 
            btnInverntoryAlerts.BackColor = clsTheme.Surface;
            btnInverntoryAlerts.IconChar = FontAwesome.Sharp.IconChar.Warning;
            btnInverntoryAlerts.IconColor = clsTheme.AccentRoyal;
            btnInverntoryAlerts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnInverntoryAlerts.Location = new Point(342, 9);
            btnInverntoryAlerts.Name = "btnInverntoryAlerts";
            btnInverntoryAlerts.Size = new Size(52, 61);
            btnInverntoryAlerts.TabIndex = 8;
            btnInverntoryAlerts.UseVisualStyleBackColor = false;
            btnInverntoryAlerts.Click += btnInverntoryAlerts_Click;
            // 
            // fwPbxUserAvatar
            // 
            fwPbxUserAvatar.BackColor = clsTheme.Surface;
            fwPbxUserAvatar.ForeColor = clsTheme.AccentRoyal;
            fwPbxUserAvatar.IconChar = FontAwesome.Sharp.IconChar.UserLarge;
            fwPbxUserAvatar.IconColor = clsTheme.AccentRoyal;
            fwPbxUserAvatar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            fwPbxUserAvatar.IconSize = 45;
            fwPbxUserAvatar.Location = new Point(200, 20);
            fwPbxUserAvatar.Name = "fwPbxUserAvatar";
            fwPbxUserAvatar.Size = new Size(45, 45);
            fwPbxUserAvatar.TabIndex = 9;
            fwPbxUserAvatar.TabStop = false;
            fwPbxUserAvatar.Click += fwPbxUserAvatar_Click;
            // 
            // slblUsername
            // 
            slblUsername.BackColor = clsTheme.Surface;
            slblUsername.BorderColor = clsTheme.TextDim;
            slblUsername.BorderRadius = 20;
            slblUsername.BorderSize = 1;
            slblUsername.Font = clsTheme.Font(15F);
            slblUsername.ForeColor = clsTheme.AccentRoyal;
            slblUsername.Location = new Point(18, 15);
            slblUsername.Name = "slblUsername";
            slblUsername.RightToLeft = RightToLeft.Yes;
            slblUsername.Size = new Size(176, 52);
            slblUsername.TabIndex = 15;
            slblUsername.Text = "";
            slblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ucTopBar
            // 
            AutoScaleDimensions = new SizeF(9F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScrollMinSize = new Size(0, 0);
            BackColor = clsTheme.Surface;
            BorderColor = clsTheme.TextGray;
            BorderRadius = 15;
            BorderSize = 3;
            Controls.Add(slblUsername);
            Controls.Add(fwPbxUserAvatar);
            Controls.Add(btnInverntoryAlerts);
            Controls.Add(btnNewInvoice);
            Controls.Add(AddNewPart);
            Controls.Add(lblProgramName);
            MinimumSize = new Size(900, 83);
            Name = "ucTopBar";
            Padding = new Padding(0);
            Size = new Size(1495, 83);
            ((System.ComponentModel.ISupportInitialize)fwPbxUserAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProgramName;
        private FontAwesome.Sharp.IconButton AddNewPart;
        private FontAwesome.Sharp.IconButton btnNewInvoice;
        private FontAwesome.Sharp.IconButton btnInverntoryAlerts;
        private FontAwesome.Sharp.IconPictureBox fwPbxUserAvatar;
        private SabraLabel slblUsername;
    }
}
