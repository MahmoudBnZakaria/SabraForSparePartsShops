using Microsoft.Data.SqlClient;
using Sabra.DataLayer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// شاشة إعداد الاتصال بالداتابيز.
    ///
    /// بتظهر أول تشغيل، أو لو البرنامج مش قادر يوصل للداتابيز، أو لو المستخدم فتحها
    /// من شاشة الإعدادات. بتحفظ في %LOCALAPPDATA%\SabraForSpareParts\appsettings.json
    /// فمش محتاجة صلاحية كتابة في مجلد البرنامج.
    ///
    /// الكيبورد: Tab/Shift+Tab للتنقل، Enter = اختبار الاتصال، Ctrl+S = حفظ، Esc = إلغاء.
    /// </summary>
    public class frmConnectionSetup : Form
    {
        private const string CairoFontName = "Cairo";

        private readonly string? _initialProblem;

        private TextBox _txtServer = null!;
        private TextBox _txtDatabase = null!;
        private RadioButton _rdoWindowsAuth = null!;
        private RadioButton _rdoSqlAuth = null!;
        private TextBox _txtUser = null!;
        private TextBox _txtPassword = null!;
        private Label _lblUser = null!;
        private Label _lblPassword = null!;
        private Label _lblStatus = null!;
        private Button _btnTest = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        public frmConnectionSetup(string? initialProblem = null)
        {
            _initialProblem = initialProblem;

            BuildUi();
            LoadCurrentValues();
            ShowInitialProblem();
        }

        private void BuildUi()
        {
            Text = "إعداد الاتصال بالداتابيز";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 470);
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.WhiteSmoke;
            Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            var lblTitle = MakeLabel("بيانات الاتصال بالسيرفر", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Size = new Size(500, 34);

            var lblHint = MakeLabel("دي نفس البيانات اللي بتتكتب في SQL Server Management Studio.", 9.5F, FontStyle.Regular);
            lblHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblHint.Location = new Point(24, 54);
            lblHint.Size = new Size(500, 24);

            var lblServer = MakeLabel("اسم السيرفر", 10F, FontStyle.Bold);
            lblServer.Location = new Point(24, 88);
            lblServer.Size = new Size(220, 22);

            _txtServer = MakeTextBox();
            _txtServer.Location = new Point(24, 112);
            _txtServer.Size = new Size(500, 30);
            _txtServer.TabIndex = 0;
            _txtServer.AccessibleName = "اسم السيرفر";

            var lblDatabase = MakeLabel("اسم الداتابيز", 10F, FontStyle.Bold);
            lblDatabase.Location = new Point(24, 152);
            lblDatabase.Size = new Size(220, 22);

            _txtDatabase = MakeTextBox();
            _txtDatabase.Location = new Point(24, 176);
            _txtDatabase.Size = new Size(500, 30);
            _txtDatabase.TabIndex = 1;
            _txtDatabase.AccessibleName = "اسم الداتابيز";

            _rdoWindowsAuth = new RadioButton
            {
                Text = "دخول ويندوز (Windows Authentication)",
                Location = new Point(24, 216),
                Size = new Size(500, 26),
                TabIndex = 2,
                Checked = true,
                ForeColor = Color.WhiteSmoke,
                AccessibleName = "دخول ويندوز"
            };
            _rdoWindowsAuth.CheckedChanged += (_, _) => ApplyAuthenticationMode();

            _rdoSqlAuth = new RadioButton
            {
                Text = "دخول SQL Server (اسم مستخدم وكلمة مرور)",
                Location = new Point(24, 246),
                Size = new Size(500, 26),
                TabIndex = 3,
                ForeColor = Color.WhiteSmoke,
                AccessibleName = "دخول SQL Server"
            };
            _rdoSqlAuth.CheckedChanged += (_, _) => ApplyAuthenticationMode();

            _lblUser = MakeLabel("اسم المستخدم", 10F, FontStyle.Bold);
            _lblUser.Location = new Point(24, 284);
            _lblUser.Size = new Size(220, 22);

            _txtUser = MakeTextBox();
            _txtUser.Location = new Point(24, 308);
            _txtUser.Size = new Size(230, 30);
            _txtUser.TabIndex = 4;
            _txtUser.AccessibleName = "اسم المستخدم";

            _lblPassword = MakeLabel("كلمة المرور", 10F, FontStyle.Bold);
            _lblPassword.Location = new Point(294, 284);
            _lblPassword.Size = new Size(220, 22);

            _txtPassword = MakeTextBox();
            _txtPassword.Location = new Point(294, 308);
            _txtPassword.Size = new Size(230, 30);
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.TabIndex = 5;
            _txtPassword.AccessibleName = "كلمة المرور";

            _lblStatus = MakeLabel(string.Empty, 10F, FontStyle.Regular);
            _lblStatus.Location = new Point(24, 348);
            _lblStatus.Size = new Size(500, 44);
            _lblStatus.ForeColor = Color.FromArgb(148, 163, 184);

            _btnTest = MakeButton("اختبار الاتصال", 0);
            _btnTest.Location = new Point(24, 400);
            _btnTest.Size = new Size(150, 40);
            _btnTest.TabIndex = 6;
            _btnTest.Click += (_, _) => TestConnection();

            _btnSave = MakeButton("حفظ ومتابعة", 1);
            _btnSave.Location = new Point(184, 400);
            _btnSave.Size = new Size(150, 40);
            _btnSave.TabIndex = 7;
            _btnSave.BackColor = Color.FromArgb(37, 99, 235);
            _btnSave.Click += (_, _) => SaveAndClose();

            _btnCancel = MakeButton("إلغاء", 2);
            _btnCancel.Location = new Point(374, 400);
            _btnCancel.Size = new Size(150, 40);
            _btnCancel.TabIndex = 8;
            _btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblTitle, lblHint, lblServer, _txtServer, lblDatabase, _txtDatabase,
                _rdoWindowsAuth, _rdoSqlAuth, _lblUser, _txtUser, _lblPassword, _txtPassword,
                _lblStatus, _btnTest, _btnSave, _btnCancel
            });

            AcceptButton = _btnTest;
            CancelButton = _btnCancel;

            KeyDown += (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    e.SuppressKeyPress = true;
                    SaveAndClose();
                }
            };

            ApplyAuthenticationMode();
        }

        private static Label MakeLabel(string text, float size, FontStyle style) => new()
        {
            Text = text,
            Font = new Font(CairoFontName, size, style, GraphicsUnit.Point, 0),
            ForeColor = Color.WhiteSmoke,
            AutoSize = false,
            BackColor = Color.Transparent
        };

        private TextBox MakeTextBox() => new()
        {
            Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0),
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.WhiteSmoke,
            BorderStyle = BorderStyle.FixedSingle,
            RightToLeft = RightToLeft.No
        };

        private Button MakeButton(string text, int index) => new()
        {
            Text = text,
            Font = new Font(CairoFontName, 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.WhiteSmoke,
            TabIndex = index,
            UseVisualStyleBackColor = false
        };

        private void LoadCurrentValues()
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(clsConnectionManager.ConnectionString);
                _txtServer.Text = string.IsNullOrWhiteSpace(builder.DataSource) ? "." : builder.DataSource;
                _txtDatabase.Text = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                    ? "SabraForSparePartsDatabase"
                    : builder.InitialCatalog;

                if (!builder.IntegratedSecurity)
                {
                    _rdoSqlAuth.Checked = true;
                    _txtUser.Text = builder.UserID;
                    _txtPassword.Text = builder.Password;
                }
            }
            catch
            {
                _txtServer.Text = ".";
                _txtDatabase.Text = "SabraForSparePartsDatabase";
            }
        }

        private void ShowInitialProblem()
        {
            if (!string.IsNullOrWhiteSpace(_initialProblem))
            {
                SetStatus($"مش قادر أوصل للداتابيز: {_initialProblem}", isError: true);
                return;
            }

            SetStatus($"الإعدادات الحالية: {clsConnectionManager.DescribeConnection()}", isError: false);
        }

        private void ApplyAuthenticationMode()
        {
            var useSql = _rdoSqlAuth.Checked;

            _txtUser.Enabled = useSql;
            _txtPassword.Enabled = useSql;
            _lblUser.Enabled = useSql;
            _lblPassword.Enabled = useSql;
            _txtUser.TabStop = useSql;
            _txtPassword.TabStop = useSql;
        }

        private string BuildConnectionString()
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = string.IsNullOrWhiteSpace(_txtServer.Text) ? "." : _txtServer.Text.Trim(),
                InitialCatalog = string.IsNullOrWhiteSpace(_txtDatabase.Text)
                    ? "SabraForSparePartsDatabase"
                    : _txtDatabase.Text.Trim(),
                TrustServerCertificate = true,
                ConnectTimeout = 15
            };

            if (_rdoSqlAuth.Checked)
            {
                builder.IntegratedSecurity = false;
                builder.UserID = _txtUser.Text.Trim();
                builder.Password = _txtPassword.Text;
            }
            else
            {
                builder.IntegratedSecurity = true;
            }

            return builder.ConnectionString;
        }

        private void TestConnection()
        {
            var connectionString = BuildConnectionString();

            if (_rdoSqlAuth.Checked && string.IsNullOrWhiteSpace(_txtUser.Text))
            {
                SetStatus("اكتب اسم مستخدم SQL Server الأول.", isError: true);
                _txtUser.Focus();
                return;
            }

            UseWaitCursor = true;
            SetStatus("بنجرب الاتصال...", isError: false);

            try
            {
                if (clsConnectionManager.TestConnection(connectionString, out var error))
                    SetStatus("تم الاتصال بالسيرفر والداتابيز بنجاح.", isError: false);
                else
                    SetStatus($"فشل الاتصال: {error}", isError: true);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void SaveAndClose()
        {
            var connectionString = BuildConnectionString();

            if (!clsConnectionManager.TestConnection(connectionString, out var error))
            {
                var answer = MessageBox.Show(
                    $"الاتصال فشل:\n{error}\n\nعايز تحفظ الإعدادات زي ما هي؟",
                    "الاتصال فشل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (answer != DialogResult.Yes) return;
            }

            if (!clsConnectionManager.Save(connectionString, out var saveError))
            {
                SetStatus(saveError ?? "تعذر حفظ الإعدادات.", isError: true);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void SetStatus(string message, bool isError)
        {
            _lblStatus.Text = message;
            _lblStatus.ForeColor = isError ? Color.FromArgb(248, 113, 113) : Color.FromArgb(148, 163, 184);
        }
    }
}
