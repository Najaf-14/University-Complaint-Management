
using System;
using System.Drawing;
using System.Windows.Forms;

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

            // Search and filter panel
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

            // Feedback table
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

        // Button design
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

        // Load sample feedback
        private void LoadFeedback()
        {
            grid.Rows.Clear();

            grid.Rows.Add(
                "FDB-001", "CMP-003", "Usman Malik",
                "5", "The issue was resolved quickly.", "22-Nov-2026");

            grid.Rows.Add(
                "FDB-002", "CMP-005", "Ali Ahmed",
                "4", "Good response from the support team.", "23-Nov-2026");

            grid.Rows.Add(
                "FDB-003", "CMP-006", "Sara Khan",
                "3", "The issue took some time to resolve.", "24-Nov-2026");

            grid.Rows.Add(
                "FDB-004", "CMP-007", "Hassan Ali",
                "2", "Communication could be improved.", "25-Nov-2026");

            grid.Rows.Add(
                "FDB-005", "CMP-008", "Ayesha Noor",
                "5", "Very helpful staff and quick service.", "26-Nov-2026");
        }

        // Search and rating filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string rating = cmbRating.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string feedbackID =
                    row.Cells["FeedbackID"].Value.ToString().ToLower();

                string complaintID =
                    row.Cells["ComplaintID"].Value.ToString().ToLower();

                string student =
                    row.Cells["Student"].Value.ToString().ToLower();

                string comment =
                    row.Cells["Comment"].Value.ToString().ToLower();

                string rowRating =
                    row.Cells["Rating"].Value.ToString();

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

        // Reset filters
        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbRating.SelectedIndex = 0;
            ApplyFilters();
        }

        // View feedback details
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

        // Delete feedback
        private void DeleteFeedback()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select feedback first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this feedback?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                grid.Rows.RemoveAt(grid.SelectedRows[0].Index);

                MessageBox.Show("Feedback deleted successfully.");
            }
        }
    }
}
