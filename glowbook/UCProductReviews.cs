
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCProductReviews : UserControl
    {
        public UCProductReviews()
        {
            InitializeComponent();

            CreateReviewsTable();
            LoadReviews();
        }

        // Create the Product Reviews table in SQLite
        private void CreateReviewsTable()
        {
            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        CREATE TABLE IF NOT EXISTS GB_ProductReviews
                        (
                            ReviewId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ProductName TEXT NOT NULL,
                            Rating INTEGER NOT NULL,
                            Review TEXT NOT NULL,
                            ReviewDate TEXT NOT NULL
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
                    "Could not create the reviews table.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load saved reviews from SQLite
        private void LoadReviews()
        {
            dgvReviews.Rows.Clear();

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ReviewId, ProductName, Rating, Review, ReviewDate
                        FROM GB_ProductReviews
                        ORDER BY ReviewDate DESC, ReviewId DESC;";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int reviewId = Convert.ToInt32(reader["ReviewId"]);
                            string productName = reader["ProductName"].ToString();
                            int rating = Convert.ToInt32(reader["Rating"]);
                            string review = reader["Review"].ToString();

                            DateTime reviewDate;

                            DateTime.TryParse(
                                reader["ReviewDate"].ToString(),
                                out reviewDate
                            );

                            int rowIndex = dgvReviews.Rows.Add(
                                productName,
                                rating + "/5",
                                review,
                                reviewDate.ToString("dd MMM yyyy")
                            );

                            dgvReviews.Rows[rowIndex].Tag = reviewId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load product reviews.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Add a new review
        private void btnAddReview_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            string review = txtReview.Text.Trim();
            int rating = Convert.ToInt32(numRating.Value);
            DateTime reviewDate = dtpReviewDate.Value.Date;

            if (productName == "")
            {
                MessageBox.Show("Please enter the product name.");
                txtProductName.Focus();
                return;
            }

            if (review == "")
            {
                MessageBox.Show("Please write a review.");
                txtReview.Focus();
                return;
            }

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_ProductReviews
                        (ProductName, Rating, Review, ReviewDate)
                        VALUES
                        (@ProductName, @Rating, @Review, @ReviewDate);

                        SELECT last_insert_rowid();";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.Parameters.AddWithValue("@Rating", rating);
                        command.Parameters.AddWithValue("@Review", review);
                        command.Parameters.AddWithValue(
                            "@ReviewDate",
                            reviewDate.ToString("yyyy-MM-dd")
                        );

                        int reviewId = Convert.ToInt32(command.ExecuteScalar());

                        int rowIndex = dgvReviews.Rows.Add(
                            productName,
                            rating + "/5",
                            review,
                            reviewDate.ToString("dd MMM yyyy")
                        );

                        dgvReviews.Rows[rowIndex].Tag = reviewId;
                    }
                }

                txtProductName.Clear();
                txtReview.Clear();
                numRating.Value = 5;
                dtpReviewDate.Value = DateTime.Today;

                MessageBox.Show(
                    "Your review has been saved successfully!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save your review.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Delete a selected review
        private void btnDeleteReview_Click(object sender, EventArgs e)
        {
            if (dgvReviews.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a review to delete.");
                return;
            }

            DataGridViewRow selectedRow = dgvReviews.SelectedRows[0];

            if (selectedRow.Tag == null)
            {
                MessageBox.Show("Could not identify the selected review.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this review?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int reviewId = Convert.ToInt32(selectedRow.Tag);

                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        DELETE FROM GB_ProductReviews
                        WHERE ReviewId = @ReviewId;";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReviewId", reviewId);
                        command.ExecuteNonQuery();
                    }
                }

                dgvReviews.Rows.Remove(selectedRow);

                MessageBox.Show(
                    "Review deleted successfully.",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete the review.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
