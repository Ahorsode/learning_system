using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class ManagementWelcomeForm : Form
    {
        private Person _user;

        public ManagementWelcomeForm(Person user)
        {
            _user = user;
            InitializeComponent();
            LoadStats();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.Background;
            this.ForeColor = Theme.TextPrimary;
            this.Font = new Font("Segoe UI", 12);

            Panel pnlWelcome = new Panel { Dock = DockStyle.Top, Height = 250, Padding = new Padding(50) };
            Label lblGreeting = new Label { 
                Text = _user is Instructor ? $"DASHBOARD: WELCOME, {_user.FullName.ToUpper()}" : $"CORE COMMAND: WELCOME, {_user.FullName.ToUpper()}", 
                Font = new Font("Segoe UI", 28, FontStyle.Bold), 
                ForeColor = Theme.PrimaryAccent, 
                Dock = DockStyle.Top, 
                Height = 80 
            };
            Label lblDesc = new Label { 
                Text = _user is Instructor ? $"Operational Role: {_user.Role} | Overview Active" : $"Operational Role: {_user.Role} | System Status: Active & Secure", 
                Font = new Font("Segoe UI", 14, FontStyle.Italic), 
                ForeColor = Theme.SecondaryAccent, 
                Dock = DockStyle.Top, 
                Height = 40 
            };
            pnlWelcome.Controls.Add(lblDesc);
            pnlWelcome.Controls.Add(lblGreeting);

            FlowLayoutPanel flpStats = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(50), AutoScroll = true };
            
            this.Controls.Add(flpStats);
            this.Controls.Add(pnlWelcome);
        }

        private void LoadStats()
        {
            var flpStats = this.Controls.OfType<FlowLayoutPanel>().First();
            using (var db = new AppDbContext())
            {
                if (_user is Instructor instructor)
                {
                    LoadInstructorStats(flpStats, db, instructor);
                }
                else
                {
                    int studentCount = db.Users.Count(u => u.Role == "Student");
                    int instructorCount = db.Users.Count(u => u.Role == "Instructor");
                    int courseCount = db.Courses.Count();
                    int enrollmentCount = db.Enrollments.Count();

                    AddStatCard(flpStats, "GLOBAL LEARNERS", studentCount.ToString(), Theme.PrimaryAccent);
                    AddStatCard(flpStats, "MASTER MODULES", courseCount.ToString(), Theme.SecondaryAccent);
                    AddStatCard(flpStats, "ACTIVE EDUCATORS", instructorCount.ToString(), Theme.TertiaryAccent);
                    AddStatCard(flpStats, "TOTAL ENROLLMENTS", enrollmentCount.ToString(), Theme.CardBackground);
                }
            }
        }

        private void LoadInstructorStats(FlowLayoutPanel flp, AppDbContext db, Instructor instructor)
        {
            var myCourses = db.Courses.Where(c => c.InstructorID == instructor.UserID).ToList();
            int contentCount = myCourses.Count;

            var myCourseIds = myCourses.Select(c => c.CourseID).ToList();
            var myEnrollments = db.Enrollments.Where(e => myCourseIds.Contains(e.CourseID)).ToList();
            
            int totalEnrolled = myEnrollments.Count;

            var pnl1 = AddStatCard(flp, "MY CONTENT", contentCount.ToString(), Theme.PrimaryAccent);
            var pnl2 = AddStatCard(flp, "STUDENTS ENROLLED", totalEnrolled.ToString(), Theme.SecondaryAccent);
            
            flp.SetFlowBreak(pnl2, true);

            Label lblDetails = new Label
            {
                Text = "MY COURSE PERFORMANCE",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Theme.PrimaryAccent,
                AutoSize = true,
                Margin = new Padding(15, 40, 15, 5)
            };
            flp.Controls.Add(lblDetails);
            flp.SetFlowBreak(lblDetails, true);

            FlowLayoutPanel flpCourses = new FlowLayoutPanel
            {
                Width = flp.Width - 100,
                Height = 350,
                AutoScroll = true,
                Margin = new Padding(15, 10, 15, 15),
                FlowDirection = FlowDirection.LeftToRight
            };

            foreach(var c in myCourses)
            {
                int courseEnrolls = myEnrollments.Count(e => e.CourseID == c.CourseID);
                AddCourseStatCard(flpCourses, c.Title, courseEnrolls);
            }

            flp.Controls.Add(flpCourses);
        }

        private Panel AddStatCard(FlowLayoutPanel flp, string title, string val, Color accent)
        {
            Panel pnl = new Panel { Size = new Size(240, 200), BackColor = Theme.DeepCard, Margin = new Padding(15), Padding = new Padding(20) };
            
            Label lblVal = new Label { Text = val, Font = new Font("Segoe UI", 36, FontStyle.Bold), ForeColor = accent, Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleCenter };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Theme.TextSecondary, Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleCenter };
            
            pnl.Controls.Add(lblVal);
            pnl.Controls.Add(lblTitle);
            flp.Controls.Add(pnl);
            
            return pnl;
        }

        private void AddCourseStatCard(FlowLayoutPanel flp, string courseTitle, int enrolled)
        {
            Panel pnl = new Panel { Size = new Size(300, 100), BackColor = Theme.DarkSidebar, Margin = new Padding(10), Padding = new Padding(15) };
            
            Label lblTitle = new Label { Text = courseTitle, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.PrimaryAccent, Dock = DockStyle.Top, Height = 40 };
            Label lblEnrolls = new Label { Text = $"Enrolled Learners: {enrolled}", Font = new Font("Segoe UI", 11, FontStyle.Regular), ForeColor = Color.White, Dock = DockStyle.Top, Height = 25 };
            
            pnl.Controls.Add(lblEnrolls);
            pnl.Controls.Add(lblTitle);
            
            flp.Controls.Add(pnl);
        }
    }
}
