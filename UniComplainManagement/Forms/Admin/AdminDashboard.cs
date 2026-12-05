
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class AdminDashboard : Form
    {
        // Theme Colors
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        public AdminDashboard()
        {
            InitializeComponent();
            BuildDashboard();
        }

        private void OpenForm(Form form)
        {
            form.FormClosed += (s, e) => this.Show();
            form.Show();
            this.Hide();
        }


        private void BuildDashboard()
        {
            // Form Settings
            this.Text = "Admin Dashboard - University Complaint Helpdesk";
            this.Size = new Size(1250, 780);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10);

            // Main Layout
            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 2;
            mainLayout.RowCount = 1;

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 235));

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
            appTitle.Location = new Point(22, 30);
            appTitle.Size = new Size(200, 65);
            sidebar.Controls.Add(appTitle);

            Label subTitle = new Label();
            subTitle.Text = "ADMIN HELPDESK";
            subTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            subTitle.ForeColor = teal;
            subTitle.Location = new Point(25, 105);
            subTitle.AutoSize = true;
            sidebar.Controls.Add(subTitle);

            // Menu Heading
            Label menuTitle = new Label();
            menuTitle.Text = "ADMIN MENU";
            menuTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            menuTitle.ForeColor = Color.LightGray;
            menuTitle.Location = new Point(25, 155);
            menuTitle.AutoSize = true;
            sidebar.Controls.Add(menuTitle);

            // Navigation Buttons
            AddMenuButton(sidebar, "Dashboard", 190, true);
            AddMenuButton(sidebar, "Manage Complaints", 240, false);
            AddMenuButton(sidebar, "Assign Complaints", 290, false);
            AddMenuButton(sidebar, "Manage Students", 340, false);
            AddMenuButton(sidebar, "Manage Staff", 390, false);
            AddMenuButton(sidebar, "Departments", 440, false);
            AddMenuButton(sidebar, "Feedback & Ratings", 490, false);
            AddMenuButton(sidebar, "Notifications", 540, false);
            AddMenuButton(sidebar, "Reports & Analytics", 590, false);
            AddMenuButton(sidebar, "Audit Logs", 640, false);

            // Logout Button
            Button logout = new Button();
            logout.Text = "Logout";
            logout.Size = new Size(195, 42);
            logout.Location = new Point(18, 700);
            logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            logout.BackColor = Color.FromArgb(153, 45, 55);
            logout.ForeColor = Color.White;
            logout.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            logout.FlatStyle = FlatStyle.Flat;
            logout.FlatAppearance.BorderSize = 0;
            logout.Cursor = Cursors.Hand;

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
            dashboardTitle.Text = "Admin Dashboard";
            dashboardTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            dashboardTitle.ForeColor = navy;
            dashboardTitle.Location = new Point(30, 20);
            dashboardTitle.AutoSize = true;
            header.Controls.Add(dashboardTitle);

            Label adminLabel = new Label();
            adminLabel.Text = "Administrator";
            adminLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            adminLabel.ForeColor = gray;
            adminLabel.AutoSize = true;
            header.Controls.Add(adminLabel);

            header.Resize += (s, e) =>
            {
                adminLabel.Location = new Point(
                    header.Width - adminLabel.Width - 30, 27);
            };

            // Dashboard Content
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.AutoScroll = true;
            content.BackColor = background;

            mainPanel.Controls.Add(content);
            mainPanel.Controls.Add(header);

            // Welcome Heading
            Label welcome = new Label();
            welcome.Text = "Welcome, Administrator!";
            welcome.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            welcome.ForeColor = navy;
            welcome.Location = new Point(30, 25);
            welcome.AutoSize = true;
            content.Controls.Add(welcome);

            Label description = new Label();
            description.Text = "Monitor complaints and manage university helpdesk operations.";
            description.Font = new Font("Segoe UI", 10);
            description.ForeColor = gray;
            description.Location = new Point(33, 68);
            description.AutoSize = true;
            content.Controls.Add(description);

            // Statistics Cards
            AddStatCard(content, "Total Complaints", "125",
                Color.FromArgb(35, 110, 180), 30);

            AddStatCard(content, "Pending", "35",
                Color.FromArgb(220, 155, 45), 250);

            AddStatCard(content, "In Progress", "28",
                Color.FromArgb(115, 85, 180), 470);

            AddStatCard(content, "Resolved", "62",
                Color.FromArgb(45, 155, 100), 690);

            // Recent Complaints Heading
            Label recentTitle = new Label();
            recentTitle.Text = "Recent Complaints";
            recentTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            recentTitle.ForeColor = navy;
            recentTitle.Location = new Point(30, 285);
            recentTitle.AutoSize = true;
            content.Controls.Add(recentTitle);

            // Complaints Table
            DataGridView grid = new DataGridView();

            grid.Location = new Point(30, 330);
            grid.Size = new Size(900, 280);

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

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

            grid.RowTemplate.Height = 40;

            // Columns
            grid.Columns.Add("ID", "Complaint ID");
            grid.Columns.Add("Student", "Student Name");
            grid.Columns.Add("Title", "Complaint Title");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Priority", "Priority");
            grid.Columns.Add("Status", "Status");

            // Sample Data
            grid.Rows.Add(
                "CMP-001", "Ali Ahmed", "Internet Not Working",
                "IT Department", "High", "Pending");

            grid.Rows.Add(
                "CMP-002", "Sara Khan", "Fee Correction",
                "Finance", "Medium", "In Progress");

            grid.Rows.Add(
                "CMP-003", "Usman Malik", "Classroom Projector",
                "Administration", "Low", "Resolved");

            grid.Rows.Add(
                "CMP-004", "Ayesha Noor", "Transport Delay",
                "Transport", "Urgent", "Pending");

            // Double Click Event
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    string complaintId =
                        grid.Rows[e.RowIndex].Cells["ID"].Value.ToString();

                    MessageBox.Show(
                        "Selected Complaint: " + complaintId +
                        "\nComplaint details will be available in the next module.",
                        "Complaint Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            };

            content.Controls.Add(grid);

            // Responsive Table
            content.Resize += (s, e) =>
            {
                int rightEdge = Math.Max(
                    950, content.ClientSize.Width - 30);

                grid.Width = rightEdge - 30;
            };
        }

        // Sidebar Navigation
        private void AddMenuButton(
            Panel sidebar, string text, int y, bool active)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(15, y);
            btn.Size = new Size(205, 43);

            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);

            btn.Font = new Font("Segoe UI", 9.5f);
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
                        break;

                    case "Manage Complaints":
                        OpenForm(new ManageComplaints());
                        break;

                    case "Assign Complaints":
                        OpenForm(new AssignComplaints());
                        break;

                    case "Manage Students":
                        OpenForm(new ManageStudents());
                        break;

                    case "Manage Staff":
                        OpenForm(new ManageStaff());
                        break;

                    case "Departments":
                        OpenForm(new ManageDepartments());
                        break;

                    case "Feedback & Ratings":
                        OpenForm(new ManageFeedback());
                        break;

                    case "Notifications":
                        OpenForm(new ManageNotifications());
                        break;

                    case "Reports & Analytics":
                        OpenForm(new Reports());
                        break;
                    
                    case "Audit Logs":
                        OpenForm(new AuditLogs());
                        break;

                    default:
                        MessageBox.Show(
                            text + " module will be developed next.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        break;
                }
            };

            sidebar.Controls.Add(btn);
        }

        // Statistics Card
        private void AddStatCard(
            Panel parent, string title, string value,
            Color accent, int x)
        {
            Panel card = new Panel();

            card.Location = new Point(x, 120);
            card.Size = new Size(200, 130);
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
            number.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            number.ForeColor = accent;

            card.Controls.Add(heading);
            card.Controls.Add(number);

            parent.Controls.Add(card);
        }
    }
}
