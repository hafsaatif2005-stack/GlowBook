
namespace glowbook
{
    partial class UCRoutinePlanner
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.Label lblRoutineDescription;
        private System.Windows.Forms.Label lblSteps;
        private System.Windows.Forms.ComboBox cmbRoutine;
        private System.Windows.Forms.DataGridView dgvSteps;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSaveRoutine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDescription = new Label();
            lblSelect = new Label();
            lblRoutineDescription = new Label();
            lblSteps = new Label();
            cmbRoutine = new ComboBox();
            dgvSteps = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnEdit = new Button();
            btnRemove = new Button();
            btnSaveRoutine = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSteps).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(35, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(377, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Routine Planner";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(38, 75);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(380, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Create and organise your daily skincare routines.";
            // 
            // lblSelect
            // 
            lblSelect.AutoSize = true;
            lblSelect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelect.ForeColor = Color.FromArgb(100, 83, 78);
            lblSelect.Location = new Point(38, 125);
            lblSelect.Name = "lblSelect";
            lblSelect.Size = new Size(125, 23);
            lblSelect.TabIndex = 2;
            lblSelect.Text = "Select Routine";
            // 
            // lblRoutineDescription
            // 
            lblRoutineDescription.AutoSize = true;
            lblRoutineDescription.Font = new Font("Segoe UI", 10F);
            lblRoutineDescription.ForeColor = Color.Gray;
            lblRoutineDescription.Location = new Point(38, 205);
            lblRoutineDescription.Name = "lblRoutineDescription";
            lblRoutineDescription.Size = new Size(228, 23);
            lblRoutineDescription.TabIndex = 4;
            lblRoutineDescription.Text = "Your morning skincare steps.";
            // 
            // lblSteps
            // 
            lblSteps.AutoSize = true;
            lblSteps.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblSteps.ForeColor = Color.FromArgb(100, 83, 78);
            lblSteps.Location = new Point(38, 250);
            lblSteps.Name = "lblSteps";
            lblSteps.Size = new Size(209, 31);
            lblSteps.TabIndex = 5;
            lblSteps.Text = "Routine Steps";
            // 
            // cmbRoutine
            // 
            cmbRoutine.BackColor = Color.White;
            cmbRoutine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoutine.Font = new Font("Segoe UI", 10F);
            cmbRoutine.FormattingEnabled = true;
            cmbRoutine.Items.AddRange(new object[] { "Morning Routine", "Evening Routine", "Weekly Exfoliation", "Face Mask" });
            cmbRoutine.Location = new Point(38, 153);
            cmbRoutine.Name = "cmbRoutine";
            cmbRoutine.Size = new Size(250, 31);
            cmbRoutine.TabIndex = 3;
            // 
            // dgvSteps
            // 
            dgvSteps.AllowUserToAddRows = false;
            dgvSteps.AllowUserToDeleteRows = false;
            dgvSteps.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSteps.BackgroundColor = Color.White;
            dgvSteps.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSteps.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSteps.ColumnHeadersHeight = 35;
            dgvSteps.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 220, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSteps.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSteps.EnableHeadersVisualStyles = false;
            dgvSteps.Location = new Point(38, 290);
            dgvSteps.MultiSelect = false;
            dgvSteps.Name = "dgvSteps";
            dgvSteps.ReadOnly = true;
            dgvSteps.RowHeadersVisible = false;
            dgvSteps.RowHeadersWidth = 51;
            dgvSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSteps.Size = new Size(919, 230);
            dgvSteps.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Step No.";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Product";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Category";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Instructions";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(241, 226, 223);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.FromArgb(100, 83, 78);
            btnAdd.Location = new Point(38, 550);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 42);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "＋ Add Step";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(241, 226, 223);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(100, 83, 78);
            btnEdit.Location = new Point(190, 550);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 42);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit Step";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(241, 226, 223);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemove.ForeColor = Color.FromArgb(100, 83, 78);
            btnRemove.Location = new Point(342, 550);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(140, 42);
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Remove Step";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // btnSaveRoutine
            // 
            btnSaveRoutine.BackColor = Color.FromArgb(241, 226, 223);
            btnSaveRoutine.FlatAppearance.BorderSize = 0;
            btnSaveRoutine.FlatStyle = FlatStyle.Flat;
            btnSaveRoutine.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveRoutine.ForeColor = Color.FromArgb(100, 83, 78);
            btnSaveRoutine.Location = new Point(650, 550);
            btnSaveRoutine.Name = "btnSaveRoutine";
            btnSaveRoutine.Size = new Size(140, 42);
            btnSaveRoutine.TabIndex = 10;
            btnSaveRoutine.Text = "Save Routine";
            btnSaveRoutine.UseVisualStyleBackColor = false;
            // 
            // UCRoutinePlanner
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblSelect);
            Controls.Add(cmbRoutine);
            Controls.Add(lblRoutineDescription);
            Controls.Add(lblSteps);
            Controls.Add(dgvSteps);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnRemove);
            Controls.Add(btnSaveRoutine);
            Name = "UCRoutinePlanner";
            Size = new Size(1001, 628);
            ((System.ComponentModel.ISupportInitialize)dgvSteps).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
