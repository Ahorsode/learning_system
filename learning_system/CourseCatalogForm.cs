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
    public partial class CourseCatalogForm : Form
    {
        private Student _student;
        private FlowLayoutPanel flpCatalog;

        public CourseCatalogForm(Student student)
        {
            _student = student;
            InitializeComponentLayout();
            LoadAllCourses();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1100, 800);
            this.BackColor = Theme.OffWhite;
            this.FormBorderStyle = FormBorderStyle.None;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(30, 0, 0, 0) };
            pnlHeader.Paint += (s, e) => {
                System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    pnlHeader.ClientRectangle, Theme.VibrantPurple, Theme.DeepIndigo, 45F);
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            };

            Label lblHeader = new Label { Text = "Explore New Skills", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            pnlHeader.Controls.Add(lblHeader);

            flpCatalog = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(25), BackColor = Theme.OffWhite };

            this.Controls.Add(flpCatalog);
            this.Controls.Add(pnlHeader);
        }

        private void LoadAllCourses()
        {
            flpCatalog.Controls.Clear();
            using (var db = new AppDbContext())
            {
                var courses = db.Courses.ToList();
                foreach (var course in courses)
                {
                    var instructor = db.Users.Find(course.InstructorID);
                    var existingEnrollment = db.Enrollments.FirstOrDefault(e => e.CourseID == course.CourseID && e.UserID == _student.UserID);

                    var card = new CourseCard();
                    card.Populate(course, instructor?.FullName ?? "Unknown Instructor", existingEnrollment, _student.UserID);
                    card.OnActionClick = (c) => {
                        if (this.ParentForm is AppMainDashboardForm dashboard)
                        {
                            dashboard.OpenChildForm(new CoursePlayerForm(c, _student, dashboard));
                        }
                    };
                    
                    flpCatalog.Controls.Add(card);
                }
            }
        }
    }
}
