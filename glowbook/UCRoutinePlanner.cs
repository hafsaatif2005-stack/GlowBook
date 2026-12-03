
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCRoutinePlanner : UserControl
    {
        private Color cream = Color.FromArgb(250, 246, 242);
        private Color blush = Color.FromArgb(241, 226, 223);
        private Color taupe = Color.FromArgb(100, 83, 78);

        private bool isLoading = false;

        public UCRoutinePlanner()
        {
            InitializeComponent();

            CreateRoutineTables();

            cmbRoutine.SelectedIndexChanged -= CmbRoutine_SelectedIndexChanged;
            cmbRoutine.SelectedIndexChanged += CmbRoutine_SelectedIndexChanged;

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnRemove.Click += BtnRemove_Click;
            btnSaveRoutine.Click += BtnSave_Click;

            if (cmbRoutine.Items.Count > 0)
            {
                cmbRoutine.SelectedIndex = 0;
                LoadSteps();
            }
        }

        // CREATE DATABASE TABLES
        private void CreateRoutineTables()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS GB_RoutinePlannerRoutines
                    (
                        RoutineId INTEGER PRIMARY KEY AUTOINCREMENT,
                        RoutineName TEXT NOT NULL UNIQUE
                    );

                    CREATE TABLE IF NOT EXISTS GB_RoutinePlannerSteps
                    (
                        StepId INTEGER PRIMARY KEY AUTOINCREMENT,
                        RoutineId INTEGER NOT NULL,
                        StepNumber INTEGER NOT NULL,
                        ProductName TEXT,
                        Category TEXT,
                        Instructions TEXT,
                        FOREIGN KEY (RoutineId)
                        REFERENCES GB_RoutinePlannerRoutines(RoutineId)
                        ON DELETE CASCADE
                    );";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }

                string[] routines =
                {
                    "Morning Routine",
                    "Evening Routine",
                    "Weekly Exfoliation",
                    "Face Mask"
                };

                foreach (string routine in routines)
                {
                    using (var command = new SqliteCommand(
                        @"INSERT OR IGNORE INTO GB_RoutinePlannerRoutines
                          (RoutineName) VALUES (@name)", connection))
                    {
                        command.Parameters.AddWithValue("@name", routine);
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        // GET THE ACTUALLY SELECTED ROUTINE
        private string GetSelectedRoutineName()
        {
            if (cmbRoutine.SelectedItem == null)
                return "";

            return cmbRoutine.SelectedItem.ToString().Trim();
        }

        // GET ROUTINE ID USING ITS NAME
        private int GetRoutineId(SqliteConnection connection, string routineName)
        {
            string query = @"
                SELECT RoutineId
                FROM GB_RoutinePlannerRoutines
                WHERE RoutineName = @name";

            using (var command = new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@name", routineName);

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new Exception("Routine not found: " + routineName);

                return Convert.ToInt32(result);
            }
        }

        // WHEN USER CHANGES ROUTINE
        private void CmbRoutine_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Selected routine: " + cmbRoutine.Text);

            dgvSteps.Rows.Clear();

            LoadSteps();
        }

        // LOAD ONLY THE SELECTED ROUTINE'S STEPS
        private void LoadSteps()
        {
            string routineName = GetSelectedRoutineName();

            if (string.IsNullOrWhiteSpace(routineName))
                return;

            isLoading = true;

            try
            {
                // Always clear the previous routine first
                dgvSteps.Rows.Clear();

                lblRoutineDescription.Text =
                    "Your " + routineName.ToLower() + " skincare steps.";

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    int routineId = GetRoutineId(connection, routineName);

                    string query = @"
                        SELECT StepNumber, ProductName, Category, Instructions
                        FROM GB_RoutinePlannerSteps
                        WHERE RoutineId = @id
                        ORDER BY StepNumber";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", routineId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dgvSteps.Rows.Add(
                                    reader.GetInt32(0),
                                    reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    reader.IsDBNull(3) ? "" : reader.GetString(3)
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading routine: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        // ADD STEP
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GetSelectedRoutineName()))
            {
                MessageBox.Show("Please select a routine first.");
                return;
            }

            using (Form dialog = CreateStepDialog("Add Routine Step"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    dgvSteps.Rows.Add(
                        dgvSteps.Rows.Count + 1,
                        dialog.Controls["txtProduct"].Text.Trim(),
                        dialog.Controls["txtCategory"].Text.Trim(),
                        dialog.Controls["txtInstructions"].Text.Trim()
                    );
                }
            }
        }

        // EDIT STEP
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSteps.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a step to edit.");
                return;
            }

            DataGridViewRow row = dgvSteps.SelectedRows[0];

            using (Form dialog = CreateStepDialog("Edit Routine Step"))
            {
                dialog.Controls["txtProduct"].Text =
                    Convert.ToString(row.Cells[1].Value);

                dialog.Controls["txtCategory"].Text =
                    Convert.ToString(row.Cells[2].Value);

                dialog.Controls["txtInstructions"].Text =
                    Convert.ToString(row.Cells[3].Value);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    row.Cells[1].Value =
                        dialog.Controls["txtProduct"].Text.Trim();

                    row.Cells[2].Value =
                        dialog.Controls["txtCategory"].Text.Trim();

                    row.Cells[3].Value =
                        dialog.Controls["txtInstructions"].Text.Trim();
                }
            }
        }

        // REMOVE STEP
        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvSteps.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a step to remove.");
                return;
            }

            dgvSteps.Rows.Remove(dgvSteps.SelectedRows[0]);

            UpdateStepNumbers();
        }

        // UPDATE STEP NUMBERS
        private void UpdateStepNumbers()
        {
            for (int i = 0; i < dgvSteps.Rows.Count; i++)
            {
                dgvSteps.Rows[i].Cells[0].Value = i + 1;
            }
        }

        // SAVE ONLY THE CURRENTLY SELECTED ROUTINE
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (isLoading)
                return;

            string routineName = GetSelectedRoutineName();

            if (string.IsNullOrWhiteSpace(routineName))
            {
                MessageBox.Show("Please select a routine.");
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    int routineId = GetRoutineId(connection, routineName);

                    using (var transaction = connection.BeginTransaction())
                    {
                        string deleteQuery = @"
                            DELETE FROM GB_RoutinePlannerSteps
                            WHERE RoutineId = @id";

                        using (var deleteCommand =
                            new SqliteCommand(deleteQuery, connection, transaction))
                        {
                            deleteCommand.Parameters.AddWithValue("@id", routineId);
                            deleteCommand.ExecuteNonQuery();
                        }

                        string insertQuery = @"
                            INSERT INTO GB_RoutinePlannerSteps
                            (RoutineId, StepNumber, ProductName, Category, Instructions)
                            VALUES
                            (@id, @number, @product, @category, @instructions)";

                        for (int i = 0; i < dgvSteps.Rows.Count; i++)
                        {
                            using (var command =
                                new SqliteCommand(insertQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@id", routineId);
                                command.Parameters.AddWithValue("@number", i + 1);

                                command.Parameters.AddWithValue(
                                    "@product",
                                    Convert.ToString(dgvSteps.Rows[i].Cells[1].Value) ?? "");

                                command.Parameters.AddWithValue(
                                    "@category",
                                    Convert.ToString(dgvSteps.Rows[i].Cells[2].Value) ?? "");

                                command.Parameters.AddWithValue(
                                    "@instructions",
                                    Convert.ToString(dgvSteps.Rows[i].Cells[3].Value) ?? "");

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    routineName + " has been saved successfully!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving routine: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CREATE ADD/EDIT STEP WINDOW
        private Form CreateStepDialog(string title)
        {
            Form dialog = new Form();

            dialog.Text = title;
            dialog.Size = new Size(400, 350);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.BackColor = cream;

            AddDialogField(dialog, "Product Name", "txtProduct", 20);
            AddDialogField(dialog, "Category", "txtCategory", 85);
            AddDialogField(dialog, "Instructions", "txtInstructions", 150);

            Button btnOK = new Button();

            btnOK.Text = "Save Step";
            btnOK.Location = new Point(220, 245);
            btnOK.Size = new Size(120, 38);
            btnOK.BackColor = blush;
            btnOK.ForeColor = taupe;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.DialogResult = DialogResult.OK;

            dialog.Controls.Add(btnOK);
            dialog.AcceptButton = btnOK;

            return dialog;
        }

        // ADD INPUT FIELDS
        private void AddDialogField(
            Form dialog, string labelText, string controlName, int y)
        {
            Label label = new Label();

            label.Text = labelText;
            label.Location = new Point(25, y);
            label.Size = new Size(120, 22);
            label.ForeColor = taupe;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            TextBox input = new TextBox();

            input.Name = controlName;
            input.Location = new Point(25, y + 25);
            input.Size = new Size(315, 25);
            input.Font = new Font("Segoe UI", 9);

            dialog.Controls.Add(label);
            dialog.Controls.Add(input);
        }
    }
}
