using GymManagementSystem.Data;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    // Handles user authentication, input validation, session setup, and role-based dashboard navigation.
    public partial class LoginForm : Form //Also an example of Inheritance, we can inherit from the From class and extend it with our own function/method
    {
        private readonly WelcomeForm _welcomeForm;
        private bool _returningToWelcome;

        public LoginForm(WelcomeForm welcomeForm)
        {
            InitializeComponent();
            _welcomeForm = welcomeForm;
        }

        // Clears sensitive fields and restores focus after logout or failed sign-in flows.
        public void ResetInputs()
        {
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AttemptLogin();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AttemptLogin();
        }

        private void AttemptLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Fail fast: block empty/whitespace credentials before making a database round-trip.
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both username and password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User authenticatedUser = DatabaseHelper.AuthenticateUser(username, password); //Abstraction example: We are using the DatabaseHelper class to handle the database operations, so we don't have to deal with the database logic directly in the form. This makes our code cleaner and easier to maintain.                                                                                                                                                                                      
                if (authenticatedUser == null)
                {
                    MessageBox.Show(
                        "Invalid username/password, or this account is inactive.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                CurrentSession.CurrentUser = authenticatedUser;

                // Route strictly by role so each user only enters their authorized workspace.
                Form targetForm = authenticatedUser.Role switch //Polymorphism example: Depending on the user's role, we are creating an instance of a different form (AdminForm, TrainerForm, or MemberForm). Each of these forms has its own implementation and behavior, but they all inherit from the base Form class. This allows us to treat them as a Form type while still having their unique functionalities.
                {
                    "Admin" => new AdminForm(this),
                    "Trainer" => new TrainerForm(this),
                    "Member" => new MemberForm(this),
                    _ => null
                };

                if (targetForm == null)
                {
                    // Guard against unexpected/corrupted role values from the database.

                    MessageBox.Show(
                        "Unknown user role. Please contact an administrator.",
                        "Login Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Hide();
                targetForm.Show();
            }
            catch (Exception ex)
            {
                // Catch database/runtime failures and surface a friendly error instead of crashing.
                MessageBox.Show(
                    $"An error occurred while signing in:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Flag intentional navigation back so FormClosing does not exit the entire app.
            _returningToWelcome = true;
            _welcomeForm.Show();
            Close();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_returningToWelcome && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
