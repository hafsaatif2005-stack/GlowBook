
namespace glowbook
{
    partial class UCSettings
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Panel pnlAppearance;
        private System.Windows.Forms.Panel pnlReminders;

        private System.Windows.Forms.Label lblProfileHeading;
        private System.Windows.Forms.Label lblAppearanceHeading;
        private System.Windows.Forms.Label lblReminderHeading;

        private System.Windows.Forms.Label lblDisplayName;
        private System.Windows.Forms.TextBox txtDisplayName;

        private System.Windows.Forms.Label lblTheme;
        private System.Windows.Forms.ComboBox cmbTheme;

        private System.Windows.Forms.CheckBox chkExpiryReminders;
        private System.Windows.Forms.Label lblReminderDays;
        private System.Windows.Forms.NumericUpDown numReminderDays;

        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Button btnResetSettings;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDescription = new Label();
            pnlProfile = new Panel();
            lblProfileHeading = new Label();
            lblDisplayName = new Label();
            txtDisplayName = new TextBox();
            pnlAppearance = new Panel();
            lblAppearanceHeading = new Label();
            lblTheme = new Label();
            cmbTheme = new ComboBox();
            pnlReminders = new Panel();
            lblReminderHeading = new Label();
            chkExpiryReminders = new CheckBox();
            lblReminderDays = new Label();
            numReminderDays = new NumericUpDown();
            btnSaveSettings = new Button();
            btnResetSettings = new Button();
            pnlProfile.SuspendLayout();
            pnlAppearance.SuspendLayout();
            pnlReminders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numReminderDays).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(173, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Settings";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(130, 110, 105);
            lblDescription.Location = new Point(35, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(305, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Personalise your GlowBook experience.";
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.White;
            pnlProfile.Controls.Add(lblProfileHeading);
            pnlProfile.Controls.Add(lblDisplayName);
            pnlProfile.Controls.Add(txtDisplayName);
            pnlProfile.Location = new Point(35, 120);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(745, 125);
            pnlProfile.TabIndex = 2;
            // 
            // lblProfileHeading
            // 
            lblProfileHeading.AutoSize = true;
            lblProfileHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProfileHeading.ForeColor = Color.FromArgb(100, 83, 78);
            lblProfileHeading.Location = new Point(20, 15);
            lblProfileHeading.Name = "lblProfileHeading";
            lblProfileHeading.Size = new Size(158, 28);
            lblProfileHeading.TabIndex = 0;
            lblProfileHeading.Text = "Profile Settings";
            // 
            // lblDisplayName
            // 
            lblDisplayName.AutoSize = true;
            lblDisplayName.Font = new Font("Segoe UI", 9F);
            lblDisplayName.ForeColor = Color.FromArgb(100, 83, 78);
            lblDisplayName.Location = new Point(20, 60);
            lblDisplayName.Name = "lblDisplayName";
            lblDisplayName.Size = new Size(102, 20);
            lblDisplayName.TabIndex = 1;
            lblDisplayName.Text = "Display Name";
            // 
            // txtDisplayName
            // 
            txtDisplayName.Font = new Font("Segoe UI", 10F);
            txtDisplayName.Location = new Point(150, 55);
            txtDisplayName.Name = "txtDisplayName";
            txtDisplayName.Size = new Size(300, 30);
            txtDisplayName.TabIndex = 2;
            // 
            // pnlAppearance
            // 
            pnlAppearance.BackColor = Color.White;
            pnlAppearance.Controls.Add(lblAppearanceHeading);
            pnlAppearance.Controls.Add(lblTheme);
            pnlAppearance.Controls.Add(cmbTheme);
            pnlAppearance.Location = new Point(35, 270);
            pnlAppearance.Name = "pnlAppearance";
            pnlAppearance.Size = new Size(745, 125);
            pnlAppearance.TabIndex = 3;
            // 
            // lblAppearanceHeading
            // 
            lblAppearanceHeading.AutoSize = true;
            lblAppearanceHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAppearanceHeading.ForeColor = Color.FromArgb(100, 83, 78);
            lblAppearanceHeading.Location = new Point(20, 15);
            lblAppearanceHeading.Name = "lblAppearanceHeading";
            lblAppearanceHeading.Size = new Size(124, 28);
            lblAppearanceHeading.TabIndex = 0;
            lblAppearanceHeading.Text = "Appearance";
            // 
            // lblTheme
            // 
            lblTheme.AutoSize = true;
            lblTheme.Font = new Font("Segoe UI", 9F);
            lblTheme.ForeColor = Color.FromArgb(100, 83, 78);
            lblTheme.Location = new Point(20, 65);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(107, 20);
            lblTheme.TabIndex = 1;
            lblTheme.Text = "Choose Theme";
            // 
            // cmbTheme
            // 
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Font = new Font("Segoe UI", 10F);
            cmbTheme.Items.AddRange(new object[] { "Blush Pink", "Light Beige" });
            cmbTheme.Location = new Point(150, 60);
            cmbTheme.Name = "cmbTheme";
            cmbTheme.Size = new Size(200, 31);
            cmbTheme.TabIndex = 2;
            // 
            // pnlReminders
            // 
            pnlReminders.BackColor = Color.White;
            pnlReminders.Controls.Add(lblReminderHeading);
            pnlReminders.Controls.Add(chkExpiryReminders);
            pnlReminders.Controls.Add(lblReminderDays);
            pnlReminders.Controls.Add(numReminderDays);
            pnlReminders.Location = new Point(35, 420);
            pnlReminders.Name = "pnlReminders";
            pnlReminders.Size = new Size(745, 140);
            pnlReminders.TabIndex = 4;
            // 
            // lblReminderHeading
            // 
            lblReminderHeading.AutoSize = true;
            lblReminderHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReminderHeading.ForeColor = Color.FromArgb(100, 83, 78);
            lblReminderHeading.Location = new Point(20, 15);
            lblReminderHeading.Name = "lblReminderHeading";
            lblReminderHeading.Size = new Size(252, 28);
            lblReminderHeading.TabIndex = 0;
            lblReminderHeading.Text = "Expiry Reminder Settings";
            // 
            // chkExpiryReminders
            // 
            chkExpiryReminders.AutoSize = true;
            chkExpiryReminders.Checked = true;
            chkExpiryReminders.CheckState = CheckState.Checked;
            chkExpiryReminders.Font = new Font("Segoe UI", 9F);
            chkExpiryReminders.ForeColor = Color.FromArgb(100, 83, 78);
            chkExpiryReminders.Location = new Point(20, 55);
            chkExpiryReminders.Name = "chkExpiryReminders";
            chkExpiryReminders.Size = new Size(246, 24);
            chkExpiryReminders.TabIndex = 1;
            chkExpiryReminders.Text = "Enable product expiry reminders";
            // 
            // lblReminderDays
            // 
            lblReminderDays.AutoSize = true;
            lblReminderDays.Font = new Font("Segoe UI", 9F);
            lblReminderDays.ForeColor = Color.FromArgb(100, 83, 78);
            lblReminderDays.Location = new Point(20, 95);
            lblReminderDays.Name = "lblReminderDays";
            lblReminderDays.Size = new Size(221, 20);
            lblReminderDays.TabIndex = 2;
            lblReminderDays.Text = "Remind me before expiry (days)";
            // 
            // numReminderDays
            // 
            numReminderDays.Font = new Font("Segoe UI", 9F);
            numReminderDays.Location = new Point(247, 93);
            numReminderDays.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            numReminderDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numReminderDays.Name = "numReminderDays";
            numReminderDays.Size = new Size(80, 27);
            numReminderDays.TabIndex = 3;
            numReminderDays.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.BackColor = Color.FromArgb(173, 125, 125);
            btnSaveSettings.FlatAppearance.BorderSize = 0;
            btnSaveSettings.FlatStyle = FlatStyle.Flat;
            btnSaveSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveSettings.ForeColor = Color.White;
            btnSaveSettings.Location = new Point(495, 585);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(135, 38);
            btnSaveSettings.TabIndex = 5;
            btnSaveSettings.Text = "Save Settings";
            btnSaveSettings.UseVisualStyleBackColor = false;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // btnResetSettings
            // 
            btnResetSettings.BackColor = Color.FromArgb(241, 226, 223);
            btnResetSettings.FlatAppearance.BorderSize = 0;
            btnResetSettings.FlatStyle = FlatStyle.Flat;
            btnResetSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetSettings.ForeColor = Color.FromArgb(100, 83, 78);
            btnResetSettings.Location = new Point(645, 585);
            btnResetSettings.Name = "btnResetSettings";
            btnResetSettings.Size = new Size(135, 38);
            btnResetSettings.TabIndex = 6;
            btnResetSettings.Text = "Reset Settings";
            btnResetSettings.UseVisualStyleBackColor = false;
            btnResetSettings.Click += btnResetSettings_Click;
            // 
            // UCSettings
            // 
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(pnlProfile);
            Controls.Add(pnlAppearance);
            Controls.Add(pnlReminders);
            Controls.Add(btnSaveSettings);
            Controls.Add(btnResetSettings);
            Name = "UCSettings";
            Size = new Size(1459, 730);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlAppearance.ResumeLayout(false);
            pnlAppearance.PerformLayout();
            pnlReminders.ResumeLayout(false);
            pnlReminders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numReminderDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
