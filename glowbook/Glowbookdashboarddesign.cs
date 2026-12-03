
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class MainForm : Form
    {
        // Store each page so it can be reused
        private UCMyCollection myCollectionPage;
        private UCRoutinePlanner routinePlannerPage;
        private UCRoutineTracker routineTrackerPage;
        private UCSkinProfile skinProfilePage;
        private UCExpiryReminders expiryRemindersPage;
        private UCWishlist wishlistPage;
        private UCBudgetManager budgetManagerPage;
        private UCProductReviews productReviewsPage;
        private UCFavourites favouritesPage;
        private UCReports reportsPage;
        private UCSettings settingsPage;

        private Control[] dashboardControls;

        // Theme colours
        private Color appBackground;
        private Color cardBackground;
        private Color accentColor;
        private Color textColor;
        private Color buttonTextColor;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int left, int top, int right, int bottom,
            int width, int height
        );

        [DllImport("Gdi32.dll", EntryPoint = "DeleteObject")]
        private static extern bool DeleteObject(IntPtr hObject);

        public MainForm()
        {
            InitializeComponent();

            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database initialization failed: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            UCSettings.SettingsSaved += UCSettings_SettingsSaved;

            dashboardControls = new Control[pnlMain.Controls.Count];
            pnlMain.Controls.CopyTo(dashboardControls, 0);

            pnlTotalProducts.Resize += (sender, e) =>
            {
                ApplyRoundedCorners();
            };

            ApplyRoundedCorners();

            // Sidebar navigation
            btnDashboard.Click += btnDashboard_Click;
            btnCollection.Click += btnCollection_Click;
            btnRoutines.Click += btnRoutines_Click;
            btnTracker.Click += btnTracker_Click;
            btnSkinProfile.Click += btnSkinProfile_Click;
            btnExpiry.Click += btnExpiry_Click;
            btnWishlist.Click += btnWishlist_Click;
            btnBudget.Click += btnBudget_Click;
            btnReviews.Click += btnReviews_Click;
            btnFavourites.Click += btnFavourites_Click;
            btnReports.Click += btnReports_Click;
            btnSettings.Click += btnSettings_Click;

            // Dashboard quick actions
            btnAddProduct.Click += btnAddProduct_Click;
            btnAddRoutine.Click += btnAddRoutine_Click;
            btnViewCollection.Click += btnViewCollection_Click;

            ApplyApplicationTheme();
            LoadDashboardStatistics();
        }

        // Check whether a database table exists
        private bool TableExists(
            SqliteConnection connection,
            string tableName)
        {
            string query = @"
                SELECT COUNT(*)
                FROM sqlite_master
                WHERE type = 'table'
                AND name = $tableName;";

            using (SqliteCommand command =
                new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "$tableName", tableName);

                return Convert.ToInt32(
                    command.ExecuteScalar()) > 0;
            }
        }

        // Read saved theme and apply colours
        private void ApplyApplicationTheme()
        {
            string selectedTheme = "Blush Pink";

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (TableExists(connection, "GB_AppSettings"))
                    {
                        string query = @"
                            SELECT Theme
                            FROM GB_AppSettings
                            WHERE SettingId = 1;";

                        using (SqliteCommand command =
                            new SqliteCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();

                            if (result != null &&
                                result != DBNull.Value)
                            {
                                selectedTheme =
                                    Convert.ToString(result);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load the application theme.\n" +
                    ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            if (selectedTheme == "Light Beige")
            {
                appBackground = Color.FromArgb(246, 241, 232);
                cardBackground = Color.FromArgb(255, 252, 246);
                accentColor = Color.FromArgb(220, 205, 181);
                textColor = Color.FromArgb(91, 78, 65);
                buttonTextColor = Color.FromArgb(91, 78, 65);
            }
            else
            {
                appBackground = Color.FromArgb(250, 246, 242);
                cardBackground = Color.White;
                accentColor = Color.FromArgb(173, 125, 125);
                textColor = Color.FromArgb(100, 83, 78);
                buttonTextColor = Color.White;
            }

            ApplyThemeToControl(this);
        }

        // Apply theme to controls and child controls
        private void ApplyThemeToControl(Control parent)
        {
            if (parent is Form || parent is UserControl)
            {
                parent.BackColor = appBackground;
                parent.ForeColor = textColor;
            }
            else if (parent is Panel)
            {
                if (parent.Name == "pnlSidebar")
                    parent.BackColor = accentColor;
                else
                    parent.BackColor = cardBackground;

                parent.ForeColor = textColor;
            }
            else if (parent is Button)
            {
                parent.BackColor = accentColor;
                parent.ForeColor = buttonTextColor;
            }
            else if (parent is DataGridView grid)
            {
                grid.BackgroundColor = cardBackground;
                grid.ForeColor = textColor;
                grid.EnableHeadersVisualStyles = false;

                grid.ColumnHeadersDefaultCellStyle.BackColor =
                    accentColor;

                grid.ColumnHeadersDefaultCellStyle.ForeColor =
                    buttonTextColor;

                grid.DefaultCellStyle.BackColor = cardBackground;
                grid.DefaultCellStyle.ForeColor = textColor;
                grid.DefaultCellStyle.SelectionBackColor =
                    accentColor;

                grid.DefaultCellStyle.SelectionForeColor =
                    buttonTextColor;

                grid.AlternatingRowsDefaultCellStyle.BackColor =
                    appBackground;
            }
            else if (parent is TextBox ||
                     parent is ComboBox ||
                     parent is NumericUpDown ||
                     parent is DateTimePicker)
            {
                parent.BackColor = cardBackground;
                parent.ForeColor = textColor;
            }
            else
            {
                parent.ForeColor = textColor;
            }

            foreach (Control child in parent.Controls)
            {
                ApplyThemeToControl(child);
            }
        }

        private void UCSettings_SettingsSaved(
            object sender, EventArgs e)
        {
            ApplyApplicationTheme();
        }

        // Rounded Total Products card
        private void ApplyRoundedCorners()
        {
            IntPtr regionHandle = CreateRoundRectRgn(
                0, 0,
                pnlTotalProducts.Width + 1,
                pnlTotalProducts.Height + 1,
                20, 20
            );

            if (regionHandle != IntPtr.Zero)
            {
                Region roundedRegion =
                    Region.FromHrgn(regionHandle);

                pnlTotalProducts.Region = roundedRegion;
                DeleteObject(regionHandle);
            }
        }

        // Update dashboard information from SQLite
        private void LoadDashboardStatistics()
        {
            lblDate.Text = DateTime.Today.ToString(
                "dddd, d MMMM yyyy");

            int hour = DateTime.Now.Hour;

            if (hour < 12)
                lblWelcome.Text = "Good morning!";
            else if (hour < 17)
                lblWelcome.Text = "Good afternoon!";
            else
                lblWelcome.Text = "Good evening!";

            int totalProducts = 0;
            int expiringSoon = 0;
            int totalSteps = 0;
            int completedSteps = 0;
            decimal monthlySpending = 0;

            List<Tuple<string, DateTime>> upcomingProducts =
                new List<Tuple<string, DateTime>>();

            string latestProduct = "";

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // PRODUCTS
                    if (TableExists(connection, "Products"))
                    {
                        string productQuery = @"
                            SELECT ProductName, ExpiryDate
                            FROM Products;";

                        using (SqliteCommand command =
                            new SqliteCommand(
                                productQuery, connection))
                        using (SqliteDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                totalProducts++;

                                string productName =
                                    reader["ProductName"] == DBNull.Value
                                    ? "Unnamed Product"
                                    : reader["ProductName"].ToString();

                                string expiryText =
                                    reader["ExpiryDate"] == DBNull.Value
                                    ? ""
                                    : reader["ExpiryDate"].ToString();

                                DateTime expiryDate;

                                if (DateTime.TryParse(
                                    expiryText, out expiryDate))
                                {
                                    expiryDate = expiryDate.Date;

                                    int daysLeft =
                                        (expiryDate -
                                        DateTime.Today).Days;

                                    if (daysLeft >= 0 &&
                                        daysLeft <= 30)
                                    {
                                        expiringSoon++;
                                    }

                                    if (expiryDate >= DateTime.Today)
                                    {
                                        upcomingProducts.Add(
                                            Tuple.Create(
                                                productName,
                                                expiryDate
                                            )
                                        );
                                    }
                                }
                            }
                        }

                        string latestQuery = @"
                            SELECT ProductName
                            FROM Products
                            ORDER BY CreatedAt DESC
                            LIMIT 1;";

                        using (SqliteCommand command =
                            new SqliteCommand(
                                latestQuery, connection))
                        {
                            object result =
                                command.ExecuteScalar();

                            if (result != null &&
                                result != DBNull.Value)
                            {
                                latestProduct =
                                    result.ToString();
                            }
                        }
                    }

                    // MONTHLY SPENDING
                    if (TableExists(
                        connection,
                        "GB_BudgetManagerExpenses"))
                    {
                        string spendingQuery = @"
                            SELECT COALESCE(SUM(Amount), 0)
                            FROM GB_BudgetManagerExpenses
                            WHERE substr(ExpenseDate, 1, 7) = $month;";

                        using (SqliteCommand command =
                            new SqliteCommand(
                                spendingQuery, connection))
                        {
                            command.Parameters.AddWithValue(
                                "$month",
                                DateTime.Today.ToString("yyyy-MM"));

                            monthlySpending = Convert.ToDecimal(
                                command.ExecuteScalar());
                        }
                    }

                    // TODAY'S ROUTINE PROGRESS
                    if (TableExists(
                        connection,
                        "GB_RoutineTrackerProgress"))
                    {
                        string routineQuery = @"
                            SELECT Completed
                            FROM GB_RoutineTrackerProgress
                            WHERE TrackerDate = $today;";

                        using (SqliteCommand command =
                            new SqliteCommand(
                                routineQuery, connection))
                        {
                            command.Parameters.AddWithValue(
                                "$today",
                                DateTime.Today.ToString("yyyy-MM-dd"));

                            using (SqliteDataReader reader =
                                command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    totalSteps++;

                                    if (Convert.ToInt32(
                                        reader["Completed"]) == 1)
                                    {
                                        completedSteps++;
                                    }
                                }
                            }
                        }
                    }
                }

                // Update the dashboard cards
                lblTotalProductsValue.Text =
                    totalProducts.ToString();

                lblExpiringSoonValue.Text =
                    expiringSoon.ToString("00");

                lblMonthlySpendingValue.Text =
                    "AED " + monthlySpending.ToString("N2");

                int progress = 0;

                if (totalSteps > 0)
                {
                    progress = (int)Math.Round(
                        (double)completedSteps /
                        totalSteps * 100);
                }

                lblRoutineProgressValue.Text =
                    progress.ToString() + "%";

                // Update Recent Activity
                if (latestProduct != "")
                {
                    lblActivity1.Text =
                        "＋ Added: " + latestProduct;
                }
                else
                {
                    lblActivity1.Text =
                        "No products added yet";
                }

                if (totalSteps > 0)
                {
                    lblActivity2.Text =
                        "✓ Routine steps: " +
                        completedSteps + "/" + totalSteps;
                }
                else
                {
                    lblActivity2.Text =
                        "No routine steps tracked today";
                }

                lblActivity3.Text =
                    "♡ " + expiringSoon +
                    " products expiring soon";

                // Update Upcoming Expiry
                upcomingProducts.Sort(
                    (a, b) => a.Item2.CompareTo(b.Item2));

                if (upcomingProducts.Count >= 1)
                {
                    lblExpiryProduct1.Text =
                        upcomingProducts[0].Item1;

                    lblExpiryDate1.Text =
                        "Expires: " +
                        upcomingProducts[0].Item2.ToString(
                            "dd MMM yyyy");
                }
                else
                {
                    lblExpiryProduct1.Text =
                        "No upcoming expiry";

                    lblExpiryDate1.Text = "";
                }

                if (upcomingProducts.Count >= 2)
                {
                    lblExpiryProduct2.Text =
                        upcomingProducts[1].Item1;

                    lblExpiryDate2.Text =
                        "Expires: " +
                        upcomingProducts[1].Item2.ToString(
                            "dd MMM yyyy");
                }
                else
                {
                    lblExpiryProduct2.Text = "";
                    lblExpiryDate2.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load dashboard information:\n" +
                    ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Display a selected page
        private void ShowPage(UserControl page)
        {
            pnlMain.Controls.Clear();

            page.Dock = DockStyle.Fill;

            ApplyThemeToControl(page);

            pnlMain.Controls.Add(page);
            page.BringToFront();
        }

        // Return to Dashboard
        private void ShowDashboard()
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.AddRange(dashboardControls);

            ApplyApplicationTheme();
            LoadDashboardStatistics();
        }

        // 1. Dashboard
        private void btnDashboard_Click(
            object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // 2. My Collection
        private void btnCollection_Click(
            object sender, EventArgs e)
        {
            if (myCollectionPage == null)
                myCollectionPage = new UCMyCollection();

            ShowPage(myCollectionPage);
        }

        // 3. Routine Planner
        private void btnRoutines_Click(
            object sender, EventArgs e)
        {
            if (routinePlannerPage == null)
                routinePlannerPage = new UCRoutinePlanner();

            ShowPage(routinePlannerPage);
        }

        // 4. Routine Tracker
        private void btnTracker_Click(
            object sender, EventArgs e)
        {
            if (routineTrackerPage == null)
                routineTrackerPage = new UCRoutineTracker();

            ShowPage(routineTrackerPage);
        }

        // 5. Skin Profile
        private void btnSkinProfile_Click(
            object sender, EventArgs e)
        {
            if (skinProfilePage == null)
                skinProfilePage = new UCSkinProfile();

            ShowPage(skinProfilePage);
        }

        // 6. Expiry Reminders
        private void btnExpiry_Click(
            object sender, EventArgs e)
        {
            if (expiryRemindersPage == null)
                expiryRemindersPage = new UCExpiryReminders();

            ShowPage(expiryRemindersPage);
        }

        // 7. Wishlist
        private void btnWishlist_Click(
            object sender, EventArgs e)
        {
            if (wishlistPage == null)
                wishlistPage = new UCWishlist();

            ShowPage(wishlistPage);
        }

        // 8. Budget Manager
        private void btnBudget_Click(
            object sender, EventArgs e)
        {
            if (budgetManagerPage == null)
                budgetManagerPage = new UCBudgetManager();

            ShowPage(budgetManagerPage);
        }

        // 9. Product Reviews
        private void btnReviews_Click(
            object sender, EventArgs e)
        {
            if (productReviewsPage == null)
                productReviewsPage = new UCProductReviews();

            ShowPage(productReviewsPage);
        }

        // 10. Favourites
        private void btnFavourites_Click(
            object sender, EventArgs e)
        {
            if (favouritesPage == null)
                favouritesPage = new UCFavourites();

            ShowPage(favouritesPage);
        }

        // 11. Reports
        private void btnReports_Click(
            object sender, EventArgs e)
        {
            if (reportsPage == null)
                reportsPage = new UCReports();

            ShowPage(reportsPage);
        }

        // 12. Settings
        private void btnSettings_Click(
            object sender, EventArgs e)
        {
            if (settingsPage == null)
                settingsPage = new UCSettings();

            ShowPage(settingsPage);
        }

        // Dashboard quick actions
        private void btnAddProduct_Click(
            object sender, EventArgs e)
        {
            using (AddProductForm form = new AddProductForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnAddRoutine_Click(
            object sender, EventArgs e)
        {
            btnRoutines_Click(sender, e);
        }

        private void btnViewCollection_Click(
            object sender, EventArgs e)
        {
            btnCollection_Click(sender, e);
        }

        // Existing Designer event handlers
        private void label1_Click(object sender, EventArgs e) { }
        private void MainForm_Load(object sender, EventArgs e) { }
        private void lblDescription_Click(object sender, EventArgs e) { }
        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label1_Click_2(object sender, EventArgs e) { }
        private void lblTotalProductsTitle_Click(object sender, EventArgs e) { }
        private void pnlTotalProducts_Paint(
            object sender, PaintEventArgs e)
        { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
