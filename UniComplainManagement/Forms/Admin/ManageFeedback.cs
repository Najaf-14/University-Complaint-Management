
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageFeedback : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbRating;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageFeedback()
        {
            InitializeComponent();
            BuildForm();
            LoadFeedback();
        }

        // Build Form
        private void BuildForm()
        {
            this.Text = "Manage Feedback";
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
            heading.Text = "Manage Feedback & Ratings";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = CreateButton("Back to Dashboard", navy);
            btnBack.Location = new Point(990, 18);
            btnBack.Size = new Size(170, 38);
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Search and Filter Panel
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(25, 100);
            filterPanel.Size = new Size(1135, 105);
            filterPanel.BackColor = Color.White;
            this.Controls.Add(filterPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Search Feedback";
            lblSearch.Location = new Point(20, 12);
            lblSearch.AutoSize = true;
            filterPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 40);
            txtSearch.Size = new Size(350, 30);
            filterPanel.Controls.Add(txtSearch);

            Label lblRating = new Label();
            lblRating.Text = "Rating";
            lblRating.Location = new Point(410, 12);
            lblRating.AutoSize = true;
            filterPanel.Controls.Add(lblRating);

            cmbRating = new ComboBox();
            cmbRating.Location = new Point(410, 40);
            cmbRating.Size = new Size(180, 30);
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbRating.Items.AddRange(new object[]
            {
                "All",
                "5 Stars",
                "4 Stars",
                "3 Stars",
                "2 Stars",
                "1 Star"
            });

            cmbRating.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbRating);

            Button btnSearch = CreateButton("Search", teal);
            btnSearch.Location = new Point(620, 38);
            btnSearch.Size = new Size(110, 35);
            btnSearch.Click += (s, e) => ApplyFilters();
            filterPanel.Controls.Add(btnSearch);

            Button btnReset = CreateButton(
                "Reset", Color.FromArgb(100, 116, 139));

            btnReset.Location = new Point(745, 38);
            btnReset.Size = new Size(100, 35);
            btnReset.Click += (s, e) => ResetFilters();
            filterPanel.Controls.Add(btnReset);

            // Feedback Grid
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

            grid.Columns.Add("FeedbackID", "Feedback ID");
            grid.Columns.Add("ComplaintID", "Complaint ID");
            grid.Columns.Add("Student", "Student Name");
            grid.Columns.Add("Rating", "Rating");
            grid.Columns.Add("Comment", "Comment");
            grid.Columns.Add("Date", "Date");

            this.Controls.Add(grid);

            // View Feedback
            Button btnView = CreateButton("View Feedback", navy);
            btnView.Location = new Point(25, 640);
            btnView.Size = new Size(150, 40);
            btnView.Click += (s, e) => ViewFeedback();
            this.Controls.Add(btnView);

            // Delete Feedback
            Button btnDelete = CreateButton(
                "Delete Feedback", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(190, 640);
            btnDelete.Size = new Size(160, 40);
            btnDelete.Click += (s, e) => DeleteFeedback();
            this.Controls.Add(btnDelete);
        }

        // Button Design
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

        // Load Feedback from Database
        private void LoadFeedback()
        {
            grid.Rows.Clear();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            f.FeedbackID,
                            f.ComplaintID,
                            s.FullName,
                            f.Rating,
                            f.Comment,
                            CONVERT(VARCHAR(11), f.SubmittedAt, 106) AS FeedbackDate
                        FROM Feedback f
                        INNER JOIN Students s
                            ON f.StudentID = s.StudentID
                        INNER JOIN Complaints c
                            ON f.ComplaintID = c.ComplaintID
                        ORDER BY f.SubmittedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grid.Rows.Add(
                                reader["FeedbackID"].ToString(),
                                reader["ComplaintID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["Rating"].ToString(),
                                reader["Comment"] == DBNull.Value
                                    ? ""
                                    : reader["Comment"].ToString(),
                                reader["FeedbackDate"].ToString()
                            );
                        }
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading feedback:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search and Rating Filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string rating = cmbRating.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string feedbackID =
                    Convert.ToString(row.Cells["FeedbackID"].Value).ToLower();

                string complaintID =
                    Convert.ToString(row.Cells["ComplaintID"].Value).ToLower();

                string student =
                    Convert.ToString(row.Cells["Student"].Value).ToLower();

                string comment =
                    Convert.ToString(row.Cells["Comment"].Value).ToLower();

                string rowRating =
                    Convert.ToString(row.Cells["Rating"].Value);

                bool matchesSearch =
                    feedbackID.Contains(search) ||
                    complaintID.Contains(search) ||
                    student.Contains(search) ||
                    comment.Contains(search);

                bool matchesRating =
                    rating == "All" ||
                    rowRating == rating.Replace(" Stars", "")
                        .Replace(" Star", "");

                row.Visible = matchesSearch && matchesRating;
            }
        }

        // Reset Filters
        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbRating.SelectedIndex = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Visible = true;
            }
        }

        // View Feedback Details
        private void ViewFeedback()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select feedback first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string details =
                "Feedback ID: " + row.Cells["FeedbackID"].Value +
                "\nComplaint ID: " + row.Cells["ComplaintID"].Value +
                "\nStudent: " + row.Cells["Student"].Value +
                "\nRating: " + row.Cells["Rating"].Value + " / 5" +
                "\nDate: " + row.Cells["Date"].Value +
                "\n\nComment:\n" + row.Cells["Comment"].Value;

            MessageBox.Show(
                details,
                "Feedback Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Delete Feedback from Database
        private void DeleteFeedback()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select feedback first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string feedbackID =
                row.Cells["FeedbackID"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this feedback?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "DELETE FROM Feedback WHERE FeedbackID = " +
                        feedbackID;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Feedback deleted successfully.");

                            LoadFeedback();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Feedback record was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting feedback:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
