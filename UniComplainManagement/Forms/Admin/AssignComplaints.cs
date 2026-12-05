
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class AssignComplaints : Form
    {
        private DataGridView grid;
        private ComboBox cmbComplaint;
        private ComboBox cmbDepartment;
        private ComboBox cmbStaff;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public AssignComplaints()
        {
            InitializeComponent();
            BuildForm();
            LoadComplaints();
        }

        public AssignComplaints(string complaintId, string complaintTitle)
        {
            InitializeComponent();
            BuildForm();
            LoadComplaints();

            string selectedComplaint =
                complaintId + " - " + complaintTitle;

            if (cmbComplaint.Items.Contains(selectedComplaint))
            {
                cmbComplaint.SelectedItem = selectedComplaint;
            }
        }

        private void BuildForm()
        {
            this.Text = "Assign Complaints";
            this.Size = new Size(1150, 720);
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
            heading.Text = "Assign Complaints";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Button btnBack = CreateButton("Back to Dashboard", navy);
            btnBack.Location = new Point(940, 18);
            btnBack.Size = new Size(175, 38);
            btnBack.Click += (s, e) => this.Close();
            header.Controls.Add(btnBack);

            // Assignment panel
            Panel assignmentPanel = new Panel();
            assignmentPanel.Location = new Point(30, 105);
            assignmentPanel.Size = new Size(1070, 230);
            assignmentPanel.BackColor = Color.White;
            this.Controls.Add(assignmentPanel);

            Label sectionTitle = new Label();
            sectionTitle.Text = "New Complaint Assignment";
            sectionTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            sectionTitle.ForeColor = navy;
            sectionTitle.Location = new Point(25, 18);
            sectionTitle.AutoSize = true;
            assignmentPanel.Controls.Add(sectionTitle);

            // Complaint
            AddLabel(assignmentPanel, "Select Complaint", 30, 70);

            cmbComplaint = new ComboBox();
            cmbComplaint.Location = new Point(30, 100);
            cmbComplaint.Size = new Size(300, 32);
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            assignmentPanel.Controls.Add(cmbComplaint);

            // Department
            AddLabel(assignmentPanel, "Department", 380, 70);

            cmbDepartment = new ComboBox();
            cmbDepartment.Location = new Point(380, 100);
            cmbDepartment.Size = new Size(280, 32);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Items.AddRange(new object[]
            {
                "IT Department",
                "Finance",
                "Administration",
                "Transport",
                "Library",
                "Hostel"
            });
            cmbDepartment.SelectedIndex = 0;
            assignmentPanel.Controls.Add(cmbDepartment);

            // Staff
            AddLabel(assignmentPanel, "Assign Staff Member", 710, 70);

            cmbStaff = new ComboBox();
            cmbStaff.Location = new Point(710, 100);
            cmbStaff.Size = new Size(320, 32);
            cmbStaff.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStaff.Items.AddRange(new object[]
            {
                "Ahmed Khan - IT Officer",
                "Sara Malik - Finance Officer",
                "Usman Ali - Administrator",
                "Ayesha Noor - Transport Officer",
                "Hassan Raza - Support Staff"
            });
            cmbStaff.SelectedIndex = 0;
            assignmentPanel.Controls.Add(cmbStaff);

            // Assign button
            Button btnAssign = CreateButton("Assign Complaint", teal);
            btnAssign.Location = new Point(30, 165);
            btnAssign.Size = new Size(180, 40);
            btnAssign.Click += (s, e) => AssignComplaint();
            assignmentPanel.Controls.Add(btnAssign);

            // Assignment records heading
            Label recordsTitle = new Label();
            recordsTitle.Text = "Current Assignment Records";
            recordsTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            recordsTitle.ForeColor = navy;
            recordsTitle.Location = new Point(30, 365);
            recordsTitle.AutoSize = true;
            this.Controls.Add(recordsTitle);

            // Table
            grid = new DataGridView();
            grid.Location = new Point(30, 405);
            grid.Size = new Size(1070, 230);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 35;

            grid.Columns.Add("ID", "Complaint ID");
            grid.Columns.Add("Title", "Complaint Title");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Staff", "Assigned Staff");
            grid.Columns.Add("Date", "Assignment Date");

            this.Controls.Add(grid);
        }

        private void AddLabel(Panel panel, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(71, 85, 105);
            panel.Controls.Add(label);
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
            cmbComplaint.Items.AddRange(new object[]
            {
                "CMP-001 - Internet Not Working",
                "CMP-002 - Fee Correction",
                "CMP-003 - Classroom Projector",
                "CMP-004 - Transport Delay",
                "CMP-005 - Library Internet Issue",
                "CMP-006 - Hostel Water Problem"
            });

            cmbComplaint.SelectedIndex = 0;

            grid.Rows.Add(
                "CMP-001",
                "Internet Not Working",
                "IT Department",
                "Ahmed Khan",
                "20-Nov-2026"
            );

            grid.Rows.Add(
                "CMP-002",
                "Fee Correction",
                "Finance",
                "Sara Malik",
                "21-Nov-2026"
            );
        }

        private void AssignComplaint()
        {
            if (cmbComplaint.SelectedItem == null ||
                cmbDepartment.SelectedItem == null ||
                cmbStaff.SelectedItem == null)
            {
                MessageBox.Show("Please select all assignment details.");
                return;
            }

            string complaint = cmbComplaint.SelectedItem.ToString();
            string department = cmbDepartment.SelectedItem.ToString();
            string staff = cmbStaff.SelectedItem.ToString();

            string[] parts = complaint.Split('-');

            string complaintId = parts[0].Trim();
            string complaintTitle = complaint.Substring(
                complaint.IndexOf('-') + 1
            ).Trim();

            string staffName = staff.Split('-')[0].Trim();

            bool alreadyAssigned = false;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells["ID"].Value.ToString() == complaintId)
                {
                    row.Cells["Department"].Value = department;
                    row.Cells["Staff"].Value = staffName;
                    row.Cells["Date"].Value =
                        DateTime.Now.ToString("dd-MMM-yyyy");

                    alreadyAssigned = true;
                    break;
                }
            }

            if (!alreadyAssigned)
            {
                grid.Rows.Add(
                    complaintId,
                    complaintTitle,
                    department,
                    staffName,
                    DateTime.Now.ToString("dd-MMM-yyyy")
                );
            }

            MessageBox.Show(
                "Complaint assigned successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
