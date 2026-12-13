
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using UniComplainManagement;

namespace UniComplainManagement.Forms.Admin
{
    public partial class ManageNotifications : Form
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbType;

        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color background = Color.FromArgb(244, 248, 252);

        public ManageNotifications()
        {
            InitializeComponent();
            BuildForm();
            LoadNotifications();
        }

        private void BuildForm()
        {
            this.Text = "Manage Notifications";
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
            heading.Text = "Manage Notifications";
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

            // Search and Filter Panel
            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(25, 100);
            filterPanel.Size = new Size(1135, 105);
            filterPanel.BackColor = Color.White;
            this.Controls.Add(filterPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Search Notification";
            lblSearch.Location = new Point(20, 12);
            lblSearch.AutoSize = true;
            filterPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 40);
            txtSearch.Size = new Size(350, 30);
            filterPanel.Controls.Add(txtSearch);

            Label lblType = new Label();
            lblType.Text = "Notification Type";
            lblType.Location = new Point(410, 12);
            lblType.AutoSize = true;
            filterPanel.Controls.Add(lblType);

            cmbType = new ComboBox();
            cmbType.Location = new Point(410, 40);
            cmbType.Size = new Size(200, 30);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbType.Items.AddRange(new object[]
            {
                "All",
                "Complaint Update",
                "General Announcement",
                "Maintenance",
                "Important"
            });

            cmbType.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbType);

            Button btnSearch = CreateButton("Search", teal);
            btnSearch.Location = new Point(640, 38);
            btnSearch.Size = new Size(110, 35);
            btnSearch.Click += (s, e) => ApplyFilters();
            filterPanel.Controls.Add(btnSearch);

            Button btnReset = CreateButton(
                "Reset", Color.FromArgb(100, 116, 139));

            btnReset.Location = new Point(765, 38);
            btnReset.Size = new Size(100, 35);
            btnReset.Click += (s, e) => ResetFilters();
            filterPanel.Controls.Add(btnReset);

            // Notifications Grid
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

            grid.Columns.Add("ID", "Notification ID");
            grid.Columns.Add("Title", "Title");
            grid.Columns.Add("Message", "Message");
            grid.Columns.Add("Type", "Type");
            grid.Columns.Add("Recipient", "Recipient");
            grid.Columns.Add("Date", "Date");

            this.Controls.Add(grid);

            // Send Notification
            Button btnSend = CreateButton("Send Notification", teal);
            btnSend.Location = new Point(25, 640);
            btnSend.Size = new Size(175, 40);
            btnSend.Click += (s, e) => SendNotification();
            this.Controls.Add(btnSend);

            // View Notification
            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(215, 640);
            btnView.Size = new Size(145, 40);
            btnView.Click += (s, e) => ViewNotification();
            this.Controls.Add(btnView);

            // Delete Notification
            Button btnDelete = CreateButton(
                "Delete Notification", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(375, 640);
            btnDelete.Size = new Size(180, 40);
            btnDelete.Click += (s, e) => DeleteNotification();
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

        // Load Notifications From Database
        private void LoadNotifications()
        {
            grid.Rows.Clear();

            try
            {
                string query =
                    "SELECT n.NotificationID, n.Title, n.Message, " +
                    "COALESCE(n.NotificationType, 'General Announcement') " +
                    "AS NotificationType, " +

                    "CASE WHEN n.IsForAllStudents = 1 " +
                    "THEN 'All Students' " +
                    "ELSE COALESCE(s.RegistrationNumber, 'Unknown') " +
                    "END AS Recipient, " +

                    "CONVERT(VARCHAR(11), n.CreatedAt, 106) AS NotificationDate " +

                    "FROM Notifications n " +
                    "LEFT JOIN Students s ON n.StudentID = s.StudentID " +
                    "ORDER BY n.CreatedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grid.Rows.Add(
                                reader["NotificationID"].ToString(),
                                reader["Title"].ToString(),
                                reader["Message"].ToString(),
                                reader["NotificationType"].ToString(),
                                reader["Recipient"].ToString(),
                                reader["NotificationDate"].ToString()
                            );
                        }
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load notifications.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Search and Filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string type = cmbType.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id = Convert.ToString(
                    row.Cells["ID"].Value).ToLower();

                string title = Convert.ToString(
                    row.Cells["Title"].Value).ToLower();

                string message = Convert.ToString(
                    row.Cells["Message"].Value).ToLower();

                string recipient = Convert.ToString(
                    row.Cells["Recipient"].Value).ToLower();

                string rowType = Convert.ToString(
                    row.Cells["Type"].Value);

                bool matchesSearch =
                    id.Contains(search) ||
                    title.Contains(search) ||
                    message.Contains(search) ||
                    recipient.Contains(search);

                bool matchesType =
                    type == "All" || rowType == type;

                row.Visible = matchesSearch && matchesType;
            }
        }

        // Reset Filters
        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbType.SelectedIndex = 0;
            ApplyFilters();
        }

        // Send Notification
        private void SendNotification()
        {
            using (Form dialog = CreateNotificationDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        Panel panel =
                            (Panel)dialog.Controls["contentPanel"];

                        string title =
                            panel.Controls["txtTitle"].Text.Trim();

                        string message =
                            panel.Controls["txtMessage"].Text.Trim();

                        string type =
                            ((ComboBox)panel.Controls["cmbType"]).Text;

                        string recipient =
                            ((ComboBox)panel.Controls["cmbRecipient"]).Text;

                        string safeTitle = Safe(title);
                        string safeMessage = Safe(message);
                        string safeType = Safe(type);
                        string safeRecipient = Safe(recipient);

                        string query;

                        if (recipient == "All Students")
                        {
                            query =
                                "INSERT INTO Notifications " +
                                "(StudentID, Title, Message, NotificationType, " +
                                "IsForAllStudents, IsRead, CreatedAt) " +

                                "VALUES (NULL, '" + safeTitle + "', '" +
                                safeMessage + "', '" + safeType +
                                "', 1, 0, GETDATE())";
                        }
                        else
                        {
                            query =
                                "INSERT INTO Notifications " +
                                "(StudentID, Title, Message, NotificationType, " +
                                "IsForAllStudents, IsRead, CreatedAt) " +

                                "SELECT StudentID, '" + safeTitle + "', '" +
                                safeMessage + "', '" + safeType +
                                "', 0, 0, GETDATE() " +

                                "FROM Students " +
                                "WHERE RegistrationNumber = '" +
                                safeRecipient + "'";
                        }

                        using (SqlConnection con =
                            DBConnection.GetConnection())
                        {
                            con.Open();

                            using (SqlCommand cmd =
                                new SqlCommand(query, con))
                            {
                                int result = cmd.ExecuteNonQuery();

                                if (result == 0)
                                {
                                    MessageBox.Show(
                                        "Notification was not saved. " +
                                        "Please check the selected student.");

                                    return;
                                }
                            }
                        }

                        MessageBox.Show(
                            "Notification sent successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        LoadNotifications();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to send notification.\n\n" + ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Create Notification Dialog
        private Form CreateNotificationDialog()
        {
            Form dialog = new Form();

            dialog.Text = "Send Notification";
            dialog.Size = new Size(450, 550);
            dialog.MinimumSize = new Size(450, 550);
            dialog.MaximumSize = new Size(450, 550);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.BackColor = Color.White;

            Panel contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.AutoScrollMinSize = new Size(0, 520);
            contentPanel.BackColor = Color.White;

            dialog.Controls.Add(contentPanel);

            // Title
            AddDialogLabel(
                contentPanel, "Notification Title", 25, 20);

            AddTextBox(
                contentPanel, "txtTitle", "", 25, 45);

            // Message
            AddDialogLabel(
                contentPanel, "Message", 25, 100);

            TextBox txtMessage = new TextBox();
            txtMessage.Name = "txtMessage";
            txtMessage.Location = new Point(25, 125);
            txtMessage.Size = new Size(360, 100);
            txtMessage.Multiline = true;
            txtMessage.MaxLength = 4000;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Font = new Font("Segoe UI", 10);

            contentPanel.Controls.Add(txtMessage);

            // Type
            AddDialogLabel(
                contentPanel, "Notification Type", 25, 245);

            ComboBox cmbType = new ComboBox();
            cmbType.Name = "cmbType";
            cmbType.Location = new Point(25, 270);
            cmbType.Size = new Size(360, 30);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbType.Items.AddRange(new object[]
            {
                "Complaint Update",
                "General Announcement",
                "Maintenance",
                "Important"
            });

            cmbType.SelectedIndex = 0;
            contentPanel.Controls.Add(cmbType);

            // Recipient
            AddDialogLabel(
                contentPanel, "Recipient", 25, 320);

            ComboBox cmbRecipient = new ComboBox();
            cmbRecipient.Name = "cmbRecipient";
            cmbRecipient.Location = new Point(25, 345);
            cmbRecipient.Size = new Size(360, 30);
            cmbRecipient.DropDownStyle = ComboBoxStyle.DropDownList;

            contentPanel.Controls.Add(cmbRecipient);

            // Load Actual Students
            LoadStudentRecipients(cmbRecipient);

            // Save Button
            Button btnSave = CreateButton("Send", teal);
            btnSave.Location = new Point(25, 405);
            btnSave.Size = new Size(150, 38);

            btnSave.Click += (s, e) =>
            {
                string notificationTitle =
                    contentPanel.Controls["txtTitle"].Text.Trim();

                string notificationMessage =
                    contentPanel.Controls["txtMessage"].Text.Trim();

                if (string.IsNullOrWhiteSpace(notificationTitle))
                {
                    MessageBox.Show("Please enter a notification title.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(notificationMessage))
                {
                    MessageBox.Show("Please enter a notification message.");
                    return;
                }

                if (cmbRecipient.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a recipient.");
                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            contentPanel.Controls.Add(btnSave);

            // Cancel Button
            Button btnCancel = CreateButton(
                "Cancel", Color.FromArgb(100, 116, 139));

            btnCancel.Location = new Point(195, 405);
            btnCancel.Size = new Size(150, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // Load Actual Student Registration Numbers
        private void LoadStudentRecipients(ComboBox cmbRecipient)
        {
            cmbRecipient.Items.Clear();

            cmbRecipient.Items.Add("All Students");

            try
            {
                string query =
                    "SELECT RegistrationNumber " +
                    "FROM Students " +
                    "ORDER BY RegistrationNumber";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbRecipient.Items.Add(
                                reader["RegistrationNumber"].ToString());
                        }
                    }
                }

                cmbRecipient.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load student recipients.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // View Notification Details
        private void ViewNotification()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a notification first.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            string details =
                "Notification ID: " + row.Cells["ID"].Value +
                "\nTitle: " + row.Cells["Title"].Value +
                "\nType: " + row.Cells["Type"].Value +
                "\nRecipient: " + row.Cells["Recipient"].Value +
                "\nDate: " + row.Cells["Date"].Value +
                "\n\nMessage:\n" + row.Cells["Message"].Value;

            MessageBox.Show(
                details,
                "Notification Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Delete Notification From Database
        private void DeleteNotification()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a notification first.");
                return;
            }

            int notificationId = Convert.ToInt32(
                grid.SelectedRows[0].Cells["ID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this notification?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string query =
                    "DELETE FROM Notifications " +
                    "WHERE NotificationID = " + notificationId;

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show(
                                "Notification deleted successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            LoadNotifications();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Notification was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete notification.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Escape Apostrophes
        private string Safe(string value)
        {
            return value.Replace("'", "''");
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
            txt.Size = new Size(360, 28);
            txt.Font = new Font("Segoe UI", 10);

            panel.Controls.Add(txt);

            return txt;
        }
    }
}
