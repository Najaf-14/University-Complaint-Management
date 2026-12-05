
using System;
using System.Drawing;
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

            Button btnReset = CreateButton("Reset", Color.FromArgb(100, 116, 139));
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
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

            // Action buttons
            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(25, 640);
            btnView.Size = new Size(140, 40);
            btnView.Click += (s, e) => ViewComplaint();
            this.Controls.Add(btnView);

            Button btnUpdate = CreateButton("Update Status", teal);
            btnUpdate.Location = new Point(180, 640);
            btnUpdate.Size = new Size(150, 40);
            btnUpdate.Click += (s, e) => UpdateStatus();
            this.Controls.Add(btnUpdate);


            Button btnAssign = CreateButton("Assign Complaint",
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

                string complaintId = row.Cells["ID"].Value.ToString();
                string complaintTitle = row.Cells["Title"].Value.ToString();

                AssignComplaints assignForm =
                    new AssignComplaints(complaintId, complaintTitle);

                assignForm.ShowDialog();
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

        private void LoadComplaints()
        {
            grid.Rows.Clear();

            grid.Rows.Add("CMP-001", "Ali Ahmed",
                "Internet Not Working", "IT Department",
                "High", "Pending", "20-Nov-2026");

            grid.Rows.Add("CMP-002", "Sara Khan",
                "Fee Correction", "Finance",
                "Medium", "In Progress", "19-Nov-2026");

            grid.Rows.Add("CMP-003", "Usman Malik",
                "Classroom Projector", "Administration",
                "Low", "Resolved", "18-Nov-2026");

            grid.Rows.Add("CMP-004", "Ayesha Noor",
                "Transport Delay", "Transport",
                "Urgent", "Pending", "17-Nov-2026");

            grid.Rows.Add("CMP-005", "Hassan Ali",
                "Library Internet Issue", "Library",
                "High", "Rejected", "16-Nov-2026");

            grid.Rows.Add("CMP-006", "Fatima Noor",
                "Hostel Water Problem", "Hostel",
                "Urgent", "In Progress", "15-Nov-2026");
        }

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
        }

        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 0;
            ApplyFilters();
        }


        private void ViewComplaint()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            ComplaintDetailsAdmin details = new ComplaintDetailsAdmin(
                row.Cells["ID"].Value.ToString(),
                row.Cells["Student"].Value.ToString(),
                row.Cells["Title"].Value.ToString(),
                row.Cells["Department"].Value.ToString(),
                row.Cells["Priority"].Value.ToString(),
                row.Cells["Status"].Value.ToString(),
                row.Cells["Date"].Value.ToString()
            );

            details.ShowDialog();
        }


        private void UpdateStatus()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string currentStatus = row.Cells["Status"].Value.ToString();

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

                Button cancel = CreateButton("Cancel",
                    Color.FromArgb(100, 116, 139));
                cancel.Location = new Point(160, 95);
                cancel.Size = new Size(120, 35);
                cancel.DialogResult = DialogResult.Cancel;
                dialog.Controls.Add(cancel);

                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (statusBox.SelectedItem != null)
                    {
                        row.Cells["Status"].Value =
                            statusBox.SelectedItem.ToString();

                        MessageBox.Show(
                            "Complaint status updated successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ApplyFilters();
                    }
                }
            }
        }
    }
}
