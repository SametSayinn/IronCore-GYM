using Guna.UI2.WinForms;

namespace GymManagementSystem.Forms
{
    partial class TrainerForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem accountMenuItem;
        private ToolStripMenuItem logoutMenuItem;
        private ToolStripMenuItem exitMenuItem;

        private Panel pnlSummary;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Panel pnlAssignedCard;
        private Label lblAssignedCaption;
        private Label lblAssignedCount;
        private Panel pnlCompletedCard;
        private Label lblCompletedCaption;
        private Label lblCompletedCount;

        private GroupBox grpWorkoutForm;
        private Label lblMember;
        private ComboBox cmbMember;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblExercises;
        private TextBox txtExercises;
        private Label lblAssignedDate;
        private DateTimePicker dtpAssignedDate;
        private CheckBox chkCompleted;
        private Guna2Button btnAdd;
        private Guna2Button btnUpdate;
        private Guna2Button btnDelete;
        private Guna2Button btnClear;

        private GroupBox grpWorkoutsList;
        private DataGridView dgvWorkouts;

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
            pnlSummary = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            pnlAssignedCard = new Panel();
            lblAssignedCaption = new Label();
            lblAssignedCount = new Label();
            pnlCompletedCard = new Panel();
            lblCompletedCaption = new Label();
            lblCompletedCount = new Label();
            grpWorkoutForm = new GroupBox();
            lblMember = new Label();
            cmbMember = new ComboBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblExercises = new Label();
            txtExercises = new TextBox();
            lblAssignedDate = new Label();
            dtpAssignedDate = new DateTimePicker();
            chkCompleted = new CheckBox();
            btnAdd = new Guna2Button();
            btnUpdate = new Guna2Button();
            btnDelete = new Guna2Button();
            btnClear = new Guna2Button();
            grpWorkoutsList = new GroupBox();
            dgvWorkouts = new DataGridView();
            menuStrip.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlAssignedCard.SuspendLayout();
            pnlCompletedCard.SuspendLayout();
            grpWorkoutForm.SuspendLayout();
            grpWorkoutsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).BeginInit();
            SuspendLayout();

            // menuStrip
            menuStrip.BackColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            menuStrip.Items.AddRange(new ToolStripItem[] { accountMenuItem, exitMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1040, 26);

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

            // pnlSummary
            pnlSummary.BackColor = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblHeaderTitle);
            pnlSummary.Controls.Add(lblHeaderSubtitle);
            pnlSummary.Controls.Add(pnlAssignedCard);
            pnlSummary.Controls.Add(pnlCompletedCard);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(0, 26);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(1040, 96);

            // lblHeaderTitle
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(24, 24, 27);
            lblHeaderTitle.Location = new Point(24, 18);
            lblHeaderTitle.Text = "Trainer Dashboard";

            // lblHeaderSubtitle
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblHeaderSubtitle.Location = new Point(25, 48);
            lblHeaderSubtitle.Text = "Assign and manage member workout plans.";

            // pnlAssignedCard
            pnlAssignedCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlAssignedCard.BackColor = Color.FromArgb(248, 249, 250);
            pnlAssignedCard.BorderStyle = BorderStyle.FixedSingle;
            pnlAssignedCard.Controls.Add(lblAssignedCaption);
            pnlAssignedCard.Controls.Add(lblAssignedCount);
            pnlAssignedCard.Location = new Point(642, 13);
            pnlAssignedCard.Size = new Size(180, 68);

            lblAssignedCaption.AutoSize = true;
            lblAssignedCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblAssignedCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblAssignedCaption.Location = new Point(12, 10);
            lblAssignedCaption.Text = "Assigned Workouts";

            lblAssignedCount.AutoSize = true;
            lblAssignedCount.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblAssignedCount.ForeColor = Color.FromArgb(24, 24, 27);
            lblAssignedCount.Location = new Point(12, 28);
            lblAssignedCount.Text = "0";

            // pnlCompletedCard
            pnlCompletedCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlCompletedCard.BackColor = Color.FromArgb(248, 249, 250);
            pnlCompletedCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCompletedCard.Controls.Add(lblCompletedCaption);
            pnlCompletedCard.Controls.Add(lblCompletedCount);
            pnlCompletedCard.Location = new Point(836, 13);
            pnlCompletedCard.Size = new Size(180, 68);

            lblCompletedCaption.AutoSize = true;
            lblCompletedCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCompletedCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblCompletedCaption.Location = new Point(12, 10);
            lblCompletedCaption.Text = "Completed Workouts";

            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblCompletedCount.ForeColor = Color.FromArgb(24, 24, 27);
            lblCompletedCount.Location = new Point(12, 28);
            lblCompletedCount.Text = "0";

            // grpWorkoutForm
            grpWorkoutForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpWorkoutForm.BackColor = Color.White;
            grpWorkoutForm.Controls.Add(lblMember);
            grpWorkoutForm.Controls.Add(cmbMember);
            grpWorkoutForm.Controls.Add(lblTitle);
            grpWorkoutForm.Controls.Add(txtTitle);
            grpWorkoutForm.Controls.Add(lblExercises);
            grpWorkoutForm.Controls.Add(txtExercises);
            grpWorkoutForm.Controls.Add(lblAssignedDate);
            grpWorkoutForm.Controls.Add(dtpAssignedDate);
            grpWorkoutForm.Controls.Add(chkCompleted);
            grpWorkoutForm.Controls.Add(btnAdd);
            grpWorkoutForm.Controls.Add(btnUpdate);
            grpWorkoutForm.Controls.Add(btnDelete);
            grpWorkoutForm.Controls.Add(btnClear);
            grpWorkoutForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpWorkoutForm.ForeColor = Color.FromArgb(33, 37, 41);
            grpWorkoutForm.Location = new Point(24, 140);
            grpWorkoutForm.Size = new Size(340, 516);
            grpWorkoutForm.Text = "Workout Details";

            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMember.Location = new Point(18, 34);
            lblMember.Text = "Member";

            cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMember.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbMember.Location = new Point(18, 56);
            cmbMember.Size = new Size(302, 24);
            cmbMember.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitle.Location = new Point(18, 94);
            lblTitle.Text = "Workout Title";

            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTitle.Location = new Point(18, 116);
            txtTitle.Size = new Size(302, 24);
            txtTitle.TabIndex = 1;

            lblExercises.AutoSize = true;
            lblExercises.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExercises.Location = new Point(18, 152);
            lblExercises.Text = "Exercises";

            txtExercises.BorderStyle = BorderStyle.FixedSingle;
            txtExercises.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtExercises.Location = new Point(18, 174);
            txtExercises.Multiline = true;
            txtExercises.ScrollBars = ScrollBars.Vertical;
            txtExercises.Size = new Size(302, 122);
            txtExercises.TabIndex = 2;

            lblAssignedDate.AutoSize = true;
            lblAssignedDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAssignedDate.Location = new Point(18, 308);
            lblAssignedDate.Text = "Assigned Date";

            dtpAssignedDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpAssignedDate.Format = DateTimePickerFormat.Short;
            dtpAssignedDate.Location = new Point(18, 330);
            dtpAssignedDate.Size = new Size(302, 24);
            dtpAssignedDate.TabIndex = 3;

            chkCompleted.AutoSize = true;
            chkCompleted.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkCompleted.Location = new Point(18, 368);
            chkCompleted.TabIndex = 4;
            chkCompleted.Text = "Completed";

            btnAdd.BorderRadius = 6;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FillColor = Color.FromArgb(24, 24, 27);
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverState.FillColor = Color.FromArgb(52, 58, 64);
            btnAdd.Location = new Point(18, 408);
            btnAdd.Size = new Size(146, 38);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add Workout";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BorderColor = Color.FromArgb(206, 212, 218);
            btnUpdate.BorderRadius = 6;
            btnUpdate.BorderThickness = 1;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FillColor = Color.White;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.FromArgb(33, 37, 41);
            btnUpdate.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnUpdate.Location = new Point(174, 408);
            btnUpdate.Size = new Size(146, 38);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BorderColor = Color.FromArgb(206, 212, 218);
            btnDelete.BorderRadius = 6;
            btnDelete.BorderThickness = 1;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FillColor = Color.White;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnDelete.ForeColor = Color.FromArgb(33, 37, 41);
            btnDelete.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnDelete.Location = new Point(18, 456);
            btnDelete.Size = new Size(146, 38);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;

            btnClear.BorderColor = Color.FromArgb(206, 212, 218);
            btnClear.BorderRadius = 6;
            btnClear.BorderThickness = 1;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FillColor = Color.White;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnClear.ForeColor = Color.FromArgb(33, 37, 41);
            btnClear.HoverState.FillColor = Color.FromArgb(241, 243, 245);
            btnClear.Location = new Point(174, 456);
            btnClear.Size = new Size(146, 38);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;

            // grpWorkoutsList
            grpWorkoutsList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpWorkoutsList.BackColor = Color.White;
            grpWorkoutsList.Controls.Add(dgvWorkouts);
            grpWorkoutsList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpWorkoutsList.ForeColor = Color.FromArgb(33, 37, 41);
            grpWorkoutsList.Location = new Point(380, 140);
            grpWorkoutsList.Size = new Size(636, 516);
            grpWorkoutsList.Text = "My Assigned Workouts";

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
            dgvWorkouts.ReadOnly = true;
            dgvWorkouts.RowHeadersVisible = false;
            dgvWorkouts.RowTemplate.Height = 32;
            dgvWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkouts.Size = new Size(604, 470);
            dgvWorkouts.CellClick += dgvWorkouts_CellClick;

            // TrainerForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1040, 680);
            Controls.Add(grpWorkoutsList);
            Controls.Add(grpWorkoutForm);
            Controls.Add(pnlSummary);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(940, 620);
            Name = "TrainerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IronCore Gym — Trainer Dashboard";
            Load += TrainerForm_Load;
            FormClosing += TrainerForm_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            pnlAssignedCard.ResumeLayout(false);
            pnlAssignedCard.PerformLayout();
            pnlCompletedCard.ResumeLayout(false);
            pnlCompletedCard.PerformLayout();
            grpWorkoutForm.ResumeLayout(false);
            grpWorkoutForm.PerformLayout();
            grpWorkoutsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
