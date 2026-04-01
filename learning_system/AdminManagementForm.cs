using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class AdminManagementForm : Form
    {
        private TabControl tcAdmin;
        private TabPage tpUsers, tpCourses;
        private DataGridView dgvUsers, dgvCourses;
        private Button btnRemoveUser;
        private Label lblHeader;

        public AdminManagementForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin: System Hub";
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.Background;
            this.ForeColor = Theme.TextPrimary;
            this.Font = new Font("Segoe UI", 12);

            lblHeader = new Label();
            lblHeader.Text = "ADMINISTRATIVE CONTROL CENTER";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 80;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Padding = new Padding(30, 0, 0, 0);
            lblHeader.BackColor = Theme.PrimaryAccent;
            lblHeader.ForeColor = Theme.TextPrimary;

            tcAdmin = new TabControl();
            tcAdmin.Dock = DockStyle.Fill;
            tcAdmin.Padding = new Point(30, 15);

            tpUsers = new TabPage("SYSTEM USERS");
            tpUsers.BackColor = Theme.DeepCard; 
            
            Panel pnlUsersActions = new Panel();
            pnlUsersActions.BackColor = Theme.DeepCard;
            pnlUsersActions.Dock = DockStyle.Bottom;
            pnlUsersActions.Height = 80;
            pnlUsersActions.Padding = new Padding(30, 15, 30, 15);

            btnRemoveUser = new Button();
            btnRemoveUser.Text = "REMOVE SELECTED USER";
            btnRemoveUser.Dock = DockStyle.Left;
            btnRemoveUser.Width = 300;
            btnRemoveUser.BackColor = Theme.PrimaryAccent;
            btnRemoveUser.ForeColor = Theme.TextPrimary;
            btnRemoveUser.FlatStyle = FlatStyle.Flat;
            btnRemoveUser.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnRemoveUser.FlatAppearance.BorderSize = 0;
            btnRemoveUser.Click += BtnRemoveUser_Click;
            pnlUsersActions.Controls.Add(btnRemoveUser);

            dgvUsers = new DataGridView();
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.BackgroundColor = Theme.DeepCard;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.DefaultCellStyle.BackColor = Theme.Background;
            dgvUsers.DefaultCellStyle.ForeColor = Theme.TextPrimary;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Theme.DarkSidebar;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextPrimary;
            dgvUsers.EnableHeadersVisualStyles = false;
            
            tpUsers.Controls.Add(dgvUsers);
            tpUsers.Controls.Add(pnlUsersActions);

            tpCourses = new TabPage("PLATFORM COURSES");
            tpCourses.BackColor = Theme.DeepCard;

            dgvCourses = new DataGridView();
            dgvCourses.Dock = DockStyle.Fill;
            dgvCourses.BackgroundColor = Theme.DeepCard;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.ReadOnly = true;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.DefaultCellStyle.BackColor = Theme.Background;
            dgvCourses.DefaultCellStyle.ForeColor = Theme.TextPrimary;
            dgvCourses.ColumnHeadersDefaultCellStyle.BackColor = Theme.DarkSidebar;
            dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextPrimary;
            dgvCourses.EnableHeadersVisualStyles = false;
            tpCourses.Controls.Add(dgvCourses);

            tcAdmin.TabPages.Add(tpUsers);
            tcAdmin.TabPages.Add(tpCourses);

            this.Controls.Add(tcAdmin);
            this.Controls.Add(lblHeader);
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                dgvUsers.DataSource = db.Users.Select(u => new { u.UserID, u.FullName, u.EmailAddress, u.Role }).ToList();
                dgvCourses.DataSource = db.Courses.Select(c => new { c.CourseID, c.Title, c.Category, Instructor = db.Users.FirstOrDefault(u => u.UserID == c.InstructorID).FullName }).ToList();
            }
        }

        private void BtnRemoveUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            var row = dgvUsers.SelectedRows[0];
            int userId = (int)row.Cells["UserID"].Value;
            string userName = row.Cells["FullName"].Value.ToString();

            var confirm = MessageBox.Show($"Are you sure you want to PERMANENTLY remove user '{userName}'?\n\nThis will also remove all their enrollments.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        var enrollments = db.Enrollments.Where(en => en.UserID == userId);
                        db.Enrollments.RemoveRange(enrollments);
                        db.Users.Remove(user);
                        db.SaveChanges();
                        MessageBox.Show("User removed successfully.", "Success");
                        LoadData();
                    }
                }
            }
        }
    }
}
