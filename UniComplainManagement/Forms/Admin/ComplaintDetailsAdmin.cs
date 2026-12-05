
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ComplaintDetailsAdmin : Form
    {
        private string complaintId;
        private string student;
        private string title;
        private string department;
        private string priority;
        private string status;
        private string date;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ComplaintDetailsAdmin(
            string id,
            string studentName,
            string complaintTitle,
            string complaintDepartment,
            string complaintPriority,
            string complaintStatus,
            string complaintDate)
        {
            InitializeComponent();

            complaintId = id;
            student = studentName;
            title = complaintTitle;
            department = complaintDepartment;
            priority = complaintPriority;
            status = complaintStatus;
            date = complaintDate;

            BuildForm();
        }

        private void BuildForm()
        {
            this.Text = "Complaint Details";
            this.Size = new Size(1050, 720);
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
            heading.Text = "Complaint Details";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = CreateButton("Back", navy);
            btnBack.Location = new Point(875, 18);
            btnBack.Size = new Size(120, 38);
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Main information panel
            Panel infoPanel = new Panel();
            infoPanel.Location = new Point(30, 105);
            infoPanel.Size = new Size(960, 370);
            infoPanel.BackColor = Color.White;
            infoPanel.Padding = new Padding(20);
            this.Controls.Add(infoPanel);

            Label sectionTitle = new Label();
            sectionTitle.Text = "Complaint Information";
            sectionTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            sectionTitle.ForeColor = navy;
            sectionTitle.Location = new Point(25, 20);
            sectionTitle.AutoSize = true;
            infoPanel.Controls.Add(sectionTitle);

            AddInfo(infoPanel, "Complaint ID", complaintId, 30, 80);
            AddInfo(infoPanel, "Student Name", student, 500, 80);

            AddInfo(infoPanel, "Complaint Title", title, 30, 145);
            AddInfo(infoPanel, "Department", department, 500, 145);

            AddInfo(infoPanel, "Priority", priority, 30, 210);
            AddInfo(infoPanel, "Current Status", status, 500, 210);

            AddInfo(infoPanel, "Submission Date", date, 30, 275);
            AddInfo(infoPanel, "Student ID", "STU-001", 500, 275);


            // Description panel
            Panel descriptionPanel = new Panel();
            descriptionPanel.Location = new Point(30, 495);
            descriptionPanel.Size = new Size(960, 105);
            descriptionPanel.BackColor = Color.White;
            this.Controls.Add(descriptionPanel);

            Label descriptionTitle = new Label();
            descriptionTitle.Text = "Complaint Description";
            descriptionTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            descriptionTitle.ForeColor = navy;
            descriptionTitle.Location = new Point(20, 12);
            descriptionTitle.AutoSize = true;
            descriptionPanel.Controls.Add(descriptionTitle);

            Label description = new Label();

            description.Text = "The student has reported an issue regarding "
                + title + ". The complaint has been submitted to the "
                + department + " for review and necessary action.";

            description.Font = new Font("Segoe UI", 10);
            description.ForeColor = Color.FromArgb(71, 85, 105);
            description.Location = new Point(20, 45);
            description.Size = new Size(910, 45);
            descriptionPanel.Controls.Add(description);

            // Admin note
            Panel notePanel = new Panel();
            notePanel.Location = new Point(30, 615);
            notePanel.Size = new Size(960, 50);
            notePanel.BackColor = Color.White;
            this.Controls.Add(notePanel);

            Label note = new Label();
            note.Text = "Note: This screen currently displays sample complaint information.";
            note.ForeColor = Color.FromArgb(100, 116, 139);
            note.Location = new Point(20, 15);
            note.AutoSize = true;
            notePanel.Controls.Add(note);
        }

        private void AddInfo(
            Panel panel,
            string labelText,
            string valueText,
            int x,
            int y)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(100, 116, 139);
            label.Location = new Point(x, y);
            label.AutoSize = true;
            panel.Controls.Add(label);

            Label value = new Label();
            value.Text = valueText;
            value.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            value.ForeColor = navy;
            value.Location = new Point(x, y + 25);
            value.Size = new Size(400, 30);
            value.AutoEllipsis = true;
            panel.Controls.Add(value);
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
    }
}
