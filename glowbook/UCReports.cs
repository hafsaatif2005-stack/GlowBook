
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCReports : UserControl
    {
        public UCReports()
        {
            InitializeComponent();
            RefreshReports();
        }

        // Check whether a database table exists
        private bool TableExists(SqliteConnection connection, string tableName)
        {
            string query = @"
                SELECT COUNT(*)
                FROM sqlite_master
                WHERE type = 'table' AND name = @TableName;";

            using (SqliteCommand command = new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TableName", tableName);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        // Refresh all report information
        private void RefreshReports()
        {
            LoadProductStatistics();
            LoadSpendingStatistics();
            LoadRoutineStatistics();
            LoadCategoryStatistics();
        }

        // Total products and expired products
        private void LoadProductStatistics()
        {
            int totalProducts = 0;
            int expiredProducts = 0;

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (TableExists(connection, "Products"))
                    {
                        string query = @"
                            SELECT ProductId, ExpiryDate
                            FROM Products;";

                        using (SqliteCommand command = new SqliteCommand(query, connection))
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                totalProducts++;

                                string expiryText = Convert.ToString(
                                    reader["ExpiryDate"]
                                );

                                DateTime expiryDate;

                                if (DateTime.TryParse(expiryText, out expiryDate))
                                {
                                    if (expiryDate.Date < DateTime.Today)
                                    {
                                        expiredProducts++;
                                    }
                                }
                            }
                        }
                    }
                }

                lblProductsValue.Text = totalProducts.ToString();
                lblExpiredValue.Text = expiredProducts.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load product statistics.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Total spending from Budget Manager
        private void LoadSpendingStatistics()
        {
            decimal totalSpending = 0;

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (TableExists(connection, "GB_BudgetManagerExpenses"))
                    {
                        string query = @"
                            SELECT IFNULL(SUM(Amount), 0)
                            FROM GB_BudgetManagerExpenses;";

                        using (SqliteCommand command = new SqliteCommand(query, connection))
                        {
                            totalSpending = Convert.ToDecimal(
                                command.ExecuteScalar()
                            );
                        }
                    }
                }

                lblSpendingValue.Text = "AED " + totalSpending.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load spending statistics.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Today's routine completion progress
        private void LoadRoutineStatistics()
        {
            int totalSteps = 0;
            int completedSteps = 0;

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (TableExists(connection, "GB_RoutineTrackerProgress"))
                    {
                        string query = @"
                            SELECT
                                COUNT(*) AS TotalSteps,
                                IFNULL(SUM(
                                    CASE WHEN Completed = 1 THEN 1 ELSE 0 END
                                ), 0) AS CompletedSteps
                            FROM GB_RoutineTrackerProgress
                            WHERE TrackerDate = @Today;";

                        using (SqliteCommand command = new SqliteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue(
                                "@Today",
                                DateTime.Today.ToString("yyyy-MM-dd")
                            );

                            using (SqliteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    totalSteps = Convert.ToInt32(reader["TotalSteps"]);
                                    completedSteps = Convert.ToInt32(reader["CompletedSteps"]);
                                }
                            }
                        }
                    }
                }

                int percentage = 0;

                if (totalSteps > 0)
                {
                    percentage = (int)Math.Round(
                        (double)completedSteps / totalSteps * 100
                    );
                }

                progressRoutine.Value = percentage;
                lblRoutineValue.Text = percentage + "%";

                lblRoutineDescription.Text =
                    completedSteps + " of " + totalSteps +
                    " routine steps completed today.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load routine statistics.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Count products in each category
        private void LoadCategoryStatistics()
        {
            dgvCategories.Rows.Clear();

            try
            {
                using (SqliteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (TableExists(connection, "Products"))
                    {
                        string query = @"
                            SELECT Category, COUNT(*) AS ProductCount
                            FROM Products
                            GROUP BY Category
                            ORDER BY Category;";

                        using (SqliteCommand command = new SqliteCommand(query, connection))
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string category = Convert.ToString(
                                    reader["Category"]
                                );

                                int count = Convert.ToInt32(
                                    reader["ProductCount"]
                                );

                                dgvCategories.Rows.Add(category, count);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load category statistics.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Refresh button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshReports();

            MessageBox.Show(
                "Your reports have been refreshed successfully!",
                "GlowBook",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
