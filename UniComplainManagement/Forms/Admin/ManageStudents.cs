
using System;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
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
            LoadDepartments();
            LoadStudents();
        }

        private string Safe(string value)
        {
            return value.Replace("'", "''");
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

        // Load departments into filter
        private void LoadDepartments()
        {
            try
            {
                cmbDepartment.Items.Clear();
                cmbDepartment.Items.Add("All");

                string query =
                    "SELECT DepartmentName FROM Departments " +
                    "WHERE Status = 'Active' " +
                    "ORDER BY DepartmentName";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbDepartment.Items.Add(
                                reader["DepartmentName"].ToString());
                        }
                    }
                }

                cmbDepartment.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load departments:\n" + ex.Message);
            }
        }

        // Load students from database
        private void LoadStudents()
        {
            grid.Rows.Clear();

            string query =
                "SELECT s.RegistrationNumber, s.FullName, s.Email, " +
                "COALESCE(d.DepartmentName, 'Not Assigned') AS DepartmentName, " +
                "s.Semester, s.Phone " +
                "FROM Students s " +
                "LEFT JOIN Departments d ON s.DepartmentID = d.DepartmentID " +
                "ORDER BY s.StudentID DESC";

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grid.Rows.Add(
                                reader["RegistrationNumber"].ToString(),
                                reader["FullName"].ToString(),
                                reader["Email"].ToString(),
                                reader["DepartmentName"].ToString(),
                                reader["Semester"] == DBNull.Value
                                    ? ""
                                    : reader["Semester"].ToString(),
                                reader["Phone"] == DBNull.Value
                                    ? ""
                                    : reader["Phone"].ToString()
                            );
                        }
                    }
                }

                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search and filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string department = cmbDepartment.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id = row.Cells["ID"].Value.ToString().ToLower();
                string name = row.Cells["Name"].Value.ToString().ToLower();
                string email = row.Cells["Email"].Value.ToString().ToLower();

                string rowDepartment =
                    row.Cells["Department"].Value.ToString();

                bool matchesSearch =
                    id.Contains(search) ||
                    name.Contains(search) ||
                    email.Contains(search);

                bool matchesDepartment =
                    department == "All" ||
                    rowDepartment == department;

                row.Visible = matchesSearch && matchesDepartment;
            }

            grid.ClearSelection();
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
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                Panel contentPanel =
                    (Panel)dialog.Controls["contentPanel"];

                string id =
                    contentPanel.Controls["txtID"].Text.Trim();

                string name =
                    contentPanel.Controls["txtName"].Text.Trim();

                string email =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string password =
                    contentPanel.Controls["txtPassword"].Text.Trim();

                ComboBox departmentCombo =
                    (ComboBox)contentPanel.Controls["cmbDepartment"];

                if (departmentCombo.SelectedValue == null)
                {
                    MessageBox.Show("Please select a department.");
                    return;
                }

                int departmentId =
                    Convert.ToInt32(departmentCombo.SelectedValue);

                string semester =
                    contentPanel.Controls["txtSemester"].Text.Trim();

                string phone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (!int.TryParse(semester, out int semesterNumber) ||
                    semesterNumber < 1 || semesterNumber > 8)
                {
                    MessageBox.Show("Semester must be between 1 and 8.");
                    return;
                }

                try
                {
                    string query =
                        "INSERT INTO Students " +
                        "(RegistrationNumber, FullName, Email, PasswordHash, " +
                        "Phone, DepartmentID, Semester) " +
                        "VALUES ('" +
                        Safe(id) + "', '" +
                        Safe(name) + "', '" +
                        Safe(email) + "', '" +
                        Safe(password) + "', '" +
                        Safe(phone) + "', " +
                        departmentId + ", " +
                        semesterNumber + ")";

                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Student added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadStudents();
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to add student:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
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

            string originalId = row.Cells["ID"].Value.ToString();

            using (Form dialog = CreateStudentDialog(
                "Edit Student",
                originalId,
                row.Cells["Name"].Value.ToString(),
                row.Cells["Email"].Value.ToString(),
                row.Cells["Department"].Value.ToString(),
                row.Cells["Semester"].Value.ToString(),
                row.Cells["Phone"].Value.ToString()))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                Panel contentPanel =
                    (Panel)dialog.Controls["contentPanel"];

                string name =
                    contentPanel.Controls["txtName"].Text.Trim();

                string email =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                ComboBox departmentCombo =
                    (ComboBox)contentPanel.Controls["cmbDepartment"];

                if (departmentCombo.SelectedValue == null)
                {
                    MessageBox.Show("Please select a department.");
                    return;
                }

                int departmentId =
                    Convert.ToInt32(departmentCombo.SelectedValue);

                string semester =
                    contentPanel.Controls["txtSemester"].Text.Trim();

                string phone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (!int.TryParse(semester, out int semesterNumber) ||
                    semesterNumber < 1 || semesterNumber > 8)
                {
                    MessageBox.Show("Semester must be between 1 and 8.");
                    return;
                }

                try
                {
                    string query =
                        "UPDATE Students SET " +
                        "FullName = '" + Safe(name) + "', " +
                        "Email = '" + Safe(email) + "', " +
                        "DepartmentID = " + departmentId + ", " +
                        "Semester = " + semesterNumber + ", " +
                        "Phone = '" + Safe(phone) + "' " +
                        "WHERE RegistrationNumber = '" +
                        Safe(originalId) + "'";

                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Student updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadStudents();
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to update student:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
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

            DataGridViewRow row = grid.SelectedRows[0];

            string id = row.Cells["ID"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?\n" + id,
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string query =
                    "DELETE FROM Students " +
                    "WHERE RegistrationNumber = '" + Safe(id) + "'";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show("Student was not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Student deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStudents();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete student.\n\n" +
                    "This student may have existing complaints or related records.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Create Add/Edit student dialog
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
            dialog.Size = new Size(430, 620);
            dialog.MinimumSize = new Size(430, 620);
            dialog.MaximumSize = new Size(430, 620);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.BackColor = Color.White;

            Panel contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.AutoScrollMinSize = new Size(0, 590);
            contentPanel.BackColor = Color.White;

            dialog.Controls.Add(contentPanel);

            // Student ID
            AddDialogLabel(contentPanel, "Student ID / Registration Number", 25, 15);

            TextBox txtID = AddTextBox(
                contentPanel, "txtID", id, 25, 40);

            txtID.ReadOnly = heading == "Edit Student";

            // Full Name
            AddDialogLabel(contentPanel, "Full Name", 25, 85);

            AddTextBox(
                contentPanel, "txtName", name, 25, 110);

            // Email
            AddDialogLabel(contentPanel, "Email", 25, 155);

            AddTextBox(
                contentPanel, "txtEmail", email, 25, 180);

            // Password
            AddDialogLabel(
                contentPanel,
                heading == "Add Student" ? "Password" : "Password (unchanged)",
                25, 225);

            TextBox txtPassword = AddTextBox(
                contentPanel, "txtPassword", "", 25, 250);

            if (heading == "Edit Student")
            {
                txtPassword.Enabled = false;
                txtPassword.Text = "Not changed";
            }

            // Department
            AddDialogLabel(contentPanel, "Department", 25, 295);

            ComboBox cmb = new ComboBox();
            cmb.Name = "cmbDepartment";
            cmb.Location = new Point(25, 320);
            cmb.Size = new Size(350, 30);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            try
            {
                string query =
                    "SELECT DepartmentID, DepartmentName " +
                    "FROM Departments WHERE Status = 'Active' " +
                    "ORDER BY DepartmentName";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmb.DisplayMember = "DepartmentName";
                    cmb.ValueMember = "DepartmentID";
                    cmb.DataSource = dt;
                }

                if (department != "")
                {
                    foreach (DataRowView item in cmb.Items)
                    {
                        if (item["DepartmentName"].ToString() == department)
                        {
                            cmb.SelectedValue =
                                Convert.ToInt32(item["DepartmentID"]);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load departments:\n" + ex.Message);
            }

            contentPanel.Controls.Add(cmb);

            // Semester
            AddDialogLabel(contentPanel, "Semester", 25, 365);

            AddTextBox(
                contentPanel, "txtSemester", semester, 25, 390);

            // Phone
            AddDialogLabel(contentPanel, "Phone", 25, 435);

            AddTextBox(
                contentPanel, "txtPhone", phone, 25, 460);

            // Save button
            Button btnSave = CreateButton("Save", teal);
            btnSave.Location = new Point(25, 510);
            btnSave.Size = new Size(150, 35);

            btnSave.Click += (s, e) =>
            {
                string studentID =
                    contentPanel.Controls["txtID"].Text.Trim();

                string studentName =
                    contentPanel.Controls["txtName"].Text.Trim();

                string studentEmail =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string studentPassword =
                    contentPanel.Controls["txtPassword"].Text.Trim();

                string studentSemester =
                    contentPanel.Controls["txtSemester"].Text.Trim();

                string studentPhone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (studentID == "" ||
                    studentName == "" ||
                    studentEmail == "" ||
                    studentSemester == "" ||
                    studentPhone == "" ||
                    cmb.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Please fill in all fields.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (heading == "Add Student" && studentPassword == "")
                {
                    MessageBox.Show("Please enter a password.");
                    return;
                }

                if (!studentEmail.Contains("@") ||
                    !studentEmail.Contains("."))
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

            btnCancel.Location = new Point(195, 510);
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
