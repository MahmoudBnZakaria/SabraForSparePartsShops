using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucUsers : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadUsers();
        }

        #region Fields

        private readonly List<UserModel> _users = new();
        private readonly clsUserBusiness _userBusiness = new();
        private readonly clsEmployeeBusiness _employeeBusiness = new();
        private readonly clsAuthBusiness _authBusiness = new();

        // Pool: نحتفظ بالكروت اللي اتعملت قبل كدا بدل ما نعمل
        // Destroy / Create في كل مرة (أغلى عملية في WinForms).
        private readonly Dictionary<int, ucUserCard> _cardPool = new();

        private TextBox txtSearchUsers;
        private ComboBox cmbUserStatus;
        private Button btnRefreshUsers;

        // بنأخر تنفيذ الفلترة شوية بعد آخر حرف يتكتب
        // عشان ما نعملش LoadUsers مع كل ضغطة زرار.
        private readonly System.Windows.Forms.Timer _searchDebounceTimer =
            new() { Interval = 250 };

        // بديل الـ Panel اللي كانت بتتعمل من الصفر كل مرة
        // مفيش يوزرز مطابقين للفلترة.
        private Panel _emptyStatePanel;
        private IconPictureBox _emptyStateIcon;
        private Label _emptyStateLabel;

        // Card Layout
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        private const int CardHeight = 235;
        private const int MinimumCardWidth = 300;

        // عرض ثابت لكل كارت: الشبكة بتلف لوحدها بدل ما الكروت تتمدد.
        private const int CardWidth = 320;

        // المسافة بين الكروت
        private const int CardHorizontalGap = 16;
        private const int CardVerticalGap = 16;

        // المسافة الداخلية للـ container
        private const int ContainerPadding = 16;

        // خطوط ثابتة (Static) بدل ما نعمل "new Font" في كل مرة.
        // إنشاء Font مكلف نسبيًا وبيسيب Handle، فتفضيل إعادة استخدامه.
        private static readonly Font FontCairo10 = new("Cairo", 10F);
        private static readonly Font FontCairo9Bold = new("Cairo", 9F, FontStyle.Bold);
        private static readonly Font FontCairo11Bold = new("Cairo", 11F, FontStyle.Bold);

        private bool _isLoadingUsers;

        #endregion

        #region Constructor

        public ucUsers()
        {
            InitializeComponent();

            InitializePage();

            // تحميل المستخدمين في حدث Load بعد ما الشاشة ترسم، مش في الـconstructor.
            Load += (_, _) => LoadScreenData();
        }

        private bool _dataLoaded;

        private async void LoadScreenData()
        {
            if (_dataLoaded)
                return;

            _dataLoaded = true;

            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    await Task.Yield();

                    LoadUsers();
                },
                "جارٍ تحميل المستخدمين...",
                "ucUsers.LoadScreenData",
                retry: () =>
                {
                    _dataLoaded = false;
                    LoadScreenData();
                });
        }

        #endregion

        #region Initialize

        private void InitializePage()
        {
            // كل الكنترولات بتتعمل الأول (بما فيها حقول البحث اللي بتتعمل في
            // الكود)، والهيكل بيتبني آخر حاجة عشان يلمها ويشيل القديم مرة واحدة.
            ConfigureCardsContainer();
            CreateSearchControls();
            ConfigureAddButton();
            ConfigureSearchDebounce();
            CreateEmptyStatePanelOnce();

            BuildBodyLayout();
        }

        private void ConfigureSearchDebounce()
        {
            _searchDebounceTimer.Tick += (s, e) =>
            {
                _searchDebounceTimer.Stop();
                LoadUsers();
            };
        }

        #endregion

        #region Cards Container


        /// <summary>
        /// حاوية الكروت كانت بإحداثيات ثابتة (١٣، ١٤٨) بارتفاع ٧٢٣؛ بقت صف في حاوية الشاشة.
        /// </summary>

        /// <summary>
        /// المستخدمين: هيدر ثابت + كروت المستخدمين في جسم بيسكرول.
        /// </summary>
        private void BuildBodyLayout()
        {
            if (_rootLayout != null)
                return;

            // الشاشة كانت بتعيد ترتيب حقول البحث بإحداثيات مع كل Resize —
            // دلوقتي هي جوه صف الفلاتر، فمش محتاجين الترتيب اليدوي ده.
            Resize -= ucUsers_Resize;

            Control header = clsScreenShell.HeaderFromScreen(this);

            FlowLayoutPanel body = sabraFlowLayoutPanelContainerOfCards;

            if (body != null)
            {
                body.Dock = DockStyle.Fill;
                body.Margin = new Padding(0);
                body.AutoScroll = true;
                body.WrapContents = true;
                body.FlowDirection = FlowDirection.RightToLeft;
            }

            Control cards = clsScreenShell.BuildCards(this);

            Control filters = clsScreenShell.BuildFilters(this, header, body, cards);

            clsScreenRows rows = clsScreenRows.Build(this)
                .AddRow(header, 0, clsScreenHeader.Height, clsScreenHeader.Height);

            if (cards != null)
                rows = rows.Cards(cards);

            if (filters != null)
                rows = rows.Filters(filters);

            _rootLayout = rows.Grid(body).Apply();

            // أي كنترول قديم لسه على الشاشة بيتشال من العرض.
            clsScreenShell.ParkAll(this, _rootLayout);
        }

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsScreenHeader.Height + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { clsFormShell.HeaderControl(this, sabraPanel1), sabraFlowLayoutPanelContainerOfCards };

            for (int i = 0; i < rows.Length; i++)
            {
                Control child = rows[i];

                if (child == null)
                    continue;

                Controls.Remove(child);

                child.Dock = DockStyle.Fill;
                child.Anchor = AnchorStyles.None;
                child.Margin = clsMetrics.Row;

                clsTableLayoutSafe.Place(_rootLayout, child, 0, i);
            }
        }

        private void ConfigureCardsContainer()
        {
            if (sabraFlowLayoutPanelContainerOfCards == null)
                return;

            sabraFlowLayoutPanelContainerOfCards.AutoScroll = true;

            sabraFlowLayoutPanelContainerOfCards.WrapContents = true;

            // RTL مناسب للواجهة العربية
            sabraFlowLayoutPanelContainerOfCards.FlowDirection =
                FlowDirection.RightToLeft;

            sabraFlowLayoutPanelContainerOfCards.Padding =
                new Padding(ContainerPadding);

            sabraFlowLayoutPanelContainerOfCards.Margin =
                new Padding(0);

            sabraFlowLayoutPanelContainerOfCards.BackColor =
                clsTheme.SurfaceAlt;

            sabraFlowLayoutPanelContainerOfCards.Resize -=
                sabraFlowLayoutPanelContainerOfCards_Resize;

            sabraFlowLayoutPanelContainerOfCards.Resize +=
                sabraFlowLayoutPanelContainerOfCards_Resize;
        }

        private void sabraFlowLayoutPanelContainerOfCards_Resize(
            object sender,
            EventArgs e)
        {
            ResizeUserCards();
            RepositionEmptyState();
        }

        private void ResizeUserCards()
        {
            if (sabraFlowLayoutPanelContainerOfCards == null)
                return;

            if (sabraFlowLayoutPanelContainerOfCards.IsDisposed)
                return;

            // بنحسب بس على الكروت الظاهرة فعليًا (المفلترة)
            var cards =
                sabraFlowLayoutPanelContainerOfCards.Controls
                    .OfType<ucUserCard>()
                    .Where(c => c.Visible)
                    .ToList();

            if (cards.Count == 0)
                return;

            // شبكة كروت حقيقية: عرض ثابت متساوي لكل كارت، والالتفاف بيحصل
            // لوحده لما المساحة ماتكفيش. الحساب القديم كان بيحسب عدد أعمدة
            // ويمدّد الكروت عليها، فكان بيطلع ٣ في صف والرابع لوحده وفراغ كبير.
            var newMargin = new Padding(
                CardHorizontalGap / 2,
                CardVerticalGap / 2,
                CardHorizontalGap / 2,
                CardVerticalGap / 2);

            sabraFlowLayoutPanelContainerOfCards.SuspendLayout();

            try
            {
                foreach (var card in cards)
                {
                    if (card.Width != CardWidth)
                        card.Width = CardWidth;

                    if (card.Height != CardHeight)
                        card.Height = CardHeight;

                    if (card.Margin != newMargin)
                        card.Margin = newMargin;
                }
            }
            finally
            {
                sabraFlowLayoutPanelContainerOfCards.ResumeLayout(
                    true
                );
            }
        }

        #endregion

        #region Search Controls

        private void CreateSearchControls()
        {
            txtSearchUsers = new TextBox
            {
                Name = "txtSearchUsers",
                Font = FontCairo10,
                RightToLeft = RightToLeft.Yes,
                PlaceholderText =
                    "بحث بالاسم أو اسم المستخدم أو الوظيفة...",
                Size = new Size(320, 38)
            };

            txtSearchUsers.TextChanged +=
                txtSearchUsers_TextChanged;

            cmbUserStatus = new ComboBox
            {
                Name = "cmbUserStatus",
                Font = FontCairo10,
                RightToLeft = RightToLeft.Yes,
                DropDownStyle =
                    ComboBoxStyle.DropDownList,
                FlatStyle =
                    FlatStyle.Flat,
                Size =
                    new Size(150, 38)
            };

            cmbUserStatus.Items.AddRange(
                new object[]
                {
                    "كل المستخدمين",
                    "نشط",
                    "غير نشط"
                }
            );

            cmbUserStatus.SelectedIndex = 0;

            cmbUserStatus.SelectedIndexChanged +=
                cmbUserStatus_SelectedIndexChanged;

            btnRefreshUsers = new Button
            {
                Name = "btnRefreshUsers",
                Text = "تحديث",
                Font = FontCairo9Bold,
                Size =
                    new Size(100, 38),
                FlatStyle =
                    FlatStyle.Flat,
                BackColor =
                    clsTheme.Primary,
                ForeColor =
                    clsTheme.Surface,
                Cursor =
                    Cursors.Hand
            };

            btnRefreshUsers.FlatAppearance.BorderSize = 0;

            btnRefreshUsers.Click +=
                btnRefreshUsers_Click;

            Controls.Add(txtSearchUsers);
            Controls.Add(cmbUserStatus);
            Controls.Add(btnRefreshUsers);

            Employee_PositionsearchControls();

            Resize -= ucUsers_Resize;
            Resize += ucUsers_Resize;
        }

        private void Employee_PositionsearchControls()
        {
            if (txtSearchUsers == null ||
                cmbUserStatus == null ||
                btnRefreshUsers == null)
                return;

            const int top = 20;
            const int left = 20;
            const int gap = 10;

            txtSearchUsers.Location =
                new Point(
                    left,
                    top
                );

            cmbUserStatus.Location =
                new Point(
                    txtSearchUsers.Right + gap,
                    top
                );

            btnRefreshUsers.Location =
                new Point(
                    cmbUserStatus.Right + gap,
                    top
                );
        }

        private void ucUsers_Resize(
            object sender,
            EventArgs e)
        {
            Employee_PositionsearchControls();

            /*
             * لا نستخدم BeginInvoke هنا.
             *
             * الـ FlowLayoutPanel نفسه لديه Resize Event
             * وسيقوم بتحديث الكروت.
             */
        }

        #endregion

        #region Add Button

        private void ConfigureAddButton()
        {
            if (sbtnAddNewUser == null)
                return;

            sbtnAddNewUser.Click -=
                sbtnAddNewUser_Click;

            sbtnAddNewUser.Click +=
                sbtnAddNewUser_Click;
        }

        #endregion

        #region Load Users

        private void LoadUsers()
        {
            if (sabraFlowLayoutPanelContainerOfCards == null)
                return;

            if (_isLoadingUsers)
                return;

            _isLoadingUsers = true;

            var usersResult = _userBusiness.GetAll();
            var employeesResult = _employeeBusiness.GetAll(activeOnly: false);
            if (!usersResult.Success || !employeesResult.Success)
            {
                _isLoadingUsers = false;
                MessageBox.Show(!usersResult.Success ? usersResult.Message : employeesResult.Message,
                    "تعذر تحميل المستخدمين", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // قاموس مرة واحدة بدل بحث خطي عن الموظف لكل مستخدم (O(users × employees)).
            var employeesById = (employeesResult.Data ?? new List<Employee>())
                .GroupBy(item => item.EmployeeID)
                .ToDictionary(group => group.Key, group => group.First());

            _users.Clear();
            _users.AddRange((usersResult.Data ?? new List<User>()).Select(user =>
            {
                employeesById.TryGetValue(user.EmployeeID, out var employee);
                return new UserModel
                {
                    Id = user.UserID,
                    EmployeeID = user.EmployeeID,
                    Name = user.EmployeeName,
                    Role = employee?.PositionName ?? string.Empty,
                    Username = user.Username,
                    Phone = employee?.PhoneNumber ?? string.Empty,
                    IsActive = user.IsActive,
                    IsFemale = false,
                    CreatedDate = user.CreatedAt,
                    Permissions = user.Permissions
                };
            }));

            sabraFlowLayoutPanelContainerOfCards.SuspendLayout();

            try
            {
                string searchText =
                    txtSearchUsers?.Text?.Trim() ?? "";

                string status =
                    cmbUserStatus?.SelectedItem?.ToString()
                    ?? "كل المستخدمين";

                IEnumerable<UserModel> filteredUsers =
                    _users;

                // Search
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filteredUsers =
                        filteredUsers.Where(user =>
                            Contains(
                                user.Name,
                                searchText
                            )
                            ||
                            Contains(
                                user.Username,
                                searchText
                            )
                            ||
                            Contains(
                                user.Role,
                                searchText
                            )
                            ||
                            Contains(
                                user.Phone,
                                searchText
                            )
                        );
                }

                // Status
                if (status == "نشط")
                {
                    filteredUsers =
                        filteredUsers.Where(
                            user => user.IsActive
                        );
                }
                else if (status == "غير نشط")
                {
                    filteredUsers =
                        filteredUsers.Where(
                            user => !user.IsActive
                        );
                }

                var usersList =
                    filteredUsers
                        .OrderByDescending(
                            user => user.IsActive
                        )
                        .ThenBy(
                            user => user.Name
                        )
                        .ToList();

                SyncCardsWithUsersList(usersList);

                UpdateUsersCount(
                    usersList.Count
                );

                SetEmptyStateVisible(
                    usersList.Count == 0
                );
            }
            finally
            {
                _isLoadingUsers = false;

                sabraFlowLayoutPanelContainerOfCards.ResumeLayout(
                    true
                );
            }

            /*
             * مهم:
             *
             * LoadUsers قد يتم استدعاؤها أثناء الـ constructor،
             * لذلك لا نحاول عمل Resize هنا.
             *
             * الـ Load Event سيعمل أول Resize بعد إنشاء الشاشة.
             *
             * وبعد ذلك Resize الخاص بالـ FlowLayoutPanel
             * سيعيد توزيع الكروت تلقائيًا.
             */
        }

        /// <summary>
        /// بدل ما نمسح كل الكروت ونعمل Instance جديد لكل يوزر
        /// في كل فلترة (وده أغلى حاجة بتأثر على الأداء في WinForms)،
        /// بنستخدم Pool: كل يوزر ليه كارت واحد بس بيتعمل مرة واحدة،
        /// وبعد كدا بس بنظبط ترتيبه وظهوره/إخفاءه.
        /// </summary>
        private void SyncCardsWithUsersList(List<UserModel> usersList)
        {
            var visibleIds = new HashSet<int>(usersList.Select(u => u.Id));

            // إخفاء أي كارت مش موجود في النتيجة الحالية
            foreach (var kvp in _cardPool)
            {
                if (!visibleIds.Contains(kvp.Key))
                {
                    kvp.Value.Visible = false;
                }
            }

            // إظهار/إنشاء الكروت بالترتيب الصحيح
            for (int i = 0; i < usersList.Count; i++)
            {
                var user = usersList[i];

                var card = GetOrCreateCard(user);

                UpdateCardFromUser(card, user);

                card.Visible = true;

                // بيحافظ على ترتيب العرض المطلوب جوه الـ FlowLayoutPanel
                sabraFlowLayoutPanelContainerOfCards.Controls.SetChildIndex(
                    card,
                    i
                );
            }
        }

        private ucUserCard GetOrCreateCard(UserModel user)
        {
            if (_cardPool.TryGetValue(user.Id, out var existingCard))
                return existingCard;

            var card =
                new ucUserCard
                {
                    Width = MinimumCardWidth,
                    Height = CardHeight,

                    Margin =
                        new Padding(
                            CardHorizontalGap / 2,
                            CardVerticalGap / 2,
                            CardHorizontalGap / 2,
                            CardVerticalGap / 2
                        )
                };

            card.EditClicked += UserCard_EditClicked;
            card.ChangePasswordClicked += UserCard_ChangePasswordClicked;
            card.CardClicked += UserCard_CardClicked;

            _cardPool[user.Id] = card;

            sabraFlowLayoutPanelContainerOfCards.Controls.Add(card);

            return card;
        }

        private static void UpdateCardFromUser(ucUserCard card, UserModel user)
        {
            // بنحدث بس القيم اللي اتغيرت فعلًا، عشان نتجنب
            // إعادة رسم/Invalidate مش لازمة على كل Property.
            if (card.UserName != user.Name) card.UserName = user.Name;
            if (card.UserRole != user.Role) card.UserRole = user.Role;
            if (card.Username != user.Username) card.Username = user.Username;
            if (card.Phone != user.Phone) card.Phone = user.Phone;
            if (card.IsActive != user.IsActive) card.IsActive = user.IsActive;
            if (card.IsFemale != user.IsFemale) card.IsFemale = user.IsFemale;

            card.Tag = user;
        }

        private bool Contains(
            string source,
            string search)
        {
            if (string.IsNullOrWhiteSpace(source))
                return false;

            return source.Contains(
                search,
                StringComparison.OrdinalIgnoreCase
            );
        }

        #endregion

        #region Empty State

        private void CreateEmptyStatePanelOnce()
        {
            _emptyStatePanel = new Panel
            {
                Height = 180,
                BackColor = clsTheme.Surface,
                Margin = new Padding(8),
                Visible = false
            };

            _emptyStateIcon = new IconPictureBox
            {
                IconChar = IconChar.UserSlash,
                IconFont = IconFont.Auto,
                IconColor = clsTheme.TextMutedLight,
                BackColor = Color.Transparent,
                Size = new Size(55, 55),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(0, 25)
            };

            _emptyStateLabel = new Label
            {
                Text = "لا يوجد مستخدمون مطابقون للبحث",
                Font = FontCairo11Bold,
                ForeColor = clsTheme.TextMuted,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes,
                Height = 50,
                Location = new Point(0, 95)
            };

            _emptyStatePanel.Controls.Add(_emptyStateIcon);
            _emptyStatePanel.Controls.Add(_emptyStateLabel);

            sabraFlowLayoutPanelContainerOfCards.Controls.Add(_emptyStatePanel);

            RepositionEmptyState();
        }

        private void RepositionEmptyState()
        {
            if (_emptyStatePanel == null)
                return;

            int width =
                Math.Max(
                    400,
                    sabraFlowLayoutPanelContainerOfCards.ClientSize.Width
                    - sabraFlowLayoutPanelContainerOfCards.Padding.Left
                    - sabraFlowLayoutPanelContainerOfCards.Padding.Right
                );

            _emptyStatePanel.Width = width;
            _emptyStateIcon.Location =
                new Point((width - _emptyStateIcon.Width) / 2, 25);
            _emptyStateLabel.Width = width;
        }

        private void SetEmptyStateVisible(bool visible)
        {
            if (_emptyStatePanel == null)
                return;

            if (visible)
                RepositionEmptyState();

            _emptyStatePanel.Visible = visible;
        }

        #endregion

        #region Counter

        private void UpdateUsersCount(
            int count)
        {
            if (lblNumberOfUsers == null)
                return;

            lblNumberOfUsers.Text =
                $"عدد المستخدمين: {count:N0}";
        }

        private void lblNumberOfUsers_Click(
            object sender,
            EventArgs e)
        {
            SabraToast.Success(this, $"إجمالي المستخدمين: {_users.Count:N0}");
        }

        #endregion

        #region Search

        private void txtSearchUsers_TextChanged(
            object sender,
            EventArgs e)
        {
            // بدل ما نعمل LoadUsers على طول مع كل حرف،
            // بنستنى شوية (Debounce) عشان الأداء يبقى أفضل
            // خصوصًا لو عدد المستخدمين كبير.
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        private void cmbUserStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadUsers();
        }

        #endregion

        #region Refresh

        private void btnRefreshUsers_Click(
            object sender,
            EventArgs e)
        {
            _searchDebounceTimer.Stop();

            txtSearchUsers.Clear();

            cmbUserStatus.SelectedIndex = 0;

            LoadUsers();
        }

        #endregion

        #region Add User

        private void sbtnAddNewUser_Click(
            object sender,
            EventArgs e)
        {
            var employeesResult = _employeeBusiness.GetAll(activeOnly: true);
            if (!employeesResult.Success)
            {
                MessageBox.Show(employeesResult.Message, "تعذر تحميل الموظفين",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existingEmployeeIDs = new HashSet<int>(_users.Select(user => user.EmployeeID));
            var availableEmployees = (employeesResult.Data ?? new List<Employee>())
                .Where(employee => !existingEmployeeIDs.Contains(employee.EmployeeID))
                .ToList();
            if (availableEmployees.Count == 0)
            {
                SabraToast.Success(this, "لا يوجد موظفون نشطون بدون حساب مستخدم.");
                return;
            }

            using var form = new Form
            {
                Text = "إنشاء حساب مستخدم",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 480,
                Height = 500,
                RightToLeft = RightToLeft.Yes
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 6 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            var employee = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = availableEmployees, DisplayMember = "FullName", ValueMember = "EmployeeID", Dock = DockStyle.Fill };
            // SabraTextBox بدل TextBox العادي: نفس حدود وألوان وخط باقي الحقول.
            var username = new SabraTextBox { Dock = DockStyle.Fill };
            var password = new SabraTextBox { Dock = DockStyle.Fill, PasswordChar = true };
            var confirmPassword = new SabraTextBox { Dock = DockStyle.Fill, PasswordChar = true };
            var permissions = CreatePermissionsPanel(0);
            var save = new Button { Text = "إنشاء", Width = 90 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الموظف", AutoSize = true }, 0, 0);
            clsTableLayoutSafe.Place(layout, employee, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "اسم المستخدم", AutoSize = true }, 0, 1);
            clsTableLayoutSafe.Place(layout, username, 1, 1);
            clsTableLayoutSafe.Place(layout, new Label { Text = "كلمة المرور", AutoSize = true }, 0, 2);
            clsTableLayoutSafe.Place(layout, password, 1, 2);
            clsTableLayoutSafe.Place(layout, new Label { Text = "تأكيد كلمة المرور", AutoSize = true }, 0, 3);
            clsTableLayoutSafe.Place(layout, confirmPassword, 1, 3);
            clsTableLayoutSafe.Place(layout, new Label { Text = "الصلاحيات", AutoSize = true }, 0, 4);
            clsTableLayoutSafe.Place(layout, permissions, 1, 4);
            clsTableLayoutSafe.Place(layout, buttons, 0, 5);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancel;

            save.Click += (_, _) =>
            {
                if (!int.TryParse(employee.SelectedValue?.ToString(), out int employeeID)) return;
                var result = _userBusiness.CreateUser(employeeID, username.Text, password.Text,
                    confirmPassword.Text, ReadPermissions(permissions));
                SabraToast.Success(this, result.Message);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadUsers();
        }

        private static FlowLayoutPanel CreatePermissionsPanel(int current)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            int granted = clsScreenPermissions.Normalize(current);

            foreach (ScreenPermission permission in Enum.GetValues<ScreenPermission>()
                .Where(permission => permission != ScreenPermission.None &&
                    (((int)permission & ((int)permission - 1)) == 0)))
            {
                panel.Controls.Add(new CheckBox
                {
                    Text = ScreenPermissionMap.Label(permission),
                    Tag = permission,
                    Checked = (granted & (int)permission) == (int)permission,
                    AutoSize = true
                });
            }

            return panel;
        }

        /// <summary>اسم الصلاحية بالعربي اللي صاحب المحل يفهمه، بدل اسم الـenum الإنجليزي.</summary>
        private static string PermissionLabel(Permission permission) => permission switch
        {
            Permission.Sales => "المبيعات (فواتير، عملاء، مرتجعات)",
            Permission.Inventory => "المخزون (أصناف، أسعار، تسويات)",
            Permission.Purchases => "المشتريات (أوامر شراء، موردين، استلام)",
            Permission.Treasury => "الخزنة (حركات، مصروفات)",
            Permission.Payroll => "المرتبات والسلف",
            Permission.Reports => "التقارير والأرباح",
            Permission.UsersAdmin => "إدارة المستخدمين والإعدادات والنسخ الاحتياطي",
            Permission.VoidAndReverse => "إلغاء وعكس الحركات المالية",
            _ => permission.ToString()
        };

        private static int ReadPermissions(FlowLayoutPanel panel)
        {
            int permissions = 0;

            foreach (CheckBox checkBox in panel.Controls.OfType<CheckBox>().Where(item => item.Checked))
                permissions |= (int)(ScreenPermission)checkBox.Tag;

            // علامة إن القيمة بالشكل الجديد (بتمنع اللبس مع القيم القديمة).
            return permissions | clsScreenPermissions.GranularMarker;
        }

        private bool ShowPermissionsDialog(int current, out int permissions)
        {
            permissions = current;
            int selectedPermissions = current;
            using var form = new Form
            {
                Text = "تعديل الصلاحيات",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 430,
                Height = 520,
                RightToLeft = RightToLeft.Yes
            };
            var panel = CreatePermissionsPanel(current);

            // القيمة المخزنة ممكن تكون فيها بتات من نظام قديم غريب (زي 2111 أو int.MaxValue).
            // بنقولها للمستخدم صريح ونقترح إعادة الضبط على الصلاحيات المختارة.
            if (clsScreenPermissions.HasUnknownBits(current))
            {
                panel.Controls.Add(new Label
                {
                    Text = $"الصلاحيات المخزنة ({current}) فيها قيم قديمة غير معروفة. " +
                           "اللي معروض تحت هو الصلاحيات المعروفة بس — احفظ لإعادة ضبطها على المختار.",
                    AutoSize = false,
                    Width = 380,
                    Height = 60,
                    ForeColor = clsTheme.DangerDark,
                    Font = clsTheme.Font(9F, FontStyle.Bold)
                });
            }

            var save = new Button { Text = "حفظ", Width = 90 };
            var cancel = new Button { Text = "إلغاء", Width = 90, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 45 };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            form.Controls.Add(panel);
            form.Controls.Add(buttons);
            form.CancelButton = cancel;
            save.Click += (_, _) =>
            {
                selectedPermissions = ReadPermissions(panel);
                form.DialogResult = DialogResult.OK;
                form.Close();
            };
            if (form.ShowDialog(this) != DialogResult.OK)
                return false;

            permissions = selectedPermissions;
            return true;
        }

        #endregion

        #region Edit User

        private void UserCard_EditClicked(
            object sender,
            EventArgs e)
        {
            if (sender is not ucUserCard card)
                return;

            if (card.Tag is not UserModel user)
                return;

            if (!ShowPermissionsDialog(user.Permissions, out int permissions))
                return;

            var result = _userBusiness.UpdatePermissions(user.Id, permissions);
            SabraToast.Success(this, result.Message);
            if (result.Success) LoadUsers();
        }

        #endregion

        #region Change Password

        private void UserCard_ChangePasswordClicked(
            object sender,
            EventArgs e)
        {
            if (sender is not ucUserCard card)
                return;

            if (card.Tag is not UserModel user)
                return;

            using var form = new Form
            {
                Text = $"إعادة تعيين كلمة مرور {user.Name}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 380,
                Height = 200,
                RightToLeft = RightToLeft.Yes
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            var password = new SabraTextBox { PasswordChar = true, Dock = DockStyle.Fill };
            var confirm = new SabraTextBox { PasswordChar = true, Dock = DockStyle.Fill };
            var save = new Button { Text = "حفظ", Width = 80 };
            var cancel = new Button { Text = "إلغاء", Width = 80, DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            clsTableLayoutSafe.Place(layout, new Label { Text = "كلمة المرور", AutoSize = true }, 0, 0);
            clsTableLayoutSafe.Place(layout, password, 1, 0);
            clsTableLayoutSafe.Place(layout, new Label { Text = "تأكيدها", AutoSize = true }, 0, 1);
            clsTableLayoutSafe.Place(layout, confirm, 1, 1);
            clsTableLayoutSafe.Place(layout, buttons, 0, 2);
            layout.SetColumnSpan(buttons, 2);
            form.Controls.Add(layout);
            form.CancelButton = cancel;
            save.Click += (_, _) =>
            {
                var result = _authBusiness.ResetPassword(user.Id, password.Text, confirm.Text);
                SabraToast.Success(this, result.Message);
                if (result.Success) { form.DialogResult = DialogResult.OK; form.Close(); }
            };
            form.ShowDialog(this);
        }

        #endregion

        #region Card Click

        private void UserCard_CardClicked(
            object sender,
            EventArgs e)
        {
            if (sender is not ucUserCard card)
                return;

            if (card.Tag is not UserModel user)
                return;

            MessageBox.Show($"الاسم: {user.Name}\nالوظيفة: {user.Role}\nاسم المستخدم: {user.Username}\n" +
                $"الهاتف: {user.Phone}\nالحالة: {(user.IsActive ? "نشط" : "غير نشط")}\n" +
                $"تاريخ الإنشاء: {user.CreatedDate:yyyy-MM-dd}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Export

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            DataTable table =
                new DataTable();

            table.Columns.Add("الاسم");
            table.Columns.Add("الوظيفة");
            table.Columns.Add("اسم المستخدم");
            table.Columns.Add("رقم الهاتف");
            table.Columns.Add("الحالة");
            table.Columns.Add("تاريخ إنشاء الحساب");

            foreach (var user in _users)
            {
                table.Rows.Add(
                    user.Name,
                    user.Role,
                    user.Username,
                    user.Phone,
                    user.IsActive
                        ? "نشط"
                        : "غير نشط",
                    user.CreatedDate.ToString(
                        "dd/MM/yyyy"
                    )
                );
            }

            ExportUsersToExcel(table);
        }

        private void ExportUsersToExcel(
            DataTable table)
        {
            try
            {
                string tempFile =
                    System.IO.Path.Combine(
                        System.IO.Path.GetTempPath(),
                        $"Users_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    );

                using (
                    var workbook =
                        new ClosedXML.Excel.XLWorkbook()
                )
                {
                    var worksheet =
                        workbook.Worksheets.Add(
                            "Users"
                        );

                    worksheet.Cell(1, 1)
                        .InsertTable(table);

                    worksheet.Columns()
                        .AdjustToContents();

                    workbook.SaveAs(tempFile);
                }

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = tempFile,
                        UseShellExecute = true
                    }
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء تصدير المستخدمين:\n\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Public Helpers

        public void RefreshUsers()
        {
            LoadUsers();
        }

        public void AddUser(
            UserModel user)
        {
            if (user == null)
                return;

            _users.Add(user);

            LoadUsers();
        }

        public void RemoveUser(
            int userId)
        {
            var user =
                _users.FirstOrDefault(
                    x => x.Id == userId
                );

            if (user == null)
                return;

            _users.Remove(user);

            // لازم نشيل الكارت بتاعه من الـ Pool كمان
            // وإلا هيفضل شبح موجود في الـ Controls Collection.
            if (_cardPool.TryGetValue(userId, out var card))
            {
                sabraFlowLayoutPanelContainerOfCards.Controls.Remove(card);
                card.EditClicked -= UserCard_EditClicked;
                card.ChangePasswordClicked -= UserCard_ChangePasswordClicked;
                card.CardClicked -= UserCard_CardClicked;
                card.Dispose();

                _cardPool.Remove(userId);
            }

            LoadUsers();
        }

        #endregion

        #region User Model

        public class UserModel
        {
            public int Id { get; set; }
            public int EmployeeID { get; set; }

            public string Name { get; set; } = "";

            public string Role { get; set; } = "";

            public string Username { get; set; } = "";

            public string Phone { get; set; } = "";

            public bool IsActive { get; set; }

            public bool IsFemale { get; set; }

            public DateTime CreatedDate { get; set; }
            public int Permissions { get; set; }
        }

        #endregion

        #region Load Event

        private void ucUsers_Load(
            object sender,
            EventArgs e)
        {
            /*
             * أول مرة فقط:
             * الشاشة أصبحت موجودة فعليًا،
             * وبالتالي الـ FlowLayoutPanel لديه
             * الحجم الحقيقي.
             */

            ResizeUserCards();
            RepositionEmptyState();
        }

        #endregion

        #region Existing Events

        private void sabraFlowLayoutPanelContainerOfCards_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        #endregion

        #region Dispose

        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        _searchDebounceTimer.Tick -= null;
        //        _searchDebounceTimer.Dispose();
        //    }

        //    base.Dispose(disposing);
        //}

        #endregion
    }
}