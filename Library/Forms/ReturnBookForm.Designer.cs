namespace Library.Forms
{
    partial class ReturnBookForm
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
            pnlToolbar = new Panel();
            btnShowOverdue = new Button();
            btnSearch = new Button();
            cmbStatusFilter = new ComboBox();
            txtSearch = new TextBox();
            dgvLoans = new DataGridView();
            pnlDetail = new Panel();
            txtOverdueDays = new TextBox();
            lblOverdueDays = new Label();
            dtpIssueDate = new DateTimePicker();
            lblBookDetails = new Label();
            lblReturnDate = new Label();
            lblRemarks = new Label();
            txtFineAmount = new TextBox();
            lblFine = new Label();
            lblFineAmount = new Label();
            lblMember = new Label();
            dtpReturnDate = new DateTimePicker();
            dtpDueDate = new DateTimePicker();
            lblDueDate = new Label();
            lblIssueDate = new Label();
            btnClear = new Button();
            btnReturn = new Button();
            txtBook = new TextBox();
            txtBookTitle = new TextBox();
            txtRemarks = new TextBox();
            txtMemberName = new TextBox();
            txtMemberID = new TextBox();
            lblBookTitle = new Label();
            lblBookID = new Label();
            lblBook = new Label();
            lblMemberName = new Label();
            lblMemberID = new Label();
            txtLoanID = new TextBox();
            lblFormTitle = new Label();
            pnlFineWarning = new Panel();
            lblFineWarning = new Label();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            pnlDetail.SuspendLayout();
            pnlFineWarning.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.Navy;
            pnlToolbar.Controls.Add(btnShowOverdue);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(cmbStatusFilter);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Location = new Point(3, 3);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1136, 69);
            pnlToolbar.TabIndex = 3;
            // 
            // btnShowOverdue
            // 
            btnShowOverdue.BackColor = Color.FromArgb(192, 0, 192);
            btnShowOverdue.Cursor = Cursors.Hand;
            btnShowOverdue.FlatStyle = FlatStyle.Flat;
            btnShowOverdue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowOverdue.ForeColor = Color.White;
            btnShowOverdue.Location = new Point(966, 9);
            btnShowOverdue.Name = "btnShowOverdue";
            btnShowOverdue.Size = new Size(160, 46);
            btnShowOverdue.TabIndex = 4;
            btnShowOverdue.Text = "Overdue";
            btnShowOverdue.UseVisualStyleBackColor = false;
            btnShowOverdue.Click += btnShowOverdue_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 128, 255);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(764, 9);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(162, 46);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All ", "Borrowed", "Overdue" });
            cmbStatusFilter.Location = new Point(414, 17);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(290, 31);
            cmbStatusFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(9, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search Books/Member...";
            txtSearch.Size = new Size(385, 30);
            txtSearch.TabIndex = 0;
            // 
            // dgvLoans
            // 
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvLoans.BorderStyle = BorderStyle.None;
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoans.Location = new Point(3, 78);
            dgvLoans.MultiSelect = false;
            dgvLoans.Name = "dgvLoans";
            dgvLoans.ReadOnly = true;
            dgvLoans.RowHeadersVisible = false;
            dgvLoans.RowHeadersWidth = 51;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.Size = new Size(500, 436);
            dgvLoans.TabIndex = 4;
            dgvLoans.CellClick += dgvLoans_CellClick;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(txtOverdueDays);
            pnlDetail.Controls.Add(lblOverdueDays);
            pnlDetail.Controls.Add(dtpIssueDate);
            pnlDetail.Controls.Add(lblBookDetails);
            pnlDetail.Controls.Add(lblReturnDate);
            pnlDetail.Controls.Add(lblRemarks);
            pnlDetail.Controls.Add(txtFineAmount);
            pnlDetail.Controls.Add(lblFine);
            pnlDetail.Controls.Add(lblFineAmount);
            pnlDetail.Controls.Add(lblMember);
            pnlDetail.Controls.Add(dtpReturnDate);
            pnlDetail.Controls.Add(dtpDueDate);
            pnlDetail.Controls.Add(lblDueDate);
            pnlDetail.Controls.Add(lblIssueDate);
            pnlDetail.Controls.Add(btnClear);
            pnlDetail.Controls.Add(btnReturn);
            pnlDetail.Controls.Add(txtBook);
            pnlDetail.Controls.Add(txtBookTitle);
            pnlDetail.Controls.Add(txtRemarks);
            pnlDetail.Controls.Add(txtMemberName);
            pnlDetail.Controls.Add(txtMemberID);
            pnlDetail.Controls.Add(lblBookTitle);
            pnlDetail.Controls.Add(lblBookID);
            pnlDetail.Controls.Add(lblBook);
            pnlDetail.Controls.Add(lblMemberName);
            pnlDetail.Controls.Add(lblMemberID);
            pnlDetail.Controls.Add(txtLoanID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(509, 78);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 499);
            pnlDetail.TabIndex = 5;
            // 
            // txtOverdueDays
            // 
            txtOverdueDays.Location = new Point(181, 416);
            txtOverdueDays.Name = "txtOverdueDays";
            txtOverdueDays.Size = new Size(255, 27);
            txtOverdueDays.TabIndex = 37;
            // 
            // lblOverdueDays
            // 
            lblOverdueDays.AutoSize = true;
            lblOverdueDays.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueDays.Location = new Point(33, 416);
            lblOverdueDays.Name = "lblOverdueDays";
            lblOverdueDays.Size = new Size(134, 23);
            lblOverdueDays.TabIndex = 36;
            lblOverdueDays.Text = "Overdue Days *";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpIssueDate.Location = new Point(181, 268);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(255, 27);
            dtpIssueDate.TabIndex = 35;
            // 
            // lblBookDetails
            // 
            lblBookDetails.AutoSize = true;
            lblBookDetails.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookDetails.Location = new Point(8, 240);
            lblBookDetails.Name = "lblBookDetails";
            lblBookDetails.Size = new Size(116, 23);
            lblBookDetails.TabIndex = 33;
            lblBookDetails.Text = "Book Details ";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturnDate.Location = new Point(33, 337);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(115, 23);
            lblReturnDate.TabIndex = 32;
            lblReturnDate.Text = "Return Date*";
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemarks.Location = new Point(33, 370);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(92, 23);
            lblRemarks.TabIndex = 31;
            lblRemarks.Text = "Remarks *";
            // 
            // txtFineAmount
            // 
            txtFineAmount.Location = new Point(181, 449);
            txtFineAmount.Multiline = true;
            txtFineAmount.Name = "txtFineAmount";
            txtFineAmount.PlaceholderText = "0.00";
            txtFineAmount.Size = new Size(255, 27);
            txtFineAmount.TabIndex = 30;
            // 
            // lblFine
            // 
            lblFine.AutoSize = true;
            lblFine.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFine.Location = new Point(8, 393);
            lblFine.Name = "lblFine";
            lblFine.Size = new Size(46, 23);
            lblFine.TabIndex = 29;
            lblFine.Text = "FINE";
            // 
            // lblFineAmount
            // 
            lblFineAmount.AutoSize = true;
            lblFineAmount.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFineAmount.Location = new Point(33, 450);
            lblFineAmount.Name = "lblFineAmount";
            lblFineAmount.Size = new Size(126, 23);
            lblFineAmount.TabIndex = 28;
            lblFineAmount.Text = "Fine Amount *";
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMember.ForeColor = Color.Navy;
            lblMember.Location = new Point(8, 56);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(91, 28);
            lblMember.TabIndex = 26;
            lblMember.Text = "Member";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpReturnDate.Location = new Point(181, 337);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(255, 27);
            dtpReturnDate.TabIndex = 23;
            // 
            // dtpDueDate
            // 
            dtpDueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpDueDate.Location = new Point(181, 304);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(255, 27);
            dtpDueDate.TabIndex = 22;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueDate.Location = new Point(33, 304);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(98, 23);
            lblDueDate.TabIndex = 21;
            lblDueDate.Text = "Due Date *";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIssueDate.Location = new Point(32, 268);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(104, 23);
            lblIssueDate.TabIndex = 20;
            lblIssueDate.Text = "Issue Date *";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(0, 192, 192);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(461, 427);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(159, 49);
            btnClear.TabIndex = 18;
            btnClear.Text = "✖ Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(0, 192, 0);
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(461, 341);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(159, 52);
            btnReturn.TabIndex = 16;
            btnReturn.Text = "💾 Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // txtBook
            // 
            txtBook.Location = new Point(181, 167);
            txtBook.Name = "txtBook";
            txtBook.Size = new Size(255, 27);
            txtBook.TabIndex = 13;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(181, 200);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(255, 27);
            txtBookTitle.TabIndex = 12;
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(181, 370);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.PlaceholderText = "Optional....";
            txtRemarks.Size = new Size(255, 27);
            txtRemarks.TabIndex = 11;
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(181, 116);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.Size = new Size(255, 27);
            txtMemberName.TabIndex = 10;
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(181, 83);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.Size = new Size(255, 27);
            txtMemberID.TabIndex = 9;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.Location = new Point(33, 204);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(105, 23);
            lblBookTitle.TabIndex = 7;
            lblBookTitle.Text = "Book Title *";
            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookID.Location = new Point(33, 177);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(87, 23);
            lblBookID.TabIndex = 6;
            lblBookID.Text = "Book ID *";
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBook.Location = new Point(8, 154);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(58, 23);
            lblBook.TabIndex = 5;
            lblBook.Text = "BOOK";
            // 
            // lblMemberName
            // 
            lblMemberName.AutoSize = true;
            lblMemberName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberName.Location = new Point(32, 117);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(143, 23);
            lblMemberName.TabIndex = 3;
            lblMemberName.Text = "Member Name *";
            // 
            // lblMemberID
            // 
            lblMemberID.AutoSize = true;
            lblMemberID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberID.Location = new Point(32, 87);
            lblMemberID.Name = "lblMemberID";
            lblMemberID.Size = new Size(114, 23);
            lblMemberID.TabIndex = 2;
            lblMemberID.Text = "Member ID *";
            // 
            // txtLoanID
            // 
            txtLoanID.Location = new Point(8, 31);
            txtLoanID.Name = "txtLoanID";
            txtLoanID.ReadOnly = true;
            txtLoanID.Size = new Size(428, 27);
            txtLoanID.TabIndex = 1;
            txtLoanID.Visible = false;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.Navy;
            lblFormTitle.Location = new Point(1, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(130, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Return Book";
            // 
            // pnlFineWarning
            // 
            pnlFineWarning.Controls.Add(lblFineWarning);
            pnlFineWarning.Location = new Point(3, 524);
            pnlFineWarning.Name = "pnlFineWarning";
            pnlFineWarning.Size = new Size(500, 53);
            pnlFineWarning.TabIndex = 6;
            // 
            // lblFineWarning
            // 
            lblFineWarning.AutoSize = true;
            lblFineWarning.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFineWarning.ForeColor = Color.Navy;
            lblFineWarning.Location = new Point(23, 17);
            lblFineWarning.Name = "lblFineWarning";
            lblFineWarning.Size = new Size(37, 28);
            lblFineWarning.TabIndex = 28;
            lblFineWarning.Text = ".....";
            // 
            // ReturnBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlFineWarning);
            Controls.Add(pnlDetail);
            Controls.Add(dgvLoans);
            Controls.Add(pnlToolbar);
            Name = "ReturnBookForm";
            Text = "ReturnBookForm";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlFineWarning.ResumeLayout(false);
            pnlFineWarning.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private Button btnShowOverdue;
        private Button btnSearch;
        private ComboBox cmbStatusFilter;
        private TextBox txtSearch;
        private DataGridView dgvLoans;
        private Panel pnlDetail;
        private DateTimePicker dtpIssueDate;
        private Label lblBookDetails;
        private Label lblReturnDate;
        private Label lblRemarks;
        private TextBox txtFineAmount;
        private Label lblFine;
        private Label lblFineAmount;
        private Label lblMember;
        private DateTimePicker dtpReturnDate;
        private DateTimePicker dtpDueDate;
        private Label lblDueDate;
        private Label lblIssueDate;
        private Button btnClear;
        private Button btnReturn;
        private TextBox txtBook;
        private TextBox txtBookTitle;
        private TextBox txtRemarks;
        private TextBox txtMemberName;
        private TextBox txtMemberID;
        private Label lblBookTitle;
        private Label lblBookID;
        private Label lblBook;
        private Label lblMemberName;
        private Label lblMemberID;
        private TextBox txtLoanID;
        private Label lblFormTitle;
        private Panel pnlFineWarning;
        private Label lblFineWarning;
        private TextBox txtOverdueDays;
        private Label lblOverdueDays;
    }
}