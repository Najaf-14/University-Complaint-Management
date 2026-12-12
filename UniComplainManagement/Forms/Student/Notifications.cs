using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class Notifications : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private FlowLayoutPanel notificationPanel;
        private string currentStudentId;

        public Notifications() : this("")
        {
        }

        public Notifications(string studentId)
        {
            InitializeComponent();

            currentStudentId = studentId;

            BuildForm();
            LoadNotifications();
        }

        private void BuildForm()
        {
            this.Text = "Notifications";
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(760, 500);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Main panel (added first so Top header docks cleanly above it)
            Panel main = new Panel();
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(25, 20, 25, 20);
            main.BackColor = light;
            this.Controls.Add(main);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Notifications";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Stay updated about your complaints.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Mark all as read button
            Button btnMarkAll = new Button();
            btnMarkAll.Text = "Mark All as Read";
            btnMarkAll.Size = new Size(160, 38);
            btnMarkAll.Location = new Point(25, 20);
            btnMarkAll.BackColor = navy;
            btnMarkAll.ForeColor = Color.White;
            btnMarkAll.FlatStyle = FlatStyle.Flat;
            btnMarkAll.FlatAppearance.BorderSize = 0;
            btnMarkAll.Cursor = Cursors.Hand;

            btnMarkAll.Click += BtnMarkAll_Click;

            main.Controls.Add(btnMarkAll);

            // Notification list
            notificationPanel = new FlowLayoutPanel();
            notificationPanel.Location = new Point(25, 72);
            notificationPanel.Size = new Size(
                main.ClientSize.Width - 50,
                main.ClientSize.Height - 142
            );

            notificationPanel.Anchor =
                AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;

            notificationPanel.FlowDirection = FlowDirection.TopDown;
            notificationPanel.WrapContents = false;
            notificationPanel.AutoScroll = true;
            notificationPanel.BackColor = light;
            notificationPanel.Resize += NotificationPanel_Resize;

            main.Controls.Add(notificationPanel);

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back to Dashboard";
            btnBack.Size = new Size(170, 40);
            btnBack.Location = new Point(25, main.ClientSize.Height - 55);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = teal;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;

            btnBack.Click += (s, e) => this.Close();

            main.Controls.Add(btnBack);
        }

        private void NotificationPanel_Resize(object sender, EventArgs e)
        {
            int cardWidth = Math.Max(400, notificationPanel.ClientSize.Width - 24);

            foreach (Control ctrl in notificationPanel.Controls)
            {
                if (ctrl is Panel card)
                {
                    card.Width = cardWidth;
                    PositionRightLabels(card);
                }
            }
        }

        private void PositionRightLabels(Panel card)
        {
            foreach (Control c in card.Controls)
            {
                if (c.Name == "lblDate")
                {
                    c.Location = new Point(Math.Max(200, card.Width - 130), 15);
                }
                else if (c.Name == "unread")
                {
                    c.Location = new Point(Math.Max(200, card.Width - 130), 48);
                }
            }
        }

        // Load notifications from database
        private void LoadNotifications()
        {
            if (string.IsNullOrWhiteSpace(currentStudentId))
            {
                MessageBox.Show(
                    "Student ID was not provided.",
                    "Student Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                string safeStudentId = currentStudentId.Replace("'", "''");

                string query =
                    "SELECT " +
                    "n.NotificationID, " +
                    "n.Title, " +
                    "n.Message, " +
                    "n.CreatedAt, " +
                    "n.IsRead, " +
                    "n.StudentID, " +
                    "n.IsForAllStudents " +
                    "FROM Notifications n " +
                    "WHERE n.StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" + safeStudentId + "'" +
                    ") " +
                    "OR n.IsForAllStudents = 1 " +
                    "ORDER BY n.CreatedAt DESC";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        notificationPanel.Controls.Clear();

                        if (dt.Rows.Count == 0)
                        {
                            Label lblEmpty = new Label();

                            lblEmpty.Text = "You have no notifications yet.";
                            lblEmpty.Font = new Font("Segoe UI", 12);
                            lblEmpty.ForeColor = gray;
                            lblEmpty.AutoSize = true;
                            lblEmpty.Margin = new Padding(10, 20, 0, 0);

                            notificationPanel.Controls.Add(lblEmpty);
                            return;
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            int notificationId =
                                Convert.ToInt32(row["NotificationID"]);

                            string title = row["Title"].ToString();
                            string message = row["Message"].ToString();

                            string date =
                                Convert.ToDateTime(row["CreatedAt"])
                                .ToString("dd-MMM-yyyy");

                            bool isRead = Convert.ToBoolean(row["IsRead"]);

                            bool isGlobal =
                                Convert.ToBoolean(row["IsForAllStudents"]);

                            AddNotification(
                                notificationId,
                                title,
                                message,
                                date,
                                isRead,
                                isGlobal
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load notifications.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Create notification card
        private void AddNotification(
            int notificationId,
            string title,
            string message,
            string date,
            bool isRead,
            bool isGlobal)
        {
            int cardWidth = Math.Max(400, notificationPanel.ClientSize.Width - 24);

            Panel card = new Panel();

            card.Size = new Size(cardWidth, 95);

            card.BackColor = isRead
                ? Color.White
                : Color.FromArgb(232, 243, 250);

            card.Margin = new Padding(0, 0, 0, 12);

            // Store notification information
            card.Tag = notificationId;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = navy;
            lblTitle.Location = new Point(15, 12);
            lblTitle.AutoSize = true;
            card.Controls.Add(lblTitle);

            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Font = new Font("Segoe UI", 9);
            lblMessage.ForeColor = gray;
            lblMessage.Location = new Point(15, 42);
            lblMessage.AutoSize = true;
            lblMessage.MaximumSize = new Size(650, 0);
            card.Controls.Add(lblMessage);

            Label lblDate = new Label();
            lblDate.Name = "lblDate";
            lblDate.Text = date;
            lblDate.Font = new Font("Segoe UI", 8);
            lblDate.ForeColor = gray;
            lblDate.Location = new Point(Math.Max(200, card.Width - 130), 15);
            lblDate.AutoSize = true;
            card.Controls.Add(lblDate);

            Label lblRead = new Label();
            lblRead.Name = "unread";

            lblRead.Text = isRead ? "Read" : "Unread";

            lblRead.Font = new Font("Segoe UI", 8, FontStyle.Bold);

            lblRead.ForeColor = isRead ? gray : teal;

            lblRead.Location = new Point(Math.Max(200, card.Width - 130), 48);
            lblRead.AutoSize = true;

            card.Controls.Add(lblRead);

            // Identify general notifications
            if (isGlobal)
            {
                card.Tag = notificationId;
            }

            notificationPanel.Controls.Add(card);
        }

        // Mark personal notifications as read
        private void BtnMarkAll_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentStudentId))
                return;

            try
            {
                string safeStudentId = currentStudentId.Replace("'", "''");

                string query =
                    "UPDATE Notifications " +
                    "SET IsRead = 1 " +
                    "WHERE StudentID = (" +
                        "SELECT StudentID FROM Students " +
                        "WHERE RegistrationNumber = '" + safeStudentId + "'" +
                    ") " +
                    "AND IsRead = 0";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadNotifications();

                MessageBox.Show(
                    "Your personal notifications have been marked as read.",
                    "Notifications",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update notifications.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}