
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class FeedbackRating : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private ComboBox cmbComplaint;
        private TextBox txtFeedback;
        private Label lblRating;

        private int selectedRating = 0;
        private string currentStudentId;
        private Panel mainPanel;

        public FeedbackRating(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildForm();
            LoadResolvedComplaints();
        }

        private void BuildForm()
        {
            this.Text = "Feedback & Rating";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Feedback & Rating";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Share your experience about complaint resolution.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Main panel
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Padding = new Padding(30);
            mainPanel.BackColor = light;
            this.Controls.Add(mainPanel);

            // Complaint selection
            Label lblComplaint = new Label();
            lblComplaint.Text = "Select Resolved Complaint";
            lblComplaint.Location = new Point(30, 30);
            lblComplaint.AutoSize = true;
            lblComplaint.ForeColor = navy;
            lblComplaint.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblComplaint);

            cmbComplaint = new ComboBox();
            cmbComplaint.Location = new Point(30, 65);
            cmbComplaint.Size = new Size(650, 35);
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            mainPanel.Controls.Add(cmbComplaint);

            // Rating title
            Label lblRateTitle = new Label();
            lblRateTitle.Text = "Rate Our Complaint Resolution";
            lblRateTitle.Location = new Point(30, 125);
            lblRateTitle.AutoSize = true;
            lblRateTitle.ForeColor = navy;
            lblRateTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblRateTitle);

            // Star buttons
            for (int i = 1; i <= 5; i++)
            {
                int rating = i;

                Button star = new Button();
                star.Text = "★";
                star.Font = new Font("Segoe UI Symbol", 25);
                star.Size = new Size(55, 55);
                star.Location = new Point(30 + ((i - 1) * 65), 160);
                star.FlatStyle = FlatStyle.Flat;
                star.FlatAppearance.BorderSize = 0;
                star.BackColor = light;
                star.ForeColor = Color.Silver;
                star.Cursor = Cursors.Hand;
                star.Tag = rating;

                star.Click += (s, e) =>
                {
                    selectedRating = rating;
                    UpdateStars();
                };

                mainPanel.Controls.Add(star);
            }

            // Rating text
            lblRating = new Label();
            lblRating.Text = "Select your rating";
            lblRating.Location = new Point(30, 225);
            lblRating.AutoSize = true;
            lblRating.ForeColor = gray;
            mainPanel.Controls.Add(lblRating);

            // Feedback label
            Label lblFeedback = new Label();
            lblFeedback.Text = "Your Comments";
            lblFeedback.Location = new Point(30, 275);
            lblFeedback.AutoSize = true;
            lblFeedback.ForeColor = navy;
            lblFeedback.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblFeedback);

            // Feedback textbox
            txtFeedback = new TextBox();
            txtFeedback.Location = new Point(30, 310);
            txtFeedback.Size = new Size(650, 100);
            txtFeedback.Multiline = true;
            txtFeedback.MaxLength = 1000;
            txtFeedback.Font = new Font("Segoe UI", 10);
            txtFeedback.ScrollBars = ScrollBars.Vertical;
            mainPanel.Controls.Add(txtFeedback);

            // Submit button
            Button btnSubmit = new Button();
            btnSubmit.Text = "Submit Feedback";
            btnSubmit.Location = new Point(30, 440);
            btnSubmit.Size = new Size(170, 42);
            btnSubmit.BackColor = teal;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Click += BtnSubmit_Click;
            mainPanel.Controls.Add(btnSubmit);

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Location = new Point(215, 440);
            btnBack.Size = new Size(170, 42);
            btnBack.BackColor = navy;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();
            mainPanel.Controls.Add(btnBack);
        }

        // Load resolved complaints that have not received feedback
        private void LoadResolvedComplaints()
        {
            if (string.IsNullOrWhiteSpace(currentStudentId))
            {
                MessageBox.Show("Student ID was not provided.");
                return;
            }

            try
            {
                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                string query =
                    "SELECT c.ComplaintID, " +
                    "c.ComplaintCode + ' - ' + c.Title AS ComplaintDisplay " +
                    "FROM Complaints c " +
                    "INNER JOIN Students s ON c.StudentID = s.StudentID " +
                    "WHERE s.RegistrationNumber = '" + safeStudentId + "' " +
                    "AND c.Status = 'Resolved' " +
                    "AND NOT EXISTS (" +
                        "SELECT 1 FROM Feedback f " +
                        "WHERE f.ComplaintID = c.ComplaintID" +
                    ") " +
                    "ORDER BY c.SubmittedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        cmbComplaint.DataSource = null;

                        cmbComplaint.DisplayMember = "ComplaintDisplay";
                        cmbComplaint.ValueMember = "ComplaintID";
                        cmbComplaint.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "You have no resolved complaints available for feedback.",
                                "Feedback",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load resolved complaints.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Update star colors
        private void UpdateStars()
        {
            foreach (Control control in mainPanel.Controls)
            {
                if (control is Button && control.Tag != null)
                {
                    int rating = Convert.ToInt32(control.Tag);

                    control.ForeColor = rating <= selectedRating
                        ? Color.FromArgb(245, 166, 35)
                        : Color.Silver;
                }
            }

            string[] ratings =
            {
                "",
                "1 - Very Poor",
                "2 - Poor",
                "3 - Average",
                "4 - Good",
                "5 - Excellent"
            };

            lblRating.Text = ratings[selectedRating];
        }

        // Save feedback into database
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbComplaint.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a complaint.");
                return;
            }

            if (selectedRating == 0)
            {
                MessageBox.Show("Please select a star rating.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFeedback.Text))
            {
                MessageBox.Show("Please enter your feedback.");
                return;
            }

            try
            {
                int complaintDatabaseId =
                    Convert.ToInt32(cmbComplaint.SelectedValue);

                string safeFeedback =
                    txtFeedback.Text.Trim().Replace("'", "''");

                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                string query =
                    "INSERT INTO Feedback " +
                    "(ComplaintID, StudentID, Rating, Comment) " +
                    "SELECT " +
                    complaintDatabaseId + ", " +
                    "s.StudentID, " +
                    selectedRating + ", " +
                    "'" + safeFeedback + "' " +
                    "FROM Students s " +
                    "INNER JOIN Complaints c " +
                    "ON c.StudentID = s.StudentID " +
                    "WHERE s.RegistrationNumber = '" + safeStudentId + "' " +
                    "AND c.ComplaintID = " + complaintDatabaseId + " " +
                    "AND c.Status = 'Resolved' " +
                    "AND NOT EXISTS (" +
                        "SELECT 1 FROM Feedback f " +
                        "WHERE f.ComplaintID = c.ComplaintID" +
                    ")";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int result = cmd.ExecuteNonQuery();

                        if (result == 0)
                        {
                            MessageBox.Show(
                                "Feedback could not be saved. This complaint may already have feedback.",
                                "Feedback",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            LoadResolvedComplaints();
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Feedback submitted successfully!\n" +
                    "Rating: " + selectedRating + "/5",
                    "Feedback",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Reset form
                txtFeedback.Clear();
                selectedRating = 0;
                lblRating.Text = "Select your rating";

                UpdateStars();

                // Refresh complaint list
                LoadResolvedComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit feedback.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
