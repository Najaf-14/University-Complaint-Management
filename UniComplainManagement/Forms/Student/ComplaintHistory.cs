
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class ComplaintHistory : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private string currentStudentId;

        private ComboBox cmbComplaint;
        private DataGridView dgvHistory;

        public ComplaintHistory(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildForm();
            LoadComplaints();
        }

        private void BuildForm()
        {
            this.Text = "Complaint History";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Main panel
            Panel main = new Panel();
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(25);
            main.BackColor = light;
            this.Controls.Add(main);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Complaint History";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "View the complete activity timeline of your complaints.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Student ID
            Label lblStudent = new Label();
            lblStudent.Text = "Student ID: " + currentStudentId;
            lblStudent.Location = new Point(25, 20);
            lblStudent.AutoSize = true;
            lblStudent.ForeColor = navy;
            lblStudent.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            main.Controls.Add(lblStudent);

            // Complaint selection
            Label lblComplaint = new Label();
            lblComplaint.Text = "Select Complaint:";
            lblComplaint.Location = new Point(25, 65);
            lblComplaint.AutoSize = true;
            lblComplaint.ForeColor = navy;
            main.Controls.Add(lblComplaint);

            cmbComplaint = new ComboBox();
            cmbComplaint.Location = new Point(155, 60);
            cmbComplaint.Size = new Size(450, 30);
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComplaint.DisplayMember = "ComplaintDisplay";
            cmbComplaint.ValueMember = "ComplaintID";
            main.Controls.Add(cmbComplaint);

            cmbComplaint.SelectedIndexChanged += (s, e) =>
            {
                LoadHistory();
            };

            // History heading
            Label lblHistory = new Label();
            lblHistory.Text = "Activity Timeline";
            lblHistory.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblHistory.ForeColor = navy;
            lblHistory.Location = new Point(25, 120);
            lblHistory.AutoSize = true;
            main.Controls.Add(lblHistory);

            // History table
            dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(25, 165);
            dgvHistory.Size = new Size(950, 350);

            dgvHistory.Anchor =
                AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;

            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.MultiSelect = false;

            dgvHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistory.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvHistory.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f);

            dgvHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 240, 245);

            dgvHistory.DefaultCellStyle.SelectionForeColor = navy;
            dgvHistory.RowTemplate.Height = 40;

            dgvHistory.Columns.Add("Date", "Date & Time");
            dgvHistory.Columns.Add("Action", "Activity");
            dgvHistory.Columns.Add("Description", "Description");
            dgvHistory.Columns.Add("UpdatedBy", "Updated By");

            main.Controls.Add(dgvHistory);

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Location = new Point(25, 540);
            btnBack.Size = new Size(175, 42);
            btnBack.BackColor = teal;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            main.Controls.Add(btnBack);
        }

        // Load complaints belonging to the logged-in student
        private void LoadComplaints()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentStudentId))
                {
                    MessageBox.Show("Student ID is missing.");
                    return;
                }

                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT ComplaintID, " +
                        "ComplaintCode + ' - ' + Title AS ComplaintDisplay " +
                        "FROM Complaints " +
                        "WHERE StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" + safeStudentId + "') " +
                        "ORDER BY SubmittedAt DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbComplaint.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "You have not submitted any complaints yet.",
                            "Complaint History",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading complaints:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load activity history of the selected complaint
        private void LoadHistory()
        {
            dgvHistory.Rows.Clear();

            if (cmbComplaint.SelectedValue == null)
                return;

            try
            {
                int complaintDatabaseId =
                    Convert.ToInt32(cmbComplaint.SelectedValue);

                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT h.UpdatedAt, h.Activity, " +
                        "h.Description, h.UpdatedBy " +
                        "FROM ComplaintHistory h " +
                        "INNER JOIN Complaints c " +
                        "ON h.ComplaintID = c.ComplaintID " +
                        "WHERE c.ComplaintID = " + complaintDatabaseId + " " +
                        "AND c.StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" + safeStudentId + "') " +
                        "ORDER BY h.UpdatedAt ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string date = "";

                            if (reader["UpdatedAt"] != DBNull.Value)
                            {
                                date = Convert.ToDateTime(
                                    reader["UpdatedAt"]
                                ).ToString("dd-MMM-yyyy hh:mm tt");
                            }

                            string activity =
                                reader["Activity"] == DBNull.Value
                                ? ""
                                : reader["Activity"].ToString();

                            string description =
                                reader["Description"] == DBNull.Value
                                ? ""
                                : reader["Description"].ToString();

                            string updatedBy =
                                reader["UpdatedBy"] == DBNull.Value
                                ? ""
                                : reader["UpdatedBy"].ToString();

                            dgvHistory.Rows.Add(
                                date,
                                activity,
                                description,
                                updatedBy
                            );
                        }
                    }
                }

                if (dgvHistory.Rows.Count == 0)
                {
                    dgvHistory.Rows.Add(
                        "",
                        "No History",
                        "No activity records found for this complaint.",
                        ""
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading complaint history:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
