using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class MyComplaints : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private DataGridView dgvComplaints;
        private ComboBox cmbStatus;

        private string currentStudentId;
        private DataTable complaintsTable;

        public MyComplaints() : this("")
        {
        }

        public MyComplaints(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildForm();
            LoadComplaints();
        }

        private void BuildForm()
        {
            this.Text = "My Complaints";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(800, 520);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Main panel (added first so Top header docks cleanly above it)
            Panel main = new Panel();
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(25, 20, 25, 20);
            main.BackColor = light;
            this.Controls.Add(main);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "My Complaints";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "View and track all your submitted complaints.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Filter label
            Label lblFilter = new Label();
            lblFilter.Text = "Filter by Status:";
            lblFilter.Location = new Point(25, 22);
            lblFilter.AutoSize = true;
            lblFilter.ForeColor = navy;
            main.Controls.Add(lblFilter);

            // Status filter
            cmbStatus = new ComboBox();

            cmbStatus.Items.AddRange(new object[]
            {
                "All",
                "Pending",
                "In Progress",
                "Resolved",
                "Rejected"
            });

            cmbStatus.SelectedIndex = 0;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(145, 18);
            cmbStatus.Size = new Size(180, 30);

            cmbStatus.SelectedIndexChanged += CmbStatus_SelectedIndexChanged;

            main.Controls.Add(cmbStatus);

            // Complaints table
            dgvComplaints = new DataGridView();

            dgvComplaints.Location = new Point(25, 65);
            dgvComplaints.Size = new Size(
                main.ClientSize.Width - 50,
                main.ClientSize.Height - 135
            );

            dgvComplaints.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvComplaints.AutoGenerateColumns = false;
            dgvComplaints.ColumnHeadersVisible = true;
            dgvComplaints.BackgroundColor = Color.White;
            dgvComplaints.BorderStyle = BorderStyle.FixedSingle;
            dgvComplaints.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvComplaints.GridColor = Color.FromArgb(226, 232, 240);
            dgvComplaints.AllowUserToAddRows = false;
            dgvComplaints.AllowUserToDeleteRows = false;
            dgvComplaints.AllowUserToResizeRows = false;
            dgvComplaints.AllowUserToResizeColumns = true;
            dgvComplaints.ReadOnly = true;
            dgvComplaints.RowHeadersVisible = false;

            dgvComplaints.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvComplaints.MultiSelect = false;

            // None + explicit widths + ScrollBars.Both enables horizontal dragging/scrolling
            dgvComplaints.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvComplaints.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvComplaints.ScrollBars = ScrollBars.Both;

            dgvComplaints.EnableHeadersVisualStyles = false;

            dgvComplaints.ColumnHeadersHeight = 45;
            dgvComplaints.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvComplaints.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvComplaints.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvComplaints.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dgvComplaints.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvComplaints.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvComplaints.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);
            dgvComplaints.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvComplaints.DefaultCellStyle.BackColor = Color.White;
            dgvComplaints.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            dgvComplaints.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvComplaints.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvComplaints.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvComplaints.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 240, 245);

            dgvComplaints.DefaultCellStyle.SelectionForeColor = navy;

            dgvComplaints.RowTemplate.Height = 42;

            // Add and bind table columns
            AddGridColumn("ID", "Complaint ID", 150, DataGridViewContentAlignment.MiddleLeft);
            AddGridColumn("Title", "Title", 320, DataGridViewContentAlignment.MiddleLeft);
            AddGridColumn("Category", "Category", 240, DataGridViewContentAlignment.MiddleLeft);
            AddGridColumn("Date", "Submitted Date", 180, DataGridViewContentAlignment.MiddleCenter);
            AddGridColumn("Priority", "Priority", 150, DataGridViewContentAlignment.MiddleCenter);
            AddGridColumn("Status", "Status", 160, DataGridViewContentAlignment.MiddleCenter);

            main.Controls.Add(dgvComplaints);

            // View details button
            Button btnDetails = new Button();

            btnDetails.Text = "View Details";
            btnDetails.Size = new Size(140, 40);
            btnDetails.Location = new Point(25, main.ClientSize.Height - 55);
            btnDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDetails.BackColor = navy;
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Cursor = Cursors.Hand;

            btnDetails.Click += BtnDetails_Click;

            main.Controls.Add(btnDetails);

            // Back button
            Button btnBack = new Button();

            btnBack.Text = "Back to Dashboard";
            btnBack.Size = new Size(170, 40);
            btnBack.Location = new Point(180, main.ClientSize.Height - 55);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = teal;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;

            btnBack.Click += (s, e) => this.Close();

            main.Controls.Add(btnBack);
        }

        private void AddGridColumn(
            string columnName,
            string headerText,
            int width,
            DataGridViewContentAlignment alignment)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = columnName;
            col.DataPropertyName = columnName;
            col.HeaderText = headerText;
            col.Width = width;
            col.MinimumWidth = 100;
            col.SortMode = DataGridViewColumnSortMode.Automatic;
            col.DefaultCellStyle.Alignment = alignment;
            col.HeaderCell.Style.Alignment = alignment;
            dgvComplaints.Columns.Add(col);
        }

        // Load complaints from database
        private void LoadComplaints()
        {
            if (string.IsNullOrWhiteSpace(currentStudentId))
            {
                MessageBox.Show(
                    "Student ID was not provided.",
                    "Student Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                string safeStudentId = currentStudentId.Replace("'", "''");

                string query =
                    "SELECT " +
                    "ComplaintCode AS ID, " +
                    "Title, " +
                    "Category, " +
                    "CONVERT(VARCHAR(11), SubmittedAt, 106) AS [Date], " +
                    "Priority, " +
                    "Status " +
                    "FROM Complaints " +
                    "WHERE StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" + safeStudentId + "'" +
                    ") " +
                    "ORDER BY SubmittedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        complaintsTable = new DataTable();

                        adapter.Fill(complaintsTable);

                        dgvComplaints.DataSource = complaintsTable;
                    }
                }

                // Set column headings
                if (dgvComplaints.Columns.Contains("ID"))
                    dgvComplaints.Columns["ID"].HeaderText = "Complaint ID";

                if (dgvComplaints.Columns.Contains("Date"))
                    dgvComplaints.Columns["Date"].HeaderText = "Submitted Date";

                // Apply selected status filter
                ApplyStatusFilter();

                if (complaintsTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "You have not submitted any complaints yet.",
                        "My Complaints",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load complaints.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Status filter event
        private void CmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyStatusFilter();
        }

        // Apply status filter to database records
        private void ApplyStatusFilter()
        {
            if (complaintsTable == null)
                return;

            string selectedStatus = cmbStatus.SelectedItem.ToString();

            if (selectedStatus == "All")
            {
                complaintsTable.DefaultView.RowFilter = "";
            }
            else
            {
                complaintsTable.DefaultView.RowFilter =
                    "Status = '" + selectedStatus.Replace("'", "''") + "'";
            }
        }

        // View selected complaint details
        private void BtnDetails_Click(object sender, EventArgs e)
        {
            if (dgvComplaints.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a complaint first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DataGridViewRow row = dgvComplaints.SelectedRows[0];

            string complaintId = row.Cells["ID"].Value.ToString();
            string title = row.Cells["Title"].Value.ToString();
            string category = row.Cells["Category"].Value.ToString();
            string date = row.Cells["Date"].Value.ToString();
            string status = row.Cells["Status"].Value.ToString();

            ComplaintDetails details = new ComplaintDetails(
                complaintId,
                title,
                category,
                date,
                status
            );

            details.FormClosed += (s, args) => this.Show();

            details.Show();
            this.Hide();
        }
    }
}