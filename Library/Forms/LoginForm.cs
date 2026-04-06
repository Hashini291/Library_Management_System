using Library.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library.Forms
{
    public partial class LoginForm : Form
    {
        private int _failedAttempts = 0;
        private const int MaxAttempts = 3;

        public LoginForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            lblError.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";

            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    btnLogin.PerformClick();
            };

            txtUsername.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    txtPassword.Focus();
            };
        }


        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {


            lblError.Text = "";

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Please enter your username.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            if (!DatabaseHelper.TestConnection())
            {
                ShowError("Cannot connect to database. Check MySQL is running.");
                return;
            }

            try
            {
                string query = @"SELECT UserID, FullName, Role 
                                 FROM Users 
                                 WHERE Username = @username 
                                   AND Password = @password 
                                   AND IsActive = 1";

                MySqlParameter[] parameters =
                {
                    new MySqlParameter("@username", username),
                    new MySqlParameter("@password", password)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                if (result.Rows.Count == 1)
                {
                    DataRow user = result.Rows[0];

                    Session.UserID = Convert.ToInt32(user["UserID"]);
                    Session.FullName = user["FullName"]?.ToString() ?? "";
                    Session.Role = user["Role"]?.ToString() ?? "";

                    DashboardForm dashboard = new DashboardForm();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    _failedAttempts++;

                    if (_failedAttempts >= MaxAttempts)
                    {
                        ShowError("Too many failed attempts. Contact admin.");
                        btnLogin.Enabled = false;
                        return;
                    }

                    ShowError($"Invalid username or password. " +
                              $"({MaxAttempts - _failedAttempts} attempts remaining)");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.ForeColor = System.Drawing.Color.FromArgb(255, 107, 107);
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();


        }
    }
}