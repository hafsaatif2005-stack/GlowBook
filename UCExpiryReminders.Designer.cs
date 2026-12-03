
namespace glowbook
{
    partial class UCExpiryReminders
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblExpired;
        private System.Windows.Forms.Label lblExpiring;
        private System.Windows.Forms.Label lblSafe;

        private System.Windows.Forms.Panel pnlExpired;
        private System.Windows.Forms.Panel pnlExpiring;
        private System.Windows.Forms.Panel pnlSafe;

        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.DataGridView dgvExpiry;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaysLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDescription = new Label();
            lblFilter = new Label();
            pnlExpired = new Panel();
            lblExpired = new Label();
            pnlExpiring = new Panel();
            lblExpiring = new Label();
            pnlSafe = new Panel();
            lblSafe = new Label();
            cmbFilter = new ComboBox();
            dgvExpiry = new DataGridView();
            colProduct = new DataGridViewTextBoxColumn();
            colBrand = new DataGridViewTextBoxColumn();
            colExpiryDate = new DataGridViewTextBoxColumn();
            colDaysLeft = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            pnlExpired.SuspendLayout();
            pnlExpiring.SuspendLayout();
            pnlSafe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpiry).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 83, 78);
            lblTitle.Location = new Point(35, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(385, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Expiry Reminders";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.FromArgb(100, 83, 78);
            lblDescription.Location = new Point(38, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(380, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Keep track of your skincare product expiry dates.";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFilter.ForeColor = Color.FromArgb(100, 83, 78);
            lblFilter.Location = new Point(35, 245);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(134, 23);
            lblFilter.TabIndex = 5;
            lblFilter.Text = "Filter by status:";
            // 
            // pnlExpired
            // 
            pnlExpired.BackColor = Color.FromArgb(241, 226, 223);
            pnlExpired.Controls.Add(lblExpired);
            pnlExpired.Location = new Point(35, 120);
            pnlExpired.Name = "pnlExpired";
            pnlExpired.Size = new Size(220, 90);
            pnlExpired.TabIndex = 2;
            // 
            // lblExpired
            // 
            lblExpired.AutoSize = true;
            lblExpired.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblExpired.ForeColor = Color.FromArgb(100, 83, 78);
            lblExpired.Location = new Point(20, 30);
            lblExpired.Name = "lblExpired";
            lblExpired.Size = new Size(195, 28);
            lblExpired.TabIndex = 0;
            lblExpired.Text = "Expired Products: 0";
            // 
            // pnlExpiring
            // 
            pnlExpiring.BackColor = Color.FromArgb(248, 237, 218);
            pnlExpiring.Controls.Add(lblExpiring);
            pnlExpiring.Location = new Point(275, 120);
            pnlExpiring.Name = "pnlExpiring";
            pnlExpiring.Size = new Size(220, 90);
            pnlExpiring.TabIndex = 3;
            // 
            // lblExpiring
            // 
            lblExpiring.AutoSize = true;
            lblExpiring.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblExpiring.ForeColor = Color.FromArgb(100, 83, 78);
            lblExpiring.Location = new Point(15, 30);
            lblExpiring.Name = "lblExpiring";
            lblExpiring.Size = new Size(166, 28);
            lblExpiring.TabIndex = 0;
            lblExpiring.Text = "Expiring Soon: 0";
            // 
            // pnlSafe
            // 
            pnlSafe.BackColor = Color.FromArgb(232, 239, 226);
            pnlSafe.Controls.Add(lblSafe);
            pnlSafe.Location = new Point(515, 120);
            pnlSafe.Name = "pnlSafe";
            pnlSafe.Size = new Size(220, 90);
            pnlSafe.TabIndex = 4;
            // 
            // lblSafe
            // 
            lblSafe.AutoSize = true;
            lblSafe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSafe.ForeColor = Color.FromArgb(100, 83, 78);
            lblSafe.Location = new Point(20, 30);
            lblSafe.Name = "lblSafe";
            lblSafe.Size = new Size(148, 28);
            lblSafe.TabIndex = 0;
            lblSafe.Text = "Not Expired: 0";
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 10F);
            cmbFilter.Items.AddRange(new object[] { "All Products", "Expired", "Expiring Soon", "Not Expired" });
            cmbFilter.Location = new Point(175, 239);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(180, 31);
            cmbFilter.TabIndex = 6;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // dgvExpiry
            // 
            dgvExpiry.AllowUserToAddRows = false;
            dgvExpiry.AllowUserToDeleteRows = false;
            dgvExpiry.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpiry.BackgroundColor = Color.White;
            dgvExpiry.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvExpiry.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvExpiry.ColumnHeadersHeight = 42;
            dgvExpiry.Columns.AddRange(new DataGridViewColumn[] { colProduct, colBrand, colExpiryDate, colDaysLeft, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 226, 223);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 83, 78);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvExpiry.DefaultCellStyle = dataGridViewCellStyle2;
            dgvExpiry.EnableHeadersVisualStyles = false;
            dgvExpiry.Location = new Point(35, 295);
            dgvExpiry.Name = "dgvExpiry";
            dgvExpiry.ReadOnly = true;
            dgvExpiry.RowHeadersVisible = false;
            dgvExpiry.RowHeadersWidth = 51;
            dgvExpiry.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpiry.Size = new Size(700, 290);
            dgvExpiry.TabIndex = 8;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product Name";
            colProduct.MinimumWidth = 6;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colBrand
            // 
            colBrand.HeaderText = "Brand";
            colBrand.MinimumWidth = 6;
            colBrand.Name = "colBrand";
            colBrand.ReadOnly = true;
            // 
            // colExpiryDate
            // 
            colExpiryDate.HeaderText = "Expiry Date";
            colExpiryDate.MinimumWidth = 6;
            colExpiryDate.Name = "colExpiryDate";
            colExpiryDate.ReadOnly = true;
            // 
            // colDaysLeft
            // 
            colDaysLeft.HeaderText = "Days Left";
            colDaysLeft.MinimumWidth = 6;
            colDaysLeft.Name = "colDaysLeft";
            colDaysLeft.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(173, 125, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(600, 235);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(135, 38);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // UCExpiryReminders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 242);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(pnlExpired);
            Controls.Add(pnlExpiring);
            Controls.Add(pnlSafe);
            Controls.Add(lblFilter);
            Controls.Add(cmbFilter);
            Controls.Add(btnRefresh);
            Controls.Add(dgvExpiry);
            Name = "UCExpiryReminders";
            Size = new Size(832, 653);
            pnlExpired.ResumeLayout(false);
            pnlExpired.PerformLayout();
            pnlExpiring.ResumeLayout(false);
            pnlExpiring.PerformLayout();
            pnlSafe.ResumeLayout(false);
            pnlSafe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpiry).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
