
using System;
using System.Windows.Forms;

namespace glowbook
{
    public partial class AddProductForm : Form
    {
        public string ProductNameValue => txtName.Text.Trim();
        public string BrandValue => txtBrand.Text.Trim();
        public string CategoryValue => cmbCategory.Text;
        public decimal PriceValue => numPrice.Value;
        public string SkinTypeValue => cmbSkinType.Text;
        public DateTime PurchaseDateValue => dtpPurchase.Value;
        public DateTime OpeningDateValue => dtpOpening.Value;
        public DateTime ExpiryDateValue => dtpExpiry.Value;
        public string DescriptionValue => txtDescription.Text.Trim();

        public AddProductForm()
        {
            InitializeComponent();

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        // Constructor used when editing an existing product
        public AddProductForm(
            string productName,
            string brand,
            string category,
            decimal price,
            string skinType,
            DateTime purchaseDate,
            DateTime openingDate,
            DateTime expiryDate,
            string description)
        {
            InitializeComponent();

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;

            txtName.Text = productName;
            txtBrand.Text = brand;
            cmbCategory.Text = category;

            if (price >= numPrice.Minimum && price <= numPrice.Maximum)
                numPrice.Value = price;

            cmbSkinType.Text = skinType;

            dtpPurchase.Value = purchaseDate;
            dtpOpening.Value = openingDate;
            dtpExpiry.Value = expiryDate;

            txtDescription.Text = description;

            Text = "Edit Product";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Please enter the product name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtName.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
