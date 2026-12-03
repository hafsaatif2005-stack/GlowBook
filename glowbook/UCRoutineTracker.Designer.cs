
namespace glowbook
{
    partial class UCRoutineTracker
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblRoutine;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblSteps;

        private System.Windows.Forms.DateTimePicker dtpTrackerDate;
        private System.Windows.Forms.ComboBox cmbRoutine;
        private System.Windows.Forms.DataGridView dgvTracker;

        private System.Windows.Forms.DataGridViewCheckBoxColumn colCompleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStep;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstructions;

        private System.Windows.Forms.ProgressBar progressBar;

        private System.Windows.Forms.Button btnAddStep;
        private System.Windows.Forms.Button btnRemoveStep;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDate = new Label();
            lblRoutine = new Label();
            lblProgress = new Label();
            lblSteps = new Label();
            dtpTrackerDate = new DateTimePicker();
            cmbRoutine = new ComboBox();
            dgvTracker = new DataGridView();
            colCompleted = new DataGridViewCheckBoxColumn();
            colStep = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colInstructions = new DataGridViewTextBoxColumn();
            progressBar = new ProgressBar();
            btnAddStep = new Button();
            btnRemoveStep = new Button();
            btnReset = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTracker).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(85, 65, 61);
            lblTitle.Location = new Point(35, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(376, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Routine Tracker";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.5F);
            lblDescription.ForeColor = Color.FromArgb(120, 105, 100);
            lblDescription.Location = new Point(39, 75);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(248, 21);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Track your daily skincare progress.";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(85, 65, 61);
            lblDate.Location = new Point(39, 125);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(87, 20);
            lblDate.TabIndex = 2;
            lblDate.Text = "Select Date";
            // 
            // lblRoutine
            // 
            lblRoutine.AutoSize = true;
            lblRoutine.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRoutine.ForeColor = Color.FromArgb(85, 65, 61);
            lblRoutine.Location = new Point(270, 125);
            lblRoutine.Name = "lblRoutine";
            lblRoutine.Size = new Size(119, 20);
            lblRoutine.TabIndex = 3;
            lblRoutine.Text = "Choose Routine";
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProgress.ForeColor = Color.FromArgb(85, 65, 61);
            lblProgress.Location = new Point(39, 200);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(272, 23);
            lblProgress.TabIndex = 4;
            lblProgress.Text = "Progress: 0 of 0 steps completed";
            // 
            // lblSteps
            // 
            lblSteps.AutoSize = true;
            lblSteps.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblSteps.ForeColor = Color.FromArgb(85, 65, 61);
            lblSteps.Location = new Point(39, 275);
            lblSteps.Name = "lblSteps";
            lblSteps.Size = new Size(255, 29);
            lblSteps.TabIndex = 5;
            lblSteps.Text = "Your Routine Steps";
            // 
            // dtpTrackerDate
            // 
            dtpTrackerDate.Format = DateTimePickerFormat.Short;
            dtpTrackerDate.Location = new Point(39, 150);
            dtpTrackerDate.Name = "dtpTrackerDate";
            dtpTrackerDate.Size = new Size(180, 27);
            dtpTrackerDate.TabIndex = 6;
            // 
            // cmbRoutine
            // 
            cmbRoutine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoutine.Font = new Font("Segoe UI", 9.5F);
            cmbRoutine.Items.AddRange(new object[] { "Morning", "Evening", "Weekly Exfoliation", "Face Mask" });
            cmbRoutine.Location = new Point(270, 150);
            cmbRoutine.Name = "cmbRoutine";
            cmbRoutine.Size = new Size(230, 29);
            cmbRoutine.TabIndex = 7;
            // 
            // dgvTracker
            // 
            dgvTracker.AllowUserToAddRows = false;
            dgvTracker.AllowUserToDeleteRows = false;
            dgvTracker.AllowUserToResizeRows = false;
            dgvTracker.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTracker.BackgroundColor = Color.White;
            dgvTracker.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(85, 65, 61);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(85, 65, 61);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTracker.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTracker.ColumnHeadersHeight = 38;
            dgvTracker.Columns.AddRange(new DataGridViewColumn[] { colCompleted, colStep, colProduct, colInstructions });
            dgvTracker.EnableHeadersVisualStyles = false;
            dgvTracker.Font = new Font("Segoe UI", 9F);
            dgvTracker.Location = new Point(39, 307);
            dgvTracker.MultiSelect = false;
            dgvTracker.Name = "dgvTracker";
            dgvTracker.RowHeadersVisible = false;
            dgvTracker.RowHeadersWidth = 51;
            dgvTracker.RowTemplate.Height = 35;
            dgvTracker.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTracker.Size = new Size(904, 230);
            dgvTracker.TabIndex = 9;
            // 
            // colCompleted
            // 
            colCompleted.FalseValue = false;
            colCompleted.FillWeight = 12F;
            colCompleted.HeaderText = "Done";
            colCompleted.MinimumWidth = 6;
            colCompleted.Name = "colCompleted";
            colCompleted.TrueValue = true;
            // 
            // colStep
            // 
            colStep.FillWeight = 20F;
            colStep.HeaderText = "Step";
            colStep.MinimumWidth = 6;
            colStep.Name = "colStep";
            colStep.ReadOnly = true;
            // 
            // colProduct
            // 
            colProduct.FillWeight = 25F;
            colProduct.HeaderText = "Product";
            colProduct.MinimumWidth = 6;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colInstructions
            // 
            colInstructions.FillWeight = 43F;
            colInstructions.HeaderText = "Instructions";
            colInstructions.MinimumWidth = 6;
            colInstructions.Name = "colInstructions";
            colInstructions.ReadOnly = true;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(39, 230);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(750, 18);
            progressBar.TabIndex = 8;
            // 
            // btnAddStep
            // 
            btnAddStep.BackColor = Color.FromArgb(241, 226, 223);
            btnAddStep.Cursor = Cursors.Hand;
            btnAddStep.FlatAppearance.BorderSize = 0;
            btnAddStep.FlatStyle = FlatStyle.Flat;
            btnAddStep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddStep.ForeColor = Color.FromArgb(85, 65, 61);
            btnAddStep.Location = new Point(39, 565);
            btnAddStep.Name = "btnAddStep";
            btnAddStep.Size = new Size(115, 35);
            btnAddStep.TabIndex = 10;
            btnAddStep.Text = "Add Step";
            btnAddStep.UseVisualStyleBackColor = false;
            // 
            // btnRemoveStep
            // 
            btnRemoveStep.BackColor = Color.FromArgb(241, 226, 223);
            btnRemoveStep.Cursor = Cursors.Hand;
            btnRemoveStep.FlatAppearance.BorderSize = 0;
            btnRemoveStep.FlatStyle = FlatStyle.Flat;
            btnRemoveStep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveStep.ForeColor = Color.FromArgb(85, 65, 61);
            btnRemoveStep.Location = new Point(164, 565);
            btnRemoveStep.Name = "btnRemoveStep";
            btnRemoveStep.Size = new Size(115, 35);
            btnRemoveStep.TabIndex = 11;
            btnRemoveStep.Text = "Remove Step";
            btnRemoveStep.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(241, 226, 223);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(85, 65, 61);
            btnReset.Location = new Point(535, 565);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(115, 35);
            btnReset.TabIndex = 12;
            btnReset.Text = "Reset Today";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(241, 226, 223);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.FromArgb(85, 65, 61);
            btnSave.Location = new Point(665, 565);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(124, 35);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Progress";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // UCRoutineTracker
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblDate);
            Controls.Add(lblRoutine);
            Controls.Add(lblProgress);
            Controls.Add(lblSteps);
            Controls.Add(dtpTrackerDate);
            Controls.Add(cmbRoutine);
            Controls.Add(progressBar);
            Controls.Add(dgvTracker);
            Controls.Add(btnAddStep);
            Controls.Add(btnRemoveStep);
            Controls.Add(btnReset);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 9F);
            Name = "UCRoutineTracker";
            Size = new Size(1025, 653);
            ((System.ComponentModel.ISupportInitialize)dgvTracker).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
