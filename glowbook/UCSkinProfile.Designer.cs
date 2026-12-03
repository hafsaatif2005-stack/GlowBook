
namespace glowbook
{
    partial class UCSkinProfile
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblSkinType;
        private System.Windows.Forms.Label lblConcerns;
        private System.Windows.Forms.Label lblPreferences;

        private System.Windows.Forms.ComboBox cmbSkinType;
        private System.Windows.Forms.CheckedListBox clbConcerns;
        private System.Windows.Forms.TextBox txtPreferences;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblSkinType = new System.Windows.Forms.Label();
            this.lblConcerns = new System.Windows.Forms.Label();
            this.lblPreferences = new System.Windows.Forms.Label();
            this.cmbSkinType = new System.Windows.Forms.ComboBox();
            this.clbConcerns = new System.Windows.Forms.CheckedListBox();
            this.txtPreferences = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblTitle.Location = new System.Drawing.Point(35, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 36);
            this.lblTitle.Text = "My Skin Profile";

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblDescription.Location = new System.Drawing.Point(38, 70);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(460, 23);
            this.lblDescription.Text = "Tell us about your skin to personalise your skincare journey.";

            // lblSkinType
            this.lblSkinType.AutoSize = true;
            this.lblSkinType.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSkinType.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblSkinType.Location = new System.Drawing.Point(60, 145);
            this.lblSkinType.Name = "lblSkinType";
            this.lblSkinType.Text = "What is your skin type?";

            // cmbSkinType
            this.cmbSkinType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSkinType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSkinType.FormattingEnabled = true;
            this.cmbSkinType.Items.AddRange(new object[] {
                "Normal",
                "Dry",
                "Oily",
                "Combination",
                "Sensitive"
            });
            this.cmbSkinType.Location = new System.Drawing.Point(60, 180);
            this.cmbSkinType.Name = "cmbSkinType";
            this.cmbSkinType.Size = new System.Drawing.Size(300, 31);
            this.cmbSkinType.SelectedIndex = 0;

            // lblConcerns
            this.lblConcerns.AutoSize = true;
            this.lblConcerns.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConcerns.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblConcerns.Location = new System.Drawing.Point(60, 245);
            this.lblConcerns.Name = "lblConcerns";
            this.lblConcerns.Text = "What are your skin concerns?";

            // clbConcerns
            this.clbConcerns.BackColor = System.Drawing.Color.White;
            this.clbConcerns.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbConcerns.CheckOnClick = true;
            this.clbConcerns.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clbConcerns.FormattingEnabled = true;
            this.clbConcerns.Items.AddRange(new object[] {
                "Acne",
                "Dark spots",
                "Dryness",
                "Oiliness",
                "Redness",
                "Uneven skin tone",
                "Fine lines"
            });
            this.clbConcerns.Location = new System.Drawing.Point(60, 280);
            this.clbConcerns.Name = "clbConcerns";
            this.clbConcerns.Size = new System.Drawing.Size(300, 170);

            // lblPreferences
            this.lblPreferences.AutoSize = true;
            this.lblPreferences.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreferences.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.lblPreferences.Location = new System.Drawing.Point(420, 145);
            this.lblPreferences.Name = "lblPreferences";
            this.lblPreferences.Text = "Additional skin preferences";

            // txtPreferences
            this.txtPreferences.BackColor = System.Drawing.Color.White;
            this.txtPreferences.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPreferences.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPreferences.Location = new System.Drawing.Point(420, 180);
            this.txtPreferences.Multiline = true;
            this.txtPreferences.Name = "txtPreferences";
            this.txtPreferences.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPreferences.Size = new System.Drawing.Size(340, 130);

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(173, 125, 125);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(420, 350);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 42);
            this.btnSave.Text = "Save Profile";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(241, 226, 223);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(100, 83, 78);
            this.btnClear.Location = new System.Drawing.Point(585, 350);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(145, 42);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // UCSkinProfile
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 246, 242);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblSkinType);
            this.Controls.Add(this.cmbSkinType);
            this.Controls.Add(this.lblConcerns);
            this.Controls.Add(this.clbConcerns);
            this.Controls.Add(this.lblPreferences);
            this.Controls.Add(this.txtPreferences);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Name = "UCSkinProfile";
            this.Size = new System.Drawing.Size(832, 653);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
