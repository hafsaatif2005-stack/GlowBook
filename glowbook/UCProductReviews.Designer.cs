
namespace glowbook
{
    partial class UCProductReviews
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblReview;
        private System.Windows.Forms.Label lblDate;

        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.NumericUpDown numRating;
        private System.Windows.Forms.TextBox txtReview;
        private System.Windows.Forms.DateTimePicker dtpReviewDate;

        private System.Windows.Forms.Button btnAddReview;
        private System.Windows.Forms.Button btnDeleteReview;

        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRating;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReview;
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
            lblProductName = new Label();
            lblRating = new Label();
            lblReview = new Label();
            lblDate = new Label();
            txtProductName = new TextBox();
            numRating = new NumericUpDown();
            txtReview = new TextBox();
            dtpReviewDate = new DateTimePicker();
            btnAddReview = new Button();
            btnDeleteReview = new Button();
            dgvReviews = new DataGridView();
            colProduct = new DataGridViewTextBoxColumn();
            colRating = new DataGridViewTextBoxColumn();
            colReview = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numRating).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(339, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Product Reviews";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblDescription.Location = new Point(35, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(495, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Rate your skincare products and keep track of your experiences.";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductName.ForeColor = Color.FromArgb(100, 83, 78);
            lblProductName.Location = new Point(35, 120);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(110, 20);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Product Name";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRating.ForeColor = Color.FromArgb(100, 83, 78);
            lblRating.Location = new Point(320, 120);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(97, 20);
            lblRating.TabIndex = 4;
            lblRating.Text = "Rating (1–5)";
            // 
            // lblReview
            // 
            lblReview.AutoSize = true;
            lblReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReview.ForeColor = Color.FromArgb(100, 83, 78);
            lblReview.Location = new Point(35, 195);
            lblReview.Name = "lblReview";
            lblReview.Size = new Size(95, 20);
            lblReview.TabIndex = 8;
            lblReview.Text = "Your Review";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(100, 83, 78);
            lblDate.Location = new Point(465, 120);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(96, 20);
            lblDate.TabIndex = 6;
            lblDate.Text = "Review Date";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.Location = new Point(35, 145);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(260, 30);
            txtProductName.TabIndex = 3;
            // 
            // numRating
            // 
            numRating.Font = new Font("Segoe UI", 10F);
            numRating.Location = new Point(320, 145);
            numRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRating.Name = "numRating";
            numRating.Size = new Size(120, 30);
            numRating.TabIndex = 5;
            numRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // txtReview
            // 
            txtReview.Font = new Font("Segoe UI", 10F);
            txtReview.Location = new Point(35, 220);
            txtReview.Multiline = true;
            txtReview.Name = "txtReview";
            txtReview.ScrollBars = ScrollBars.Vertical;
            txtReview.Size = new Size(745, 85);
            txtReview.TabIndex = 9;
            // 
            // dtpReviewDate
            // 
            dtpReviewDate.Font = new Font("Segoe UI", 9F);
            dtpReviewDate.Format = DateTimePickerFormat.Short;
            dtpReviewDate.Location = new Point(465, 145);
            dtpReviewDate.Name = "dtpReviewDate";
            dtpReviewDate.Size = new Size(170, 27);
            dtpReviewDate.TabIndex = 7;
            // 
            // btnAddReview
            // 
            btnAddReview.BackColor = Color.FromArgb(173, 125, 125);
            btnAddReview.FlatAppearance.BorderSize = 0;
            btnAddReview.FlatStyle = FlatStyle.Flat;
            btnAddReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddReview.ForeColor = Color.White;
            btnAddReview.Location = new Point(35, 325);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(125, 35);
            btnAddReview.TabIndex = 10;
            btnAddReview.Text = "Add Review";
            btnAddReview.UseVisualStyleBackColor = false;
            btnAddReview.Click += btnAddReview_Click;
            // 
            // btnDeleteReview
            // 
            btnDeleteReview.BackColor = Color.FromArgb(241, 226, 223);
            btnDeleteReview.FlatAppearance.BorderSize = 0;
            btnDeleteReview.FlatStyle = FlatStyle.Flat;
            btnDeleteReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteReview.ForeColor = Color.FromArgb(100, 83, 78);
            btnDeleteReview.Location = new Point(640, 375);
            btnDeleteReview.Name = "btnDeleteReview";
            btnDeleteReview.Size = new Size(140, 32);
            btnDeleteReview.TabIndex = 11;
            btnDeleteReview.Text = "Delete Selected";
            btnDeleteReview.UseVisualStyleBackColor = false;
            btnDeleteReview.Click += btnDeleteReview_Click;
            // 
            // dgvReviews
            // 
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.BackgroundColor = Color.White;
            dgvReviews.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReviews.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReviews.ColumnHeadersHeight = 29;
            dgvReviews.Columns.AddRange(new DataGridViewColumn[] { colProduct, colRating, colReview, colDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReviews.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReviews.EnableHeadersVisualStyles = false;
            dgvReviews.Location = new Point(35, 415);
            dgvReviews.MultiSelect = false;
            dgvReviews.Name = "dgvReviews";
            dgvReviews.ReadOnly = true;
            dgvReviews.RowHeadersVisible = false;
            dgvReviews.RowHeadersWidth = 51;
            dgvReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReviews.Size = new Size(745, 205);
            dgvReviews.TabIndex = 12;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product";
            colProduct.MinimumWidth = 6;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colRating
            // 
            colRating.HeaderText = "Rating";
            colRating.MinimumWidth = 6;
            colRating.Name = "colRating";
            colRating.ReadOnly = true;
            // 
            // colReview
            // 
            colReview.HeaderText = "Review";
            colReview.MinimumWidth = 6;
            colReview.Name = "colReview";
            colReview.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 6;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // UCProductReviews
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblProductName);
            Controls.Add(txtProductName);
            Controls.Add(lblRating);
            Controls.Add(numRating);
            Controls.Add(lblDate);
            Controls.Add(dtpReviewDate);
            Controls.Add(lblReview);
            Controls.Add(txtReview);
            Controls.Add(btnAddReview);
            Controls.Add(btnDeleteReview);
            Controls.Add(dgvReviews);
            Name = "UCProductReviews";
            Size = new Size(1459, 730);
            ((System.ComponentModel.ISupportInitialize)numRating).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
