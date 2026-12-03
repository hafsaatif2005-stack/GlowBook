
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCSettings : UserControl
    {
        // Notify MainForm when settings are saved
        public static event EventHandler SettingsSaved;

        public UCSettings()
        {
            InitializeComponent();

            btnResetSettings.Click += btnResetSettings_Click;

            cmbTheme.SelectedIndex = 0;
            chkExpiryReminders.Checked = true;
            numReminderDays.Value = 7;

            CreateSettingsTable();
            LoadSettings();
        }

        // Create settings table
        private void CreateSettingsTable()
        {
            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        CREATE TABLE IF NOT EXISTS GB_AppSettings
                        (
                            SettingId INTEGER PRIMARY KEY,
                            DisplayName TEXT NOT NULL,
                            Theme TEXT NOT NULL,
                            ExpiryReminders INTEGER NOT NULL,
                            ReminderDays INTEGER NOT NULL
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
                    "Could not create settings table.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load saved settings
        private void LoadSettings()
        {
            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT DisplayName, Theme,
                               ExpiryReminders, ReminderDays
                        FROM GB_AppSettings
                        WHERE SettingId = 1;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtDisplayName.Text =
                                Convert.ToString(reader["DisplayName"]);

                            string savedTheme =
                                Convert.ToString(reader["Theme"]);

                            if (cmbTheme.Items.Contains(savedTheme))
                            {
                                cmbTheme.SelectedItem = savedTheme;
                            }
                            else
                            {
                                cmbTheme.SelectedIndex = 0;
                            }

                            chkExpiryReminders.Checked =
                                Convert.ToInt32(reader["ExpiryReminders"]) == 1;

                            int days =
                                Convert.ToInt32(reader["ReminderDays"]);

                            if (days >= numReminderDays.Minimum &&
                                days <= numReminderDays.Maximum)
                            {
                                numReminderDays.Value = days;
                            }
                        }
                        else
                        {
                            SetDefaultSettings();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load your settings.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Set default values
        private void SetDefaultSettings()
        {
            txtDisplayName.Text = "My GlowBook";
            cmbTheme.SelectedIndex = 0;
            chkExpiryReminders.Checked = true;
            numReminderDays.Value = 7;
        }

        // Save settings to SQLite
        private void SaveSettings()
        {
            if (string.IsNullOrWhiteSpace(txtDisplayName.Text))
            {
                MessageBox.Show(
                    "Please enter a display name.",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDisplayName.Focus();
                return;
            }

            try
            {
                using (SqliteConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_AppSettings
                        (
                            SettingId,
                            DisplayName,
                            Theme,
                            ExpiryReminders,
                            ReminderDays
                        )
                        VALUES
                        (
                            1,
                            @DisplayName,
                            @Theme,
                            @ExpiryReminders,
                            @ReminderDays
                        )
                        ON CONFLICT(SettingId)
                        DO UPDATE SET
                            DisplayName = excluded.DisplayName,
                            Theme = excluded.Theme,
                            ExpiryReminders = excluded.ExpiryReminders,
                            ReminderDays = excluded.ReminderDays;";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@DisplayName",
                            txtDisplayName.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@Theme",
                            cmbTheme.Text
                        );

                        command.Parameters.AddWithValue(
                            "@ExpiryReminders",
                            chkExpiryReminders.Checked ? 1 : 0
                        );

                        command.Parameters.AddWithValue(
                            "@ReminderDays",
                            (int)numReminderDays.Value
                        );

                        command.ExecuteNonQuery();
                    }
                }

                // Tell MainForm to apply the selected theme
                SettingsSaved?.Invoke(this, EventArgs.Empty);

                MessageBox.Show(
                    "Your settings have been saved successfully!",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save your settings.\n" + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Save button
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        // Reset button
        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reset your settings?",
                "Reset Settings",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SetDefaultSettings();
                SaveSettings();
            }
        }
    }
}
