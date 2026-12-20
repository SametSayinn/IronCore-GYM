using Guna.UI2.WinForms;

namespace GymManagementSystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword; //Example of checkbox
        private Guna2Button btnLogin;
        private Guna2Button btnBack;
        private Label lblDemoCredentials;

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
            pnlCard = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Guna2Button();
            btnBack = new Guna2Button();
            lblDemoCredentials = new Label();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(btnBack);
            pnlCard.Controls.Add(lblDemoCredentials);
            pnlCard.Location = new Point(56, 40);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(428, 386);

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblTitle.Location = new Point(36, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Sign In";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblSubtitle.Location = new Point(38, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Enter your credentials to access your dashboard.";

            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(33, 37, 41);
            lblUsername.Location = new Point(38, 108);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";

            // txtUsername
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtUsername.Location = new Point(38, 130);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(350, 26);
            txtUsername.TabIndex = 0;
            txtUsername.KeyDown += Input_KeyDown;

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(33, 37, 41);
            lblPassword.Location = new Point(38, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPassword.Location = new Point(38, 192);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(350, 26);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += Input_KeyDown;

            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            chkShowPassword.ForeColor = Color.FromArgb(73, 80, 87);
            chkShowPassword.Location = new Point(38, 228);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // btnLogin
            btnLogin.BorderRadius = 6;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FillColor = Color.FromArgb(24, 24, 27);
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnLogin.Location = new Point(38, 266);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(202, 40);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;

            // btnBack
            btnBack.BorderColor = Color.FromArgb(206, 212, 218);
            btnBack.BorderRadius = 6;
            btnBack.BorderThickness = 1;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FillColor = Color.White;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnBack.ForeColor = Color.FromArgb(33, 37, 41);
            btnBack.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnBack.Location = new Point(254, 266);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 40);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;

            // lblDemoCredentials
            lblDemoCredentials.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            lblDemoCredentials.ForeColor = Color.FromArgb(134, 142, 150);
            lblDemoCredentials.Location = new Point(38, 322);
            lblDemoCredentials.Name = "lblDemoCredentials";
            lblDemoCredentials.Size = new Size(350, 48);
            lblDemoCredentials.Text = "Demo Accounts:\r\nAdmin: admin / admin123   |   Trainer: trainer / trainer123\r\nMembers: member1 / member123   |   member2 / member123";

            // LoginForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(540, 466);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IronCore Gym — Login";
            FormClosing += LoginForm_FormClosing;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}
