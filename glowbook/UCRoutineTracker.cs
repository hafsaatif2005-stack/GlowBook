
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCRoutineTracker : UserControl
    {
        private bool isLoading = false;
        private string currentRoutineName = "";
        private DateTime currentTrackerDate = DateTime.MinValue;

        private Color cream = Color.FromArgb(250, 246, 242);
        private Color blush = Color.FromArgb(241, 226, 223);
        private Color taupe = Color.FromArgb(100, 83, 78);

        public UCRoutineTracker()
        {
            InitializeComponent();

            CreateTrackerTable();

            btnAddStep.Click += BtnAddStep_Click;
            btnRemoveStep.Click += BtnRemoveStep_Click;
            btnReset.Click += BtnReset_Click;
            btnSave.Click += BtnSave_Click;

            dgvTracker.CurrentCellDirtyStateChanged +=
                DgvTracker_CurrentCellDirtyStateChanged;

            dgvTracker.CellValueChanged +=
                DgvTracker_CellValueChanged;

            cmbRoutine.SelectedIndexChanged +=
                CmbRoutine_SelectedIndexChanged;

            dtpTrackerDate.ValueChanged +=
                DtpTrackerDate_ValueChanged;

            progressBar.Minimum = 0;
            progressBar.Maximum = 100;

            if (cmbRoutine.Items.Count > 0)
            {
                if (cmbRoutine.SelectedIndex < 0)
                    cmbRoutine.SelectedIndex = 0;

                LoadSelectedTracker();
            }
            else
            {
                UpdateProgress();
            }
        }

        // CREATE TRACKER TABLE
        private void CreateTrackerTable()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS GB_RoutineTrackerProgress
                    (
                        TrackerId INTEGER PRIMARY KEY AUTOINCREMENT,
                        RoutineName TEXT NOT NULL,
                        TrackerDate TEXT NOT NULL,
                        StepNumber INTEGER NOT NULL,
                        StepName TEXT,
                        ProductName TEXT,
                        Instructions TEXT,
                        Completed INTEGER NOT NULL DEFAULT 0
                    );";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // CONVERT TRACKER ROUTINE NAME TO PLANNER ROUTINE NAME
        private string GetPlannerRoutineName()
        {
            if (cmbRoutine.SelectedItem == null)
                return "";

            string name = cmbRoutine.SelectedItem.ToString().Trim();

            if (name.Equals("Morning", StringComparison.OrdinalIgnoreCase))
                return "Morning Routine";

            if (name.Equals("Evening", StringComparison.OrdinalIgnoreCase))
                return "Evening Routine";

            return name;
        }

        // ROUTINE SELECTION CHANGED
        private void CmbRoutine_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedTracker();
        }

        // DATE CHANGED
        private void DtpTrackerDate_ValueChanged(object sender, EventArgs e)
        {
            LoadSelectedTracker();
        }

        // LOAD SELECTED ROUTINE AND DATE
        private void LoadSelectedTracker()
        {
            if (isLoading)
                return;

            string newRoutine = GetPlannerRoutineName();

            if (string.IsNullOrWhiteSpace(newRoutine))
                return;

            DateTime newDate = dtpTrackerDate.Value.Date;

            // Save the previous routine/date before switching
            if (!string.IsNullOrWhiteSpace(currentRoutineName) &&
                currentTrackerDate != DateTime.MinValue)
            {
                SaveTrackerData(currentRoutineName, currentTrackerDate);
            }

            isLoading = true;

            try
            {
                dgvTracker.Rows.Clear();

                bool hasSavedProgress =
                    LoadSavedProgress(newRoutine, newDate);

                if (!hasSavedProgress)
                {
                    LoadPlannerSteps(newRoutine);
                }

                currentRoutineName = newRoutine;
                currentTrackerDate = newDate;

                UpdateProgress();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading routine tracker: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        // LOAD STEPS FROM ROUTINE PLANNER
        private void LoadPlannerSteps(string routineName)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string routineQuery = @"
                    SELECT RoutineId
                    FROM GB_RoutinePlannerRoutines
                    WHERE RoutineName = @name";

                int routineId;

                using (var command =
                    new SqliteCommand(routineQuery, connection))
                {
                    command.Parameters.AddWithValue("@name", routineName);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show(
                            "This routine was not found. Please open and save it in Routine Planner first.",
                            "GlowBook");

                        return;
                    }

                    routineId = Convert.ToInt32(result);
                }

                string stepsQuery = @"
                    SELECT StepNumber, Category, ProductName, Instructions
                    FROM GB_RoutinePlannerSteps
                    WHERE RoutineId = @id
                    ORDER BY StepNumber";

                using (var command =
                    new SqliteCommand(stepsQuery, connection))
                {
                    command.Parameters.AddWithValue("@id", routineId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvTracker.Rows.Add(
                                false,
                                reader.IsDBNull(1) ? "" : reader.GetString(1),
                                reader.IsDBNull(2) ? "" : reader.GetString(2),
                                reader.IsDBNull(3) ? "" : reader.GetString(3)
                            );
                        }
                    }
                }
            }
        }

        // LOAD PREVIOUSLY SAVED TRACKER PROGRESS
        private bool LoadSavedProgress(string routineName, DateTime date)
        {
            bool foundRows = false;

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT StepNumber, StepName, ProductName,
                           Instructions, Completed
                    FROM GB_RoutineTrackerProgress
                    WHERE RoutineName = @routine
                    AND TrackerDate = @date
                    ORDER BY StepNumber";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@routine", routineName);
                    command.Parameters.AddWithValue(
                        "@date", date.ToString("yyyy-MM-dd"));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            foundRows = true;

                            dgvTracker.Rows.Add(
                                reader.GetInt32(4) == 1,
                                reader.IsDBNull(1) ? "" : reader.GetString(1),
                                reader.IsDBNull(2) ? "" : reader.GetString(2),
                                reader.IsDBNull(3) ? "" : reader.GetString(3)
                            );
                        }
                    }
                }
            }

            return foundRows;
        }

        // ADD STEP
        private void BtnAddStep_Click(object sender, EventArgs e)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Add Routine Step";
                dialog.Size = new Size(400, 330);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = cream;

                Label lblStep = new Label();
                lblStep.Text = "Step Name";
                lblStep.Location = new Point(25, 20);
                lblStep.AutoSize = true;

                TextBox txtStep = new TextBox();
                txtStep.Location = new Point(25, 45);
                txtStep.Size = new Size(330, 25);

                Label lblProduct = new Label();
                lblProduct.Text = "Product Name";
                lblProduct.Location = new Point(25, 85);
                lblProduct.AutoSize = true;

                TextBox txtProduct = new TextBox();
                txtProduct.Location = new Point(25, 110);
                txtProduct.Size = new Size(330, 25);

                Label lblInstructions = new Label();
                lblInstructions.Text = "Instructions";
                lblInstructions.Location = new Point(25, 150);
                lblInstructions.AutoSize = true;

                TextBox txtInstructions = new TextBox();
                txtInstructions.Location = new Point(25, 175);
                txtInstructions.Size = new Size(330, 45);
                txtInstructions.Multiline = true;

                Button btnOK = new Button();
                btnOK.Text = "Add Step";
                btnOK.Location = new Point(145, 240);
                btnOK.Size = new Size(100, 35);
                btnOK.BackColor = blush;
                btnOK.ForeColor = taupe;
                btnOK.FlatStyle = FlatStyle.Flat;
                btnOK.FlatAppearance.BorderSize = 0;
                btnOK.DialogResult = DialogResult.OK;

                dialog.Controls.Add(lblStep);
                dialog.Controls.Add(txtStep);
                dialog.Controls.Add(lblProduct);
                dialog.Controls.Add(txtProduct);
                dialog.Controls.Add(lblInstructions);
                dialog.Controls.Add(txtInstructions);
                dialog.Controls.Add(btnOK);

                dialog.AcceptButton = btnOK;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtStep.Text))
                    {
                        MessageBox.Show("Please enter a step name.");
                        return;
                    }

                    dgvTracker.Rows.Add(
                        false,
                        txtStep.Text.Trim(),
                        txtProduct.Text.Trim(),
                        txtInstructions.Text.Trim()
                    );

                    UpdateProgress();
                }
            }
        }

        // REMOVE STEP
        private void BtnRemoveStep_Click(object sender, EventArgs e)
        {
            if (dgvTracker.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a step to remove.");
                return;
            }

            dgvTracker.Rows.Remove(dgvTracker.SelectedRows[0]);

            UpdateProgress();
        }

        // RESET TODAY'S PROGRESS
        private void BtnReset_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvTracker.Rows)
            {
                row.Cells[0].Value = false;
            }

            UpdateProgress();

            if (!string.IsNullOrWhiteSpace(currentRoutineName))
            {
                SaveTrackerData(currentRoutineName, currentTrackerDate);
            }

            MessageBox.Show("Today's progress has been reset.");
        }

        // SAVE BUTTON
        private void BtnSave_Click(object sender, EventArgs e)
        {
            string routineName = GetPlannerRoutineName();

            if (string.IsNullOrWhiteSpace(routineName))
                return;

            if (SaveTrackerData(routineName, dtpTrackerDate.Value.Date))
            {
                currentRoutineName = routineName;
                currentTrackerDate = dtpTrackerDate.Value.Date;

                MessageBox.Show(
                    "Your routine progress has been saved successfully!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // SAVE TRACKER DATA TO SQLITE
        private bool SaveTrackerData(string routineName, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(routineName))
                return false;

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {
                        string deleteQuery = @"
                            DELETE FROM GB_RoutineTrackerProgress
                            WHERE RoutineName = @routine
                            AND TrackerDate = @date";

                        using (var command =
                            new SqliteCommand(deleteQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@routine", routineName);
                            command.Parameters.AddWithValue(
                                "@date", date.ToString("yyyy-MM-dd"));

                            command.ExecuteNonQuery();
                        }

                        string insertQuery = @"
                            INSERT INTO GB_RoutineTrackerProgress
                            (RoutineName, TrackerDate, StepNumber,
                             StepName, ProductName, Instructions, Completed)
                            VALUES
                            (@routine, @date, @number,
                             @step, @product, @instructions, @completed)";

                        for (int i = 0; i < dgvTracker.Rows.Count; i++)
                        {
                            DataGridViewRow row = dgvTracker.Rows[i];

                            using (var command =
                                new SqliteCommand(insertQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@routine", routineName);
                                command.Parameters.AddWithValue(
                                    "@date", date.ToString("yyyy-MM-dd"));
                                command.Parameters.AddWithValue("@number", i + 1);

                                command.Parameters.AddWithValue(
                                    "@step",
                                    Convert.ToString(row.Cells[1].Value) ?? "");

                                command.Parameters.AddWithValue(
                                    "@product",
                                    Convert.ToString(row.Cells[2].Value) ?? "");

                                command.Parameters.AddWithValue(
                                    "@instructions",
                                    Convert.ToString(row.Cells[3].Value) ?? "");

                                bool completed =
                                    row.Cells[0].Value != null &&
                                    Convert.ToBoolean(row.Cells[0].Value);

                                command.Parameters.AddWithValue(
                                    "@completed", completed ? 1 : 0);

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving progress: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // COMMIT CHECKBOX CHANGES
        private void DgvTracker_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (dgvTracker.IsCurrentCellDirty)
            {
                dgvTracker.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // UPDATE PROGRESS WHEN CHECKBOX CHANGES
        private void DgvTracker_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isLoading)
            {
                UpdateProgress();
            }
        }

        // UPDATE PROGRESS BAR AND LABEL
        private void UpdateProgress()
        {
            int total = dgvTracker.Rows.Count;
            int completed = 0;

            foreach (DataGridViewRow row in dgvTracker.Rows)
            {
                if (row.Cells[0].Value != null &&
                    Convert.ToBoolean(row.Cells[0].Value))
                {
                    completed++;
                }
            }

            lblProgress.Text =
                "Progress: " + completed + " of " + total +
                " steps completed";

            if (total == 0)
            {
                progressBar.Value = 0;
            }
            else
            {
                progressBar.Value = (int)Math.Round(
                    (double)completed / total * 100);
            }
        }
    }
}
