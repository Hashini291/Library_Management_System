namespace Library.Forms
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnNavReports = new Button();
            btnNavUsers = new Button();
            btnNavFines = new Button();
            btnNavReturn = new Button();
            btnNavIssue = new Button();
            btnNavMembers = new Button();
            btnNavBooks = new Button();
            btnNavDashboard = new Button();
            lblLoggedUser = new Label();
            lblAppTitle = new Label();
            pnlHeader = new Panel();
            lblDateTime = new Label();
            lblPageTitle = new Label();
            pnlCardBooks = new Panel();
            lblCardBooksTitle = new Label();
            lblCardBooksCount = new Label();
            pnlCardMembers = new Panel();
            lblCardMembersTitle = new Label();
            lblCardMembersCount = new Label();
            pnlCardLoans = new Panel();
            lblCardLoansTitle = new Label();
            lblCardLoansCount = new Label();
            pnlCardOverdue = new Panel();
            lblCardOverdueTitle = new Label();
            lblCardOverdueCount = new Label();
            dgvRecentLoans = new DataGridView();
            lblRecentTitle = new Label();
            pnlQuickActions = new Panel();
            btnQuickMember = new Button();
            btnQuickReturn = new Button();
            btnQuickIssue = new Button();
            lblQuickTitle = new Label();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlCardBooks.SuspendLayout();
            pnlCardMembers.SuspendLayout();
            pnlCardLoans.SuspendLayout();
            pnlCardOverdue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentLoans).BeginInit();
            pnlQuickActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DarkBlue;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnNavReports);
            pnlSidebar.Controls.Add(btnNavUsers);
            pnlSidebar.Controls.Add(btnNavFines);
            pnlSidebar.Controls.Add(btnNavReturn);
            pnlSidebar.Controls.Add(btnNavIssue);
            pnlSidebar.Controls.Add(btnNavMembers);
            pnlSidebar.Controls.Add(btnNavBooks);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(lblLoggedUser);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 660);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(255, 128, 0);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 571);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 40);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "🚪  Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // btnNavReports
            // 
            btnNavReports.BackColor = Color.Blue;
            btnNavReports.Cursor = Cursors.Hand;
            btnNavReports.FlatAppearance.BorderSize = 0;
            btnNavReports.FlatStyle = FlatStyle.Flat;
            btnNavReports.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavReports.ForeColor = Color.White;
            btnNavReports.Location = new Point(11, 473);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Padding = new Padding(15, 0, 0, 0);
            btnNavReports.Size = new Size(200, 40);
            btnNavReports.TabIndex = 9;
            btnNavReports.Text = "📊  Reports";
            btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReports.UseVisualStyleBackColor = false;
            btnNavReports.Click += btnNavReports_Click_1;
            // 
            // btnNavUsers
            // 
            btnNavUsers.BackColor = Color.Blue;
            btnNavUsers.Cursor = Cursors.Hand;
            btnNavUsers.FlatAppearance.BorderSize = 0;
            btnNavUsers.FlatStyle = FlatStyle.Flat;
            btnNavUsers.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavUsers.ForeColor = Color.White;
            btnNavUsers.Location = new Point(11, 427);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Padding = new Padding(15, 0, 0, 0);
            btnNavUsers.Size = new Size(200, 40);
            btnNavUsers.TabIndex = 8;
            btnNavUsers.Text = "⚙️  Users";
            btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnNavUsers.UseVisualStyleBackColor = false;
            btnNavUsers.Click += btnNavUsers_Click_1;
            // 
            // btnNavFines
            // 
            btnNavFines.BackColor = Color.Blue;
            btnNavFines.Cursor = Cursors.Hand;
            btnNavFines.FlatAppearance.BorderSize = 0;
            btnNavFines.FlatStyle = FlatStyle.Flat;
            btnNavFines.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavFines.ForeColor = Color.White;
            btnNavFines.Location = new Point(11, 381);
            btnNavFines.Name = "btnNavFines";
            btnNavFines.Padding = new Padding(15, 0, 0, 0);
            btnNavFines.Size = new Size(200, 40);
            btnNavFines.TabIndex = 7;
            btnNavFines.Text = "💰  Fine Payments";
            btnNavFines.TextAlign = ContentAlignment.MiddleLeft;
            btnNavFines.UseVisualStyleBackColor = false;
            btnNavFines.Click += btnNavFines_Click_1;
            // 
            // btnNavReturn
            // 
            btnNavReturn.BackColor = Color.Blue;
            btnNavReturn.Cursor = Cursors.Hand;
            btnNavReturn.FlatAppearance.BorderSize = 0;
            btnNavReturn.FlatStyle = FlatStyle.Flat;
            btnNavReturn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavReturn.ForeColor = Color.White;
            btnNavReturn.Location = new Point(11, 335);
            btnNavReturn.Name = "btnNavReturn";
            btnNavReturn.Padding = new Padding(15, 0, 0, 0);
            btnNavReturn.Size = new Size(200, 40);
            btnNavReturn.TabIndex = 6;
            btnNavReturn.Text = "📥  Return Book";
            btnNavReturn.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReturn.UseVisualStyleBackColor = false;
            btnNavReturn.Click += btnNavReturn_Click_1;
            // 
            // btnNavIssue
            // 
            btnNavIssue.BackColor = Color.Blue;
            btnNavIssue.Cursor = Cursors.Hand;
            btnNavIssue.FlatAppearance.BorderSize = 0;
            btnNavIssue.FlatStyle = FlatStyle.Flat;
            btnNavIssue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavIssue.ForeColor = Color.White;
            btnNavIssue.Location = new Point(11, 289);
            btnNavIssue.Name = "btnNavIssue";
            btnNavIssue.Padding = new Padding(15, 0, 0, 0);
            btnNavIssue.Size = new Size(200, 40);
            btnNavIssue.TabIndex = 5;
            btnNavIssue.Text = "📤  Issue Book";
            btnNavIssue.TextAlign = ContentAlignment.MiddleLeft;
            btnNavIssue.UseVisualStyleBackColor = false;
            btnNavIssue.Click += btnNavIssue_Click_1;
            // 
            // btnNavMembers
            // 
            btnNavMembers.BackColor = Color.Blue;
            btnNavMembers.Cursor = Cursors.Hand;
            btnNavMembers.FlatAppearance.BorderSize = 0;
            btnNavMembers.FlatStyle = FlatStyle.Flat;
            btnNavMembers.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavMembers.ForeColor = Color.White;
            btnNavMembers.Location = new Point(11, 234);
            btnNavMembers.Name = "btnNavMembers";
            btnNavMembers.Padding = new Padding(15, 0, 0, 0);
            btnNavMembers.Size = new Size(200, 40);
            btnNavMembers.TabIndex = 4;
            btnNavMembers.Text = "👥  Members";
            btnNavMembers.TextAlign = ContentAlignment.MiddleLeft;
            btnNavMembers.UseVisualStyleBackColor = false;
            btnNavMembers.Click += btnNavMembers_Click_1;
            // 
            // btnNavBooks
            // 
            btnNavBooks.BackColor = Color.Blue;
            btnNavBooks.Cursor = Cursors.Hand;
            btnNavBooks.FlatAppearance.BorderSize = 0;
            btnNavBooks.FlatStyle = FlatStyle.Flat;
            btnNavBooks.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavBooks.ForeColor = Color.White;
            btnNavBooks.Location = new Point(11, 178);
            btnNavBooks.Name = "btnNavBooks";
            btnNavBooks.Padding = new Padding(15, 0, 0, 0);
            btnNavBooks.Size = new Size(200, 40);
            btnNavBooks.TabIndex = 3;
            btnNavBooks.Text = "📖  Books";
            btnNavBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnNavBooks.UseVisualStyleBackColor = false;
            btnNavBooks.Click += btnNavBooks_Click_1;
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.BackColor = Color.Blue;
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Location = new Point(11, 123);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(15, 0, 0, 0);
            btnNavDashboard.Size = new Size(200, 40);
            btnNavDashboard.TabIndex = 2;
            btnNavDashboard.Text = "🏠  Dashboard";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click_1;
            // 
            // lblLoggedUser
            // 
            lblLoggedUser.AutoSize = true;
            lblLoggedUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoggedUser.ForeColor = Color.Blue;
            lblLoggedUser.Location = new Point(12, 77);
            lblLoggedUser.Name = "lblLoggedUser";
            lblLoggedUser.Size = new Size(82, 20);
            lblLoggedUser.TabIndex = 1;
            lblLoggedUser.Text = "👤 Admin";
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(30, 30);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(156, 38);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "📚 Library";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.DarkBlue;
            pnlHeader.Controls.Add(lblDateTime);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Location = new Point(220, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1160, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(913, 29);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(161, 20);
            lblDateTime.TabIndex = 1;
            lblDateTime.Text = "Sunday, 15 March 2026";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(21, 11);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(159, 38);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Dashboard";
            // 
            // pnlCardBooks
            // 
            pnlCardBooks.BackColor = Color.Violet;
            pnlCardBooks.Controls.Add(lblCardBooksTitle);
            pnlCardBooks.Controls.Add(lblCardBooksCount);
            pnlCardBooks.Location = new Point(241, 93);
            pnlCardBooks.Name = "pnlCardBooks";
            pnlCardBooks.Size = new Size(287, 151);
            pnlCardBooks.TabIndex = 2;
            // 
            // lblCardBooksTitle
            // 
            lblCardBooksTitle.AutoSize = true;
            lblCardBooksTitle.ForeColor = Color.FromArgb(64, 64, 0);
            lblCardBooksTitle.Location = new Point(20, 65);
            lblCardBooksTitle.Name = "lblCardBooksTitle";
            lblCardBooksTitle.Size = new Size(86, 20);
            lblCardBooksTitle.TabIndex = 1;
            lblCardBooksTitle.Text = "Total Books";
            // 
            // lblCardBooksCount
            // 
            lblCardBooksCount.AutoSize = true;
            lblCardBooksCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardBooksCount.ForeColor = Color.Navy;
            lblCardBooksCount.Location = new Point(39, 8);
            lblCardBooksCount.Name = "lblCardBooksCount";
            lblCardBooksCount.Size = new Size(22, 28);
            lblCardBooksCount.TabIndex = 0;
            lblCardBooksCount.Text = "..";
            // 
            // pnlCardMembers
            // 
            pnlCardMembers.BackColor = Color.Lime;
            pnlCardMembers.Controls.Add(lblCardMembersTitle);
            pnlCardMembers.Controls.Add(lblCardMembersCount);
            pnlCardMembers.Location = new Point(543, 93);
            pnlCardMembers.Name = "pnlCardMembers";
            pnlCardMembers.Size = new Size(261, 151);
            pnlCardMembers.TabIndex = 3;
            // 
            // lblCardMembersTitle
            // 
            lblCardMembersTitle.AutoSize = true;
            lblCardMembersTitle.ForeColor = Color.FromArgb(64, 64, 0);
            lblCardMembersTitle.Location = new Point(32, 65);
            lblCardMembersTitle.Name = "lblCardMembersTitle";
            lblCardMembersTitle.Size = new Size(108, 20);
            lblCardMembersTitle.TabIndex = 2;
            lblCardMembersTitle.Text = "Total Members";
            // 
            // lblCardMembersCount
            // 
            lblCardMembersCount.AutoSize = true;
            lblCardMembersCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardMembersCount.ForeColor = Color.Navy;
            lblCardMembersCount.Location = new Point(32, 8);
            lblCardMembersCount.Name = "lblCardMembersCount";
            lblCardMembersCount.Size = new Size(22, 28);
            lblCardMembersCount.TabIndex = 1;
            lblCardMembersCount.Text = "..";
            // 
            // pnlCardLoans
            // 
            pnlCardLoans.BackColor = Color.FromArgb(255, 128, 0);
            pnlCardLoans.Controls.Add(lblCardLoansTitle);
            pnlCardLoans.Controls.Add(lblCardLoansCount);
            pnlCardLoans.Location = new Point(820, 93);
            pnlCardLoans.Name = "pnlCardLoans";
            pnlCardLoans.Size = new Size(267, 151);
            pnlCardLoans.TabIndex = 4;
            // 
            // lblCardLoansTitle
            // 
            lblCardLoansTitle.AutoSize = true;
            lblCardLoansTitle.ForeColor = Color.FromArgb(64, 64, 0);
            lblCardLoansTitle.Location = new Point(29, 65);
            lblCardLoansTitle.Name = "lblCardLoansTitle";
            lblCardLoansTitle.Size = new Size(92, 20);
            lblCardLoansTitle.TabIndex = 3;
            lblCardLoansTitle.Text = "Active Loans";
            // 
            // lblCardLoansCount
            // 
            lblCardLoansCount.AutoSize = true;
            lblCardLoansCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardLoansCount.ForeColor = Color.Navy;
            lblCardLoansCount.Location = new Point(29, 8);
            lblCardLoansCount.Name = "lblCardLoansCount";
            lblCardLoansCount.Size = new Size(22, 28);
            lblCardLoansCount.TabIndex = 2;
            lblCardLoansCount.Text = "..";
            // 
            // pnlCardOverdue
            // 
            pnlCardOverdue.BackColor = Color.FromArgb(255, 128, 128);
            pnlCardOverdue.Controls.Add(lblCardOverdueTitle);
            pnlCardOverdue.Controls.Add(lblCardOverdueCount);
            pnlCardOverdue.Location = new Point(1103, 93);
            pnlCardOverdue.Name = "pnlCardOverdue";
            pnlCardOverdue.Size = new Size(267, 151);
            pnlCardOverdue.TabIndex = 5;
            // 
            // lblCardOverdueTitle
            // 
            lblCardOverdueTitle.AutoSize = true;
            lblCardOverdueTitle.ForeColor = Color.FromArgb(64, 64, 0);
            lblCardOverdueTitle.Location = new Point(30, 65);
            lblCardOverdueTitle.Name = "lblCardOverdueTitle";
            lblCardOverdueTitle.Size = new Size(109, 20);
            lblCardOverdueTitle.TabIndex = 4;
            lblCardOverdueTitle.Text = "Overdue Books";
            // 
            // lblCardOverdueCount
            // 
            lblCardOverdueCount.AutoSize = true;
            lblCardOverdueCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardOverdueCount.ForeColor = Color.Navy;
            lblCardOverdueCount.Location = new Point(42, 8);
            lblCardOverdueCount.Name = "lblCardOverdueCount";
            lblCardOverdueCount.Size = new Size(22, 28);
            lblCardOverdueCount.TabIndex = 3;
            lblCardOverdueCount.Text = "..";
            // 
            // dgvRecentLoans
            // 
            dgvRecentLoans.AllowUserToAddRows = false;
            dgvRecentLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentLoans.BackgroundColor = Color.Silver;
            dgvRecentLoans.BorderStyle = BorderStyle.None;
            dgvRecentLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentLoans.Location = new Point(240, 320);
            dgvRecentLoans.Name = "dgvRecentLoans";
            dgvRecentLoans.ReadOnly = true;
            dgvRecentLoans.RowHeadersVisible = false;
            dgvRecentLoans.RowHeadersWidth = 51;
            dgvRecentLoans.Size = new Size(564, 300);
            dgvRecentLoans.TabIndex = 6;
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentTitle.ForeColor = Color.FromArgb(128, 128, 255);
            lblRecentTitle.Location = new Point(240, 282);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(193, 31);
            lblRecentTitle.TabIndex = 7;
            lblRecentTitle.Text = "📋 Recent Loans";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.Silver;
            pnlQuickActions.Controls.Add(btnQuickMember);
            pnlQuickActions.Controls.Add(btnQuickReturn);
            pnlQuickActions.Controls.Add(btnQuickIssue);
            pnlQuickActions.Location = new Point(820, 320);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(550, 300);
            pnlQuickActions.TabIndex = 8;
            // 
            // btnQuickMember
            // 
            btnQuickMember.BackColor = Color.Cyan;
            btnQuickMember.Cursor = Cursors.Hand;
            btnQuickMember.FlatAppearance.BorderSize = 0;
            btnQuickMember.FlatStyle = FlatStyle.Flat;
            btnQuickMember.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuickMember.ForeColor = Color.FromArgb(64, 0, 64);
            btnQuickMember.Location = new Point(29, 185);
            btnQuickMember.Name = "btnQuickMember";
            btnQuickMember.Size = new Size(270, 71);
            btnQuickMember.TabIndex = 2;
            btnQuickMember.Text = "👤 Add Member";
            btnQuickMember.UseVisualStyleBackColor = false;
            btnQuickMember.Click += btnQuickMember_Click_1;
            // 
            // btnQuickReturn
            // 
            btnQuickReturn.BackColor = Color.Cyan;
            btnQuickReturn.Cursor = Cursors.Hand;
            btnQuickReturn.FlatAppearance.BorderSize = 0;
            btnQuickReturn.FlatStyle = FlatStyle.Flat;
            btnQuickReturn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuickReturn.ForeColor = Color.DarkGreen;
            btnQuickReturn.Location = new Point(29, 93);
            btnQuickReturn.Name = "btnQuickReturn";
            btnQuickReturn.Size = new Size(270, 69);
            btnQuickReturn.TabIndex = 1;
            btnQuickReturn.Text = "📥 Return Book";
            btnQuickReturn.UseVisualStyleBackColor = false;
            btnQuickReturn.Click += btnQuickReturn_Click_1;
            // 
            // btnQuickIssue
            // 
            btnQuickIssue.BackColor = Color.Cyan;
            btnQuickIssue.Cursor = Cursors.Hand;
            btnQuickIssue.FlatAppearance.BorderSize = 0;
            btnQuickIssue.FlatStyle = FlatStyle.Flat;
            btnQuickIssue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuickIssue.Location = new Point(29, 15);
            btnQuickIssue.Name = "btnQuickIssue";
            btnQuickIssue.Size = new Size(270, 67);
            btnQuickIssue.TabIndex = 0;
            btnQuickIssue.Text = "📤 Issue Book";
            btnQuickIssue.UseVisualStyleBackColor = false;
            btnQuickIssue.Click += btnQuickIssue_Click_1;
            // 
            // lblQuickTitle
            // 
            lblQuickTitle.AutoSize = true;
            lblQuickTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickTitle.ForeColor = Color.FromArgb(128, 128, 255);
            lblQuickTitle.Location = new Point(816, 282);
            lblQuickTitle.Name = "lblQuickTitle";
            lblQuickTitle.Size = new Size(202, 31);
            lblQuickTitle.TabIndex = 9;
            lblQuickTitle.Text = "⚡ Quick Actions";
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick_1;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1382, 653);
            Controls.Add(lblQuickTitle);
            Controls.Add(pnlQuickActions);
            Controls.Add(lblRecentTitle);
            Controls.Add(dgvRecentLoans);
            Controls.Add(pnlCardOverdue);
            Controls.Add(pnlCardLoans);
            Controls.Add(pnlCardMembers);
            Controls.Add(pnlCardBooks);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCardBooks.ResumeLayout(false);
            pnlCardBooks.PerformLayout();
            pnlCardMembers.ResumeLayout(false);
            pnlCardMembers.PerformLayout();
            pnlCardLoans.ResumeLayout(false);
            pnlCardLoans.PerformLayout();
            pnlCardOverdue.ResumeLayout(false);
            pnlCardOverdue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentLoans).EndInit();
            pnlQuickActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblAppTitle;
        private Button btnNavDashboard;
        private Label lblLoggedUser;
        private Button btnNavReports;
        private Button btnNavUsers;
        private Button btnNavFines;
        private Button btnNavReturn;
        private Button btnNavIssue;
        private Button btnNavMembers;
        private Button btnNavBooks;
        private Button btnLogout;
        private Panel pnlHeader;
        private Label lblDateTime;
        private Label lblPageTitle;
        private Panel pnlCardBooks;
        private Panel pnlCardMembers;
        private Panel pnlCardLoans;
        private Panel pnlCardOverdue;
        private Label lblCardBooksTitle;
        private Label lblCardBooksCount;
        private Label lblCardMembersTitle;
        private Label lblCardMembersCount;
        private Label lblCardLoansTitle;
        private Label lblCardLoansCount;
        private Label lblCardOverdueTitle;
        private Label lblCardOverdueCount;
        private DataGridView dgvRecentLoans;
        private Label lblRecentTitle;
        private Panel pnlQuickActions;
        private Button btnQuickMember;
        private Button btnQuickReturn;
        private Button btnQuickIssue;
        private Label lblQuickTitle;
        private System.Windows.Forms.Timer timerClock;
    }
}