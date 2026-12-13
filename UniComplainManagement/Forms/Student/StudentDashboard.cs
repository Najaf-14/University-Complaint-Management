
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Student
{
    public partial class StudentDashboard : Form
    {
        private string currentStudentId;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private Label lblTotal;
        private Label lblPending;
        private Label lblInProgress;
        private Label lblResolved;

        private DataGridView grid;

        public StudentDashboard() : this("Student")
        {
        }

        public StudentDashboard(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildDashboard();

            LoadDashboardData();
        }

        private void BuildDashboard()
        {
            this.Text = "University Complaint & HelpDesk";
            this.Size = new Size(1200, 750);
            this.MinimumSize = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10);

            // Main Layout
            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 2;
            mainLayout.RowCount = 1;

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 230));

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            this.Controls.Add(mainLayout);

            // Sidebar
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = navy;

            mainLayout.Controls.Add(sidebar, 0, 0);

            // Main Content
            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = background;

            mainLayout.Controls.Add(mainPanel, 1, 0);

            // Sidebar Title
            Label appTitle = new Label();
            appTitle.Text = "UNIVERSITY\nCOMPLAINT";
            appTitle.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            appTitle.ForeColor = Color.White;
            appTitle.Location = new Point(25, 35);
            appTitle.Size = new Size(195, 65);
            sidebar.Controls.Add(appTitle);

            Label subTitle = new Label();
            subTitle.Text = "HELPDESK";
            subTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            subTitle.ForeColor = teal;
            subTitle.Location = new Point(25, 105);
            subTitle.AutoSize = true;
            sidebar.Controls.Add(subTitle);

            // Menu Heading
            Label menuTitle = new Label();
            menuTitle.Text = "MAIN MENU";
            menuTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            menuTitle.ForeColor = Color.LightGray;
            menuTitle.Location = new Point(25, 165);
            menuTitle.AutoSize = true;
            sidebar.Controls.Add(menuTitle);

            // Navigation
            AddMenuButton(sidebar, "Dashboard", 205, true);
            AddMenuButton(sidebar, "Submit Complaint", 260, false);
            AddMenuButton(sidebar, "My Complaints", 315, false);
            AddMenuButton(sidebar, "Notifications", 370, false);
            AddMenuButton(sidebar, "Feedback & Rating", 425, false);
            AddMenuButton(sidebar, "Complaint History", 480, false);
            AddMenuButton(sidebar, "My Profile", 535, false);

            // Logout
            Button logout = new Button();
            logout.Text = "Logout";
            logout.Size = new Size(190, 45);
            logout.Location = new Point(20, 590);
            logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            logout.BackColor = Color.FromArgb(153, 45, 55);
            logout.ForeColor = Color.White;
            logout.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            logout.FlatStyle = FlatStyle.Flat;
            logout.FlatAppearance.BorderSize = 0;
            logout.Cursor = Cursors.Hand;

            logout.MouseEnter += (s, e) =>
            {
                logout.BackColor = Color.FromArgb(180, 55, 65);
            };

            logout.MouseLeave += (s, e) =>
            {
                logout.BackColor = Color.FromArgb(153, 45, 55);
            };

            logout.Click += (s, e) =>
            {
                this.Close();
            };

            sidebar.Controls.Add(logout);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = Color.White;

            Label dashboardTitle = new Label();
            dashboardTitle.Text = "Student Dashboard";
            dashboardTitle.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            dashboardTitle.ForeColor = navy;
            dashboardTitle.Location = new Point(30, 20);
            dashboardTitle.AutoSize = true;
            header.Controls.Add(dashboardTitle);

            Label studentId = new Label();
            studentId.Text = "Student ID: " + currentStudentId;
            studentId.Font = new Font("Segoe UI", 9.5f);
            studentId.ForeColor = gray;
            studentId.AutoSize = true;
            header.Controls.Add(studentId);

            header.Resize += (s, e) =>
            {
                studentId.Location = new Point(
                    header.Width - studentId.Width - 30, 27);
            };

            // Dashboard Content
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.AutoScroll = true;
            content.BackColor = background;

            // Add content first, header second
            mainPanel.Controls.Add(content);
            mainPanel.Controls.Add(header);

            // Welcome Heading
            Label welcome = new Label();
            welcome.Text = "Welcome Back!";
            welcome.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            welcome.ForeColor = navy;
            welcome.Location = new Point(30, 25);
            welcome.AutoSize = true;
            content.Controls.Add(welcome);

            Label description = new Label();
            description.Text = "Manage your complaints and track their progress.";
            description.Font = new Font("Segoe UI", 10);
            description.ForeColor = gray;
            description.Location = new Point(33, 68);
            description.AutoSize = true;
            content.Controls.Add(description);

            // Submit Complaint Button
            Button submit = new Button();
            submit.Text = "+ Submit Complaint";
            submit.Size = new Size(190, 42);
            submit.Location = new Point(690, 32);

            submit.BackColor = teal;
            submit.ForeColor = Color.White;
            submit.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            submit.FlatStyle = FlatStyle.Flat;
            submit.FlatAppearance.BorderSize = 0;
            submit.Cursor = Cursors.Hand;

            submit.Click += (s, e) =>
            {
                OpenForm(new SubmitComplaint(currentStudentId));
            };

            content.Controls.Add(submit);

            // Statistics Cards
            lblTotal = AddStatCard(
                content, "Total Complaints", "0",
                Color.FromArgb(35, 110, 180), 30);

            lblPending = AddStatCard(
                content, "Pending", "0",
                Color.FromArgb(220, 155, 45), 245);

            lblInProgress = AddStatCard(
                content, "In Progress", "0",
                Color.FromArgb(115, 85, 180), 460);

            lblResolved = AddStatCard(
                content, "Resolved", "0",
                Color.FromArgb(45, 155, 100), 675);

            // Recent Complaints Heading
            Label recentTitle = new Label();
            recentTitle.Text = "Recent Complaints";
            recentTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            recentTitle.ForeColor = navy;
            recentTitle.Location = new Point(30, 285);
            recentTitle.AutoSize = true;
            content.Controls.Add(recentTitle);

            // Complaints Grid
            grid = new DataGridView();

            grid.Location = new Point(30, 330);
            grid.Size = new Size(850, 250);

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoGenerateColumns = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(230, 238, 247);

            grid.ColumnHeadersDefaultCellStyle.ForeColor = navy;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(222, 245, 241);

            grid.DefaultCellStyle.SelectionForeColor = navy;

            grid.RowTemplate.Height = 38;

            // Grid Columns
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "Complaint ID",
                DataPropertyName = "ComplaintCode"
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "Complaint Title",
                DataPropertyName = "Title"
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Category",
                DataPropertyName = "Category"
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Date",
                HeaderText = "Date",
                DataPropertyName = "ComplaintDate"
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                DataPropertyName = "Status"
            });

            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = grid.Rows[e.RowIndex];

                    string id = Convert.ToString(
                        row.Cells["ID"].Value);

                    string title = Convert.ToString(
                        row.Cells["Title"].Value);

                    string category = Convert.ToString(
                        row.Cells["Category"].Value);

                    string date = Convert.ToString(
                        row.Cells["Date"].Value);

                    string status = Convert.ToString(
                        row.Cells["Status"].Value);

                    OpenForm(new ComplaintDetails(
                        id, title, category, date, status));
                }
            };

            content.Controls.Add(grid);

            // Responsive Alignment
            content.Resize += (s, e) =>
            {
                int rightEdge = Math.Max(
                    880, content.ClientSize.Width - 30);

                submit.Location = new Point(
                    rightEdge - submit.Width, 32);

                grid.Width = rightEdge - 30;
            };
        }

        // Load Real Dashboard Data
        private void LoadDashboardData()
        {
            if (string.IsNullOrWhiteSpace(currentStudentId) ||
                currentStudentId == "Student")
            {
                return;
            }

            try
            {
                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Load Statistics
                    string statsQuery =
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

                        "FROM Complaints " +
                        "WHERE StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" +
                        safeStudentId + "')";

                    using (SqlCommand cmd =
                        new SqlCommand(statsQuery, con))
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

                    // Load Recent Complaints
                    string complaintsQuery =
                        "SELECT TOP 10 " +
                        "ComplaintCode, Title, Category, " +
                        "CONVERT(VARCHAR(11), SubmittedAt, 106) " +
                        "AS ComplaintDate, Status " +
                        "FROM Complaints " +
                        "WHERE StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" +
                        safeStudentId + "') " +
                        "ORDER BY SubmittedAt DESC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(complaintsQuery, con))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        grid.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard data.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Open Child Forms
        private void OpenForm(Form form)
        {
            form.FormClosed += (s, e) =>
            {
                this.Show();
                LoadDashboardData();
            };

            form.Show();
            this.Hide();
        }

        // Navigation Button
        private void AddMenuButton(
            Panel sidebar, string text, int y, bool active)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(15, y);
            btn.Size = new Size(200, 45);

            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);

            btn.Font = new Font("Segoe UI", 10);
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            btn.BackColor = active ? teal : navy;

            if (!active)
            {
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = Color.FromArgb(35, 75, 115);
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = navy;
                };
            }

            btn.Click += (s, e) =>
            {
                switch (text)
                {
                    case "Dashboard":
                        return;

                    case "Submit Complaint":
                        OpenForm(new SubmitComplaint(currentStudentId));
                        break;

                    case "My Complaints":
                        OpenForm(new MyComplaints(currentStudentId));
                        break;

                    case "Feedback & Rating":
                        OpenForm(new FeedbackRating(currentStudentId));
                        break;

                    case "Complaint History":
                        OpenForm(new ComplaintHistory(currentStudentId));
                        break;

                    case "Notifications":
                        OpenForm(new Notifications(currentStudentId));
                        break;

                    case "My Profile":
                        OpenForm(new StudentProfile(currentStudentId));
                        break;
                }
            };

            sidebar.Controls.Add(btn);
        }

        // Statistics Card
        private Label AddStatCard(
            Panel parent, string title, string value,
            Color accent, int x)
        {
            Panel card = new Panel();

            card.Location = new Point(x, 120);
            card.Size = new Size(195, 130);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label heading = new Label();
            heading.Text = title;
            heading.Location = new Point(15, 20);
            heading.AutoSize = true;
            heading.ForeColor = gray;

            Label number = new Label();
            number.Text = value;
            number.Location = new Point(15, 55);
            number.AutoSize = true;
            number.Font = new Font("Segoe UI", 27, FontStyle.Bold);
            number.ForeColor = accent;

            card.Controls.Add(heading);
            card.Controls.Add(number);

            parent.Controls.Add(card);

            return number;
        }
    }
}
