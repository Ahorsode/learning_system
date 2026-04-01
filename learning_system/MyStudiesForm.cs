using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using LearningEcosystem.Controls;

namespace LearningEcosystem
{
    public partial class MyStudiesForm : Form
    {
        private Student _student;
        private FlowLayoutPanel flpCatalog;

        public MyStudiesForm(Student student)
        {
            _student = student;
            InitializeComponentLayout();
            LoadEnrolledCourses();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1100, 800);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.None;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(30, 0, 0, 0) };
            Label lblHeader = new Label { Text = "My Learning Dashboard", Font = new Font("Segoe UI", 24, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            pnlHeader.Controls.Add(lblHeader);

            flpCatalog = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(25), BackColor = Color.FromArgb(248, 249, 250) };

            this.Controls.Add(flpCatalog);
            this.Controls.Add(pnlHeader);
        }

        private void LoadEnrolledCourses()
        {
            flpCatalog.Controls.Clear();
            using (var db = new AppDbContext())
            {
                var enrollees = db.Enrollments.Where(e => e.UserID == _student.UserID).ToList();
                foreach (var en in enrollees)
                {
                    var course = db.Courses.Find(en.CourseID);
                    if (course != null)
                    {
                        var instructor = db.Users.Find(course.InstructorID);
                        
                        var card = new CourseCard();
                        card.Populate(course, instructor?.FullName ?? "Unknown Instructor", en, _student.UserID);
                        card.OnActionClick = (c) => {
                            if (this.ParentForm is AppMainDashboardForm dashboard)
                            {
                                dashboard.OpenChildForm(new TakeQuizForm(c, _student));
                            }
                        };
                        
                        flpCatalog.Controls.Add(card);
                    }
                }
            }
        }
    }
}
