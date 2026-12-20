using GymManagementSystem.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
                                           // Admin dashboard managing users, memberships, summary KPIs, and operational reports.
    public partial class AdminForm : Form // Inheritance we dont have to write all the code for a form from scratch, we can inherit from the From class and extend it with our own function/method.                                                     
    {
        private readonly LoginForm _loginForm; //"Encapsulation provides protection against external interference, and by using private"
        private bool _isLoggingOut;
        // Suppresses DateTimePicker change events while binding or loading an existing row.
        private bool _suppressDateAutoUpdate;

        private int _selectedUserId;
        private int _selectedMembershipId;

        public AdminForm(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;

            StyleGrid(dgvUsers);
            StyleGrid(dgvMemberships);
            StyleGrid(dgvPlanReport);
            StyleGrid(dgvWorkoutReport);
        }

        // Shared visual styling helper to avoid repeating DataGridView formatting across tables.
        private static void StyleGrid(DataGridView grid)
        {
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 37, 41);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(233, 236, 239);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 24, 27);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Defensive guard: close if the form is ever reached without an authenticated session.
            if (CurrentSession.CurrentUser == null)
            {
                Close();
                return;
            }

            lblHeaderTitle.Text = $"Admin Dashboard — {CurrentSession.CurrentUser.FullName}";
            cmbRole.SelectedIndex = 2; // Default to Member

            RefreshSummaryMetrics();
            LoadUsers();
            LoadMembershipDropdowns();
            LoadMemberships();
            LoadReports();
            ShowSection("Users");
        }

        // ==================== NAVIGATION & SUMMARY ====================

        private void ShowSection(string sectionName)
        {
            pnlUsersSection.Visible = sectionName == "Users";
            pnlMembershipsSection.Visible = sectionName == "Memberships";
            pnlReportsSection.Visible = sectionName == "Reports";

            lblCurrentSection.Text = sectionName switch
            {
                "Users" => "Users Management",
                "Memberships" => "Memberships Management",
                "Reports" => "Reports & Summary",
                _ => sectionName
            };
        }

        private void usersMenuItem_Click(object sender, EventArgs e)
        {
            ShowSection("Users");
            LoadUsers(txtUserSearch.Text);
        }

        private void membershipsMenuItem_Click(object sender, EventArgs e)
        {
            ShowSection("Memberships");
            LoadMembershipDropdowns();
            LoadMemberships();
        }

        private void reportsMenuItem_Click(object sender, EventArgs e)
        {
            ShowSection("Reports");
            LoadReports();
            RefreshSummaryMetrics();
        }

        private void RefreshSummaryMetrics()
        {
            try
            {
                var stats = DatabaseHelper.GetAdminDashboardStats();
                lblTotalMembers.Text = stats.TotalMembers.ToString();
                lblActiveMemberships.Text = stats.ActiveMemberships.ToString();
                lblTotalRevenue.Text = $"${stats.TotalRevenue:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load summary metrics:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== USERS MANAGEMENT (CRUD) ====================

        private void LoadUsers(string searchText = "")
        {
            try
            {
                List<User> users = DatabaseHelper.GetUsers(searchText);
                var displayList = users.Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Username,
                    u.Password,
                    u.Role,
                    u.Gender,
                    Status = u.IsActive ? "Active" : "Inactive",
                    u.IsActive
                }).ToList();

                dgvUsers.DataSource = displayList;

                if (dgvUsers.Columns["Id"] != null) dgvUsers.Columns["Id"].Visible = false;
                if (dgvUsers.Columns["Password"] != null) dgvUsers.Columns["Password"].Visible = false;
                if (dgvUsers.Columns["IsActive"] != null) dgvUsers.Columns["IsActive"].Visible = false;

                if (dgvUsers.Columns["FullName"] != null) dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"].HeaderText = "Username";
                if (dgvUsers.Columns["Role"] != null) dgvUsers.Columns["Role"].HeaderText = "Role";
                if (dgvUsers.Columns["Gender"] != null) dgvUsers.Columns["Gender"].HeaderText = "Gender";
                if (dgvUsers.Columns["Status"] != null) dgvUsers.Columns["Status"].HeaderText = "Status";

                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load users:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Validates required inputs and username uniqueness (excluding the current user on update).
        private bool ValidateUserInputs(int excludeUserId)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (DatabaseHelper.UsernameExists(txtUsername.Text.Trim(), excludeUserId))
            {
                MessageBox.Show("This username is already taken. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            return true;
        }

        private void ClearUserInputs()
        {
            _selectedUserId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 2;
            rbMale.Checked = true;
            chkUserActive.Checked = true;
            dgvUsers.ClearSelection();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header clicks or empty rows to prevent null/index exceptions.
            if (e.RowIndex < 0 || dgvUsers.Rows[e.RowIndex].Cells["Id"].Value == null)
            {
                return;
            }

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            txtPassword.Text = row.Cells["Password"].Value?.ToString() ?? string.Empty;
            cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString();

            string gender = row.Cells["Gender"].Value?.ToString() ?? "Male";
            rbMale.Checked = gender == "Male";
            rbFemale.Checked = gender == "Female";

            chkUserActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateUserInputs(0)) return;

                var user = new User
                {
                    FullName = txtFullName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text,
                    Role = cmbRole.SelectedItem.ToString(),
                    Gender = rbMale.Checked ? "Male" : "Female",
                    IsActive = chkUserActive.Checked
                };

                DatabaseHelper.AddUser(user);
                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(txtUserSearch.Text);
                RefreshSummaryMetrics();
                ClearUserInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add user:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!ValidateUserInputs(_selectedUserId)) return;

                var user = new User
                {
                    Id = _selectedUserId,
                    FullName = txtFullName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text,
                    Role = cmbRole.SelectedItem.ToString(),
                    Gender = rbMale.Checked ? "Male" : "Female",
                    IsActive = chkUserActive.Checked
                };

                DatabaseHelper.UpdateUser(user);
                MessageBox.Show("User updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(txtUserSearch.Text);
                RefreshSummaryMetrics();
                ClearUserInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update user:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent deleting the active admin account and breaking the current session.
            if (_selectedUserId == CurrentSession.CurrentUser.Id)
            {
                MessageBox.Show("You cannot delete your own currently logged-in account.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this user? Related memberships and workouts will also be removed.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.DeleteUser(_selectedUserId);
                MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(txtUserSearch.Text);
                RefreshSummaryMetrics();
                ClearUserInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete user:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            ClearUserInputs();
        }

        private void btnSearchUsers_Click(object sender, EventArgs e)
        {
            LoadUsers(txtUserSearch.Text);
        }

        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtUserSearch.Clear();
            LoadUsers();
        }

        private void txtUserSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadUsers(txtUserSearch.Text);
            }
        }

        // ==================== MEMBERSHIPS MANAGEMENT (CRUD) ====================

        private void LoadMembershipDropdowns()
        {
            try
            {
                _suppressDateAutoUpdate = true;

                List<User> members = DatabaseHelper.GetMembers();
                cmbMembershipMember.DataSource = members;
                cmbMembershipMember.DisplayMember = "FullName";
                cmbMembershipMember.ValueMember = "Id";

                List<MembershipPlan> plans = DatabaseHelper.GetMembershipPlans();
                cmbMembershipPlan.DataSource = plans;
                cmbMembershipPlan.DisplayMember = "DisplayText";
                cmbMembershipPlan.ValueMember = "Id";

                _suppressDateAutoUpdate = false;
                UpdateSuggestedEndDate();
            }
            catch (Exception ex)
            {
                _suppressDateAutoUpdate = false;
                MessageBox.Show($"Failed to load membership options:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PlanOrStartDate_Changed(object sender, EventArgs e)
        {
            if (_suppressDateAutoUpdate) return;
            UpdateSuggestedEndDate();
        }

        private void UpdateSuggestedEndDate()
        {
            if (cmbMembershipPlan.SelectedItem is MembershipPlan selectedPlan)
            {
                dtpEndDate.Value = dtpStartDate.Value.Date.AddDays(selectedPlan.DurationDays);
            }
        }

        private string GetSelectedStatusFilter()
        {
            if (rbFilterActive.Checked) return "Active";
            if (rbFilterExpired.Checked) return "Expired";
            return "All";
        }

        private void LoadMemberships()
        {
            try
            {
                List<Membership> memberships = DatabaseHelper.GetMemberships(GetSelectedStatusFilter());
                var displayList = memberships.Select(m => new
                {
                    m.Id,
                    m.MemberId,
                    m.PlanId,
                    Member = m.MemberName,
                    Plan = m.PlanName,
                    Price = $"${m.PlanPrice:N2}",
                    StartDate = m.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = m.EndDate.ToString("yyyy-MM-dd"),
                    m.Status
                }).ToList();

                dgvMemberships.DataSource = displayList;

                if (dgvMemberships.Columns["Id"] != null) dgvMemberships.Columns["Id"].Visible = false;
                if (dgvMemberships.Columns["MemberId"] != null) dgvMemberships.Columns["MemberId"].Visible = false;
                if (dgvMemberships.Columns["PlanId"] != null) dgvMemberships.Columns["PlanId"].Visible = false;

                if (dgvMemberships.Columns["StartDate"] != null) dgvMemberships.Columns["StartDate"].HeaderText = "Start Date";
                if (dgvMemberships.Columns["EndDate"] != null) dgvMemberships.Columns["EndDate"].HeaderText = "End Date";

                dgvMemberships.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load memberships:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ensures member/plan selection and a valid date range (EndDate > StartDate).
        private bool ValidateMembershipInputs()
        {
            if (cmbMembershipMember.SelectedValue == null)
            {
                MessageBox.Show("Please select a member.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbMembershipPlan.SelectedValue == null)
            {
                MessageBox.Show("Please select a membership plan.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpEndDate.Value.Date <= dtpStartDate.Value.Date)
            {
                MessageBox.Show("End Date must be after Start Date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearMembershipInputs()
        {
            _selectedMembershipId = 0;
            _suppressDateAutoUpdate = true;

            if (cmbMembershipMember.Items.Count > 0) cmbMembershipMember.SelectedIndex = 0;
            if (cmbMembershipPlan.Items.Count > 0) cmbMembershipPlan.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;

            _suppressDateAutoUpdate = false;
            UpdateSuggestedEndDate();
            dgvMemberships.ClearSelection();
        }

        private void dgvMemberships_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMemberships.Rows[e.RowIndex].Cells["Id"].Value == null)
            {
                return;
            }

            _suppressDateAutoUpdate = true;
            try
            {
                DataGridViewRow row = dgvMemberships.Rows[e.RowIndex];
                _selectedMembershipId = Convert.ToInt32(row.Cells["Id"].Value);
                cmbMembershipMember.SelectedValue = Convert.ToInt32(row.Cells["MemberId"].Value);
                cmbMembershipPlan.SelectedValue = Convert.ToInt32(row.Cells["PlanId"].Value);

                // Safe parsing avoids FormatException if a grid cell has unexpected text.
                if (DateTime.TryParse(row.Cells["StartDate"].Value?.ToString(), out DateTime startDate))
                {
                    dtpStartDate.Value = startDate;
                }
                if (DateTime.TryParse(row.Cells["EndDate"].Value?.ToString(), out DateTime endDate))
                {
                    dtpEndDate.Value = endDate;
                }
            }
            finally
            {
                // Always restore auto-update so subsequent edits are not stuck suppressed.
                _suppressDateAutoUpdate = false;
            }
        }

        private void btnAddMembership_Click(object sender, EventArgs e)
        {
            if (!ValidateMembershipInputs()) return;

            try
            {
                DateTime endDate = dtpEndDate.Value.Date;
                var membership = new Membership
                {
                    MemberId = Convert.ToInt32(cmbMembershipMember.SelectedValue),
                    PlanId = Convert.ToInt32(cmbMembershipPlan.SelectedValue),
                    StartDate = dtpStartDate.Value.Date,
                    EndDate = endDate,
                    // Derive membership status from EndDate so persisted state stays consistent.
                    Status = endDate >= DateTime.Today ? "Active" : "Expired"
                };

                DatabaseHelper.AddMembership(membership);
                MessageBox.Show("Membership assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMemberships();
                RefreshSummaryMetrics();
                ClearMembershipInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to assign membership:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateMembership_Click(object sender, EventArgs e)
        {
            if (_selectedMembershipId <= 0)
            {
                MessageBox.Show("Please select a membership from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateMembershipInputs()) return;

            try
            {
                DateTime endDate = dtpEndDate.Value.Date;
                var membership = new Membership
                {
                    Id = _selectedMembershipId,
                    MemberId = Convert.ToInt32(cmbMembershipMember.SelectedValue),
                    PlanId = Convert.ToInt32(cmbMembershipPlan.SelectedValue),
                    StartDate = dtpStartDate.Value.Date,
                    EndDate = endDate,
                    // Derive membership status from EndDate so persisted state stays consistent.
                    Status = endDate >= DateTime.Today ? "Active" : "Expired"
                };

                DatabaseHelper.UpdateMembership(membership);
                MessageBox.Show("Membership updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMemberships();
                RefreshSummaryMetrics();
                ClearMembershipInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update membership:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteMembership_Click(object sender, EventArgs e)
        {
            if (_selectedMembershipId <= 0)
            {
                MessageBox.Show("Please select a membership from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected membership record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.DeleteMembership(_selectedMembershipId);
                MessageBox.Show("Membership deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMemberships();
                RefreshSummaryMetrics();
                ClearMembershipInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete membership:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearMembership_Click(object sender, EventArgs e)
        {
            ClearMembershipInputs();
        }

        private void MembershipFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                LoadMemberships();
            }
        }

        // ==================== IN-APP REPORTS ====================

        private void LoadReports()
        {
            try
            {
                dgvPlanReport.DataSource = DatabaseHelper.GetMembershipPlanReport();
                dgvWorkoutReport.DataSource = DatabaseHelper.GetWorkoutCompletionReport();
                dgvPlanReport.ClearSelection();
                dgvWorkoutReport.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load reports:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshReport_Click(object sender, EventArgs e)
        {
            RefreshSummaryMetrics();
            LoadReports();
        }

        // ==================== ACCOUNT & EXIT ====================

        private void logoutMenuItem_Click(object sender, EventArgs e) // Example of Interface we took our login form and created an interface for it so we can use it in our admin form.                                         
        {
            _isLoggingOut = true;
            CurrentSession.Clear();
            _loginForm.ResetInputs();
            _loginForm.Show();
            Close();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isLoggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
