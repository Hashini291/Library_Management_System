namespace Library.Forms
{
    partial class MemberManagementForm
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
            dgvMembers = new DataGridView();
            pnlDetail = new Panel();
            lblStatus = new Label();
            chkIsActive = new CheckBox();
            dtpExpiryDate = new DateTimePicker();
            dtpJoinDate = new DateTimePicker();
            lblExpiryDate = new Label();
            lblJoinDate = new Label();
            txtAddress = new TextBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            cmbMemberType = new ComboBox();
            txtPhone = new TextBox();
            txtNIC = new TextBox();
            txtEmail = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            lblMemberType = new Label();
            lblAddress = new Label();
            lblNIC = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            txtMemberID = new TextBox();
            lblFormTitle = new Label();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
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
            pnlToolbar.Location = new Point(3, 3);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1139, 70);
            pnlToolbar.TabIndex = 1;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(0, 192, 0);
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(811, 15);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(316, 42);
            btnAddNew.TabIndex = 3;
            btnAddNew.Text = "+ Add New Member";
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
            btnSearch.Location = new Point(656, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(128, 43);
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
            cmbFilter.Items.AddRange(new object[] { "All Types", "Regular", "Student", "Staff", "Premium" });
            cmbFilter.Location = new Point(433, 24);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(135, 31);
            cmbFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(9, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search member...";
            txtSearch.Size = new Size(398, 30);
            txtSearch.TabIndex = 0;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(3, 79);
            dgvMembers.MultiSelect = false;
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.RowHeadersWidth = 51;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(495, 500);
            dgvMembers.TabIndex = 2;
            dgvMembers.CellClick += dgvMembers_CellClick;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(lblStatus);
            pnlDetail.Controls.Add(chkIsActive);
            pnlDetail.Controls.Add(dtpExpiryDate);
            pnlDetail.Controls.Add(dtpJoinDate);
            pnlDetail.Controls.Add(lblExpiryDate);
            pnlDetail.Controls.Add(lblJoinDate);
            pnlDetail.Controls.Add(txtAddress);
            pnlDetail.Controls.Add(btnClear);
            pnlDetail.Controls.Add(btnDelete);
            pnlDetail.Controls.Add(btnSave);
            pnlDetail.Controls.Add(cmbMemberType);
            pnlDetail.Controls.Add(txtPhone);
            pnlDetail.Controls.Add(txtNIC);
            pnlDetail.Controls.Add(txtEmail);
            pnlDetail.Controls.Add(txtLastName);
            pnlDetail.Controls.Add(txtFirstName);
            pnlDetail.Controls.Add(lblMemberType);
            pnlDetail.Controls.Add(lblAddress);
            pnlDetail.Controls.Add(lblNIC);
            pnlDetail.Controls.Add(lblPhone);
            pnlDetail.Controls.Add(lblEmail);
            pnlDetail.Controls.Add(lblLastName);
            pnlDetail.Controls.Add(lblFirstName);
            pnlDetail.Controls.Add(txtMemberID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(504, 79);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 500);
            pnlDetail.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(17, 432);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(30, 23);
            lblStatus.TabIndex = 25;
            lblStatus.Text = "....";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(172, 393);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(132, 24);
            chkIsActive.TabIndex = 24;
            chkIsActive.Text = "Active Member";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // dtpExpiryDate
            // 
            dtpExpiryDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpExpiryDate.Location = new Point(172, 360);
            dtpExpiryDate.Name = "dtpExpiryDate";
            dtpExpiryDate.Size = new Size(249, 27);
            dtpExpiryDate.TabIndex = 23;
            // 
            // dtpJoinDate
            // 
            dtpJoinDate.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpJoinDate.Location = new Point(172, 327);
            dtpJoinDate.Name = "dtpJoinDate";
            dtpJoinDate.Size = new Size(249, 27);
            dtpJoinDate.TabIndex = 22;
            // 
            // lblExpiryDate
            // 
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpiryDate.Location = new Point(17, 364);
            lblExpiryDate.Name = "lblExpiryDate";
            lblExpiryDate.Size = new Size(117, 23);
            lblExpiryDate.TabIndex = 21;
            lblExpiryDate.Text = "Expiry Date *";
            // 
            // lblJoinDate
            // 
            lblJoinDate.AutoSize = true;
            lblJoinDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJoinDate.Location = new Point(15, 327);
            lblJoinDate.Name = "lblJoinDate";
            lblJoinDate.Size = new Size(99, 23);
            lblJoinDate.TabIndex = 20;
            lblJoinDate.Text = "Join Date *";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(172, 249);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(249, 27);
            txtAddress.TabIndex = 19;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(0, 192, 192);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(459, 282);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 47);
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
            btnDelete.Location = new Point(459, 342);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 45);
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
            btnSave.Location = new Point(459, 214);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 47);
            btnSave.TabIndex = 16;
            btnSave.Text = "💾 Save Member";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // cmbMemberType
            // 
            cmbMemberType.FormattingEnabled = true;
            cmbMemberType.Items.AddRange(new object[] { "Regular", "Student", "Staff", "Premium" });
            cmbMemberType.Location = new Point(172, 282);
            cmbMemberType.Name = "cmbMemberType";
            cmbMemberType.Size = new Size(249, 28);
            cmbMemberType.TabIndex = 14;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(172, 180);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "07XXXXXXXX";
            txtPhone.Size = new Size(249, 27);
            txtPhone.TabIndex = 13;
            // 
            // txtNIC
            // 
            txtNIC.Location = new Point(172, 213);
            txtNIC.Name = "txtNIC";
            txtNIC.PlaceholderText = "e.g. 991234567";
            txtNIC.Size = new Size(249, 27);
            txtNIC.TabIndex = 12;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(172, 147);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@gmail.com";
            txtEmail.Size = new Size(249, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(172, 113);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(249, 27);
            txtLastName.TabIndex = 10;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(172, 80);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(249, 27);
            txtFirstName.TabIndex = 9;
            // 
            // lblMemberType
            // 
            lblMemberType.AutoSize = true;
            lblMemberType.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMemberType.Location = new Point(15, 283);
            lblMemberType.Name = "lblMemberType";
            lblMemberType.Size = new Size(134, 23);
            lblMemberType.TabIndex = 8;
            lblMemberType.Text = "Member Type *";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(15, 250);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(87, 23);
            lblAddress.TabIndex = 7;
            lblAddress.Text = "Address *";
            // 
            // lblNIC
            // 
            lblNIC.AutoSize = true;
            lblNIC.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNIC.Location = new Point(15, 214);
            lblNIC.Name = "lblNIC";
            lblNIC.Size = new Size(52, 23);
            lblNIC.TabIndex = 6;
            lblNIC.Text = "NIC *";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(17, 181);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(59, 23);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(17, 148);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(15, 114);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(107, 23);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last Name *";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(17, 81);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(110, 23);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name *";
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(17, 31);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.Size = new Size(404, 27);
            txtMemberID.TabIndex = 1;
            txtMemberID.Visible = false;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.Navy;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(184, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Add New Member";
            // 
            // MemberManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlDetail);
            Controls.Add(dgvMembers);
            Controls.Add(pnlToolbar);
            Name = "MemberManagementForm";
            Text = "Member Management";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private DataGridView dgvMembers;
        private Panel pnlDetail;
        private Button btnClear;
        private Button btnDelete;
        private Button btnSave;
        private TextBox txtPhone;
        private TextBox txtNIC;
        private TextBox txtEmail;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label lblMemberType;
        private Label lblAddress;
        private Label lblNIC;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblLastName;
        private Label lblFirstName;
        private TextBox txtMemberID;
        private Label lblFormTitle;
        private TextBox txtAddress;
        private Button btnAddNew;
        private Button btnSearch;
        private ComboBox cmbFilter;
        private TextBox txtSearch;
        private ComboBox cmbMemberType;
        private DateTimePicker dtpExpiryDate;
        private DateTimePicker dtpJoinDate;
        private Label lblExpiryDate;
        private Label lblJoinDate;
        private Label lblStatus;
        private CheckBox chkIsActive;
    }
}