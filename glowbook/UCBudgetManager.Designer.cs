
namespace glowbook
{
    partial class UCBudgetManager
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.Panel pnlBudget;
        private System.Windows.Forms.Panel pnlSpent;
        private System.Windows.Forms.Panel pnlRemaining;

        private System.Windows.Forms.Label lblBudgetTitle;
        private System.Windows.Forms.Label lblSpentTitle;
        private System.Windows.Forms.Label lblRemainingTitle;

        private System.Windows.Forms.Label lblBudgetValue;
        private System.Windows.Forms.Label lblSpentValue;
        private System.Windows.Forms.Label lblRemainingValue;

        private System.Windows.Forms.Label lblMonthlyBudget;
        private System.Windows.Forms.NumericUpDown numMonthlyBudget;
        private System.Windows.Forms.Button btnSetBudget;

        private System.Windows.Forms.Label lblExpenseName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblDate;

        private System.Windows.Forms.TextBox txtExpenseName;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.NumericUpDown numExpenseAmount;
        private System.Windows.Forms.DateTimePicker dtpExpenseDate;

        private System.Windows.Forms.Button btnAddExpense;
        private System.Windows.Forms.Button btnRemoveExpense;

        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpense;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDescription = new Label();
            pnlBudget = new Panel();
            lblBudgetTitle = new Label();
            lblBudgetValue = new Label();
            pnlSpent = new Panel();
            lblSpentTitle = new Label();
            lblSpentValue = new Label();
            pnlRemaining = new Panel();
            lblRemainingTitle = new Label();
            lblRemainingValue = new Label();
            lblMonthlyBudget = new Label();
            numMonthlyBudget = new NumericUpDown();
            btnSetBudget = new Button();
            lblExpenseName = new Label();
            lblCategory = new Label();
            lblAmount = new Label();
            lblDate = new Label();
            txtExpenseName = new TextBox();
            cmbCategory = new ComboBox();
            numExpenseAmount = new NumericUpDown();
            dtpExpenseDate = new DateTimePicker();
            btnAddExpense = new Button();
            btnRemoveExpense = new Button();
            dgvExpenses = new DataGridView();
            colExpense = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            pnlBudget.SuspendLayout();
            pnlSpent.SuspendLayout();
            pnlRemaining.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonthlyBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExpenseAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(332, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Budget Manager";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblDescription.Location = new Point(35, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(456, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Keep track of your skincare spending and monthly budget.";
            // 
            // pnlBudget
            // 
            pnlBudget.BackColor = Color.FromArgb(241, 226, 223);
            pnlBudget.Controls.Add(lblBudgetTitle);
            pnlBudget.Controls.Add(lblBudgetValue);
            pnlBudget.Location = new Point(35, 115);
            pnlBudget.Name = "pnlBudget";
            pnlBudget.Size = new Size(235, 105);
            pnlBudget.TabIndex = 2;
            // 
            // lblBudgetTitle
            // 
            lblBudgetTitle.AutoSize = true;
            lblBudgetTitle.Font = new Font("Segoe UI", 10F);
            lblBudgetTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblBudgetTitle.Location = new Point(18, 17);
            lblBudgetTitle.Name = "lblBudgetTitle";
            lblBudgetTitle.Size = new Size(133, 23);
            lblBudgetTitle.TabIndex = 0;
            lblBudgetTitle.Text = "Monthly Budget";
            // 
            // lblBudgetValue
            // 
            lblBudgetValue.AutoSize = true;
            lblBudgetValue.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblBudgetValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblBudgetValue.Location = new Point(18, 52);
            lblBudgetValue.Name = "lblBudgetValue";
            lblBudgetValue.Size = new Size(159, 34);
            lblBudgetValue.TabIndex = 1;
            lblBudgetValue.Text = "AED 0.00";
            // 
            // pnlSpent
            // 
            pnlSpent.BackColor = Color.FromArgb(246, 235, 229);
            pnlSpent.Controls.Add(lblSpentTitle);
            pnlSpent.Controls.Add(lblSpentValue);
            pnlSpent.Location = new Point(290, 115);
            pnlSpent.Name = "pnlSpent";
            pnlSpent.Size = new Size(235, 105);
            pnlSpent.TabIndex = 3;
            // 
            // lblSpentTitle
            // 
            lblSpentTitle.AutoSize = true;
            lblSpentTitle.Font = new Font("Segoe UI", 10F);
            lblSpentTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblSpentTitle.Location = new Point(18, 17);
            lblSpentTitle.Name = "lblSpentTitle";
            lblSpentTitle.Size = new Size(95, 23);
            lblSpentTitle.TabIndex = 0;
            lblSpentTitle.Text = "Total Spent";
            // 
            // lblSpentValue
            // 
            lblSpentValue.AutoSize = true;
            lblSpentValue.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblSpentValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblSpentValue.Location = new Point(18, 52);
            lblSpentValue.Name = "lblSpentValue";
            lblSpentValue.Size = new Size(159, 34);
            lblSpentValue.TabIndex = 1;
            lblSpentValue.Text = "AED 0.00";
            // 
            // pnlRemaining
            // 
            pnlRemaining.BackColor = Color.FromArgb(235, 228, 218);
            pnlRemaining.Controls.Add(lblRemainingTitle);
            pnlRemaining.Controls.Add(lblRemainingValue);
            pnlRemaining.Location = new Point(545, 115);
            pnlRemaining.Name = "pnlRemaining";
            pnlRemaining.Size = new Size(235, 105);
            pnlRemaining.TabIndex = 4;
            // 
            // lblRemainingTitle
            // 
            lblRemainingTitle.AutoSize = true;
            lblRemainingTitle.Font = new Font("Segoe UI", 10F);
            lblRemainingTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblRemainingTitle.Location = new Point(18, 17);
            lblRemainingTitle.Name = "lblRemainingTitle";
            lblRemainingTitle.Size = new Size(91, 23);
            lblRemainingTitle.TabIndex = 0;
            lblRemainingTitle.Text = "Remaining";
            // 
            // lblRemainingValue
            // 
            lblRemainingValue.AutoSize = true;
            lblRemainingValue.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblRemainingValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblRemainingValue.Location = new Point(18, 52);
            lblRemainingValue.Name = "lblRemainingValue";
            lblRemainingValue.Size = new Size(159, 34);
            lblRemainingValue.TabIndex = 1;
            lblRemainingValue.Text = "AED 0.00";
            // 
            // lblMonthlyBudget
            // 
            lblMonthlyBudget.AutoSize = true;
            lblMonthlyBudget.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMonthlyBudget.ForeColor = Color.FromArgb(100, 83, 78);
            lblMonthlyBudget.Location = new Point(35, 240);
            lblMonthlyBudget.Name = "lblMonthlyBudget";
            lblMonthlyBudget.Size = new Size(223, 23);
            lblMonthlyBudget.TabIndex = 5;
            lblMonthlyBudget.Text = "Set Monthly Budget (AED)";
            // 
            // numMonthlyBudget
            // 
            numMonthlyBudget.DecimalPlaces = 2;
            numMonthlyBudget.Font = new Font("Segoe UI", 10F);
            numMonthlyBudget.Location = new Point(264, 238);
            numMonthlyBudget.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMonthlyBudget.Name = "numMonthlyBudget";
            numMonthlyBudget.Size = new Size(170, 30);
            numMonthlyBudget.TabIndex = 6;
            numMonthlyBudget.ThousandsSeparator = true;
            // 
            // btnSetBudget
            // 
            btnSetBudget.BackColor = Color.FromArgb(173, 125, 125);
            btnSetBudget.FlatAppearance.BorderSize = 0;
            btnSetBudget.FlatStyle = FlatStyle.Flat;
            btnSetBudget.ForeColor = Color.White;
            btnSetBudget.Location = new Point(452, 238);
            btnSetBudget.Name = "btnSetBudget";
            btnSetBudget.Size = new Size(120, 32);
            btnSetBudget.TabIndex = 7;
            btnSetBudget.Text = "Save Budget";
            btnSetBudget.UseVisualStyleBackColor = false;
            btnSetBudget.Click += btnSetBudget_Click;
            // 
            // lblExpenseName
            // 
            lblExpenseName.AutoSize = true;
            lblExpenseName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExpenseName.ForeColor = Color.FromArgb(100, 83, 78);
            lblExpenseName.Location = new Point(35, 290);
            lblExpenseName.Name = "lblExpenseName";
            lblExpenseName.Size = new Size(112, 20);
            lblExpenseName.TabIndex = 8;
            lblExpenseName.Text = "Expense Name";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(100, 83, 78);
            lblCategory.Location = new Point(225, 290);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(73, 20);
            lblCategory.TabIndex = 10;
            lblCategory.Text = "Category";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(100, 83, 78);
            lblAmount.Location = new Point(385, 290);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(113, 20);
            lblAmount.TabIndex = 12;
            lblAmount.Text = "Amount (AED)";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(100, 83, 78);
            lblDate.Location = new Point(530, 290);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(42, 20);
            lblDate.TabIndex = 14;
            lblDate.Text = "Date";
            // 
            // txtExpenseName
            // 
            txtExpenseName.Font = new Font("Segoe UI", 9F);
            txtExpenseName.Location = new Point(35, 315);
            txtExpenseName.Name = "txtExpenseName";
            txtExpenseName.Size = new Size(175, 27);
            txtExpenseName.TabIndex = 9;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9F);
            cmbCategory.Items.AddRange(new object[] { "Cleanser", "Moisturiser", "Serum", "Sunscreen", "Toner", "Exfoliator", "Face Mask", "Other" });
            cmbCategory.Location = new Point(225, 315);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(145, 28);
            cmbCategory.TabIndex = 11;
            // 
            // numExpenseAmount
            // 
            numExpenseAmount.DecimalPlaces = 2;
            numExpenseAmount.Font = new Font("Segoe UI", 9F);
            numExpenseAmount.Location = new Point(385, 315);
            numExpenseAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numExpenseAmount.Name = "numExpenseAmount";
            numExpenseAmount.Size = new Size(130, 27);
            numExpenseAmount.TabIndex = 13;
            numExpenseAmount.ThousandsSeparator = true;
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Font = new Font("Segoe UI", 9F);
            dtpExpenseDate.Format = DateTimePickerFormat.Short;
            dtpExpenseDate.Location = new Point(530, 315);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(125, 27);
            dtpExpenseDate.TabIndex = 15;
            // 
            // btnAddExpense
            // 
            btnAddExpense.BackColor = Color.FromArgb(173, 125, 125);
            btnAddExpense.FlatAppearance.BorderSize = 0;
            btnAddExpense.FlatStyle = FlatStyle.Flat;
            btnAddExpense.ForeColor = Color.White;
            btnAddExpense.Location = new Point(670, 310);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(110, 32);
            btnAddExpense.TabIndex = 16;
            btnAddExpense.Text = "Add Expense";
            btnAddExpense.UseVisualStyleBackColor = false;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // btnRemoveExpense
            // 
            btnRemoveExpense.BackColor = Color.FromArgb(241, 226, 223);
            btnRemoveExpense.FlatAppearance.BorderSize = 0;
            btnRemoveExpense.FlatStyle = FlatStyle.Flat;
            btnRemoveExpense.ForeColor = Color.FromArgb(100, 83, 78);
            btnRemoveExpense.Location = new Point(640, 370);
            btnRemoveExpense.Name = "btnRemoveExpense";
            btnRemoveExpense.Size = new Size(140, 30);
            btnRemoveExpense.TabIndex = 17;
            btnRemoveExpense.Text = "Remove Selected";
            btnRemoveExpense.UseVisualStyleBackColor = false;
            btnRemoveExpense.Click += btnRemoveExpense_Click;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvExpenses.ColumnHeadersHeight = 29;
            dgvExpenses.Columns.AddRange(new DataGridViewColumn[] { colExpense, colCategory, colAmount, colDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle2;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Location = new Point(35, 410);
            dgvExpenses.MultiSelect = false;
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(745, 210);
            dgvExpenses.TabIndex = 18;
            // 
            // colExpense
            // 
            colExpense.HeaderText = "Expense";
            colExpense.MinimumWidth = 6;
            colExpense.Name = "colExpense";
            colExpense.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Amount (AED)";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 6;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // UCBudgetManager
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(pnlBudget);
            Controls.Add(pnlSpent);
            Controls.Add(pnlRemaining);
            Controls.Add(lblMonthlyBudget);
            Controls.Add(numMonthlyBudget);
            Controls.Add(btnSetBudget);
            Controls.Add(lblExpenseName);
            Controls.Add(txtExpenseName);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblAmount);
            Controls.Add(numExpenseAmount);
            Controls.Add(lblDate);
            Controls.Add(dtpExpenseDate);
            Controls.Add(btnAddExpense);
            Controls.Add(btnRemoveExpense);
            Controls.Add(dgvExpenses);
            Name = "UCBudgetManager";
            Size = new Size(1459, 730);
            pnlBudget.ResumeLayout(false);
            pnlBudget.PerformLayout();
            pnlSpent.ResumeLayout(false);
            pnlSpent.PerformLayout();
            pnlRemaining.ResumeLayout(false);
            pnlRemaining.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMonthlyBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExpenseAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
