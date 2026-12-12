
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class StudentProfile : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private string currentStudentId;

        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private ComboBox cmbDepartment;
        private ComboBox cmbSemester;

        public StudentProfile() : this("Student")
        {
        }

        public StudentProfile(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildForm();
            LoadDepartments();
            LoadProfile();
        }

        private void BuildForm()
        {
            this.Text = "My Profile";
            this.Size = new Size(850, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 105;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "My Profile";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "View and update your personal information.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Profile Card
            Panel card = new Panel();
            card.Location = new Point(55, 135);
            card.Size = new Size(710, 440);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            // Profile Icon
            Label avatar = new Label();
            avatar.Text = "S";
            avatar.Size = new Size(75, 75);
            avatar.Location = new Point(30, 25);
            avatar.BackColor = navy;
            avatar.ForeColor = Color.White;
            avatar.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            avatar.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(avatar);

            Label profileTitle = new Label();
            profileTitle.Text = "Student Information";
            profileTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            profileTitle.ForeColor = navy;
            profileTitle.Location = new Point(125, 35);
            profileTitle.AutoSize = true;
            card.Controls.Add(profileTitle);

            Label idLabel = new Label();
            idLabel.Text = "Student ID: " + currentStudentId;
            idLabel.ForeColor = gray;
            idLabel.Location = new Point(127, 65);
            idLabel.AutoSize = true;
            card.Controls.Add(idLabel);

            // Full Name
            AddLabel(card, "Full Name", 35, 135);
            txtName = AddTextBox(card, "", 35, 160);

            // Email
            AddLabel(card, "Email Address", 365, 135);
            txtEmail = AddTextBox(card, "", 365, 160);

            // Phone
            AddLabel(card, "Phone Number", 35, 225);
            txtPhone = AddTextBox(card, "", 35, 250);

            // Department
            AddLabel(card, "Department", 365, 225);

            cmbDepartment = new ComboBox();
            cmbDepartment.Location = new Point(365, 250);
            cmbDepartment.Size = new Size(280, 32);
            cmbDepartment.Font = new Font("Segoe UI", 10);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            card.Controls.Add(cmbDepartment);

            // Semester
            AddLabel(card, "Semester", 35, 315);

            cmbSemester = new ComboBox();
            cmbSemester.Location = new Point(35, 340);
            cmbSemester.Size = new Size(280, 32);
            cmbSemester.Font = new Font("Segoe UI", 10);
            cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList;

            for (int i = 1; i <= 8; i++)
            {
                cmbSemester.Items.Add(i);
            }

            card.Controls.Add(cmbSemester);

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = "Save Changes";
            btnSave.Location = new Point(365, 350);
            btnSave.Size = new Size(145, 42);
            btnSave.BackColor = teal;
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;

            card.Controls.Add(btnSave);

            // Back Button
            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Location = new Point(55, 600);
            btnBack.Size = new Size(175, 42);
            btnBack.BackColor = navy;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(btnBack);
        }

        // Create Labels
        private void AddLabel(Panel parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.ForeColor = navy;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            parent.Controls.Add(lbl);
        }

        // Create TextBoxes
        private TextBox AddTextBox(
            Panel parent, string value, int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Text = value;
            txt.Location = new Point(x, y);
            txt.Size = new Size(280, 32);
            txt.Font = new Font("Segoe UI", 10);
            parent.Controls.Add(txt);

            return txt;
        }

        // Load Departments from Database
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT DepartmentID, DepartmentName " +
                        "FROM Departments " +
                        "WHERE Status = 'Active' " +
                        "ORDER BY DepartmentName";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbDepartment.DataSource = dt;
                    cmbDepartment.DisplayMember = "DepartmentName";
                    cmbDepartment.ValueMember = "DepartmentID";
                    cmbDepartment.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading departments:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Load Student Profile
        private void LoadProfile()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentStudentId) ||
                    currentStudentId == "Student")
                {
                    MessageBox.Show("Valid Student ID is required.");
                    return;
                }

                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT s.FullName, s.Email, s.Phone, " +
                        "s.DepartmentID, s.Semester " +
                        "FROM Students s " +
                        "WHERE s.RegistrationNumber = '" +
                        safeStudentId + "'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text =
                                reader["FullName"].ToString();

                            txtEmail.Text =
                                reader["Email"].ToString();

                            txtPhone.Text =
                                reader["Phone"] == DBNull.Value
                                ? ""
                                : reader["Phone"].ToString();

                            // Select student's department
                            if (reader["DepartmentID"] != DBNull.Value)
                            {
                                cmbDepartment.SelectedValue =
                                    Convert.ToInt32(reader["DepartmentID"]);
                            }
                            else
                            {
                                cmbDepartment.SelectedIndex = -1;
                            }

                            // Select student's semester
                            if (reader["Semester"] != DBNull.Value)
                            {
                                int semester =
                                    Convert.ToInt32(reader["Semester"]);

                                cmbSemester.SelectedItem = semester;
                            }
                            else
                            {
                                cmbSemester.SelectedIndex = -1;
                            }
                        }
                        else
                        {
                            MessageBox.Show(
                                "Student record not found.",
                                "Profile",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading profile:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Save Updated Profile
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                cmbDepartment.SelectedIndex == -1 ||
                cmbSemester.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please fill in all profile fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!txtEmail.Text.Contains("@") ||
                !txtEmail.Text.Contains("."))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                string safeStudentId =
                    currentStudentId.Replace("'", "''");

                string safeName =
                    txtName.Text.Trim().Replace("'", "''");

                string safeEmail =
                    txtEmail.Text.Trim().Replace("'", "''");

                string safePhone =
                    txtPhone.Text.Trim().Replace("'", "''");

                int departmentId =
                    Convert.ToInt32(cmbDepartment.SelectedValue);

                int semester =
                    Convert.ToInt32(cmbSemester.SelectedItem);

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check duplicate email
                    string checkQuery =
                        "SELECT COUNT(*) FROM Students " +
                        "WHERE Email = '" + safeEmail + "' " +
                        "AND RegistrationNumber <> '" +
                        safeStudentId + "'";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con))
                    {
                        int emailExists =
                            Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (emailExists > 0)
                        {
                            MessageBox.Show(
                                "This email address is already registered.",
                                "Duplicate Email",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }
                    }

                    // Update Student Record
                    string updateQuery =
                        "UPDATE Students SET " +
                        "FullName = '" + safeName + "', " +
                        "Email = '" + safeEmail + "', " +
                        "Phone = '" + safePhone + "', " +
                        "DepartmentID = " + departmentId + ", " +
                        "Semester = " + semester + " " +
                        "WHERE RegistrationNumber = '" +
                        safeStudentId + "'";

                    using (SqlCommand updateCmd =
                        new SqlCommand(updateQuery, con))
                    {
                        int result = updateCmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Profile information updated successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadProfile();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Profile could not be updated.",
                                "Update Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating profile:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
