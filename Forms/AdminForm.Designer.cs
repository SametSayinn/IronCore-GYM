using Guna.UI2.WinForms;

namespace GymManagementSystem.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        // MenuStrip
        private MenuStrip menuStrip; //Example of menuStrip
        private ToolStripMenuItem navigationMenuItem;
        private ToolStripMenuItem usersMenuItem;
        private ToolStripMenuItem membershipsMenuItem;
        private ToolStripMenuItem reportsMenuItem;
        private ToolStripMenuItem accountMenuItem;
        private ToolStripMenuItem logoutMenuItem;
        private ToolStripMenuItem exitMenuItem;

        // Top Summary Panel
        private Panel pnlSummary; //Example of panel 
        private Label lblHeaderTitle; //Example of label
        private Label lblCurrentSection;
        private Panel pnlMembersCard;
        private Label lblMembersCaption;
        private Label lblTotalMembers;
        private Panel pnlActiveCard;
        private Label lblActiveCaption;
        private Label lblActiveMemberships;
        private Panel pnlRevenueCard;
        private Label lblRevenueCaption;
        private Label lblTotalRevenue;

        // Main Content Host
        private Panel pnlContent;

        // Section 1: Users Management
        private Panel pnlUsersSection;
        private GroupBox grpUserDetails; //Example of groupbox
        private Label lblFullName;
        private TextBox txtFullName; //Example of textbox
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cmbRole; //Example of combobox
        private Label lblGender;
        private RadioButton rbMale; //Example of radiobutton
        private RadioButton rbFemale; 
        private CheckBox chkUserActive;
        private Guna2Button btnAddUser; //Example of button with Guna2 UI libary
        private Guna2Button btnUpdateUser;
        private Guna2Button btnDeleteUser;
        private Guna2Button btnClearUser;
        private GroupBox grpUsersList;
        private Label lblSearchUsers;
        private TextBox txtUserSearch;
        private Guna2Button btnSearchUsers;
        private Guna2Button btnResetSearch;
        private DataGridView dgvUsers; //Example of DataGridView to display data in a tabular format

        // Section 2: Memberships Management
        private Panel pnlMembershipsSection;
        private GroupBox grpMembershipDetails;
        private Label lblMembershipMember;
        private ComboBox cmbMembershipMember;
        private Label lblMembershipPlan;
        private ComboBox cmbMembershipPlan;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate; //Example of DateTimePicker to select start date
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblStatusHint;
        private Guna2Button btnAddMembership;
        private Guna2Button btnUpdateMembership;
        private Guna2Button btnDeleteMembership;
        private Guna2Button btnClearMembership;
        private GroupBox grpMembershipsList;
        private Label lblFilterStatus;
        private RadioButton rbFilterAll;
        private RadioButton rbFilterActive;
        private RadioButton rbFilterExpired;
        private DataGridView dgvMemberships;

        // Section 3: In-App Reports
        private Panel pnlReportsSection;
        private Label lblReportsTitle;
        private Guna2Button btnRefreshReport;
        private GroupBox grpPlanReport;
        private DataGridView dgvPlanReport;
        private GroupBox grpWorkoutReport;
        private DataGridView dgvWorkoutReport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            navigationMenuItem = new ToolStripMenuItem();
            usersMenuItem = new ToolStripMenuItem();
            membershipsMenuItem = new ToolStripMenuItem();
            reportsMenuItem = new ToolStripMenuItem();
            accountMenuItem = new ToolStripMenuItem();
            logoutMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();

            pnlSummary = new Panel();
            lblHeaderTitle = new Label();
            lblCurrentSection = new Label();
            pnlMembersCard = new Panel();
            lblMembersCaption = new Label();
            lblTotalMembers = new Label();
            pnlActiveCard = new Panel();
            lblActiveCaption = new Label();
            lblActiveMemberships = new Label();
            pnlRevenueCard = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();

            pnlContent = new Panel();

            // Users section controls
            pnlUsersSection = new Panel();
            grpUserDetails = new GroupBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblGender = new Label();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            chkUserActive = new CheckBox();
            btnAddUser = new Guna2Button();
            btnUpdateUser = new Guna2Button();
            btnDeleteUser = new Guna2Button();
            btnClearUser = new Guna2Button();
            grpUsersList = new GroupBox();
            lblSearchUsers = new Label();
            txtUserSearch = new TextBox();
            btnSearchUsers = new Guna2Button();
            btnResetSearch = new Guna2Button();
            dgvUsers = new DataGridView();

            // Memberships section controls
            pnlMembershipsSection = new Panel();
            grpMembershipDetails = new GroupBox();
            lblMembershipMember = new Label();
            cmbMembershipMember = new ComboBox();
            lblMembershipPlan = new Label();
            cmbMembershipPlan = new ComboBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            lblStatusHint = new Label();
            btnAddMembership = new Guna2Button();
            btnUpdateMembership = new Guna2Button();
            btnDeleteMembership = new Guna2Button();
            btnClearMembership = new Guna2Button();
            grpMembershipsList = new GroupBox();
            lblFilterStatus = new Label();
            rbFilterAll = new RadioButton();
            rbFilterActive = new RadioButton();
            rbFilterExpired = new RadioButton();
            dgvMemberships = new DataGridView();

            // Reports section controls
            pnlReportsSection = new Panel();
            lblReportsTitle = new Label();
            btnRefreshReport = new Guna2Button();
            grpPlanReport = new GroupBox();
            dgvPlanReport = new DataGridView();
            grpWorkoutReport = new GroupBox();
            dgvWorkoutReport = new DataGridView();

            menuStrip.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlMembersCard.SuspendLayout();
            pnlActiveCard.SuspendLayout();
            pnlRevenueCard.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlUsersSection.SuspendLayout();
            grpUserDetails.SuspendLayout();
            grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlMembershipsSection.SuspendLayout();
            grpMembershipDetails.SuspendLayout();
            grpMembershipsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberships).BeginInit();
            pnlReportsSection.SuspendLayout();
            grpPlanReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlanReport).BeginInit();
            grpWorkoutReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkoutReport).BeginInit();
            SuspendLayout();

            // ==================== MENU STRIP ====================
            menuStrip.BackColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            menuStrip.Items.AddRange(new ToolStripItem[] { navigationMenuItem, accountMenuItem, exitMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1120, 26);

            navigationMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usersMenuItem, membershipsMenuItem, reportsMenuItem });
            navigationMenuItem.Text = "Navigation";

            usersMenuItem.Text = "Users";
            usersMenuItem.Click += usersMenuItem_Click;

            membershipsMenuItem.Text = "Memberships";
            membershipsMenuItem.Click += membershipsMenuItem_Click;

            reportsMenuItem.Text = "Reports";
            reportsMenuItem.Click += reportsMenuItem_Click;

            accountMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutMenuItem });
            accountMenuItem.Text = "Account";

            logoutMenuItem.Text = "Logout";
            logoutMenuItem.Click += logoutMenuItem_Click;

            exitMenuItem.Text = "Exit";
            exitMenuItem.Click += exitMenuItem_Click;

            // ==================== TOP SUMMARY PANEL ====================
            pnlSummary.BackColor = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblHeaderTitle);
            pnlSummary.Controls.Add(lblCurrentSection);
            pnlSummary.Controls.Add(pnlMembersCard);
            pnlSummary.Controls.Add(pnlActiveCard);
            pnlSummary.Controls.Add(pnlRevenueCard);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(0, 26);
            pnlSummary.Size = new Size(1120, 100);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblHeaderTitle.Location = new Point(24, 20);
            lblHeaderTitle.Text = "Admin Dashboard";

            lblCurrentSection.AutoSize = true;
            lblCurrentSection.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblCurrentSection.ForeColor = Color.FromArgb(108, 117, 125);
            lblCurrentSection.Location = new Point(25, 52);
            lblCurrentSection.Text = "Users Management";

            // Metric Card 1: Total Members
            pnlMembersCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlMembersCard.BackColor = Color.FromArgb(248, 249, 250);
            pnlMembersCard.BorderStyle = BorderStyle.FixedSingle;
            pnlMembersCard.Controls.Add(lblMembersCaption);
            pnlMembersCard.Controls.Add(lblTotalMembers);
            pnlMembersCard.Location = new Point(526, 14);
            pnlMembersCard.Size = new Size(180, 70);

            lblMembersCaption.AutoSize = true;
            lblMembersCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblMembersCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblMembersCaption.Location = new Point(12, 10);
            lblMembersCaption.Text = "Total Members";

            lblTotalMembers.AutoSize = true;
            lblTotalMembers.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTotalMembers.ForeColor = Color.FromArgb(24, 24, 27);
            lblTotalMembers.Location = new Point(12, 29);
            lblTotalMembers.Text = "0";

            // Metric Card 2: Active Memberships
            pnlActiveCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlActiveCard.BackColor = Color.FromArgb(248, 249, 250);
            pnlActiveCard.BorderStyle = BorderStyle.FixedSingle;
            pnlActiveCard.Controls.Add(lblActiveCaption);
            pnlActiveCard.Controls.Add(lblActiveMemberships);
            pnlActiveCard.Location = new Point(720, 14);
            pnlActiveCard.Size = new Size(180, 70);

            lblActiveCaption.AutoSize = true;
            lblActiveCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblActiveCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblActiveCaption.Location = new Point(12, 10);
            lblActiveCaption.Text = "Active Memberships";

            lblActiveMemberships.AutoSize = true;
            lblActiveMemberships.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblActiveMemberships.ForeColor = Color.FromArgb(24, 24, 27);
            lblActiveMemberships.Location = new Point(12, 29);
            lblActiveMemberships.Text = "0";

            // Metric Card 3: Total Revenue
            pnlRevenueCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRevenueCard.BackColor = Color.FromArgb(248, 249, 250);
            pnlRevenueCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRevenueCard.Controls.Add(lblRevenueCaption);
            pnlRevenueCard.Controls.Add(lblTotalRevenue);
            pnlRevenueCard.Location = new Point(914, 14);
            pnlRevenueCard.Size = new Size(182, 70);

            lblRevenueCaption.AutoSize = true;
            lblRevenueCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblRevenueCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblRevenueCaption.Location = new Point(12, 10);
            lblRevenueCaption.Text = "Total Revenue";

            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.FromArgb(24, 24, 27);
            lblTotalRevenue.Location = new Point(12, 29);
            lblTotalRevenue.Text = "$0.00";

            // ==================== MAIN CONTENT HOST ====================
            pnlContent.BackColor = Color.FromArgb(248, 249, 250);
            pnlContent.Controls.Add(pnlReportsSection);
            pnlContent.Controls.Add(pnlMembershipsSection);
            pnlContent.Controls.Add(pnlUsersSection);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Padding = new Padding(24, 18, 24, 22);

            // ==================== SECTION 1: USERS ====================
            pnlUsersSection.BackColor = Color.FromArgb(248, 249, 250);
            pnlUsersSection.Controls.Add(grpUsersList);
            pnlUsersSection.Controls.Add(grpUserDetails);
            pnlUsersSection.Dock = DockStyle.Fill;
            pnlUsersSection.Size = new Size(1072, 554);

            // grpUserDetails
            grpUserDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpUserDetails.BackColor = Color.White;
            grpUserDetails.Controls.Add(lblFullName);
            grpUserDetails.Controls.Add(txtFullName);
            grpUserDetails.Controls.Add(lblUsername);
            grpUserDetails.Controls.Add(txtUsername);
            grpUserDetails.Controls.Add(lblPassword);
            grpUserDetails.Controls.Add(txtPassword);
            grpUserDetails.Controls.Add(lblRole);
            grpUserDetails.Controls.Add(cmbRole);
            grpUserDetails.Controls.Add(lblGender);
            grpUserDetails.Controls.Add(rbMale);
            grpUserDetails.Controls.Add(rbFemale);
            grpUserDetails.Controls.Add(chkUserActive);
            grpUserDetails.Controls.Add(btnAddUser);
            grpUserDetails.Controls.Add(btnUpdateUser);
            grpUserDetails.Controls.Add(btnDeleteUser);
            grpUserDetails.Controls.Add(btnClearUser);
            grpUserDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpUserDetails.ForeColor = Color.FromArgb(33, 37, 41);
            grpUserDetails.Location = new Point(0, 0);
            grpUserDetails.Size = new Size(332, 554);
            grpUserDetails.Text = "User Details";

            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.Location = new Point(18, 34);
            lblFullName.Text = "Full Name";

            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtFullName.Location = new Point(18, 56);
            txtFullName.Size = new Size(294, 24);
            txtFullName.TabIndex = 0;

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.Location = new Point(18, 92);
            lblUsername.Text = "Username";

            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtUsername.Location = new Point(18, 114);
            txtUsername.Size = new Size(294, 24);
            txtUsername.TabIndex = 1;

            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new Point(18, 150);
            lblPassword.Text = "Password";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtPassword.Location = new Point(18, 172);
            txtPassword.Size = new Size(294, 24);
            txtPassword.TabIndex = 2;

            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.Location = new Point(18, 208);
            lblRole.Text = "Role";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbRole.Items.AddRange(new object[] { "Admin", "Trainer", "Member" });
            cmbRole.Location = new Point(18, 230);
            cmbRole.Size = new Size(294, 24);
            cmbRole.TabIndex = 3;

            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGender.Location = new Point(18, 268);
            lblGender.Text = "Gender";

            rbMale.AutoSize = true;
            rbMale.Checked = true;
            rbMale.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rbMale.Location = new Point(18, 292);
            rbMale.TabIndex = 4;
            rbMale.Text = "Male";

            rbFemale.AutoSize = true;
            rbFemale.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rbFemale.Location = new Point(110, 292);
            rbFemale.TabIndex = 5;
            rbFemale.Text = "Female";

            chkUserActive.AutoSize = true;
            chkUserActive.Checked = true;
            chkUserActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkUserActive.Location = new Point(18, 330);
            chkUserActive.TabIndex = 6;
            chkUserActive.Text = "Active Account";

            btnAddUser.BorderRadius = 6;
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FillColor = Color.FromArgb(24, 24, 27);
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnAddUser.Location = new Point(18, 376);
            btnAddUser.Size = new Size(142, 38);
            btnAddUser.TabIndex = 7;
            btnAddUser.Text = "Add User";
            btnAddUser.Click += btnAddUser_Click;

            btnUpdateUser.BorderColor = Color.FromArgb(206, 212, 218);
            btnUpdateUser.BorderRadius = 6;
            btnUpdateUser.BorderThickness = 1;
            btnUpdateUser.Cursor = Cursors.Hand;
            btnUpdateUser.FillColor = Color.White;
            btnUpdateUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateUser.ForeColor = Color.FromArgb(33, 37, 41);
            btnUpdateUser.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnUpdateUser.Location = new Point(170, 376);
            btnUpdateUser.Size = new Size(142, 38);
            btnUpdateUser.TabIndex = 8;
            btnUpdateUser.Text = "Update";
            btnUpdateUser.Click += btnUpdateUser_Click;

            btnDeleteUser.BorderColor = Color.FromArgb(206, 212, 218);
            btnDeleteUser.BorderRadius = 6;
            btnDeleteUser.BorderThickness = 1;
            btnDeleteUser.Cursor = Cursors.Hand;
            btnDeleteUser.FillColor = Color.White;
            btnDeleteUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnDeleteUser.ForeColor = Color.FromArgb(33, 37, 41);
            btnDeleteUser.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnDeleteUser.Location = new Point(18, 424);
            btnDeleteUser.Size = new Size(142, 38);
            btnDeleteUser.TabIndex = 9;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.Click += btnDeleteUser_Click;

            btnClearUser.BorderColor = Color.FromArgb(206, 212, 218);
            btnClearUser.BorderRadius = 6;
            btnClearUser.BorderThickness = 1;
            btnClearUser.Cursor = Cursors.Hand;
            btnClearUser.FillColor = Color.White;
            btnClearUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnClearUser.ForeColor = Color.FromArgb(33, 37, 41);
            btnClearUser.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnClearUser.Location = new Point(170, 424);
            btnClearUser.Size = new Size(142, 38);
            btnClearUser.TabIndex = 10;
            btnClearUser.Text = "Clear";
            btnClearUser.Click += btnClearUser_Click;

            // grpUsersList
            grpUsersList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpUsersList.BackColor = Color.White;
            grpUsersList.Controls.Add(lblSearchUsers);
            grpUsersList.Controls.Add(txtUserSearch);
            grpUsersList.Controls.Add(btnSearchUsers);
            grpUsersList.Controls.Add(btnResetSearch);
            grpUsersList.Controls.Add(dgvUsers);
            grpUsersList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpUsersList.ForeColor = Color.FromArgb(33, 37, 41);
            grpUsersList.Location = new Point(348, 0);
            grpUsersList.Size = new Size(724, 554);
            grpUsersList.Text = "Users Directory";

            lblSearchUsers.AutoSize = true;
            lblSearchUsers.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSearchUsers.Location = new Point(16, 35);
            lblSearchUsers.Text = "Search:";

            txtUserSearch.BorderStyle = BorderStyle.FixedSingle;
            txtUserSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtUserSearch.Location = new Point(70, 32);
            txtUserSearch.PlaceholderText = "Filter by name, username, or role...";
            txtUserSearch.Size = new Size(276, 24);
            txtUserSearch.KeyDown += txtUserSearch_KeyDown;

            btnSearchUsers.BorderRadius = 6;
            btnSearchUsers.Cursor = Cursors.Hand;
            btnSearchUsers.FillColor = Color.FromArgb(24, 24, 27);
            btnSearchUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearchUsers.ForeColor = Color.White;
            btnSearchUsers.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnSearchUsers.Location = new Point(356, 29);
            btnSearchUsers.Size = new Size(92, 30);
            btnSearchUsers.Text = "Search";
            btnSearchUsers.Click += btnSearchUsers_Click;

            btnResetSearch.BorderColor = Color.FromArgb(206, 212, 218);
            btnResetSearch.BorderRadius = 6;
            btnResetSearch.BorderThickness = 1;
            btnResetSearch.Cursor = Cursors.Hand;
            btnResetSearch.FillColor = Color.White;
            btnResetSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btnResetSearch.ForeColor = Color.FromArgb(33, 37, 41);
            btnResetSearch.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnResetSearch.Location = new Point(456, 29);
            btnResetSearch.Size = new Size(92, 30);
            btnResetSearch.Text = "Show All";
            btnResetSearch.Click += btnResetSearch_Click;

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(233, 236, 239);
            dgvUsers.Location = new Point(16, 70);
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 32;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(692, 468);
            dgvUsers.CellClick += dgvUsers_CellClick;

            // ==================== SECTION 2: MEMBERSHIPS ====================
            pnlMembershipsSection.BackColor = Color.FromArgb(248, 249, 250);
            pnlMembershipsSection.Controls.Add(grpMembershipsList);
            pnlMembershipsSection.Controls.Add(grpMembershipDetails);
            pnlMembershipsSection.Dock = DockStyle.Fill;
            pnlMembershipsSection.Size = new Size(1072, 554);
            pnlMembershipsSection.Visible = false;

            // grpMembershipDetails
            grpMembershipDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpMembershipDetails.BackColor = Color.White;
            grpMembershipDetails.Controls.Add(lblMembershipMember);
            grpMembershipDetails.Controls.Add(cmbMembershipMember);
            grpMembershipDetails.Controls.Add(lblMembershipPlan);
            grpMembershipDetails.Controls.Add(cmbMembershipPlan);
            grpMembershipDetails.Controls.Add(lblStartDate);
            grpMembershipDetails.Controls.Add(dtpStartDate);
            grpMembershipDetails.Controls.Add(lblEndDate);
            grpMembershipDetails.Controls.Add(dtpEndDate);
            grpMembershipDetails.Controls.Add(lblStatusHint);
            grpMembershipDetails.Controls.Add(btnAddMembership);
            grpMembershipDetails.Controls.Add(btnUpdateMembership);
            grpMembershipDetails.Controls.Add(btnDeleteMembership);
            grpMembershipDetails.Controls.Add(btnClearMembership);
            grpMembershipDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpMembershipDetails.ForeColor = Color.FromArgb(33, 37, 41);
            grpMembershipDetails.Location = new Point(0, 0);
            grpMembershipDetails.Size = new Size(332, 554);
            grpMembershipDetails.Text = "Membership Details";

            lblMembershipMember.AutoSize = true;
            lblMembershipMember.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMembershipMember.Location = new Point(18, 36);
            lblMembershipMember.Text = "Member";

            cmbMembershipMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipMember.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbMembershipMember.Location = new Point(18, 58);
            cmbMembershipMember.Size = new Size(294, 24);
            cmbMembershipMember.TabIndex = 0;

            lblMembershipPlan.AutoSize = true;
            lblMembershipPlan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMembershipPlan.Location = new Point(18, 98);
            lblMembershipPlan.Text = "Membership Plan";

            cmbMembershipPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipPlan.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbMembershipPlan.Location = new Point(18, 120);
            cmbMembershipPlan.Size = new Size(294, 24);
            cmbMembershipPlan.TabIndex = 1;
            cmbMembershipPlan.SelectedIndexChanged += PlanOrStartDate_Changed;

            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStartDate.Location = new Point(18, 160);
            lblStartDate.Text = "Start Date";

            dtpStartDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(18, 182);
            dtpStartDate.Size = new Size(294, 24);
            dtpStartDate.TabIndex = 2;
            dtpStartDate.ValueChanged += PlanOrStartDate_Changed;

            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEndDate.Location = new Point(18, 222);
            lblEndDate.Text = "End Date";

            dtpEndDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(18, 244);
            dtpEndDate.Size = new Size(294, 24);
            dtpEndDate.TabIndex = 3;

            lblStatusHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStatusHint.ForeColor = Color.FromArgb(108, 117, 125);
            lblStatusHint.Location = new Point(18, 282);
            lblStatusHint.Size = new Size(294, 34);
            lblStatusHint.Text = "Status is automatically calculated as Active or Expired based on the End Date.";

            btnAddMembership.BorderRadius = 6;
            btnAddMembership.Cursor = Cursors.Hand;
            btnAddMembership.FillColor = Color.FromArgb(24, 24, 27);
            btnAddMembership.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddMembership.ForeColor = Color.White;
            btnAddMembership.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnAddMembership.Location = new Point(18, 332);
            btnAddMembership.Size = new Size(142, 38);
            btnAddMembership.TabIndex = 4;
            btnAddMembership.Text = "Assign Plan";
            btnAddMembership.Click += btnAddMembership_Click;

            btnUpdateMembership.BorderColor = Color.FromArgb(206, 212, 218);
            btnUpdateMembership.BorderRadius = 6;
            btnUpdateMembership.BorderThickness = 1;
            btnUpdateMembership.Cursor = Cursors.Hand;
            btnUpdateMembership.FillColor = Color.White;
            btnUpdateMembership.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateMembership.ForeColor = Color.FromArgb(33, 37, 41);
            btnUpdateMembership.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnUpdateMembership.Location = new Point(170, 332);
            btnUpdateMembership.Size = new Size(142, 38);
            btnUpdateMembership.TabIndex = 5;
            btnUpdateMembership.Text = "Update";
            btnUpdateMembership.Click += btnUpdateMembership_Click;

            btnDeleteMembership.BorderColor = Color.FromArgb(206, 212, 218);
            btnDeleteMembership.BorderRadius = 6;
            btnDeleteMembership.BorderThickness = 1;
            btnDeleteMembership.Cursor = Cursors.Hand;
            btnDeleteMembership.FillColor = Color.White;
            btnDeleteMembership.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnDeleteMembership.ForeColor = Color.FromArgb(33, 37, 41);
            btnDeleteMembership.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnDeleteMembership.Location = new Point(18, 380);
            btnDeleteMembership.Size = new Size(142, 38);
            btnDeleteMembership.TabIndex = 6;
            btnDeleteMembership.Text = "Delete";
            btnDeleteMembership.Click += btnDeleteMembership_Click;

            btnClearMembership.BorderColor = Color.FromArgb(206, 212, 218);
            btnClearMembership.BorderRadius = 6;
            btnClearMembership.BorderThickness = 1;
            btnClearMembership.Cursor = Cursors.Hand;
            btnClearMembership.FillColor = Color.White;
            btnClearMembership.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnClearMembership.ForeColor = Color.FromArgb(33, 37, 41);
            btnClearMembership.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnClearMembership.Location = new Point(170, 380);
            btnClearMembership.Size = new Size(142, 38);
            btnClearMembership.TabIndex = 7;
            btnClearMembership.Text = "Clear";
            btnClearMembership.Click += btnClearMembership_Click;

            // grpMembershipsList
            grpMembershipsList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpMembershipsList.BackColor = Color.White;
            grpMembershipsList.Controls.Add(lblFilterStatus);
            grpMembershipsList.Controls.Add(rbFilterAll);
            grpMembershipsList.Controls.Add(rbFilterActive);
            grpMembershipsList.Controls.Add(rbFilterExpired);
            grpMembershipsList.Controls.Add(dgvMemberships);
            grpMembershipsList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpMembershipsList.ForeColor = Color.FromArgb(33, 37, 41);
            grpMembershipsList.Location = new Point(348, 0);
            grpMembershipsList.Size = new Size(724, 554);
            grpMembershipsList.Text = "Memberships List";

            lblFilterStatus.AutoSize = true;
            lblFilterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblFilterStatus.Location = new Point(16, 34);
            lblFilterStatus.Text = "Filter by Status:";

            rbFilterAll.AutoSize = true;
            rbFilterAll.Checked = true;
            rbFilterAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rbFilterAll.Location = new Point(122, 32);
            rbFilterAll.Text = "All";
            rbFilterAll.CheckedChanged += MembershipFilter_CheckedChanged;

            rbFilterActive.AutoSize = true;
            rbFilterActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rbFilterActive.Location = new Point(180, 32);
            rbFilterActive.Text = "Active";
            rbFilterActive.CheckedChanged += MembershipFilter_CheckedChanged;

            rbFilterExpired.AutoSize = true;
            rbFilterExpired.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rbFilterExpired.Location = new Point(256, 32);
            rbFilterExpired.Text = "Expired";
            rbFilterExpired.CheckedChanged += MembershipFilter_CheckedChanged;

            dgvMemberships.AllowUserToAddRows = false;
            dgvMemberships.AllowUserToDeleteRows = false;
            dgvMemberships.AllowUserToResizeRows = false;
            dgvMemberships.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMemberships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMemberships.BackgroundColor = Color.White;
            dgvMemberships.BorderStyle = BorderStyle.FixedSingle;
            dgvMemberships.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMemberships.ColumnHeadersHeight = 36;
            dgvMemberships.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMemberships.EnableHeadersVisualStyles = false;
            dgvMemberships.GridColor = Color.FromArgb(233, 236, 239);
            dgvMemberships.Location = new Point(16, 70);
            dgvMemberships.MultiSelect = false;
            dgvMemberships.ReadOnly = true;
            dgvMemberships.RowHeadersVisible = false;
            dgvMemberships.RowTemplate.Height = 32;
            dgvMemberships.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMemberships.Size = new Size(692, 468);
            dgvMemberships.CellClick += dgvMemberships_CellClick;

            // ==================== SECTION 3: REPORTS ====================
            pnlReportsSection.BackColor = Color.FromArgb(248, 249, 250);
            pnlReportsSection.Controls.Add(lblReportsTitle);
            pnlReportsSection.Controls.Add(btnRefreshReport);
            pnlReportsSection.Controls.Add(grpPlanReport);
            pnlReportsSection.Controls.Add(grpWorkoutReport);
            pnlReportsSection.Dock = DockStyle.Fill;
            pnlReportsSection.Size = new Size(1072, 554);
            pnlReportsSection.Visible = false;

            lblReportsTitle.AutoSize = true;
            lblReportsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReportsTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblReportsTitle.Location = new Point(0, 8);
            lblReportsTitle.Text = "In-App Operational Reports";

            btnRefreshReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshReport.BorderRadius = 6;
            btnRefreshReport.Cursor = Cursors.Hand;
            btnRefreshReport.FillColor = Color.FromArgb(24, 24, 27);
            btnRefreshReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefreshReport.ForeColor = Color.White;
            btnRefreshReport.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnRefreshReport.Location = new Point(922, 0);
            btnRefreshReport.Size = new Size(150, 36);
            btnRefreshReport.Text = "Refresh Report";
            btnRefreshReport.Click += btnRefreshReport_Click;

            grpPlanReport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpPlanReport.BackColor = Color.White;
            grpPlanReport.Controls.Add(dgvPlanReport);
            grpPlanReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPlanReport.ForeColor = Color.FromArgb(33, 37, 41);
            grpPlanReport.Location = new Point(0, 48);
            grpPlanReport.Size = new Size(1072, 236);
            grpPlanReport.Text = "Membership Breakdown by Plan";

            dgvPlanReport.AllowUserToAddRows = false;
            dgvPlanReport.AllowUserToDeleteRows = false;
            dgvPlanReport.AllowUserToResizeRows = false;
            dgvPlanReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPlanReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlanReport.BackgroundColor = Color.White;
            dgvPlanReport.BorderStyle = BorderStyle.FixedSingle;
            dgvPlanReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPlanReport.ColumnHeadersHeight = 36;
            dgvPlanReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPlanReport.EnableHeadersVisualStyles = false;
            dgvPlanReport.GridColor = Color.FromArgb(233, 236, 239);
            dgvPlanReport.Location = new Point(16, 30);
            dgvPlanReport.MultiSelect = false;
            dgvPlanReport.ReadOnly = true;
            dgvPlanReport.RowHeadersVisible = false;
            dgvPlanReport.RowTemplate.Height = 32;
            dgvPlanReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlanReport.Size = new Size(1040, 190);

            grpWorkoutReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpWorkoutReport.BackColor = Color.White;
            grpWorkoutReport.Controls.Add(dgvWorkoutReport);
            grpWorkoutReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpWorkoutReport.ForeColor = Color.FromArgb(33, 37, 41);
            grpWorkoutReport.Location = new Point(0, 300);
            grpWorkoutReport.Size = new Size(1072, 254);
            grpWorkoutReport.Text = "Workout Completion Summary";

            dgvWorkoutReport.AllowUserToAddRows = false;
            dgvWorkoutReport.AllowUserToDeleteRows = false;
            dgvWorkoutReport.AllowUserToResizeRows = false;
            dgvWorkoutReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWorkoutReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkoutReport.BackgroundColor = Color.White;
            dgvWorkoutReport.BorderStyle = BorderStyle.FixedSingle;
            dgvWorkoutReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvWorkoutReport.ColumnHeadersHeight = 36;
            dgvWorkoutReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWorkoutReport.EnableHeadersVisualStyles = false;
            dgvWorkoutReport.GridColor = Color.FromArgb(233, 236, 239);
            dgvWorkoutReport.Location = new Point(16, 30);
            dgvWorkoutReport.MultiSelect = false;
            dgvWorkoutReport.ReadOnly = true;
            dgvWorkoutReport.RowHeadersVisible = false;
            dgvWorkoutReport.RowTemplate.Height = 32;
            dgvWorkoutReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkoutReport.Size = new Size(1040, 208);

            // ==================== ADMIN FORM ====================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1120, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlSummary);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(1020, 660);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IronCore Gym — Admin Dashboard";
            Load += AdminForm_Load;
            FormClosing += AdminForm_FormClosing;

            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            pnlMembersCard.ResumeLayout(false);
            pnlMembersCard.PerformLayout();
            pnlActiveCard.ResumeLayout(false);
            pnlActiveCard.PerformLayout();
            pnlRevenueCard.ResumeLayout(false);
            pnlRevenueCard.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlUsersSection.ResumeLayout(false);
            grpUserDetails.ResumeLayout(false);
            grpUserDetails.PerformLayout();
            grpUsersList.ResumeLayout(false);
            grpUsersList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlMembershipsSection.ResumeLayout(false);
            grpMembershipDetails.ResumeLayout(false);
            grpMembershipDetails.PerformLayout();
            grpMembershipsList.ResumeLayout(false);
            grpMembershipsList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberships).EndInit();
            pnlReportsSection.ResumeLayout(false);
            pnlReportsSection.PerformLayout();
            grpPlanReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlanReport).EndInit();
            grpWorkoutReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkoutReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
