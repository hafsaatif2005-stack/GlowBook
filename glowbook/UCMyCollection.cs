
using System;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace glowbook
{
    public partial class UCMyCollection : UserControl
    {
        public UCMyCollection()
        {
            InitializeComponent();

            btnAddProduct.Click += BtnAddProduct_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            LoadProducts();
        }

        // LOAD PRODUCTS
        private void LoadProducts(string search = "")
        {
            try
            {
                dgvProducts.Rows.Clear();

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ProductId, ProductName, Brand, Category,
                               Price, SkinType, ExpiryDate
                        FROM Products
                        WHERE ProductName LIKE @search
                           OR Brand LIKE @search
                        ORDER BY ProductName";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + search + "%");

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productId = reader.GetInt32(0);

                                string name = reader.GetString(1);
                                string brand = reader.IsDBNull(2) ? "" : reader.GetString(2);
                                string category = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                decimal price = Convert.ToDecimal(reader.GetValue(4));
                                string skinType = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                string expiry = reader.IsDBNull(6) ? "" : reader.GetString(6);

                                string status = GetExpiryStatus(expiry);

                                int rowIndex = dgvProducts.Rows.Add(
                                    name,
                                    brand,
                                    category,
                                    price.ToString("0.00"),
                                    skinType,
                                    expiry,
                                    status
                                );

                                dgvProducts.Rows[rowIndex].Tag = productId;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading products: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CHECK EXPIRY STATUS
        private string GetExpiryStatus(string expiryDate)
        {
            if (!DateTime.TryParse(expiryDate, out DateTime expiry))
                return "Unknown";

            if (expiry.Date < DateTime.Today)
                return "Expired";

            if (expiry.Date <= DateTime.Today.AddDays(30))
                return "Expiring Soon";

            return "Active";
        }

        // ADD PRODUCT
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            using (AddProductForm addForm = new AddProductForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var connection = DatabaseHelper.GetConnection())
                        {
                            connection.Open();

                            string query = @"
                                INSERT INTO Products
                                (ProductName, Brand, Category, Price, SkinType,
                                 PurchaseDate, OpeningDate, ExpiryDate, Description)
                                VALUES
                                (@name, @brand, @category, @price, @skinType,
                                 @purchase, @opening, @expiry, @description)";

                            using (var command = new SqliteCommand(query, connection))
                            {
                                AddProductParameters(command, addForm);
                                command.ExecuteNonQuery();
                            }
                        }

                        LoadProducts(txtSearch.Text.Trim());

                        MessageBox.Show(
                            "Product added successfully!",
                            "GlowBook",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding product: " + ex.Message);
                    }
                }
            }
        }

        // PRODUCT PARAMETERS
        private void AddProductParameters(SqliteCommand command, AddProductForm form)
        {
            command.Parameters.AddWithValue("@name", form.ProductNameValue);
            command.Parameters.AddWithValue("@brand", form.BrandValue);
            command.Parameters.AddWithValue("@category", form.CategoryValue);
            command.Parameters.AddWithValue("@price", (double)form.PriceValue);
            command.Parameters.AddWithValue("@skinType", form.SkinTypeValue);
            command.Parameters.AddWithValue("@purchase", form.PurchaseDateValue.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@opening", form.OpeningDateValue.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@expiry", form.ExpiryDateValue.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@description", form.DescriptionValue);
        }

        // EDIT PRODUCT
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a product to edit.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int productId = Convert.ToInt32(
                dgvProducts.SelectedRows[0].Tag
            );

            try
            {
                string name = "";
                string brand = "";
                string category = "";
                decimal price = 0;
                string skinType = "";
                DateTime purchase = DateTime.Today;
                DateTime opening = DateTime.Today;
                DateTime expiry = DateTime.Today;
                string description = "";

                // Read the product details first.
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ProductName, Brand, Category, Price, SkinType,
                               PurchaseDate, OpeningDate, ExpiryDate, Description
                        FROM Products
                        WHERE ProductId = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", productId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Product not found.");
                                return;
                            }

                            name = reader.GetString(0);
                            brand = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            category = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            price = Convert.ToDecimal(reader.GetValue(3));
                            skinType = reader.IsDBNull(4) ? "" : reader.GetString(4);

                            purchase = ReadDate(reader, 5);
                            opening = ReadDate(reader, 6);
                            expiry = ReadDate(reader, 7);

                            description = reader.IsDBNull(8) ? "" : reader.GetString(8);
                        }
                    }
                }

                // Reader and connection are now closed.
                using (AddProductForm editForm = new AddProductForm(
                    name, brand, category, price, skinType,
                    purchase, opening, expiry, description))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        UpdateProduct(productId, editForm);

                        LoadProducts(txtSearch.Text.Trim());

                        MessageBox.Show(
                            "Product updated successfully!",
                            "GlowBook",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error editing product: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // UPDATE PRODUCT IN DATABASE
        private void UpdateProduct(int productId, AddProductForm form)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Products
                    SET ProductName = @name,
                        Brand = @brand,
                        Category = @category,
                        Price = @price,
                        SkinType = @skinType,
                        PurchaseDate = @purchase,
                        OpeningDate = @opening,
                        ExpiryDate = @expiry,
                        Description = @description
                    WHERE ProductId = @id";

                using (var command = new SqliteCommand(query, connection))
                {
                    AddProductParameters(command, form);
                    command.Parameters.AddWithValue("@id", productId);

                    command.ExecuteNonQuery();
                }
            }
        }

        // READ DATE FROM DATABASE
        private DateTime ReadDate(SqliteDataReader reader, int index)
        {
            if (reader.IsDBNull(index))
                return DateTime.Today;

            if (DateTime.TryParse(reader.GetString(index), out DateTime date))
                return date;

            return DateTime.Today;
        }

        // DELETE PRODUCT
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int productId = Convert.ToInt32(
                dgvProducts.SelectedRows[0].Tag
            );

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM Products WHERE ProductId = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", productId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadProducts(txtSearch.Text.Trim());

                MessageBox.Show(
                    "Product deleted successfully!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message);
            }
        }

        // SEARCH PRODUCTS
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }
    }
}
