using GymManagementSystem.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    // Read-focused member portal for viewing membership details and updating workout completion.
    public partial class MemberForm : Form
    {
        private readonly LoginForm _loginForm;
        private bool _isLoggingOut;
        private int _selectedWorkoutId;

        public MemberForm(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
            StyleGrid();
        }

        // Centralized DataGridView styling for consistent readability.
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

        private void MemberForm_Load(object sender, EventArgs e)
        {
            // Close safely if no authenticated user session is present.
            if (CurrentSession.CurrentUser == null)
            {
                Close();
                return;
            }

            lblHeaderTitle.Text = $"Member Portal — {CurrentSession.CurrentUser.FullName}";
            LoadMembershipInfo();
            LoadWorkouts();
        }

        private void LoadMembershipInfo()
        {
            try
            {
                Membership membership = DatabaseHelper.GetLatestMembershipForMember(CurrentSession.CurrentUser.Id);
                // Fallback state prevents null-reference errors when no membership exists.
                if (membership == null)
                {
                    lblPlanValue.Text = "No Active Plan";
                    lblStartValue.Text = "-";
                    lblEndValue.Text = "-";
                    lblStatusValue.Text = "None";
                    return;
                }

                lblPlanValue.Text = membership.PlanName;
                lblStartValue.Text = membership.StartDate.ToString("yyyy-MM-dd");
                lblEndValue.Text = membership.EndDate.ToString("yyyy-MM-dd");
                lblStatusValue.Text = membership.Status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load membership information:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadWorkouts()
        {
            try
            {
                List<Workout> workouts = DatabaseHelper.GetWorkoutsByMember(CurrentSession.CurrentUser.Id);
                var displayList = workouts.Select(w => new
                {
                    w.Id,
                    w.Title,
                    w.Exercises,
                    Trainer = w.TrainerName,
                    AssignedDate = w.AssignedDate.ToString("yyyy-MM-dd"),
                    Completed = w.IsCompleted ? "Yes" : "No",
                    w.IsCompleted
                }).ToList();

                dgvWorkouts.DataSource = displayList;

                if (dgvWorkouts.Columns["Id"] != null) dgvWorkouts.Columns["Id"].Visible = false;
                if (dgvWorkouts.Columns["IsCompleted"] != null) dgvWorkouts.Columns["IsCompleted"].Visible = false;
                if (dgvWorkouts.Columns["Title"] != null)
                {
                    dgvWorkouts.Columns["Title"].HeaderText = "Workout Title";
                    dgvWorkouts.Columns["Title"].FillWeight = 22;
                }
                if (dgvWorkouts.Columns["Exercises"] != null)
                {
                    dgvWorkouts.Columns["Exercises"].HeaderText = "Exercises";
                    dgvWorkouts.Columns["Exercises"].FillWeight = 42;
                }
                if (dgvWorkouts.Columns["Trainer"] != null)
                {
                    dgvWorkouts.Columns["Trainer"].HeaderText = "Trainer";
                    dgvWorkouts.Columns["Trainer"].FillWeight = 16;
                }
                if (dgvWorkouts.Columns["AssignedDate"] != null)
                {
                    dgvWorkouts.Columns["AssignedDate"].HeaderText = "Assigned Date";
                    dgvWorkouts.Columns["AssignedDate"].FillWeight = 12;
                }
                if (dgvWorkouts.Columns["Completed"] != null)
                {
                    dgvWorkouts.Columns["Completed"].HeaderText = "Completed";
                    dgvWorkouts.Columns["Completed"].FillWeight = 10;
                }

                // Clear stale selection ID when the member has no assigned workouts.
                if (dgvWorkouts.Rows.Count == 0)
                {
                    _selectedWorkoutId = 0;
                    chkCompleted.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load assigned workouts:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvWorkouts_SelectionChanged(object sender, EventArgs e)
        {
            // Guard against empty selection or missing Id cell before syncing checkbox state.
            if (dgvWorkouts.CurrentRow == null || dgvWorkouts.CurrentRow.Cells["Id"].Value == null)
            {
                _selectedWorkoutId = 0;
                chkCompleted.Checked = false;
                return;
            }

            _selectedWorkoutId = Convert.ToInt32(dgvWorkouts.CurrentRow.Cells["Id"].Value);
            chkCompleted.Checked = Convert.ToBoolean(dgvWorkouts.CurrentRow.Cells["IsCompleted"].Value);
        }

        private void btnSaveStatus_Click(object sender, EventArgs e)
        {
            // Validate selection before persisting completion status.
            if (_selectedWorkoutId <= 0)
            {
                MessageBox.Show(
                    "Please select a workout from the list first.",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.UpdateWorkoutCompletion(_selectedWorkoutId, chkCompleted.Checked);
                MessageBox.Show(
                    "Workout completion status has been updated.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadWorkouts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to update workout status:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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

        private void MemberForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isLoggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
