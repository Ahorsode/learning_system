using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using LearningEcosystem.Controls;

namespace LearningEcosystem
{
    public partial class CourseLibraryForm : Form
    {
        private Student _student;
        private FlowLayoutPanel flpCatalog;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private bool _showingEnrolled = false;

        public CourseLibraryForm(Student student)
        {
            _student = student;
            InitializeComponentLayout();
            LoadCourses(); // Default to Discover
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.OffWhite;
            this.Font = new Font("Segoe UI", 10);

            // Responsive FlowLayoutPanel
            flpCatalog = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Theme.OffWhite,
                Padding = new Padding(25)
            };

            // Top Search Bar / Header
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Theme.VibrantPurple, Padding = new Padding(30, 30, 30, 10) };
            
            pnlHeader.Paint += (s, e) => {
                System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    pnlHeader.ClientRectangle, Theme.VibrantPurple, Theme.DeepIndigo, 45F);
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            };

            Label lblGreeting = new Label 
            { 
                Text = "What will you learn today?", 
                Font = new Font("Segoe UI", 28, FontStyle.Bold), 
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 60 
            };
            Label lblSub = new Label 
            { 
                Text = "Explore courses from our expert mentors.", 
                Font = new Font("Segoe UI", 12, FontStyle.Regular), 
                ForeColor = Color.WhiteSmoke,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 30 
            };

            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblGreeting);

            // Filter Navigation
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Theme.OffWhite, Padding = new Padding(35, 12, 30, 0) };
            
            Button btnDiscover = CreateFilterButton("Discover Courses", Theme.UdemyPurple);
            btnDiscover.Click += (s, e) => { _showingEnrolled = false; LoadCourses(); };
            
            Button btnMyLearning = CreateFilterButton("My Learning", Theme.BootstrapBlue);
            btnMyLearning.Left = 240; 
            btnMyLearning.Click += (s, e) => { _showingEnrolled = true; LoadCourses(); };

            txtSearch = new TextBox { Width = 250, Font = new Font("Segoe UI", 12), Left = 450, Top = 12, PlaceholderText = "Search courses..." };
            txtSearch.TextChanged += (s, e) => LoadCourses();

            cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12), Width = 150, Left = 720, Top = 12 };
            cmbCategory.Items.AddRange(new string[] { "All Categories", "Development", "Business", "Design", "Marketing", "Data Science" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += (s, e) => LoadCourses();

            pnlFilter.Controls.Add(btnMyLearning);
            pnlFilter.Controls.Add(btnDiscover);
            pnlFilter.Controls.Add(txtSearch);
            pnlFilter.Controls.Add(cmbCategory);

            this.Controls.Add(flpCatalog);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlHeader);

            this.Resize += (s, e) => CenterCards();
        }

        private void CenterCards()
        {
            if (flpCatalog.Controls.Count == 0) return;

            int cardWidth = 300; // From CourseCard.Size
            int cardMargin = 10;
            int totalItemWidth = cardWidth + (cardMargin * 2);
            
            // Calculate how many columns can fit
            int clientWidth = flpCatalog.ClientSize.Width - 50; // Accounting for vertical scrollbar and padding
            int columns = Math.Max(1, clientWidth / totalItemWidth);
            
            int totalContentWidth = columns * totalItemWidth;
            int horizontalPadding = (flpCatalog.ClientSize.Width - totalContentWidth) / 2;

            flpCatalog.Padding = new Padding(Math.Max(25, horizontalPadding), 25, 25, 25);
        }

        private Button CreateFilterButton(string text, Color highlight)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 180,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.White,
                ForeColor = Color.DimGray
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.LightGray;

            btn.MouseEnter += (s, e) => { btn.BackColor = highlight; btn.ForeColor = Color.White; btn.FlatAppearance.BorderColor = highlight; };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.White; btn.ForeColor = Color.DimGray; btn.FlatAppearance.BorderColor = Color.LightGray; };
            
            return btn;
        }

        private void LoadCourses()
        {
            flpCatalog.Controls.Clear();
            flpCatalog.SuspendLayout();

            using (var db = new AppDbContext())
            {
                // Efficiently fetch data
                var instructors = db.Users.Where(u => u.Role == "Instructor").ToDictionary(u => u.UserID, u => u.FullName);
                var enrollments = db.Enrollments.Where(e => e.UserID == _student.UserID).ToDictionary(e => e.CourseID);

                var query = db.Courses.AsQueryable();
                
                if (_showingEnrolled)
                {
                    query = query.Where(c => db.Enrollments.Any(e => e.UserID == _student.UserID && e.CourseID == c.CourseID));
                }
                else
                {
                    query = query.Where(c => !db.Enrollments.Any(e => e.UserID == _student.UserID && e.CourseID == c.CourseID));
                }

                string search = txtSearch?.Text?.ToLower() ?? "";
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(c => c.Title.ToLower().Contains(search) || c.Description.ToLower().Contains(search));
                }

                if (cmbCategory != null && cmbCategory.SelectedIndex > 0)
                {
                    string cat = cmbCategory.SelectedItem.ToString();
                    query = query.Where(c => c.Category == cat);
                }

                var courses = query.ToList();

                foreach (var course in courses)
                {
                    string instructorName = instructors.ContainsKey(course.InstructorID) ? instructors[course.InstructorID] : "Unknown Instructor";
                    Enrollment studentEnrollment = enrollments.ContainsKey(course.CourseID) ? enrollments[course.CourseID] : null;

                    var card = new CourseCard { Margin = new Padding(10) };
                    card.Populate(course, instructorName, studentEnrollment, _student.UserID);
                    
                    card.OnActionClick = (c) => {
                        // Re-fetch enrollment in case they just enrolled
                        using (var db2 = new AppDbContext())
                        {
                            var latestEnrollment = db2.Enrollments.FirstOrDefault(e => e.UserID == _student.UserID && e.CourseID == c.CourseID);
                            if (this.ParentForm is AppMainDashboardForm dashboard)
                            {
                                dashboard.OpenChildForm(new CoursePlayerForm(c, _student, dashboard));
                            }
                        }
                    };

                    flpCatalog.Controls.Add(card);
                }
            }

            flpCatalog.ResumeLayout();
        }
    }
}
