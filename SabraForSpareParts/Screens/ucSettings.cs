using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucSettings : SabraUserControl
    {
        // =========================================================
        // Settings Model
        // =========================================================

        // =========================================================
        // Current Settings
        // =========================================================

        private clsStoreSettings _settings;

        // =========================================================
        // Constructor
        // =========================================================

        public ucSettings()
        {
            InitializeComponent();

            // الهيدر والكروت تحت بعض بمقاسات صريحة، بدل إحداثيات ثابتة
            // كانت بتسيب فراغ فوق وتحت.
            clsScreenLayout.StackScrollable(this, clsFormShell.HeaderControl(this, sabraPanel2), sabraPanel1, sabraPanel3);

            BuildLayout();
        }

        /// <summary>
        /// الشاشة كلها تخطيط مش إحداثيات: جدول جذري بثلاث صفوف
        /// (هيدر / بيانات المحل / شريط الأزرار)، وبيانات المحل في جدول
        /// بعمودين (الليبل والحقل). مفيش أي رقم بكسل في الترتيب،
        /// فالشاشة بتتظبط لوحدها على أي مقاس نافذة.
        /// </summary>
        /// <summary>
        /// تحقق فوري من البريد: لو النص مش بريد صحيح، الليبل بيتحول لتحذير أحمر،
        /// وأول ما يبقى صح بيرجع لشكله الطبيعي.
        /// </summary>
        private void WireLiveEmailValidation()
        {
            if (stbxMainEmail == null || sabraLabel8 == null)
                return;

            string original = sabraLabel8.Text;
            Color originalColor = sabraLabel8.ForeColor;

            stbxMainEmail.TextChanged += (_, _) =>
            {
                string email = stbxMainEmail.Text.Trim();

                bool invalid = !string.IsNullOrWhiteSpace(email) && !IsValidEmail(email);

                sabraLabel8.Text = invalid ? "بريد إلكتروني غير صحيح" : original;
                sabraLabel8.ForeColor = invalid ? clsTheme.Danger : originalColor;
            };
        }

        private void BuildLayout()
        {
            var fields = new (Control Label, Control Input)[]
            {
                (sabraLabel2, stbxTheNameOfStore),
                (sabraLabel4, sabraTextBoxCommercialregistrationnumber),
                (sabraLabel5, stbxAddressOfStore),
                (sabraLabel6, stbxPhoneNumber),
                (sabraLabel8, stbxMainEmail)
            };

            // تحقق فوري من الإيميل: رسالة تحت الخانة بدل ما تظهر بعد الحفظ.
            WireLiveEmailValidation();

            // نفك الحقول من البانل القديم ونعيد ترتيبها في جدول
            sabraPanel1.Controls.Clear();

            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(20, 16, 20, 16),
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };

            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            int row = 0;

            if (slblBasicInfoTitle != null)
            {
                slblBasicInfoTitle.Dock = DockStyle.Fill;
                slblBasicInfoTitle.TextAlign = ContentAlignment.MiddleRight;
                slblBasicInfoTitle.Margin = new Padding(0, 0, 0, 10);
                slblBasicInfoTitle.Height = 36;

                form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                clsTableLayoutSafe.Place(form, slblBasicInfoTitle, 0, row);
                form.SetColumnSpan(slblBasicInfoTitle, 2);
                row++;
            }

            foreach (var field in fields)
            {
                if (field.Label != null)
                {
                    field.Label.Dock = DockStyle.Fill;
                    field.Label.Margin = new Padding(8, 6, 8, 6);
                    field.Label.Height = 40;

                    if (field.Label is Label labelText)
                        labelText.TextAlign = ContentAlignment.MiddleRight;
                }

                if (field.Input != null)
                {
                    field.Input.Dock = DockStyle.Fill;
                    field.Input.Margin = new Padding(8, 6, 8, 6);
                    field.Input.Height = 40;
                }

                form.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                if (field.Label != null)
                    clsTableLayoutSafe.Place(form, field.Label, 0, row);

                if (field.Input != null)
                    clsTableLayoutSafe.Place(form, field.Input, 1, row);

                row++;
            }

            form.RowCount = row;

            // بانل بيانات المحل بقى حاوية للجدول وبيملأ المساحة المتاحة
            sabraPanel1.Dock = DockStyle.Fill;
            sabraPanel1.Controls.Add(form);

            // الجذر: هيدر / المحتوى / شريط الأزرار
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Controls.Remove(sabraPanel2);
            Controls.Remove(sabraPanel1);
            Controls.Remove(sabraPanel3);

            sabraPanel2.Dock = DockStyle.Fill;
            sabraPanel3.Dock = DockStyle.Fill;

            clsTableLayoutSafe.Place(root, sabraPanel2, 0, 0);
            clsTableLayoutSafe.Place(root, sabraPanel1, 0, 1);
            clsTableLayoutSafe.Place(root, sabraPanel3, 0, 2);

            Controls.Add(root);
        }

        // =========================================================
        // Load
        // =========================================================

        private void ucSettings_Load(object sender, EventArgs e)
        {
            LoadSettings();
        }

        // =========================================================
        // Load Settings
        // =========================================================

        /// <summary>الملف المحفوظ تالف: الحفظ بيتمنع لحد ما المستخدم يراجعه.</summary>
        private bool _settingsLoadInvalid;

        private void LoadSettings()
        {
            try
            {
                _settings = clsStoreSettings.Load(out var loadState);

                if (loadState == clsStoreSettings.LoadState.Invalid)
                {
                    // الملف تالف أو مش مقروء: الحقول بتتعرض فاضية بس بنقول للمستخدم
                    // إن دي مش إعداداته، وبنقفل الحفظ لحد ما يقرر.
                    _settingsLoadInvalid = true;

                    MessageBox.Show(
                        "ملف الإعدادات موجود بس مش قادر أقراه، فالحقول اللي تحت مش بياناتك المحفوظة."
                        + Environment.NewLine + Environment.NewLine +
                        "لو حفظت دلوقتي، الإعدادات القديمة هتتستبدل. راجع البيانات الأول أو رجّع الملف من نسخة احتياطية."
                        + Environment.NewLine + Environment.NewLine +
                        "مسار الملف: " + clsStoreSettings.SettingsPath,
                        "ملف الإعدادات غير مقروء",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                // -------------------------------------------------
                // Fill Controls
                // -------------------------------------------------

                stbxTheNameOfStore.Text =
                    _settings.StoreName;

                stbxAddressOfStore.Text =
                    _settings.Address;

                stbxMainEmail.Text =
                    _settings.MainEmail;

                sabraTextBoxCommercialregistrationnumber.Text =
                    _settings.CommercialRegistrationNumber;

                stbxPhoneNumber.Text =
                    _settings.PhoneNumber;

                sabraNumericUpDownNumberOfDaysForDeadStock.Value =
                    _settings.NumberOfDaysForDeadStock;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل إعدادات النظام:\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // Save Settings
        // =========================================================

        private void stbSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        private void SaveSettings()
        {
            try
            {
                // -------------------------------------------------
                // Validation
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(
                    stbxTheNameOfStore.Text))
                {
                    SabraToast.Warning(this, "من فضلك أدخل اسم المتجر.");

                    stbxTheNameOfStore.Focus();

                    return;
                }

                if (string.IsNullOrWhiteSpace(
                    stbxAddressOfStore.Text))
                {
                    SabraToast.Warning(this, "من فضلك أدخل عنوان المتجر.");

                    stbxAddressOfStore.Focus();

                    return;
                }

                if (string.IsNullOrWhiteSpace(
                    stbxPhoneNumber.Text))
                {
                    SabraToast.Warning(this, "من فضلك أدخل رقم الهاتف.");

                    stbxPhoneNumber.Focus();

                    return;
                }

                // -------------------------------------------------
                // Email Validation
                // -------------------------------------------------

                string email =
                    stbxMainEmail.Text.Trim();

                if (!string.IsNullOrWhiteSpace(email) &&
                    !IsValidEmail(email))
                {
                    MessageBox.Show(
                        "البريد الإلكتروني غير صحيح.",
                        "بيانات غير صحيحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    stbxMainEmail.Focus();

                    return;
                }

                // -------------------------------------------------
                // Update Model
                // -------------------------------------------------

                _settings.StoreName =
                    stbxTheNameOfStore.Text.Trim();

                _settings.Address =
                    stbxAddressOfStore.Text.Trim();

                _settings.MainEmail =
                    stbxMainEmail.Text.Trim();

                _settings.CommercialRegistrationNumber =
                    sabraTextBoxCommercialregistrationnumber
                    .Text.Trim();

                _settings.PhoneNumber =
                    stbxPhoneNumber.Text.Trim();

                _settings.NumberOfDaysForDeadStock =
                    Convert.ToInt32(
                        sabraNumericUpDownNumberOfDaysForDeadStock
                        .Value);

                if (!SaveSettingsToDisk(out var saveError))
                {
                    MessageBox.Show(
                        "تعذر حفظ الإعدادات: " + saveError,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SabraToast.Success(this, "تم حفظ إعدادات المتجر بنجاح.\nالبيانات دي هتظهر في ترويسة كل تقرير مطبوع.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء حفظ الإعدادات:\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool SaveSettingsToDisk(out string? error)
        {
            if (_settingsLoadInvalid)
            {
                // الحفظ فوق ملف تالف بيمسح الإعدادات القديمة نهائيًا.
                // بناخد تأكيد صريح من المستخدم الأول.
                bool overwrite = SabraDialogs.Confirm(
                    "ملف الإعدادات غير مقروء",
                    "الملف الموجود مش مقروء، والحفظ هيستبدله بالبيانات اللي في الشاشة. تكمل؟");

                if (!overwrite)
                {
                    error = "اتلغى الحفظ لأن ملف الإعدادات القديم غير مقروء.";
                    return false;
                }

                _settingsLoadInvalid = false;
            }

            return _settings.Save(out error);
        }

        // =========================================================
        // Email Validation
        // =========================================================

        private bool IsValidEmail(string email)
        {
            try
            {
                var address =
                    new System.Net.Mail.MailAddress(email);

                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // =========================================================
        // Store Name
        // =========================================================

        // =========================================================
        // Store Address
        // =========================================================

        // =========================================================
        // Main Email
        // =========================================================

        // =========================================================
        // Commercial Registration Number
        // =========================================================

        // =========================================================
        // Phone Number
        // =========================================================

        // =========================================================
        // Dead Stock Days
        // =========================================================

        private void sabraNumericUpDownNumberOfDaysForDeadStock_ValueChanged(
            object sender,
            EventArgs e)
        {
            // يمكن هنا تحديث Preview أو أي Label
            // لو أضفت واحد لاحقًا.

            int days =
                Convert.ToInt32(
                    sabraNumericUpDownNumberOfDaysForDeadStock.Value);

            if (days <= 0)
                return;
        }

        // =========================================================
        // Panel Paint
        // =========================================================

        // =========================================================
        // Label Click
        // =========================================================
    }
}