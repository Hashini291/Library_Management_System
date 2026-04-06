namespace Library.Forms
{
    partial class IssueBookForm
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
            btnNewIssue = new Button();
            btnSearch = new Button();
            cmbStatusFilter = new ComboBox();
            txtSearch = new TextBox();
            dgvLoans = new DataGridView();
            pnlDetail = new Panel();
            dtpIssueDate = new DateTimePicker();
            btnPickBook = new Button();
            lblBookDetails = new Label();
            lblReturnDate = new Label();
            lblRemarks = new Label();
            txtFineAmount = new TextBox();
            lblFine = new Label();
            lblFineAmount = new Label();
            btnPickMember = new Button();
            lblMember = new Label();
            dtpReturnDate = new DateTimePicker();
            dtpDueDate = new DateTimePicker();
            lblDueDate = new Label();
            lblIssueDate = new Label();
            txtAvailable = new TextBox();
            btnClear = new Button();
            btnIssue = new Button();
            btnReturn = new Button();
            txtBook = new TextBox();
            txtBookTitle = new TextBox();
            txtRemarks = new TextBox();
            txtMemberName = new TextBox();
            txtMemberID = new TextBox();
            lblAvailable = new Label();
            lblBookTitle = new Label();
            lblBookID = new Label();
            lblBook = new Label();
            lblMemberName = new Label();
            lblMemberID = new Label();
            txtBookID = new TextBox();
            lblFormTitle = new Label();
            pnlFineWarning = new Panel();
            lblStatus = new Label();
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
            pnlToolbar.Controls.Add(btnNewIssue);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(cmbStatusFilter);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1142, 69);
            pnlToolbar.TabIndex = 2;
            // 
            // btnShowOverdue
            // 
            btnShowOverdue.BackColor = Color.FromArgb(192, 0, 192);
            btnShowOverdue.Cursor = Cursors.Hand;
            btnShowOverdue.FlatStyle = FlatStyle.Flat;
            btnShowOverdue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowOverdue.ForeColor = Color.White;
            btnShowOverdue.Location = new Point(992, 15);
            btnShowOverdue.Name = "btnShowOverdue";
            btnShowOverdue.Size = new Size(138, 43);
            btnShowOverdue.TabIndex = 4;
            btnShowOverdue.Text = "Overdue";
            btnShowOverdue.UseVisualStyleBackColor = false;
            btnShowOverdue.Click += btnShowOverdue_Click;
            // 
            // btnNewIssue
            // 
            btnNewIssue.BackColor = Color.FromArgb(0, 192, 0);
            btnNewIssue.Cursor = Cursors.Hand;
            btnNewIssue.FlatStyle = FlatStyle.Flat;
            btnNewIssue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewIssue.ForeColor = Color.White;
            btnNewIssue.Location = new Point(819, 14);
            btnNewIssue.Name = "btnNewIssue";
            btnNewIssue.Size = new Size(152, 43);
            btnNewIssue.TabIndex = 3;
            btnNewIssue.Text = "+ New Issue";
            btnNewIssue.UseVisualStyleBackColor = false;
            btnNewIssue.Click += btnNewIssue_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 128, 255);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(670, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(128, 43);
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
            cmbStatusFilter.Items.AddRange(new object[] { "All Status", "Borrowed", "Returned", "Overdue" });
            cmbStatusFilter.Location = new Point(374, 27);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(240, 31);
            cmbStatusFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(12, 28);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search Books...";
            txtSearch.Size = new Size(356, 30);
            txtSearch.TabIndex = 0;
            // 
            // dgvLoans
            // 
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvLoans.BorderStyle = BorderStyle.None;
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoans.Location = new Point(0, 75);
            dgvLoans.MultiSelect = false;
            dgvLoans.Name = "dgvLoans";
            dgvLoans.ReadOnly = true;
            dgvLoans.RowHeadersVisible = false;
            dgvLoans.RowHeadersWidth = 51;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.Size = new Size(506, 375);
            dgvLoans.TabIndex = 3;
            dgvLoans.CellClick += dgvLoans_CellClick;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(dtpIssueDate);
            pnlDetail.Controls.Add(btnPickBook);
            pnlDetail.Controls.Add(lblBookDetails);
            pnlDetail.Controls.Add(lblReturnDate);
            pnlDetail.Controls.Add(lblRemarks);
            pnlDetail.Controls.Add(txtFineAmount);
            pnlDetail.Controls.Add(lblFine);
            pnlDetail.Controls.Add(lblFineAmount);
            pnlDetail.Controls.Add(btnPickMember);
            pnlDetail.Controls.Add(lblMember);
            pnlDetail.Controls.Add(dtpReturnDate);
            pnlDetail.Controls.Add(dtpDueDate);
            pnlDetail.Controls.Add(lblDueDate);
            pnlDetail.Controls.Add(lblIssueDate);
            pnlDetail.Controls.Add(txtAvailable);
            pnlDetail.Controls.Add(btnClear);
            pnlDetail.Controls.Add(btnIssue);
            pnlDetail.Controls.Add(btnReturn);
            pnlDetail.Controls.Add(txtBook);
            pnlDetail.Controls.Add(txtBookTitle);
            pnlDetail.Controls.Add(txtRemarks);
            pnlDetail.Controls.Add(txtMemberName);
            pnlDetail.Controls.Add(txtMemberID);
            pnlDetail.Controls.Add(lblAvailable);
            pnlDetail.Controls.Add(lblBookTitle);
            pnlDetail.Controls.Add(lblBookID);
            pnlDetail.Controls.Add(lblBook);
            pnlDetail.Controls.Add(lblMemberName);
            pnlDetail.Controls.Add(lblMemberID);
            pnlDetail.Controls.Add(txtBookID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(512, 75);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 497);
            pnlDetail.TabIndex = 4;
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpIssueDate.Location = new Point(170, 281);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(277, 27);
            dtpIssueDate.TabIndex = 35;
            // 
            // btnPickBook
            // 
            btnPickBook.BackColor = Color.FromArgb(192, 0, 192);
            btnPickBook.Cursor = Cursors.Hand;
            btnPickBook.FlatStyle = FlatStyle.Flat;
            btnPickBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickBook.ForeColor = Color.White;
            btnPickBook.Location = new Point(495, 214);
            btnPickBook.Name = "btnPickBook";
            btnPickBook.Size = new Size(123, 38);
            btnPickBook.TabIndex = 34;
            btnPickBook.Text = "Pick";
            btnPickBook.UseVisualStyleBackColor = false;
            btnPickBook.Click += btnPickBook_Click;
            // 
            // lblBookDetails
            // 
            lblBookDetails.AutoSize = true;
            lblBookDetails.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookDetails.Location = new Point(3, 258);
            lblBookDetails.Name = "lblBookDetails";
            lblBookDetails.Size = new Size(116, 23);
            lblBookDetails.TabIndex = 33;
            lblBookDetails.Text = "Book Details ";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturnDate.Location = new Point(18, 352);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(115, 23);
            lblReturnDate.TabIndex = 32;
            lblReturnDate.Text = "Return Date*";
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemarks.Location = new Point(17, 381);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(92, 23);
            lblRemarks.TabIndex = 31;
            lblRemarks.Text = "Remarks *";
            // 
            // txtFineAmount
            // 
            txtFineAmount.Location = new Point(170, 432);
            txtFineAmount.Multiline = true;
            txtFineAmount.Name = "txtFineAmount";
            txtFineAmount.PlaceholderText = "0.00";
            txtFineAmount.Size = new Size(277, 27);
            txtFineAmount.TabIndex = 30;
            // 
            // lblFine
            // 
            lblFine.AutoSize = true;
            lblFine.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFine.Location = new Point(6, 408);
            lblFine.Name = "lblFine";
            lblFine.Size = new Size(46, 23);
            lblFine.TabIndex = 29;
            lblFine.Text = "FINE";
            // 
            // lblFineAmount
            // 
            lblFineAmount.AutoSize = true;
            lblFineAmount.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFineAmount.Location = new Point(18, 432);
            lblFineAmount.Name = "lblFineAmount";
            lblFineAmount.Size = new Size(126, 23);
            lblFineAmount.TabIndex = 28;
            lblFineAmount.Text = "Fine Amount *";
            // 
            // btnPickMember
            // 
            btnPickMember.BackColor = Color.FromArgb(192, 0, 192);
            btnPickMember.Cursor = Cursors.Hand;
            btnPickMember.FlatStyle = FlatStyle.Flat;
            btnPickMember.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickMember.ForeColor = Color.White;
            btnPickMember.Location = new Point(495, 87);
            btnPickMember.Name = "btnPickMember";
            btnPickMember.Size = new Size(123, 38);
            btnPickMember.TabIndex = 27;
            btnPickMember.Text = "Pick";
            btnPickMember.UseVisualStyleBackColor = false;
            btnPickMember.Click += btnPickMember_Click;
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMember.ForeColor = Color.Navy;
            lblMember.Location = new Point(3, 38);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(91, 28);
            lblMember.TabIndex = 26;
            lblMember.Text = "Member";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpReturnDate.Location = new Point(170, 350);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(277, 27);
            dtpReturnDate.TabIndex = 23;
            // 
            // dtpDueDate
            // 
            dtpDueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpDueDate.Location = new Point(170, 317);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(277, 27);
            dtpDueDate.TabIndex = 22;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueDate.Location = new Point(17, 321);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(98, 23);
            lblDueDate.TabIndex = 21;
            lblDueDate.Text = "Due Date *";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIssueDate.Location = new Point(18, 285);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(104, 23);
            lblIssueDate.TabIndex = 20;
            lblIssueDate.Text = "Issue Date *";
            // 
            // txtAvailable
            // 
            txtAvailable.Location = new Point(170, 225);
            txtAvailable.Multiline = true;
            txtAvailable.Name = "txtAvailable";
            txtAvailable.Size = new Size(277, 27);
            txtAvailable.TabIndex = 19;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(0, 192, 192);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(495, 408);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(123, 47);
            btnClear.TabIndex = 18;
            btnClear.Text = "✖ Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.Red;
            btnIssue.Cursor = Cursors.Hand;
            btnIssue.Enabled = false;
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssue.ForeColor = Color.White;
            btnIssue.Location = new Point(495, 298);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(123, 46);
            btnIssue.TabIndex = 17;
            btnIssue.Text = "Issue";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(0, 192, 0);
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(495, 357);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(123, 44);
            btnReturn.TabIndex = 16;
            btnReturn.Text = "💾 Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // txtBook
            // 
            txtBook.Location = new Point(170, 158);
            txtBook.Name = "txtBook";
            txtBook.Size = new Size(277, 27);
            txtBook.TabIndex = 13;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(170, 192);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(277, 27);
            txtBookTitle.TabIndex = 12;
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(170, 383);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.PlaceholderText = "Optional....";
            txtRemarks.Size = new Size(277, 27);
            txtRemarks.TabIndex = 11;
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(170, 98);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.Size = new Size(277, 27);
            txtMemberName.TabIndex = 10;
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(170, 65);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.Size = new Size(277, 27);
            txtMemberID.TabIndex = 9;
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailable.Location = new Point(17, 226);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(97, 23);
            lblAvailable.TabIndex = 8;
            lblAvailable.Text = "Available *";
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.Location = new Point(17, 196);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(105, 23);
            lblBookTitle.TabIndex = 7;
            lblBookTitle.Text = "Book Title *";
            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookID.Location = new Point(17, 162);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(87, 23);
            lblBookID.TabIndex = 6;
            lblBookID.Text = "Book ID *";
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBook.Location = new Point(6, 122);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(58, 23);
            lblBook.TabIndex = 5;
            lblBook.Text = "BOOK";
            // 
            // lblMemberName
            // 
            lblMemberName.AutoSize = true;
            lblMemberName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberName.Location = new Point(17, 99);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(143, 23);
            lblMemberName.TabIndex = 3;
            lblMemberName.Text = "Member Name *";
            // 
            // lblMemberID
            // 
            lblMemberID.AutoSize = true;
            lblMemberID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberID.Location = new Point(17, 66);
            lblMemberID.Name = "lblMemberID";
            lblMemberID.Size = new Size(114, 23);
            lblMemberID.TabIndex = 2;
            lblMemberID.Text = "Member ID *";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(170, 3);
            txtBookID.Name = "txtBookID";
            txtBookID.ReadOnly = true;
            txtBookID.Size = new Size(277, 27);
            txtBookID.TabIndex = 1;
            txtBookID.Visible = false;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.Navy;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(108, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "New Issue";
            // 
            // pnlFineWarning
            // 
            pnlFineWarning.Controls.Add(lblStatus);
            pnlFineWarning.Controls.Add(lblFineWarning);
            pnlFineWarning.Location = new Point(0, 456);
            pnlFineWarning.Name = "pnlFineWarning";
            pnlFineWarning.Size = new Size(506, 116);
            pnlFineWarning.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.Navy;
            lblStatus.Location = new Point(12, 59);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 28);
            lblStatus.TabIndex = 28;
            lblStatus.Text = ".....";
            // 
            // lblFineWarning
            // 
            lblFineWarning.AutoSize = true;
            lblFineWarning.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFineWarning.ForeColor = Color.Navy;
            lblFineWarning.Location = new Point(12, 13);
            lblFineWarning.Name = "lblFineWarning";
            lblFineWarning.Size = new Size(37, 28);
            lblFineWarning.TabIndex = 27;
            lblFineWarning.Text = ".....";
            // 
            // IssueBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlFineWarning);
            Controls.Add(pnlDetail);
            Controls.Add(dgvLoans);
            Controls.Add(pnlToolbar);
            Name = "IssueBookForm";
            Text = "Issue Book";
            WindowState = FormWindowState.Maximized;
            Load += IssueBookForm_Load;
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
        private Button btnNewIssue;
        private Button btnSearch;
        private ComboBox cmbStatusFilter;
        private TextBox txtSearch;
        private DataGridView dgvLoans;
        private Panel pnlDetail;
        private DateTimePicker dtpReturnDate;
        private DateTimePicker dtpDueDate;
        private Label lblDueDate;
        private Label lblIssueDate;
        private TextBox txtAvailable;
        private Button btnClear;
        private Button btnIssue;
        private Button btnReturn;
        private TextBox txtBook;
        private TextBox txtBookTitle;
        private TextBox txtRemarks;
        private TextBox txtMemberName;
        private TextBox txtMemberID;
        private Label lblAvailable;
        private Label lblBookTitle;
        private Label lblBookID;
        private Label lblBook;
        private Label lblMemberName;
        private Label lblMemberID;
        private TextBox txtBookID;
        private Label lblFormTitle;
        private Button btnShowOverdue;
        private Label lblMember;
        private Button btnPickMember;
        private TextBox txtFineAmount;
        private Label lblFine;
        private Label lblFineAmount;
        private Label lblBookDetails;
        private Label lblReturnDate;
        private Label lblRemarks;
        private Button btnPickBook;
        private DateTimePicker dtpIssueDate;
        private Panel pnlFineWarning;
        private Label lblStatus;
        private Label lblFineWarning;
    }
}