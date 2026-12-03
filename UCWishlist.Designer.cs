
namespace glowbook
{
    partial class UCWishlist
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

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnPurchased;

        private System.Windows.Forms.DataGridView dgvWishlist;

        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();

            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnPurchased = new System.Windows.Forms.Button();

            this.dgvWishlist = new System.Windows.Forms.DataGridView();

            this.colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dgvWishlist)).BeginInit();
            this.SuspendLayout();

            // TITLE
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblTitle.Location = new System.Drawing.Point(35, 25);
            this.lblTitle.Text = "My Wishlist";

            // DESCRIPTION
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblDescription.Location = new System.Drawing.Point(38, 70);
            this.lblDescription.Text = "Keep track of the skincare products you want to buy.";

            // PRODUCT NAME LABEL
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProductName.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblProductName.Location = new System.Drawing.Point(35, 130);
            this.lblProductName.Text = "Product Name";

            // PRODUCT NAME TEXTBOX
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductName.Location = new System.Drawing.Point(35, 160);
            this.txtProductName.Size = new System.Drawing.Size(190, 30);

            // BRAND LABEL
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblBrand.Location = new System.Drawing.Point(250, 130);
            this.lblBrand.Text = "Brand";

            // BRAND TEXTBOX
            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBrand.Location = new System.Drawing.Point(250, 160);
            this.txtBrand.Size = new System.Drawing.Size(150, 30);

            // CATEGORY LABEL
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblCategory.Location = new System.Drawing.Point(420, 130);
            this.lblCategory.Text = "Category";

            // CATEGORY COMBOBOX
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.Items.AddRange(new object[] {
                "Cleanser",
                "Moisturiser",
                "Serum",
                "Sunscreen",
                "Toner",
                "Exfoliator",
                "Face Mask",
                "Other"
            });
            this.cmbCategory.Location = new System.Drawing.Point(420, 160);
            this.cmbCategory.Size = new System.Drawing.Size(170, 30);
            this.cmbCategory.SelectedIndex = 0;

            // ADD BUTTON
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(173, 125, 125);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(610, 155);
            this.btnAdd.Size = new System.Drawing.Size(125, 38);
            this.btnAdd.Text = "Add Product";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // DATAGRIDVIEW
            this.dgvWishlist.AllowUserToAddRows = false;
            this.dgvWishlist.AllowUserToDeleteRows = false;
            this.dgvWishlist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWishlist.BackgroundColor = System.Drawing.Color.White;
            this.dgvWishlist.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWishlist.ColumnHeadersHeight = 42;
            this.dgvWishlist.EnableHeadersVisualStyles = false;
            this.dgvWishlist.Location = new System.Drawing.Point(35, 230);
            this.dgvWishlist.ReadOnly = true;
            this.dgvWishlist.RowHeadersVisible = false;
            this.dgvWishlist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWishlist.MultiSelect = false;
            this.dgvWishlist.Size = new System.Drawing.Size(700, 300);

            this.dgvWishlist.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(241, 226, 223);
            this.dgvWishlist.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.FromArgb(100, 83, 78);
            this.dgvWishlist.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.dgvWishlist.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.dgvWishlist.DefaultCellStyle.ForeColor =
                System.Drawing.Color.FromArgb(100, 83, 78);
            this.dgvWishlist.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(241, 226, 223);
            this.dgvWishlist.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(100, 83, 78);

            // COLUMNS
            this.colProduct.HeaderText = "Product Name";
            this.colProduct.Name = "colProduct";

            this.colBrand.HeaderText = "Brand";
            this.colBrand.Name = "colBrand";

            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";

            this.colStatus.HeaderText = "Purchase Status";
            this.colStatus.Name = "colStatus";

            this.dgvWishlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colProduct,
                this.colBrand,
                this.colCategory,
                this.colStatus
            });

            // REMOVE BUTTON
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(241, 226, 223);
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.btnRemove.Location = new System.Drawing.Point(35, 550);
            this.btnRemove.Size = new System.Drawing.Size(145, 38);
            this.btnRemove.Text = "Remove Product";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            // PURCHASED BUTTON
            this.btnPurchased.BackColor = System.Drawing.Color.FromArgb(173, 125, 125);
            this.btnPurchased.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchased.FlatAppearance.BorderSize = 0;
            this.btnPurchased.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPurchased.ForeColor = System.Drawing.Color.White;
            this.btnPurchased.Location = new System.Drawing.Point(195, 550);
            this.btnPurchased.Size = new System.Drawing.Size(160, 38);
            this.btnPurchased.Text = "Mark as Purchased";
            this.btnPurchased.UseVisualStyleBackColor = false;
            this.btnPurchased.Click += new System.EventHandler(this.btnPurchased_Click);

            // USER CONTROL
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 246, 242);

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvWishlist);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnPurchased);

            this.Name = "UCWishlist";
            this.Size = new System.Drawing.Size(832, 653);

            ((System.ComponentModel.ISupportInitialize)(this.dgvWishlist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
