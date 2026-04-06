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
    public partial class ReturnBookForm : Form
    {
      private const decimal FINE_PER_DAY = 10.00m;   // Rs. 10 per overdue day

        // Set from DashboardForm: ReturnBookForm.CurrentUserID = Session.CurrentUserID;
        public static int CurrentUserID { get; set; } = 1;

        public ReturnBookForm()
        {
            InitializeComponent();
            SetupForm();

        }

        // ── Setup ────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            LoadCmbFilter();
            MarkOverdueLoans();
            LoadLoans();
            SetFormToClearMode();

            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnSearch.PerformClick();
            };

            // Recalculate fine whenever Return Date is changed
            dtpReturnDate.ValueChanged += (s, e) => RecalculateFine();
        }

        // ── Populate status filter combo ─────────────────────────────────
        private void LoadCmbFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(
                new object[] { "All Loans", "Borrowed", "Overdue" });
            cmbStatusFilter.SelectedIndex = 0;
        }

        // ── Load active (unreturned) loans into dgvLoans ─────────────────
        private void LoadLoans(string search = "", string status = "")
        {
            try
            {
                string query = @"
                    SELECT
                        l.LoanID                               AS 'ID',
                        l.MemberID                             AS 'MemberID',
                        CONCAT(m.FirstName,' ',m.LastName)     AS 'Member',
                        l.BookID                               AS 'BookID',
                        b.Title                                AS 'Book Title',
                        b.ISBN                                 AS 'ISBN',
                        l.IssueDate                            AS 'Issue Date',
                        l.DueDate                              AS 'Due Date',
                        l.Status                               AS 'Status',
                        l.FineAmount                           AS 'Fine'
                    FROM  Loans   l
                    JOIN  Members m ON l.MemberID = m.MemberID
                    JOIN  Books   b ON l.BookID   = b.BookID
                    WHERE l.Status <> 'Returned'";

                if (!string.IsNullOrEmpty(search))
                    query += @" AND (m.FirstName LIKE @search
                                 OR  m.LastName  LIKE @search
                                 OR  b.Title     LIKE @search
                                 OR  b.ISBN      LIKE @search)";

                if (!string.IsNullOrEmpty(status) && status != "All Loans")
                    query += " AND l.Status = @status";

                query += " ORDER BY l.DueDate ASC";   // most overdue first

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search", "%" + search + "%"),
                    new MySqlParameter("@status", status)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvLoans.DataSource = dt;

                // Hide raw ID columns — used internally only
                if (dgvLoans.Columns["MemberID"] != null)
                    dgvLoans.Columns["MemberID"]!.Visible = false;
                if (dgvLoans.Columns["BookID"] != null)
                    dgvLoans.Columns["BookID"]!.Visible = false;

                StyleDataGrid();
                lblFineWarning.Text = $"Ready — {dt.Rows.Count} active loan(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loans: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGrid styling ─────────────────────────────────────────────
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
                if (row.Cells["Status"]?.Value?.ToString() == "Overdue")
                {
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 235, 235);
                }
            }
        }

        // ── Clear / reset form ───────────────────────────────────────────
        private void SetFormToClearMode()
        {
            lblFormTitle.Text = "Return Book";

            txtLoanID.Text = "";
            txtMemberID.Text = "";
            txtMemberName.Text = "";
            txtBook.Text = "";          // FIX: Book ID field
            txtBookTitle.Text = "";
            txtRemarks.Clear();

            // FIX: Use DateTimePickers, not non-existent TextBoxes
            dtpIssueDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today;
            dtpReturnDate.Value = DateTime.Today;
            dtpReturnDate.Enabled = true;

            txtOverdueDays.Text = "0";
            txtFineAmount.Text = "0.00";
            txtFineAmount.BackColor = SystemColors.Window;
            txtFineAmount.ForeColor = SystemColors.WindowText;

            pnlFineWarning.Visible = false;
            btnReturn.Enabled = false;

            dgvLoans.ClearSelection();
        }


        // ── Populate form from selected grid row ─────────────────────────
        private void PopulateFormFromRow(DataGridViewRow row)
        {
            // FIX 1: LoanID goes into txtLoanID; BookID goes into txtBook
            txtLoanID.Text = row.Cells["ID"].Value?.ToString() ?? "0";
            txtMemberID.Text = row.Cells["MemberID"].Value?.ToString() ?? "";
            txtMemberName.Text = row.Cells["Member"].Value?.ToString() ?? "";
            txtBook.Text = row.Cells["BookID"].Value?.ToString() ?? "";   // FIX
            txtBookTitle.Text = row.Cells["Book Title"].Value?.ToString() ?? "";

            // FIX 2: Populate DateTimePickers (not non-existent TextBoxes)
            dtpIssueDate.Value = Convert.ToDateTime(row.Cells["Issue Date"].Value);
            dtpDueDate.Value = Convert.ToDateTime(row.Cells["Due Date"].Value);

            dtpReturnDate.Value = DateTime.Today;
            dtpReturnDate.Enabled = true;

            RecalculateFine();
            btnReturn.Enabled = true;
            lblFormTitle.Text = "Return Book";

            string member = txtMemberName.Text;
            string book = txtBookTitle.Text;
            string rowStatus = row.Cells["Status"].Value?.ToString() ?? "";
            lblFineWarning.Text = $"Selected: {member} → {book} [{rowStatus}]";
        }

        // ── Recalculate fine based on Due Date vs Return Date ────────────
        private void RecalculateFine()
        {
            // FIX 3: Read due date from DateTimePicker, not non-existent txtDueDate
            DateTime dueDate = dtpDueDate.Value.Date;
            DateTime returnDate = dtpReturnDate.Value.Date;
            int overdueDays = (returnDate - dueDate).Days;

            if (overdueDays > 0)
            {
                decimal fine = overdueDays * FINE_PER_DAY;
                txtOverdueDays.Text = overdueDays.ToString();
                txtFineAmount.Text = fine.ToString("F2");
                txtFineAmount.BackColor = Color.FromArgb(255, 224, 224);
                txtFineAmount.ForeColor = Color.DarkRed;
                pnlFineWarning.Visible = true;
                lblFineWarning.Text =
                    $"⚠ Overdue by {overdueDays} day(s) — Fine: Rs. {fine:F2}";
            }
            else
            {
                txtOverdueDays.Text = "0";
                txtFineAmount.Text = "0.00";
                txtFineAmount.BackColor = SystemColors.Window;
                txtFineAmount.ForeColor = SystemColors.WindowText;
                pnlFineWarning.Visible = false;
            }
        }


        // ── Grid row click 
        private void dgvLoans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PopulateFormFromRow(dgvLoans.Rows[e.RowIndex]);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLoans(
            txtSearch.Text.Trim(),
            cmbStatusFilter.SelectedItem?.ToString() ?? "");

        }

        private void btnShowOverdue_Click(object sender, EventArgs e)
        {
            MarkOverdueLoans();
            cmbStatusFilter.SelectedItem = "Overdue";
            LoadLoans("", "Overdue");

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetFormToClearMode();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!ValidateReturn()) return;

            int loanID = int.Parse(txtLoanID.Text);
            int bookID = int.Parse(txtLoanID.Text);
            decimal fine = decimal.Parse(txtFineAmount.Text);
            DateTime returnDate = dtpReturnDate.Value.Date;

            string confirmMsg = fine > 0
                ? $"Return \"{txtBookTitle.Text}\"?\nFine to collect: Rs. {fine:F2}"
                : $"Return \"{txtBookTitle.Text}\"?\n(No fine)";

            if (MessageBox.Show(confirmMsg, "Confirm Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                // 1 — Mark loan as Returned
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE Loans SET
                        ReturnDate = @returnDate,
                        Status     = 'Returned',
                        FineAmount = @fine,
                        Remarks    = @remarks
                    WHERE LoanID = @loanID",
                    new[] {
                        new MySqlParameter("@returnDate", returnDate),
                        new MySqlParameter("@fine",       fine),
                        new MySqlParameter("@remarks",    txtRemarks.Text.Trim()),
                        new MySqlParameter("@loanID",     loanID)
                    });

                // 2 — Restore book availability
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Books SET Available = Available + 1 WHERE BookID = @id",
                    new[] { new MySqlParameter("@id", bookID) });

                // 3 — Record fine payment if applicable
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
                        $"Book returned successfully!\n" +
                        $"Fine of Rs. {fine:F2} has been recorded.",
                        "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Book returned successfully!",
                        "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadLoans();
                SetFormToClearMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning book: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Validation ────────────────────────────────────────────────────
        private bool ValidateReturn()
        {
            if (string.IsNullOrEmpty(txtLoanID.Text) || txtLoanID.Text == "0")
            {
                MessageBox.Show("Please select a loan from the list.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // FIX 5: Validate against dtpIssueDate, not non-existent txtIssueDate
            if (dtpReturnDate.Value.Date < dtpIssueDate.Value.Date)
            {
                MessageBox.Show("Return Date cannot be before Issue Date.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpReturnDate.Focus();
                return false;
            }

            return true;
        }

        // ── Mark overdue loans in DB (runs on load) ───────────────────────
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
            catch { /* Silent — non-critical */ }
        }


    }
}
