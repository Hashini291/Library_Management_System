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
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            SetupForm();
        }

        // ── Setup ─────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            LoadReportTypes();

            // Default date range: start of current month → today
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;

            lblStatus.Text = "Select a report type and click Run Report.";
        }

        // ── Report type combo ─────────────────────────────────────────────
        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
            {
                "All Loans",
                "Overdue Loans",
                "Returned Books",
                "Fine Collections",
                "Most Borrowed Books",
                "Active Members",
                "Low Stock Books"
            });
            cmbReportType.SelectedIndex = 0;
        }

        // ── DataGrid initial styling (identical to all other forms) ───────
        private void SetupDataGrid()
        {
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvReport.ColumnHeadersHeight = 35;
            dgvReport.RowTemplate.Height = 28;
            dgvReport.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        // ── Run selected report ───────────────────────────────────────────
        private void RunReport()
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(reportType))
            {
                MessageBox.Show("Please select a report type.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = reportType switch
                {
                    "All Loans" => ReportAllLoans(),
                    "Overdue Loans" => ReportOverdueLoans(),
                    "Returned Books" => ReportReturnedBooks(),
                    "Fine Collections" => ReportFineCollections(),
                    "Most Borrowed Books" => ReportMostBorrowedBooks(),
                    "Active Members" => ReportActiveMembers(),
                    "Low Stock Books" => ReportLowStockBooks(),
                    _ => new DataTable()
                };

                dgvReport.DataSource = dt;
                StyleReportGrid(reportType, dt);
                UpdateSummary(reportType, dt);
                btnExportCSV.Enabled = dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running report: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════════
        // REPORT QUERIES
        // ════════════════════════════════════════════════════════════════

        // 1 — All Loans (date-range filtered by IssueDate)
        private DataTable ReportAllLoans()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    l.LoanID                               AS 'Loan ID',
                    CONCAT(m.FirstName,' ',m.LastName)     AS 'Member',
                    b.Title                                AS 'Book Title',
                    b.ISBN                                 AS 'ISBN',
                    l.IssueDate                            AS 'Issue Date',
                    l.DueDate                              AS 'Due Date',
                    l.ReturnDate                           AS 'Return Date',
                    l.Status                               AS 'Status',
                    l.FineAmount                           AS 'Fine (Rs.)'
                FROM  Loans   l
                JOIN  Members m ON l.MemberID = m.MemberID
                JOIN  Books   b ON l.BookID   = b.BookID
                WHERE l.IssueDate BETWEEN @from AND @to
                ORDER BY l.IssueDate DESC",
                DateParams());
        }

        // 2 — Overdue Loans (live, no date filter needed)
        private DataTable ReportOverdueLoans()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    l.LoanID                               AS 'Loan ID',
                    CONCAT(m.FirstName,' ',m.LastName)     AS 'Member',
                    m.Phone                                AS 'Phone',
                    b.Title                                AS 'Book Title',
                    l.IssueDate                            AS 'Issue Date',
                    l.DueDate                              AS 'Due Date',
                    DATEDIFF(CURDATE(), l.DueDate)         AS 'Days Overdue',
                    l.FineAmount                           AS 'Fine (Rs.)'
                FROM  Loans   l
                JOIN  Members m ON l.MemberID = m.MemberID
                JOIN  Books   b ON l.BookID   = b.BookID
                WHERE l.Status = 'Overdue'
                ORDER BY l.DueDate ASC");
        }

        // 3 — Returned Books (date-range filtered by ReturnDate)
        private DataTable ReportReturnedBooks()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    l.LoanID                               AS 'Loan ID',
                    CONCAT(m.FirstName,' ',m.LastName)     AS 'Member',
                    b.Title                                AS 'Book Title',
                    b.ISBN                                 AS 'ISBN',
                    l.IssueDate                            AS 'Issue Date',
                    l.DueDate                              AS 'Due Date',
                    l.ReturnDate                           AS 'Return Date',
                    l.FineAmount                           AS 'Fine (Rs.)'
                FROM  Loans   l
                JOIN  Members m ON l.MemberID = m.MemberID
                JOIN  Books   b ON l.BookID   = b.BookID
                WHERE l.Status     = 'Returned'
                  AND l.ReturnDate BETWEEN @from AND @to
                ORDER BY l.ReturnDate DESC",
                DateParams());
        }

        // 4 — Fine Collections (date-range filtered by PaidDate)
        private DataTable ReportFineCollections()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    fp.PaymentID                               AS 'Payment ID',
                    CONCAT(m.FirstName,' ',m.LastName)         AS 'Member',
                    b.Title                                    AS 'Book Title',
                    l.FineAmount                               AS 'Original Fine (Rs.)',
                    fp.AmountPaid                              AS 'Amount Paid (Rs.)',
                    fp.PaidDate                                AS 'Paid Date',
                    u.FullName                                 AS 'Collected By'
                FROM  FinePayments fp
                JOIN  Loans   l  ON fp.LoanID      = l.LoanID
                JOIN  Members m  ON l.MemberID     = m.MemberID
                JOIN  Books   b  ON l.BookID       = b.BookID
                JOIN  Users   u  ON fp.CollectedBy = u.UserID
                WHERE fp.PaidDate BETWEEN @from AND @to
                ORDER BY fp.PaidDate DESC",
                DateParams());
        }

        // 5 — Most Borrowed Books (top 20, all time — date range ignored)
        private DataTable ReportMostBorrowedBooks()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    b.BookID                AS 'Book ID',
                    b.Title                 AS 'Title',
                    b.Author                AS 'Author',
                    b.Category              AS 'Category',
                    b.ISBN                  AS 'ISBN',
                    COUNT(l.LoanID)         AS 'Times Borrowed',
                    b.Quantity              AS 'Total Copies',
                    b.Available             AS 'Available'
                FROM  Books b
                LEFT  JOIN Loans l ON b.BookID = l.BookID
                GROUP BY b.BookID, b.Title, b.Author,
                         b.Category, b.ISBN, b.Quantity, b.Available
                ORDER BY COUNT(l.LoanID) DESC
                LIMIT 20");
        }

        // 6 — Active Members
        private DataTable ReportActiveMembers()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    m.MemberID                              AS 'Member ID',
                    CONCAT(m.FirstName,' ',m.LastName)      AS 'Full Name',
                    m.NIC                                   AS 'NIC',
                    m.Phone                                 AS 'Phone',
                    m.Email                                 AS 'Email',
                    m.MemberType                            AS 'Type',
                    m.JoinDate                              AS 'Join Date',
                    m.ExpiryDate                            AS 'Expiry Date',
                    COUNT(l.LoanID)                         AS 'Total Loans',
                    SUM(CASE WHEN l.Status IN ('Borrowed','Overdue')
                              THEN 1 ELSE 0 END)            AS 'Active Loans'
                FROM  Members m
                LEFT  JOIN Loans l ON m.MemberID = l.MemberID
                WHERE m.IsActive = 1
                GROUP BY m.MemberID, m.FirstName, m.LastName,
                         m.NIC, m.Phone, m.Email,
                         m.MemberType, m.JoinDate, m.ExpiryDate
                ORDER BY m.FirstName, m.LastName");
        }

        // 7 — Low Stock Books (Available = 0 or Available < 2)
        private DataTable ReportLowStockBooks()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT
                    b.BookID           AS 'Book ID',
                    b.Title            AS 'Title',
                    b.Author           AS 'Author',
                    b.Category         AS 'Category',
                    b.ISBN             AS 'ISBN',
                    b.ShelfLocation    AS 'Shelf',
                    b.Quantity         AS 'Total Copies',
                    b.Available        AS 'Available',
                    (b.Quantity - b.Available) AS 'On Loan'
                FROM  Books b
                WHERE b.Available < 2
                ORDER BY b.Available ASC, b.Title ASC");
        }

        // ── Date parameter helper ──────────────────────────────────────────
        private MySqlParameter[] DateParams()
        {
            return new[]
            {
                new MySqlParameter("@from", dtpFrom.Value.Date),
                new MySqlParameter("@to",
                    dtpTo.Value.Date.AddDays(1).AddSeconds(-1))
            };
        }


        // ════════════════════════════════════════════════════════════════
        // GRID STYLING PER REPORT TYPE
        // ════════════════════════════════════════════════════════════════
        private void StyleReportGrid(string reportType, DataTable dt)
        {
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                switch (reportType)
                {
                    case "All Loans":
                        StyleByStatus(row, "Status");
                        break;

                    case "Overdue Loans":
                        // All rows are overdue — highlight by severity
                        if (row.Cells["Days Overdue"]?.Value != null &&
                            row.Cells["Days Overdue"].Value != DBNull.Value)
                        {
                            int days = Convert.ToInt32(row.Cells["Days Overdue"].Value);
                            if (days > 30)
                            {
                                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                                row.DefaultCellStyle.BackColor =
                                    Color.FromArgb(255, 220, 220);
                            }
                            else
                            {
                                row.DefaultCellStyle.ForeColor =
                                    Color.FromArgb(180, 50, 0);
                            }
                        }
                        break;

                    case "Fine Collections":
                        // Highlight partial payments
                        if (row.Cells["Original Fine (Rs.)"]?.Value != null &&
                            row.Cells["Amount Paid (Rs.)"]?.Value != null &&
                            row.Cells["Original Fine (Rs.)"].Value != DBNull.Value &&
                            row.Cells["Amount Paid (Rs.)"].Value != DBNull.Value)
                        {
                            decimal orig = Convert.ToDecimal(
                                row.Cells["Original Fine (Rs.)"].Value);
                            decimal paid = Convert.ToDecimal(
                                row.Cells["Amount Paid (Rs.)"].Value);

                            row.DefaultCellStyle.ForeColor =
                                paid >= orig ? Color.DarkGreen : Color.DarkOrange;
                        }
                        break;

                    case "Low Stock Books":
                        if (row.Cells["Available"]?.Value != null &&
                            row.Cells["Available"].Value != DBNull.Value)
                        {
                            int avail = Convert.ToInt32(
                                row.Cells["Available"].Value);

                            if (avail == 0)
                            {
                                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                                row.DefaultCellStyle.BackColor =
                                    Color.FromArgb(255, 235, 235);
                            }
                            else
                            {
                                row.DefaultCellStyle.ForeColor =
                                    Color.FromArgb(160, 80, 0);
                            }
                        }
                        break;

                    case "Active Members":
                        // Warn on expired membership
                        if (row.Cells["Expiry Date"]?.Value != null &&
                            row.Cells["Expiry Date"].Value != DBNull.Value)
                        {
                            DateTime exp = Convert.ToDateTime(
                                row.Cells["Expiry Date"].Value);
                            if (exp < DateTime.Today)
                                row.DefaultCellStyle.ForeColor = Color.Gray;
                        }
                        break;
                }
            }
        }

        // Shared status colouring (used by All Loans)
        private static void StyleByStatus(DataGridViewRow row, string col)
        {
            string status = row.Cells[col]?.Value?.ToString() ?? "";
            switch (status)
            {
                case "Overdue":
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 235, 235);
                    break;
                case "Returned":
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                    break;
                case "Borrowed":
                    row.DefaultCellStyle.ForeColor =
                        Color.FromArgb(30, 58, 95);
                    break;
            }
        }

        // ── Summary bar ───────────────────────────────────────────────────
        private void UpdateSummary(string reportType, DataTable dt)
        {
            int rows = dt.Rows.Count;
            lblRowCount.Text = rows.ToString();

            // Calculate total fine/paid for relevant reports
            decimal total = 0m;
            string totalLabel = "";

            if (reportType == "Fine Collections")
            {
                foreach (DataRow r in dt.Rows)
                    if (r["Amount Paid (Rs.)"] != DBNull.Value)
                        total += Convert.ToDecimal(r["Amount Paid (Rs.)"]);
                totalLabel = $"Total Collected: Rs. {total:N2}";
            }
            else if (reportType is "All Loans" or "Overdue Loans")
            {
                string fineCol = reportType == "All Loans"
                    ? "Fine (Rs.)" : "Fine (Rs.)";
                foreach (DataRow r in dt.Rows)
                    if (r.Table.Columns.Contains(fineCol) &&
                        r[fineCol] != DBNull.Value)
                        total += Convert.ToDecimal(r[fineCol]);
                totalLabel = total > 0
                    ? $"Total Fines: Rs. {total:N2}" : "";
            }

            lblTotalFines.Text = totalLabel;
            lblStatus.Text =
                $"✔ {reportType} — {rows} record(s)   " +
                $"{dtpFrom.Value:yyyy-MM-dd} → {dtpTo.Value:yyyy-MM-dd}";
        }

        // ── CSV Export ────────────────────────────────────────────────────
        private void ExportToCSV()
        {
            if (dgvReport.DataSource is not DataTable dt || dt.Rows.Count == 0)
                return;

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Export Report as CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName =
                    $"{cmbReportType.SelectedItem}_{DateTime.Today:yyyyMMdd}.csv",
                DefaultExt = "csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                // Header row
                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append(QuoteCSV(col.ColumnName));
                    sb.Append(',');
                }
                sb.Length--;     // remove trailing comma
                sb.AppendLine();

                // Data rows
                foreach (DataRow row in dt.Rows)
                {
                    foreach (object? cell in row.ItemArray)
                    {
                        sb.Append(QuoteCSV(cell?.ToString() ?? ""));
                        sb.Append(',');
                    }
                    sb.Length--;
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    $"Report exported successfully!\n{sfd.FileName}",
                    "Exported", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Wrap CSV cell value in quotes and escape internal quotes
        private static string QuoteCSV(string value) =>
            "\"" + value.Replace("\"", "\"\"") + "\"";


        // ── Event handlers ────────────────────────────────────────────────
        private void btnRun_Click(object sender, EventArgs e)
        {
            RunReport();
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            ExportToCSV();
        }


        // Re-run on report type change to give immediate feedback
        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear grid when changing type so stale columns don't show
            dgvReport.DataSource = null;
            lblRowCount.Text = "0";
            lblTotalFines.Text = "";
            btnExportCSV.Enabled = false;

            string reportType = cmbReportType.SelectedItem?.ToString() ?? "";

            // Overdue + Most Borrowed are date-range-independent — disable pickers
            bool needsDate = reportType is not "Overdue Loans"
                                       and not "Most Borrowed Books";
            dtpFrom.Enabled = needsDate;
            dtpTo.Enabled = needsDate;
            lblFrom.Enabled = needsDate;
            lblTo.Enabled = needsDate;

            lblStatus.Text =
                $"Ready — click Run Report to load \"{reportType}\"";
        }
    }
}
