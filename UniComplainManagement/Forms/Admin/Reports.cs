
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class Reports : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        public Reports()
        {
            InitializeComponent();
            BuildReports();
        }

        private void BuildReports()
        {
            this.Text = "Reports & Analytics";
            this.Size = new Size(1250, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 9);

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.AutoScroll = true;
            mainPanel.BackColor = background;
            mainPanel.Padding = new Padding(25);
            this.Controls.Add(mainPanel);

            Label heading = new Label();
            heading.Text = "Reports & Analytics";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(25, 20);
            heading.Size = new Size(500, 40);
            mainPanel.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Overview of university complaints and performance";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(28, 65);
            subtitle.Size = new Size(600, 25);
            mainPanel.Controls.Add(subtitle);

            Label sampleLabel = new Label();
            sampleLabel.Text = "Sample report data";
            sampleLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            sampleLabel.ForeColor = Color.FromArgb(180, 100, 30);
            sampleLabel.Location = new Point(950, 35);
            sampleLabel.Size = new Size(180, 25);
            mainPanel.Controls.Add(sampleLabel);

            // Summary Cards

            AddSummaryCard(mainPanel, "Total Complaints",
                "125", "All submitted complaints", 25, 115, navy);

            AddSummaryCard(mainPanel, "Pending",
                "35", "Awaiting action", 295, 115,
                Color.FromArgb(217, 119, 6));

            AddSummaryCard(mainPanel, "In Progress",
                "28", "Currently being handled", 565, 115,
                Color.FromArgb(37, 99, 235));

            AddSummaryCard(mainPanel, "Resolved",
                "62", "Successfully resolved", 835, 115, teal);

            // Complaint Status Panel

            Panel statusPanel = CreatePanel();
            statusPanel.Location = new Point(25, 270);
            statusPanel.Size = new Size(530, 350);
            mainPanel.Controls.Add(statusPanel);

            Label statusHeading = new Label();
            statusHeading.Text = "Complaint Status Overview";
            statusHeading.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            statusHeading.ForeColor = navy;
            statusHeading.Location = new Point(20, 18);
            statusHeading.Size = new Size(400, 30);
            statusPanel.Controls.Add(statusHeading);

            AddStatusRow(statusPanel, "Pending", 35, 125,
                Color.FromArgb(217, 119, 6), 75);

            AddStatusRow(statusPanel, "In Progress", 28, 125,
                Color.FromArgb(37, 99, 235), 145);

            AddStatusRow(statusPanel, "Resolved", 62, 125,
                teal, 215);

            // Department Panel

            Panel departmentPanel = CreatePanel();
            departmentPanel.Location = new Point(575, 270);
            departmentPanel.Size = new Size(555, 350);
            mainPanel.Controls.Add(departmentPanel);

            Label departmentHeading = new Label();
            departmentHeading.Text = "Department-wise Complaints";
            departmentHeading.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            departmentHeading.ForeColor = navy;
            departmentHeading.Location = new Point(20, 18);
            departmentHeading.Size = new Size(450, 30);
            departmentPanel.Controls.Add(departmentHeading);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(20, 65);
            grid.Size = new Size(510, 255);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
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
            grid.RowTemplate.Height = 35;

            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Total", "Total Complaints");

            grid.Rows.Add("IT Department", "35");
            grid.Rows.Add("Finance", "28");
            grid.Rows.Add("Administration", "24");
            grid.Rows.Add("Transport", "20");
            grid.Rows.Add("Hostel", "18");

            departmentPanel.Controls.Add(grid);

            // Footer note

            Label note = new Label();
            note.Text = "Note: These figures are demonstration data. "
                + "Live reports will be available after database integration.";
            note.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            note.ForeColor = gray;
            note.Location = new Point(28, 650);
            note.Size = new Size(900, 30);
            mainPanel.Controls.Add(note);
        }

        private Panel CreatePanel()
        {
            Panel panel = new Panel();
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            return panel;
        }

        private void AddSummaryCard(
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
            titleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            titleLabel.ForeColor = gray;
            titleLabel.Location = new Point(18, 15);
            titleLabel.Size = new Size(210, 25);
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 25, FontStyle.Bold);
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
        }

        private void AddStatusRow(
            Panel parent,
            string status,
            int count,
            int total,
            Color barColor,
            int y)
        {
            Label statusLabel = new Label();
            statusLabel.Text = status;
            statusLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            statusLabel.ForeColor = Color.FromArgb(51, 65, 85);
            statusLabel.Location = new Point(22, y);
            statusLabel.Size = new Size(120, 25);
            parent.Controls.Add(statusLabel);

            Label countLabel = new Label();
            countLabel.Text = count + " complaints";
            countLabel.Font = new Font("Segoe UI", 9);
            countLabel.ForeColor = gray;
            countLabel.Location = new Point(390, y);
            countLabel.Size = new Size(110, 25);
            parent.Controls.Add(countLabel);

            ProgressBar progress = new ProgressBar();
            progress.Location = new Point(22, y + 30);
            progress.Size = new Size(475, 16);
            progress.Maximum = total;
            progress.Value = count;
            progress.Style = ProgressBarStyle.Continuous;
            progress.ForeColor = barColor;
            parent.Controls.Add(progress);
        }
    }
}
