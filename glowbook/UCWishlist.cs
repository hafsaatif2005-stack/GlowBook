
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCWishlist : UserControl
    {
        public UCWishlist()
        {
            InitializeComponent();

            CreateWishlistTable();
            LoadWishlist();
        }

        // Create the Wishlist table if it does not exist
        private void CreateWishlistTable()
        {
            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        CREATE TABLE IF NOT EXISTS GB_Wishlist
                        (
                            WishlistId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ProductName TEXT NOT NULL,
                            Brand TEXT,
                            Category TEXT,
                            PurchaseStatus TEXT DEFAULT 'Not Purchased'
                        );";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not create Wishlist table.\n\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load saved Wishlist products
        private void LoadWishlist()
        {
            dgvWishlist.Rows.Clear();

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT WishlistId, ProductName, Brand,
                               Category, PurchaseStatus
                        FROM GB_Wishlist
                        ORDER BY WishlistId DESC;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int rowIndex = dgvWishlist.Rows.Add(
                                reader["ProductName"].ToString(),
                                reader["Brand"].ToString(),
                                reader["Category"].ToString(),
                                reader["PurchaseStatus"].ToString()
                            );

                            // Store the database ID in the row
                            dgvWishlist.Rows[rowIndex].Tag =
                                Convert.ToInt32(reader["WishlistId"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load Wishlist products.\n\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Add a product to Wishlist
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string product = txtProductName.Text.Trim();
            string brand = txtBrand.Text.Trim();
            string category = cmbCategory.Text;

            if (product == "")
            {
                MessageBox.Show(
                    "Please enter a product name.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_Wishlist
                        (ProductName, Brand, Category, PurchaseStatus)
                        VALUES
                        (@product, @brand, @category, 'Not Purchased');

                        SELECT last_insert_rowid();";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@product", product);
                        command.Parameters.AddWithValue("@brand", brand);
                        command.Parameters.AddWithValue("@category", category);

                        int newId = Convert.ToInt32(
                            command.ExecuteScalar()
                        );

                        int rowIndex = dgvWishlist.Rows.Add(
                            product,
                            brand,
                            category,
                            "Not Purchased"
                        );

                        dgvWishlist.Rows[rowIndex].Tag = newId;
                    }
                }

                txtProductName.Clear();
                txtBrand.Clear();
                cmbCategory.SelectedIndex = 0;

                MessageBox.Show(
                    "Product added to your Wishlist!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add product.\n\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Remove a product from Wishlist
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvWishlist.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a product to remove.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataGridViewRow selectedRow =
                dgvWishlist.SelectedRows[0];

            if (selectedRow.Tag == null)
                return;

            int wishlistId = Convert.ToInt32(selectedRow.Tag);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this product?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        DELETE FROM GB_Wishlist
                        WHERE WishlistId = @id;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", wishlistId);
                        command.ExecuteNonQuery();
                    }
                }

                dgvWishlist.Rows.Remove(selectedRow);

                MessageBox.Show(
                    "Product removed from Wishlist.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not remove product.\n\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Mark a product as purchased
        private void btnPurchased_Click(object sender, EventArgs e)
        {
            if (dgvWishlist.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a product first.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataGridViewRow selectedRow =
                dgvWishlist.SelectedRows[0];

            if (selectedRow.Tag == null)
                return;

            int wishlistId = Convert.ToInt32(selectedRow.Tag);

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE GB_Wishlist
                        SET PurchaseStatus = 'Purchased'
                        WHERE WishlistId = @id;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", wishlistId);
                        command.ExecuteNonQuery();
                    }
                }

                selectedRow.Cells["colStatus"].Value = "Purchased";

                MessageBox.Show(
                    "Product marked as purchased!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update purchase status.\n\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
