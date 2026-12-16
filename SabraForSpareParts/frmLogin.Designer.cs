namespace SabraForSpareParts
{
    partial class frmLogin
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            slblTitleSabra = new SabraLabel();
            slblTitleForSpare = new SabraLabel();
            slblTitleCarParats = new SabraLabel();
            slblEnglishTitle = new SabraLabel();
            slblAppVersion = new SabraLabel();
            stbxUserName = new SabraTextBox();
            stbnLogin = new SabraButton();
            sbtnCancelLogin = new SabraButton();
            stbxPassowrd = new SabraTextBox();
            cbxPasswordVisibility = new CheckBox();
            slblWrongPassword = new SabraLabel();
            slblUserIsNotExist = new SabraLabel();
            slblGeneralError = new SabraLabel();
            SuspendLayout();
            // 
            // slblTitleSabra
            // 
            slblTitleSabra.AutoSize = true;
            slblTitleSabra.BackColor = Color.Transparent;
            slblTitleSabra.BorderColor = Color.DeepSkyBlue;
            slblTitleSabra.Font = clsTheme.Font(24F, FontStyle.Regular);
            slblTitleSabra.ForeColor = clsTheme.Surface;
            slblTitleSabra.Location = new Point(455, 33);
            slblTitleSabra.Name = "slblTitleSabra";
            slblTitleSabra.RightToLeft = RightToLeft.Yes;
            slblTitleSabra.Size = new Size(322, 75);
            slblTitleSabra.TabIndex = 8;
            slblTitleSabra.Text = "صبـــــــــــــــــــــره";
            slblTitleSabra.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slblTitleForSpare
            // 
            slblTitleForSpare.AutoSize = true;
            slblTitleForSpare.BackColor = Color.Transparent;
            slblTitleForSpare.BorderColor = Color.DeepSkyBlue;
            slblTitleForSpare.Font = clsTheme.Font(24F, FontStyle.Regular);
            slblTitleForSpare.ForeColor = clsTheme.Surface;
            slblTitleForSpare.Location = new Point(455, 118);
            slblTitleForSpare.Name = "slblTitleForSpare";
            slblTitleForSpare.RightToLeft = RightToLeft.Yes;
            slblTitleForSpare.Size = new Size(124, 75);
            slblTitleForSpare.TabIndex = 9;
            slblTitleForSpare.Text = "لقطع";
            slblTitleForSpare.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slblTitleCarParats
            // 
            slblTitleCarParats.AutoSize = true;
            slblTitleCarParats.BackColor = Color.Transparent;
            slblTitleCarParats.BorderColor = Color.DeepSkyBlue;
            slblTitleCarParats.Font = clsTheme.Font(24F, FontStyle.Regular);
            slblTitleCarParats.ForeColor = clsTheme.Surface;
            slblTitleCarParats.Location = new Point(455, 193);
            slblTitleCarParats.Name = "slblTitleCarParats";
            slblTitleCarParats.RightToLeft = RightToLeft.Yes;
            slblTitleCarParats.Size = new Size(344, 75);
            slblTitleCarParats.TabIndex = 10;
            slblTitleCarParats.Text = "غيار السيـــــــــــارات";
            slblTitleCarParats.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slblEnglishTitle
            // 
            slblEnglishTitle.AutoSize = true;
            slblEnglishTitle.BackColor = Color.Transparent;
            slblEnglishTitle.BorderColor = clsTheme.Navy;
            slblEnglishTitle.Font = new Font("Century Schoolbook", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            slblEnglishTitle.ForeColor = clsTheme.Surface;
            slblEnglishTitle.Location = new Point(505, 287);
            slblEnglishTitle.Name = "slblEnglishTitle";
            slblEnglishTitle.RightToLeft = RightToLeft.Yes;
            slblEnglishTitle.Size = new Size(231, 22);
            slblEnglishTitle.TabIndex = 11;
            slblEnglishTitle.Text = "Sabra For Car Spare Parts";
            slblEnglishTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slblAppVersion
            // 
            slblAppVersion.AutoSize = true;
            slblAppVersion.BackColor = Color.Transparent;
            slblAppVersion.BorderColor = clsTheme.Navy;
            slblAppVersion.Font = new Font("Copperplate Gothic Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            slblAppVersion.ForeColor = clsTheme.Surface;
            slblAppVersion.Location = new Point(589, 332);
            slblAppVersion.Name = "slblAppVersion";
            slblAppVersion.RightToLeft = RightToLeft.Yes;
            slblAppVersion.Size = new Size(44, 21);
            slblAppVersion.TabIndex = 12;
            slblAppVersion.Text = "V.0";
            slblAppVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stbxUserName
            // 
            stbxUserName.BackColor = clsTheme.Navy;
            stbxUserName.BorderColor = clsTheme.TextGrayDark;
            stbxUserName.BorderFocusColor = clsTheme.Surface;
            stbxUserName.BorderSize = 3;
            stbxUserName.Font = clsTheme.Font(13.7999992F, FontStyle.Regular);
            stbxUserName.ForeColor = clsTheme.Surface;
            stbxUserName.Location = new Point(18, 51);
            stbxUserName.Name = "stbxUserName";
            stbxUserName.Padding = new Padding(10, 7, 25, 7);
            stbxUserName.PlaceholderText = "أدخل أسم المستخدم...";
            stbxUserName.Required = true;
            stbxUserName.RightToLeft = RightToLeft.Yes;
            stbxUserName.SelectedText = "";
            stbxUserName.SelectionLength = 0;
            stbxUserName.SelectionStart = 0;
            stbxUserName.Size = new Size(381, 58);
            stbxUserName.TabIndex = 1;
            stbxUserName.Texts = "";
            // 
            // stbnLogin
            // 
            stbnLogin.BackColor = clsTheme.TextDim;
            stbnLogin.BorderColor = Color.FloralWhite;
            stbnLogin.BorderRadius = 20;
            stbnLogin.BorderSize = 0;
            stbnLogin.FlatAppearance.BorderSize = 0;
            stbnLogin.FlatStyle = FlatStyle.Flat;
            stbnLogin.Font = clsTheme.Font(10F, FontStyle.Bold);
            stbnLogin.ForeColor = clsTheme.Surface;
            stbnLogin.HoverColor = clsTheme.Surface;
            stbnLogin.IconChar = FontAwesome.Sharp.IconChar.LockOpen;
            stbnLogin.IconColor = clsTheme.Navy;
            stbnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            stbnLogin.Location = new Point(18, 287);
            stbnLogin.Name = "stbnLogin";
            stbnLogin.NormalColor = clsTheme.TextDim;
            stbnLogin.Size = new Size(228, 60);
            stbnLogin.TabIndex = 15;
            stbnLogin.UseVisualStyleBackColor = false;
            stbnLogin.Click += stbnLogin_Click;
            // 
            // sbtnCancelLogin
            // 
            sbtnCancelLogin.BackColor = clsTheme.TextDim;
            sbtnCancelLogin.BorderColor = Color.FloralWhite;
            sbtnCancelLogin.BorderRadius = 20;
            sbtnCancelLogin.BorderSize = 0;
            sbtnCancelLogin.FlatAppearance.BorderSize = 0;
            sbtnCancelLogin.FlatStyle = FlatStyle.Flat;
            sbtnCancelLogin.Font = clsTheme.Font(10F, FontStyle.Bold);
            sbtnCancelLogin.ForeColor = clsTheme.Surface;
            sbtnCancelLogin.HoverColor = clsTheme.Surface;
            sbtnCancelLogin.IconChar = FontAwesome.Sharp.IconChar.X;
            sbtnCancelLogin.IconColor = clsTheme.Navy;
            sbtnCancelLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            sbtnCancelLogin.Location = new Point(269, 287);
            sbtnCancelLogin.Name = "sbtnCancelLogin";
            sbtnCancelLogin.NormalColor = clsTheme.TextDim;
            sbtnCancelLogin.Size = new Size(120, 60);
            sbtnCancelLogin.TabIndex = 16;
            sbtnCancelLogin.UseVisualStyleBackColor = false;
            sbtnCancelLogin.Click += sbtnCancelLogin_Click;
            // 
            // stbxPassowrd
            // 
            stbxPassowrd.BackColor = clsTheme.Navy;
            stbxPassowrd.BorderColor = clsTheme.TextGrayDark;
            stbxPassowrd.BorderFocusColor = clsTheme.Surface;
            stbxPassowrd.BorderSize = 3;
            stbxPassowrd.Font = clsTheme.Font(13.7999992F, FontStyle.Regular);
            stbxPassowrd.ForeColor = clsTheme.Surface;
            stbxPassowrd.Location = new Point(18, 162);
            stbxPassowrd.Name = "stbxPassowrd";
            stbxPassowrd.Padding = new Padding(10, 7, 25, 7);
            stbxPassowrd.PasswordChar = true;
            stbxPassowrd.PlaceholderText = "أدخل كلمة المرور هنا....";
            stbxPassowrd.Required = true;
            stbxPassowrd.RightToLeft = RightToLeft.Yes;
            stbxPassowrd.SelectedText = "";
            stbxPassowrd.SelectionLength = 0;
            stbxPassowrd.SelectionStart = 0;
            stbxPassowrd.Size = new Size(381, 58);
            stbxPassowrd.TabIndex = 2;
            stbxPassowrd.Texts = "";
            // 
            // cbxPasswordVisibility
            // 
            cbxPasswordVisibility.AutoSize = true;
            cbxPasswordVisibility.Font = clsTheme.Font(10.2F, FontStyle.Regular);
            cbxPasswordVisibility.ForeColor = clsTheme.Surface;
            cbxPasswordVisibility.Location = new Point(18, 232);
            cbxPasswordVisibility.Name = "cbxPasswordVisibility";
            cbxPasswordVisibility.Size = new Size(155, 36);
            cbxPasswordVisibility.TabIndex = 18;
            cbxPasswordVisibility.Text = "عرض كلمة المرور";
            cbxPasswordVisibility.UseVisualStyleBackColor = true;
            cbxPasswordVisibility.CheckedChanged += cbxPasswordVisibility_CheckedChanged;
            // 
            // slblWrongPassword
            // 
            slblWrongPassword.AutoSize = true;
            slblWrongPassword.BackColor = Color.Transparent;
            slblWrongPassword.Font = clsTheme.Font(12F);
            slblWrongPassword.ForeColor = clsTheme.DangerBright;
            slblWrongPassword.Location = new Point(27, 123);
            slblWrongPassword.Name = "slblWrongPassword";
            slblWrongPassword.RightToLeft = RightToLeft.Yes;
            slblWrongPassword.Size = new Size(171, 37);
            slblWrongPassword.TabIndex = 19;
            slblWrongPassword.Text = "كلمة المرور خاطئة ";
            slblWrongPassword.TextAlign = ContentAlignment.MiddleRight;
            slblWrongPassword.Visible = false;
            // 
            // slblUserIsNotExist
            // 
            slblUserIsNotExist.AutoSize = true;
            slblUserIsNotExist.BackColor = Color.Transparent;
            slblUserIsNotExist.Font = clsTheme.Font(12F);
            slblUserIsNotExist.ForeColor = clsTheme.DangerBright;
            slblUserIsNotExist.Location = new Point(27, 9);
            slblUserIsNotExist.Name = "slblUserIsNotExist";
            slblUserIsNotExist.RightToLeft = RightToLeft.Yes;
            slblUserIsNotExist.Size = new Size(191, 37);
            slblUserIsNotExist.TabIndex = 20;
            slblUserIsNotExist.Text = "المستخدم غير موجود";
            slblUserIsNotExist.TextAlign = ContentAlignment.MiddleRight;
            slblUserIsNotExist.Visible = false;
            // 
            // slblGeneralError
            // 
            slblGeneralError.AutoSize = true;
            slblGeneralError.BackColor = Color.Transparent;
            slblGeneralError.Font = clsTheme.Font(12F);
            slblGeneralError.ForeColor = clsTheme.DangerBright;
            slblGeneralError.Location = new Point(328, 9);
            slblGeneralError.Name = "slblGeneralError";
            slblGeneralError.RightToLeft = RightToLeft.Yes;
            slblGeneralError.Size = new Size(191, 37);
            slblGeneralError.TabIndex = 21;
            slblGeneralError.Text = "المستخدم غير موجود";
            slblGeneralError.TextAlign = ContentAlignment.MiddleRight;
            slblGeneralError.Visible = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = clsTheme.Navy;
            ClientSize = new Size(811, 372);
            ControlBox = false;
            Controls.Add(slblGeneralError);
            Controls.Add(slblUserIsNotExist);
            Controls.Add(slblWrongPassword);
            Controls.Add(cbxPasswordVisibility);
            Controls.Add(stbxPassowrd);
            Controls.Add(sbtnCancelLogin);
            Controls.Add(stbnLogin);
            Controls.Add(stbxUserName);
            Controls.Add(slblAppVersion);
            Controls.Add(slblEnglishTitle);
            Controls.Add(slblTitleCarParats);
            Controls.Add(slblTitleForSpare);
            Controls.Add(slblTitleSabra);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmLogin";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private SabraLabel slblTitleSabra;
        private SabraLabel slblTitleForSpare;
        private SabraLabel slblTitleCarParats;
        private SabraLabel slblEnglishTitle;
        private SabraLabel slblAppVersion;
        private SabraTextBox stbxUserName;
        private SabraButton stbnLogin;
        private SabraButton sbtnCancelLogin;
        private SabraTextBox stbxPassowrd;
        private CheckBox cbxPasswordVisibility;
        private SabraLabel slblWrongPassword;
        private SabraLabel slblUserIsNotExist;
        private SabraLabel slblGeneralError;
    }
}