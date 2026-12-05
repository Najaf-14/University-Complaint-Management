
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageStudents : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbDepartment;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageStudents()
        {
            InitializeComponent();
            BuildForm();
            LoadStudents();
        }

        private void BuildForm()
        {
            this.Text = "Manage Students";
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
            heading.Text = "Manage Students";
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

            // Search and filter panel
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(25, 100);
            filterPanel.Size = new Size(1135, 105);
            filterPanel.BackColor = Color.White;
            this.Controls.Add(filterPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Search Student";
            lblSearch.Location = new Point(20, 12);
            lblSearch.AutoSize = true;
            filterPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 40);
            txtSearch.Size = new Size(350, 30);
            filterPanel.Controls.Add(txtSearch);

            Label lblDepartment = new Label();
            lblDepartment.Text = "Department";
            lblDepartment.Location = new Point(410, 12);
            lblDepartment.AutoSize = true;
            filterPanel.Controls.Add(lblDepartment);

            cmbDepartment = new ComboBox();
            cmbDepartment.Location = new Point(410, 40);
            cmbDepartment.Size = new Size(220, 30);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbDepartment.Items.AddRange(new object[]
            {
                "All",
                "Computer Science",
                "Electrical Engineering",
                "Software Engineering",
                "Business Administration"
            });

            cmbDepartment.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbDepartment);

            Button btnSearch = CreateButton("Search", teal);
            btnSearch.Location = new Point(670, 38);
            btnSearch.Size = new Size(110, 35);
            btnSearch.Click += (s, e) => ApplyFilters();
            filterPanel.Controls.Add(btnSearch);

            Button btnReset = CreateButton(
                "Reset", Color.FromArgb(100, 116, 139));

            btnReset.Location = new Point(795, 38);
            btnReset.Size = new Size(100, 35);
            btnReset.Click += (s, e) => ResetFilters();
            filterPanel.Controls.Add(btnReset);

            // Students table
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

            grid.Columns.Add("ID", "Student ID");
            grid.Columns.Add("Name", "Full Name");
            grid.Columns.Add("Email", "Email");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Semester", "Semester");
            grid.Columns.Add("Phone", "Phone");

            this.Controls.Add(grid);

            // Add Student button
            Button btnAdd = CreateButton("Add Student", teal);
            btnAdd.Location = new Point(25, 640);
            btnAdd.Size = new Size(140, 40);
            btnAdd.Click += (s, e) => AddStudent();
            this.Controls.Add(btnAdd);

            // Edit Student button
            Button btnEdit = CreateButton("Edit Student", navy);
            btnEdit.Location = new Point(180, 640);
            btnEdit.Size = new Size(140, 40);
            btnEdit.Click += (s, e) => EditStudent();
            this.Controls.Add(btnEdit);

            // Delete Student button
            Button btnDelete = CreateButton(
                "Delete Student", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(335, 640);
            btnDelete.Size = new Size(150, 40);
            btnDelete.Click += (s, e) => DeleteStudent();
            this.Controls.Add(btnDelete);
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

        // Load sample students
        private void LoadStudents()
        {
            grid.Rows.Clear();

            grid.Rows.Add(
                "STU-001", "Ali Ahmed", "ali@gmail.com",
                "Computer Science", "6", "03001234567");

            grid.Rows.Add(
                "STU-002", "Sara Khan", "sara@gmail.com",
                "Software Engineering", "5", "03011234567");

            grid.Rows.Add(
                "STU-003", "Usman Malik", "usman@gmail.com",
                "Electrical Engineering", "7", "03021234567");

            grid.Rows.Add(
                "STU-004", "Ayesha Noor", "ayesha@gmail.com",
                "Business Administration", "4", "03031234567");

            grid.Rows.Add(
                "STU-005", "Hassan Ali", "hassan@gmail.com",
                "Computer Science", "6", "03041234567");
        }

        // Search and filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string department = cmbDepartment.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id =
                    row.Cells["ID"].Value.ToString().ToLower();

                string name =
                    row.Cells["Name"].Value.ToString().ToLower();

                string email =
                    row.Cells["Email"].Value.ToString().ToLower();

                string rowDepartment =
                    row.Cells["Department"].Value.ToString();

                bool matchesSearch =
                    id.Contains(search) ||
                    name.Contains(search) ||
                    email.Contains(search);

                bool matchesDepartment =
                    department == "All" ||
                    rowDepartment == department;

                row.Visible =
                    matchesSearch && matchesDepartment;
            }
        }

        // Reset filters
        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbDepartment.SelectedIndex = 0;
            ApplyFilters();
        }

        // Add student
        private void AddStudent()
        {
            using (Form dialog = CreateStudentDialog(
                "Add Student", "", "", "", "", "", ""))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel contentPanel =
                        (Panel)dialog.Controls["contentPanel"];

                    string id =
                        contentPanel.Controls["txtID"].Text.Trim();

                    string name =
                        contentPanel.Controls["txtName"].Text.Trim();

                    string email =
                        contentPanel.Controls["txtEmail"].Text.Trim();

                    string department =
                        contentPanel.Controls["cmbDepartment"].Text;

                    string semester =
                        contentPanel.Controls["txtSemester"].Text.Trim();

                    string phone =
                        contentPanel.Controls["txtPhone"].Text.Trim();

                    // Check duplicate student ID
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.Cells["ID"].Value.ToString()
                            .Equals(id, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show(
                                "This Student ID already exists.");
                            return;
                        }
                    }

                    grid.Rows.Add(
                        id, name, email, department, semester, phone);

                    MessageBox.Show(
                        "Student added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        // Edit student
        private void EditStudent()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            using (Form dialog = CreateStudentDialog(
                "Edit Student",
                row.Cells["ID"].Value.ToString(),
                row.Cells["Name"].Value.ToString(),
                row.Cells["Email"].Value.ToString(),
                row.Cells["Department"].Value.ToString(),
                row.Cells["Semester"].Value.ToString(),
                row.Cells["Phone"].Value.ToString()))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel contentPanel =
                        (Panel)dialog.Controls["contentPanel"];

                    string name =
                        contentPanel.Controls["txtName"].Text.Trim();

                    string email =
                        contentPanel.Controls["txtEmail"].Text.Trim();

                    string department =
                        contentPanel.Controls["cmbDepartment"].Text;

                    string semester =
                        contentPanel.Controls["txtSemester"].Text.Trim();

                    string phone =
                        contentPanel.Controls["txtPhone"].Text.Trim();

                    row.Cells["Name"].Value = name;
                    row.Cells["Email"].Value = email;
                    row.Cells["Department"].Value = department;
                    row.Cells["Semester"].Value = semester;
                    row.Cells["Phone"].Value = phone;

                    MessageBox.Show(
                        "Student updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        // Delete student
        private void DeleteStudent()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                grid.Rows.RemoveAt(
                    grid.SelectedRows[0].Index);

                MessageBox.Show("Student deleted successfully.");
            }
        }

        // Create scrollable Add/Edit dialog
        private Form CreateStudentDialog(
            string heading,
            string id,
            string name,
            string email,
            string department,
            string semester,
            string phone)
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

            // Scrollable panel
            Panel contentPanel = new Panel();

            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.AutoScrollMinSize = new Size(0, 520);
            contentPanel.BackColor = Color.White;

            dialog.Controls.Add(contentPanel);

            // Student ID
            AddDialogLabel(
                contentPanel, "Student ID", 25, 20);

            TextBox txtID = AddTextBox(
                contentPanel, "txtID", id, 25, 45);

            txtID.ReadOnly = heading == "Edit Student";

            // Full Name
            AddDialogLabel(
                contentPanel, "Full Name", 25, 95);

            AddTextBox(
                contentPanel, "txtName", name, 25, 120);

            // Email
            AddDialogLabel(
                contentPanel, "Email", 25, 170);

            AddTextBox(
                contentPanel, "txtEmail", email, 25, 195);

            // Department
            AddDialogLabel(
                contentPanel, "Department", 25, 245);

            ComboBox cmb = new ComboBox();

            cmb.Name = "cmbDepartment";
            cmb.Location = new Point(25, 270);
            cmb.Size = new Size(350, 30);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            cmb.Items.AddRange(new object[]
            {
                "Computer Science",
                "Electrical Engineering",
                "Software Engineering",
                "Business Administration"
            });

            if (department != "")
            {
                cmb.SelectedItem = department;
            }
            else
            {
                cmb.SelectedIndex = 0;
            }

            contentPanel.Controls.Add(cmb);

            // Semester
            AddDialogLabel(
                contentPanel, "Semester", 25, 315);

            AddTextBox(
                contentPanel, "txtSemester", semester, 25, 340);

            // Phone
            AddDialogLabel(
                contentPanel, "Phone", 25, 390);

            AddTextBox(
                contentPanel, "txtPhone", phone, 25, 415);

            // Save button
            Button btnSave = CreateButton("Save", teal);

            btnSave.Location = new Point(25, 465);
            btnSave.Size = new Size(150, 35);

            btnSave.Click += (s, e) =>
            {
                string studentID =
                    contentPanel.Controls["txtID"].Text.Trim();

                string studentName =
                    contentPanel.Controls["txtName"].Text.Trim();

                string studentEmail =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string studentDepartment =
                    contentPanel.Controls["cmbDepartment"].Text;

                string studentSemester =
                    contentPanel.Controls["txtSemester"].Text.Trim();

                string studentPhone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (studentID == "" || studentName == "" ||
                    studentEmail == "" || studentDepartment == "" ||
                    studentSemester == "" || studentPhone == "")
                {
                    MessageBox.Show(
                        "Please fill in all fields.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            contentPanel.Controls.Add(btnSave);

            // Cancel button
            Button btnCancel = CreateButton(
                "Cancel", Color.FromArgb(100, 116, 139));

            btnCancel.Location = new Point(195, 465);
            btnCancel.Size = new Size(150, 35);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // Add labels to dialog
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

        // Add textboxes to dialog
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
