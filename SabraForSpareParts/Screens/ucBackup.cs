using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.DataLayer;
using Sabra.LogicLayer;
using Timer = System.Windows.Forms.Timer;

namespace SabraForSpareParts.Screens
{
    public partial class ucBackup : SabraUserControl
    {
        #region Fields

        private readonly Timer _backupTimer;

        private readonly clsBackupBusiness _backupBusiness = new clsBackupBusiness();

        private SettingsData _settings;

        private bool _isLoadingSettings;
        private bool _isBackingUp;
        private bool _isRestoring;

        private readonly string _settingsDirectory;
        private readonly string _settingsFilePath;

        #endregion

        #region Constructor

        public ucBackup()
        {
            InitializeComponent();

            // الكروت بتترتب تحت الهيدر بالترتيب بدل إحداثيات ثابتة، فالشاشة
            // بتتمدد وتتقلص مع النافذة من غير قص.
            clsScreenLayout.StackScrollable(this, sabraPanel2,
                sabraPanel1, sabraPanel3, sabraPanel5, sabraPanel6);

            // «آخر نسخة احتياطية» كان متراكب على تاريخ النسخة في نفس المكان.
            clsCardLayout.StackPair(sabraPanel1, slblBasicInfoTitle, lblDateTimeAndSizeOfTheLastSuccBackUp);

            _settingsDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SabraForSpareParts"
            );

            _settingsFilePath = Path.Combine(
                _settingsDirectory,
                "settings.json"
            );

            _backupTimer = new Timer
            {
                Interval = 60 * 1000
            };

            _backupTimer.Tick += BackupTimer_Tick;
        }

        #endregion

        #region Load

        private async void ucSettings_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoadingSettings = true;

                //CreateRequiredDirectories();

                _settings = await LoadSettingsAsync();

                ApplySettingsToUI();

                ConfigureBackupControls();

                await RefreshDatabaseStatusAsync();

                StartAutomaticBackupTimer();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل إعدادات النظام.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isLoadingSettings = false;
            }
        }

        #endregion

        #region Settings

        private async Task<SettingsData> LoadSettingsAsync()
        {
            try
            {
                if (!File.Exists(_settingsFilePath))
                {
                    var defaultSettings = CreateDefaultSettings();

                    await SaveSettingsAsync(defaultSettings);

                    return defaultSettings;
                }

                string json = await File.ReadAllTextAsync(
                    _settingsFilePath,
                    Encoding.UTF8
                );

                var settings = JsonSerializer.Deserialize<SettingsData>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                return settings ?? CreateDefaultSettings();
            }
            catch
            {
                return CreateDefaultSettings();
            }
        }

        private SettingsData CreateDefaultSettings()
        {
            string defaultBackupPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments),
                "SabraForSpareParts",
                "Backups"
            );

            return new SettingsData
            {
                BackupLocation = defaultBackupPath,

                AutomaticBackupEnabled = true,

                BackupRepetition = "يومي",

                BackupTime = new TimeSpan(
                    23,
                    0,
                    0
                ),

                LastBackupDate = null,

                LastBackupFile = null,

                LastRestoreDate = null,

                LastRestoreFile = null,

                GoogleDriveEnabled = false,

                GoogleDrivePath = "",

                CreateBackupBeforeRestore = true,

                KeepBackupHistory = true,

                MaxBackupFiles = 30
            };
        }

        private async Task SaveSettingsAsync(SettingsData settings)
        {
            try
            {
               //CreateRequiredDirectories();

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(
                    settings,
                    options
                );

                string tempFile = _settingsFilePath + ".tmp";

                await File.WriteAllTextAsync(
                    tempFile,
                    json,
                    Encoding.UTF8
                );

                if (File.Exists(_settingsFilePath))
                    File.Delete(_settingsFilePath);

                File.Move(
                    tempFile,
                    _settingsFilePath
                );
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "تعذر حفظ ملف الإعدادات.\n" + ex.Message
                );
            }
        }

        #endregion

        #region UI Settings

        private void ApplySettingsToUI()
        {
            if (_settings == null)
                _settings = CreateDefaultSettings();

            // Backup location — من الإعدادات، ولو مفيش بنستخدم مجلد appsettings
            // ثم الافتراضي بتاع البرنامج (تحت LOCALAPPDATA) مش مسار مكتوب في الكود.
            if (stbxSaveLocationPath != null)
            {
                string location = _settings.BackupLocation;

                if (string.IsNullOrWhiteSpace(location))
                    location = clsConnectionManager.ReadBackupSettings().DefaultFolder;

                if (string.IsNullOrWhiteSpace(location))
                    location = _backupBusiness.GetDefaultBackupFolder();

                stbxSaveLocationPath.Text = location;
            }

            // Automatic backup
            if (checkBoxActiveAutomaticBackup != null)
            {
                checkBoxActiveAutomaticBackup.Checked =
                    _settings.AutomaticBackupEnabled;
            }

            // Repetition
            if (cmbxRepition != null)
            {
                cmbxRepition.Items.Clear();

                cmbxRepition.Items.Add("يومي");
                cmbxRepition.Items.Add("أسبوعي");
                cmbxRepition.Items.Add("شهري");

                string repetition =
                    _settings.BackupRepetition ?? "يومي";

                int index =
                    cmbxRepition.Items.IndexOf(repetition);

                cmbxRepition.SelectedIndex =
                    index >= 0 ? index : 0;
            }

            // Backup time
            if (TimePicker != null)
            {
                DateTime today = DateTime.Today.Add(
                    _settings.BackupTime
                );

                TimePicker.Value = today;
            }
        }

        private void ConfigureBackupControls()
        {
            if (cmbxRepition != null &&
                cmbxRepition.Items.Count == 0)
            {
                cmbxRepition.Items.Add("يومي");
                cmbxRepition.Items.Add("أسبوعي");
                cmbxRepition.Items.Add("شهري");

                cmbxRepition.SelectedIndex = 0;
            }

            if (TimePicker != null)
            {
                TimePicker.Format =
                    DateTimePickerFormat.Time;

                TimePicker.ShowUpDown = true;
            }
        }

        #endregion

        #region Save Button

        private async void sbtnSaveSettings_Click(
            object sender,
            EventArgs e)
        {
            if (_isLoadingSettings)
                return;

            try
            {
                if (!ValidateSettings())
                    return;

                SetControlsEnabled(false);

                UpdateSettingsFromUI();

                await SaveSettingsAsync(_settings);

                ConfigureBackupTimer();

                SabraToast.Success(this, "تم حفظ الإعدادات بنجاح.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حفظ الإعدادات.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        private void UpdateSettingsFromUI()
        {
            if (_settings == null)
                _settings = CreateDefaultSettings();

            if (stbxSaveLocationPath != null)
            {
                _settings.BackupLocation =
                    stbxSaveLocationPath.Text.Trim();
            }

            if (checkBoxActiveAutomaticBackup != null)
            {
                _settings.AutomaticBackupEnabled =
                    checkBoxActiveAutomaticBackup.Checked;
            }

            if (cmbxRepition != null &&
                cmbxRepition.SelectedItem != null)
            {
                _settings.BackupRepetition =
                    cmbxRepition.SelectedItem.ToString();
            }

            if (TimePicker != null)
            {
                _settings.BackupTime =
                    TimePicker.Value.TimeOfDay;
            }
        }

        #endregion

        #region Validation

        private bool ValidateSettings()
        {
            string backupPath =
                stbxSaveLocationPath?.Text.Trim();

            if (string.IsNullOrWhiteSpace(backupPath))
            {
                MessageBox.Show(
                    "من فضلك اختر مكان حفظ النسخ الاحتياطية.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            try
            {
                if (!Directory.Exists(backupPath))
                {
                    Directory.CreateDirectory(backupPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "مسار النسخ الاحتياطي غير صالح.\n\n" +
                    ex.Message,
                    "مسار غير صالح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (cmbxRepition != null &&
                cmbxRepition.SelectedItem == null)
            {
                MessageBox.Show(
                    "من فضلك اختر تكرار النسخ الاحتياطي.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        #endregion

        #region Open Backup Location

        private void btnOpenLocationInComputer_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string path =
                    stbxSaveLocationPath?.Text.Trim();

                if (string.IsNullOrWhiteSpace(path))
                {
                    MessageBox.Show(
                        "لم يتم تحديد مكان النسخ الاحتياطي.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"\"{path}\"",
                        UseShellExecute = true
                    }
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر فتح مكان النسخ الاحتياطي.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Location TextBox

        private void stbxSaveLocationPath_Load(
            object sender,
            EventArgs e)
        {
            // لا يوجد كود مطلوب هنا حاليًا.
        }

        #endregion

        #region Browse Location

        private async void sabraButton1_Click(
            object sender,
            EventArgs e)
        {
            if (_isBackingUp || _isRestoring)
                return;

            string folder = stbxSaveLocationPath?.Text?.Trim();

            if (string.IsNullOrWhiteSpace(folder))
            {
                using var dialog = new FolderBrowserDialog
                {
                    Description = "اختر مكان حفظ النسخ الاحتياطية",
                    ShowNewFolderButton = true
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                folder = dialog.SelectedPath;
                stbxSaveLocationPath.Text = folder;
            }

            try
            {
                _isBackingUp = true;
                SetControlsEnabled(false);

                string backupFile = await CreateDatabaseBackupAsync(folder);

                _settings.LastBackupDate = DateTime.Now;
                _settings.LastBackupFile = backupFile;
                await SaveSettingsAsync(_settings);

                CleanupOldBackups();

                MessageBox.Show("تم إنشاء النسخة الاحتياطية وفحصها بنجاح.\n\n" + backupFile, "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "فشل النسخ الاحتياطي.\n\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isBackingUp = false;
                SetControlsEnabled(true);
                await RefreshDatabaseStatusAsync();
            }
        }

        #endregion

        #region Google Drive

        private async void btnBackupToGoogleDrive_Click(
            object sender,
            EventArgs e)
        {
            if (_isBackingUp)
                return;

            try
            {
                string googleDrivePath =
                    FindGoogleDriveFolder();

                if (string.IsNullOrWhiteSpace(
                    googleDrivePath))
                {
                    MessageBox.Show(
                        "لم يتم العثور على مجلد Google Drive على الكمبيوتر.\n\n" +
                        "تأكد من تثبيت Google Drive for Desktop " +
                        "أو اختر مجلد Google Drive كمكان للنسخ الاحتياطي.",
                        "Google Drive",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                SetControlsEnabled(false);

                string backupFile =
                    await CreateDatabaseBackupAsync(
                        googleDrivePath
                    );

                if (string.IsNullOrWhiteSpace(
                    backupFile))
                {
                    return;
                }

                _settings.GoogleDriveEnabled = true;
                _settings.GoogleDrivePath =
                    googleDrivePath;

                _settings.LastBackupDate =
                    DateTime.Now;

                _settings.LastBackupFile =
                    backupFile;

                await SaveSettingsAsync(_settings);

                MessageBox.Show("تم إنشاء نسخة احتياطية حقيقية في مجلد Google Drive على الجهاز،\n" +
                    "وهو المجلد اللي تطبيق Google Drive بيرفعه للسحابة.\n\n" +
                    backupFile, "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء النسخ إلى Google Drive.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        private string FindGoogleDriveFolder()
        {
            var possiblePaths =
                new List<string>();

            string userProfile =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.UserProfile
                );

            possiblePaths.Add(
                Path.Combine(
                    userProfile,
                    "Google Drive"
                )
            );

            possiblePaths.Add(
                Path.Combine(
                    userProfile,
                    "My Drive"
                )
            );

            // مسار Google Drive بقى إعداد في appsettings.json بدل ما يكون
            // مكتوب في الكود على حرف قرص معيّن.
            var backupSettings = clsConnectionManager.ReadBackupSettings();

            if (!string.IsNullOrWhiteSpace(backupSettings.GoogleDriveFolder))
                possiblePaths.Insert(0, backupSettings.GoogleDriveFolder.Trim());

            foreach (string path in possiblePaths)
            {
                try
                {
                    if (Directory.Exists(path))
                    {
                        string backupPath =
                            Path.Combine(
                                path,
                                "SabraForSpareParts",
                                "Backups"
                            );

                        Directory.CreateDirectory(
                            backupPath
                        );

                        return backupPath;
                    }
                }
                catch
                {
                    // Try next location.
                }
            }

            return null;
        }

        #endregion

        #region Automatic Backup

        private void checkBoxActiveAutomaticBackup_CheckedChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoadingSettings)
                return;

            bool enabled =
                checkBoxActiveAutomaticBackup.Checked;

            if (cmbxRepition != null)
                cmbxRepition.Enabled = enabled;

            if (TimePicker != null)
                TimePicker.Enabled = enabled;

            if (enabled)
            {
                ConfigureBackupTimer();
            }
            else
            {
                _backupTimer.Stop();
            }
        }

        private void cmbxRepition_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoadingSettings)
                return;

            ConfigureBackupTimer();
        }

        private void TimePicker_ValueChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoadingSettings)
                return;

            ConfigureBackupTimer();
        }

        private void StartAutomaticBackupTimer()
        {
            ConfigureBackupTimer();

            _backupTimer.Start();
        }

        private void ConfigureBackupTimer()
        {
            if (_settings == null)
                return;

            if (checkBoxActiveAutomaticBackup == null)
                return;

            if (!checkBoxActiveAutomaticBackup.Checked)
            {
                _backupTimer.Stop();
                return;
            }

            _backupTimer.Interval =
                60 * 1000;

            _backupTimer.Start();
        }

        private async void BackupTimer_Tick(
            object sender,
            EventArgs e)
        {
            if (_isBackingUp)
                return;

            if (_settings == null)
                return;

            if (!checkBoxActiveAutomaticBackup.Checked)
                return;

            if (cmbxRepition?.SelectedItem == null)
                return;

            DateTime now =
                DateTime.Now;

            DateTime backupTime =
                DateTime.Today.Add(
                    TimePicker.Value.TimeOfDay
                );

            if (now < backupTime)
                return;

            if (!ShouldRunAutomaticBackup(now))
                return;

            await RunAutomaticBackupAsync();
        }

        private bool ShouldRunAutomaticBackup(
            DateTime now)
        {
            if (!_settings.LastBackupDate.HasValue)
                return true;

            DateTime last =
                _settings.LastBackupDate.Value;

            string repetition =
                cmbxRepition.SelectedItem.ToString();

            if (repetition == "يومي")
            {
                return now.Date >
                       last.Date;
            }

            if (repetition == "أسبوعي")
            {
                return now >= last.AddDays(7);
            }

            if (repetition == "شهري")
            {
                return now >= last.AddMonths(1);
            }

            return false;
        }

        private async Task RunAutomaticBackupAsync()
        {
            if (_isBackingUp)
                return;

            try
            {
                _isBackingUp = true;

                string path =
                    stbxSaveLocationPath.Text.Trim();

                if (string.IsNullOrWhiteSpace(path))
                    return;

                Directory.CreateDirectory(path);

                string backupFile =
                    await CreateDatabaseBackupAsync(
                        path
                    );

                if (string.IsNullOrWhiteSpace(
                    backupFile))
                {
                    return;
                }

                _settings.LastBackupDate =
                    DateTime.Now;

                _settings.LastBackupFile =
                    backupFile;

                await SaveSettingsAsync(_settings);

                CleanupOldBackups();
            }
            catch
            {
                // Automatic backup should never
                // crash the application.
            }
            finally
            {
                _isBackingUp = false;
            }
        }

        #endregion

        #region Backup

        private async Task<string> CreateDatabaseBackupAsync(
            string destinationFolder)
        {
            if (string.IsNullOrWhiteSpace(destinationFolder))
                throw new InvalidOperationException(
                    "لم يتم تحديد مكان النسخة الاحتياطية.");

            SetBackupProgress("بيتم إنشاء النسخة الاحتياطية...");

            var result = await Task.Run(() =>
                _backupBusiness.CreateBackup(
                    destinationFolder,
                    percent => SetBackupProgress($"بيتم النسخ... {percent}%")));

            if (!result.Success)
                throw new InvalidOperationException(result.Message);

            SetBackupProgress(result.Message);

            await RefreshDatabaseStatusAsync();

            return result.Data.FilePath;
        }

        /// <summary>بيحدّث البيانات اللي فوق: اسم الداتابيز، حجمها، وآخر نسخة احتياطية حقيقية.</summary>
        private async Task RefreshDatabaseStatusAsync()
        {
            try
            {
                var status = await Task.Run(() => _backupBusiness.GetStatus());
                if (!status.Success)
                    return;

                var info = status.Data;

                var folder = stbxSaveLocationPath?.Text?.Trim();
                List<clsBackupFileItem> files = new List<clsBackupFileItem>();

                if (!string.IsNullOrWhiteSpace(folder))
                {
                    var list = await Task.Run(() => _backupBusiness.ListBackups(folder));
                    if (list.Success && list.Data != null)
                        files = list.Data;
                }

                var latest = files.FirstOrDefault();

                if (slblCustomerNameAndCreditLimit != null)
                {
                    slblCustomerNameAndCreditLimit.Text = latest == null
                        ? "مفيش نسخة احتياطية بعد"
                        : "آخر نسخة احتياطية";
                }

                if (lblDateTimeAndSizeOfTheLastSuccBackUp != null)
                {
                    var latestText = latest == null
                        ? "لسه ماتعملتش أي نسخة في المكان المحدد"
                        : $"{latest.CreatedAt:dd MMM yyyy - hh:mm tt} | الحجم: {latest.SizeText}";

                    lblDateTimeAndSizeOfTheLastSuccBackUp.Text =
                        $"{latestText}\nالداتابيز: {info.DatabaseName} — {info.DataSizeMb:0.0} ميجا";
                }
            }
            catch
            {
                // عرض حالة الداتابيز مش ضروري عشان الشاشة تشتغل.
            }
        }

        private void SetBackupProgress(string message)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetBackupProgress(message)));
                return;
            }

            if (lblDateTimeAndSizeOfTheLastSuccBackUp != null)
                lblDateTimeAndSizeOfTheLastSuccBackUp.Text = message;
        }

        #endregion

        #region Restore

        private async void btnRestore_Click(
            object sender,
            EventArgs e)
        {
            if (_isRestoring)
                return;

            try
            {
                using (var dialog =
                    new OpenFileDialog())
                {
                    dialog.Title =
                        "اختيار نسخة احتياطية للاسترجاع";

                    dialog.Filter =
                        "Backup Files (*.bak)|*.bak|" +
                        "All Files (*.*)|*.*";

                    dialog.Multiselect = false;

                    string initialDirectory =
                        stbxSaveLocationPath?.Text.Trim();

                    if (Directory.Exists(
                        initialDirectory))
                    {
                        dialog.InitialDirectory =
                            initialDirectory;
                    }

                    if (dialog.ShowDialog() !=
                        DialogResult.OK)
                    {
                        return;
                    }

                    string backupFile =
                        dialog.FileName;

                    DialogResult result =
                        MessageBox.Show(
                            "هل أنت متأكد من استرجاع هذه النسخة؟\n\n" +
                            Path.GetFileName(backupFile) +
                            "\n\n" +
                            "كل البيانات الحالية هتتستبدل ببيانات النسخة دي،\n" +
                            "وأي حد تاني فاتح البرنامج هيتقفل عليه.\n" +
                            "العملية مش قابلة للتراجع بعد ما تبدأ.",
                            "تأكيد الاسترجاع",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                        );

                    if (result != DialogResult.Yes)
                        return;

                    _isRestoring = true;

                    SetControlsEnabled(false);

                    if (_settings.CreateBackupBeforeRestore)
                    {
                        string safetyFolder =
                            stbxSaveLocationPath.Text.Trim();

                        if (!string.IsNullOrWhiteSpace(
                            safetyFolder))
                        {
                            await CreateDatabaseBackupAsync(
                                safetyFolder
                            );
                        }
                    }

                    bool restored =
                        await RestoreDatabaseBackupAsync(
                            backupFile
                        );

                    if (restored)
                    {
                        _settings.LastRestoreDate =
                            DateTime.Now;

                        _settings.LastRestoreFile =
                            backupFile;

                        await SaveSettingsAsync(
                            _settings
                        );

                        MessageBox.Show("تم استرجاع النسخة الاحتياطية بنجاح.\n\n" +
                            "اقفل البرنامج وافتحه تاني قبل ما تكمل شغل.", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء استرجاع النسخة الاحتياطية.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isRestoring = false;

                SetControlsEnabled(true);
            }
        }

        private async Task<bool> RestoreDatabaseBackupAsync(
            string backupFile)
        {
            if (!File.Exists(backupFile))
                throw new FileNotFoundException(
                    "ملف النسخة الاحتياطية غير موجود.",
                    backupFile);

            SetBackupProgress("بتأكد إن الملف نسخة سليمة قبل الاسترجاع...");

            var result = await Task.Run(() =>
                _backupBusiness.RestoreBackup(
                    backupFile,
                    message => SetBackupProgress(message)));

            if (!result.Success)
                throw new InvalidOperationException(result.Message);

            SetBackupProgress(result.Message);

            await RefreshDatabaseStatusAsync();

            return true;
        }

        #endregion

        #region Cleanup Backups

        private void CleanupOldBackups()
        {
            try
            {
                if (!_settings.KeepBackupHistory)
                    return;

                string folder =
                    _settings.BackupLocation;

                if (!Directory.Exists(folder))
                    return;

                // بيستخدم نفس تسمية ملفات clsBackupDAL: {database}_Backup_{timestamp}.bak
                _backupBusiness.CleanupOldBackups(folder, _settings.MaxBackupFiles);
            }
            catch
            {
                // Cleanup must not stop the application.
            }
        }

        #endregion

        #region TextBox Events

        private void sabraTextBox1_Load(
            object sender,
            EventArgs e)
        {
            // Reserved for future settings.
        }

        #endregion

        #region Open Backup Location 2

        private void btnOpenLocationInComputer1_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string path =
                    _settings?.GoogleDrivePath;

                if (string.IsNullOrWhiteSpace(path))
                {
                    path = FindGoogleDriveFolder();
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    MessageBox.Show(
                        "لم يتم العثور على مجلد Google Drive.",
                        "Google Drive",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                Directory.CreateDirectory(path);

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"\"{path}\"",
                        UseShellExecute = true
                    }
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر فتح مجلد Google Drive.\n\n" +
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region UI State

        private void SetControlsEnabled(
            bool enabled)
        {
            if (InvokeRequired)
            {
                BeginInvoke(
                    new Action(
                        () => SetControlsEnabled(enabled)
                    )
                );

                return;
            }


            if (btnOpenLocationInComputer != null)
                btnOpenLocationInComputer.Enabled = enabled;

            if (sabraButton1 != null)
                sabraButton1.Enabled = enabled;

            if (btnBackupToGoogleDrive != null)
                btnBackupToGoogleDrive.Enabled = enabled;

            if (btnRestore != null)
                btnRestore.Enabled = enabled;

            if (checkBoxActiveAutomaticBackup != null)
                checkBoxActiveAutomaticBackup.Enabled =
                    enabled;

            if (cmbxRepition != null)
                cmbxRepition.Enabled =
                    enabled &&
                    checkBoxActiveAutomaticBackup.Checked;

            if (TimePicker != null)
                TimePicker.Enabled =
                    enabled &&
                    checkBoxActiveAutomaticBackup.Checked;
        }

        #endregion

        #region Dispose


        #endregion

        #region Settings Model

        private class SettingsData
        {
            public string BackupLocation { get; set; }

            public bool AutomaticBackupEnabled { get; set; }

            public string BackupRepetition { get; set; }

            public TimeSpan BackupTime { get; set; }

            public DateTime? LastBackupDate { get; set; }

            public string LastBackupFile { get; set; }

            public DateTime? LastRestoreDate { get; set; }

            public string LastRestoreFile { get; set; }

            public bool GoogleDriveEnabled { get; set; }

            public string GoogleDrivePath { get; set; }

            public bool CreateBackupBeforeRestore { get; set; }

            public bool KeepBackupHistory { get; set; }

            public int MaxBackupFiles { get; set; }
        }

        #endregion
    }
}