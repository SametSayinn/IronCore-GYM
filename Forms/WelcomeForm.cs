namespace GymManagementSystem.Forms
{
    // Entry screen of the application; handles only navigation and exit actions without business logic or DB calls.
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            // Pass the current WelcomeForm instance (this) so LoginForm can return to the same screen on Back.
            // Note: No input validation method is needed here because there are no user inputs or database calls.
            var loginForm = new LoginForm(this);
            Hide();
            loginForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Terminate the entire message loop so no background forms remain open.
            Application.Exit();
        }
    }
}
