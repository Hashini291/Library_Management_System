using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library.Forms
{
    public partial class IssueBookForm : Form
    {
        private bool _isEditMode = false;
        private const decimal FINE_PER_DAY = 10.00m;   // Rs. 10 per overdue day


        // IssueBookForm.CurrentUserID = Session.CurrentUserID;
        public static int CurrentUserID { get; set; } = 1;


        public IssueBookForm()
        {
            InitializeComponent();
            SetupForm();
        }



        // ── Setup ────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            MarkOverdueLoans();
            LoadLoans();
            SetFormToNewIssueMode();

            // Enter key triggers search
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnSearch.PerformClick();
            };

            // Auto-set Due Date = Issue Date + 14 days
            dtpIssueDate.ValueChanged += (s, e) =>
                dtpDueDate.Value = dtpIssueDate.Value.AddDays(14);
        }

        // ── Load loans into dgvLoans ─────────────────────────────────────
        private void LoadLoans(string search = "", string status = "")
        {
            try
            {
                string query = @"
                    SELECT
                        l.LoanID                               AS 'ID',
                        CONCAT(m.FirstName,' ',m.LastName)     AS 'Member',
                        b.Title                                AS 'Book Title',
                        b.ISBN                                 AS 'ISBN',
                        l.IssueDate                            AS 'Issue Date',
                        l.DueDate                              AS 'Due Date',
                        l.ReturnDate                           AS 'Return Date',
                        l.Status                               AS 'Status',
                        l.FineAmount                           AS 'Fine'
                    FROM  Loans   l
                    JOIN  Members m ON l.MemberID = m.MemberID
                    JOIN  Books   b ON l.BookID   = b.BookID
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                    query += @" AND (m.FirstName LIKE @search
                                 OR  m.LastName  LIKE @search
                                 OR  b.Title     LIKE @search
                                 OR  b.ISBN      LIKE @search)";

                if (!string.IsNullOrEmpty(status) && status != "All Status")
                    query += " AND l.Status = @status";

                query += " ORDER BY l.IssueDate DESC";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search", "%" + search + "%"),
                    new MySqlParameter("@status", status)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvLoans.DataSource = dt;
                StyleDataGrid();
                lblStatus.Text = $"Ready — {dt.Rows.Count} loan record(s) loaded";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loans: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGrid header & row styling ────────────────────────────────
        private void SetupDataGrid()
        {
            dgvLoans.EnableHeadersVisualStyles = false;
            dgvLoans.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvLoans.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoans.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvLoans.ColumnHeadersHeight = 35;
            dgvLoans.RowTemplate.Height = 28;
            dgvLoans.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvLoans.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        private void StyleDataGrid()
        {
            foreach (DataGridViewRow row in dgvLoans.Rows)
            {
                switch (row.Cells["Status"]?.Value?.ToString())
                {
                    case "Overdue":
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.BackColor =
                            Color.FromArgb(255, 235, 235);
                        break;
                    case "Returned":
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        break;
                }
            }
        }


        // ── Set form to NEW ISSUE mode ───────────────────────────────────
        private void SetFormToNewIssueMode()
        {
            _isEditMode = false;

            lblFormTitle.Text = "New Issue";
            btnIssue.Enabled = true;
            btnReturn.Enabled = false;

            // txtBookID is the hidden LoanID field (Visible=false in Designer)
            txtBookID.Text = "0";

            // Visible member fields
            txtMemberID.Text = "";
            txtMemberName.Text = "";

            // Visible book fields
            txtBook.Text = "";       // Book ID input
            txtBookTitle.Text = "";
            txtAvailable.Text = "";
            lblAvailable.Text = "";
            lblAvailable.ForeColor = Color.Navy;

            // Dates
            dtpIssueDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(14);
            dtpReturnDate.Value = DateTime.Today;
            dtpReturnDate.Enabled = false;

            // Misc
            txtRemarks.Text = "";
            txtFineAmount.Text = "0.00";
            pnlFineWarning.Visible = false;

            dgvLoans.ClearSelection();
            txtMemberID.Focus();
        }

        // ── Set form to EDIT mode from a grid row ────────────────────────
        private void SetFormToEditMode(DataGridViewRow row)
        {
            _isEditMode = true;

            string? rowStatus = row.Cells["Status"]?.Value?.ToString();
            lblFormTitle.Text = rowStatus == "Returned" ? "Loan Record" : "Edit Loan";

            // Store LoanID in the hidden txtBookID
            txtBookID.Text = row.Cells["ID"].Value?.ToString() ?? "0";

            // Load the full record from the database
            LoadFullLoanRecord(int.Parse(txtBookID.Text));

            bool isBorrowed = rowStatus == "Borrowed" || rowStatus == "Overdue";
            btnReturn.Enabled = isBorrowed;
            btnIssue.Enabled = false;

            // Show fine warning panel if overdue
            if (rowStatus == "Overdue")
            {
                decimal fine = CalculateFine(dtpDueDate.Value);
                pnlFineWarning.Visible = true;
                lblFineWarning.Text = $"⚠ Overdue! Fine: Rs. {fine:F2}";
                txtFineAmount.Text = fine.ToString("F2");
            }
            else
            {
                pnlFineWarning.Visible = false;
            }

            string member = row.Cells["Member"].Value?.ToString() ?? "";
            string book = row.Cells["Book Title"].Value?.ToString() ?? "";
            lblStatus.Text = $"Selected: {member} → {book} [{rowStatus}]";
        }

        // ── Load full loan record from DB into form fields ───────────────
        private void LoadFullLoanRecord(int loanID)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT
                        l.MemberID,
                        CONCAT(m.FirstName,' ',m.LastName) AS MemberName,
                        l.BookID,
                        b.Title    AS BookTitle,
                        b.Available,
                        l.IssueDate,
                        l.DueDate,
                        l.ReturnDate,
                        l.FineAmount,
                        l.Remarks
                    FROM  Loans   l
                    JOIN  Members m ON l.MemberID = m.MemberID
                    JOIN  Books   b ON l.BookID   = b.BookID
                    WHERE l.LoanID = @id",
                    new[] { new MySqlParameter("@id", loanID) });

                if (dt.Rows.Count == 0) return;
                DataRow r = dt.Rows[0];

                // Member fields
                txtMemberID.Text = r["MemberID"].ToString() ?? "";
                txtMemberName.Text = r["MemberName"].ToString() ?? "";

                // Book fields  (txtBook = visible Book ID input)
                txtBook.Text = r["BookID"].ToString() ?? "";
                txtBookTitle.Text = r["BookTitle"].ToString() ?? "";
                txtAvailable.Text = r["Available"].ToString() ?? "0";
                UpdateAvailabilityLabel(int.Parse(r["Available"].ToString() ?? "0"));

                // Fine
                txtFineAmount.Text = Convert.ToDecimal(r["FineAmount"]).ToString("F2");

                // Remarks
                txtRemarks.Text = r["Remarks"]?.ToString() ?? "";

                // Dates
                if (DateTime.TryParse(r["IssueDate"].ToString(), out DateTime issue))
                    dtpIssueDate.Value = issue;

                if (DateTime.TryParse(r["DueDate"].ToString(), out DateTime due))
                    dtpDueDate.Value = due;

                bool hasReturn =
                    DateTime.TryParse(r["ReturnDate"].ToString(), out DateTime ret);
                dtpReturnDate.Enabled = hasReturn;
                if (hasReturn) dtpReturnDate.Value = ret;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loan record: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPickMember_Click(object sender, EventArgs e)
        {
            // If a numeric ID was typed, look it up directly
            if (int.TryParse(txtMemberID.Text.Trim(), out int id))
            {
                LookupMember(id);
                return;
            }

            string term = txtMemberID.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                MessageBox.Show("Enter a Member ID or name to search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT MemberID,
                             CONCAT(FirstName,' ',LastName) AS FullName
                      FROM   Members
                      WHERE  (FirstName LIKE @s OR LastName LIKE @s OR NIC LIKE @s)
                        AND  IsActive = 1
                      LIMIT  20",
                    new[] { new MySqlParameter("@s", "%" + term + "%") });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No active member found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dt.Rows.Count == 1)
                {
                    LookupMember(Convert.ToInt32(dt.Rows[0]["MemberID"]));
                    return;
                }

                ShowPickerDialog("Select Member", dt, "MemberID", "FullName",
                    pid => LookupMember(pid));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LookupMember(int memberID)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT MemberID,
                             CONCAT(FirstName,' ',LastName) AS FullName,
                             IsActive, ExpiryDate
                      FROM   Members
                      WHERE  MemberID = @id",
                    new[] { new MySqlParameter("@id", memberID) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Member not found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow r = dt.Rows[0];

                if (Convert.ToInt32(r["IsActive"]) == 0)
                {
                    MessageBox.Show("This member is inactive.",
                        "Inactive Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (DateTime.TryParse(r["ExpiryDate"].ToString(), out DateTime exp)
                    && exp < DateTime.Today)
                {
                    MessageBox.Show(
                        $"Member's membership expired on {exp:yyyy-MM-dd}.",
                        "Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtMemberID.Text = r["MemberID"].ToString() ?? "";
                txtMemberName.Text = r["FullName"].ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lookup error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPickBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBook.Text.Trim(), out int id))
            {
                LookupBook(id);
                return;
            }

            string term = txtBook.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                MessageBox.Show("Enter a Book ID or title to search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT BookID, Title, Available
                      FROM   Books
                      WHERE  Title  LIKE @s
                          OR Author LIKE @s
                          OR ISBN   LIKE @s
                      LIMIT  20",
                    new[] { new MySqlParameter("@s", "%" + term + "%") });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No book found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dt.Rows.Count == 1)
                {
                    LookupBook(Convert.ToInt32(dt.Rows[0]["BookID"]));
                    return;
                }

                ShowPickerDialog("Select Book", dt, "BookID", "Title",
                    pid => LookupBook(pid));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LookupBook(int bookID)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT BookID, Title, Available FROM Books WHERE BookID = @id",
                    new[] { new MySqlParameter("@id", bookID) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Book not found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow r = dt.Rows[0];
                int available = Convert.ToInt32(r["Available"]);

                txtBook.Text = r["BookID"].ToString() ?? "";  // visible input
                txtBookTitle.Text = r["Title"].ToString() ?? "";
                txtAvailable.Text = available.ToString();
                UpdateAvailabilityLabel(available);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lookup error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Availability label next to txtAvailable ──────────────────────
        private void UpdateAvailabilityLabel(int available)
        {
            lblAvailable.Text = available > 0 ? "✔ Available" : "✘ Not Available";
            lblAvailable.ForeColor = available > 0 ? Color.DarkGreen : Color.DarkRed;
        }

        // ── Generic picker dialog (multi-result search) ──────────────────
        private void ShowPickerDialog(string title, DataTable dt,
            string idCol, string nameCol, Action<int> onSelect)
        {
            Form picker = new Form
            {
                Text = title,
                Width = 400,
                Height = 320,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            ListBox list = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9f),
                SelectionMode = SelectionMode.One
            };

            foreach (DataRow r in dt.Rows)
                list.Items.Add(
                    new PickerItem(Convert.ToInt32(r[idCol]),
                                  r[nameCol].ToString() ?? ""));

            list.DisplayMember = "Label";

            Button btnOk = new Button
            {
                Text = "Select",
                Dock = DockStyle.Bottom,
                Height = 30
            };

            btnOk.Click += (s, e) =>
            {
                if (list.SelectedItem is PickerItem item)
                {
                    onSelect(item.ID);
                    picker.Close();
                }
            };

            list.DoubleClick += (s, e) => btnOk.PerformClick();

            picker.Controls.Add(list);
            picker.Controls.Add(btnOk);
            picker.ShowDialog(this);
        }

        // Helper class for picker dialog items
        private class PickerItem
        {
            public int ID { get; }
            public string Label { get; }
            public PickerItem(int id, string label) { ID = id; Label = label; }
            public override string ToString() => Label;
        }

        private void dgvLoans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SetFormToEditMode(dgvLoans.Rows[e.RowIndex]);
        }


        // ── Toolbar buttons 
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLoans(
            txtSearch.Text.Trim(),
            cmbStatusFilter.SelectedItem?.ToString() ?? "");
        }

        private void btnNewIssue_Click(object sender, EventArgs e)
        {
            SetFormToNewIssueMode();

        }

        private void btnShowOverdue_Click(object sender, EventArgs e)
        {
            MarkOverdueLoans();
            cmbStatusFilter.SelectedItem = "Overdue";
            LoadLoans("", "Overdue");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetFormToNewIssueMode();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (!ValidateIssue()) return;

            int memberID = int.Parse(txtMemberID.Text.Trim());
            int bookID = int.Parse(txtBook.Text.Trim());   // txtBook = visible Book ID

            // Re-check live availability
            int available = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT Available FROM Books WHERE BookID = @id",
                    new[] { new MySqlParameter("@id", bookID) }) ?? 0);

            if (available <= 0)
            {
                MessageBox.Show("No copies of this book are currently available.",
                    "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Warn if member has overdue loans (don't block)
            int overdueCount = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Loans WHERE MemberID=@id AND Status='Overdue'",
                    new[] { new MySqlParameter("@id", memberID) }) ?? 0);

            if (overdueCount > 0)
            {
                if (MessageBox.Show(
                        $"This member has {overdueCount} overdue loan(s).\n" +
                        "Issue the book anyway?",
                        "Overdue Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) == DialogResult.No)
                    return;
            }

            try
            {
                // Insert loan record
                DatabaseHelper.ExecuteNonQuery(@"
                    INSERT INTO Loans
                        (MemberID, BookID, IssuedBy,
                         IssueDate, DueDate, Status, FineAmount, Remarks)
                    VALUES
                        (@memberID, @bookID, @issuedBy,
                         @issueDate, @dueDate, 'Borrowed', 0.00, @remarks)",
                    new[] {
                        new MySqlParameter("@memberID",  memberID),
                        new MySqlParameter("@bookID",    bookID),
                        new MySqlParameter("@issuedBy",  CurrentUserID),
                        new MySqlParameter("@issueDate", dtpIssueDate.Value.Date),
                        new MySqlParameter("@dueDate",   dtpDueDate.Value.Date),
                        new MySqlParameter("@remarks",   txtRemarks.Text.Trim())
                    });

                // Decrease available count
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Books SET Available = Available - 1 WHERE BookID = @id",
                    new[] { new MySqlParameter("@id", bookID) });

                MessageBox.Show(
                    $"Book issued successfully!\nDue Date: {dtpDueDate.Value:yyyy-MM-dd}",
                    "Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoans();
                SetFormToNewIssueMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error issuing book: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            // txtBookID (hidden) stores the LoanID
            if (string.IsNullOrEmpty(txtBookID.Text) ||
                txtBookID.Text == "0") return;

            int loanID = int.Parse(txtBookID.Text);
            int bookID = int.Parse(txtBook.Text);     // txtBook = visible Book ID
            decimal fine = CalculateFine(dtpDueDate.Value);

            string confirmMsg = fine > 0
                ? $"Return this book?\nFine to collect: Rs. {fine:F2}"
                : "Return this book? (No fine)";

            if (MessageBox.Show(confirmMsg, "Confirm Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                // Mark loan as returned
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE Loans SET
                        ReturnDate = @returnDate,
                        Status     = 'Returned',
                        FineAmount = @fine
                    WHERE LoanID = @loanID",
                    new[] {
                        new MySqlParameter("@returnDate", DateTime.Today),
                        new MySqlParameter("@fine",       fine),
                        new MySqlParameter("@loanID",     loanID)
                    });

                // Restore available count
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Books SET Available = Available + 1 WHERE BookID = @id",
                    new[] { new MySqlParameter("@id", bookID) });

                // Record fine payment if applicable
                if (fine > 0)
                {
                    DatabaseHelper.ExecuteNonQuery(@"
                        INSERT INTO FinePayments
                            (LoanID, AmountPaid, PaidDate, CollectedBy)
                        VALUES
                            (@loanID, @amount, NOW(), @by)",
                        new[] {
                            new MySqlParameter("@loanID", loanID),
                            new MySqlParameter("@amount", fine),
                            new MySqlParameter("@by",     CurrentUserID)
                        });

                    MessageBox.Show(
                        $"Book returned.\nFine of Rs. {fine:F2} has been recorded.",
                        "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Book returned successfully!",
                        "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadLoans();
                SetFormToNewIssueMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning book: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Calculate overdue fine ────────────────────────────────────────
        private decimal CalculateFine(DateTime dueDate)
        {
            int overdueDays = (DateTime.Today - dueDate.Date).Days;
            return overdueDays > 0 ? overdueDays * FINE_PER_DAY : 0m;
        }

        // ── Bulk-update overdue status in DB ─────────────────────────────
        private void MarkOverdueLoans()
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE Loans
                      SET    Status     = 'Overdue',
                             FineAmount = DATEDIFF(CURDATE(), DueDate) * @rate
                      WHERE  Status  = 'Borrowed'
                        AND  DueDate < CURDATE()",
                    new[] { new MySqlParameter("@rate", FINE_PER_DAY) });
            }
            catch { /* Silent — runs on load */ }
        }

        // ── Input validation before Issue ────────────────────────────────
        private bool ValidateIssue()
        {
            if (!int.TryParse(txtMemberID.Text.Trim(), out _) ||
                string.IsNullOrWhiteSpace(txtMemberName.Text))
            {
                MessageBox.Show("Please pick a valid member first.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberID.Focus();
                return false;
            }

            if (!int.TryParse(txtBook.Text.Trim(), out _) ||
                string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please pick a valid book first.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBook.Focus();
                return false;
            }

            if (dtpDueDate.Value.Date <= dtpIssueDate.Value.Date)
            {
                MessageBox.Show("Due Date must be after Issue Date.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDueDate.Focus();
                return false;
            }

            return true;
        }

        private void IssueBookForm_Load(object sender, EventArgs e)
        {

        }
    }
}
