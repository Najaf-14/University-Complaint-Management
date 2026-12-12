
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UniComplainManagement.Forms.Student
{
    public partial class ComplaintDetails : Form
    {
        private Color navy = Color.FromArgb(23, 59, 99);
        private Color teal = Color.FromArgb(13, 148, 136);
        private Color light = Color.FromArgb(244, 248, 252);
        private Color gray = Color.FromArgb(100, 116, 139);

        private string complaintId;
        private string currentStudentId;

        private Label lblIdValue;
        private Label lblTitleValue;
        private Label lblCategoryValue;
        private Label lblDateValue;
        private Label lblPriorityValue;
        private Label lblStatusValue;
        private Label lblLocationValue;
        private TextBox txtDescription;

        public ComplaintDetails(
            string id, string complaintTitle,
            string complaintCategory, string complaintDate,
            string complaintStatus)
        {
            InitializeComponent();

            complaintId = id;

            BuildForm();
            LoadComplaintDetails();
        }

        private void BuildForm()
        {
            this.Text = "Complaint Details";
            this.Size = new Size(850, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = light;
            this.Font = new Font("Segoe UI", 10);

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 100;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Complaint Details";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 20);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "View complete information about your complaint.";
            subtitle.ForeColor = gray;
            subtitle.Location = new Point(33, 65);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            // Details Panel
            Panel card = new Panel();
            card.Location = new Point(40, 125);
            card.Size = new Size(750, 490);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            // Complaint information
            AddDetail(card, "Complaint ID", 30, 25, out lblIdValue);
            AddDetail(card, "Complaint Title", 30, 75, out lblTitleValue);
            AddDetail(card, "Category", 30, 125, out lblCategoryValue);
            AddDetail(card, "Submitted Date", 30, 175, out lblDateValue);
            AddDetail(card, "Priority", 30, 225, out lblPriorityValue);
            AddDetail(card, "Current Status", 30, 275, out lblStatusValue);
            AddDetail(card, "Location", 30, 325, out lblLocationValue);

            // Description heading
            Label lblDescription = new Label();
            lblDescription.Text = "Complaint Description";
            lblDescription.Location = new Point(30, 375);
            lblDescription.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDescription.ForeColor = navy;
            lblDescription.AutoSize = true;
            card.Controls.Add(lblDescription);

            // Description textbox
            txtDescription = new TextBox();
            txtDescription.Location = new Point(220, 375);
            txtDescription.Size = new Size(490, 85);
            txtDescription.Multiline = true;
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.BackColor = Color.White;
            txtDescription.ForeColor = gray;
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            card.Controls.Add(txtDescription);

            // Back Button
            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new Point(40, 635);
            btnBack.Size = new Size(130, 42);
            btnBack.BackColor = teal;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(btnBack);
        }

        // Create detail labels
        private void AddDetail(
            Panel parent,
            string labelText,
            int x,
            int y,
            out Label valueLabel)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(x, y);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = navy;
            lbl.AutoSize = true;
            parent.Controls.Add(lbl);

            valueLabel = new Label();
            valueLabel.Text = "Loading...";
            valueLabel.Location = new Point(x + 190, y);
            valueLabel.Font = new Font("Segoe UI", 10);
            valueLabel.ForeColor = gray;
            valueLabel.AutoSize = true;
            valueLabel.MaximumSize = new Size(490, 0);
            parent.Controls.Add(valueLabel);
        }

        // Load complaint information from database
        private void LoadComplaintDetails()
        {
            try
            {
                string safeComplaintId = complaintId.Replace("'", "''");

                string query =
                    "SELECT ComplaintCode, Title, Category, " +
                    "SubmittedAt, Priority, Status, Location, Description " +
                    "FROM Complaints " +
                    "WHERE ComplaintCode = '" + safeComplaintId + "'";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblIdValue.Text =
                                    reader["ComplaintCode"].ToString();

                                lblTitleValue.Text =
                                    reader["Title"].ToString();

                                lblCategoryValue.Text =
                                    reader["Category"] == DBNull.Value
                                    ? "Not specified"
                                    : reader["Category"].ToString();

                                lblDateValue.Text =
                                    Convert.ToDateTime(reader["SubmittedAt"])
                                    .ToString("dd-MMM-yyyy");

                                lblPriorityValue.Text =
                                    reader["Priority"].ToString();

                                lblStatusValue.Text =
                                    reader["Status"].ToString();

                                lblLocationValue.Text =
                                    reader["Location"] == DBNull.Value ||
                                    string.IsNullOrWhiteSpace(reader["Location"].ToString())
                                    ? "Not specified"
                                    : reader["Location"].ToString();

                                txtDescription.Text =
                                    reader["Description"].ToString();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Complaint not found.",
                                    "Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load complaint details.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
