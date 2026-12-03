
namespace glowbook
{
    partial class UCMyCollection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDescription = new Label();
            txtSearch = new TextBox();
            btnAddProduct = new Button();
            dgvProducts = new DataGridView();
            btnEdit = new Button();
            btnDelete = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // Title
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(85, 65, 61);
            lblTitle.Location = new Point(35, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "My Collection";

            // Description
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(120, 105, 100);
            lblDescription.Location = new Point(38, 82);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Manage and organise your skincare products.";

            // Search
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(35, 130);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search products by name or brand...";
            txtSearch.Size = new Size(480, 30);

            // Add Product
            btnAddProduct.BackColor = Color.FromArgb(241, 226, 223);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.FromArgb(85, 65, 61);
            btnAddProduct.Location = new Point(600, 130);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(180, 38);
            btnAddProduct.Text = "+ Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Cursor = Cursors.Hand;

            // Products table
            dgvProducts.Location = new Point(35, 205);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(780, 390);
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.GridColor = Color.FromArgb(230, 220, 215);
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Font = new Font("Segoe UI", 9F);

            dgvProducts.Columns.Add("colName", "Product Name");
            dgvProducts.Columns.Add("colBrand", "Brand");
            dgvProducts.Columns.Add("colCategory", "Category");
            dgvProducts.Columns.Add("colPrice", "Price (AED)");
            dgvProducts.Columns.Add("colSkinType", "Skin Type");
            dgvProducts.Columns.Add("colExpiry", "Expiry Date");
            dgvProducts.Columns.Add("colStatus", "Status");

            // Edit button
            btnEdit.BackColor = Color.FromArgb(241, 226, 223);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.ForeColor = Color.FromArgb(85, 65, 61);
            btnEdit.Location = new Point(500, 610);
            btnEdit.Size = new Size(130, 32);
            btnEdit.Name = "btnEdit";
            btnEdit.Text = "Edit Selected";

            // Delete button
            btnDelete.BackColor = Color.FromArgb(241, 226, 223);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.ForeColor = Color.FromArgb(85, 65, 61);
            btnDelete.Location = new Point(645, 610);
            btnDelete.Size = new Size(140, 32);
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete Selected";

            // UserControl
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 242);
            Name = "UCMyCollection";
            Size = new Size(850, 653);

            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(txtSearch);
            Controls.Add(btnAddProduct);
            Controls.Add(dgvProducts);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);

            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblDescription;
        private TextBox txtSearch;
        private Button btnAddProduct;
        private DataGridView dgvProducts;
        private Button btnEdit;
        private Button btnDelete;
    }
}
