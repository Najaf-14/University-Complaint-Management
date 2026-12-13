
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Admin
{
    public partial class AuditLogs : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private TextBox txtSearch;
        private ComboBox cmbFilter;
        private DataGridView grid;
        private Label lblRecordCount;

        private DataTable auditTable;

        public AuditLogs()
        {
            InitializeComponent();
            BuildForm();
            LoadLogs();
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

            txtSearch = new TextBox();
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

            cmbFilter = new ComboBox();
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Location = new Point(330, 150);
            cmbFilter.Size = new Size(220, 32);
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 10);
            mainPanel.Controls.Add(cmbFilter);

            // Refresh button

            Button btnRefresh = CreateButton("Refresh", teal);
            btnRefresh.Location = new Point(575, 148);
            btnRefresh.Size = new Size(110, 36);
            mainPanel.Controls.Add(btnRefresh);

            // Clear filters button

            Button btnClear = CreateButton("Clear Filters", gray);
            btnClear.Location = new Point(700, 148);
            btnClear.Size = new Size(120, 36);
            mainPanel.Controls.Add(btnClear);

            // Table panel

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

            lblRecordCount = new Label();
            lblRecordCount.Text = "Records: 0";
            lblRecordCount.Font = new Font("Segoe UI", 9);
            lblRecordCount.ForeColor = gray;
            lblRecordCount.Location = new Point(850, 20);
            lblRecordCount.Size = new Size(200, 25);
            lblRecordCount.TextAlign = ContentAlignment.MiddleRight;
            tablePanel.Controls.Add(lblRecordCount);

            grid = new DataGridView();
            grid.Name = "gridLogs";
            grid.Location = new Point(20, 60);
            grid.Size = new Size(1060, 315);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
            grid.Columns["LogID"].DataPropertyName = "LogID";
            grid.Columns["LogID"].FillWeight = 45;

            grid.Columns.Add("User", "User");
            grid.Columns["User"].DataPropertyName = "UserName";
            grid.Columns["User"].FillWeight = 90;

            grid.Columns.Add("Role", "Role");
            grid.Columns["Role"].DataPropertyName = "UserRole";
            grid.Columns["Role"].FillWeight = 75;

            grid.Columns.Add("Activity", "Activity");
            grid.Columns["Activity"].DataPropertyName = "Activity";
            grid.Columns["Activity"].FillWeight = 100;

            grid.Columns.Add("Description", "Description");
            grid.Columns["Description"].DataPropertyName = "Description";
            grid.Columns["Description"].FillWeight = 150;

            grid.Columns.Add("Date", "Date & Time");
            grid.Columns["Date"].DataPropertyName = "CreatedAt";
            grid.Columns["Date"].DefaultCellStyle.Format =
                "dd-MMM-yyyy hh:mm tt";
            grid.Columns["Date"].FillWeight = 100;

            tablePanel.Controls.Add(grid);

            // View details button

            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(25, 645);
            btnView.Size = new Size(145, 40);
            mainPanel.Controls.Add(btnView);

            Label note = new Label();
            note.Text = "Audit records are loaded directly from the database.";
            note.Location = new Point(190, 650);
            note.Size = new Size(850, 30);
            note.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            note.ForeColor = gray;
            mainPanel.Controls.Add(note);

            // Events

            txtSearch.TextChanged += (s, e) => ApplyFilters();

            cmbFilter.SelectedIndexChanged += (s, e) => ApplyFilters();

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                LoadLogs();
            };

            btnClear.Click += (s, e) =>
            {
                txtSearch.Clear();

                if (cmbFilter.Items.Count > 0)
                    cmbFilter.SelectedIndex = 0;

                ApplyFilters();
            };

            btnView.Click += (s, e) => ViewDetails();
        }

        // Load audit records from database

        private void LoadLogs()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            LogID,
                            COALESCE(UserName, 'Unknown') AS UserName,
                            COALESCE(UserRole, 'Unknown') AS UserRole,
                            Activity,
                            COALESCE(Description, '') AS Description,
                            CreatedAt
                        FROM AuditLogs
                        ORDER BY CreatedAt DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                    auditTable = new DataTable();
                    adapter.Fill(auditTable);

                    grid.DataSource = auditTable;

                    // Load activity types dynamically

                    cmbFilter.Items.Clear();
                    cmbFilter.Items.Add("All Activities");

                    foreach (DataRow row in auditTable.Rows)
                    {
                        string activity = Convert.ToString(row["Activity"]);

                        if (!cmbFilter.Items.Contains(activity))
                        {
                            cmbFilter.Items.Add(activity);
                        }
                    }

                    cmbFilter.SelectedIndex = 0;

                    ApplyFilters();

                    grid.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load audit logs.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search and activity filter

        private void ApplyFilters()
        {
            if (grid == null || cmbFilter == null)
                return;

            string search = txtSearch.Text.Trim().ToLower();

            string selectedActivity = cmbFilter.SelectedItem == null
                ? "All Activities"
                : cmbFilter.SelectedItem.ToString();

            int visibleRecords = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string rowText =
                    Convert.ToString(row.Cells["LogID"].Value) + " " +
                    Convert.ToString(row.Cells["User"].Value) + " " +
                    Convert.ToString(row.Cells["Role"].Value) + " " +
                    Convert.ToString(row.Cells["Activity"].Value) + " " +
                    Convert.ToString(row.Cells["Description"].Value);

                bool matchesSearch =
                    rowText.ToLower().Contains(search);

                string activity =
                    Convert.ToString(row.Cells["Activity"].Value);

                bool matchesActivity =
                    selectedActivity == "All Activities" ||
                    activity == selectedActivity;

                row.Visible = matchesSearch && matchesActivity;

                if (row.Visible)
                    visibleRecords++;
            }

            lblRecordCount.Text =
                "Records: " + visibleRecords;
        }

        // View selected audit record

        private void ViewDetails()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an activity first.",
                    "No Selection",
                    MessageBoxButtons.OK,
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
                "\nDate & Time: " + row.Cells["Date"].FormattedValue;

            MessageBox.Show(
                details,
                "Activity Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
