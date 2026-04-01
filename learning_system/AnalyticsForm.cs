using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class AnalyticsForm : Form
    {
        private Person _user;
        private DataGridView dgvAnalytics;
        private FlowLayoutPanel pnlCertificates;
        private TableLayoutPanel tlpKPIs;

        // Colors
        private Color PureWhite = ColorTranslator.FromHtml("#FFFFFF");
        private Color BackgroundGray = ColorTranslator.FromHtml("#F9FAFB");
        private Color BorderLight = ColorTranslator.FromHtml("#E2E8F0");
        private Color TextDark = ColorTranslator.FromHtml("#0F172A");
        private Color TextSubdued = Color.Gray;
        private Color PrimaryVibrant = ColorTranslator.FromHtml("#6366F1");

        public AnalyticsForm(Person user)
        {
            _user = user;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Performance Hub";
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PureWhite;
            this.Font = new Font("Segoe UI", 10);

            // Header Segment
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = PureWhite,
                Padding = new Padding(30, 20, 0, 0)
            };

            Label lblHeader = new Label
            {
                Text = _user is Instructor ? "Instructor Performance Hub" : "Student Achievement Center",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblHeader);

            // Bottom line for header
            Panel pnlLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = BorderLight };
            pnlHeader.Controls.Add(pnlLine);

            this.Controls.Add(pnlHeader);

            if (_user is Instructor || _user is Admin)
            {
                // KPI Row
                tlpKPIs = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 140,
                    ColumnCount = 3,
                    RowCount = 1,
                    Padding = new Padding(20, 20, 20, 20),
                    BackColor = PureWhite
                };
                tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                
                // Add placeholder KPI cards that get populated later
                tlpKPIs.Controls.Add(CreateKPICard("TOTAL ENROLLED STUDENTS", "0", "lblTotalStudents"), 0, 0);
                tlpKPIs.Controls.Add(CreateKPICard("AVERAGE QUIZ SCORE", "N/A", "lblAvgScore"), 1, 0);
                tlpKPIs.Controls.Add(CreateKPICard("COURSES DEPLOYED", "0", "lblTotalCourses"), 2, 0);

                this.Controls.Add(tlpKPIs);

                // Main Grid Panel
                Panel pnlGridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
                
                dgvAnalytics = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    BackgroundColor = PureWhite,
                    BorderStyle = BorderStyle.None,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    AllowUserToAddRows = false,
                    GridColor = BorderLight,
                    CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    RowTemplate = { Height = 45 }
                };

                // Grid Styling
                dgvAnalytics.DefaultCellStyle.BackColor = PureWhite;
                dgvAnalytics.DefaultCellStyle.ForeColor = TextDark;
                dgvAnalytics.DefaultCellStyle.SelectionBackColor = BackgroundGray;
                dgvAnalytics.DefaultCellStyle.SelectionForeColor = PrimaryVibrant;
                dgvAnalytics.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                
                dgvAnalytics.ColumnHeadersDefaultCellStyle.BackColor = PureWhite;
                dgvAnalytics.ColumnHeadersDefaultCellStyle.ForeColor = TextSubdued;
                dgvAnalytics.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvAnalytics.ColumnHeadersDefaultCellStyle.SelectionBackColor = PureWhite;
                dgvAnalytics.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvAnalytics.EnableHeadersVisualStyles = false;
                
                pnlGridContainer.Controls.Add(dgvAnalytics);
                this.Controls.Add(pnlGridContainer);
            }
            else if (_user is Student)
            {
                pnlCertificates = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Padding = new Padding(40),
                    BackColor = Theme.OffWhite
                };
                this.Controls.Add(pnlCertificates);
            }
        }

        private Panel CreateKPICard(string title, string value, string labelName)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 0, 10, 0),
                BackColor = PureWhite,
            };
            // Simulating a border via Paint
            card.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, BorderLight, ButtonBorderStyle.Solid);
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextSubdued,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label lblValue = new Label
            {
                Name = labelName,
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(18, 45)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            return card;
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                if (_user is Instructor instructor)
                {
                    var myCourses = db.Courses.Where(c => c.InstructorID == instructor.UserID).ToList();
                    var courseIds = myCourses.Select(c => c.CourseID).ToList();
                    var enrollments = db.Enrollments.Where(e => courseIds.Contains(e.CourseID)).ToList();
                    
                    // Update KPIs
                    Control cStudents = tlpKPIs.Controls.Find("lblTotalStudents", true).FirstOrDefault();
                    if (cStudents != null) cStudents.Text = enrollments.Count.ToString();

                    Control cCourses = tlpKPIs.Controls.Find("lblTotalCourses", true).FirstOrDefault();
                    if (cCourses != null) cCourses.Text = myCourses.Count.ToString();

                    // Calculate a mock completion rate if no grades
                    int completed = enrollments.Count(e => e.CompletionStatus == "Completed");
                    string rate = enrollments.Count > 0 ? (completed * 100 / enrollments.Count).ToString() + "%" : "0%";
                    Control cScore = tlpKPIs.Controls.Find("lblAvgScore", true).FirstOrDefault();
                    if (cScore != null) cScore.Text = rate; // Re-purposed to Completion Rate for now

                    var analytics = enrollments
                        .Select(e => new { 
                            CourseTitle = db.Courses.FirstOrDefault(c => c.CourseID == e.CourseID)?.Title,
                            StudentName = db.Users.FirstOrDefault(u => u.UserID == e.UserID)?.FullName,
                            Progress = e.CompletionStatus
                        }).ToList();
                    dgvAnalytics.DataSource = analytics;
                }
                else if (_user is Admin)
                {
                    var allEnrollments = db.Enrollments.ToList();

                    Control cStudents = tlpKPIs.Controls.Find("lblTotalStudents", true).FirstOrDefault();
                    if (cStudents != null) cStudents.Text = allEnrollments.Count.ToString();

                    Control cCourses = tlpKPIs.Controls.Find("lblTotalCourses", true).FirstOrDefault();
                    if (cCourses != null) cCourses.Text = db.Courses.Count().ToString();

                    int completed = allEnrollments.Count(e => e.CompletionStatus == "Completed");
                    string rate = allEnrollments.Count > 0 ? (completed * 100 / allEnrollments.Count).ToString() + "%" : "0%";
                    Control cScore = tlpKPIs.Controls.Find("lblAvgScore", true).FirstOrDefault();
                    if (cScore != null) cScore.Text = rate;

                    var allAnalytics = allEnrollments
                        .Select(e => new { 
                            CourseTitle = db.Courses.FirstOrDefault(c => c.CourseID == e.CourseID)?.Title,
                            StudentName = db.Users.FirstOrDefault(u => u.UserID == e.UserID)?.FullName,
                            Progress = e.CompletionStatus
                        }).ToList();
                    if (dgvAnalytics != null) dgvAnalytics.DataSource = allAnalytics;
                }
                else if (_user is Student student)
                {
                    var completed = db.Enrollments.Where(e => e.UserID == student.UserID && e.CompletionStatus == "Completed").ToList();
                    if (!completed.Any())
                    {
                        pnlCertificates.Controls.Add(new Label { Text = "You haven't completed any courses yet. Finalize a module to earn your achievement certificate!", AutoSize = true, ForeColor = TextSubdued, Font = new Font("Segoe UI", 12, FontStyle.Italic), Margin = new Padding(20) });
                    }
                    foreach (var en in completed)
                    {
                        var course = db.Courses.Find(en.CourseID);
                        if (course != null)
                        {
                            Panel certCard = CreatePremiumCertificateCard(course.Title, student.FullName);
                            pnlCertificates.Controls.Add(certCard);
                        }
                    }
                }

                // Adjust grid headers
                if (dgvAnalytics != null && dgvAnalytics.Columns.Count > 0)
                {
                    dgvAnalytics.Columns[0].HeaderText = "TARGET COURSE";
                    dgvAnalytics.Columns[1].HeaderText = "STUDENT IDENTITY";
                    dgvAnalytics.Columns[2].HeaderText = "COMPLETION STATUS";
                }
            }
        }

        private Panel CreatePremiumCertificateCard(string courseTitle, string studentName)
        {
            Panel card = new Panel
            {
                Width = 450,
                Height = 160,
                Margin = new Padding(20),
                BackColor = PureWhite,
                Cursor = Cursors.Hand
            };
            
            card.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, BorderLight, ButtonBorderStyle.Solid);
                // Draw a gold accent line on the left to signify achievement
                using (SolidBrush b = new SolidBrush(Color.Gold))
                {
                    e.Graphics.FillRectangle(b, new Rectangle(0, 0, 8, card.Height));
                }
            };

            Label lblCert = new Label
            {
                Text = "CERTIFICATE OF COMPLETION",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Theme.ElectricTeal,
                AutoSize = true,
                Location = new Point(25, 20),
                Cursor = Cursors.Hand
            };

            Label lblCourse = new Label
            {
                Text = courseTitle,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = TextDark,
                AutoEllipsis = true,
                Width = 400,
                Height = 30,
                Location = new Point(23, 50),
                Cursor = Cursors.Hand
            };

            Label lblView = new Label
            {
                Text = "Click to View \u2192",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = TextSubdued,
                AutoSize = true,
                Location = new Point(25, 110),
                Cursor = Cursors.Hand
            };

            card.Controls.AddRange(new Control[] { lblCert, lblCourse, lblView });
            
            // Allow clicking anywhere on the card
            foreach(Control c in card.Controls) {
                c.Click += (s, e) => GenerateCertificate(studentName, courseTitle);
            }
            card.Click += (s, e) => GenerateCertificate(studentName, courseTitle);

            return card;
        }

        private void GenerateCertificate(string studentName, string courseTitle)
        {
            string cert = $"ACCREDITED CERTIFICATE OF COMPLETION\n\n" +
                          $"Recognized: {studentName.ToUpper()}\n" +
                          $"Mastery Level: {courseTitle.ToUpper()}\n\n" +
                          $"Verified By: Deep Ecosystem Learning Platform\n" +
                          $"Status: GRANTED\n" +
                          $"Date: {DateTime.Now.ToLongDateString()}";
            MessageBox.Show(cert, "Verification Achievement Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
