
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCExpiryReminders : UserControl
    {
        private class ExpiryProduct
        {
            public string ProductName { get; set; }
            public string Brand { get; set; }
            public DateTime ExpiryDate { get; set; }
            public int DaysLeft { get; set; }
            public string Status { get; set; }
        }

        private readonly List<ExpiryProduct> expiryProducts =
            new List<ExpiryProduct>();

        public UCExpiryReminders()
        {
            InitializeComponent();

            cmbFilter.SelectedIndex = 0;

            LoadExpiryProducts();
        }

        // Load products from the SQLite database
        private void LoadExpiryProducts()
        {
            expiryProducts.Clear();

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ProductName, Brand, ExpiryDate
                        FROM Products
                        WHERE ExpiryDate IS NOT NULL
                        AND TRIM(ExpiryDate) <> ''
                    ";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string productName =
                                reader["ProductName"]?.ToString() ?? "";

                            string brand =
                                reader["Brand"]?.ToString() ?? "";

                            string expiryText =
                                reader["ExpiryDate"]?.ToString() ?? "";

                            DateTime expiryDate;

                            bool validDate = DateTime.TryParse(
                                expiryText,
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out expiryDate
                            );

                            if (!validDate)
                            {
                                validDate = DateTime.TryParse(
                                    expiryText,
                                    CultureInfo.CurrentCulture,
                                    DateTimeStyles.None,
                                    out expiryDate
                                );
                            }

                            if (!validDate)
                                continue;

                            expiryDate = expiryDate.Date;

                            int daysLeft =
                                (expiryDate - DateTime.Today).Days;

                            string status;

                            if (daysLeft < 0)
                            {
                                status = "Expired";
                            }
                            else if (daysLeft <= 30)
                            {
                                status = "Expiring Soon";
                            }
                            else
                            {
                                status = "Not Expired";
                            }

                            expiryProducts.Add(new ExpiryProduct
                            {
                                ProductName = productName,
                                Brand = brand,
                                ExpiryDate = expiryDate,
                                DaysLeft = daysLeft,
                                Status = status
                            });
                        }
                    }
                }

                UpdateSummaryCards();
                DisplayExpiryProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load expiry reminders.\n\n" + ex.Message,
                    "GlowBook Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Update the three summary cards
        private void UpdateSummaryCards()
        {
            int expiredCount = expiryProducts.Count(
                p => p.Status == "Expired");

            int expiringCount = expiryProducts.Count(
                p => p.Status == "Expiring Soon");

            int safeCount = expiryProducts.Count(
                p => p.Status == "Not Expired");

            lblExpired.Text = "Expired Products: " + expiredCount;
            lblExpiring.Text = "Expiring Soon: " + expiringCount;
            lblSafe.Text = "Not Expired: " + safeCount;
        }

        // Display products according to the selected filter
        private void DisplayExpiryProducts()
        {
            dgvExpiry.Rows.Clear();

            string selectedFilter = cmbFilter.Text;

            var filteredProducts = expiryProducts
                .Where(p =>
                    selectedFilter == "All Products" ||
                    p.Status == selectedFilter)
                .OrderBy(p => p.ExpiryDate)
                .ToList();

            foreach (ExpiryProduct product in filteredProducts)
            {
                int rowIndex = dgvExpiry.Rows.Add(
                    product.ProductName,
                    product.Brand,
                    product.ExpiryDate.ToString("dd MMM yyyy"),
                    product.DaysLeft,
                    product.Status
                );

                DataGridViewRow row = dgvExpiry.Rows[rowIndex];

                if (product.Status == "Expired")
                {
                    row.Cells["colStatus"].Style.ForeColor =
                        System.Drawing.Color.Firebrick;
                }
                else if (product.Status == "Expiring Soon")
                {
                    row.Cells["colStatus"].Style.ForeColor =
                        System.Drawing.Color.DarkOrange;
                }
                else
                {
                    row.Cells["colStatus"].Style.ForeColor =
                        System.Drawing.Color.DarkGreen;
                }
            }
        }

        // Refresh button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadExpiryProducts();

            MessageBox.Show(
                "Expiry reminders have been refreshed.",
                "GlowBook",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Filter products by status
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayExpiryProducts();
        }
    }
}
