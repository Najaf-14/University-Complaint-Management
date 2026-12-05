
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class AuditLogs : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        public AuditLogs()
        {
            InitializeComponent();
            BuildForm();
        }

        private void BuildForm()
        {
            this.Text = "Audit Logs";
            this.Size = new Size(1250, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 9);

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.AutoScroll = true;
            mainPanel.Padding = new Padding(25);
            mainPanel.BackColor = background;
            this.Controls.Add(mainPanel);

            Label heading = new Label();
            heading.Text = "Audit Logs";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(25, 20);
            heading.Size = new Size(400, 40);
            mainPanel.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Monitor and review activities performed in the system";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(28, 65);
            subtitle.Size = new Size(650, 25);
            mainPanel.Controls.Add(subtitle);

            // Search

            Label searchLabel = new Label();
            searchLabel.Text = "Search Activity";
            searchLabel.Location = new Point(28, 120);
            searchLabel.Size = new Size(150, 25);
            searchLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            searchLabel.ForeColor = navy;
            mainPanel.Controls.Add(searchLabel);

            TextBox txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(28, 150);
            txtSearch.Size = new Size(280, 32);
            txtSearch.Font = new Font("Segoe UI", 10);
            mainPanel.Controls.Add(txtSearch);

            // Activity filter

            Label filterLabel = new Label();
            filterLabel.Text = "Activity Type";
            filterLabel.Location = new Point(330, 120);
            filterLabel.Size = new Size(150, 25);
            filterLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            filterLabel.ForeColor = navy;
            mainPanel.Controls.Add(filterLabel);

            ComboBox cmbFilter = new ComboBox();
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Location = new Point(330, 150);
            cmbFilter.Size = new Size(220, 32);
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 10);

            cmbFilter.Items.AddRange(new object[]
            {
                "All Activities",
                "Complaint Submitted",
                "Complaint Updated",
                "Complaint Assigned",
                "Student Registered",
                "Notification Sent",
                "Department Updated"
            });

            cmbFilter.SelectedIndex = 0;
            mainPanel.Controls.Add(cmbFilter);

            // Refresh button

            Button btnRefresh = CreateButton("Refresh",
                Color.FromArgb(13, 148, 136));

            btnRefresh.Location = new Point(575, 148);
            btnRefresh.Size = new Size(110, 36);
            mainPanel.Controls.Add(btnRefresh);

            // Clear filters button

            Button btnClear = CreateButton("Clear Filters",
                Color.FromArgb(100, 116, 139));

            btnClear.Location = new Point(700, 148);
            btnClear.Size = new Size(120, 36);
            mainPanel.Controls.Add(btnClear);

            // Audit logs table

            Panel tablePanel = new Panel();
            tablePanel.Location = new Point(25, 220);
            tablePanel.Size = new Size(1105, 400);
            tablePanel.BackColor = Color.White;
            tablePanel.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(tablePanel);

            Label tableHeading = new Label();
            tableHeading.Text = "System Activity Records";
            tableHeading.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            tableHeading.ForeColor = navy;
            tableHeading.Location = new Point(20, 15);
            tableHeading.Size = new Size(400, 30);
            tablePanel.Controls.Add(tableHeading);

            DataGridView grid = new DataGridView();
            grid.Name = "gridLogs";
            grid.Location = new Point(20, 60);
            grid.Size = new Size(1060, 315);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = navy;

            grid.RowTemplate.Height = 38;

            grid.Columns.Add("LogID", "Log ID");
            grid.Columns.Add("User", "User");
            grid.Columns.Add("Role", "Role");
            grid.Columns.Add("Activity", "Activity");
            grid.Columns.Add("Description", "Description");
            grid.Columns.Add("Date", "Date & Time");

            grid.Rows.Add("LOG-001", "Ali Ahmed", "Student",
                "Complaint Submitted", "Submitted CMP-001",
                "05-Dec-2026 09:15 AM");

            grid.Rows.Add("LOG-002", "Admin", "Administrator",
                "Complaint Updated", "Updated status of CMP-001",
                "05-Dec-2026 09:30 AM");

            grid.Rows.Add("LOG-003", "Admin", "Administrator",
                "Complaint Assigned", "Assigned CMP-002 to IT Staff",
                "05-Dec-2026 10:00 AM");

            grid.Rows.Add("LOG-004", "Sara Khan", "Student",
                "Complaint Submitted", "Submitted CMP-003",
                "05-Dec-2026 10:20 AM");

            grid.Rows.Add("LOG-005", "Admin", "Administrator",
                "Notification Sent", "Sent announcement to students",
                "05-Dec-2026 11:00 AM");

            grid.Rows.Add("LOG-006", "Admin", "Administrator",
                "Department Updated", "Updated IT Department details",
                "05-Dec-2026 11:30 AM");

            grid.Rows.Add("LOG-007", "Usman Malik", "Student",
                "Complaint Updated", "Added information to CMP-004",
                "05-Dec-2026 12:10 PM");

            tablePanel.Controls.Add(grid);

            // View details button

            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(25, 645);
            btnView.Size = new Size(145, 40);
            mainPanel.Controls.Add(btnView);

            Label note = new Label();
            note.Text = "Note: These are sample audit records. "
                + "Permanent activity tracking requires database integration.";
            note.Location = new Point(190, 650);
            note.Size = new Size(850, 30);
            note.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            note.ForeColor = gray;
            mainPanel.Controls.Add(note);

            // Search and filter functionality

            Action applyFilters = () =>
            {
                string search = txtSearch.Text.Trim().ToLower();
                string filter = cmbFilter.SelectedItem.ToString();

                foreach (DataGridViewRow row in grid.Rows)
                {
                    string rowText = "";

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        rowText += cell.Value.ToString().ToLower() + " ";
                    }

                    bool matchesSearch =
                        rowText.Contains(search);

                    bool matchesFilter =
                        filter == "All Activities" ||
                        row.Cells["Activity"].Value.ToString() == filter;

                    row.Visible = matchesSearch && matchesFilter;
                }
            };

            txtSearch.TextChanged += (s, e) => applyFilters();
            cmbFilter.SelectedIndexChanged += (s, e) => applyFilters();

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbFilter.SelectedIndex = 0;
                MessageBox.Show("Audit records refreshed.",
                    "Refresh", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnClear.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbFilter.SelectedIndex = 0;
            };

            btnView.Click += (s, e) =>
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an activity first.",
                        "No Selection", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = grid.SelectedRows[0];

                string details =
                    "Log ID: " + row.Cells["LogID"].Value +
                    "\nUser: " + row.Cells["User"].Value +
                    "\nRole: " + row.Cells["Role"].Value +
                    "\nActivity: " + row.Cells["Activity"].Value +
                    "\nDescription: " + row.Cells["Description"].Value +
                    "\nDate & Time: " + row.Cells["Date"].Value;

                MessageBox.Show(details, "Activity Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
        }

        private Button CreateButton(string text, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }
    }
}
