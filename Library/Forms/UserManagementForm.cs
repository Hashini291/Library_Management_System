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
    public partial class UserManagementForm : Form
    {

        // ── State ─────────────────────────────────────────────────────────
        private bool _isEditMode = false;

        public UserManagementForm()
        {
            InitializeComponent();
            SetupForm();
        }


        // ── Setup ─────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            LoadRoleFilter();
            LoadUsers();
            SetFormToAddMode();

            // Enter key triggers search
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnSearch.PerformClick();
            };

            // Toggle password visibility
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
            };
        }

        // ── Load users into DataGridView ──────────────────────────────────
        private void LoadUsers(string search = "", string role = "")
        {
            try
            {
                string query = @"
                    SELECT
                        UserID                                       AS 'ID',
                        FullName                                     AS 'Full Name',
                        Username                                     AS 'Username',
                        Role                                         AS 'Role',
                        CASE WHEN IsActive = 1
                             THEN 'Active' ELSE 'Inactive' END       AS 'Status'
                    FROM Users
                    WHERE 1 = 1";

                if (!string.IsNullOrEmpty(search))
                    query += @" AND (FullName  LIKE @search
                                 OR  Username  LIKE @search)";

                if (!string.IsNullOrEmpty(role) && role != "All Roles")
                    query += " AND Role = @role";

                query += " ORDER BY FullName";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search", "%" + search + "%"),
                    new MySqlParameter("@role",   role)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvUsers.DataSource = dt;
                StyleDataGrid();
                UpdateStatusBar(dt.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGrid initial styling ──────────────────────────────────────
        private void SetupDataGrid()
        {
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 35;
            dgvUsers.RowTemplate.Height = 28;
            dgvUsers.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        // ── Row colouring: Inactive = grey, Admin = navy ──────────────────
        private void StyleDataGrid()
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                string role = row.Cells["Role"]?.Value?.ToString() ?? "";

                if (status == "Inactive")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                else if (role == "Admin")
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 95);
            }
        }

        // ── Populate role filter combo + form combo ───────────────────────
        private void LoadRoleFilter()
        {
            // Toolbar filter
            cmbFilter.Items.Clear();
            cmbFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Staff" });
            cmbFilter.SelectedIndex = 0;

            // Detail panel role picker
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Admin", "Staff" });
            cmbRole.SelectedIndex = 1;   // default: Staff
        }

        // ── Set form to ADD mode ──────────────────────────────────────────
        private void SetFormToAddMode()
        {
            _isEditMode = false;
            lblFormTitle.Text = "Add New User";
            btnSave.Text = "💾 Save User";
            btnDelete.Enabled = false;

            txtUserID.Text = "0";
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 1;   // Staff
            chkIsActive.Checked = true;
            chkShowPassword.Checked = false;
            txtPassword.PasswordChar = '●';

            dgvUsers.ClearSelection();
            txtFullName.Focus();
            lblStatus.Text = "● Ready — enter details to add a new user";
        }

        // ── Set form to EDIT mode from selected grid row ──────────────────
        private void SetFormToEditMode(DataGridViewRow row)
        {
            _isEditMode = false;   // reset so LoadFullUserRecord can set it
            int userID = Convert.ToInt32(row.Cells["ID"].Value ?? 0);

            // Prevent editing your own record (avoid accidental self-lockout)
            if (userID == Session.UserID)
            {
                MessageBox.Show(
                    "You cannot edit your own account here.\n" +
                    "Contact another Admin to make changes.",
                    "Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isEditMode = true;
            lblFormTitle.Text = "Edit User";
            btnSave.Text = "💾 Update User";
            btnDelete.Enabled = true;

            txtUserID.Text = userID.ToString();
            txtFullName.Text = row.Cells["Full Name"].Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            chkIsActive.Checked =
                row.Cells["Status"].Value?.ToString() == "Active";

            string role = row.Cells["Role"].Value?.ToString() ?? "Staff";
            int roleIdx = cmbRole.FindStringExact(role);
            cmbRole.SelectedIndex = roleIdx >= 0 ? roleIdx : 1;

            // Load hashed/plain password from DB into field
            LoadPasswordFromDB(userID);

            chkShowPassword.Checked = false;
            txtPassword.PasswordChar = '●';

            lblStatus.Text = $"● Editing: {txtFullName.Text}";
        }

        // ── Load password from DB (display in masked field) ───────────────
        private void LoadPasswordFromDB(int userID)
        {
            try
            {
                object? pwd = DatabaseHelper.ExecuteScalar(
                    "SELECT Password FROM Users WHERE UserID = @id",
                    new[] { new MySqlParameter("@id", userID) });
                txtPassword.Text = pwd?.ToString() ?? "";
            }
            catch { /* Non-critical */ }
        }

        // ── Validation ────────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        // ── INSERT new user ───────────────────────────────────────────────
        private void InsertUser()
        {
            // Check duplicate username
            int count = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @u",
                    new[] { new MySqlParameter("@u", txtUsername.Text.Trim()) }) ?? 0);

            if (count > 0)
            {
                MessageBox.Show("That username is already taken. Choose another.",
                    "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            string query = @"
                INSERT INTO Users
                    (FullName, Username, Password, Role, IsActive)
                VALUES
                    (@fullName, @username, @password, @role, @isActive)";

            MySqlParameter[] p = {
                new MySqlParameter("@fullName", txtFullName.Text.Trim()),
                new MySqlParameter("@username", txtUsername.Text.Trim()),
                new MySqlParameter("@password", txtPassword.Text),
                new MySqlParameter("@role",     cmbRole.SelectedItem?.ToString() ?? "Staff"),
                new MySqlParameter("@isActive", chkIsActive.Checked ? 1 : 0)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("User added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                SetFormToAddMode();
            }
        }

        // ── UPDATE existing user ──────────────────────────────────────────
        private void UpdateUser()
        {
            int id = int.Parse(txtUserID.Text);

            // Check duplicate username — exclude self
            int count = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @u AND UserID <> @id",
                    new[] {
                        new MySqlParameter("@u",  txtUsername.Text.Trim()),
                        new MySqlParameter("@id", id)
                    }) ?? 0);

            if (count > 0)
            {
                MessageBox.Show("That username is already taken by another user.",
                    "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            string query = @"
                UPDATE Users SET
                    FullName = @fullName,
                    Username = @username,
                    Password = @password,
                    Role     = @role,
                    IsActive = @isActive
                WHERE UserID = @id";

            MySqlParameter[] p = {
                new MySqlParameter("@fullName", txtFullName.Text.Trim()),
                new MySqlParameter("@username", txtUsername.Text.Trim()),
                new MySqlParameter("@password", txtPassword.Text),
                new MySqlParameter("@role",     cmbRole.SelectedItem?.ToString() ?? "Staff"),
                new MySqlParameter("@isActive", chkIsActive.Checked ? 1 : 0),
                new MySqlParameter("@id",       id)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("User updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                SetFormToAddMode();
            }
        }

        // ── Status bar ────────────────────────────────────────────────────
        private void UpdateStatusBar(int count)
        {
            lblStatus.Text = $"● Ready — {count} user(s) loaded";
        }

        // ── Event handlers ────────────────────────────────────────────────

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SetFormToEditMode(dgvUsers.Rows[e.RowIndex]);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers(
            txtSearch.Text.Trim(),
            cmbFilter.SelectedItem?.ToString() ?? "");

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                if (_isEditMode)
                    UpdateUser();
                else
                    InsertUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving user: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text) ||
    txtUserID.Text == "0") return;

            int id = int.Parse(txtUserID.Text);

            // Safety: cannot delete yourself
            if (id == Session.UserID)
            {
                MessageBox.Show("You cannot delete your own account.",
                    "Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Safety: must keep at least one Admin
            int adminCount = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Role='Admin' AND IsActive=1")
                ?? 0);

            string thisRole = cmbRole.SelectedItem?.ToString() ?? "";
            if (thisRole == "Admin" && adminCount <= 1)
            {
                MessageBox.Show(
                    "Cannot delete the last active Admin account.\n" +
                    "Promote another user to Admin first.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check for fine payments recorded by this user
            int paymentCount = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM FinePayments WHERE CollectedBy = @id",
                    new[] { new MySqlParameter("@id", id) }) ?? 0);

            if (paymentCount > 0)
            {
                MessageBox.Show(
                    $"Cannot delete. This user has recorded {paymentCount} fine payment(s).\n" +
                    "Deactivate the account instead.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete user \"{txtFullName.Text.Trim()}\"?\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                int rows = DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Users WHERE UserID = @id",
                    new[] { new MySqlParameter("@id", id) });

                if (rows > 0)
                {
                    MessageBox.Show("User deleted.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    SetFormToAddMode();
                }
            }
        }
    }
}
