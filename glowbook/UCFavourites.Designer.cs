
namespace glowbook
{
    partial class UCFavourites
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblCategory;

        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.ComboBox cmbCategory;

        private System.Windows.Forms.Button btnAddFavourite;
        private System.Windows.Forms.Button btnRemoveFavourite;

        private System.Windows.Forms.DataGridView dgvFavourites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;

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
            lblBrand = new Label();
            lblCategory = new Label();
            txtProductName = new TextBox();
            txtBrand = new TextBox();
            cmbCategory = new ComboBox();
            btnAddFavourite = new Button();
            btnRemoveFavourite = new Button();
            dgvFavourites = new DataGridView();
            colProduct = new DataGridViewTextBoxColumn();
            colBrand = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvFavourites).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(291, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Favourites";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblDescription.Location = new Point(35, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(399, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Keep your favourite skincare products in one place.";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductName.ForeColor = Color.FromArgb(100, 83, 78);
            lblProductName.Location = new Point(35, 125);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(110, 20);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Product Name";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(100, 83, 78);
            lblBrand.Location = new Point(280, 125);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(51, 20);
            lblBrand.TabIndex = 4;
            lblBrand.Text = "Brand";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(100, 83, 78);
            lblCategory.Location = new Point(495, 125);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(73, 20);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Category";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.Location = new Point(35, 150);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(220, 30);
            txtProductName.TabIndex = 3;
            // 
            // txtBrand
            // 
            txtBrand.Font = new Font("Segoe UI", 10F);
            txtBrand.Location = new Point(280, 150);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(190, 30);
            txtBrand.TabIndex = 5;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9F);
            cmbCategory.Items.AddRange(new object[] { "Cleanser", "Moisturiser", "Serum", "Sunscreen", "Toner", "Exfoliator", "Face Mask", "Other" });
            cmbCategory.Location = new Point(495, 150);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(150, 28);
            cmbCategory.TabIndex = 7;
            // 
            // btnAddFavourite
            // 
            btnAddFavourite.BackColor = Color.FromArgb(173, 125, 125);
            btnAddFavourite.FlatAppearance.BorderSize = 0;
            btnAddFavourite.FlatStyle = FlatStyle.Flat;
            btnAddFavourite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddFavourite.ForeColor = Color.White;
            btnAddFavourite.Location = new Point(35, 205);
            btnAddFavourite.Name = "btnAddFavourite";
            btnAddFavourite.Size = new Size(155, 35);
            btnAddFavourite.TabIndex = 8;
            btnAddFavourite.Text = "Add to Favourites";
            btnAddFavourite.UseVisualStyleBackColor = false;
            btnAddFavourite.Click += btnAddFavourite_Click;
            // 
            // btnRemoveFavourite
            // 
            btnRemoveFavourite.BackColor = Color.FromArgb(241, 226, 223);
            btnRemoveFavourite.FlatAppearance.BorderSize = 0;
            btnRemoveFavourite.FlatStyle = FlatStyle.Flat;
            btnRemoveFavourite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveFavourite.ForeColor = Color.FromArgb(100, 83, 78);
            btnRemoveFavourite.Location = new Point(640, 285);
            btnRemoveFavourite.Name = "btnRemoveFavourite";
            btnRemoveFavourite.Size = new Size(140, 32);
            btnRemoveFavourite.TabIndex = 9;
            btnRemoveFavourite.Text = "Remove Selected";
            btnRemoveFavourite.UseVisualStyleBackColor = false;
            btnRemoveFavourite.Click += btnRemoveFavourite_Click;
            // 
            // dgvFavourites
            // 
            dgvFavourites.AllowUserToAddRows = false;
            dgvFavourites.AllowUserToDeleteRows = false;
            dgvFavourites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavourites.BackgroundColor = Color.White;
            dgvFavourites.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvFavourites.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFavourites.ColumnHeadersHeight = 29;
            dgvFavourites.Columns.AddRange(new DataGridViewColumn[] { colProduct, colBrand, colCategory });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvFavourites.DefaultCellStyle = dataGridViewCellStyle2;
            dgvFavourites.EnableHeadersVisualStyles = false;
            dgvFavourites.Location = new Point(35, 325);
            dgvFavourites.MultiSelect = false;
            dgvFavourites.Name = "dgvFavourites";
            dgvFavourites.ReadOnly = true;
            dgvFavourites.RowHeadersVisible = false;
            dgvFavourites.RowHeadersWidth = 51;
            dgvFavourites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavourites.Size = new Size(745, 285);
            dgvFavourites.TabIndex = 10;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product Name";
            colProduct.MinimumWidth = 6;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colBrand
            // 
            colBrand.HeaderText = "Brand";
            colBrand.MinimumWidth = 6;
            colBrand.Name = "colBrand";
            colBrand.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // UCFavourites
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblProductName);
            Controls.Add(txtProductName);
            Controls.Add(lblBrand);
            Controls.Add(txtBrand);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(btnAddFavourite);
            Controls.Add(btnRemoveFavourite);
            Controls.Add(dgvFavourites);
            Name = "UCFavourites";
            Size = new Size(1459, 730);
            ((System.ComponentModel.ISupportInitialize)dgvFavourites).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
