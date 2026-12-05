
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageStaff : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbDepartment;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageStaff()
        {
            InitializeComponent();
            BuildForm();
            LoadStaff();
        }

        private void BuildForm()
        {
            this.Text = "Manage Staff";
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
            heading.Text = "Manage Staff";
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
            lblSearch.Text = "Search Staff";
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
                "Business Administration",
                "Administration",
                "Finance"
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

            // Staff table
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

            grid.Columns.Add("ID", "Staff ID");
            grid.Columns.Add("Name", "Full Name");
            grid.Columns.Add("Email", "Email");
            grid.Columns.Add("Department", "Department");
            grid.Columns.Add("Role", "Role");
            grid.Columns.Add("Phone", "Phone");
            grid.Columns.Add("Status", "Status");

            this.Controls.Add(grid);

            // Add Staff
            Button btnAdd = CreateButton("Add Staff", teal);
            btnAdd.Location = new Point(25, 640);
            btnAdd.Size = new Size(140, 40);
            btnAdd.Click += (s, e) => AddStaff();
            this.Controls.Add(btnAdd);

            // Edit Staff
            Button btnEdit = CreateButton("Edit Staff", navy);
            btnEdit.Location = new Point(180, 640);
            btnEdit.Size = new Size(140, 40);
            btnEdit.Click += (s, e) => EditStaff();
            this.Controls.Add(btnEdit);

            // Delete Staff
            Button btnDelete = CreateButton(
                "Delete Staff", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(335, 640);
            btnDelete.Size = new Size(150, 40);
            btnDelete.Click += (s, e) => DeleteStaff();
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

        // Load sample staff
        private void LoadStaff()
        {
            grid.Rows.Clear();

            grid.Rows.Add(
                "STF-001", "Ahmed Khan", "ahmed@gmail.com",
                "Computer Science", "IT Support", "03001234567", "Active");

            grid.Rows.Add(
                "STF-002", "Fatima Ali", "fatima@gmail.com",
                "Finance", "Finance Officer", "03011234567", "Active");

            grid.Rows.Add(
                "STF-003", "Usman Tariq", "usman@gmail.com",
                "Electrical Engineering", "Technician", "03021234567", "Active");

            grid.Rows.Add(
                "STF-004", "Sara Ahmed", "sara@gmail.com",
                "Administration", "Administrator", "03031234567", "Active");

            grid.Rows.Add(
                "STF-005", "Hassan Malik", "hassan@gmail.com",
                "Software Engineering", "Support Officer", "03041234567", "Inactive");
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

        // Add staff
        private void AddStaff()
        {
            using (Form dialog = CreateStaffDialog(
                "Add Staff", "", "", "", "", "", "", "Active"))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string id = panel.Controls["txtID"].Text.Trim();
                    string name = panel.Controls["txtName"].Text.Trim();
                    string email = panel.Controls["txtEmail"].Text.Trim();
                    string department = panel.Controls["cmbDepartment"].Text;
                    string role = panel.Controls["cmbRole"].Text;
                    string phone = panel.Controls["txtPhone"].Text.Trim();
                    string status = panel.Controls["cmbStatus"].Text;

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.Cells["ID"].Value.ToString()
                            .Equals(id, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This Staff ID already exists.");
                            return;
                        }
                    }

                    grid.Rows.Add(
                        id, name, email, department, role, phone, status);

                    MessageBox.Show("Staff member added successfully.");
                }
            }
        }

        // Edit staff
        private void EditStaff()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff member first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            using (Form dialog = CreateStaffDialog(
                "Edit Staff",
                row.Cells["ID"].Value.ToString(),
                row.Cells["Name"].Value.ToString(),
                row.Cells["Email"].Value.ToString(),
                row.Cells["Department"].Value.ToString(),
                row.Cells["Role"].Value.ToString(),
                row.Cells["Phone"].Value.ToString(),
                row.Cells["Status"].Value.ToString()))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string name = panel.Controls["txtName"].Text.Trim();
                    string email = panel.Controls["txtEmail"].Text.Trim();
                    string department = panel.Controls["cmbDepartment"].Text;
                    string role = panel.Controls["cmbRole"].Text;
                    string phone = panel.Controls["txtPhone"].Text.Trim();
                    string status = panel.Controls["cmbStatus"].Text;

                    row.Cells["Name"].Value = name;
                    row.Cells["Email"].Value = email;
                    row.Cells["Department"].Value = department;
                    row.Cells["Role"].Value = role;
                    row.Cells["Phone"].Value = phone;
                    row.Cells["Status"].Value = status;

                    MessageBox.Show("Staff information updated successfully.");
                }
            }
        }

        // Delete staff
        private void DeleteStaff()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff member first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this staff member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                grid.Rows.RemoveAt(grid.SelectedRows[0].Index);
                MessageBox.Show("Staff member deleted successfully.");
            }
        }

        // Create scrollable Add/Edit dialog
        private Form CreateStaffDialog(
            string heading,
            string id,
            string name,
            string email,
            string department,
            string role,
            string phone,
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

            // Staff ID
            AddDialogLabel(contentPanel, "Staff ID", 25, 15);

            TextBox txtID = AddTextBox(
                contentPanel, "txtID", id, 25, 40);

            txtID.ReadOnly = heading == "Edit Staff";

            // Full Name
            AddDialogLabel(contentPanel, "Full Name", 25, 90);

            AddTextBox(
                contentPanel, "txtName", name, 25, 115);

            // Email
            AddDialogLabel(contentPanel, "Email", 25, 165);

            AddTextBox(
                contentPanel, "txtEmail", email, 25, 190);

            // Department
            AddDialogLabel(contentPanel, "Department", 25, 240);

            ComboBox cmbDept = CreateComboBox(
                "cmbDepartment", 25, 265);

            cmbDept.Items.AddRange(new object[]
            {
                "Computer Science",
                "Electrical Engineering",
                "Software Engineering",
                "Business Administration",
                "Administration",
                "Finance"
            });

            if (department != "")
                cmbDept.SelectedItem = department;
            else
                cmbDept.SelectedIndex = 0;

            contentPanel.Controls.Add(cmbDept);

            // Role
            AddDialogLabel(contentPanel, "Role", 25, 315);

            ComboBox cmbRole = CreateComboBox(
                "cmbRole", 25, 340);

            cmbRole.Items.AddRange(new object[]
            {
                "IT Support",
                "Finance Officer",
                "Technician",
                "Administrator",
                "Support Officer",
                "Department Staff"
            });

            if (role != "")
                cmbRole.SelectedItem = role;
            else
                cmbRole.SelectedIndex = 0;

            contentPanel.Controls.Add(cmbRole);

            // Phone
            AddDialogLabel(contentPanel, "Phone", 25, 390);

            AddTextBox(
                contentPanel, "txtPhone", phone, 25, 415);

            // Status
            AddDialogLabel(contentPanel, "Status", 25, 465);

            ComboBox cmbStatus = CreateComboBox(
                "cmbStatus", 25, 490);

            cmbStatus.Items.AddRange(new object[]
            {
                "Active",
                "Inactive"
            });

            if (status != "")
                cmbStatus.SelectedItem = status;
            else
                cmbStatus.SelectedIndex = 0;

            contentPanel.Controls.Add(cmbStatus);

            // Save button
            Button btnSave = CreateButton("Save", teal);
            btnSave.Location = new Point(25, 550);
            btnSave.Size = new Size(150, 38);

            btnSave.Click += (s, e) =>
            {
                string staffID =
                    contentPanel.Controls["txtID"].Text.Trim();

                string staffName =
                    contentPanel.Controls["txtName"].Text.Trim();

                string staffEmail =
                    contentPanel.Controls["txtEmail"].Text.Trim();

                string staffPhone =
                    contentPanel.Controls["txtPhone"].Text.Trim();

                if (staffID == "" || staffName == "" ||
                    staffEmail == "" || staffPhone == "")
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

            btnCancel.Location = new Point(195, 550);
            btnCancel.Size = new Size(150, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // Create dropdown
        private ComboBox CreateComboBox(
            string name, int x, int y)
        {
            ComboBox cmb = new ComboBox();

            cmb.Name = name;
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(350, 30);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            return cmb;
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
