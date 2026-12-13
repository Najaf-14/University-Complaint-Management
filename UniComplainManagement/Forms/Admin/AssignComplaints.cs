
using System;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class AssignComplaints : Form
    {
        private DataGridView grid;
        private ComboBox cmbComplaint;
        private ComboBox cmbDepartment;
        private ComboBox cmbStaff;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public AssignComplaints()
        {
            InitializeComponent();
            BuildForm();
            LoadDepartments();
            LoadComplaints();
            LoadAssignments();
        }

        public AssignComplaints(string complaintId, string complaintTitle)
        {
            InitializeComponent();
            BuildForm();
            LoadDepartments();
            LoadComplaints();

            // Select the complaint opened from Manage Complaints.
            cmbComplaint.SelectedValue = complaintId;

            LoadAssignments();
        }

        private string Safe(string value)
        {
            return value.Replace("'", "''");
        }

        private void BuildForm()
        {
            this.Text = "Assign Complaints";
            this.Size = new Size(1150, 720);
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
            heading.Text = "Assign Complaints";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = CreateButton("Back to Dashboard", navy);
            btnBack.Location = new Point(940, 18);
            btnBack.Size = new Size(175, 38);
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Assignment panel
            Panel assignmentPanel = new Panel();
            assignmentPanel.Location = new Point(30, 105);
            assignmentPanel.Size = new Size(1070, 230);
            assignmentPanel.BackColor = Color.White;
            this.Controls.Add(assignmentPanel);

            Label sectionTitle = new Label();
            sectionTitle.Text = "New Complaint Assignment";
            sectionTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            sectionTitle.ForeColor = navy;
            sectionTitle.Location = new Point(25, 18);
            sectionTitle.AutoSize = true;
            assignmentPanel.Controls.Add(sectionTitle);

            // Complaint
            AddLabel(assignmentPanel, "Select Complaint", 30, 70);

            cmbComplaint = new ComboBox();
            cmbComplaint.Location = new Point(30, 100);
            cmbComplaint.Size = new Size(300, 32);
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            assignmentPanel.Controls.Add(cmbComplaint);

            // Department
            AddLabel(assignmentPanel, "Department", 380, 70);

            cmbDepartment = new ComboBox();
            cmbDepartment.Location = new Point(380, 100);
            cmbDepartment.Size = new Size(280, 32);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            assignmentPanel.Controls.Add(cmbDepartment);

            // Staff
            AddLabel(assignmentPanel, "Assign Staff Member", 710, 70);

            cmbStaff = new ComboBox();
            cmbStaff.Location = new Point(710, 100);
            cmbStaff.Size = new Size(320, 32);
            cmbStaff.DropDownStyle = ComboBoxStyle.DropDownList;
            assignmentPanel.Controls.Add(cmbStaff);

            // Load staff whenever department changes
            cmbDepartment.SelectedIndexChanged += (s, e) =>
            {
                LoadStaff();
            };

            // Assign button
            Button btnAssign = CreateButton("Assign Complaint", teal);
            btnAssign.Location = new Point(30, 165);
            btnAssign.Size = new Size(180, 40);
            btnAssign.Click += (s, e) => AssignComplaint();
            assignmentPanel.Controls.Add(btnAssign);

            // Assignment records heading
            Label recordsTitle = new Label();
            recordsTitle.Text = "Current Assignment Records";
            recordsTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            recordsTitle.ForeColor = navy;
            recordsTitle.Location = new Point(30, 365);
            recordsTitle.AutoSize = true;
            this.Controls.Add(recordsTitle);

            // Assignment table
            grid = new DataGridView();
            grid.Location = new Point(30, 405);
            grid.Size = new Size(1070, 230);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.Font = new Font("Segoe UI", 9);

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 35;

            grid.Columns.Add("ID", "Complaint ID");
            grid.Columns.Add("Title", "Complaint Title");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Staff", "Assigned Staff");
            grid.Columns.Add("Date", "Assignment Date");

            this.Controls.Add(grid);
        }

        private void AddLabel(Panel panel, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(71, 85, 105);
            panel.Controls.Add(label);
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
            try
            {
                string query =
                    "SELECT ComplaintCode, Title, DepartmentID, " +
                    "ComplaintCode + ' - ' + Title AS ComplaintDisplay " +
                    "FROM Complaints " +
                    "ORDER BY SubmittedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbComplaint.DataSource = dt;
                    cmbComplaint.DisplayMember = "ComplaintDisplay";
                    cmbComplaint.ValueMember = "ComplaintCode";
                }

                // Update department when complaint selection changes
                cmbComplaint.SelectedIndexChanged +=
                    (s, e) => SetComplaintDepartment();

                SetComplaintDepartment();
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

        // Load departments from database
        private void LoadDepartments()
        {
            try
            {
                string query =
                    "SELECT DepartmentID, DepartmentName " +
                    "FROM Departments " +
                    "WHERE Status = 'Active' " +
                    "ORDER BY DepartmentName";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbDepartment.DataSource = null;
                    cmbDepartment.DisplayMember = "DepartmentName";
                    cmbDepartment.ValueMember = "DepartmentID";
                    cmbDepartment.DataSource = dt;
                }

                // Important: load staff after departments are fully loaded.
                LoadStaff();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load departments:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Load staff belonging to selected department
        private void LoadStaff()
        {
            cmbStaff.DataSource = null;

            if (cmbDepartment.SelectedValue == null ||
                cmbDepartment.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                int departmentId =
                    Convert.ToInt32(cmbDepartment.SelectedValue);

                string query =
                    "SELECT StaffID, " +
                    "FullName + ' - ' + COALESCE(Role, 'Staff') AS StaffDisplay " +
                    "FROM Staff " +
                    "WHERE DepartmentID = " + departmentId + " " +
                    "AND Status = 'Active' " +
                    "ORDER BY FullName";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbStaff.DisplayMember = "StaffDisplay";
                    cmbStaff.ValueMember = "StaffID";
                    cmbStaff.DataSource = dt;
                }

                if (cmbStaff.Items.Count == 0)
                {
                    cmbStaff.Text = "";
                    MessageBox.Show(
                        "No active staff members found in this department.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load staff:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Select the complaint's existing department, if available
        private void SetComplaintDepartment()
        {
            if (cmbComplaint.SelectedItem == null)
                return;

            DataRowView selected =
                cmbComplaint.SelectedItem as DataRowView;

            if (selected == null)
                return;

            if (selected["DepartmentID"] != DBNull.Value)
            {
                int departmentId =
                    Convert.ToInt32(selected["DepartmentID"]);

                cmbDepartment.SelectedValue = departmentId;
            }
        }

        // Load latest assignment for each complaint
        private void LoadAssignments()
        {
            grid.Rows.Clear();

            string query =
                "WITH LatestAssignments AS (" +
                "SELECT a.ComplaintID, a.StaffID, a.AssignedAt, " +
                "ROW_NUMBER() OVER (" +
                "PARTITION BY a.ComplaintID " +
                "ORDER BY a.AssignedAt DESC, a.AssignmentID DESC) AS RowNum " +
                "FROM Assignments a) " +

                "SELECT c.ComplaintCode, c.Title, " +
                "COALESCE(d.DepartmentName, 'Not Assigned') AS DepartmentName, " +
                "s.FullName, " +
                "CONVERT(VARCHAR(11), la.AssignedAt, 106) AS AssignmentDate " +

                "FROM LatestAssignments la " +
                "INNER JOIN Complaints c ON la.ComplaintID = c.ComplaintID " +
                "INNER JOIN Staff s ON la.StaffID = s.StaffID " +
                "LEFT JOIN Departments d ON c.DepartmentID = d.DepartmentID " +
                "WHERE la.RowNum = 1 " +
                "ORDER BY la.AssignedAt DESC";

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
                                reader["Title"].ToString(),
                                reader["DepartmentName"].ToString(),
                                reader["FullName"].ToString(),
                                reader["AssignmentDate"].ToString()
                            );
                        }
                    }
                }

                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load assignment records:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Save complaint assignment
        private void AssignComplaint()
        {
            if (cmbComplaint.SelectedValue == null ||
                cmbDepartment.SelectedValue == null ||
                cmbStaff.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a complaint, department, and active staff member.");

                return;
            }

            string complaintCode =
                cmbComplaint.SelectedValue.ToString();

            int departmentId =
                Convert.ToInt32(cmbDepartment.SelectedValue);

            int staffId =
                Convert.ToInt32(cmbStaff.SelectedValue);

            string safeCode = complaintCode.Replace("'", "''");

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Check that selected staff belongs to department
                            string checkStaffQuery =
                                "SELECT COUNT(*) FROM Staff " +
                                "WHERE StaffID = " + staffId +
                                " AND DepartmentID = " + departmentId +
                                " AND Status = 'Active'";

                            using (SqlCommand checkStaff =
                                new SqlCommand(checkStaffQuery, con, transaction))
                            {
                                int staffExists =
                                    Convert.ToInt32(checkStaff.ExecuteScalar());

                                if (staffExists == 0)
                                {
                                    throw new Exception(
                                        "The selected staff member does not belong to this department or is inactive.");
                                }
                            }

                            // Get numeric ComplaintID
                            string complaintQuery =
                                "SELECT ComplaintID FROM Complaints " +
                                "WHERE ComplaintCode = '" + safeCode + "'";

                            int complaintDatabaseId;

                            using (SqlCommand complaintCommand =
                                new SqlCommand(complaintQuery, con, transaction))
                            {
                                object result =
                                    complaintCommand.ExecuteScalar();

                                if (result == null)
                                {
                                    throw new Exception("Complaint not found.");
                                }

                                complaintDatabaseId =
                                    Convert.ToInt32(result);
                            }

                            // Insert a new assignment record
                            // Previous assignment records are preserved.
                            string insertQuery =
                                "INSERT INTO Assignments " +
                                "(ComplaintID, StaffID, AssignedByAdminID, Notes) " +
                                "VALUES (" +
                                complaintDatabaseId + ", " +
                                staffId + ", " +
                                "NULL, " +
                                "'Assigned by Admin')";

                            using (SqlCommand insertCommand =
                                new SqlCommand(insertQuery, con, transaction))
                            {
                                insertCommand.ExecuteNonQuery();
                            }

                            // Update complaint department
                            string updateQuery =
                                "UPDATE Complaints " +
                                "SET DepartmentID = " + departmentId + ", " +
                                "UpdatedAt = GETDATE() " +
                                "WHERE ComplaintID = " + complaintDatabaseId;

                            using (SqlCommand updateCommand =
                                new SqlCommand(updateQuery, con, transaction))
                            {
                                updateCommand.ExecuteNonQuery();
                            }

                            // Add assignment activity to complaint history
                            string historyQuery =
                                "INSERT INTO ComplaintHistory " +
                                "(ComplaintID, Activity, Description, UpdatedBy) " +
                                "VALUES (" +
                                complaintDatabaseId + ", " +
                                "'Complaint Assigned', " +
                                "'Complaint assigned to staff ID " + staffId + "', " +
                                "'Admin')";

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
                    "Complaint assigned successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAssignments();
                LoadComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to assign complaint:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
