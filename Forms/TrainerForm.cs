using GymManagementSystem.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    // Trainer dashboard for creating, updating, deleting, and tracking member workouts.
    public partial class TrainerForm : Form
    {
        private readonly LoginForm _loginForm;
        private bool _isLoggingOut;
        private int _selectedWorkoutId;

        public TrainerForm(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
            StyleGrid();
        }

        // Centralized DataGridView styling to keep visual formatting consistent and readable.
        private void StyleGrid()
        {
            dgvWorkouts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 37, 41);
            dgvWorkouts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvWorkouts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvWorkouts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvWorkouts.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            dgvWorkouts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(233, 236, 239);
            dgvWorkouts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 24, 27);
            dgvWorkouts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private void TrainerForm_Load(object sender, EventArgs e)
        {
            // Guard against unauthenticated access before reading CurrentSession properties.
            if (CurrentSession.CurrentUser == null)
            {
                Close();
                return;
            }

            lblHeaderTitle.Text = $"Trainer Dashboard — {CurrentSession.CurrentUser.FullName}";
            LoadMembersDropdown();
            LoadWorkouts();
        }

        private void LoadMembersDropdown()
        {
            try
            {
                List<User> members = DatabaseHelper.GetMembers();
                cmbMember.DataSource = members;
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load members:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadWorkouts()
        {
            try
            {
                List<Workout> workouts = DatabaseHelper.GetWorkoutsByTrainer(CurrentSession.CurrentUser.Id);

                lblAssignedCount.Text = workouts.Count.ToString();
                lblCompletedCount.Text = workouts.Count(w => w.IsCompleted).ToString();

                var displayList = workouts.Select(w => new
                {
                    w.Id,
                    w.MemberId,
                    Member = w.MemberName,
                    w.Title,
                    w.Exercises,
                    AssignedDate = w.AssignedDate.ToString("yyyy-MM-dd"),
                    Completed = w.IsCompleted ? "Yes" : "No",
                    w.IsCompleted
                }).ToList();

                dgvWorkouts.DataSource = displayList;

                if (dgvWorkouts.Columns["Id"] != null) dgvWorkouts.Columns["Id"].Visible = false;
                if (dgvWorkouts.Columns["MemberId"] != null) dgvWorkouts.Columns["MemberId"].Visible = false;
                if (dgvWorkouts.Columns["IsCompleted"] != null) dgvWorkouts.Columns["IsCompleted"].Visible = false;

                if (dgvWorkouts.Columns["Member"] != null)
                {
                    dgvWorkouts.Columns["Member"].HeaderText = "Member";
                    dgvWorkouts.Columns["Member"].FillWeight = 18;
                }
                if (dgvWorkouts.Columns["Title"] != null)
                {
                    dgvWorkouts.Columns["Title"].HeaderText = "Title";
                    dgvWorkouts.Columns["Title"].FillWeight = 22;
                }
                if (dgvWorkouts.Columns["Exercises"] != null)
                {
                    dgvWorkouts.Columns["Exercises"].HeaderText = "Exercises";
                    dgvWorkouts.Columns["Exercises"].FillWeight = 36;
                }
                if (dgvWorkouts.Columns["AssignedDate"] != null)
                {
                    dgvWorkouts.Columns["AssignedDate"].HeaderText = "Date";
                    dgvWorkouts.Columns["AssignedDate"].FillWeight = 13;
                }
                if (dgvWorkouts.Columns["Completed"] != null)
                {
                    dgvWorkouts.Columns["Completed"].HeaderText = "Done";
                    dgvWorkouts.Columns["Completed"].FillWeight = 11;
                }

                dgvWorkouts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load workouts:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Validates required fields before sending workout data to the database layer.
        private bool ValidateWorkoutInputs()
        {
            if (cmbMember.SelectedValue == null)
            {
                MessageBox.Show("Please select a member.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Workout title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtExercises.Text))
            {
                MessageBox.Show("Exercises details are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExercises.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            _selectedWorkoutId = 0;
            if (cmbMember.Items.Count > 0) cmbMember.SelectedIndex = 0;
            txtTitle.Clear();
            txtExercises.Clear();
            dtpAssignedDate.Value = DateTime.Today;
            chkCompleted.Checked = false;
            dgvWorkouts.ClearSelection();
        }

        private void dgvWorkouts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvWorkouts.Rows[e.RowIndex].Cells["Id"].Value == null)
            {
                return;
            }

            DataGridViewRow row = dgvWorkouts.Rows[e.RowIndex];
            _selectedWorkoutId = Convert.ToInt32(row.Cells["Id"].Value);
            cmbMember.SelectedValue = Convert.ToInt32(row.Cells["MemberId"].Value);
            txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? string.Empty;
            txtExercises.Text = row.Cells["Exercises"].Value?.ToString() ?? string.Empty;

            // Safe parsing prevents FormatException if the grid cell has malformed date text.
            if (DateTime.TryParse(row.Cells["AssignedDate"].Value?.ToString(), out DateTime parsedDate))
            {
                dtpAssignedDate.Value = parsedDate;
            }

            chkCompleted.Checked = Convert.ToBoolean(row.Cells["IsCompleted"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateWorkoutInputs()) return;

            try
            {
                var workout = new Workout //"Object Instantiation builds a concrete item and can hold real values"
                {
                    MemberId = Convert.ToInt32(cmbMember.SelectedValue),
                    TrainerId = CurrentSession.CurrentUser.Id,
                    Title = txtTitle.Text.Trim(),
                    Exercises = txtExercises.Text.Trim(),
                    AssignedDate = dtpAssignedDate.Value.Date,
                    IsCompleted = chkCompleted.Checked
                };

                DatabaseHelper.AddWorkout(workout);
                MessageBox.Show("Workout added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadWorkouts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add workout:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Selection guard prevents updating an unspecified workout record.
            if (_selectedWorkoutId <= 0)
            {
                MessageBox.Show("Please select a workout from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateWorkoutInputs()) return;

            try
            {
                var workout = new Workout
                {
                    Id = _selectedWorkoutId,
                    MemberId = Convert.ToInt32(cmbMember.SelectedValue),
                    TrainerId = CurrentSession.CurrentUser.Id,
                    Title = txtTitle.Text.Trim(),
                    Exercises = txtExercises.Text.Trim(),
                    AssignedDate = dtpAssignedDate.Value.Date,
                    IsCompleted = chkCompleted.Checked
                };

                DatabaseHelper.UpdateWorkout(workout);
                MessageBox.Show("Workout updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadWorkouts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update workout:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedWorkoutId <= 0)
            {
                MessageBox.Show("Please select a workout from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Require explicit confirmation before irreversible deletion.
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected workout?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.DeleteWorkout(_selectedWorkoutId);
                MessageBox.Show("Workout deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadWorkouts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete workout:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void logoutMenuItem_Click(object sender, EventArgs e)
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

        private void TrainerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Distinguish intentional logout from closing the app via the title bar button.
            if (!_isLoggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
