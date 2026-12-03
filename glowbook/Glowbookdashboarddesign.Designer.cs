namespace glowbook
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblLogo = new Label();
            lblSubtitle = new Label();
            pnlMain = new Panel();
            pnlTotalProducts = new Panel();
            lblTotalProductsValue = new Label();
            lblTotalProductsTitle = new Label();
            lblDate = new Label();
            btnSettings = new Button();
            btnReports = new Button();
            btnFavourites = new Button();
            btnReviews = new Button();
            btnBudget = new Button();
            btnWishlist = new Button();
            btnExpiry = new Button();
            btnSkinProfile = new Button();
            btnTracker = new Button();
            btnRoutines = new Button();
            btnCollection = new Button();
            btnDashboard = new Button();
            lblDescription = new Label();
            lblWelcome = new Label();
            pnlExpiringSoon = new Panel();
            lblExpiringSoonValue = new Label();
            lblExpiringSoonTitle = new Label();
            pnlRoutineProgress = new Panel();
            lblRoutineProgressValue = new Label();
            lblRoutineProgressTitle = new Label();
            pnlMonthlySpending = new Panel();
            lblMonthlySpendingValue = new Label();
            lblMonthlySpendingTitle = new Label();
            pnlUpcomingExpiry = new Panel();
            lblUpcomingExpiryTitle = new Label();
            panel1 = new Panel();
            label1 = new Label();
            lblActivity1 = new Label();
            lblActivity2 = new Label();
            lblActivity3 = new Label();
            lblExpiryProduct1 = new Label();
            lblExpiryDate1 = new Label();
            lblExpiryProduct2 = new Label();
            lblExpiryDate2 = new Label();
            pnlQuickActions = new Panel();
            lblQuickActions = new Label();
            btnAddProduct = new Button();
            btnAddRoutine = new Button();
            btnViewCollection = new Button();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlTotalProducts.SuspendLayout();
            pnlExpiringSoon.SuspendLayout();
            pnlRoutineProgress.SuspendLayout();
            pnlMonthlySpending.SuspendLayout();
            pnlUpcomingExpiry.SuspendLayout();
            panel1.SuspendLayout();
            pnlQuickActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(241, 226, 223);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnCollection);
            pnlSidebar.Controls.Add(btnRoutines);
            pnlSidebar.Controls.Add(btnTracker);
            pnlSidebar.Controls.Add(btnSkinProfile);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnExpiry);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnWishlist);
            pnlSidebar.Controls.Add(btnFavourites);
            pnlSidebar.Controls.Add(btnBudget);
            pnlSidebar.Controls.Add(btnReviews);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 653);
            pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Georgia", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(85, 65, 61);
            lblLogo.Location = new Point(25, 45);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(217, 43);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "GlowBook";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(120, 91, 87);
            lblSubtitle.Location = new Point(58, 90);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(146, 23);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Skincare Manager";
            lblSubtitle.Click += label1_Click;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlQuickActions);
            pnlMain.Controls.Add(panel1);
            pnlMain.Controls.Add(pnlUpcomingExpiry);
            pnlMain.Controls.Add(pnlMonthlySpending);
            pnlMain.Controls.Add(pnlRoutineProgress);
            pnlMain.Controls.Add(pnlExpiringSoon);
            pnlMain.Controls.Add(pnlTotalProducts);
            pnlMain.Controls.Add(lblDate);
            pnlMain.Controls.Add(lblDescription);
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Location = new Point(250, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(832, 653);
            pnlMain.TabIndex = 3;
            // 
            // pnlTotalProducts
            // 
            pnlTotalProducts.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalProducts.Controls.Add(lblTotalProductsValue);
            pnlTotalProducts.Controls.Add(lblTotalProductsTitle);
            pnlTotalProducts.Location = new Point(35, 125);
            pnlTotalProducts.Name = "pnlTotalProducts";
            pnlTotalProducts.Size = new Size(160, 105);
            pnlTotalProducts.TabIndex = 16;
            pnlTotalProducts.Paint += pnlTotalProducts_Paint;
            // 
            // lblTotalProductsValue
            // 
            lblTotalProductsValue.AutoSize = true;
            lblTotalProductsValue.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblTotalProductsValue.ForeColor = Color.FromArgb(197, 143, 145);
            lblTotalProductsValue.Location = new Point(3, 25);
            lblTotalProductsValue.Name = "lblTotalProductsValue";
            lblTotalProductsValue.Size = new Size(63, 41);
            lblTotalProductsValue.TabIndex = 18;
            lblTotalProductsValue.Text = "24";
            // 
            // lblTotalProductsTitle
            // 
            lblTotalProductsTitle.AutoSize = true;
            lblTotalProductsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalProductsTitle.ForeColor = Color.FromArgb(120, 105, 100);
            lblTotalProductsTitle.Location = new Point(3, 5);
            lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            lblTotalProductsTitle.Size = new Size(103, 20);
            lblTotalProductsTitle.TabIndex = 17;
            lblTotalProductsTitle.Text = "Total Products";
            lblTotalProductsTitle.Click += lblTotalProductsTitle_Click;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(120, 105, 100);
            lblDate.Location = new Point(579, 22);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(241, 23);
            lblDate.TabIndex = 15;
            lblDate.Text = "Wednesday, 4 November 2026";
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSettings.BackColor = Color.FromArgb(197, 143, 145);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 9F);
            btnSettings.ForeColor = Color.White;
            btnSettings.Location = new Point(12, 551);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(15, 0, 0, 0);
            btnSettings.Size = new Size(210, 32);
            btnSettings.TabIndex = 13;
            btnSettings.Text = "Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnReports.BackColor = Color.FromArgb(197, 143, 145);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9F);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(12, 513);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(15, 0, 0, 0);
            btnReports.Size = new Size(210, 32);
            btnReports.TabIndex = 12;
            btnReports.Text = "Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnFavourites
            // 
            btnFavourites.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnFavourites.BackColor = Color.FromArgb(197, 143, 145);
            btnFavourites.Cursor = Cursors.Hand;
            btnFavourites.FlatAppearance.BorderSize = 0;
            btnFavourites.FlatStyle = FlatStyle.Flat;
            btnFavourites.Font = new Font("Segoe UI", 9F);
            btnFavourites.ForeColor = Color.White;
            btnFavourites.Location = new Point(12, 475);
            btnFavourites.Name = "btnFavourites";
            btnFavourites.Padding = new Padding(15, 0, 0, 0);
            btnFavourites.Size = new Size(210, 32);
            btnFavourites.TabIndex = 11;
            btnFavourites.Text = "Favourites";
            btnFavourites.TextAlign = ContentAlignment.MiddleLeft;
            btnFavourites.UseVisualStyleBackColor = false;
            // 
            // btnReviews
            // 
            btnReviews.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnReviews.BackColor = Color.FromArgb(197, 143, 145);
            btnReviews.Cursor = Cursors.Hand;
            btnReviews.FlatAppearance.BorderSize = 0;
            btnReviews.FlatStyle = FlatStyle.Flat;
            btnReviews.Font = new Font("Segoe UI", 9F);
            btnReviews.ForeColor = Color.White;
            btnReviews.Location = new Point(12, 437);
            btnReviews.Name = "btnReviews";
            btnReviews.Padding = new Padding(15, 0, 0, 0);
            btnReviews.Size = new Size(210, 32);
            btnReviews.TabIndex = 10;
            btnReviews.Text = "Product Reviews";
            btnReviews.TextAlign = ContentAlignment.MiddleLeft;
            btnReviews.UseVisualStyleBackColor = false;
            // 
            // btnBudget
            // 
            btnBudget.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnBudget.BackColor = Color.FromArgb(197, 143, 145);
            btnBudget.Cursor = Cursors.Hand;
            btnBudget.FlatAppearance.BorderSize = 0;
            btnBudget.FlatStyle = FlatStyle.Flat;
            btnBudget.Font = new Font("Segoe UI", 9F);
            btnBudget.ForeColor = Color.White;
            btnBudget.Location = new Point(12, 399);
            btnBudget.Name = "btnBudget";
            btnBudget.Padding = new Padding(15, 0, 0, 0);
            btnBudget.Size = new Size(210, 32);
            btnBudget.TabIndex = 9;
            btnBudget.Text = "Budget Manager";
            btnBudget.TextAlign = ContentAlignment.MiddleLeft;
            btnBudget.UseVisualStyleBackColor = false;
            // 
            // btnWishlist
            // 
            btnWishlist.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnWishlist.BackColor = Color.FromArgb(197, 143, 145);
            btnWishlist.Cursor = Cursors.Hand;
            btnWishlist.FlatAppearance.BorderSize = 0;
            btnWishlist.FlatStyle = FlatStyle.Flat;
            btnWishlist.Font = new Font("Segoe UI", 9F);
            btnWishlist.ForeColor = Color.White;
            btnWishlist.Location = new Point(12, 361);
            btnWishlist.Name = "btnWishlist";
            btnWishlist.Padding = new Padding(15, 0, 0, 0);
            btnWishlist.Size = new Size(210, 32);
            btnWishlist.TabIndex = 8;
            btnWishlist.Text = "Wishlist";
            btnWishlist.TextAlign = ContentAlignment.MiddleLeft;
            btnWishlist.UseVisualStyleBackColor = false;
            // 
            // btnExpiry
            // 
            btnExpiry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnExpiry.BackColor = Color.FromArgb(197, 143, 145);
            btnExpiry.Cursor = Cursors.Hand;
            btnExpiry.FlatAppearance.BorderSize = 0;
            btnExpiry.FlatStyle = FlatStyle.Flat;
            btnExpiry.Font = new Font("Segoe UI", 9F);
            btnExpiry.ForeColor = Color.White;
            btnExpiry.Location = new Point(12, 323);
            btnExpiry.Name = "btnExpiry";
            btnExpiry.Padding = new Padding(15, 0, 0, 0);
            btnExpiry.Size = new Size(210, 32);
            btnExpiry.TabIndex = 7;
            btnExpiry.Text = "Expiry Reminders";
            btnExpiry.TextAlign = ContentAlignment.MiddleLeft;
            btnExpiry.UseVisualStyleBackColor = false;
            // 
            // btnSkinProfile
            // 
            btnSkinProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSkinProfile.BackColor = Color.FromArgb(197, 143, 145);
            btnSkinProfile.Cursor = Cursors.Hand;
            btnSkinProfile.FlatAppearance.BorderSize = 0;
            btnSkinProfile.FlatStyle = FlatStyle.Flat;
            btnSkinProfile.Font = new Font("Segoe UI", 9F);
            btnSkinProfile.ForeColor = Color.White;
            btnSkinProfile.Location = new Point(12, 285);
            btnSkinProfile.Name = "btnSkinProfile";
            btnSkinProfile.Padding = new Padding(15, 0, 0, 0);
            btnSkinProfile.Size = new Size(210, 32);
            btnSkinProfile.TabIndex = 6;
            btnSkinProfile.Text = "Skin Profile";
            btnSkinProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnSkinProfile.UseVisualStyleBackColor = false;
            // 
            // btnTracker
            // 
            btnTracker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnTracker.BackColor = Color.FromArgb(197, 143, 145);
            btnTracker.Cursor = Cursors.Hand;
            btnTracker.FlatAppearance.BorderSize = 0;
            btnTracker.FlatStyle = FlatStyle.Flat;
            btnTracker.Font = new Font("Segoe UI", 9F);
            btnTracker.ForeColor = Color.White;
            btnTracker.Location = new Point(12, 247);
            btnTracker.Name = "btnTracker";
            btnTracker.Padding = new Padding(15, 0, 0, 0);
            btnTracker.Size = new Size(210, 32);
            btnTracker.TabIndex = 5;
            btnTracker.Text = "Routine Tracker";
            btnTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnTracker.UseVisualStyleBackColor = false;
            // 
            // btnRoutines
            // 
            btnRoutines.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRoutines.BackColor = Color.FromArgb(197, 143, 145);
            btnRoutines.Cursor = Cursors.Hand;
            btnRoutines.FlatAppearance.BorderSize = 0;
            btnRoutines.FlatStyle = FlatStyle.Flat;
            btnRoutines.Font = new Font("Segoe UI", 9F);
            btnRoutines.ForeColor = Color.White;
            btnRoutines.Location = new Point(12, 209);
            btnRoutines.Name = "btnRoutines";
            btnRoutines.Padding = new Padding(15, 0, 0, 0);
            btnRoutines.Size = new Size(210, 32);
            btnRoutines.TabIndex = 4;
            btnRoutines.Text = "Routine Planner";
            btnRoutines.TextAlign = ContentAlignment.MiddleLeft;
            btnRoutines.UseVisualStyleBackColor = false;
            // 
            // btnCollection
            // 
            btnCollection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCollection.BackColor = Color.FromArgb(197, 143, 145);
            btnCollection.Cursor = Cursors.Hand;
            btnCollection.FlatAppearance.BorderSize = 0;
            btnCollection.FlatStyle = FlatStyle.Flat;
            btnCollection.Font = new Font("Segoe UI", 9F);
            btnCollection.ForeColor = Color.White;
            btnCollection.Location = new Point(12, 168);
            btnCollection.Name = "btnCollection";
            btnCollection.Padding = new Padding(15, 0, 0, 0);
            btnCollection.Size = new Size(210, 32);
            btnCollection.TabIndex = 3;
            btnCollection.Text = "My Collection";
            btnCollection.TextAlign = ContentAlignment.MiddleLeft;
            btnCollection.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.BackColor = Color.FromArgb(197, 143, 145);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(12, 130);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(15, 0, 0, 0);
            btnDashboard.Size = new Size(210, 32);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "⌂   Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(145, 105, 101);
            lblDescription.Location = new Point(38, 90);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(340, 28);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Your skincare journey, all in one place.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Georgia", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(55, 44, 42);
            lblWelcome.Location = new Point(35, 35);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(392, 54);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Good morning!";
            // 
            // pnlExpiringSoon
            // 
            pnlExpiringSoon.BorderStyle = BorderStyle.FixedSingle;
            pnlExpiringSoon.Controls.Add(lblExpiringSoonValue);
            pnlExpiringSoon.Controls.Add(lblExpiringSoonTitle);
            pnlExpiringSoon.Location = new Point(205, 125);
            pnlExpiringSoon.Name = "pnlExpiringSoon";
            pnlExpiringSoon.Size = new Size(160, 105);
            pnlExpiringSoon.TabIndex = 17;
            // 
            // lblExpiringSoonValue
            // 
            lblExpiringSoonValue.AutoSize = true;
            lblExpiringSoonValue.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblExpiringSoonValue.ForeColor = Color.FromArgb(197, 143, 145);
            lblExpiringSoonValue.Location = new Point(3, 25);
            lblExpiringSoonValue.Name = "lblExpiringSoonValue";
            lblExpiringSoonValue.Size = new Size(65, 41);
            lblExpiringSoonValue.TabIndex = 18;
            lblExpiringSoonValue.Text = "03";
            // 
            // lblExpiringSoonTitle
            // 
            lblExpiringSoonTitle.AutoSize = true;
            lblExpiringSoonTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExpiringSoonTitle.ForeColor = Color.FromArgb(120, 105, 100);
            lblExpiringSoonTitle.Location = new Point(3, 5);
            lblExpiringSoonTitle.Name = "lblExpiringSoonTitle";
            lblExpiringSoonTitle.Size = new Size(101, 20);
            lblExpiringSoonTitle.TabIndex = 17;
            lblExpiringSoonTitle.Text = "Expiring Soon";
            lblExpiringSoonTitle.Click += label2_Click;
            // 
            // pnlRoutineProgress
            // 
            pnlRoutineProgress.BorderStyle = BorderStyle.FixedSingle;
            pnlRoutineProgress.Controls.Add(lblRoutineProgressValue);
            pnlRoutineProgress.Controls.Add(lblRoutineProgressTitle);
            pnlRoutineProgress.Location = new Point(375, 125);
            pnlRoutineProgress.Name = "pnlRoutineProgress";
            pnlRoutineProgress.Size = new Size(160, 105);
            pnlRoutineProgress.TabIndex = 18;
            // 
            // lblRoutineProgressValue
            // 
            lblRoutineProgressValue.AutoSize = true;
            lblRoutineProgressValue.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblRoutineProgressValue.ForeColor = Color.FromArgb(197, 143, 145);
            lblRoutineProgressValue.Location = new Point(3, 25);
            lblRoutineProgressValue.Name = "lblRoutineProgressValue";
            lblRoutineProgressValue.Size = new Size(94, 41);
            lblRoutineProgressValue.TabIndex = 18;
            lblRoutineProgressValue.Text = "85%";
            // 
            // lblRoutineProgressTitle
            // 
            lblRoutineProgressTitle.AutoSize = true;
            lblRoutineProgressTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoutineProgressTitle.ForeColor = Color.FromArgb(120, 105, 100);
            lblRoutineProgressTitle.Location = new Point(3, 5);
            lblRoutineProgressTitle.Name = "lblRoutineProgressTitle";
            lblRoutineProgressTitle.Size = new Size(120, 20);
            lblRoutineProgressTitle.TabIndex = 17;
            lblRoutineProgressTitle.Text = "Routine Progress";
            // 
            // pnlMonthlySpending
            // 
            pnlMonthlySpending.BorderStyle = BorderStyle.FixedSingle;
            pnlMonthlySpending.Controls.Add(lblMonthlySpendingValue);
            pnlMonthlySpending.Controls.Add(lblMonthlySpendingTitle);
            pnlMonthlySpending.Location = new Point(545, 125);
            pnlMonthlySpending.Name = "pnlMonthlySpending";
            pnlMonthlySpending.Size = new Size(160, 105);
            pnlMonthlySpending.TabIndex = 19;
            // 
            // lblMonthlySpendingValue
            // 
            lblMonthlySpendingValue.AutoSize = true;
            lblMonthlySpendingValue.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblMonthlySpendingValue.ForeColor = Color.FromArgb(197, 143, 145);
            lblMonthlySpendingValue.Location = new Point(3, 25);
            lblMonthlySpendingValue.Name = "lblMonthlySpendingValue";
            lblMonthlySpendingValue.Size = new Size(144, 34);
            lblMonthlySpendingValue.TabIndex = 18;
            lblMonthlySpendingValue.Text = "AED 250";
            // 
            // lblMonthlySpendingTitle
            // 
            lblMonthlySpendingTitle.AutoSize = true;
            lblMonthlySpendingTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonthlySpendingTitle.ForeColor = Color.FromArgb(120, 105, 100);
            lblMonthlySpendingTitle.Location = new Point(3, 5);
            lblMonthlySpendingTitle.Name = "lblMonthlySpendingTitle";
            lblMonthlySpendingTitle.Size = new Size(130, 20);
            lblMonthlySpendingTitle.TabIndex = 17;
            lblMonthlySpendingTitle.Text = "Monthly Spending";
            // 
            // pnlUpcomingExpiry
            // 
            pnlUpcomingExpiry.Controls.Add(lblExpiryDate2);
            pnlUpcomingExpiry.Controls.Add(lblExpiryProduct2);
            pnlUpcomingExpiry.Controls.Add(lblExpiryDate1);
            pnlUpcomingExpiry.Controls.Add(lblExpiryProduct1);
            pnlUpcomingExpiry.Controls.Add(lblUpcomingExpiryTitle);
            pnlUpcomingExpiry.Location = new Point(289, 265);
            pnlUpcomingExpiry.Name = "pnlUpcomingExpiry";
            pnlUpcomingExpiry.Size = new Size(246, 242);
            pnlUpcomingExpiry.TabIndex = 20;
            // 
            // lblUpcomingExpiryTitle
            // 
            lblUpcomingExpiryTitle.AutoSize = true;
            lblUpcomingExpiryTitle.Font = new Font("Georgia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpcomingExpiryTitle.ForeColor = Color.FromArgb(85, 65, 61);
            lblUpcomingExpiryTitle.Location = new Point(14, 15);
            lblUpcomingExpiryTitle.Name = "lblUpcomingExpiryTitle";
            lblUpcomingExpiryTitle.Size = new Size(218, 27);
            lblUpcomingExpiryTitle.TabIndex = 0;
            lblUpcomingExpiryTitle.Text = "Upcoming Expiry";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblActivity3);
            panel1.Controls.Add(lblActivity2);
            panel1.Controls.Add(lblActivity1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(35, 265);
            panel1.Name = "panel1";
            panel1.Size = new Size(233, 242);
            panel1.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(85, 65, 61);
            label1.Location = new Point(18, 15);
            label1.Name = "label1";
            label1.Size = new Size(188, 27);
            label1.TabIndex = 0;
            label1.Text = "Recent Activity";
            // 
            // lblActivity1
            // 
            lblActivity1.AutoSize = true;
            lblActivity1.ForeColor = Color.FromArgb(85, 65, 61);
            lblActivity1.Location = new Point(18, 58);
            lblActivity1.Name = "lblActivity1";
            lblActivity1.Size = new Size(207, 20);
            lblActivity1.TabIndex = 1;
            lblActivity1.Text = "✓ Morning routine completed";
            // 
            // lblActivity2
            // 
            lblActivity2.AutoSize = true;
            lblActivity2.ForeColor = Color.FromArgb(85, 65, 61);
            lblActivity2.Location = new Point(18, 96);
            lblActivity2.Name = "lblActivity2";
            lblActivity2.Size = new Size(161, 20);
            lblActivity2.TabIndex = 2;
            lblActivity2.Text = "＋ New product added";
            // 
            // lblActivity3
            // 
            lblActivity3.AutoSize = true;
            lblActivity3.ForeColor = Color.FromArgb(85, 65, 61);
            lblActivity3.Location = new Point(18, 134);
            lblActivity3.Name = "lblActivity3";
            lblActivity3.Size = new Size(202, 20);
            lblActivity3.TabIndex = 3;
            lblActivity3.Text = "♡ Evening routine completed";
            // 
            // lblExpiryProduct1
            // 
            lblExpiryProduct1.AutoSize = true;
            lblExpiryProduct1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpiryProduct1.ForeColor = Color.FromArgb(85, 65, 61);
            lblExpiryProduct1.Location = new Point(14, 58);
            lblExpiryProduct1.Name = "lblExpiryProduct1";
            lblExpiryProduct1.Size = new Size(126, 20);
            lblExpiryProduct1.TabIndex = 2;
            lblExpiryProduct1.Text = "Vitamin C Serum";
            // 
            // lblExpiryDate1
            // 
            lblExpiryDate1.AutoSize = true;
            lblExpiryDate1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExpiryDate1.ForeColor = Color.FromArgb(85, 65, 61);
            lblExpiryDate1.Location = new Point(14, 78);
            lblExpiryDate1.Name = "lblExpiryDate1";
            lblExpiryDate1.Size = new Size(146, 20);
            lblExpiryDate1.TabIndex = 3;
            lblExpiryDate1.Text = "Expires: 15 Nov 2026";
            // 
            // lblExpiryProduct2
            // 
            lblExpiryProduct2.AutoSize = true;
            lblExpiryProduct2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpiryProduct2.ForeColor = Color.FromArgb(85, 65, 61);
            lblExpiryProduct2.Location = new Point(14, 124);
            lblExpiryProduct2.Name = "lblExpiryProduct2";
            lblExpiryProduct2.Size = new Size(152, 20);
            lblExpiryProduct2.TabIndex = 4;
            lblExpiryProduct2.Text = "Retinol Night Cream";
            // 
            // lblExpiryDate2
            // 
            lblExpiryDate2.AutoSize = true;
            lblExpiryDate2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExpiryDate2.ForeColor = Color.FromArgb(85, 65, 61);
            lblExpiryDate2.Location = new Point(14, 146);
            lblExpiryDate2.Name = "lblExpiryDate2";
            lblExpiryDate2.Size = new Size(146, 20);
            lblExpiryDate2.TabIndex = 5;
            lblExpiryDate2.Text = "Expires: 22 Nov 2026";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.Controls.Add(btnViewCollection);
            pnlQuickActions.Controls.Add(btnAddRoutine);
            pnlQuickActions.Controls.Add(btnAddProduct);
            pnlQuickActions.Controls.Add(lblQuickActions);
            pnlQuickActions.Location = new Point(35, 535);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(670, 95);
            pnlQuickActions.TabIndex = 22;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActions.ForeColor = Color.FromArgb(85, 65, 61);
            lblQuickActions.Location = new Point(18, 10);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(154, 24);
            lblQuickActions.TabIndex = 0;
            lblQuickActions.Text = "Quick Actions";
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.FromArgb(241, 226, 223);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.ForeColor = Color.FromArgb(85, 65, 61);
            btnAddProduct.Location = new Point(18, 48);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(180, 32);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "+ Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // btnAddRoutine
            // 
            btnAddRoutine.BackColor = Color.FromArgb(241, 226, 223);
            btnAddRoutine.Cursor = Cursors.Hand;
            btnAddRoutine.FlatAppearance.BorderSize = 0;
            btnAddRoutine.FlatStyle = FlatStyle.Flat;
            btnAddRoutine.ForeColor = Color.FromArgb(85, 65, 61);
            btnAddRoutine.Location = new Point(214, 48);
            btnAddRoutine.Name = "btnAddRoutine";
            btnAddRoutine.Size = new Size(180, 32);
            btnAddRoutine.TabIndex = 2;
            btnAddRoutine.Text = "+ Add Routine";
            btnAddRoutine.UseVisualStyleBackColor = false;
            // 
            // btnViewCollection
            // 
            btnViewCollection.BackColor = Color.FromArgb(241, 226, 223);
            btnViewCollection.Cursor = Cursors.Hand;
            btnViewCollection.FlatAppearance.BorderSize = 0;
            btnViewCollection.FlatStyle = FlatStyle.Flat;
            btnViewCollection.ForeColor = Color.FromArgb(85, 65, 61);
            btnViewCollection.Location = new Point(432, 48);
            btnViewCollection.Name = "btnViewCollection";
            btnViewCollection.Size = new Size(180, 32);
            btnViewCollection.TabIndex = 3;
            btnViewCollection.Text = "View Collection";
            btnViewCollection.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 242);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlMain);
            Controls.Add(lblSubtitle);
            Controls.Add(lblLogo);
            Controls.Add(pnlSidebar);
            MaximumSize = new Size(1100, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GlowBook - Skincare Manager";
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlTotalProducts.ResumeLayout(false);
            pnlTotalProducts.PerformLayout();
            pnlExpiringSoon.ResumeLayout(false);
            pnlExpiringSoon.PerformLayout();
            pnlRoutineProgress.ResumeLayout(false);
            pnlRoutineProgress.PerformLayout();
            pnlMonthlySpending.ResumeLayout(false);
            pnlMonthlySpending.PerformLayout();
            pnlUpcomingExpiry.ResumeLayout(false);
            pnlUpcomingExpiry.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblSubtitle;
        private Panel pnlMain;
        private Label lblDescription;
        private Label lblWelcome;
        private Button btnDashboard;
        private Button btnCollection;
        private Button btnExpiry;
        private Button btnSkinProfile;
        private Button btnTracker;
        private Button btnRoutines;
        private Button btnWishlist;
        private Button btnBudget;
        private Button btnSettings;
        private Button btnReports;
        private Button btnFavourites;
        private Button btnReviews;
        private Label lblDate;
        private Panel pnlTotalProducts;
        private Label lblTotalProductsValue;
        private Label lblTotalProductsTitle;
        private Panel pnlExpiringSoon;
        private Label lblExpiringSoonValue;
        private Label lblExpiringSoonTitle;
        private Panel pnlMonthlySpending;
        private Label lblMonthlySpendingValue;
        private Label lblMonthlySpendingTitle;
        private Panel pnlRoutineProgress;
        private Label lblRoutineProgressValue;
        private Label lblRoutineProgressTitle;
        private Panel pnlUpcomingExpiry;
        private Label lblUpcomingExpiryTitle;
        private Panel panel1;
        private Label label1;
        private Label lblActivity3;
        private Label lblActivity2;
        private Label lblActivity1;
        private Label lblExpiryDate1;
        private Label lblExpiryProduct1;
        private Panel pnlQuickActions;
        private Label lblExpiryDate2;
        private Label lblExpiryProduct2;
        private Label lblQuickActions;
        private Button btnAddRoutine;
        private Button btnAddProduct;
        private Button btnViewCollection;
    }
}
