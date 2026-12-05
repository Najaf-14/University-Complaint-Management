
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageDepartments : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageDepartments()
        {
            InitializeComponent();
            BuildForm();
            LoadDepartments();
        }

        private void BuildForm()
        {
            this.Text = "Manage Departments";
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
            heading.Text = "Manage Departments";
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

            // Search panel
            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(25, 100);
            searchPanel.Size = new Size(1135, 105);
            searchPanel.BackColor = Color.White;
            this.Controls.Add(searchPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Search Department";
            lblSearch.Location = new Point(20, 12);
            lblSearch.AutoSize = true;
            searchPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 40);
            txtSearch.Size = new Size(400, 30);
            searchPanel.Controls.Add(txtSearch);

            Button btnSearch = CreateButton("Search", teal);
            btnSearch.Location = new Point(445, 38);
            btnSearch.Size = new Size(110, 35);
            btnSearch.Click += (s, e) => ApplySearch();
            searchPanel.Controls.Add(btnSearch);

            Button btnReset = CreateButton(
                "Reset", Color.FromArgb(100, 116, 139));

            btnReset.Location = new Point(570, 38);
            btnReset.Size = new Size(100, 35);
            btnReset.Click += (s, e) => ResetSearch();
            searchPanel.Controls.Add(btnReset);

            // Departments table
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

            grid.Columns.Add("ID", "Department ID");
            grid.Columns.Add("Name", "Department Name");
            grid.Columns.Add("Head", "Department Head");
            grid.Columns.Add("Email", "Contact Email");
            grid.Columns.Add("Phone", "Contact Number");
            grid.Columns.Add("Students", "Total Students");
            grid.Columns.Add("Status", "Status");

            this.Controls.Add(grid);

            // Add Department
            Button btnAdd = CreateButton("Add Department", teal);
            btnAdd.Location = new Point(25, 640);
            btnAdd.Size = new Size(160, 40);
            btnAdd.Click += (s, e) => AddDepartment();
            this.Controls.Add(btnAdd);

            // Edit Department
            Button btnEdit = CreateButton("Edit Department", navy);
            btnEdit.Location = new Point(200, 640);
            btnEdit.Size = new Size(160, 40);
            btnEdit.Click += (s, e) => EditDepartment();
            this.Controls.Add(btnEdit);

            // Delete Department
            Button btnDelete = CreateButton(
                "Delete Department", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(375, 640);
            btnDelete.Size = new Size(170, 40);
            btnDelete.Click += (s, e) => DeleteDepartment();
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

        // Load sample departments
        private void LoadDepartments()
        {
            grid.Rows.Clear();

            grid.Rows.Add(
                "DEP-001",
                "Computer Science",
                "Dr. Ahmed Khan",
                "cs@university.edu",
                "0511234567",
                "450",
                "Active");

            grid.Rows.Add(
                "DEP-002",
                "Software Engineering",
                "Dr. Sara Ali",
                "se@university.edu",
                "0511234568",
                "380",
                "Active");

            grid.Rows.Add(
                "DEP-003",
                "Electrical Engineering",
                "Dr. Usman Malik",
                "ee@university.edu",
                "0511234569",
                "320",
                "Active");

            grid.Rows.Add(
                "DEP-004",
                "Business Administration",
                "Dr. Fatima Noor",
                "ba@university.edu",
                "0511234570",
                "290",
                "Active");

            grid.Rows.Add(
                "DEP-005",
                "Mathematics",
                "Dr. Hassan Ali",
                "math@university.edu",
                "0511234571",
                "180",
                "Inactive");
        }

        // Search departments
        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id =
                    row.Cells["ID"].Value.ToString().ToLower();

                string name =
                    row.Cells["Name"].Value.ToString().ToLower();

                string head =
                    row.Cells["Head"].Value.ToString().ToLower();

                bool matches =
                    id.Contains(search) ||
                    name.Contains(search) ||
                    head.Contains(search);

                row.Visible = matches;
            }
        }

        // Reset search
        private void ResetSearch()
        {
            txtSearch.Clear();
            ApplySearch();
        }

        // Add department

        private void AddDepartment()
        {
            using (Form dialog = CreateDepartmentDialog(
                "Add Department",
                "",
                "",
                "",
                "",
                "",
                "",
                "Active"))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string id = panel.Controls["txtID"].Text.Trim();
                    string name = panel.Controls["txtName"].Text.Trim();
                    string head = panel.Controls["txtHead"].Text.Trim();
                    string email = panel.Controls["txtEmail"].Text.Trim();
                    string phone = panel.Controls["txtPhone"].Text.Trim();
                    string students = panel.Controls["txtStudents"].Text.Trim();
                    string status = panel.Controls["cmbStatus"].Text;

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.Cells["ID"].Value.ToString()
                            .Equals(id, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This Department ID already exists.");
                            return;
                        }
                    }

                    grid.Rows.Add(
                        id, name, head, email, phone, students, status);

                    MessageBox.Show("Department added successfully.");
                }
            }
        }


        // Edit department
        private void EditDepartment()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            using (Form dialog = CreateDepartmentDialog(
                "Edit Department",
                row.Cells["ID"].Value.ToString(),
                row.Cells["Name"].Value.ToString(),
                row.Cells["Head"].Value.ToString(),
                row.Cells["Email"].Value.ToString(),
                row.Cells["Phone"].Value.ToString(),
                row.Cells["Students"].Value.ToString(),
                row.Cells["Status"].Value.ToString()))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    row.Cells["Name"].Value =
                        panel.Controls["txtName"].Text.Trim();

                    row.Cells["Head"].Value =
                        panel.Controls["txtHead"].Text.Trim();

                    row.Cells["Email"].Value =
                        panel.Controls["txtEmail"].Text.Trim();

                    row.Cells["Phone"].Value =
                        panel.Controls["txtPhone"].Text.Trim();

                    row.Cells["Students"].Value =
                        panel.Controls["txtStudents"].Text.Trim();

                    row.Cells["Status"].Value =
                        panel.Controls["cmbStatus"].Text;

                    MessageBox.Show("Department updated successfully.");
                }
            }
        }

        // Delete department
        private void DeleteDepartment()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this department?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                grid.Rows.RemoveAt(grid.SelectedRows[0].Index);

                MessageBox.Show("Department deleted successfully.");
            }
        }

        // Create scrollable Add/Edit dialog
        private Form CreateDepartmentDialog(
            string heading,
            string id,
            string name,
            string head,
            string email,
            string phone,
            string students,
            string status)
        {
            Form dialog = new Form();

            dialog.Text = heading;
            dialog.Size = new Size(430, 550);
            dialog.MinimumSize = new Size(430, 550);
            dialog.MaximumSize = new Size(430, 550);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.BackColor = Color.White;

            Panel contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.AutoScrollMinSize = new Size(0, 650);
            contentPanel.BackColor = Color.White;

            dialog.Controls.Add(contentPanel);

            // Department ID
            AddDialogLabel(contentPanel, "Department ID", 25, 15);

            TextBox txtID = AddTextBox(
                contentPanel, "txtID", id, 25, 40);

            txtID.ReadOnly = heading == "Edit Department";

            // Department Name
            AddDialogLabel(contentPanel, "Department Name", 25, 90);

            AddTextBox(
                contentPanel, "txtName", name, 25, 115);

            // Department Head
            AddDialogLabel(contentPanel, "Department Head", 25, 165);

            AddTextBox(
                contentPanel, "txtHead", head, 25, 190);

            // Email
            AddDialogLabel(contentPanel, "Contact Email", 25, 240);

            AddTextBox(
                contentPanel, "txtEmail", email, 25, 265);

            // Phone
            AddDialogLabel(contentPanel, "Contact Number", 25, 315);

            AddTextBox(
                contentPanel, "txtPhone", phone, 25, 340);

            // Students
            AddDialogLabel(contentPanel, "Total Students", 25, 390);

            AddTextBox(
                contentPanel, "txtStudents", students, 25, 415);

            // Status
            AddDialogLabel(contentPanel, "Status", 25, 465);

            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Location = new Point(25, 490);
            cmbStatus.Size = new Size(350, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new object[]
            {
                "Active",
                "Inactive"
            });

            cmbStatus.SelectedItem = status;
            if (cmbStatus.SelectedIndex < 0)
                cmbStatus.SelectedIndex = 0;

            contentPanel.Controls.Add(cmbStatus);

            // Save button
            Button btnSave = CreateButton("Save", teal);
            btnSave.Location = new Point(25, 550);
            btnSave.Size = new Size(150, 38);

            btnSave.Click += (s, e) =>
            {
                string departmentID =
                    contentPanel.Controls["txtID"].Text.Trim();

                string departmentName =
                    contentPanel.Controls["txtName"].Text.Trim();

                string departmentHead =
                    contentPanel.Controls["txtHead"].Text.Trim();

                string departmentEmail =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string departmentPhone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                string totalStudents =
                    contentPanel.Controls["txtStudents"].Text.Trim();

                int studentCount;

                if (departmentID == "" ||
                    departmentName == "" ||
                    departmentHead == "" ||
                    departmentEmail == "" ||
                    departmentPhone == "" ||
                    totalStudents == "")
                {
                    MessageBox.Show(
                        "Please fill in all fields.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!int.TryParse(totalStudents, out studentCount) ||
                    studentCount < 0)
                {
                    MessageBox.Show(
                        "Total students must be a valid non-negative number.");

                    return;
                }

                if (!departmentEmail.Contains("@") ||
                    !departmentEmail.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.");
                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            contentPanel.Controls.Add(btnSave);

            // Cancel button
            Button btnCancel = CreateButton(
                "Cancel", Color.FromArgb(100, 116, 139));

            btnCancel.Location = new Point(195, 550);
            btnCancel.Size = new Size(150, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // Add label
        private void AddDialogLabel(
            Panel panel,
            string text,
            int x,
            int y)
        {
            Label label = new Label();

            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(71, 85, 105);

            panel.Controls.Add(label);
        }

        // Add textbox
        private TextBox AddTextBox(
            Panel panel,
            string name,
            string value,
            int x,
            int y)
        {
            TextBox txt = new TextBox();

            txt.Name = name;
            txt.Text = value;
            txt.Location = new Point(x, y);
            txt.Size = new Size(350, 28);
            txt.Font = new Font("Segoe UI", 10);

            panel.Controls.Add(txt);

            return txt;
        }
    }
}
