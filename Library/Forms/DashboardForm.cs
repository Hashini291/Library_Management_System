using Library.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Library.Forms
{
    public partial class DashboardForm : Form
    {
        private Form? _activeChildForm = null;

        public DashboardForm()
        {
            InitializeComponent();
            SetupDashboard();
        }

        private void SetupDashboard()
        {
            lblLoggedUser.Text = "👤 " + Session.FullName;
            btnNavUsers.Visible = Session.IsAdmin;
            HighlightActiveButton(btnNavDashboard);
            LoadStatCards();
            LoadRecentLoans();
            UpdateDateTime();
        }

        private void LoadStatCards()
        {
            try
            {
                int totalBooks = Convert.ToInt32(
                    DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Books") ?? 0);
                lblCardBooksCount.Text = totalBooks.ToString();

                int totalMembers = Convert.ToInt32(
                    DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Members WHERE IsActive = 1") ?? 0);
                lblCardMembersCount.Text = totalMembers.ToString();

                int activeLoans = Convert.ToInt32(
                    DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Loans WHERE Status = 'Borrowed'") ?? 0);
                lblCardLoansCount.Text = activeLoans.ToString();

                int overdue = Convert.ToInt32(
                    DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Loans " +
                        "WHERE Status = 'Borrowed' AND DueDate < CURDATE()") ?? 0);
                lblCardOverdueCount.Text = overdue.ToString();

                pnlCardOverdue.BackColor = overdue > 0
                    ? Color.FromArgb(255, 235, 235)
                    : Color.White;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stats: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentLoans()
        {
            try
            {
                string query = @"
                    SELECT 
                        L.LoanID AS 'Loan ID',
                        CONCAT(M.FirstName,' ',M.LastName) AS 'Member',
                        B.Title  AS 'Book Title',
                        L.IssueDate AS 'Issue Date',
                        L.DueDate   AS 'Due Date',
                        L.Status    AS 'Status'
                    FROM Loans L
                    JOIN Members M ON L.MemberID = M.MemberID
                    JOIN Books   B ON L.BookID   = B.BookID
                    ORDER BY L.LoanID DESC
                    LIMIT 10";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvRecentLoans.DataSource = dt;
                StyleDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loans: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleDataGrid()
        {
            dgvRecentLoans.EnableHeadersVisualStyles = false;
            dgvRecentLoans.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvRecentLoans.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentLoans.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvRecentLoans.ColumnHeadersHeight = 35;
            dgvRecentLoans.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvRecentLoans.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
            dgvRecentLoans.RowTemplate.Height = 28;

            foreach (DataGridViewRow row in dgvRecentLoans.Rows)
            {
                if (row.Cells["Status"]?.Value != null)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    row.Cells["Status"].Style.ForeColor = status switch
                    {
                        "Returned" => Color.Green,
                        "Borrowed" => Color.DarkOrange,
                        "Overdue" => Color.Red,
                        _ => Color.Black
                    };
                }
            }
        }


        private void timerClock_Tick_1(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss");
        }

        private void HighlightActiveButton(Button activeBtn)
        {
            Button[] navButtons = {
                btnNavDashboard, btnNavBooks, btnNavMembers,
                btnNavIssue, btnNavReturn, btnNavFines,
                btnNavUsers, btnNavReports
            };

            foreach (Button btn in navButtons)
                btn.BackColor = Color.FromArgb(30, 58, 95);

            activeBtn.BackColor = Color.FromArgb(52, 100, 150);
        }

        private void OpenChildForm(Form childForm)
        {
            _activeChildForm?.Close();
            _activeChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.None;
            childForm.Size = new Size(860, 560);
            childForm.Location = new Point(225, 80);
            childForm.BackColor = Color.FromArgb(240, 244, 248);

            this.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }



        // ── Nav buttons ───────────────────────────────────────────────
        private void btnNavDashboard_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavDashboard);
            lblPageTitle.Text = "Dashboard";
            _activeChildForm?.Close();
            LoadStatCards();
            LoadRecentLoans();

        }

        private void btnNavBooks_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavBooks);
            lblPageTitle.Text = "Book Management";
            OpenChildForm(new BookManagementForm());

        }

        private void btnNavMembers_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavMembers);
            lblPageTitle.Text = "Member Management";
            OpenChildForm(new MemberManagementForm());

        }

        private void btnNavIssue_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavIssue);
            lblPageTitle.Text = "Issue Book";
            OpenChildForm(new IssueBookForm());

        }

        private void btnNavReturn_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavReturn);
            lblPageTitle.Text = "Return Book";
            OpenChildForm(new ReturnBookForm());
        }

        private void btnNavFines_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavFines);
            lblPageTitle.Text = "Fine Payments";
            OpenChildForm(new FindPaymentForm());
        }

        private void btnNavUsers_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavUsers);
            lblPageTitle.Text = "User Management";
            OpenChildForm(new UserManagementForm());
        }

        private void btnNavReports_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavReports);
            lblPageTitle.Text = "Reports";
            OpenChildForm(new ReportsForm());
        }


        // ── Quick action buttons ──────────────────────────────────────

        private void btnQuickIssue_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavIssue);
            lblPageTitle.Text = "Issue Book";
            OpenChildForm(new IssueBookForm());
        }

        private void btnQuickReturn_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavReturn);
            lblPageTitle.Text = "Return Book";
            OpenChildForm(new ReturnBookForm());
        }

        private void btnQuickMember_Click_1(object sender, EventArgs e)
        {
            HighlightActiveButton(btnNavMembers);
            lblPageTitle.Text = "Member Management";
            OpenChildForm(new MemberManagementForm());
        }




        // ── Hover effects ─────────────────────────────────────────────
        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn &&
                btn.BackColor != Color.FromArgb(52, 100, 150))
                btn.BackColor = Color.FromArgb(40, 75, 120);
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn &&
                btn.BackColor != Color.FromArgb(52, 100, 150))
                btn.BackColor = Color.FromArgb(30, 58, 95);
        }



        // ── Logout ────────────────────────────────────────────────────

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Are you sure you want to logout?",
    "Logout",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Clear();
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}
