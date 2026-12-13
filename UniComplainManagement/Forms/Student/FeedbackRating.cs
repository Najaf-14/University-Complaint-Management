using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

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
            this.ClientSize = new Size(850, 650);
            this.MinimumSize = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Header Panel (explicitly positioned at top)
            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(this.ClientSize.Width, 110);
            header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            header.BackColor = Color.White;

            Label heading = new Label();
            heading.Text = "Feedback & Rating";
            heading.UseMnemonic = false;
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

            this.Controls.Add(header);

            // Main Panel (explicitly positioned below header)
            mainPanel = new Panel();
            mainPanel.Location = new Point(0, 110);
            mainPanel.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 110);
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = light;

            this.Controls.Add(mainPanel);

            // Complaint Selection
            Label lblComplaint = new Label();
            lblComplaint.Text = "Select Resolved Complaint";
            lblComplaint.Location = new Point(30, 25);
            lblComplaint.AutoSize = true;
            lblComplaint.ForeColor = navy;
            lblComplaint.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblComplaint);

            cmbComplaint = new ComboBox();
            cmbComplaint.Name = "cmbComplaint";
            cmbComplaint.Location = new Point(30, 58);
            cmbComplaint.Size = new Size(650, 32);
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComplaint.Font = new Font("Segoe UI", 10);
            cmbComplaint.Visible = true;
            cmbComplaint.Enabled = true;
            mainPanel.Controls.Add(cmbComplaint);

            // Rating Title
            Label lblRateTitle = new Label();
            lblRateTitle.Text = "Rate Our Complaint Resolution";
            lblRateTitle.Location = new Point(30, 115);
            lblRateTitle.AutoSize = true;
            lblRateTitle.ForeColor = navy;
            lblRateTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblRateTitle);

            // Star Buttons
            for (int i = 1; i <= 5; i++)
            {
                int rating = i;

                Button star = new Button();
                star.Text = "★";
                star.Font = new Font("Segoe UI Symbol", 22);
                star.Size = new Size(55, 55);
                star.Location = new Point(30 + ((i - 1) * 65), 148);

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

            // Rating Text
            lblRating = new Label();
            lblRating.Text = "Select your rating";
            lblRating.Location = new Point(30, 212);
            lblRating.AutoSize = true;
            lblRating.ForeColor = gray;
            mainPanel.Controls.Add(lblRating);

            // Feedback Label
            Label lblFeedback = new Label();
            lblFeedback.Text = "Your Comments";
            lblFeedback.Location = new Point(30, 260);
            lblFeedback.AutoSize = true;
            lblFeedback.ForeColor = navy;
            lblFeedback.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            mainPanel.Controls.Add(lblFeedback);

            // Feedback TextBox
            txtFeedback = new TextBox();
            txtFeedback.Location = new Point(30, 295);
            txtFeedback.Size = new Size(650, 100);
            txtFeedback.Multiline = true;
            txtFeedback.MaxLength = 1000;
            txtFeedback.Font = new Font("Segoe UI", 10);
            txtFeedback.ScrollBars = ScrollBars.Vertical;
            mainPanel.Controls.Add(txtFeedback);

            // Submit Button
            Button btnSubmit = new Button();
            btnSubmit.Text = "Submit Feedback";
            btnSubmit.Location = new Point(30, 425);
            btnSubmit.Size = new Size(170, 42);
            btnSubmit.BackColor = teal;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Click += BtnSubmit_Click;
            mainPanel.Controls.Add(btnSubmit);

            // Back Button
            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Location = new Point(215, 425);
            btnBack.Size = new Size(170, 42);
            btnBack.BackColor = navy;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();
            mainPanel.Controls.Add(btnBack);
        }

        private void LoadResolvedComplaints()
        {
            if (string.IsNullOrWhiteSpace(currentStudentId))
            {
                MessageBox.Show("Student ID was not provided.");
                return;
            }

            try
            {
                string query =
                    "SELECT c.ComplaintID, " +
                    "c.ComplaintCode + ' - ' + c.Title AS ComplaintDisplay " +
                    "FROM Complaints c " +
                    "INNER JOIN Students s ON c.StudentID = s.StudentID " +
                    "WHERE s.RegistrationNumber = @StudentId " +
                    "AND c.Status = 'Resolved' " +
                    "AND NOT EXISTS (" +
                        "SELECT 1 FROM Feedback f " +
                        "WHERE f.ComplaintID = c.ComplaintID" +
                    ") " +
                    "ORDER BY c.SubmittedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@StudentId", SqlDbType.VarChar, 50).Value = currentStudentId.Trim();

                    con.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbComplaint.DataSource = null;
                        cmbComplaint.Items.Clear();

                        if (dt.Rows.Count > 0)
                        {
                            cmbComplaint.DisplayMember = "ComplaintDisplay";
                            cmbComplaint.ValueMember = "ComplaintID";
                            cmbComplaint.DataSource = dt;
                            cmbComplaint.SelectedIndex = 0;
                            cmbComplaint.Enabled = true;
                        }
                        else
                        {
                            cmbComplaint.Enabled = false;
                            MessageBox.Show(
                                "You have no resolved complaints available for feedback.",
                                "Feedback",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }

                cmbComplaint.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load resolved complaints.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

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
                "Select your rating",
                "1 - Very Poor",
                "2 - Poor",
                "3 - Average",
                "4 - Good",
                "5 - Excellent"
            };

            lblRating.Text = ratings[selectedRating];
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbComplaint.SelectedIndex == -1 ||
                cmbComplaint.SelectedValue == null ||
                !cmbComplaint.Enabled)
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
                int complaintDatabaseId = Convert.ToInt32(cmbComplaint.SelectedValue);
                int rating = selectedRating;
                string feedbackText = txtFeedback.Text.Trim();

                string query =
                    "INSERT INTO Feedback " +
                    "(ComplaintID, StudentID, Rating, Comment) " +
                    "SELECT " +
                    "@ComplaintId, " +
                    "s.StudentID, " +
                    "@Rating, " +
                    "@Comment " +
                    "FROM Students s " +
                    "INNER JOIN Complaints c ON c.StudentID = s.StudentID " +
                    "WHERE s.RegistrationNumber = @StudentId " +
                    "AND c.ComplaintID = @ComplaintId " +
                    "AND c.Status = 'Resolved' " +
                    "AND NOT EXISTS (" +
                        "SELECT 1 FROM Feedback f " +
                        "WHERE f.ComplaintID = c.ComplaintID" +
                    ")";

                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ComplaintId", SqlDbType.Int).Value = complaintDatabaseId;
                    cmd.Parameters.Add("@StudentId", SqlDbType.VarChar, 50).Value = currentStudentId.Trim();
                    cmd.Parameters.Add("@Rating", SqlDbType.Int).Value = rating;
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 1000).Value = feedbackText;

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result == 0)
                    {
                        MessageBox.Show(
                            "Feedback could not be saved. " +
                            "The complaint may already have feedback " +
                            "or may no longer be resolved.");

                        LoadResolvedComplaints();
                        return;
                    }
                }

                MessageBox.Show(
                    "Feedback submitted successfully!\n" +
                    "Rating: " + rating + "/5",
                    "Feedback",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtFeedback.Clear();
                selectedRating = 0;
                UpdateStars();
                LoadResolvedComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit feedback.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}