
using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public partial class UCSkinProfile : UserControl
    {
        public UCSkinProfile()
        {
            InitializeComponent();

            CreateSkinProfileTable();

            btnSave.Click -= btnSave_Click;
            btnSave.Click += btnSave_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            LoadSkinProfile();
        }

        // CREATE SKIN PROFILE TABLE
        private void CreateSkinProfileTable()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS GB_SkinProfile
                    (
                        ProfileId INTEGER PRIMARY KEY,
                        SkinType TEXT,
                        Concerns TEXT,
                        Preferences TEXT,
                        UpdatedAt TEXT
                    );";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // SAVE SKIN PROFILE
        private void btnSave_Click(object sender, EventArgs e)
        {
            string skinType = cmbSkinType.Text.Trim();

            if (string.IsNullOrWhiteSpace(skinType))
            {
                MessageBox.Show("Please select your skin type.");
                return;
            }

            string concerns = string.Join(", ",
                clbConcerns.CheckedItems.Cast<object>()
                .Select(item => item.ToString()));

            string preferences = txtPreferences.Text.Trim();

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO GB_SkinProfile
                        (ProfileId, SkinType, Concerns, Preferences, UpdatedAt)
                        VALUES
                        (1, @skinType, @concerns, @preferences, @updatedAt)
                        ON CONFLICT(ProfileId)
                        DO UPDATE SET
                            SkinType = excluded.SkinType,
                            Concerns = excluded.Concerns,
                            Preferences = excluded.Preferences,
                            UpdatedAt = excluded.UpdatedAt;";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@skinType", skinType);
                        command.Parameters.AddWithValue("@concerns", concerns);
                        command.Parameters.AddWithValue("@preferences", preferences);
                        command.Parameters.AddWithValue(
                            "@updatedAt",
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Your skin profile has been saved successfully!",
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving skin profile: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // LOAD SAVED SKIN PROFILE
        private void LoadSkinProfile()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT SkinType, Concerns, Preferences
                        FROM GB_SkinProfile
                        WHERE ProfileId = 1";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string savedSkinType =
                                reader.IsDBNull(0) ? "" : reader.GetString(0);

                            string savedConcerns =
                                reader.IsDBNull(1) ? "" : reader.GetString(1);

                            string savedPreferences =
                                reader.IsDBNull(2) ? "" : reader.GetString(2);

                            cmbSkinType.Text = savedSkinType;

                            txtPreferences.Text = savedPreferences;

                            // Clear existing selections
                            for (int i = 0; i < clbConcerns.Items.Count; i++)
                            {
                                clbConcerns.SetItemChecked(i, false);
                            }

                            // Restore saved concerns
                            string[] concerns = savedConcerns
                                .Split(new[] { ',' },
                                StringSplitOptions.RemoveEmptyEntries);

                            foreach (string concern in concerns)
                            {
                                string savedConcern = concern.Trim();

                                for (int i = 0; i < clbConcerns.Items.Count; i++)
                                {
                                    if (string.Equals(
                                        clbConcerns.Items[i].ToString().Trim(),
                                        savedConcern,
                                        StringComparison.OrdinalIgnoreCase))
                                    {
                                        clbConcerns.SetItemChecked(i, true);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading skin profile: " + ex.Message,
                    "GlowBook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLEAR FORM
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (cmbSkinType.Items.Count > 0)
                cmbSkinType.SelectedIndex = 0;
            else
                cmbSkinType.Text = "";

            for (int i = 0; i < clbConcerns.Items.Count; i++)
            {
                clbConcerns.SetItemChecked(i, false);
            }

            txtPreferences.Clear();
        }
    }
}
