
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCFavourites : UserControl
    {
        public UCFavourites()
        {
            InitializeComponent();

            cmbCategory.SelectedIndex = 0;

            CreateFavouritesTable();
            LoadFavourites();
        }

        // Create the Favourites table
        private void CreateFavouritesTable()
        {
            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        CREATE TABLE IF NOT EXISTS GB_Favourites
                        (
                            FavouriteId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ProductName TEXT NOT NULL,
                            Brand TEXT,
                            Category TEXT
                        );";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not create the favourites table.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load saved favourites
        private void LoadFavourites()
        {
            dgvFavourites.Rows.Clear();

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT FavouriteId, ProductName, Brand, Category
                        FROM GB_Favourites
                        ORDER BY FavouriteId DESC;";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int favouriteId = Convert.ToInt32(reader["FavouriteId"]);

                            int rowIndex = dgvFavourites.Rows.Add(
                                reader["ProductName"].ToString(),
                                reader["Brand"].ToString(),
                                reader["Category"].ToString()
                            );

                            dgvFavourites.Rows[rowIndex].Tag = favouriteId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load favourites.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Add a favourite product
        private void btnAddFavourite_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            string brand = txtBrand.Text.Trim();
            string category = cmbCategory.Text;

            if (productName == "")
            {
                MessageBox.Show("Please enter the product name.");
                txtProductName.Focus();
                return;
            }

            // Check for duplicate product names
            foreach (DataGridViewRow row in dgvFavourites.Rows)
            {
                if (row.Cells["colProduct"].Value != null &&
                    row.Cells["colProduct"].Value.ToString().Equals(
                        productName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This product is already in your favourites.");
                    return;
                }
            }

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_Favourites
                        (ProductName, Brand, Category)
                        VALUES
                        (@ProductName, @Brand, @Category);

                        SELECT last_insert_rowid();";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.Parameters.AddWithValue("@Brand", brand);
                        command.Parameters.AddWithValue("@Category", category);

                        int favouriteId = Convert.ToInt32(command.ExecuteScalar());

                        int rowIndex = dgvFavourites.Rows.Add(
                            productName,
                            brand,
                            category
                        );

                        dgvFavourites.Rows[rowIndex].Tag = favouriteId;
                    }
                }

                txtProductName.Clear();
                txtBrand.Clear();
                cmbCategory.SelectedIndex = 0;

                MessageBox.Show(
                    "Product added to favourites!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save this favourite.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Remove a favourite product
        private void btnRemoveFavourite_Click(object sender, EventArgs e)
        {
            if (dgvFavourites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a favourite product to remove.");
                return;
            }

            DataGridViewRow selectedRow = dgvFavourites.SelectedRows[0];

            if (selectedRow.Tag == null)
            {
                MessageBox.Show("Could not identify the selected favourite.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this product from favourites?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int favouriteId = Convert.ToInt32(selectedRow.Tag);

                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        DELETE FROM GB_Favourites
                        WHERE FavouriteId = @FavouriteId;";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FavouriteId", favouriteId);
                        command.ExecuteNonQuery();
                    }
                }

                dgvFavourites.Rows.Remove(selectedRow);

                MessageBox.Show(
                    "Product removed from favourites.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not remove this favourite.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
