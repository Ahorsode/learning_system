using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using System.IO;

namespace LearningEcosystem
{
    public partial class CoursePlayerForm : Form
    {
        private const string LessonFilesBaseDir = @"C:\Users\Public\LessonFiles";
        private Course _course;
        private Student _student;
        private Enrollment _enrollment;
        private WebView2 webView;
        private AppMainDashboardForm _parent;
        private FlowLayoutPanel flpCurriculum;
        private List<Lesson> _lessons = new List<Lesson>();
        private Lesson _currentLesson;
        private Label lblLessonTitle, lblLessonDesc;
        private Button btnComplete;
        private Button btnResource; // opens attached lesson PDF
        private Panel _pnlReviewsList; // persist ref for reload after post

        public CoursePlayerForm(Course course, Student student, AppMainDashboardForm parent)
        {
            _course = course;
            _student = student;
            _parent = parent;
            
            // Synchronously initialize layout first
            InitializeLayout();
            
            // Then load data
            LoadData();

            // Finally, initialize WebView2 asynchronously
            InitializeWebView();
        }

        private void InitializeLayout()
        {
            this.Size = new Size(1100, 850);
            this.BackColor = Theme.OffWhite;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Font = new Font("Segoe UI", 10);

            Panel pnlStatus = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(28, 29, 31), Padding = new Padding(20, 0, 20, 0) };
            Button btnBack = new Button { Text = "\u2190 Back to Library", ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Width = 180, Dock = DockStyle.Left, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => _parent.OpenChildForm(new CourseLibraryForm(_student));
            pnlStatus.Controls.Add(btnBack);
            
            Label lblCourseHeader = new Label { Text = _course.Title.ToUpper(), ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            pnlStatus.Controls.Add(lblCourseHeader);

            SplitContainer mainSplit = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 800, IsSplitterFixed = true, BackColor = Theme.BorderGray };
            
            Panel pnlStage = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            
            Panel pnlLessonInfo = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Color.White, Padding = new Padding(25, 20, 25, 10) };
            lblLessonTitle = new Label { Text = "Select a lesson to begin", Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Top, Height = 42 };
            lblLessonDesc = new Label { Text = "", Font = new Font("Segoe UI", 11), ForeColor = Color.DimGray, Dock = DockStyle.Top, Height = 30 };

            // Resource document row
            Panel pnlResourceRow = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            Label lblResourceIcon = new Label { Text = "📄", Font = new Font("Segoe UI", 11), AutoSize = true, Location = new Point(0, 6) };
            btnResource = new Button
            {
                Text = "View Lesson Document",
                Left = 28, Top = 2,
                Width = 200, Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(235, 245, 255),
                ForeColor = Theme.DeepIndigo,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false  // hidden until a lesson with a resource is selected
            };
            btnResource.FlatAppearance.BorderColor = Theme.DeepIndigo;
            btnResource.FlatAppearance.BorderSize = 1;
            btnResource.Click += (s, e) =>
            {
                if (_currentLesson == null || string.IsNullOrEmpty(_currentLesson.ResourcePath)) return;
                
                try
                {
                    string path = Path.Combine(LessonFilesBaseDir, _currentLesson.ResourcePath);
                    if (File.Exists(path))
                    {
                        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    }
                    else
                    {
                        MessageBox.Show($"Resource file not found:\n{path}", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error opening resource: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            pnlResourceRow.Controls.Add(lblResourceIcon);
            pnlResourceRow.Controls.Add(btnResource);

            pnlLessonInfo.Controls.Add(pnlResourceRow);
            pnlLessonInfo.Controls.Add(lblLessonDesc);
            pnlLessonInfo.Controls.Add(lblLessonTitle);

            Panel pnlPlayerBox = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25) };
            webView = new WebView2 { Dock = DockStyle.Fill };
            pnlPlayerBox.Controls.Add(webView);
            pnlPlayerBox.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, new Rectangle(24, 24, pnlPlayerBox.Width - 48, pnlPlayerBox.Height - 48), Theme.BorderGray, ButtonBorderStyle.Solid);
            };

            Panel pnlActions = new Panel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.White, Padding = new Padding(25, 15, 25, 20) };
            btnComplete = new Button { Text = "Mark Lesson as Completed", Dock = DockStyle.Right, Width = 230, FlatStyle = FlatStyle.Flat, BackColor = Theme.ElectricTeal, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.Click += (s, e) => MarkLessonAsCompleted();
            Theme.ApplyHoverEffect(btnComplete, Theme.ElectricTeal, ColorTranslator.FromHtml("#0B7A70"));

            Button btnQuiz = new Button { Text = "Take Course Assessment", Dock = DockStyle.Left, Width = 230, FlatStyle = FlatStyle.Flat, BackColor = Theme.VibrantPurple, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnQuiz.FlatAppearance.BorderSize = 0;
            btnQuiz.Click += (s, e) => _parent.OpenChildForm(new TakeQuizForm(_course, _student));
            Theme.ApplyHoverEffect(btnQuiz, Theme.VibrantPurple, Theme.DarkSlate);

            pnlActions.Controls.AddRange(new Control[] { btnQuiz, btnComplete });

            // The order controls are added affects Dock Top/Bottom/Fill
            pnlStage.Controls.AddRange(new Control[] { pnlPlayerBox, pnlActions, pnlLessonInfo });

            Panel pnlSidebar = new Panel { Dock = DockStyle.Fill, BackColor = Theme.LightSyllabusOffWhite };
            
            // === TOP: Curriculum Section (fixed height) ===
            Panel pnlCurriculumSection = new Panel { Dock = DockStyle.Top, Height = 360, Padding = new Padding(15,15,15,10), BackColor = Theme.LightSyllabusOffWhite };
            Label lblSyllabus = new Label { Text = "Course Curriculum", Font = new Font("Segoe UI", 12, FontStyle.Bold), Dock = DockStyle.Top, Height = 40, ForeColor = Theme.VibrantPurple };
            flpCurriculum = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            pnlCurriculumSection.Controls.Add(flpCurriculum);
            pnlCurriculumSection.Controls.Add(lblSyllabus);

            // === BOTTOM: Reviews Section ===
            Panel pnlReviewSection = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(15, 10, 15, 10) };
            Label lblRevHeader = new Label { Text = "Student Reviews", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 35, ForeColor = Theme.DarkSlate };
            
            Panel pnlReviewInput = new Panel { Dock = DockStyle.Bottom, Height = 105, BackColor = Color.White, Padding = new Padding(0, 5, 0, 0) };
            TextBox txtReview = new TextBox { Dock = DockStyle.Top, Height = 60, Multiline = true, Font = new Font("Segoe UI", 10), PlaceholderText = "Share your experience with this course...", ScrollBars = ScrollBars.Vertical };
            Button btnPostReview = new Button { Text = "Post Review", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Theme.ElectricTeal, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, Height = 35 };
            btnPostReview.FlatAppearance.BorderSize = 0;
            
            _pnlReviewsList = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
            
            btnPostReview.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtReview.Text)) return;
                using (var db = new AppDbContext())
                {
                    // one review per student per course
                    bool alreadyReviewed = db.CourseReviews.Any(r => r.UserID == _student.UserID && r.CourseID == _course.CourseID);
                    if (alreadyReviewed) { MessageBox.Show("You have already submitted a review for this course."); return; }
                    db.CourseReviews.Add(new CourseReview { CourseID = _course.CourseID, UserID = _student.UserID, ReviewerName = _student.FullName, Comment = txtReview.Text.Trim(), PostedAt = DateTime.Now });
                    db.SaveChanges();
                }
                txtReview.Clear();
                LoadReviews(_pnlReviewsList);
            };

            pnlReviewInput.Controls.Add(btnPostReview);
            pnlReviewInput.Controls.Add(txtReview);

            pnlReviewSection.Controls.Add(pnlReviewInput);
            pnlReviewSection.Controls.Add(_pnlReviewsList);
            pnlReviewSection.Controls.Add(lblRevHeader);
            
            pnlSidebar.Controls.Add(pnlReviewSection);
            pnlSidebar.Controls.Add(pnlCurriculumSection);

            mainSplit.Panel1.Controls.Add(pnlStage);
            mainSplit.Panel2.Controls.Add(pnlSidebar);

            this.Controls.Add(mainSplit);
            this.Controls.Add(pnlStatus);
        }

        private async void InitializeWebView()
        {
            try {
                await webView.EnsureCoreWebView2Async();
                if (_currentLesson != null) PlayLesson(_currentLesson);
            } catch (Exception ex) {
                MessageBox.Show("WebView2 initialization failed: " + ex.Message);
            }
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                _enrollment = db.Enrollments.FirstOrDefault(e => e.CourseID == _course.CourseID && e.UserID == _student.UserID);
                _lessons = db.Lessons.Where(l => l.CourseID == _course.CourseID).OrderBy(l => l.Order).ToList();
            }

            if (flpCurriculum == null) return; // Guard
            
            flpCurriculum.Controls.Clear();
            foreach (var lesson in _lessons)
            {
                Button btn = new Button
                {
                    Text = $"{lesson.Order}. {lesson.Title}",
                    Width = 240,
                    Height = 60,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 9),
                    Margin = new Padding(0, 0, 0, 5),
                    Cursor = Cursors.Hand,
                    Tag = lesson
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Theme.BorderGray;
                btn.Click += (s, e) => PlayLesson((Lesson)((Button)s).Tag);
                flpCurriculum.Controls.Add(btn);
            }

            if (_lessons.Any()) 
            {
                _currentLesson = _lessons.First();
                PlayLesson(_currentLesson);
            }

            // Initial load of course reviews
            if (_pnlReviewsList != null) LoadReviews(_pnlReviewsList);
        }

        private void PlayLesson(Lesson lesson)
        {
            _currentLesson = lesson;
            lblLessonTitle.Text = lesson.Title;
            lblLessonDesc.Text = lesson.Description;

            if (webView?.CoreWebView2 != null && !string.IsNullOrEmpty(lesson.VideoURL))
            {
                try
                {
                    string fullFilePath = Path.Combine(LessonFilesBaseDir, lesson.VideoURL);
                    if (File.Exists(fullFilePath))
                    {
                        webView.CoreWebView2.Navigate(fullFilePath);
                    }
                    else
                    {
                        webView.NavigateToString($"<div style='color:red; font-family:Segoe UI; padding:20px;'><h3>Video file not found</h3><p>Could not find: {fullFilePath}</p></div>");
                    }
                }
                catch (Exception ex)
                {
                    webView.NavigateToString($"<div style='color:red; font-family:Segoe UI; padding:20px;'><h3>Error loading video</h3><p>{ex.Message}</p></div>");
                }
            }

            // Update UI selection
            foreach (Control ctrl in flpCurriculum.Controls)
            {
                if (ctrl is Button b)
                {
                    bool isActive = (b.Tag == lesson);
                    b.BackColor = isActive ? Theme.ElectricTeal : Color.White;
                    b.ForeColor = isActive ? Color.White : Color.Black;
                    b.Font = new Font("Segoe UI", 9, isActive ? FontStyle.Bold : FontStyle.Regular);
                }
            }

            // Show/hide the resource document button
            if (btnResource != null)
            {
                bool hasResource = !string.IsNullOrEmpty(lesson.ResourcePath);
                btnResource.Visible = hasResource;
                if (hasResource)
                {
                    string ext = Path.GetExtension(lesson.ResourcePath).ToUpper().TrimStart('.');
                    btnResource.Text = $"View Lesson Document ({ext})";
                }
            }

            // Update completion button state
            using (var db = new AppDbContext())
            {
                bool isCompleted = db.LessonCompletions.Any(lc => lc.UserID == _student.UserID && lc.LessonID == lesson.LessonID);
                if (isCompleted)
                {
                    btnComplete.Text = "Lesson Completed \u2713";
                    btnComplete.Enabled = false;
                    btnComplete.BackColor = Color.Gray;
                }
                else
                {
                    btnComplete.Text = "Mark Lesson as Completed";
                    btnComplete.Enabled = true;
                    btnComplete.BackColor = Theme.ElectricTeal;
                }
            }
        }

        private void MarkLessonAsCompleted()
        {
            if (_currentLesson == null) return;

            using (var db = new AppDbContext())
            {
                // Check if already completed to avoid duplicates
                bool alreadyCompleted = db.LessonCompletions.Any(lc => lc.UserID == _student.UserID && lc.LessonID == _currentLesson.LessonID);
                
                if (!alreadyCompleted)
                {
                    db.LessonCompletions.Add(new LessonCompletion
                    {
                        UserID = _student.UserID,
                        CourseID = _course.CourseID,
                        LessonID = _currentLesson.LessonID,
                        CompletedAt = DateTime.Now
                    });
                    db.SaveChanges();
                }
            }

            // Update UI
            btnComplete.Text = "Lesson Completed \u2713";
            btnComplete.Enabled = false;
            btnComplete.BackColor = Color.Gray;

            // Check if entire course is now completed
            CompletionHelper.CheckAndAwardCertificate(_student.UserID, _course.CourseID);
        }

        // Loads all reviews for this course into the provided panel
        private void LoadReviews(Panel pnlReviewsList)
        {
            pnlReviewsList.Controls.Clear();
            int yOffset = 5;

            using (var db = new AppDbContext())
            {
                var reviews = db.CourseReviews
                    .Where(r => r.CourseID == _course.CourseID)
                    .OrderByDescending(r => r.PostedAt)
                    .ToList();

                if (!reviews.Any())
                {
                    Label lblNone = new Label { Text = "No reviews yet. Be the first!", ForeColor = Color.Gray, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Italic), Location = new Point(5, 5) };
                    pnlReviewsList.Controls.Add(lblNone);
                    return;
                }

                foreach (var rev in reviews)
                {
                    Panel card = new Panel
                    {
                        Left = 0, Top = yOffset,
                        Width = pnlReviewsList.ClientSize.Width - 10,
                        AutoSize = true,
                        BackColor = Color.FromArgb(248, 250, 252),
                        Padding = new Padding(10, 8, 10, 8),
                        Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
                    };
                    card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                        Theme.BorderGray, ButtonBorderStyle.Solid);

                    Label lblName = new Label
                    {
                        Text = rev.ReviewerName,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = Theme.DeepIndigo,
                        AutoSize = true, Location = new Point(10, 8)
                    };
                    Label lblDate = new Label
                    {
                        Text = rev.PostedAt.ToString("MMM dd, yyyy"),
                        Font = new Font("Segoe UI", 8),
                        ForeColor = Color.Gray,
                        AutoSize = true, Location = new Point(10, 26)
                    };
                    Label lblComment = new Label
                    {
                        Text = rev.Comment,
                        Font = new Font("Segoe UI", 9),
                        ForeColor = Color.DimGray,
                        MaximumSize = new Size(pnlReviewsList.ClientSize.Width - 30, 0),
                        AutoSize = true, Location = new Point(10, 46)
                    };

                    card.Controls.AddRange(new Control[] { lblName, lblDate, lblComment });
                    // Set card height after adding controls
                    card.Height = lblComment.Bottom + 12;
                    pnlReviewsList.Controls.Add(card);
                    yOffset += card.Height + 8;
                }
            }
        }
    }
}
