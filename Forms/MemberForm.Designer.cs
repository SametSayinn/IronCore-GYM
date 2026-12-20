using Guna.UI2.WinForms;

namespace GymManagementSystem.Forms
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem accountMenuItem;
        private ToolStripMenuItem logoutMenuItem;
        private ToolStripMenuItem exitMenuItem;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;

        private Panel pnlMembershipInfo;
        private Label lblMembershipHeading;
        private Label lblPlanCaption;
        private Label lblPlanValue;
        private Label lblStartCaption;
        private Label lblStartValue;
        private Label lblEndCaption;
        private Label lblEndValue;
        private Label lblStatusCaption;
        private Label lblStatusValue;

        private GroupBox grpWorkouts;
        private DataGridView dgvWorkouts;
        private CheckBox chkCompleted;
        private Guna2Button btnSaveStatus;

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
            accountMenuItem = new ToolStripMenuItem();
            logoutMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            pnlMembershipInfo = new Panel();
            lblMembershipHeading = new Label();
            lblPlanCaption = new Label();
            lblPlanValue = new Label();
            lblStartCaption = new Label();
            lblStartValue = new Label();
            lblEndCaption = new Label();
            lblEndValue = new Label();
            lblStatusCaption = new Label();
            lblStatusValue = new Label();
            grpWorkouts = new GroupBox();
            dgvWorkouts = new DataGridView();
            chkCompleted = new CheckBox();
            btnSaveStatus = new Guna2Button();
            menuStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlMembershipInfo.SuspendLayout();
            grpWorkouts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).BeginInit();
            SuspendLayout();

            // menuStrip
            menuStrip.BackColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            menuStrip.Items.AddRange(new ToolStripItem[] { accountMenuItem, exitMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(920, 26);

            // accountMenuItem
            accountMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutMenuItem });
            accountMenuItem.Name = "accountMenuItem";
            accountMenuItem.Text = "Account";

            // logoutMenuItem
            logoutMenuItem.Name = "logoutMenuItem";
            logoutMenuItem.Text = "Logout";
            logoutMenuItem.Click += logoutMenuItem_Click;

            // exitMenuItem
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Text = "Exit";
            exitMenuItem.Click += exitMenuItem_Click;

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 26);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(920, 62);

            // lblHeaderTitle
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblHeaderTitle.Location = new Point(24, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Member Portal";

            // lblHeaderSubtitle
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblHeaderSubtitle.Location = new Point(25, 36);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Text = "View your membership status and track assigned workouts.";

            // pnlMembershipInfo
            pnlMembershipInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMembershipInfo.BackColor = Color.White;
            pnlMembershipInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlMembershipInfo.Controls.Add(lblMembershipHeading);
            pnlMembershipInfo.Controls.Add(lblPlanCaption);
            pnlMembershipInfo.Controls.Add(lblPlanValue);
            pnlMembershipInfo.Controls.Add(lblStartCaption);
            pnlMembershipInfo.Controls.Add(lblStartValue);
            pnlMembershipInfo.Controls.Add(lblEndCaption);
            pnlMembershipInfo.Controls.Add(lblEndValue);
            pnlMembershipInfo.Controls.Add(lblStatusCaption);
            pnlMembershipInfo.Controls.Add(lblStatusValue);
            pnlMembershipInfo.Location = new Point(24, 106);
            pnlMembershipInfo.Name = "pnlMembershipInfo";
            pnlMembershipInfo.Size = new Size(872, 106);

            // lblMembershipHeading
            lblMembershipHeading.AutoSize = true;
            lblMembershipHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMembershipHeading.ForeColor = Color.FromArgb(33, 37, 41);
            lblMembershipHeading.Location = new Point(18, 12);
            lblMembershipHeading.Name = "lblMembershipHeading";
            lblMembershipHeading.Text = "Membership Overview";

            // lblPlanCaption & lblPlanValue
            lblPlanCaption.AutoSize = true;
            lblPlanCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblPlanCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblPlanCaption.Location = new Point(18, 44);
            lblPlanCaption.Text = "Active Plan";

            lblPlanValue.AutoSize = true;
            lblPlanValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPlanValue.ForeColor = Color.FromArgb(24, 24, 27);
            lblPlanValue.Location = new Point(18, 64);
            lblPlanValue.Text = "-";

            // lblStartCaption & lblStartValue
            lblStartCaption.AutoSize = true;
            lblStartCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStartCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblStartCaption.Location = new Point(260, 44);
            lblStartCaption.Text = "Start Date";

            lblStartValue.AutoSize = true;
            lblStartValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStartValue.ForeColor = Color.FromArgb(24, 24, 27);
            lblStartValue.Location = new Point(260, 64);
            lblStartValue.Text = "-";

            // lblEndCaption & lblEndValue
            lblEndCaption.AutoSize = true;
            lblEndCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblEndCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblEndCaption.Location = new Point(480, 44);
            lblEndCaption.Text = "End Date";

            lblEndValue.AutoSize = true;
            lblEndValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEndValue.ForeColor = Color.FromArgb(24, 24, 27);
            lblEndValue.Location = new Point(480, 64);
            lblEndValue.Text = "-";

            // lblStatusCaption & lblStatusValue
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStatusCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblStatusCaption.Location = new Point(700, 44);
            lblStatusCaption.Text = "Status";

            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.FromArgb(24, 24, 27);
            lblStatusValue.Location = new Point(700, 64);
            lblStatusValue.Text = "-";

            // grpWorkouts
            grpWorkouts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpWorkouts.BackColor = Color.White;
            grpWorkouts.Controls.Add(dgvWorkouts);
            grpWorkouts.Controls.Add(chkCompleted);
            grpWorkouts.Controls.Add(btnSaveStatus);
            grpWorkouts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpWorkouts.ForeColor = Color.FromArgb(33, 37, 41);
            grpWorkouts.Location = new Point(24, 226);
            grpWorkouts.Name = "grpWorkouts";
            grpWorkouts.Size = new Size(872, 368);
            grpWorkouts.Text = "Assigned Workouts";

            // dgvWorkouts
            dgvWorkouts.AllowUserToAddRows = false;
            dgvWorkouts.AllowUserToDeleteRows = false;
            dgvWorkouts.AllowUserToResizeRows = false;
            dgvWorkouts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkouts.BackgroundColor = Color.White;
            dgvWorkouts.BorderStyle = BorderStyle.FixedSingle;
            dgvWorkouts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvWorkouts.ColumnHeadersHeight = 36;
            dgvWorkouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWorkouts.EnableHeadersVisualStyles = false;
            dgvWorkouts.GridColor = Color.FromArgb(233, 236, 239);
            dgvWorkouts.Location = new Point(16, 30);
            dgvWorkouts.MultiSelect = false;
            dgvWorkouts.Name = "dgvWorkouts";
            dgvWorkouts.ReadOnly = true;
            dgvWorkouts.RowHeadersVisible = false;
            dgvWorkouts.RowTemplate.Height = 32;
            dgvWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkouts.Size = new Size(840, 270);
            dgvWorkouts.SelectionChanged += dgvWorkouts_SelectionChanged;

            // chkCompleted
            chkCompleted.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkCompleted.AutoSize = true;
            chkCompleted.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkCompleted.ForeColor = Color.FromArgb(33, 37, 41);
            chkCompleted.Location = new Point(18, 320);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Text = "Mark selected workout as completed";

            // btnSaveStatus
            btnSaveStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveStatus.BorderRadius = 6;
            btnSaveStatus.Cursor = Cursors.Hand;
            btnSaveStatus.FillColor = Color.FromArgb(24, 24, 27);
            btnSaveStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSaveStatus.ForeColor = Color.White;
            btnSaveStatus.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnSaveStatus.Location = new Point(706, 312);
            btnSaveStatus.Name = "btnSaveStatus";
            btnSaveStatus.Size = new Size(150, 38);
            btnSaveStatus.Text = "Save Status";
            btnSaveStatus.Click += btnSaveStatus_Click;

            // MemberForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(920, 616);
            Controls.Add(grpWorkouts);
            Controls.Add(pnlMembershipInfo);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(840, 560);
            Name = "MemberForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IronCore Gym — Member Dashboard";
            Load += MemberForm_Load;
            FormClosing += MemberForm_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMembershipInfo.ResumeLayout(false);
            pnlMembershipInfo.PerformLayout();
            grpWorkouts.ResumeLayout(false);
            grpWorkouts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
