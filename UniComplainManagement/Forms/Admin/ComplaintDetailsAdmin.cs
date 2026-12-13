
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ComplaintDetailsAdmin : Form
    {
        private string complaintId;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private Label lblComplaintId;
        private Label lblStudent;
        private Label lblStudentId;
        private Label lblTitle;
        private Label lblDepartment;
        private Label lblPriority;
        private Label lblStatus;
        private Label lblDate;
        private Label lblLocation;
        private TextBox txtDescription;

        public ComplaintDetailsAdmin(
            string id,
            string studentName,
            string complaintTitle,
            string complaintDepartment,
            string complaintPriority,
            string complaintStatus,
            string complaintDate)
        {
            InitializeComponent();

            complaintId = id;

            BuildForm();
            LoadComplaintDetails();
        }

        private void BuildForm()
        {
            this.Text = "Complaint Details";
            this.Size = new Size(1050, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Complaint Details";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = CreateButton("Back", navy);
            btnBack.Location = new Point(875, 18);
            btnBack.Size = new Size(120, 38);
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Information panel
            Panel infoPanel = new Panel();
            infoPanel.Location = new Point(30, 105);
            infoPanel.Size = new Size(960, 390);
            infoPanel.BackColor = Color.White;
            this.Controls.Add(infoPanel);

            Label sectionTitle = new Label();
            sectionTitle.Text = "Complaint Information";
            sectionTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            sectionTitle.ForeColor = navy;
            sectionTitle.Location = new Point(25, 20);
            sectionTitle.AutoSize = true;
            infoPanel.Controls.Add(sectionTitle);

            lblComplaintId = AddInfo(infoPanel, "Complaint ID", 30, 80);
            lblStudent = AddInfo(infoPanel, "Student Name", 500, 80);

            lblStudentId = AddInfo(infoPanel, "Student ID", 30, 145);
            lblTitle = AddInfo(infoPanel, "Complaint Title", 500, 145);

            lblDepartment = AddInfo(infoPanel, "Department", 30, 210);
            lblPriority = AddInfo(infoPanel, "Priority", 500, 210);

            lblStatus = AddInfo(infoPanel, "Current Status", 30, 275);
            lblDate = AddInfo(infoPanel, "Submission Date", 500, 275);

            lblLocation = AddInfo(infoPanel, "Location", 30, 340);

            // Description panel
            Panel descriptionPanel = new Panel();
            descriptionPanel.Location = new Point(30, 515);
            descriptionPanel.Size = new Size(960, 165);
            descriptionPanel.BackColor = Color.White;
            this.Controls.Add(descriptionPanel);

            Label descriptionTitle = new Label();
            descriptionTitle.Text = "Complaint Description";
            descriptionTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            descriptionTitle.ForeColor = navy;
            descriptionTitle.Location = new Point(20, 15);
            descriptionTitle.AutoSize = true;
            descriptionPanel.Controls.Add(descriptionTitle);

            txtDescription = new TextBox();
            txtDescription.Location = new Point(20, 50);
            txtDescription.Size = new Size(910, 95);
            txtDescription.Multiline = true;
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.BackColor = Color.FromArgb(248, 250, 252);
            txtDescription.ForeColor = Color.FromArgb(71, 85, 105);
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            descriptionPanel.Controls.Add(txtDescription);
        }

        private Label AddInfo(
            Panel panel,
            string labelText,
            int x,
            int y)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = gray;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            panel.Controls.Add(label);

            Label value = new Label();
            value.Text = "Loading...";
            value.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            value.ForeColor = navy;
            value.Location = new Point(x, y + 25);
            value.Size = new Size(410, 30);
            value.AutoEllipsis = true;
            panel.Controls.Add(value);

            return value;
        }

        // Load actual complaint details from database
        private void LoadComplaintDetails()
        {
            string query =
                "SELECT " +
                "c.ComplaintCode, " +
                "s.FullName, " +
                "s.RegistrationNumber, " +
                "c.Title, " +
                "COALESCE(d.DepartmentName, 'Not Assigned') AS DepartmentName, " +
                "c.Priority, " +
                "c.Status, " +
                "c.SubmittedAt, " +
                "c.Location, " +
                "c.Description " +
                "FROM Complaints c " +
                "INNER JOIN Students s ON c.StudentID = s.StudentID " +
                "LEFT JOIN Departments d ON c.DepartmentID = d.DepartmentID " +
                "WHERE c.ComplaintCode = @ComplaintCode";

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ComplaintCode", complaintId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblComplaintId.Text =
                                    reader["ComplaintCode"].ToString();

                                lblStudent.Text =
                                    reader["FullName"].ToString();

                                lblStudentId.Text =
                                    reader["RegistrationNumber"].ToString();

                                lblTitle.Text =
                                    reader["Title"].ToString();

                                lblDepartment.Text =
                                    reader["DepartmentName"].ToString();

                                lblPriority.Text =
                                    reader["Priority"].ToString();

                                lblStatus.Text =
                                    reader["Status"].ToString();

                                lblDate.Text =
                                    Convert.ToDateTime(
                                        reader["SubmittedAt"])
                                        .ToString("dd-MMM-yyyy hh:mm tt");

                                lblLocation.Text =
                                    reader["Location"] == DBNull.Value
                                    ? "Not Provided"
                                    : reader["Location"].ToString();

                                txtDescription.Text =
                                    reader["Description"].ToString();

                                // Priority colors
                                if (lblPriority.Text == "Urgent")
                                    lblPriority.ForeColor = Color.Red;
                                else if (lblPriority.Text == "High")
                                    lblPriority.ForeColor = Color.DarkOrange;
                                else
                                    lblPriority.ForeColor = teal;

                                // Status colors
                                if (lblStatus.Text == "Resolved")
                                    lblStatus.ForeColor = teal;
                                else if (lblStatus.Text == "Rejected")
                                    lblStatus.ForeColor = Color.Red;
                                else
                                    lblStatus.ForeColor = Color.DarkOrange;
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Complaint record was not found.",
                                    "Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load complaint details:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.Close();
            }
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
    }
}
