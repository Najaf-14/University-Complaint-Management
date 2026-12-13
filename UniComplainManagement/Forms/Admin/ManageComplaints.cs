
using System;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageComplaints : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private ComboBox cmbPriority;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageComplaints()
        {
            InitializeComponent();
            BuildForm();
            LoadComplaints();
        }

        private string Safe(string value)
        {
            return value.Replace("'", "''");
        }

        private void BuildForm()
        {
            this.Text = "Manage Complaints";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Manage Complaints";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Size = new Size(160, 38);
            btnBack.Location = new Point(990, 18);
            btnBack.BackColor = navy;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Search and filters
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(25, 100);
            filterPanel.Size = new Size(1135, 105);
            filterPanel.BackColor = Color.White;
            this.Controls.Add(filterPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Search Complaint";
            lblSearch.Location = new Point(20, 12);
            lblSearch.AutoSize = true;
            filterPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 40);
            txtSearch.Size = new Size(300, 30);
            txtSearch.Font = new Font("Segoe UI", 10);
            filterPanel.Controls.Add(txtSearch);

            Label lblStatus = new Label();
            lblStatus.Text = "Status";
            lblStatus.Location = new Point(355, 12);
            lblStatus.AutoSize = true;
            filterPanel.Controls.Add(lblStatus);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(355, 40);
            cmbStatus.Size = new Size(180, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[]
            {
                "All", "Pending", "In Progress", "Resolved", "Rejected"
            });
            cmbStatus.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbStatus);

            Label lblPriority = new Label();
            lblPriority.Text = "Priority";
            lblPriority.Location = new Point(565, 12);
            lblPriority.AutoSize = true;
            filterPanel.Controls.Add(lblPriority);

            cmbPriority = new ComboBox();
            cmbPriority.Location = new Point(565, 40);
            cmbPriority.Size = new Size(160, 30);
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Items.AddRange(new object[]
            {
                "All", "Low", "Medium", "High", "Urgent"
            });
            cmbPriority.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbPriority);

            Button btnSearch = CreateButton("Search", teal);
            btnSearch.Location = new Point(755, 38);
            btnSearch.Size = new Size(110, 35);
            btnSearch.Click += (s, e) => ApplyFilters();
            filterPanel.Controls.Add(btnSearch);

            Button btnReset = CreateButton(
                "Reset", Color.FromArgb(100, 116, 139));

            btnReset.Location = new Point(880, 38);
            btnReset.Size = new Size(100, 35);
            btnReset.Click += (s, e) => ResetFilters();
            filterPanel.Controls.Add(btnReset);

            // Complaints table
            grid = new DataGridView();
            grid.Location = new Point(25, 225);
            grid.Size = new Size(1135, 390);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.Font = new Font("Segoe UI", 9);

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 42;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 38;

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(215, 235, 245);

            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.Columns.Add("ID", "Complaint ID");
            grid.Columns.Add("Student", "Student");
            grid.Columns.Add("Title", "Title");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Priority", "Priority");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Date", "Date");

            this.Controls.Add(grid);

            // View Details
            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(25, 640);
            btnView.Size = new Size(140, 40);
            btnView.Click += (s, e) => ViewComplaint();
            this.Controls.Add(btnView);

            // Update Status
            Button btnUpdate = CreateButton("Update Status", teal);
            btnUpdate.Location = new Point(180, 640);
            btnUpdate.Size = new Size(150, 40);
            btnUpdate.Click += (s, e) => UpdateStatus();
            this.Controls.Add(btnUpdate);

            // Assign Complaint
            Button btnAssign = CreateButton(
                "Assign Complaint",
                Color.FromArgb(100, 116, 139));

            btnAssign.Location = new Point(345, 640);
            btnAssign.Size = new Size(160, 40);

            btnAssign.Click += (s, e) =>
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a complaint first.");
                    return;
                }

                DataGridViewRow row = grid.SelectedRows[0];

                string complaintId =
                    row.Cells["ID"].Value.ToString();

                string complaintTitle =
                    row.Cells["Title"].Value.ToString();

                using (AssignComplaints assignForm =
                    new AssignComplaints(complaintId, complaintTitle))
                {
                    assignForm.ShowDialog(this);
                }

                LoadComplaints();
                ApplyFilters();
            };

            this.Controls.Add(btnAssign);
        }

        private Button CreateButton(string text, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // Load complaints from database
        private void LoadComplaints()
        {
            grid.Rows.Clear();

            string query =
                "SELECT c.ComplaintCode, s.FullName, c.Title, " +
                "COALESCE(cd.DepartmentName, sd.DepartmentName, 'Not Assigned') AS DepartmentName, " +
                "c.Priority, c.Status, " +
                "CONVERT(VARCHAR(11), c.SubmittedAt, 106) AS ComplaintDate " +
                "FROM Complaints c " +
                "INNER JOIN Students s ON c.StudentID = s.StudentID " +
                "LEFT JOIN Departments cd ON c.DepartmentID = cd.DepartmentID " +
                "LEFT JOIN Departments sd ON s.DepartmentID = sd.DepartmentID " +
                "ORDER BY c.SubmittedAt DESC";

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grid.Rows.Add(
                                reader["ComplaintCode"].ToString(),
                                reader["FullName"].ToString(),
                                reader["Title"].ToString(),
                                reader["DepartmentName"].ToString(),
                                reader["Priority"].ToString(),
                                reader["Status"].ToString(),
                                reader["ComplaintDate"].ToString()
                            );
                        }
                    }
                }

                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load complaints:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search and filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string status = cmbStatus.Text;
            string priority = cmbPriority.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id = row.Cells["ID"].Value.ToString().ToLower();
                string student = row.Cells["Student"].Value.ToString().ToLower();
                string title = row.Cells["Title"].Value.ToString().ToLower();
                string rowStatus = row.Cells["Status"].Value.ToString();
                string rowPriority = row.Cells["Priority"].Value.ToString();

                bool matchesSearch =
                    id.Contains(search) ||
                    student.Contains(search) ||
                    title.Contains(search);

                bool matchesStatus =
                    status == "All" || rowStatus == status;

                bool matchesPriority =
                    priority == "All" || rowPriority == priority;

                row.Visible =
                    matchesSearch && matchesStatus && matchesPriority;
            }

            grid.ClearSelection();
        }

        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 0;

            ApplyFilters();
        }

        // View complaint details
        private void ViewComplaint()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            ComplaintDetailsAdmin details =
                new ComplaintDetailsAdmin(
                    row.Cells["ID"].Value.ToString(),
                    row.Cells["Student"].Value.ToString(),
                    row.Cells["Title"].Value.ToString(),
                    row.Cells["Department"].Value.ToString(),
                    row.Cells["Priority"].Value.ToString(),
                    row.Cells["Status"].Value.ToString(),
                    row.Cells["Date"].Value.ToString()
                );

            details.ShowDialog(this);
        }

        // Update complaint status in database
        private void UpdateStatus()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string complaintCode =
                row.Cells["ID"].Value.ToString();

            string currentStatus =
                row.Cells["Status"].Value.ToString();

            using (Form dialog = new Form())
            {
                dialog.Text = "Update Complaint Status";
                dialog.Size = new Size(350, 190);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label label = new Label();
                label.Text = "Select New Status:";
                label.Location = new Point(25, 20);
                label.AutoSize = true;
                dialog.Controls.Add(label);

                ComboBox statusBox = new ComboBox();
                statusBox.Location = new Point(25, 50);
                statusBox.Size = new Size(280, 30);
                statusBox.DropDownStyle = ComboBoxStyle.DropDownList;

                statusBox.Items.AddRange(new object[]
                {
                    "Pending", "In Progress", "Resolved", "Rejected"
                });

                statusBox.SelectedItem = currentStatus;
                dialog.Controls.Add(statusBox);

                Button save = CreateButton("Update", teal);
                save.Location = new Point(25, 95);
                save.Size = new Size(120, 35);
                save.DialogResult = DialogResult.OK;
                dialog.Controls.Add(save);

                Button cancel = CreateButton(
                    "Cancel", Color.FromArgb(100, 116, 139));

                cancel.Location = new Point(160, 95);
                cancel.Size = new Size(120, 35);
                cancel.DialogResult = DialogResult.Cancel;
                dialog.Controls.Add(cancel);

                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (statusBox.SelectedItem == null)
                    {
                        MessageBox.Show("Please select a status.");
                        return;
                    }

                    string newStatus = statusBox.SelectedItem.ToString();

                    if (newStatus == currentStatus)
                    {
                        MessageBox.Show("The complaint already has this status.");
                        return;
                    }

                    SaveStatusUpdate(
                        complaintCode,
                        currentStatus,
                        newStatus);
                }
            }
        }

        // Save status and history together
        private void SaveStatusUpdate(
            string complaintCode,
            string oldStatus,
            string newStatus)
        {
            string safeCode = Safe(complaintCode);
            string safeOldStatus = Safe(oldStatus);
            string safeNewStatus = Safe(newStatus);

            string updateQuery =
                "UPDATE Complaints " +
                "SET Status = '" + safeNewStatus + "', " +
                "UpdatedAt = GETDATE() " +
                "WHERE ComplaintCode = '" + safeCode + "';";

            string historyQuery =
                "INSERT INTO ComplaintHistory " +
                "(ComplaintID, Activity, Description, UpdatedBy) " +
                "SELECT ComplaintID, " +
                "'Status Updated', " +
                "'Status changed from " + safeOldStatus +
                " to " + safeNewStatus + "', " +
                "'Admin' " +
                "FROM Complaints " +
                "WHERE ComplaintCode = '" + safeCode + "';";

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand updateCommand =
                                new SqlCommand(updateQuery, con, transaction))
                            {
                                int result = updateCommand.ExecuteNonQuery();

                                if (result == 0)
                                {
                                    throw new Exception("Complaint was not found.");
                                }
                            }

                            using (SqlCommand historyCommand =
                                new SqlCommand(historyQuery, con, transaction))
                            {
                                historyCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Complaint status updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadComplaints();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update complaint status:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
