namespace Library.Forms
{
    partial class UserManagementForm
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
            btnAddNew = new Button();
            btnSearch = new Button();
            cmbFilter = new ComboBox();
            txtSearch = new TextBox();
            dgvUsers = new DataGridView();
            pnlDetail = new Panel();
            chkIsActive = new CheckBox();
            chkShowPassword = new CheckBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            cmbRole = new ComboBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            lblStatus = new Label();
            lblRole = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            lblFullName = new Label();
            txtUserID = new TextBox();
            lblFormTitle = new Label();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlDetail.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.Navy;
            pnlToolbar.Controls.Add(btnAddNew);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(cmbFilter);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Location = new Point(2, 2);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1144, 80);
            pnlToolbar.TabIndex = 1;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(0, 192, 0);
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(851, 15);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(269, 42);
            btnAddNew.TabIndex = 3;
            btnAddNew.Text = "+ Add New User";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 128, 255);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(673, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(142, 42);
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
            cmbFilter.Location = new Point(496, 26);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(135, 31);
            cmbFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(12, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search books...";
            txtSearch.Size = new Size(472, 30);
            txtSearch.TabIndex = 0;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(3, 88);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(500, 500);
            dgvUsers.TabIndex = 5;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(chkIsActive);
            pnlDetail.Controls.Add(chkShowPassword);
            pnlDetail.Controls.Add(btnClear);
            pnlDetail.Controls.Add(btnDelete);
            pnlDetail.Controls.Add(btnSave);
            pnlDetail.Controls.Add(cmbRole);
            pnlDetail.Controls.Add(txtPassword);
            pnlDetail.Controls.Add(txtUsername);
            pnlDetail.Controls.Add(txtFullName);
            pnlDetail.Controls.Add(lblStatus);
            pnlDetail.Controls.Add(lblRole);
            pnlDetail.Controls.Add(lblPassword);
            pnlDetail.Controls.Add(lblUsername);
            pnlDetail.Controls.Add(lblFullName);
            pnlDetail.Controls.Add(txtUserID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(508, 88);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 500);
            pnlDetail.TabIndex = 6;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkIsActive.Location = new Point(174, 300);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(111, 24);
            chkIsActive.TabIndex = 20;
            chkIsActive.Text = "Active User";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkShowPassword.Location = new Point(174, 229);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(140, 24);
            chkShowPassword.TabIndex = 19;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(0, 192, 192);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(485, 290);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(129, 46);
            btnClear.TabIndex = 18;
            btnClear.Text = "✖ Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Enabled = false;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(485, 363);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(129, 52);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "🗑 Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 192, 0);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(485, 215);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(129, 48);
            btnSave.TabIndex = 16;
            btnSave.Text = "💾 Save Book";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "" });
            cmbRole.Location = new Point(174, 266);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(243, 28);
            cmbRole.TabIndex = 14;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(174, 197);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(243, 27);
            txtPassword.TabIndex = 11;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(174, 152);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(243, 27);
            txtUsername.TabIndex = 10;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(174, 100);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(243, 27);
            txtFullName.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(22, 382);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(213, 23);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Ready — 2 user(s) loaded";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(22, 271);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(58, 23);
            lblRole.TabIndex = 5;
            lblRole.Text = "Role *";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(22, 197);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(98, 23);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password *";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(22, 152);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(110, 23);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "User Name *";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(22, 100);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(104, 23);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name *";
            // 
            // txtUserID
            // 
            txtUserID.Location = new Point(22, 57);
            txtUserID.Name = "txtUserID";
            txtUserID.ReadOnly = true;
            txtUserID.Size = new Size(402, 27);
            txtUserID.TabIndex = 1;
            txtUserID.Visible = false;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.Navy;
            lblFormTitle.Location = new Point(6, 10);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(153, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Add New User ";
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlDetail);
            Controls.Add(dgvUsers);
            Controls.Add(pnlToolbar);
            Name = "UserManagementForm";
            Text = "UserManagementForm";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private Button btnAddNew;
        private Button btnSearch;
        private ComboBox cmbFilter;
        private TextBox txtSearch;
        private DataGridView dgvUsers;
        private Panel pnlDetail;
        private Button btnClear;
        private Button btnDelete;
        private Button btnSave;
        private ComboBox cmbRole;
        private TextBox txtShelf;
        private TextBox txtPublisher;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private Label lblStatus;
        private Label lblQuantity;
        private Label lblPublisher;
        private Label lblRole;
        private Label lblPassword;
        private Label lblUsername;
        private Label lblFullName;
        private Label lblFormTitle;
        private TextBox txtUserID;
        private CheckBox chkIsActive;
        private CheckBox chkShowPassword;
    }
}