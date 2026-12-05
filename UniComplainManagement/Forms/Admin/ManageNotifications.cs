
using System;
using System.Drawing;
using System.Windows.Forms;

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

            // Search and filter panel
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

            // Notifications table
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

            // Send notification
            Button btnSend = CreateButton("Send Notification", teal);
            btnSend.Location = new Point(25, 640);
            btnSend.Size = new Size(175, 40);
            btnSend.Click += (s, e) => SendNotification();
            this.Controls.Add(btnSend);

            // View notification
            Button btnView = CreateButton("View Details", navy);
            btnView.Location = new Point(215, 640);
            btnView.Size = new Size(145, 40);
            btnView.Click += (s, e) => ViewNotification();
            this.Controls.Add(btnView);

            // Delete notification
            Button btnDelete = CreateButton(
                "Delete Notification", Color.FromArgb(153, 45, 55));

            btnDelete.Location = new Point(375, 640);
            btnDelete.Size = new Size(180, 40);
            btnDelete.Click += (s, e) => DeleteNotification();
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

        // Load sample notifications
        private void LoadNotifications()
        {
            grid.Rows.Clear();

            grid.Rows.Add(
                "NOT-001",
                "Complaint Status Updated",
                "Your complaint CMP-001 is now In Progress.",
                "Complaint Update",
                "STU-001",
                "20-Nov-2026");

            grid.Rows.Add(
                "NOT-002",
                "System Maintenance",
                "The university portal will undergo scheduled maintenance.",
                "Maintenance",
                "All Students",
                "21-Nov-2026");

            grid.Rows.Add(
                "NOT-003",
                "Fee Submission Reminder",
                "Please submit your semester fee before the deadline.",
                "Important",
                "All Students",
                "22-Nov-2026");

            grid.Rows.Add(
                "NOT-004",
                "Complaint Resolved",
                "Your complaint CMP-003 has been resolved.",
                "Complaint Update",
                "STU-003",
                "23-Nov-2026");

            grid.Rows.Add(
                "NOT-005",
                "Welcome Announcement",
                "Welcome to the University Complaint Management System.",
                "General Announcement",
                "All Students",
                "24-Nov-2026");
        }

        // Search and filter
        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string type = cmbType.Text;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string id =
                    row.Cells["ID"].Value.ToString().ToLower();

                string title =
                    row.Cells["Title"].Value.ToString().ToLower();

                string message =
                    row.Cells["Message"].Value.ToString().ToLower();

                string recipient =
                    row.Cells["Recipient"].Value.ToString().ToLower();

                string rowType =
                    row.Cells["Type"].Value.ToString();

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

        // Reset filters
        private void ResetFilters()
        {
            txtSearch.Clear();
            cmbType.SelectedIndex = 0;
            ApplyFilters();
        }

        // Send notification
        private void SendNotification()
        {
            using (Form dialog = CreateNotificationDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Panel panel = (Panel)dialog.Controls["contentPanel"];

                    string id = "NOT-" +
                        DateTime.Now.ToString("yyyyMMddHHmmss");

                    string title =
                        panel.Controls["txtTitle"].Text.Trim();

                    string message =
                        panel.Controls["txtMessage"].Text.Trim();

                    string type =
                        panel.Controls["cmbType"].Text;

                    string recipient =
                        panel.Controls["cmbRecipient"].Text;

                    string date =
                        DateTime.Now.ToString("dd-MMM-yyyy");

                    grid.Rows.Add(
                        id, title, message, type, recipient, date);

                    MessageBox.Show(
                        "Notification added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        // Create notification dialog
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
            AddDialogLabel(contentPanel, "Notification Title", 25, 20);

            AddTextBox(
                contentPanel, "txtTitle", "", 25, 45);

            // Message
            AddDialogLabel(contentPanel, "Message", 25, 100);

            TextBox txtMessage = new TextBox();
            txtMessage.Name = "txtMessage";
            txtMessage.Location = new Point(25, 125);
            txtMessage.Size = new Size(360, 100);
            txtMessage.Multiline = true;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Font = new Font("Segoe UI", 10);
            contentPanel.Controls.Add(txtMessage);

            // Type
            AddDialogLabel(contentPanel, "Notification Type", 25, 245);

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
            AddDialogLabel(contentPanel, "Recipient", 25, 320);

            ComboBox cmbRecipient = new ComboBox();
            cmbRecipient.Name = "cmbRecipient";
            cmbRecipient.Location = new Point(25, 345);
            cmbRecipient.Size = new Size(360, 30);
            cmbRecipient.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbRecipient.Items.AddRange(new object[]
            {
                "All Students",
                "STU-001",
                "STU-002",
                "STU-003",
                "STU-004",
                "STU-005"
            });

            cmbRecipient.SelectedIndex = 0;
            contentPanel.Controls.Add(cmbRecipient);

            // Save button
            Button btnSave = CreateButton("Send", teal);
            btnSave.Location = new Point(25, 405);
            btnSave.Size = new Size(150, 38);

            btnSave.Click += (s, e) =>
            {
                string title =
                    contentPanel.Controls["txtTitle"].Text.Trim();

                string message =
                    contentPanel.Controls["txtMessage"].Text.Trim();

                if (title == "" || message == "")
                {
                    MessageBox.Show("Please enter a title and message.");
                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            contentPanel.Controls.Add(btnSave);

            // Cancel button
            Button btnCancel = CreateButton(
                "Cancel", Color.FromArgb(100, 116, 139));

            btnCancel.Location = new Point(195, 405);
            btnCancel.Size = new Size(150, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            contentPanel.Controls.Add(btnCancel);

            dialog.CancelButton = btnCancel;

            return dialog;
        }

        // View notification details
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

        // Delete notification
        private void DeleteNotification()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a notification first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this notification?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                grid.Rows.RemoveAt(grid.SelectedRows[0].Index);

                MessageBox.Show("Notification deleted successfully.");
            }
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
            txt.Size = new Size(360, 28);
            txt.Font = new Font("Segoe UI", 10);

            panel.Controls.Add(txt);

            return txt;
        }
    }
}
