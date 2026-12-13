
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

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

        // Build Form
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

            // Search Panel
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

            // Departments Grid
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

        // Button Design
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

        // Escape apostrophes in SQL string values
        private string Safe(string value)
        {
            return value.Replace("'", "''");
        }

        // Load Departments from Database
        private void LoadDepartments()
        {
            grid.Rows.Clear();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            d.DepartmentID,
                            d.DepartmentName,
                            d.DepartmentHead,
                            d.ContactEmail,
                            d.ContactNumber,
                            COUNT(s.StudentID) AS TotalStudents,
                            d.Status
                        FROM Departments d
                        LEFT JOIN Students s
                            ON d.DepartmentID = s.DepartmentID
                        GROUP BY
                            d.DepartmentID,
                            d.DepartmentName,
                            d.DepartmentHead,
                            d.ContactEmail,
                            d.ContactNumber,
                            d.Status
                        ORDER BY d.DepartmentID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grid.Rows.Add(
                                reader["DepartmentID"].ToString(),
                                reader["DepartmentName"].ToString(),
                                reader["DepartmentHead"].ToString(),
                                reader["ContactEmail"].ToString(),
                                reader["ContactNumber"].ToString(),
                                reader["TotalStudents"].ToString(),
                                reader["Status"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading departments:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search Departments
        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id = Convert.ToString(row.Cells["ID"].Value).ToLower();
                string name = Convert.ToString(row.Cells["Name"].Value).ToLower();
                string head = Convert.ToString(row.Cells["Head"].Value).ToLower();
                string email = Convert.ToString(row.Cells["Email"].Value).ToLower();

                bool matches =
                    id.Contains(search) ||
                    name.Contains(search) ||
                    head.Contains(search) ||
                    email.Contains(search);

                row.Visible = matches;
            }
        }

        // Reset Search
        private void ResetSearch()
        {
            txtSearch.Clear();

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Visible = true;
            }
        }

        // Add Department
        private void AddDepartment()
        {
            using (Form dialog = CreateDepartmentDialog(
                "Add Department", "", "", "", "", "Active"))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string name = Safe(panel.Controls["txtName"].Text.Trim());
                    string head = Safe(panel.Controls["txtHead"].Text.Trim());
                    string email = Safe(panel.Controls["txtEmail"].Text.Trim());
                    string phone = Safe(panel.Controls["txtPhone"].Text.Trim());
                    string status = Safe(panel.Controls["cmbStatus"].Text);

                    try
                    {
                        using (SqlConnection con = DBConnection.GetConnection())
                        {
                            con.Open();

                            string query = @"
                                INSERT INTO Departments
                                (DepartmentName, DepartmentHead,
                                 ContactEmail, ContactNumber, Status)
                                VALUES
                                ('" + name + "', '" + head + "', '" +
                                email + "', '" + phone + "', '" + status + "')";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Department added successfully.");

                        LoadDepartments();
                        ResetSearch();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2601 || ex.Number == 2627)
                        {
                            MessageBox.Show(
                                "This department name already exists.");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Database Error:\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error adding department:\n" + ex.Message);
                    }
                }
            }
        }

        // Edit Department
        private void EditDepartment()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string id = row.Cells["ID"].Value.ToString();

            using (Form dialog = CreateDepartmentDialog(
                "Edit Department",
                row.Cells["Name"].Value.ToString(),
                row.Cells["Head"].Value.ToString(),
                row.Cells["Email"].Value.ToString(),
                row.Cells["Phone"].Value.ToString(),
                row.Cells["Status"].Value.ToString()))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string name = Safe(panel.Controls["txtName"].Text.Trim());
                    string head = Safe(panel.Controls["txtHead"].Text.Trim());
                    string email = Safe(panel.Controls["txtEmail"].Text.Trim());
                    string phone = Safe(panel.Controls["txtPhone"].Text.Trim());
                    string status = Safe(panel.Controls["cmbStatus"].Text);

                    try
                    {
                        using (SqlConnection con = DBConnection.GetConnection())
                        {
                            con.Open();

                            string query = @"
                                UPDATE Departments
                                SET
                                    DepartmentName = '" + name + @"',
                                    DepartmentHead = '" + head + @"',
                                    ContactEmail = '" + email + @"',
                                    ContactNumber = '" + phone + @"',
                                    Status = '" + status + @"'
                                WHERE DepartmentID = " + id;

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                int result = cmd.ExecuteNonQuery();

                                if (result > 0)
                                {
                                    MessageBox.Show(
                                        "Department updated successfully.");
                                }
                            }
                        }

                        LoadDepartments();
                        ResetSearch();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2601 || ex.Number == 2627)
                        {
                            MessageBox.Show(
                                "A department with this name already exists.");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Database Error:\n" + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error updating department:\n" + ex.Message);
                    }
                }
            }
        }

        // Delete Department
        private void DeleteDepartment()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string id = row.Cells["ID"].Value.ToString();
            string name = row.Cells["Name"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " + name + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "DELETE FROM Departments WHERE DepartmentID = " + id;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Department deleted successfully.");

                LoadDepartments();
                ResetSearch();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "This department cannot be deleted because students " +
                        "or complaints are associated with it.\n\n" +
                        "You can change its status to Inactive instead.",
                        "Department In Use",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database Error:\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting department:\n" + ex.Message);
            }
        }

        // Create Add/Edit Dialog
        private Form CreateDepartmentDialog(
            string heading,
            string name,
            string head,
            string email,
            string phone,
            string status)
        {
            Form dialog = new Form();

            dialog.Text = heading;
            dialog.Size = new Size(430, 550);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.BackColor = Color.White;

            Panel contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.AutoScrollMinSize = new Size(0, 600);
            contentPanel.BackColor = Color.White;

            dialog.Controls.Add(contentPanel);

            // Department Name
            AddDialogLabel(contentPanel, "Department Name", 25, 20);
            AddTextBox(contentPanel, "txtName", name, 25, 45);

            // Department Head
            AddDialogLabel(contentPanel, "Department Head", 25, 100);
            AddTextBox(contentPanel, "txtHead", head, 25, 125);

            // Email
            AddDialogLabel(contentPanel, "Contact Email", 25, 180);
            AddTextBox(contentPanel, "txtEmail", email, 25, 205);

            // Phone
            AddDialogLabel(contentPanel, "Contact Number", 25, 260);
            AddTextBox(contentPanel, "txtPhone", phone, 25, 285);

            // Status
            AddDialogLabel(contentPanel, "Status", 25, 340);

            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Location = new Point(25, 365);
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

            // Save Button
            Button btnSave = CreateButton("Save", teal);
            btnSave.Location = new Point(25, 430);
            btnSave.Size = new Size(150, 38);

            btnSave.Click += (s, e) =>
            {
                string departmentName =
                    contentPanel.Controls["txtName"].Text.Trim();

                string departmentHead =
                    contentPanel.Controls["txtHead"].Text.Trim();

                string departmentEmail =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string departmentPhone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (departmentName == "" ||
                    departmentHead == "" ||
                    departmentEmail == "" ||
                    departmentPhone == "")
                {
                    MessageBox.Show(
                        "Please fill in all fields.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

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

            // Cancel Button
            Button btnCancel = CreateButton(
                "Cancel", Color.FromArgb(100, 116, 139));

            btnCancel.Location = new Point(195, 430);
            btnCancel.Size = new Size(150, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // Add Dialog Label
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

        // Add Dialog TextBox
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
