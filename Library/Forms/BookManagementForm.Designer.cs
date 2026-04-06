namespace Library.Forms
{
    partial class BookManagementForm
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
            cmbCategory = new ComboBox();
            txtSearch = new TextBox();
            dgvBooks = new DataGridView();
            pnlDetail = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            numQuantity = new NumericUpDown();
            cmbBookCategory = new ComboBox();
            txtShelf = new TextBox();
            txtPublisher = new TextBox();
            txtISBN = new TextBox();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            lblShelf = new Label();
            lblQuantity = new Label();
            lblPublisher = new Label();
            lblCategory = new Label();
            lblISBN = new Label();
            lblAuthor = new Label();
            lblTitle = new Label();
            txtBookID = new TextBox();
            lblFormTitle = new Label();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.Navy;
            pnlToolbar.Controls.Add(btnAddNew);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(cmbCategory);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1144, 80);
            pnlToolbar.TabIndex = 0;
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
            btnAddNew.Text = "+ Add New Book";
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
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(496, 26);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(135, 31);
            cmbCategory.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(12, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search books...";
            txtSearch.Size = new Size(472, 30);
            txtSearch.TabIndex = 0;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(0, 86);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(484, 500);
            dgvBooks.TabIndex = 1;
            dgvBooks.CellClick += dgvBooks_CellClick;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(192, 192, 255);
            pnlDetail.Controls.Add(btnClear);
            pnlDetail.Controls.Add(btnDelete);
            pnlDetail.Controls.Add(btnSave);
            pnlDetail.Controls.Add(numQuantity);
            pnlDetail.Controls.Add(cmbBookCategory);
            pnlDetail.Controls.Add(txtShelf);
            pnlDetail.Controls.Add(txtPublisher);
            pnlDetail.Controls.Add(txtISBN);
            pnlDetail.Controls.Add(txtAuthor);
            pnlDetail.Controls.Add(txtTitle);
            pnlDetail.Controls.Add(lblShelf);
            pnlDetail.Controls.Add(lblQuantity);
            pnlDetail.Controls.Add(lblPublisher);
            pnlDetail.Controls.Add(lblCategory);
            pnlDetail.Controls.Add(lblISBN);
            pnlDetail.Controls.Add(lblAuthor);
            pnlDetail.Controls.Add(lblTitle);
            pnlDetail.Controls.Add(txtBookID);
            pnlDetail.Controls.Add(lblFormTitle);
            pnlDetail.Location = new Point(490, 86);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(630, 500);
            pnlDetail.TabIndex = 2;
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
            btnClear.Size = new Size(129, 42);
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
            btnDelete.Size = new Size(129, 42);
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
            btnSave.Size = new Size(129, 44);
            btnSave.TabIndex = 16;
            btnSave.Text = "💾 Save Book";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // numQuantity
            // 
            numQuantity.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numQuantity.Location = new Point(174, 333);
            numQuantity.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(243, 30);
            numQuantity.TabIndex = 15;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbBookCategory
            // 
            cmbBookCategory.FormattingEnabled = true;
            cmbBookCategory.Items.AddRange(new object[] { "All Categories", "", "Fiction", "", "Non-Fiction", "", "Technology", "", "Science", "", "History", "", "Biography", "", "Children", "", "Reference" });
            cmbBookCategory.Location = new Point(174, 244);
            cmbBookCategory.Name = "cmbBookCategory";
            cmbBookCategory.Size = new Size(243, 28);
            cmbBookCategory.TabIndex = 14;
            // 
            // txtShelf
            // 
            txtShelf.Location = new Point(174, 378);
            txtShelf.Name = "txtShelf";
            txtShelf.Size = new Size(243, 27);
            txtShelf.TabIndex = 13;
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(174, 290);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(243, 27);
            txtPublisher.TabIndex = 12;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(174, 197);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(243, 27);
            txtISBN.TabIndex = 11;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(174, 152);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(243, 27);
            txtAuthor.TabIndex = 10;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(174, 100);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(243, 27);
            txtTitle.TabIndex = 9;
            // 
            // lblShelf
            // 
            lblShelf.AutoSize = true;
            lblShelf.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShelf.Location = new Point(22, 382);
            lblShelf.Name = "lblShelf";
            lblShelf.Size = new Size(137, 23);
            lblShelf.TabIndex = 8;
            lblShelf.Text = "Shelf Location *";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.Location = new Point(22, 340);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(93, 23);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Quantity *";
            // 
            // lblPublisher
            // 
            lblPublisher.AutoSize = true;
            lblPublisher.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPublisher.Location = new Point(22, 290);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Size = new Size(84, 23);
            lblPublisher.TabIndex = 6;
            lblPublisher.Text = "Publisher";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(22, 244);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 23);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Category";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblISBN.Location = new Point(22, 197);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(49, 23);
            lblISBN.TabIndex = 4;
            lblISBN.Text = "ISBN";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAuthor.Location = new Point(22, 152);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(79, 23);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Author *";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(22, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(59, 23);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Title *";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(22, 57);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(402, 27);
            txtBookID.TabIndex = 1;
            txtBookID.Visible = false;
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
            lblFormTitle.Text = "Add New Book";
            // 
            // BookManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlDetail);
            Controls.Add(dgvBooks);
            Controls.Add(pnlToolbar);
            Name = "BookManagementForm";
            Text = "Book Management";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private ComboBox cmbCategory;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAddNew;
        private DataGridView dgvBooks;
        private Panel pnlDetail;
        private TextBox txtBookID;
        private Label lblFormTitle;
        private Label lblShelf;
        private Label lblQuantity;
        private Label lblPublisher;
        private Label lblCategory;
        private Label lblISBN;
        private Label lblAuthor;
        private Label lblTitle;
        private ComboBox cmbBookCategory;
        private TextBox txtShelf;
        private TextBox txtPublisher;
        private TextBox txtISBN;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private NumericUpDown numQuantity;
        private Button btnClear;
        private Button btnDelete;
        private Button btnSave;
    }
}