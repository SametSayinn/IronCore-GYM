using Guna.UI2.WinForms;

namespace GymManagementSystem.Forms
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlCard;
        private Label lblTagline;
        private Label lblTitle;
        private Label lblDescription;
        private Panel pnlDivider;
        private Guna2Button btnContinue;
        private Guna2Button btnExit;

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
            lblTagline = new Label();
            lblTitle = new Label();
            lblDescription = new Label();
            pnlDivider = new Panel();
            btnContinue = new Guna2Button();
            btnExit = new Guna2Button();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblTagline);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblDescription);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(btnContinue);
            pnlCard.Controls.Add(btnExit);
            pnlCard.Location = new Point(60, 56);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(560, 320);

            // lblTagline
            lblTagline.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTagline.ForeColor = Color.FromArgb(108, 117, 125);
            lblTagline.Location = new Point(20, 44);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(520, 22);
            lblTagline.Text = "GYM MANAGEMENT & WORKOUT TRACKING SYSTEM";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblTitle.Location = new Point(20, 74);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 52);
            lblTitle.Text = "IronCore Gym";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblDescription
            lblDescription.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblDescription.ForeColor = Color.FromArgb(73, 80, 87);
            lblDescription.Location = new Point(40, 134);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(480, 52);
            lblDescription.Text = "Manage gym members, membership plans, and personalized workout routines in one clean and simple desktop application.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;

            // pnlDivider
            pnlDivider.BackColor = Color.FromArgb(233, 236, 239);
            pnlDivider.Location = new Point(60, 206);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(440, 1);

            // btnContinue
            btnContinue.BorderRadius = 6;
            btnContinue.Cursor = Cursors.Hand;
            btnContinue.FillColor = Color.FromArgb(24, 24, 27);
            btnContinue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnContinue.ForeColor = Color.White;
            btnContinue.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnContinue.Location = new Point(98, 234);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(210, 42);
            btnContinue.TabIndex = 0;
            btnContinue.Text = "Continue to Login";
            btnContinue.Click += btnContinue_Click;

            // btnExit
            btnExit.BorderColor = Color.FromArgb(206, 212, 218);
            btnExit.BorderRadius = 6;
            btnExit.BorderThickness = 1;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FillColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnExit.ForeColor = Color.FromArgb(33, 37, 41);
            btnExit.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnExit.Location = new Point(324, 234);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(138, 42);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.Click += btnExit_Click;

            // WelcomeForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(680, 432);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IronCore Gym — Welcome";
            pnlCard.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
