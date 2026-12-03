
namespace glowbook
{
    partial class AddProductForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle, lblSubtitle;
        private System.Windows.Forms.Label lblName, lblBrand, lblCategory;
        private System.Windows.Forms.Label lblPrice, lblPurchase, lblOpening;
        private System.Windows.Forms.Label lblExpiry, lblSkinType, lblDescription;

        private System.Windows.Forms.TextBox txtName, txtBrand, txtDescription;
        private System.Windows.Forms.ComboBox cmbCategory, cmbSkinType;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.DateTimePicker dtpPurchase, dtpOpening, dtpExpiry;
        private System.Windows.Forms.Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblName = new Label();
            lblBrand = new Label();
            lblCategory = new Label();
            lblPrice = new Label();
            lblPurchase = new Label();
            lblOpening = new Label();
            lblExpiry = new Label();
            lblSkinType = new Label();
            lblDescription = new Label();
            txtName = new TextBox();
            txtBrand = new TextBox();
            txtDescription = new TextBox();
            cmbCategory = new ComboBox();
            cmbSkinType = new ComboBox();
            numPrice = new NumericUpDown();
            dtpPurchase = new DateTimePicker();
            dtpOpening = new DateTimePicker();
            dtpExpiry = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(85, 65, 61);
            lblTitle.Location = new Point(40, 33);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(353, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Product";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(120, 105, 100);
            lblSubtitle.Location = new Point(43, 93);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(297, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter the details of your skincare product.";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(85, 65, 61);
            lblName.Location = new Point(46, 167);
            lblName.Name = "lblName";
            lblName.Size = new Size(120, 21);
            lblName.TabIndex = 2;
            lblName.Text = "Product Name";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(85, 65, 61);
            lblBrand.Location = new Point(46, 231);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(55, 21);
            lblBrand.TabIndex = 3;
            lblBrand.Text = "Brand";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(85, 65, 61);
            lblCategory.Location = new Point(46, 295);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(80, 21);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(85, 65, 61);
            lblPrice.Location = new Point(46, 359);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(96, 21);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Price (AED)";
            // 
            // lblPurchase
            // 
            lblPurchase.AutoSize = true;
            lblPurchase.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPurchase.ForeColor = Color.FromArgb(85, 65, 61);
            lblPurchase.Location = new Point(46, 423);
            lblPurchase.Name = "lblPurchase";
            lblPurchase.Size = new Size(119, 21);
            lblPurchase.TabIndex = 6;
            lblPurchase.Text = "Purchase Date";
            // 
            // lblOpening
            // 
            lblOpening.AutoSize = true;
            lblOpening.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOpening.ForeColor = Color.FromArgb(85, 65, 61);
            lblOpening.Location = new Point(46, 487);
            lblOpening.Name = "lblOpening";
            lblOpening.Size = new Size(116, 21);
            lblOpening.TabIndex = 7;
            lblOpening.Text = "Opening Date";
            // 
            // lblExpiry
            // 
            lblExpiry.AutoSize = true;
            lblExpiry.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblExpiry.ForeColor = Color.FromArgb(85, 65, 61);
            lblExpiry.Location = new Point(46, 551);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new Size(99, 21);
            lblExpiry.TabIndex = 8;
            lblExpiry.Text = "Expiry Date";
            // 
            // lblSkinType
            // 
            lblSkinType.AutoSize = true;
            lblSkinType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSkinType.ForeColor = Color.FromArgb(85, 65, 61);
            lblSkinType.Location = new Point(46, 615);
            lblSkinType.Name = "lblSkinType";
            lblSkinType.Size = new Size(83, 21);
            lblSkinType.TabIndex = 9;
            lblSkinType.Text = "Skin Type";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(85, 65, 61);
            lblDescription.Location = new Point(46, 685);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(98, 21);
            lblDescription.TabIndex = 10;
            lblDescription.Text = "Description";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.Location = new Point(206, 153);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(422, 29);
            txtName.TabIndex = 11;
            // 
            // txtBrand
            // 
            txtBrand.Font = new Font("Segoe UI", 9.5F);
            txtBrand.Location = new Point(206, 217);
            txtBrand.Margin = new Padding(3, 4, 3, 4);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(422, 29);
            txtBrand.TabIndex = 12;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(206, 672);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(422, 99);
            txtDescription.TabIndex = 13;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.Items.AddRange(new object[] { "Cleanser", "Moisturiser", "Serum", "Sunscreen", "Toner", "Exfoliator", "Face Mask", "Other" });
            cmbCategory.Location = new Point(206, 281);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(422, 29);
            cmbCategory.TabIndex = 14;
            // 
            // cmbSkinType
            // 
            cmbSkinType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSkinType.Font = new Font("Segoe UI", 9.5F);
            cmbSkinType.Items.AddRange(new object[] { "All Skin Types", "Oily", "Dry", "Combination", "Sensitive", "Normal" });
            cmbSkinType.Location = new Point(206, 601);
            cmbSkinType.Margin = new Padding(3, 4, 3, 4);
            cmbSkinType.Name = "cmbSkinType";
            cmbSkinType.Size = new Size(422, 29);
            cmbSkinType.TabIndex = 15;
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Font = new Font("Segoe UI", 9.5F);
            numPrice.Location = new Point(206, 345);
            numPrice.Margin = new Padding(3, 4, 3, 4);
            numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(423, 29);
            numPrice.TabIndex = 16;
            // 
            // dtpPurchase
            // 
            dtpPurchase.Format = DateTimePickerFormat.Short;
            dtpPurchase.Location = new Point(206, 409);
            dtpPurchase.Margin = new Padding(3, 4, 3, 4);
            dtpPurchase.Name = "dtpPurchase";
            dtpPurchase.Size = new Size(422, 27);
            dtpPurchase.TabIndex = 17;
            // 
            // dtpOpening
            // 
            dtpOpening.Format = DateTimePickerFormat.Short;
            dtpOpening.Location = new Point(206, 473);
            dtpOpening.Margin = new Padding(3, 4, 3, 4);
            dtpOpening.Name = "dtpOpening";
            dtpOpening.Size = new Size(422, 27);
            dtpOpening.TabIndex = 18;
            // 
            // dtpExpiry
            // 
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(206, 537);
            dtpExpiry.Margin = new Padding(3, 4, 3, 4);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(422, 27);
            dtpExpiry.TabIndex = 19;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(241, 226, 223);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.FromArgb(85, 65, 61);
            btnSave.Location = new Point(366, 827);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(131, 51);
            btnSave.TabIndex = 20;
            btnSave.Text = "Save Product";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(241, 226, 223);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(85, 65, 61);
            btnCancel.Location = new Point(514, 827);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 51);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 242);
            ClientSize = new Size(790, 920);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblName);
            Controls.Add(lblBrand);
            Controls.Add(lblCategory);
            Controls.Add(lblPrice);
            Controls.Add(lblPurchase);
            Controls.Add(lblOpening);
            Controls.Add(lblExpiry);
            Controls.Add(lblSkinType);
            Controls.Add(lblDescription);
            Controls.Add(txtName);
            Controls.Add(txtBrand);
            Controls.Add(txtDescription);
            Controls.Add(cmbCategory);
            Controls.Add(cmbSkinType);
            Controls.Add(numPrice);
            Controls.Add(dtpPurchase);
            Controls.Add(dtpOpening);
            Controls.Add(dtpExpiry);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "AddProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Product";
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
