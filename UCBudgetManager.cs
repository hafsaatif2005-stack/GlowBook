
using System;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCBudgetManager : UserControl
    {
        private string CurrentMonth =>
            DateTime.Today.ToString("yyyy-MM");

        public UCBudgetManager()
        {
            InitializeComponent();

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            CreateBudgetTables();
            LoadMonthlyBudget();
            LoadExpenses();
            UpdateSummary();
        }

        // Create separate tables for Budget Manager
        private void CreateBudgetTables()
        {
            using (SqliteConnection connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS GB_BudgetManagerBudgets
                    (
                        MonthKey TEXT PRIMARY KEY,
                        MonthlyBudget REAL NOT NULL DEFAULT 0
                    );

                    CREATE TABLE IF NOT EXISTS GB_BudgetManagerExpenses
                    (
                        ExpenseId INTEGER PRIMARY KEY AUTOINCREMENT,
                        ExpenseName TEXT NOT NULL,
                        Category TEXT,
                        Amount REAL NOT NULL,
                        ExpenseDate TEXT NOT NULL
                    );";

                using (SqliteCommand command =
                    new SqliteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // Load the budget for the current month
        private void LoadMonthlyBudget()
        {
            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT MonthlyBudget
                        FROM GB_BudgetManagerBudgets
                        WHERE MonthKey = @month;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@month", CurrentMonth);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            numMonthlyBudget.Value = Math.Min(
                                Convert.ToDecimal(result),
                                numMonthlyBudget.Maximum
                            );
                        }
                        else
                        {
                            numMonthlyBudget.Value = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load monthly budget.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Save the monthly budget
        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            decimal budget = numMonthlyBudget.Value;

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_BudgetManagerBudgets
                        (MonthKey, MonthlyBudget)
                        VALUES (@month, @budget)
                        ON CONFLICT(MonthKey)
                        DO UPDATE SET MonthlyBudget = @budget;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@month", CurrentMonth);

                        command.Parameters.AddWithValue(
                            "@budget", (double)budget);

                        command.ExecuteNonQuery();
                    }
                }

                UpdateSummary();

                MessageBox.Show(
                    "Your monthly budget has been saved.",
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CheckBudgetLimit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save budget.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Add a new expense
        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            string expenseName = txtExpenseName.Text.Trim();

            if (expenseName == "")
            {
                MessageBox.Show(
                    "Please enter an expense name.",
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtExpenseName.Focus();
                return;
            }

            if (numExpenseAmount.Value <= 0)
            {
                MessageBox.Show(
                    "Please enter an amount greater than zero.",
                    "Budget Manager",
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
                        INSERT INTO GB_BudgetManagerExpenses
                        (ExpenseName, Category, Amount, ExpenseDate)
                        VALUES (@name, @category, @amount, @date);

                        SELECT last_insert_rowid();";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", expenseName);

                        command.Parameters.AddWithValue(
                            "@category", cmbCategory.Text);

                        command.Parameters.AddWithValue(
                            "@amount", (double)numExpenseAmount.Value);

                        command.Parameters.AddWithValue(
                            "@date",
                            dtpExpenseDate.Value.ToString("yyyy-MM-dd"));

                        command.ExecuteScalar();
                    }
                }

                txtExpenseName.Clear();
                numExpenseAmount.Value = 0;

                if (cmbCategory.Items.Count > 0)
                    cmbCategory.SelectedIndex = 0;

                LoadExpenses();
                UpdateSummary();

                MessageBox.Show(
                    "Expense added successfully!",
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CheckBudgetLimit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add expense.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load saved expenses into the table
        private void LoadExpenses()
        {
            dgvExpenses.Rows.Clear();

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ExpenseId, ExpenseName, Category,
                               Amount, ExpenseDate
                        FROM GB_BudgetManagerExpenses
                        ORDER BY ExpenseDate DESC, ExpenseId DESC;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int rowIndex = dgvExpenses.Rows.Add(
                                reader["ExpenseName"].ToString(),
                                reader["Category"].ToString(),
                                Convert.ToDecimal(reader["Amount"])
                                    .ToString("0.00"),
                                DateTime.Parse(
                                    reader["ExpenseDate"].ToString()
                                ).ToString("dd MMM yyyy")
                            );

                            dgvExpenses.Rows[rowIndex].Tag =
                                Convert.ToInt32(reader["ExpenseId"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load expenses.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Remove a selected expense
        private void btnRemoveExpense_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an expense to remove.",
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DataGridViewRow selectedRow =
                dgvExpenses.SelectedRows[0];

            if (selectedRow.Tag == null)
                return;

            int expenseId = Convert.ToInt32(selectedRow.Tag);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this expense?",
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
                        DELETE FROM GB_BudgetManagerExpenses
                        WHERE ExpenseId = @id;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", expenseId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadExpenses();
                UpdateSummary();

                MessageBox.Show(
                    "Expense removed successfully.",
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not remove expense.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Calculate the current month's spending
        private void UpdateSummary()
        {
            decimal monthlyBudget = numMonthlyBudget.Value;
            decimal totalSpent = 0;

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT COALESCE(SUM(Amount), 0)
                        FROM GB_BudgetManagerExpenses
                        WHERE substr(ExpenseDate, 1, 7) = @month;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@month", CurrentMonth);

                        totalSpent = Convert.ToDecimal(
                            command.ExecuteScalar()
                        );
                    }
                }

                decimal remaining = monthlyBudget - totalSpent;

                lblBudgetValue.Text =
                    "AED " + monthlyBudget.ToString("0.00");

                lblSpentValue.Text =
                    "AED " + totalSpent.ToString("0.00");

                lblRemainingValue.Text =
                    "AED " + remaining.ToString("0.00");

                if (remaining < 0)
                {
                    lblRemainingValue.ForeColor =
                        System.Drawing.Color.Firebrick;
                }
                else
                {
                    lblRemainingValue.ForeColor =
                        System.Drawing.Color.FromArgb(100, 83, 78);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not calculate budget summary.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Check whether monthly spending exceeds the budget
        private void CheckBudgetLimit()
        {
            decimal budget = numMonthlyBudget.Value;
            decimal spent = 0;

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT COALESCE(SUM(Amount), 0)
                        FROM GB_BudgetManagerExpenses
                        WHERE substr(ExpenseDate, 1, 7) = @month;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@month", CurrentMonth);

                        spent = Convert.ToDecimal(command.ExecuteScalar());
                    }
                }

                if (spent > budget)
                {
                    MessageBox.Show(
                        "You have exceeded your monthly skincare budget!",
                        "Budget Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not check budget limit.\n\n" + ex.Message,
                    "Budget Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
