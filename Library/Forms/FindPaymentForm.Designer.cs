namespace Library.Forms
{
    partial class FindPaymentForm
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
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            btnClear = new Button();
            btnSearch = new Button();
            cmbFilter = new ComboBox();
            txtSearch = new TextBox();
            pnlDetail = new Panel();
            dtpPaidDate = new DateTimePicker();
            lblCollectedBy = new Label();
            txtAmountPaid = new TextBox();
            lblAmountPaid = new Label();
            txtISBN = new TextBox();
            txtBookTitle = new TextBox();
            lblBookTitle = new Label();
            lblBook = new Label();
            lblISBN = new Label();
            dtpIssueDate = new DateTimePicker();
            lblReturnDate = new Label();
            lblMemberName = new Label();
            txtFineAmount = new TextBox();
            lblMember = new Label();
            lblFineAmount = new Label();
            lblPayment = new Label();
            dtpReturnDate = new DateTimePicker();
            dtpDueDate = new DateTimePicker();
            lblDueDate = new Label();
            lblIssueDate = new Label();
            txtBookID = new TextBox();
            txtMemberName = new TextBox();
            txtCollectedBy = new TextBox();
            txtPaymentID = new TextBox();
            lblBookID = new Label();
            lblLoan = new Label();
            lblPaidDate = new Label();
            lblPaymentID = new Label();
            txtLoanID = new TextBox();
            lblFormTitle = new Label();
            dgvPayments = new DataGridView();
            pnlSummary = new Panel();
            lblStatus = new Label();
            label1 = new Label();
            lblCount = new Label();
            lblTotalLabel = new Label();
            lblCountLabel = new Label();
            pnlToolbar.SuspendLayout();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.Navy;
            pnlToolbar.Controls.Add(dtpTo);
            pnlToolbar.Controls.Add(lblTo);
            pnlToolbar.Controls.Add(dtpFrom);
            pnlToolbar.Controls.Add(lblFrom);
            pnlToolbar.Controls.Add(btnClear);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(cmbFilter);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Location = new Point(3, 2);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1136, 69);
            pnlToolbar.TabIndex = 4;
            // 
            // dtpTo
            // 
            dtpTo.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTo.Location = new Point(668, 16);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(180, 27);
            dtpTo.TabIndex = 39;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.White;
            lblTo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.ForeColor = Color.Black;
            lblTo.Location = new Point(621, 19);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(41, 23);
            lblTo.TabIndex = 38;
            lblTo.Text = "To *";
            // 
            // dtpFrom
            // 
            dtpFrom.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFrom.Location = new Point(417, 16);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(179, 27);
            dtpFrom.TabIndex = 37;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.White;
            lblFrom.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.ForeColor = Color.Black;
            lblFrom.Location = new Point(346, 16);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(65, 23);
            lblFrom.TabIndex = 36;
            lblFrom.Text = "From *";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(192, 0, 192);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(1020, 9);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(106, 46);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 128, 255);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(904, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 45);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "All Time", "Today", "This Week", "This Month", "Custom Range" });
            cmbFilter.Location = new Point(184, 16);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(115, 31);
            cmbFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(12, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search Books/Member...";
            txtSearch.Size = new Size(156, 30);
            txtSearch.TabIndex = 0;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(dtpPaidDate);
            pnlDetail.Controls.Add(lblCollectedBy);
            pnlDetail.Controls.Add(txtAmountPaid);
            pnlDetail.Controls.Add(lblAmountPaid);
            pnlDetail.Controls.Add(txtISBN);
            pnlDetail.Controls.Add(txtBookTitle);
            pnlDetail.Controls.Add(lblBookTitle);
            pnlDetail.Controls.Add(lblBook);
            pnlDetail.Controls.Add(lblISBN);
            pnlDetail.Controls.Add(dtpIssueDate);
            pnlDetail.Controls.Add(lblReturnDate);
            pnlDetail.Controls.Add(lblMemberName);
            pnlDetail.Controls.Add(txtFineAmount);
            pnlDetail.Controls.Add(lblMember);
            pnlDetail.Controls.Add(lblFineAmount);
            pnlDetail.Controls.Add(lblPayment);
            pnlDetail.Controls.Add(dtpReturnDate);
            pnlDetail.Controls.Add(dtpDueDate);
            pnlDetail.Controls.Add(lblDueDate);
            pnlDetail.Controls.Add(lblIssueDate);
            pnlDetail.Controls.Add(txtBookID);
            pnlDetail.Controls.Add(txtMemberName);
            pnlDetail.Controls.Add(txtCollectedBy);
            pnlDetail.Controls.Add(txtPaymentID);
            pnlDetail.Controls.Add(lblBookID);
            pnlDetail.Controls.Add(lblLoan);
            pnlDetail.Controls.Add(lblPaidDate);
            pnlDetail.Controls.Add(lblPaymentID);
            pnlDetail.Controls.Add(txtLoanID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(509, 77);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 511);
            pnlDetail.TabIndex = 6;
            // 
            // dtpPaidDate
            // 
            dtpPaidDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpPaidDate.Location = new Point(181, 77);
            dtpPaidDate.Name = "dtpPaidDate";
            dtpPaidDate.Size = new Size(255, 27);
            dtpPaidDate.TabIndex = 41;
            // 
            // lblCollectedBy
            // 
            lblCollectedBy.AutoSize = true;
            lblCollectedBy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCollectedBy.Location = new Point(33, 147);
            lblCollectedBy.Name = "lblCollectedBy";
            lblCollectedBy.Size = new Size(123, 23);
            lblCollectedBy.TabIndex = 40;
            lblCollectedBy.Text = "Collected By *";
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Location = new Point(181, 110);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(255, 27);
            txtAmountPaid.TabIndex = 39;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmountPaid.Location = new Point(31, 110);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(128, 23);
            lblAmountPaid.TabIndex = 38;
            lblAmountPaid.Text = "Amount Paid *";
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(181, 445);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(255, 27);
            txtISBN.TabIndex = 37;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(181, 412);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(255, 27);
            txtBookTitle.TabIndex = 12;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.Location = new Point(33, 420);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(105, 23);
            lblBookTitle.TabIndex = 7;
            lblBookTitle.Text = "Book Title *";
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBook.Location = new Point(8, 397);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(58, 23);
            lblBook.TabIndex = 33;
            lblBook.Text = "BOOK";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblISBN.Location = new Point(33, 445);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(62, 23);
            lblISBN.TabIndex = 36;
            lblISBN.Text = "ISBN *";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpIssueDate.Location = new Point(181, 220);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(255, 27);
            dtpIssueDate.TabIndex = 35;
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturnDate.Location = new Point(33, 286);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(115, 23);
            lblReturnDate.TabIndex = 32;
            lblReturnDate.Text = "Return Date*";
            // 
            // lblMemberName
            // 
            lblMemberName.AutoSize = true;
            lblMemberName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberName.Location = new Point(32, 367);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(143, 23);
            lblMemberName.TabIndex = 31;
            lblMemberName.Text = "Member Name *";
            // 
            // txtFineAmount
            // 
            txtFineAmount.Location = new Point(181, 319);
            txtFineAmount.Multiline = true;
            txtFineAmount.Name = "txtFineAmount";
            txtFineAmount.PlaceholderText = "0.00";
            txtFineAmount.Size = new Size(255, 27);
            txtFineAmount.TabIndex = 30;
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMember.Location = new Point(8, 343);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(82, 23);
            lblMember.TabIndex = 29;
            lblMember.Text = "MEMBER";
            // 
            // lblFineAmount
            // 
            lblFineAmount.AutoSize = true;
            lblFineAmount.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFineAmount.Location = new Point(31, 320);
            lblFineAmount.Name = "lblFineAmount";
            lblFineAmount.Size = new Size(126, 23);
            lblFineAmount.TabIndex = 28;
            lblFineAmount.Text = "Fine Amount *";
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayment.ForeColor = Color.Black;
            lblPayment.Location = new Point(8, 28);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(88, 23);
            lblPayment.TabIndex = 26;
            lblPayment.Text = "PAYMENT";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpReturnDate.Location = new Point(181, 286);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(255, 27);
            dtpReturnDate.TabIndex = 23;
            // 
            // dtpDueDate
            // 
            dtpDueDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpDueDate.Location = new Point(181, 253);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(255, 27);
            dtpDueDate.TabIndex = 22;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueDate.Location = new Point(32, 256);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(98, 23);
            lblDueDate.TabIndex = 21;
            lblDueDate.Text = "Due Date *";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIssueDate.Location = new Point(33, 224);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(104, 23);
            lblIssueDate.TabIndex = 20;
            lblIssueDate.Text = "Issue Date *";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(181, 190);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(255, 27);
            txtBookID.TabIndex = 13;
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(181, 367);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.Size = new Size(255, 27);
            txtMemberName.TabIndex = 11;
            // 
            // txtCollectedBy
            // 
            txtCollectedBy.Location = new Point(181, 143);
            txtCollectedBy.Name = "txtCollectedBy";
            txtCollectedBy.Size = new Size(255, 27);
            txtCollectedBy.TabIndex = 10;
            // 
            // txtPaymentID
            // 
            txtPaymentID.Location = new Point(181, 47);
            txtPaymentID.Name = "txtPaymentID";
            txtPaymentID.ReadOnly = true;
            txtPaymentID.Size = new Size(255, 27);
            txtPaymentID.TabIndex = 9;
            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookID.Location = new Point(33, 190);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(87, 23);
            lblBookID.TabIndex = 6;
            lblBookID.Text = "Book ID *";
            // 
            // lblLoan
            // 
            lblLoan.AutoSize = true;
            lblLoan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoan.Location = new Point(3, 167);
            lblLoan.Name = "lblLoan";
            lblLoan.Size = new Size(57, 23);
            lblLoan.TabIndex = 5;
            lblLoan.Text = "LOAN";
            // 
            // lblPaidDate
            // 
            lblPaidDate.AutoSize = true;
            lblPaidDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidDate.Location = new Point(33, 77);
            lblPaidDate.Name = "lblPaidDate";
            lblPaidDate.Size = new Size(101, 23);
            lblPaidDate.TabIndex = 3;
            lblPaidDate.Text = "Paid Date *";
            // 
            // lblPaymentID
            // 
            lblPaymentID.AutoSize = true;
            lblPaymentID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentID.Location = new Point(32, 51);
            lblPaymentID.Name = "lblPaymentID";
            lblPaymentID.Size = new Size(116, 23);
            lblPaymentID.TabIndex = 2;
            lblPaymentID.Text = "Payment ID *";
            // 
            // txtLoanID
            // 
            txtLoanID.Location = new Point(181, 3);
            txtLoanID.Name = "txtLoanID";
            txtLoanID.ReadOnly = true;
            txtLoanID.Size = new Size(255, 27);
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
            lblFormTitle.Size = new Size(150, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Find Payments";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(3, 77);
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(500, 300);
            dgvPayments.TabIndex = 7;
            dgvPayments.CellClick += dgvPayments_CellClick;
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(lblStatus);
            pnlSummary.Controls.Add(label1);
            pnlSummary.Controls.Add(lblCount);
            pnlSummary.Controls.Add(lblTotalLabel);
            pnlSummary.Controls.Add(lblCountLabel);
            pnlSummary.Location = new Point(3, 383);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(500, 205);
            pnlSummary.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.Navy;
            lblStatus.Location = new Point(12, 155);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 28);
            lblStatus.TabIndex = 31;
            lblStatus.Text = ".....";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(12, 102);
            label1.Name = "label1";
            label1.Size = new Size(37, 28);
            label1.TabIndex = 30;
            label1.Text = ".....";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCount.ForeColor = Color.Navy;
            lblCount.Location = new Point(110, 12);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(37, 28);
            lblCount.TabIndex = 29;
            lblCount.Text = ".....";
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalLabel.ForeColor = Color.Navy;
            lblTotalLabel.Location = new Point(12, 59);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(158, 28);
            lblTotalLabel.TabIndex = 28;
            lblTotalLabel.Text = "Total Collected:";
            // 
            // lblCountLabel
            // 
            lblCountLabel.AutoSize = true;
            lblCountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountLabel.ForeColor = Color.Navy;
            lblCountLabel.Location = new Point(12, 13);
            lblCountLabel.Name = "lblCountLabel";
            lblCountLabel.Size = new Size(92, 28);
            lblCountLabel.TabIndex = 27;
            lblCountLabel.Text = "Records:";
            // 
            // FindPaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlSummary);
            Controls.Add(dgvPayments);
            Controls.Add(pnlDetail);
            Controls.Add(pnlToolbar);
            Name = "FindPaymentForm";
            Text = "FindPaymentForm";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private Button btnClear;
        private Button btnSearch;
        private ComboBox cmbFilter;
        private TextBox txtSearch;
        private DateTimePicker dtpFrom;
        private Label lblFrom;
        private Panel pnlDetail;
        private TextBox txtISBN;
        private Label lblISBN;
        private DateTimePicker dtpIssueDate;
        private Label lblBook;
        private Label lblReturnDate;
        private Label lblMemberName;
        private TextBox txtFineAmount;
        private Label lblMember;
        private Label lblFineAmount;
        private Label lblPayment;
        private DateTimePicker dtpReturnDate;
        private DateTimePicker dtpDueDate;
        private Label lblDueDate;
        private Label lblIssueDate;
        private TextBox txtBookID;
        private TextBox txtBookTitle;
        private TextBox txtMemberName;
        private TextBox txtCollectedBy;
        private TextBox txtPaymentID;
        private Label lblBookTitle;
        private Label lblBookID;
        private Label lblLoan;
        private Label lblPaidDate;
        private Label lblPaymentID;
        private TextBox txtLoanID;
        private Label lblFormTitle;
        private DateTimePicker dtpTo;
        private Label lblTo;
        private DataGridView dgvPayments;
        private Panel pnlSummary;
        private Label lblTotalLabel;
        private Label lblCountLabel;
        private Label lblCount;
        private Label lblStatus;
        private Label label1;
        private TextBox txtAmountPaid;
        private Label lblAmountPaid;
        private DateTimePicker dtpPaidDate;
        private Label lblCollectedBy;
    }
}