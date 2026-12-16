using Sabra.LogicLayer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    public partial class frmLogin : Form
    {
        #region Animation Variables

        private System.Windows.Forms.Timer _titleTimer;
        private int _animationIndex;
        /// <summary>كلمة المرور الافتراضية اللي بتتحط أول تنصيب.</summary>
        private const string DefaultPassword = "Sabra@2026";

        // نصوص العنوان — بدون كشيدة (الكشيدة كانت بتطلع مقطوعة في الأنيميشن).
        private const string SabraTitleText = "صبره";
        private const string SpareTitleText = "لقطع غيار السيارات";

        private int _animationPhase;
        private const int PHASE_SABRA = 0;
        private const int PHASE_SPARE = 1;
        private const int PHASE_CAR_PARTS = 2;
        private const int PHASE_ENGLISH = 3;
        private const int PHASE_VERSION = 4;
        private const int PHASE_PAUSE = 5;
        private const string ArabicSabra = "صبره";
        private const string ArabicSpare = "لقطع غيار السيارات";
        private const string ArabicCarParts = "غيار السيـــــــــــارات";
        private const string EnglishTitle = "Sabra For Car Spare Parts";
        // رقم الإصدار الحقيقي من الملف التنفيذي بدل "V.0" المكتوبة في الكود.
        private static string AppVersion => "V" + Application.ProductVersion;

        // Error labels animation
        private System.Windows.Forms.Timer _errorAnimTimer;
        private Label _currentErrorLabel;
        private int _errorStartTop;
        private int _errorTargetTop;
        private const int ERROR_ANIMATION_STEPS = 10;
        private int _errorStepIndex;
        private bool _isErrorAnimating;


        private Dictionary<Label, int> _originalLabelTops;

        #endregion


        public frmLogin()
        {
            InitializeComponent();

            Icon = clsAppIcon.Load();

            // ممنوع تعبئة بيانات دخول جاهزة: أي حد يفتح البرنامج كان بيدخل بحساب المدير.

            // تخزين المواضع الأصلية لكل Label خاص بالأخطاء
            _originalLabelTops = new Dictionary<Label, int>
                    {
                        { slblUserIsNotExist, slblUserIsNotExist.Top },
                        { slblWrongPassword, slblWrongPassword.Top },
                        { slblGeneralError, slblGeneralError.Top }
                    };

            InitializeTitleAnimation();
            InitializeErrorAnimation();

            Shown += frmLogin_Shown;
            FormClosing += frmLogin_FormClosing;
            stbxUserName.TextChanged += (s, e) => HideAllErrors();
            stbxPassowrd.TextChanged += (s, e) => HideAllErrors();
        }

        #region Form Events

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            StartTitleAnimation();
            stbxUserName.Focus();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopTitleAnimation();
            StopErrorAnimation();
        }

        #endregion

        #region Title Animation (unchanged, but kept for completeness)

        private void InitializeTitleAnimation()
        {
            _titleTimer = new System.Windows.Forms.Timer { Interval = 75 };
            _titleTimer.Tick += TitleTimer_Tick;
        }

        private void StartTitleAnimation()
        {
            // الأنيميشن رجع زي الأول (بدون كشيدة في النص).
            _animationPhase = PHASE_SABRA;
            _animationIndex = 0;
            ClearTitles();
            _titleTimer.Interval = 75;
            _titleTimer.Start();
        }

        /// <summary>بيحط العنوان كامل مرة واحدة.</summary>
        private void SetFullTitles()
        {
            if (slblTitleSabra != null) slblTitleSabra.Text = SabraTitleText;
            if (slblTitleForSpare != null) slblTitleForSpare.Text = SpareTitleText;
        }

        private void StopTitleAnimation()
        {
            _titleTimer?.Stop();
            _titleTimer?.Dispose();
            _titleTimer = null;
        }

        private void ClearTitles()
        {
            slblTitleSabra.Text = "";
            slblTitleForSpare.Text = "";
            slblTitleCarParats.Text = "";
            slblEnglishTitle.Text = "";
            slblAppVersion.Text = "";
        }

        private void TitleTimer_Tick(object sender, EventArgs e)
        {
            switch (_animationPhase)
            {
                case PHASE_SABRA: AnimateSabra(); break;
                case PHASE_SPARE: AnimateSpare(); break;
                case PHASE_CAR_PARTS: AnimateCarParts(); break;
                case PHASE_ENGLISH: AnimateEnglish(); break;
                case PHASE_VERSION: AnimateVersion(); break;
                case PHASE_PAUSE: RestartAnimation(); break;
            }
        }

        private void AnimateSabra()
        {
            if (_animationIndex < ArabicSabra.Length)
            {
                slblTitleSabra.Text = ArabicSabra.Substring(0, _animationIndex + 1);
                _animationIndex++;
                return;
            }
            MoveToNextPhase(PHASE_SPARE);
        }

        private void AnimateSpare()
        {
            if (_animationIndex < ArabicSpare.Length)
            {
                slblTitleForSpare.Text = ArabicSpare.Substring(0, _animationIndex + 1);
                _animationIndex++;
                return;
            }
            MoveToNextPhase(PHASE_CAR_PARTS);
        }

        private void AnimateCarParts()
        {
            if (_animationIndex < ArabicCarParts.Length)
            {
                slblTitleCarParats.Text = ArabicCarParts.Substring(0, _animationIndex + 1);
                _animationIndex++;
                return;
            }
            MoveToNextPhase(PHASE_ENGLISH);
            _titleTimer.Interval = 65;
        }

        private void AnimateEnglish()
        {
            if (_animationIndex < EnglishTitle.Length)
            {
                slblEnglishTitle.Text = EnglishTitle.Substring(0, _animationIndex + 1);
                _animationIndex++;
                return;
            }
            MoveToNextPhase(PHASE_VERSION);
            _titleTimer.Interval = 90;
        }

        private void AnimateVersion()
        {
            if (_animationIndex < AppVersion.Length)
            {
                slblAppVersion.Text = AppVersion.Substring(0, _animationIndex + 1);
                _animationIndex++;
                return;
            }

            // الأنيميشن بيخلص مرة واحدة وبعدها الشاشة تهدى.
            // قبل كده كان بيعيد نفسه كل 3 ثواني طول ما الشاشة مفتوحة.
            _titleTimer.Stop();
        }

        private void MoveToNextPhase(int nextPhase)
        {
            _animationPhase = nextPhase;
            _animationIndex = 0;
            _titleTimer.Interval = 75;
        }

        private void RestartAnimation()
        {
            _titleTimer.Stop();
        }

        #endregion

        #region Error Animation Logic

        private void InitializeErrorAnimation()
        {
            _errorAnimTimer = new System.Windows.Forms.Timer { Interval = 20 };
            _errorAnimTimer.Tick += ErrorAnimTimer_Tick;
            // بداية إخفاء جميع الأخطاء
            HideAllErrors();
        }

        private void StopErrorAnimation()
        {
            _errorAnimTimer?.Stop();
            _errorAnimTimer?.Dispose();
            _errorAnimTimer = null;
        }

        /// <summary>
        /// إظهار خطأ مع تأثير انزلاق للأعلى، ثم إخفاؤه تلقائياً بعد 3 ثوانٍ.
        /// </summary>

        private void ShowError(Label errorLabel, string message)
        {
            // إخفاء أي خطأ آخر
            HideAllErrors();

            if (errorLabel == null || string.IsNullOrWhiteSpace(message))
                return;

            // التأكد من وجود الموضع الأصلي في القاموس
            if (!_originalLabelTops.ContainsKey(errorLabel))
                return;

            errorLabel.Text = message;
            errorLabel.Visible = true;

            // استخدم الموضع الأصلي الثابت (وليس الموضع الحالي المتغير)
            int originalTop = _originalLabelTops[errorLabel];
            _errorTargetTop = originalTop;               // الهدف هو المكان الأصلي
            _errorStartTop = originalTop + 20;           // نبدأ من تحت بـ 20 بكسل
            errorLabel.Top = _errorStartTop;

            _currentErrorLabel = errorLabel;
            _errorStepIndex = 0;
            _isErrorAnimating = true;

            _errorAnimTimer.Interval = 20;
            _errorAnimTimer.Start();

            // جدولة الإخفاء التلقائي بعد 3 ثوانٍ
            System.Windows.Forms.Timer autoHideTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            autoHideTimer.Tick += (s, e) =>
            {
                autoHideTimer.Stop();
                autoHideTimer.Dispose();
                HideAllErrors();
            };
            autoHideTimer.Start();
        }


        private void ErrorAnimTimer_Tick(object sender, EventArgs e)
        {
            if (!_isErrorAnimating || _currentErrorLabel == null)
            {
                _errorAnimTimer.Stop();
                return;
            }

            _errorStepIndex++;
            float progress = (float)_errorStepIndex / ERROR_ANIMATION_STEPS;
            if (progress >= 1f)
            {
                progress = 1f;
                _isErrorAnimating = false;
                _errorAnimTimer.Stop();
            }

            // حساب الموضع الجديد (تزاید سلس)
            int currentTop = _errorStartTop - (int)((_errorStartTop - _errorTargetTop) * progress);
            _currentErrorLabel.Top = currentTop;
        }

        private void HideAllErrors()
        {
            _errorAnimTimer?.Stop();
            _isErrorAnimating = false;
            _currentErrorLabel = null;

            slblUserIsNotExist.Visible = false;
            slblWrongPassword.Visible = false;
            slblGeneralError.Visible = false;
        }

        #endregion

        #region Login Logic

        /// <summary>التحقق من الدخول بيمشي في الخلفية، والزرار بيتقفل لحد ما يرد.</summary>
        private bool _loginRunning;

        private async void stbnLogin_Click(object sender, EventArgs e)
        {
            if (_loginRunning)
                return;

            string username = stbxUserName.Text.Trim();
            string password = stbxPassowrd.Text;

            // تحقق أولي
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError(slblGeneralError, "يرجى إدخال اسم المستخدم.");
                stbxUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError(slblGeneralError, "يرجى إدخال كلمة المرور.");
                stbxPassowrd.Focus();
                return;
            }

            // محاولة تسجيل الدخول (Login نفسه هو اللي بيفتح الجلسة بعد ما يتأكد من الموظف)
            clsAuthBusiness authBusiness = new clsAuthBusiness();

            _loginRunning = true;
            stbnLogin.Enabled = false;
            UseWaitCursor = true;

            Sabra.LogicLayer.OperationResult<Sabra.DataLayer.Models.User> CurrentUser = null;

            try
            {
                var loginTask = Task.Run(() => authBusiness.Login(username, password));

                // لو الاتصال بالداتابيز معلّق، بنقول للمستخدم إنها مشكلة اتصال
                // بدل ما الشاشة تفضل شبه متجمدة من غير تفسير.
                var completed = await Task.WhenAny(loginTask, Task.Delay(TimeSpan.FromSeconds(30)));

                if (completed != loginTask)
                {
                    ShowError(slblGeneralError, "الاتصال بالداتابيز بياخد وقت طويل. راجع الشبكة وجرب تاني.");

                    stbxPassowrd.Focus();

                    return;
                }

                CurrentUser = await loginTask;
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "frmLogin.stbnLogin_Click");

                ShowError(slblGeneralError, "تعذر تسجيل الدخول: " + ex.Message);

                return;
            }
            finally
            {
                _loginRunning = false;
                stbnLogin.Enabled = true;
                UseWaitCursor = false;
            }

            if (CurrentUser == null)
            {
                ShowError(slblGeneralError, "تعذر تسجيل الدخول، جرب تاني.");
                stbxUserName.Focus();

                return;
            }

            if (CurrentUser.Success)
            {
                // تحذير إن الحساب لسه بكلمة المرور الافتراضية.
                if (password == DefaultPassword)
                {
                    MessageBox.Show(
                        "الحساب ده لسه بكلمة المرور الافتراضية.\n" +
                        "غيّرها من شاشة الإعدادات أو من إدارة المستخدمين في أقرب وقت.",
                        "تحذير أمان",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                stbxPassowrd.Clear();

                this.Hide();

                bool logoutRequested;

                using (var main = new frmMain())
                {
                    main.ShowDialog();
                    logoutRequested = main.LogoutRequested;
                }

                authBusiness.Logout();

                stbxUserName.Clear();
                stbxPassowrd.Clear();
                HideAllErrors();

                // المستخدم قفل البرنامج بنفسه: نقفل شاشة الدخول كمان.
                if (!logoutRequested)
                {
                    Close();
                    return;
                }

                // تسجيل خروج: بنرجّع شاشة الدخول بدل ما البرنامج كله يقفل
                // ويحتاج يتفتح من الأول مع كل وردية.
                Show();
                stbxUserName.Focus();
            }
            else
            {
                // فشل – عرض الخطأ المناسب
                string errorMsg = CurrentUser.Message;
                if (errorMsg == clsSystemNames.AuthUserNotFound)
                {
                    ShowError(slblUserIsNotExist, errorMsg);
                    stbxUserName.Focus();
                }
                else if (errorMsg == clsSystemNames.AuthWrongPassword)
                {
                    ShowError(slblWrongPassword, errorMsg);
                    stbxPassowrd.Focus();
                }
                else
                {
                    ShowError(slblGeneralError, errorMsg);
                    stbxUserName.Focus();
                }
            }
        }

        #endregion

        #region Cancel / Close

        private void sbtnCancelLogin_Click(object sender, EventArgs e)
        {
            Close();
            clsAppSession.ClearSession(); // Clear session on logout

        }

        #endregion

        protected override bool ProcessCmdKey(
            ref Message msg,
            Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                stbnLogin.PerformClick();
                return true;
            }

            if (keyData == Keys.Escape)
            {
                sbtnCancelLogin.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        #region Password Visibility Toggle

        private void cbxPasswordVisibility_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxPasswordVisibility.Checked)
            {
                cbxPasswordVisibility.Text = "إخفاء كلمة المرور";
                stbxPassowrd.PasswordChar = false;
            }
            else
            {
                cbxPasswordVisibility.Text = "إظهار كلمة المرور";
                stbxPassowrd.PasswordChar = true;
            }
        }

        #endregion
    }
}