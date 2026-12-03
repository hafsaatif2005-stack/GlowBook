
namespace glowbook
{
    partial class UCReports
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.Panel pnlProducts;
        private System.Windows.Forms.Panel pnlExpired;
        private System.Windows.Forms.Panel pnlSpending;

        private System.Windows.Forms.Label lblProductsTitle;
        private System.Windows.Forms.Label lblExpiredTitle;
        private System.Windows.Forms.Label lblSpendingTitle;

        private System.Windows.Forms.Label lblProductsValue;
        private System.Windows.Forms.Label lblExpiredValue;
        private System.Windows.Forms.Label lblSpendingValue;

        private System.Windows.Forms.Label lblRoutineHeading;
        private System.Windows.Forms.Label lblRoutineDescription;
        private System.Windows.Forms.ProgressBar progressRoutine;
        private System.Windows.Forms.Label lblRoutineValue;

        private System.Windows.Forms.Label lblCategoryHeading;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductCount;

        private System.Windows.Forms.Button btnRefresh;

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
            pnlProducts = new Panel();
            lblProductsTitle = new Label();
            lblProductsValue = new Label();
            pnlExpired = new Panel();
            lblExpiredTitle = new Label();
            lblExpiredValue = new Label();
            pnlSpending = new Panel();
            lblSpendingTitle = new Label();
            lblSpendingValue = new Label();
            lblRoutineHeading = new Label();
            lblRoutineDescription = new Label();
            progressRoutine = new ProgressBar();
            lblRoutineValue = new Label();
            lblCategoryHeading = new Label();
            dgvCategories = new DataGridView();
            colCategory = new DataGridViewTextBoxColumn();
            colProductCount = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            pnlProducts.SuspendLayout();
            pnlExpired.SuspendLayout();
            pnlSpending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(171, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reports";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblDescription.Location = new Point(35, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(475, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "View your skincare collection, spending and routine statistics.";
            // 
            // pnlProducts
            // 
            pnlProducts.BackColor = Color.FromArgb(241, 226, 223);
            pnlProducts.Controls.Add(lblProductsTitle);
            pnlProducts.Controls.Add(lblProductsValue);
            pnlProducts.Location = new Point(35, 120);
            pnlProducts.Name = "pnlProducts";
            pnlProducts.Size = new Size(230, 105);
            pnlProducts.TabIndex = 2;
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.Font = new Font("Segoe UI", 10F);
            lblProductsTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblProductsTitle.Location = new Point(18, 17);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(118, 23);
            lblProductsTitle.TabIndex = 0;
            lblProductsTitle.Text = "Total Products";
            // 
            // lblProductsValue
            // 
            lblProductsValue.AutoSize = true;
            lblProductsValue.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblProductsValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblProductsValue.Location = new Point(18, 52);
            lblProductsValue.Name = "lblProductsValue";
            lblProductsValue.Size = new Size(45, 43);
            lblProductsValue.TabIndex = 1;
            lblProductsValue.Text = "0";
            // 
            // pnlExpired
            // 
            pnlExpired.BackColor = Color.FromArgb(246, 235, 229);
            pnlExpired.Controls.Add(lblExpiredTitle);
            pnlExpired.Controls.Add(lblExpiredValue);
            pnlExpired.Location = new Point(300, 120);
            pnlExpired.Name = "pnlExpired";
            pnlExpired.Size = new Size(230, 105);
            pnlExpired.TabIndex = 3;
            // 
            // lblExpiredTitle
            // 
            lblExpiredTitle.AutoSize = true;
            lblExpiredTitle.Font = new Font("Segoe UI", 10F);
            lblExpiredTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblExpiredTitle.Location = new Point(18, 17);
            lblExpiredTitle.Name = "lblExpiredTitle";
            lblExpiredTitle.Size = new Size(138, 23);
            lblExpiredTitle.TabIndex = 0;
            lblExpiredTitle.Text = "Expired Products";
            // 
            // lblExpiredValue
            // 
            lblExpiredValue.AutoSize = true;
            lblExpiredValue.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblExpiredValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblExpiredValue.Location = new Point(18, 52);
            lblExpiredValue.Name = "lblExpiredValue";
            lblExpiredValue.Size = new Size(45, 43);
            lblExpiredValue.TabIndex = 1;
            lblExpiredValue.Text = "0";
            // 
            // pnlSpending
            // 
            pnlSpending.BackColor = Color.FromArgb(235, 228, 218);
            pnlSpending.Controls.Add(lblSpendingTitle);
            pnlSpending.Controls.Add(lblSpendingValue);
            pnlSpending.Location = new Point(565, 120);
            pnlSpending.Name = "pnlSpending";
            pnlSpending.Size = new Size(215, 105);
            pnlSpending.TabIndex = 4;
            // 
            // lblSpendingTitle
            // 
            lblSpendingTitle.AutoSize = true;
            lblSpendingTitle.Font = new Font("Segoe UI", 10F);
            lblSpendingTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblSpendingTitle.Location = new Point(18, 17);
            lblSpendingTitle.Name = "lblSpendingTitle";
            lblSpendingTitle.Size = new Size(123, 23);
            lblSpendingTitle.TabIndex = 0;
            lblSpendingTitle.Text = "Total Spending";
            // 
            // lblSpendingValue
            // 
            lblSpendingValue.AutoSize = true;
            lblSpendingValue.Font = new Font("Georgia", 18F, FontStyle.Bold);
            lblSpendingValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblSpendingValue.Location = new Point(18, 55);
            lblSpendingValue.Name = "lblSpendingValue";
            lblSpendingValue.Size = new Size(166, 35);
            lblSpendingValue.TabIndex = 1;
            lblSpendingValue.Text = "AED 0.00";
            // 
            // lblRoutineHeading
            // 
            lblRoutineHeading.AutoSize = true;
            lblRoutineHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRoutineHeading.ForeColor = Color.FromArgb(100, 83, 78);
            lblRoutineHeading.Location = new Point(35, 265);
            lblRoutineHeading.Name = "lblRoutineHeading";
            lblRoutineHeading.Size = new Size(201, 28);
            lblRoutineHeading.TabIndex = 5;
            lblRoutineHeading.Text = "Routine Completion";
            // 
            // lblRoutineDescription
            // 
            lblRoutineDescription.AutoSize = true;
            lblRoutineDescription.Font = new Font("Segoe UI", 9F);
            lblRoutineDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblRoutineDescription.Location = new Point(35, 295);
            lblRoutineDescription.Name = "lblRoutineDescription";
            lblRoutineDescription.Size = new Size(206, 20);
            lblRoutineDescription.TabIndex = 6;
            lblRoutineDescription.Text = "Your completed routine steps.";
            // 
            // progressRoutine
            // 
            progressRoutine.Location = new Point(35, 330);
            progressRoutine.Name = "progressRoutine";
            progressRoutine.Size = new Size(470, 25);
            progressRoutine.Style = ProgressBarStyle.Continuous;
            progressRoutine.TabIndex = 7;
            // 
            // lblRoutineValue
            // 
            lblRoutineValue.AutoSize = true;
            lblRoutineValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRoutineValue.ForeColor = Color.FromArgb(100, 83, 78);
            lblRoutineValue.Location = new Point(525, 330);
            lblRoutineValue.Name = "lblRoutineValue";
            lblRoutineValue.Size = new Size(39, 25);
            lblRoutineValue.TabIndex = 8;
            lblRoutineValue.Text = "0%";
            // 
            // lblCategoryHeading
            // 
            lblCategoryHeading.AutoSize = true;
            lblCategoryHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCategoryHeading.ForeColor = Color.FromArgb(100, 83, 78);
            lblCategoryHeading.Location = new Point(35, 395);
            lblCategoryHeading.Name = "lblCategoryHeading";
            lblCategoryHeading.Size = new Size(216, 28);
            lblCategoryHeading.TabIndex = 9;
            lblCategoryHeading.Text = "Products by Category";
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCategories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCategories.ColumnHeadersHeight = 29;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategory, colProductCount });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCategories.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.Location = new Point(35, 430);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(745, 155);
            dgvCategories.TabIndex = 10;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colProductCount
            // 
            colProductCount.HeaderText = "Number of Products";
            colProductCount.MinimumWidth = 6;
            colProductCount.Name = "colProductCount";
            colProductCount.ReadOnly = true;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(173, 125, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(640, 600);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 32);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "Refresh Reports";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // UCReports
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(pnlProducts);
            Controls.Add(pnlExpired);
            Controls.Add(pnlSpending);
            Controls.Add(lblRoutineHeading);
            Controls.Add(lblRoutineDescription);
            Controls.Add(progressRoutine);
            Controls.Add(lblRoutineValue);
            Controls.Add(lblCategoryHeading);
            Controls.Add(dgvCategories);
            Controls.Add(btnRefresh);
            Name = "UCReports";
            Size = new Size(1459, 730);
            pnlProducts.ResumeLayout(false);
            pnlProducts.PerformLayout();
            pnlExpired.ResumeLayout(false);
            pnlExpired.PerformLayout();
            pnlSpending.ResumeLayout(false);
            pnlSpending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
