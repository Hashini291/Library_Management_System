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
    public partial class MemberManagementForm : Form
    {

        private bool _isEditMode = false;

        public MemberManagementForm()
        {
            InitializeComponent();
            SetupForm();
        }

        // ── Setup ────────────────────────────────────────────────────────
        private void SetupForm()
        {
            SetupDataGrid();
            LoadMemberTypeFilter();
            LoadMembers();
            SetFormToAddMode();

            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    btnSearch.PerformClick();
            };
        }

        // ── Load members into DataGridView ───────────────────────────────
        private void LoadMembers(string search = "", string memberType = "")
        {
            try
            {
                string query = @"
                    SELECT
                        MemberID                        AS 'ID',
                        CONCAT(FirstName,' ',LastName)  AS 'Full Name',
                        NIC                             AS 'NIC',
                        Phone                           AS 'Phone',
                        Email                           AS 'Email',
                        MemberType                      AS 'Type',
                        JoinDate                        AS 'Join Date',
                        ExpiryDate                      AS 'Expiry',
                        CASE WHEN IsActive=1
                             THEN 'Active' ELSE 'Inactive' END AS 'Status'
                    FROM Members
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                    query += @" AND (FirstName  LIKE @search
                                 OR  LastName   LIKE @search
                                 OR  NIC        LIKE @search
                                 OR  Email      LIKE @search
                                 OR  Phone      LIKE @search)";

                if (!string.IsNullOrEmpty(memberType) &&
                    memberType != "All Types")
                    query += " AND MemberType = @type";

                query += " ORDER BY FirstName, LastName";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search", "%" + search + "%"),
                    new MySqlParameter("@type",   memberType)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvMembers.DataSource = dt;
                StyleDataGrid();
                UpdateStatusBar(dt.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGrid styling ─────────────────────────────────────────────
        private void SetupDataGrid()
        {
            dgvMembers.EnableHeadersVisualStyles = false;
            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvMembers.ColumnHeadersHeight = 35;
            dgvMembers.RowTemplate.Height = 28;
            dgvMembers.DefaultCellStyle.Font =
                new Font("Arial", 9f);
            dgvMembers.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        private void StyleDataGrid()
        {
            foreach (DataGridViewRow row in dgvMembers.Rows)
            {
                if (row.Cells["Status"]?.Value?.ToString() == "Inactive")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        // ── Load member type dropdowns ───────────────────────────────────
        private void LoadMemberTypeFilter()
        {
            string[] types = { "All Types", "Regular", "Student", "Staff", "Premium" };

            cmbFilter.Items.Clear();
            foreach (string t in types)
                cmbFilter.Items.Add(t);
            cmbFilter.SelectedIndex = 0;

            cmbMemberType.Items.Clear();
            for (int i = 1; i < types.Length; i++)
                cmbMemberType.Items.Add(types[i]);
            cmbMemberType.SelectedIndex = 0;
        }

        // ── Set form to ADD mode ─────────────────────────────────────────
        private void SetFormToAddMode()
        {
            _isEditMode = false;
            lblFormTitle.Text = "Add New Member";
            btnSave.Text = "💾 Save Member";
            btnDelete.Enabled = false;

            txtMemberID.Text = "0";
            txtFirstName.Clear();
            txtLastName.Clear();
            txtNIC.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            cmbMemberType.SelectedIndex = 0;
            dtpJoinDate.Value = DateTime.Today;
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
            chkIsActive.Checked = true;

            dgvMembers.ClearSelection();
            txtFirstName.Focus();
        }

        // ── Set form to EDIT mode ────────────────────────────────────────
        private void SetFormToEditMode(DataGridViewRow row)
        {
            _isEditMode = true;
            lblFormTitle.Text = "Edit Member";
            btnSave.Text = "💾 Update Member";
            btnDelete.Enabled = true;

            txtMemberID.Text = row.Cells["ID"].Value?.ToString() ?? "0";

            string fullName = row.Cells["Full Name"].Value?.ToString() ?? "";
            int spaceIdx = fullName.IndexOf(' ');
            if (spaceIdx > 0)
            {
                txtFirstName.Text = fullName.Substring(0, spaceIdx).Trim();
                txtLastName.Text = fullName.Substring(spaceIdx + 1).Trim();
            }
            else
            {
                txtFirstName.Text = fullName;
                txtLastName.Text = "";
            }

            txtNIC.Text = row.Cells["NIC"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

            LoadFullMemberRecord(int.Parse(txtMemberID.Text));

            string type = row.Cells["Type"].Value?.ToString() ?? "";
            int idx = cmbMemberType.FindStringExact(type);
            cmbMemberType.SelectedIndex = idx >= 0 ? idx : 0;

            chkIsActive.Checked =
                row.Cells["Status"].Value?.ToString() == "Active";

            if (DateTime.TryParse(
                    row.Cells["Join Date"].Value?.ToString(), out DateTime join))
                dtpJoinDate.Value = join;

            if (DateTime.TryParse(
                    row.Cells["Expiry"].Value?.ToString(), out DateTime exp))
                dtpExpiryDate.Value = exp;

            lblStatus.Text = $"● Editing: {fullName}";
        }

        // ── Load Address from DB (not shown in grid) ─────────────────────
        private void LoadFullMemberRecord(int memberID)
        {
            try
            {
                object? addr = DatabaseHelper.ExecuteScalar(
                    "SELECT Address FROM Members WHERE MemberID=@id",
                    new[] { new MySqlParameter("@id", memberID) });
                txtAddress.Text = addr?.ToString() ?? "";
            }
            catch { /* Non-critical */ }
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SetFormToEditMode(dgvMembers.Rows[e.RowIndex]);

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMembers(
            txtSearch.Text.Trim(),
            cmbFilter.SelectedItem?.ToString() ?? "");

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                if (_isEditMode)
                    UpdateMember();
                else
                    InsertMember();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving member: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Validation ───────────────────────────────────────────────────
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First Name is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last Name is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNIC.Text))
            {
                MessageBox.Show("NIC is required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNIC.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) &&
                !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        // ── INSERT new member ────────────────────────────────────────────
        private void InsertMember()
        {
            int nicCount = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Members WHERE NIC=@nic",
                    new[] { new MySqlParameter("@nic", txtNIC.Text.Trim()) }) ?? 0);

            if (nicCount > 0)
            {
                MessageBox.Show("A member with this NIC already exists.",
                    "Duplicate NIC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNIC.Focus();
                return;
            }

            string query = @"
                INSERT INTO Members
                    (FirstName, LastName, Email, Phone, Address,
                     NIC, MemberType, JoinDate, ExpiryDate, IsActive)
                VALUES
                    (@firstName, @lastName, @email, @phone, @address,
                     @nic, @memberType, @joinDate, @expiryDate, @isActive)";

            MySqlParameter[] p = {
                new MySqlParameter("@firstName",  txtFirstName.Text.Trim()),
                new MySqlParameter("@lastName",   txtLastName.Text.Trim()),
                new MySqlParameter("@email",      txtEmail.Text.Trim()),
                new MySqlParameter("@phone",      txtPhone.Text.Trim()),
                new MySqlParameter("@address",    txtAddress.Text.Trim()),
                new MySqlParameter("@nic",        txtNIC.Text.Trim()),
                new MySqlParameter("@memberType", cmbMemberType.SelectedItem?.ToString() ?? "Regular"),
                new MySqlParameter("@joinDate",   dtpJoinDate.Value.Date),
                new MySqlParameter("@expiryDate", dtpExpiryDate.Value.Date),
                new MySqlParameter("@isActive",   chkIsActive.Checked ? 1 : 0)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("Member added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
                SetFormToAddMode();
            }
        }

        // ── UPDATE existing member ───────────────────────────────────────
        private void UpdateMember()
        {
            int id = int.Parse(txtMemberID.Text);

            int nicCount = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Members WHERE NIC=@nic AND MemberID<>@id",
                    new[] {
                        new MySqlParameter("@nic", txtNIC.Text.Trim()),
                        new MySqlParameter("@id",  id)
                    }) ?? 0);

            if (nicCount > 0)
            {
                MessageBox.Show("Another member already uses this NIC.",
                    "Duplicate NIC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNIC.Focus();
                return;
            }

            string query = @"
                UPDATE Members SET
                    FirstName  = @firstName,
                    LastName   = @lastName,
                    Email      = @email,
                    Phone      = @phone,
                    Address    = @address,
                    NIC        = @nic,
                    MemberType = @memberType,
                    JoinDate   = @joinDate,
                    ExpiryDate = @expiryDate,
                    IsActive   = @isActive
                WHERE MemberID = @id";

            MySqlParameter[] p = {
                new MySqlParameter("@firstName",  txtFirstName.Text.Trim()),
                new MySqlParameter("@lastName",   txtLastName.Text.Trim()),
                new MySqlParameter("@email",      txtEmail.Text.Trim()),
                new MySqlParameter("@phone",      txtPhone.Text.Trim()),
                new MySqlParameter("@address",    txtAddress.Text.Trim()),
                new MySqlParameter("@nic",        txtNIC.Text.Trim()),
                new MySqlParameter("@memberType", cmbMemberType.SelectedItem?.ToString() ?? "Regular"),
                new MySqlParameter("@joinDate",   dtpJoinDate.Value.Date),
                new MySqlParameter("@expiryDate", dtpExpiryDate.Value.Date),
                new MySqlParameter("@isActive",   chkIsActive.Checked ? 1 : 0),
                new MySqlParameter("@id",         id)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("Member updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
                SetFormToAddMode();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMemberID.Text) ||
     txtMemberID.Text == "0") return;

            int id = int.Parse(txtMemberID.Text);

            int activeLoans = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Loans " +
                    "WHERE MemberID=@id AND Status='Borrowed'",
                    new[] { new MySqlParameter("@id", id) }) ?? 0);

            if (activeLoans > 0)
            {
                MessageBox.Show(
                    $"Cannot delete. This member has {activeLoans} active loan(s).",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string fullName =
                $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}";

            DialogResult confirm = MessageBox.Show(
                $"Delete member: \"{fullName}\"?\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                int rows = DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Members WHERE MemberID=@id",
                    new[] { new MySqlParameter("@id", id) });

                if (rows > 0)
                {
                    MessageBox.Show("Member deleted.",
                        "Deleted", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadMembers();
                    SetFormToAddMode();
                }
            }
        }

        // ── Status bar helper ────────────────────────────────────────────
        private void UpdateStatusBar(int count)
        {
            lblStatus.Text = $"● Ready — {count} member(s) loaded";
        }

    }
}
