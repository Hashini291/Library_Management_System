namespace Library.Forms
{
    partial class ReportsForm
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
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            btnExportCSV = new Button();
            btnRun = new Button();
            cmbReportType = new ComboBox();
            dgvReport = new DataGridView();
            pnlSummary = new Panel();
            lblStatus = new Label();
            lblTotalFines = new Label();
            lblRowCount = new Label();
            lblRows = new Label();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.Navy;
            pnlToolbar.Controls.Add(dtpTo);
            pnlToolbar.Controls.Add(lblTo);
            pnlToolbar.Controls.Add(dtpFrom);
            pnlToolbar.Controls.Add(lblFrom);
            pnlToolbar.Controls.Add(btnExportCSV);
            pnlToolbar.Controls.Add(btnRun);
            pnlToolbar.Controls.Add(cmbReportType);
            pnlToolbar.Location = new Point(3, 3);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1136, 69);
            pnlToolbar.TabIndex = 5;
            // 
            // dtpTo
            // 
            dtpTo.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTo.Location = new Point(570, 26);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(180, 27);
            dtpTo.TabIndex = 39;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.White;
            lblTo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.ForeColor = Color.Black;
            lblTo.Location = new Point(513, 29);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(41, 23);
            lblTo.TabIndex = 38;
            lblTo.Text = "To *";
            // 
            // dtpFrom
            // 
            dtpFrom.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFrom.Location = new Point(300, 25);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(179, 27);
            dtpFrom.TabIndex = 37;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.White;
            lblFrom.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.ForeColor = Color.Black;
            lblFrom.Location = new Point(216, 28);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(65, 23);
            lblFrom.TabIndex = 36;
            lblFrom.Text = "From *";
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.FromArgb(192, 0, 192);
            btnExportCSV.Cursor = Cursors.Hand;
            btnExportCSV.FlatStyle = FlatStyle.Flat;
            btnExportCSV.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportCSV.ForeColor = Color.White;
            btnExportCSV.Location = new Point(991, 9);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(135, 42);
            btnExportCSV.TabIndex = 4;
            btnExportCSV.Text = "⬇ Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnRun
            // 
            btnRun.BackColor = Color.FromArgb(128, 128, 255);
            btnRun.Cursor = Cursors.Hand;
            btnRun.FlatStyle = FlatStyle.Flat;
            btnRun.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRun.ForeColor = Color.White;
            btnRun.Location = new Point(827, 10);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(145, 42);
            btnRun.TabIndex = 2;
            btnRun.Text = "▶ Run Report";
            btnRun.UseVisualStyleBackColor = false;
            btnRun.Click += btnRun_Click;
            // 
            // cmbReportType
            // 
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "All Loans", "Overdue Loans", "Returned Books", "Fine Collections", "Most Borrowed Books", "Active Members", "Low Stock Books" });
            cmbReportType.Location = new Point(9, 21);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(188, 31);
            cmbReportType.TabIndex = 1;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.LightSteelBlue;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(3, 78);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1136, 347);
            dgvReport.TabIndex = 6;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(192, 192, 255);
            pnlSummary.Controls.Add(lblStatus);
            pnlSummary.Controls.Add(lblTotalFines);
            pnlSummary.Controls.Add(lblRowCount);
            pnlSummary.Controls.Add(lblRows);
            pnlSummary.Location = new Point(3, 431);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(1136, 141);
            pnlSummary.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.Navy;
            lblStatus.Location = new Point(118, 96);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 28);
            lblStatus.TabIndex = 30;
            lblStatus.Text = ".....";
            // 
            // lblTotalFines
            // 
            lblTotalFines.AutoSize = true;
            lblTotalFines.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalFines.ForeColor = Color.Navy;
            lblTotalFines.Location = new Point(348, 32);
            lblTotalFines.Name = "lblTotalFines";
            lblTotalFines.Size = new Size(37, 28);
            lblTotalFines.TabIndex = 29;
            lblTotalFines.Text = ".....";
            // 
            // lblRowCount
            // 
            lblRowCount.AutoSize = true;
            lblRowCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRowCount.ForeColor = Color.Navy;
            lblRowCount.Location = new Point(118, 32);
            lblRowCount.Name = "lblRowCount";
            lblRowCount.Size = new Size(37, 28);
            lblRowCount.TabIndex = 28;
            lblRowCount.Text = ".....";
            // 
            // lblRows
            // 
            lblRows.AutoSize = true;
            lblRows.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRows.ForeColor = Color.Navy;
            lblRows.Location = new Point(3, 32);
            lblRows.Name = "lblRows";
            lblRows.Size = new Size(92, 28);
            lblRows.TabIndex = 27;
            lblRows.Text = "Records:";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1142, 613);
            Controls.Add(pnlSummary);
            Controls.Add(dgvReport);
            Controls.Add(pnlToolbar);
            Name = "ReportsForm";
            Text = "ReportsForm";
            WindowState = FormWindowState.Maximized;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private DateTimePicker dtpTo;
        private Label lblTo;
        private DateTimePicker dtpFrom;
        private Label lblFrom;
        private Button btnExportCSV;
        private Button btnRun;
        private ComboBox cmbReportType;
        private DataGridView dgvReport;
        private Panel pnlSummary;
        private Label lblRowCount;
        private Label lblRows;
        private Label lblStatus;
        private Label lblTotalFines;
    }
}