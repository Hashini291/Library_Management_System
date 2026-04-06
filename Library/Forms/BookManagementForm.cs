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
    public partial class BookManagementForm : Form
    {

        private bool _isEditMode = false;

        public BookManagementForm()
        {
            InitializeComponent();
            SetupForm();
        }


        // ── Setup ────────────────────────────────────────────────────────
        private void SetupForm()
        {
            LoadBooks();
            SetupDataGrid();
            LoadCategoryFilter();
            SetFormToAddMode();
        }

        // ── Load all books into DataGridView ─────────────────────────────
        private void LoadBooks(string search = "", string category = "")
        {
            try
            {
                string query = @"
                    SELECT 
                        BookID      AS 'ID',
                        Title       AS 'Title',
                        Author      AS 'Author',
                        Category    AS 'Category',
                        ISBN        AS 'ISBN',
                        Quantity    AS 'Qty',
                        Available   AS 'Available',
                        ShelfLocation AS 'Shelf'
                    FROM Books
                    WHERE 1=1";

                // Dynamic search filter
                if (!string.IsNullOrEmpty(search))
                    query += " AND (Title LIKE @search " +
                             "OR Author LIKE @search " +
                             "OR ISBN LIKE @search)";

                if (!string.IsNullOrEmpty(category) &&
                    category != "All Categories")
                    query += " AND Category = @category";

                query += " ORDER BY Title";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@search",   "%" + search + "%"),
                    new MySqlParameter("@category", category)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvBooks.DataSource = dt;
                StyleDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGrid styling ─────────────────────────────────────────────
        private void SetupDataGrid()
        {
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9f, FontStyle.Bold);
            dgvBooks.ColumnHeadersHeight = 35;
            dgvBooks.RowTemplate.Height = 28;
            dgvBooks.DefaultCellStyle.Font = new Font("Arial", 9f);
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 248);
        }

        private void StyleDataGrid()
        {
            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                if (row.Cells["Available"]?.Value != null)
                {
                    int available = Convert.ToInt32(row.Cells["Available"].Value);
                    if (available == 0)
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    else if (available <= 1)
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                }
            }
        }

        // ── Load categories into both combo boxes ────────────────────────
        private void LoadCategoryFilter()
        {
            string[] categories = {
                "All Categories", "Fiction", "Non-Fiction",
                "Technology", "Science", "History",
                "Biography", "Children", "Reference"
            };

            cmbCategory.Items.Clear();
            foreach (string c in categories)
                cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;

            cmbBookCategory.Items.Clear();
            // Remove "All Categories" from book form combo
            for (int i = 1; i < categories.Length; i++)
                cmbBookCategory.Items.Add(categories[i]);
            cmbBookCategory.SelectedIndex = 0;
        }

        // ── Set form to ADD mode ─────────────────────────────────────────
        private void SetFormToAddMode()
        {
            _isEditMode = false;
            lblFormTitle.Text = "Add New Book";
            txtBookID.Text = "0";
            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtPublisher.Clear();
            txtShelf.Clear();
            numQuantity.Value = 1;
            cmbBookCategory.SelectedIndex = 0;
            btnDelete.Enabled = false;
            btnSave.Text = "💾 Save Book";
            dgvBooks.ClearSelection();
        }

        // ── Set form to EDIT mode with selected book data ────────────────
        private void SetFormToEditMode(DataGridViewRow row)
        {
            _isEditMode = true;
            lblFormTitle.Text = "Edit Book";
            btnSave.Text = "💾 Update Book";
            btnDelete.Enabled = true;

            txtBookID.Text = row.Cells["ID"].Value?.ToString() ?? "0";
            txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
            txtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";
            txtISBN.Text = row.Cells["ISBN"].Value?.ToString() ?? "";
            txtShelf.Text = row.Cells["Shelf"].Value?.ToString() ?? "";
            numQuantity.Value = Convert.ToDecimal(
                row.Cells["Qty"].Value ?? 1);

            // Match category in combo
            string cat = row.Cells["Category"].Value?.ToString() ?? "";
            int idx = cmbBookCategory.FindStringExact(cat);
            cmbBookCategory.SelectedIndex = idx >= 0 ? idx : 0;

 //           string pub = row.Cells["Publisher"]?.Value?.ToString() ?? "";
 //           txtPublisher.Text = pub;
        }




        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SetFormToEditMode(dgvBooks.Rows[e.RowIndex]);
        }


        // ── Search button 
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text.Trim(),
          cmbCategory.SelectedItem?.ToString() ?? "");
        }


        // ── Search on Enter key 
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch.PerformClick();
        }


        // ── Add New Book button 
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
            txtTitle.Focus();
        }


        // ── Clear button 
        private void btnClear_Click(object sender, EventArgs e)
        {
            SetFormToAddMode();
        }


        // ── Save button — handles both ADD and UPDATE 
        private void btnSave_Click(object sender, EventArgs e)
        {
            // ── Validation ──
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Author is required.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }

            try
            {
                if (_isEditMode)
                    UpdateBook();
                else
                    InsertBook();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving book: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        // ── INSERT new book ──────────────────────────────────────────────
        private void InsertBook()
        {
            string query = @"
                INSERT INTO Books 
                    (Title, Author, Category, Publisher, 
                     ISBN, Quantity, Available, ShelfLocation, AddedDate)
                VALUES 
                    (@title, @author, @category, @publisher,
                     @isbn, @qty, @qty, @shelf, CURDATE())";

            MySqlParameter[] p = {
                new MySqlParameter("@title",     txtTitle.Text.Trim()),
                new MySqlParameter("@author",    txtAuthor.Text.Trim()),
                new MySqlParameter("@category",  cmbBookCategory.SelectedItem?.ToString() ?? ""),
                new MySqlParameter("@publisher", txtPublisher.Text.Trim()),
                new MySqlParameter("@isbn",      txtISBN.Text.Trim()),
                new MySqlParameter("@qty",       (int)numQuantity.Value),
                new MySqlParameter("@shelf",     txtShelf.Text.Trim())
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("Book added successfully!",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadBooks();
                SetFormToAddMode();
            }
        }

        // ── UPDATE existing book ─────────────────────────────────────────
        private void UpdateBook()
        {
            string query = @"
                UPDATE Books SET
                    Title         = @title,
                    Author        = @author,
                    Category      = @category,
                    Publisher     = @publisher,
                    ISBN          = @isbn,
                    Quantity      = @qty,
                    ShelfLocation = @shelf
                WHERE BookID = @id";

            MySqlParameter[] p = {
                new MySqlParameter("@title",     txtTitle.Text.Trim()),
                new MySqlParameter("@author",    txtAuthor.Text.Trim()),
                new MySqlParameter("@category",  cmbBookCategory.SelectedItem?.ToString() ?? ""),
                new MySqlParameter("@publisher", txtPublisher.Text.Trim()),
                new MySqlParameter("@isbn",      txtISBN.Text.Trim()),
                new MySqlParameter("@qty",       (int)numQuantity.Value),
                new MySqlParameter("@shelf",     txtShelf.Text.Trim()),
                new MySqlParameter("@id",        int.Parse(txtBookID.Text))
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, p);

            if (rows > 0)
            {
                MessageBox.Show("Book updated successfully!",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadBooks();
                SetFormToAddMode();
            }
        }


        // ── DELETE book 
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBookID.Text) ||
                txtBookID.Text == "0") return;

            // Check if book has active loans
            int activeLoans = Convert.ToInt32(
                DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Loans " +
                    "WHERE BookID = @id AND Status = 'Borrowed'",
                    new[] { new MySqlParameter("@id",
                        int.Parse(txtBookID.Text)) }) ?? 0);

            if (activeLoans > 0)
            {
                MessageBox.Show(
                    $"Cannot delete. This book has {activeLoans} " +
                    "active loan(s).",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete book: \"{txtTitle.Text}\"?\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string query = "DELETE FROM Books WHERE BookID = @id";
                MySqlParameter[] p = {
                    new MySqlParameter("@id",
                        int.Parse(txtBookID.Text))
                };

                int rows = DatabaseHelper.ExecuteNonQuery(query, p);

                if (rows > 0)
                {
                    MessageBox.Show("Book deleted.",
                        "Deleted", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadBooks();
                    SetFormToAddMode();
                }
            }
        }
    }
}
