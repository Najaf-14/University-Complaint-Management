
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Admin
{
    public partial class Reports : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private Label lblTotal;
        private Label lblPending;
        private Label lblInProgress;
        private Label lblResolved;

        private Panel statusPanel;
        private DataGridView departmentGrid;

        private Label lblPendingCount;
        private Label lblInProgressCount;
        private Label lblResolvedCount;
        private Label lblRejectedCount;

        private ProgressBar progressPending;
        private ProgressBar progressInProgress;
        private ProgressBar progressResolved;
        private ProgressBar progressRejected;

        public Reports()
        {
            InitializeComponent();

            BuildReports();

            LoadReports();
        }

        // Build Reports UI
        private void BuildReports()
        {
            this.Text = "Reports & Analytics";
            this.Size = new Size(1250, 780);
            this.MinimumSize = new Size(1050, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 9);

            // Main Panel
            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.AutoScroll = true;
            mainPanel.BackColor = background;
            mainPanel.Padding = new Padding(25);

            this.Controls.Add(mainPanel);

            // Heading
            Label heading = new Label();
            heading.Text = "Reports & Analytics";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(25, 20);
            heading.Size = new Size(500, 40);

            mainPanel.Controls.Add(heading);

            // Subtitle
            Label subtitle = new Label();
            subtitle.Text =
                "Overview of university complaints and performance";

            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(28, 65);
            subtitle.Size = new Size(600, 25);

            mainPanel.Controls.Add(subtitle);

            // Refresh Button
            Button btnRefresh = CreateButton("Refresh Reports", teal);
            btnRefresh.Location = new Point(950, 30);
            btnRefresh.Size = new Size(170, 38);
            btnRefresh.Click += (s, e) => LoadReports();

            mainPanel.Controls.Add(btnRefresh);

            // Summary Cards
            lblTotal = AddSummaryCard(
                mainPanel,
                "Total Complaints",
                "0",
                "All submitted complaints",
                25,
                115,
                navy);

            lblPending = AddSummaryCard(
                mainPanel,
                "Pending",
                "0",
                "Awaiting action",
                295,
                115,
                Color.FromArgb(217, 119, 6));

            lblInProgress = AddSummaryCard(
                mainPanel,
                "In Progress",
                "0",
                "Currently being handled",
                565,
                115,
                Color.FromArgb(37, 99, 235));

            lblResolved = AddSummaryCard(
                mainPanel,
                "Resolved",
                "0",
                "Successfully resolved",
                835,
                115,
                teal);

            // Complaint Status Panel
            statusPanel = CreatePanel();
            statusPanel.Location = new Point(25, 270);
            statusPanel.Size = new Size(530, 350);

            mainPanel.Controls.Add(statusPanel);

            Label statusHeading = new Label();
            statusHeading.Text = "Complaint Status Overview";
            statusHeading.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            statusHeading.ForeColor = navy;
            statusHeading.Location = new Point(20, 18);
            statusHeading.Size = new Size(400, 30);

            statusPanel.Controls.Add(statusHeading);

            // Status Rows
            lblPendingCount = AddStatusRow(
                statusPanel,
                "Pending",
                0,
                Color.FromArgb(217, 119, 6),
                75,
                out progressPending);

            lblInProgressCount = AddStatusRow(
                statusPanel,
                "In Progress",
                0,
                Color.FromArgb(37, 99, 235),
                140,
                out progressInProgress);

            lblResolvedCount = AddStatusRow(
                statusPanel,
                "Resolved",
                0,
                teal,
                205,
                out progressResolved);

            lblRejectedCount = AddStatusRow(
                statusPanel,
                "Rejected",
                0,
                Color.FromArgb(153, 45, 55),
                270,
                out progressRejected);

            // Department Panel
            Panel departmentPanel = CreatePanel();
            departmentPanel.Location = new Point(575, 270);
            departmentPanel.Size = new Size(555, 350);

            mainPanel.Controls.Add(departmentPanel);

            Label departmentHeading = new Label();
            departmentHeading.Text = "Department-wise Complaints";
            departmentHeading.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            departmentHeading.ForeColor = navy;
            departmentHeading.Location = new Point(20, 18);
            departmentHeading.Size = new Size(450, 30);

            departmentPanel.Controls.Add(departmentHeading);

            // Department Grid
            departmentGrid = new DataGridView();

            departmentGrid.Location = new Point(20, 65);
            departmentGrid.Size = new Size(510, 255);

            departmentGrid.BackgroundColor = Color.White;
            departmentGrid.BorderStyle = BorderStyle.None;

            departmentGrid.AllowUserToAddRows = false;
            departmentGrid.AllowUserToDeleteRows = false;
            departmentGrid.ReadOnly = true;

            departmentGrid.RowHeadersVisible = false;

            departmentGrid.AutoGenerateColumns = false;

            departmentGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            departmentGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            departmentGrid.MultiSelect = false;

            departmentGrid.EnableHeadersVisualStyles = false;

            departmentGrid.ColumnHeadersDefaultCellStyle.BackColor =
                navy;

            departmentGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            departmentGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            departmentGrid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            departmentGrid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            departmentGrid.DefaultCellStyle.SelectionForeColor =
                navy;

            departmentGrid.RowTemplate.Height = 35;

            departmentGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Department",
                    HeaderText = "Department",
                    DataPropertyName = "DepartmentName"
                });

            departmentGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Total",
                    HeaderText = "Total Complaints",
                    DataPropertyName = "TotalComplaints"
                });

            departmentPanel.Controls.Add(departmentGrid);

            // Footer
            Label note = new Label();

            note.Text =
                "Reports are generated using live database records.";

            note.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            note.ForeColor = gray;
            note.Location = new Point(28, 650);
            note.Size = new Size(900, 30);

            mainPanel.Controls.Add(note);
        }

        // Load All Reports
        private void LoadReports()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    LoadSummary(con);

                    LoadStatusOverview(con);

                    LoadDepartmentReports(con);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load reports.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Load Summary Cards
        private void LoadSummary(SqlConnection con)
        {
            string query =
                "SELECT " +

                "COUNT(*) AS TotalComplaints, " +

                "COALESCE(SUM(CASE " +
                "WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0) " +
                "AS PendingComplaints, " +

                "COALESCE(SUM(CASE " +
                "WHEN Status = 'In Progress' THEN 1 ELSE 0 END), 0) " +
                "AS InProgressComplaints, " +

                "COALESCE(SUM(CASE " +
                "WHEN Status = 'Resolved' THEN 1 ELSE 0 END), 0) " +
                "AS ResolvedComplaints " +

                "FROM Complaints";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotal.Text =
                            reader["TotalComplaints"].ToString();

                        lblPending.Text =
                            reader["PendingComplaints"].ToString();

                        lblInProgress.Text =
                            reader["InProgressComplaints"].ToString();

                        lblResolved.Text =
                            reader["ResolvedComplaints"].ToString();
                    }
                }
            }
        }

        // Load Complaint Status Overview
        private void LoadStatusOverview(SqlConnection con)
        {
            string query =
                "SELECT " +

                "COALESCE(SUM(CASE WHEN Status = 'Pending' " +
                "THEN 1 ELSE 0 END), 0) AS PendingCount, " +

                "COALESCE(SUM(CASE WHEN Status = 'In Progress' " +
                "THEN 1 ELSE 0 END), 0) AS InProgressCount, " +

                "COALESCE(SUM(CASE WHEN Status = 'Resolved' " +
                "THEN 1 ELSE 0 END), 0) AS ResolvedCount, " +

                "COALESCE(SUM(CASE WHEN Status = 'Rejected' " +
                "THEN 1 ELSE 0 END), 0) AS RejectedCount " +

                "FROM Complaints";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int pending = Convert.ToInt32(
                            reader["PendingCount"]);

                        int inProgress = Convert.ToInt32(
                            reader["InProgressCount"]);

                        int resolved = Convert.ToInt32(
                            reader["ResolvedCount"]);

                        int rejected = Convert.ToInt32(
                            reader["RejectedCount"]);

                        int total =
                            pending + inProgress + resolved + rejected;

                        UpdateStatusRow(
                            lblPendingCount,
                            progressPending,
                            pending,
                            total);

                        UpdateStatusRow(
                            lblInProgressCount,
                            progressInProgress,
                            inProgress,
                            total);

                        UpdateStatusRow(
                            lblResolvedCount,
                            progressResolved,
                            resolved,
                            total);

                        UpdateStatusRow(
                            lblRejectedCount,
                            progressRejected,
                            rejected,
                            total);
                    }
                }
            }
        }

        // Update Status Row
        private void UpdateStatusRow(
            Label countLabel,
            ProgressBar progress,
            int count,
            int total)
        {
            countLabel.Text = count + " complaints";

            progress.Maximum = Math.Max(total, 1);
            progress.Value = Math.Min(count, progress.Maximum);
        }

        // Load Department-wise Reports
        private void LoadDepartmentReports(SqlConnection con)
        {
            string query =
                "SELECT " +

                "COALESCE(d.DepartmentName, 'Not Assigned') " +
                "AS DepartmentName, " +

                "COUNT(c.ComplaintID) AS TotalComplaints " +

                "FROM Complaints c " +

                "LEFT JOIN Departments d " +
                "ON c.DepartmentID = d.DepartmentID " +

                "GROUP BY d.DepartmentID, d.DepartmentName " +

                "ORDER BY TotalComplaints DESC";

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                departmentGrid.DataSource = dt;
            }
        }

        // Create White Panel
        private Panel CreatePanel()
        {
            Panel panel = new Panel();

            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;

            return panel;
        }

        // Create Button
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

        // Summary Card
        private Label AddSummaryCard(
            Panel parent,
            string title,
            string value,
            string description,
            int x,
            int y,
            Color accent)
        {
            Panel card = CreatePanel();

            card.Location = new Point(x, y);
            card.Size = new Size(245, 130);

            parent.Controls.Add(card);

            Panel accentBar = new Panel();

            accentBar.BackColor = accent;
            accentBar.Location = new Point(0, 0);
            accentBar.Size = new Size(5, 130);

            card.Controls.Add(accentBar);

            Label titleLabel = new Label();

            titleLabel.Text = title;
            titleLabel.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            titleLabel.ForeColor = gray;
            titleLabel.Location = new Point(18, 15);
            titleLabel.Size = new Size(210, 25);

            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();

            valueLabel.Text = value;
            valueLabel.Font =
                new Font("Segoe UI", 25, FontStyle.Bold);

            valueLabel.ForeColor = navy;
            valueLabel.Location = new Point(18, 42);
            valueLabel.Size = new Size(210, 42);

            card.Controls.Add(valueLabel);

            Label descriptionLabel = new Label();

            descriptionLabel.Text = description;
            descriptionLabel.Font = new Font("Segoe UI", 8);
            descriptionLabel.ForeColor = gray;
            descriptionLabel.Location = new Point(20, 92);
            descriptionLabel.Size = new Size(210, 22);

            card.Controls.Add(descriptionLabel);

            return valueLabel;
        }

        // Status Row
        private Label AddStatusRow(
            Panel parent,
            string status,
            int count,
            Color barColor,
            int y,
            out ProgressBar progress)
        {
            Label statusLabel = new Label();

            statusLabel.Text = status;
            statusLabel.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            statusLabel.ForeColor =
                Color.FromArgb(51, 65, 85);

            statusLabel.Location = new Point(22, y);
            statusLabel.Size = new Size(150, 25);

            parent.Controls.Add(statusLabel);

            Label countLabel = new Label();

            countLabel.Text = count + " complaints";
            countLabel.Font = new Font("Segoe UI", 9);
            countLabel.ForeColor = gray;
            countLabel.Location = new Point(390, y);
            countLabel.Size = new Size(110, 25);

            parent.Controls.Add(countLabel);

            progress = new ProgressBar();

            progress.Location = new Point(22, y + 30);
            progress.Size = new Size(475, 16);

            progress.Maximum = 1;
            progress.Value = 0;

            progress.Style = ProgressBarStyle.Continuous;
            progress.ForeColor = barColor;

            parent.Controls.Add(progress);

            return countLabel;
        }
    }
}
