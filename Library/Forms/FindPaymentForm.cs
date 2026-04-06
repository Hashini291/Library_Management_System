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
    public partial class FindPaymentForm : Form
    {
        // ── Internal state ────────────────────────────────────────────────
        private int _selectedPaymentID = 0;


        public FindPaymentForm()
        {
            InitializeComponent();
            SetupForm();
        }


        // ── Setup ─────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            LoadCmbFilter();

            // Default date range: first of current month → today
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;

            // Detail panel pickers start at today
            dtpPaidDate.Value = DateTime.Today;
            dtpIssueDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today;
            dtpReturnDate.Value = DateTime.Today;

            LoadPayments();
            SetDetailToBlank();

            // Enter key triggers search
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnSearch.PerformClick();
            };
        }

        // ── Populate status filter combo ──────────────────────────────────
        private void LoadCmbFilter()
        {
            cmbFilter.Items.Clear();
            cmbFilter.Items.AddRange(new object[]
                { "All Time", "Today", "This Week", "This Month", "Custom Range" });
            cmbFilter.SelectedIndex = 3;   // default: This Month
        }

        // ── DataGrid initial styling ──────────────────────────────────────
        private void SetupDataGrid()
        {
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPayments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvPayments.ColumnHeadersHeight = 35;
            dgvPayments.RowTemplate.Height = 28;
            dgvPayments.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvPayments.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        // ── Main data loader ──────────────────────────────────────────────
        private void LoadPayments(string search = "")
        {
            try
            {
                string dateClause = BuildDateClause(
                    cmbFilter.SelectedItem?.ToString() ?? "All Time");

                string query = @"
                    SELECT
                        fp.PaymentID                               AS 'ID',
                        fp.LoanID                                  AS 'LoanID',
                        l.BookID                                   AS 'BookID',
                        CONCAT(m.FirstName, ' ', m.LastName)       AS 'Member',
                        b.Title                                    AS 'Book Title',
                        b.ISBN                                     AS 'ISBN',
                        l.IssueDate                                AS 'Issue Date',
                        l.DueDate                                  AS 'Due Date',
                        l.ReturnDate                               AS 'Return Date',
                        l.FineAmount                               AS 'Fine Amount',
                        fp.AmountPaid                              AS 'Amount Paid',
                        fp.PaidDate                                AS 'Paid Date',
                        u.FullName                                 AS 'Collected By'
                    FROM  FinePayments fp
                    JOIN  Loans   l  ON fp.LoanID      = l.LoanID
                    JOIN  Members m  ON l.MemberID     = m.MemberID
                    JOIN  Books   b  ON l.BookID       = b.BookID
                    JOIN  Users   u  ON fp.CollectedBy = u.UserID
                    WHERE 1 = 1";

                if (!string.IsNullOrEmpty(search))
                    query += @" AND (m.FirstName LIKE @search
                                 OR  m.LastName  LIKE @search
                                 OR  b.Title     LIKE @search
                                 OR  b.ISBN      LIKE @search
                                 OR  u.FullName  LIKE @search)";

                query += dateClause;
                query += " ORDER BY fp.PaidDate DESC";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search",   "%" + search + "%"),
                    new MySqlParameter("@dateFrom", dtpFrom.Value.Date),
                    new MySqlParameter("@dateTo",
                        dtpTo.Value.Date.AddDays(1).AddSeconds(-1))
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvPayments.DataSource = dt;

                // Hide raw ID columns — used internally only
                if (dgvPayments.Columns["LoanID"] != null)
                    dgvPayments.Columns["LoanID"]!.Visible = false;
                if (dgvPayments.Columns["BookID"] != null)
                    dgvPayments.Columns["BookID"]!.Visible = false;

                StyleDataGrid();
                UpdateSummary(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Build WHERE date clause from filter selection ──────────────────
        private string BuildDateClause(string filter)
        {
            return filter switch
            {
                "Today" => " AND DATE(fp.PaidDate) = CURDATE()",
                "This Week" => " AND fp.PaidDate >= " +
                                  "DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)" +
                                  " AND fp.PaidDate < " +
                                  "DATE_ADD(DATE_SUB(CURDATE()," +
                                  " INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)",
                "This Month" => " AND YEAR(fp.PaidDate)  = YEAR(CURDATE())" +
                                  " AND MONTH(fp.PaidDate) = MONTH(CURDATE())",
                "Custom Range" => " AND fp.PaidDate BETWEEN @dateFrom AND @dateTo",
                _ => ""    // All Time — no date restriction
            };
        }

        // ── Row colouring: green = fully paid, orange = partial ───────────
        private void StyleDataGrid()
        {
            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                object? fineObj = row.Cells["Fine Amount"]?.Value;
                object? paidObj = row.Cells["Amount Paid"]?.Value;

                if (fineObj == null || fineObj == DBNull.Value ||
                    paidObj == null || paidObj == DBNull.Value) continue;

                decimal fine = Convert.ToDecimal(fineObj);
                decimal paid = Convert.ToDecimal(paidObj);

                if (paid >= fine)
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                else
                {
                    row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                }
            }
        }

        // ── Summary bar — records count + total collected ─────────────────
        // label1  = total amount value  (matches Designer: label1 at Y=96)
        // lblCount = record count value  (matches Designer: lblCount at Y=13)
        // lblStatus = status message     (matches Designer: lblStatus at Y=135)
        private void UpdateSummary(DataTable dt)
        {
            int count = dt.Rows.Count;
            decimal total = 0m;

            foreach (DataRow row in dt.Rows)
                if (row["Amount Paid"] != DBNull.Value)
                    total += Convert.ToDecimal(row["Amount Paid"]);

            lblCount.Text = count.ToString();
            label1.Text = $"Rs. {total:N2}";
            lblStatus.Text = $"✔ {count} payment record(s) found";
        }

        // ── Populate detail panel from selected grid row ───────────────────
        private void PopulateDetailFromRow(DataGridViewRow row)
        {
            _selectedPaymentID = Convert.ToInt32(row.Cells["ID"].Value ?? 0);

            // Internal hidden IDs
            txtPaymentID.Text = row.Cells["ID"].Value?.ToString() ?? "";
            txtLoanID.Text = row.Cells["LoanID"].Value?.ToString() ?? "";
            txtBookID.Text = row.Cells["BookID"].Value?.ToString() ?? "";

            // ── PAYMENT section ──────────────────────────────────────────
            dtpPaidDate.Value = SafeDate(row.Cells["Paid Date"].Value);
            txtAmountPaid.Text = SafeDecimal(row.Cells["Amount Paid"].Value);
            txtCollectedBy.Text = row.Cells["Collected By"].Value?.ToString() ?? "";

            // ── LOAN section ─────────────────────────────────────────────
            dtpIssueDate.Value = SafeDate(row.Cells["Issue Date"].Value);
            dtpDueDate.Value = SafeDate(row.Cells["Due Date"].Value);
            dtpReturnDate.Value = SafeDate(row.Cells["Return Date"].Value);
            txtFineAmount.Text = SafeDecimal(row.Cells["Fine Amount"].Value);

            // ── MEMBER section ───────────────────────────────────────────
            txtMemberName.Text = row.Cells["Member"].Value?.ToString() ?? "";

            // ── BOOK section ─────────────────────────────────────────────
            txtBookTitle.Text = row.Cells["Book Title"].Value?.ToString() ?? "";
            txtISBN.Text = row.Cells["ISBN"].Value?.ToString() ?? "";

            // Colour Amount Paid: green = fully paid, red = partial
            decimal fine = decimal.TryParse(txtFineAmount.Text, out decimal f) ? f : 0;
            decimal paid = decimal.TryParse(txtAmountPaid.Text, out decimal p) ? p : 0;

            if (paid >= fine)
            {
                txtAmountPaid.BackColor = Color.FromArgb(220, 255, 220);
                txtAmountPaid.ForeColor = Color.DarkGreen;
            }
            else
            {
                txtAmountPaid.BackColor = Color.FromArgb(255, 224, 224);
                txtAmountPaid.ForeColor = Color.DarkRed;
            }

            lblFormTitle.Text = "Find Payments";
            lblStatus.Text = $"Selected Payment ID: {_selectedPaymentID}";
        }

        // ── Reset all detail fields to blank ─────────────────────────────
        private void SetDetailToBlank()
        {
            _selectedPaymentID = 0;
            lblFormTitle.Text = "Find Payments";

            txtPaymentID.Text = "";
            txtLoanID.Text = "";
            txtBookID.Text = "";

            dtpPaidDate.Value = DateTime.Today;
            txtAmountPaid.Text = "";
            txtAmountPaid.BackColor = SystemColors.Window;
            txtAmountPaid.ForeColor = SystemColors.WindowText;
            txtCollectedBy.Text = "";

            dtpIssueDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today;
            dtpReturnDate.Value = DateTime.Today;
            txtFineAmount.Text = "";

            txtMemberName.Text = "";
            txtBookTitle.Text = "";
            txtISBN.Text = "";

            lblStatus.Text = "Ready";
            dgvPayments.ClearSelection();
        }

        // ── Safe value helpers ────────────────────────────────────────────
        private static DateTime SafeDate(object? val) =>
            val == null || val == DBNull.Value
                ? DateTime.Today
                : Convert.ToDateTime(val);

        private static string SafeDecimal(object? val) =>
            val == null || val == DBNull.Value
                ? "0.00"
                : Convert.ToDecimal(val).ToString("F2");

        // ── Event handlers ────────────────────────────────────────────────



        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPayments(txtSearch.Text.Trim());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilter.SelectedIndex = 3;   // reset to This Month
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            LoadPayments();
            SetDetailToBlank();
        }

        // Enable/disable custom date pickers based on filter selection
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCustom = cmbFilter.SelectedItem?.ToString() == "Custom Range";
            dtpFrom.Enabled = isCustom;
            dtpTo.Enabled = isCustom;
            lblFrom.Enabled = isCustom;
            lblTo.Enabled = isCustom;
        }

        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PopulateDetailFromRow(dgvPayments.Rows[e.RowIndex]);
        }
    }
}
