using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public partial class CourseManagementForm : Form
    {
        private const string LessonFilesBaseDir = @"C:\Users\Public\LessonFiles";
        private Instructor _instructor;
        private Panel pnlNavigation, pnlContentArea;
        private Panel pnlBasicInfo, pnlCurriculum;
        private Button btnNavBasic, btnNavCurriculum;

        // Container logic
        private Panel ConstrainedContainerBasic, ConstrainedContainerCurric;

        // Fields
        private TextBox txtTitle, txtDescription;
        private ComboBox cmbCategory, cmbExistingCourses;
        private Course _editingCourse = null;
        
        private TextBox txtLessonTitle, txtLessonDesc;
        private Label lblVideoFileName, lblResourceFileName;
        private string _pendingLessonVideo, _pendingLessonResource;
        private ListBox lbLessonQueue;
        private List<Lesson> _lessons = new List<Lesson>();
        private Button btnSaveMain;
        private Button btnDeleteMain;

        // Palette
        private Color CharcoalDeep = ColorTranslator.FromHtml("#1E293B");
        private Color PureWhite = ColorTranslator.FromHtml("#FFFFFF");
        private Color BackgroundGray = ColorTranslator.FromHtml("#F9FAFB");
        private Color BorderLight = ColorTranslator.FromHtml("#E2E8F0");
        private Color PrimaryVibrant = ColorTranslator.FromHtml("#2563EB");
        private Color TextDark = ColorTranslator.FromHtml("#0F172A");

        public CourseManagementForm(Instructor instructor)
        {
            _instructor = instructor;
            InitializeComponentLayout();
            LoadInstructorCoursesList();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1100, 800);
            this.BackColor = PureWhite;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Font = new Font("Segoe UI", 10);

            // Header Section
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = PureWhite, Padding = new Padding(30, 20, 0, 0) };
            Label lblHeader = new Label { Text = "Instructor Content Studio", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = TextDark, AutoSize = true };
            pnlHeader.Controls.Add(lblHeader);

            // Top Navigation Menu (Replaces TabControl)
            pnlNavigation = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = PureWhite, Padding = new Padding(30, 0, 0, 0) };
            
            btnNavBasic = CreateNavBtn("1. Course Information", 0);
            btnNavCurriculum = CreateNavBtn("2. Curriculum Builder", 220);
            
            pnlNavigation.Controls.Add(btnNavBasic);
            pnlNavigation.Controls.Add(btnNavCurriculum);
            
            Panel pnlNavLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = BorderLight };
            pnlNavigation.Controls.Add(pnlNavLine);

            btnNavBasic.Click += (s, e) => SwitchTab(true);
            btnNavCurriculum.Click += (s, e) => SwitchTab(false);

            // Main Content Area (Overlapping Panels)
            pnlContentArea = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundGray, Padding = new Padding(0, 30, 0, 30) };

            BuildBasicInfoPanel();
            BuildCurriculumPanel();

            pnlContentArea.Controls.Add(pnlCurriculum);
            pnlContentArea.Controls.Add(pnlBasicInfo);

            this.Controls.Add(pnlContentArea);
            this.Controls.Add(pnlNavigation);
            this.Controls.Add(pnlHeader);

            SwitchTab(true);
        }

        private Button CreateNavBtn(string text, int x)
        {
            Button btn = new Button
            {
                Text = text,
                Left = 30 + x,
                Top = 5,
                Width = 210,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SwitchTab(bool isBasicTab)
        {
            if (isBasicTab)
            {
                btnNavBasic.ForeColor = PrimaryVibrant;
                btnNavBasic.BackColor = Color.FromArgb(240, 245, 255);
                btnNavCurriculum.ForeColor = Color.Gray;
                btnNavCurriculum.BackColor = PureWhite;

                pnlCurriculum.Visible = false;
                pnlBasicInfo.Visible = true;
                pnlBasicInfo.BringToFront();
            }
            else
            {
                btnNavCurriculum.ForeColor = PrimaryVibrant;
                btnNavCurriculum.BackColor = Color.FromArgb(240, 245, 255);
                btnNavBasic.ForeColor = Color.Gray;
                btnNavBasic.BackColor = PureWhite;

                pnlBasicInfo.Visible = false;
                pnlCurriculum.Visible = true;
                pnlCurriculum.BringToFront();
            }
        }

        private Panel CreateMaterialInputGroup(string labelText, Control inputControl, int initialWidth, int height)
        {
            Label lbl = new Label { Text = labelText, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(0, 0) };
            
            Panel innerPnl = new Panel { BorderStyle = BorderStyle.FixedSingle, BackColor = PureWhite, Width = initialWidth, Height = height };
            innerPnl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            
            Panel wrapper = new Panel { Width = initialWidth, Margin = new Padding(0, 0, 0, 25) };
            wrapper.Controls.Add(lbl);
            wrapper.Controls.Add(innerPnl);
            
            // Dynamically position to account for DPI font scaling
            int lblHeight = lbl.PreferredHeight > 10 ? lbl.PreferredHeight : 20;
            innerPnl.Location = new Point(0, lblHeight + 5);
            wrapper.Height = innerPnl.Bottom;

            inputControl.Location = new Point(10, 8); 
            inputControl.Width = innerPnl.Width - 20;
            inputControl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            if (inputControl is TextBox txt) 
            { 
                txt.BorderStyle = BorderStyle.None; 
                txt.BackColor = PureWhite;
                // If not multiline, vertically center it roughly
                if (!txt.Multiline)
                {
                    int vPad = (innerPnl.Height - txt.Height) / 2;
                    if (vPad < 2) vPad = 2;
                    txt.Location = new Point(10, vPad);
                }
            }
            
            innerPnl.Controls.Add(inputControl);
            return wrapper;
        }

        private void BuildBasicInfoPanel()
        {
            pnlBasicInfo = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundGray };
            
            ConstrainedContainerBasic = new Panel { BackColor = PureWhite, AutoScroll = true };
            ConstrainedContainerBasic.Location = new Point(40, 20);
            ConstrainedContainerBasic.Size = new Size(pnlBasicInfo.Width - 80, pnlBasicInfo.Height - 40);
            ConstrainedContainerBasic.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ConstrainedContainerBasic.Padding = new Padding(40);

            FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            flp.SizeChanged += (s, e) => {
                flp.SuspendLayout();
                foreach (Control c in flp.Controls) {
                    c.Width = flp.ClientSize.Width - 10;
                }
                flp.ResumeLayout(true);
            };

            cmbExistingCourses = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12) };
            cmbExistingCourses.SelectedIndexChanged += CmbExistingCourses_SelectedIndexChanged;
            flp.Controls.Add(CreateMaterialInputGroup("Edit Deployed Course (Optional)", cmbExistingCourses, 620, 45));
            
            Button btnNew = new Button { Text = "Create Fresh Course", Height = 35, FlatStyle = FlatStyle.Flat, BackColor = BorderLight, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(0, 0, 0, 25) };
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.Click += (s, e) => ResetToNewMode();
            flp.Controls.Add(btnNew);

            txtTitle = new TextBox { Font = new Font("Segoe UI", 12) };
            flp.Controls.Add(CreateMaterialInputGroup("Course Title", txtTitle, 620, 40));

            cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12) };
            cmbCategory.Items.AddRange(new string[] { "Development", "Business", "Design", "Marketing", "Data Science" });
            cmbCategory.SelectedIndex = 0;
            flp.Controls.Add(CreateMaterialInputGroup("Topic Classification", cmbCategory, 620, 40));

            txtDescription = new TextBox { Font = new Font("Segoe UI", 10), Multiline = true, Height = 130 };
            flp.Controls.Add(CreateMaterialInputGroup("Global Summary", txtDescription, 620, 150));

            Panel pnlSaveWrapper = new Panel { Height = 60, Margin = new Padding(0, 20, 0, 30) };
            btnSaveMain = new Button { Text = "DEPLOY FULL COURSE", Width = 300, Height = 50, FlatStyle = FlatStyle.Flat, BackColor = PrimaryVibrant, ForeColor = PureWhite, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSaveMain.FlatAppearance.BorderSize = 0;
            btnSaveMain.Click += BtnSave_Click;
            btnSaveMain.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveMain.Location = new Point(pnlSaveWrapper.Width - btnSaveMain.Width, 0); 
            pnlSaveWrapper.Controls.Add(btnSaveMain);

            btnDeleteMain = new Button { Text = "DELETE COURSE", Width = 200, Height = 50, FlatStyle = FlatStyle.Flat, BackColor = Color.Firebrick, ForeColor = PureWhite, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand, Visible = false };
            btnDeleteMain.FlatAppearance.BorderSize = 0;
            btnDeleteMain.Click += BtnDeleteMain_Click;
            btnDeleteMain.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteMain.Location = new Point(btnSaveMain.Left - btnDeleteMain.Width - 15, 0);
            pnlSaveWrapper.Controls.Add(btnDeleteMain);

            pnlSaveWrapper.Resize += (s, e) => { 
                btnSaveMain.Left = pnlSaveWrapper.Width - btnSaveMain.Width; 
                btnDeleteMain.Left = btnSaveMain.Left - btnDeleteMain.Width - 15;
            };
            flp.Controls.Add(pnlSaveWrapper);

            ConstrainedContainerBasic.Controls.Add(flp);

            ConstrainedContainerBasic.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, ConstrainedContainerBasic.ClientRectangle, BorderLight, ButtonBorderStyle.Solid);

            pnlBasicInfo.Controls.Add(ConstrainedContainerBasic);
        }

        private void BuildCurriculumPanel()
        {
            pnlCurriculum = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundGray, Visible = false };

            ConstrainedContainerCurric = new Panel { BackColor = PureWhite, AutoScroll = true };
            ConstrainedContainerCurric.Location = new Point(40, 20);
            ConstrainedContainerCurric.Size = new Size(1000 - 80, 600 - 40); // Initial bounds
            ConstrainedContainerCurric.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ConstrainedContainerCurric.Padding = new Padding(20);
            ConstrainedContainerCurric.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, ConstrainedContainerCurric.ClientRectangle, BorderLight, ButtonBorderStyle.Solid);
            
            pnlCurriculum.Resize += (s, e) => {
                ConstrainedContainerCurric.Size = new Size(pnlCurriculum.Width - 80, pnlCurriculum.Height - 40);
            };

            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 600, BackColor = BorderLight };
            
            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = PureWhite, Padding = new Padding(30) };
            FlowLayoutPanel flpLeft = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            flpLeft.SizeChanged += (s, e) => {
                flpLeft.SuspendLayout();
                foreach (Control c in flpLeft.Controls) {
                    c.Width = flpLeft.ClientSize.Width - 10;
                }
                flpLeft.ResumeLayout(true);
            };

            Label l1 = new Label { Text = "Add New Lesson", Font = new Font("Segoe UI", 14, FontStyle.Bold), Margin = new Padding(0,0,0,20) };
            flpLeft.Controls.Add(l1);

            txtLessonTitle = new TextBox { Font = new Font("Segoe UI", 11) };
            flpLeft.Controls.Add(CreateMaterialInputGroup("Lesson Name", txtLessonTitle, 290, 45));

            txtLessonDesc = new TextBox { Font = new Font("Segoe UI", 10), Multiline = true, Height = 70 };
            flpLeft.Controls.Add(CreateMaterialInputGroup("Lesson Insight", txtLessonDesc, 290, 90));

            Button btnVideo = CreateMiniUploadButton("ATTACH VIDEO (.mp4)");
            btnVideo.Click += (s, e) => {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Video|*.mp4" })
                    if (ofd.ShowDialog() == DialogResult.OK) { _pendingLessonVideo = ofd.FileName; lblVideoFileName.Text = Path.GetFileName(ofd.FileName); }
            };
            lblVideoFileName = new Label { Text = "none", AutoSize = true, Margin = new Padding(0,0,0,15), ForeColor = Color.Gray };
            flpLeft.Controls.Add(btnVideo); flpLeft.Controls.Add(lblVideoFileName);

            Button btnPdf = CreateMiniUploadButton("ATTACH RESOURCE (.pdf)");
            btnPdf.Click += (s, e) => {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resource|*.pdf" })
                    if (ofd.ShowDialog() == DialogResult.OK) { _pendingLessonResource = ofd.FileName; lblResourceFileName.Text = Path.GetFileName(ofd.FileName); }
            };
            lblResourceFileName = new Label { Text = "none", AutoSize = true, Margin = new Padding(0,0,0,15), ForeColor = Color.Gray };
            flpLeft.Controls.Add(btnPdf); flpLeft.Controls.Add(lblResourceFileName);

            Button btnAddLesson = new Button { Text = "ADD TO SYLLABUS", Height = 45, FlatStyle = FlatStyle.Flat, BackColor = CharcoalDeep, ForeColor = PureWhite, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 10, 0, 0) };
            btnAddLesson.FlatAppearance.BorderSize = 0;
            btnAddLesson.Click += BtnAddLesson_Click;
            flpLeft.Controls.Add(btnAddLesson);

            pnlLeft.Controls.Add(flpLeft);
            split.Panel1.Controls.Add(pnlLeft);

            // Right side - queue
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundGray, Padding = new Padding(20) };
            Label lQ = new Label { Text = "Syllabus Queue", Font = new Font("Segoe UI", 12, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 };
            lbLessonQueue = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10), BackColor = BackgroundGray };
            pnlRight.Controls.Add(lbLessonQueue);
            pnlRight.Controls.Add(lQ);
            split.Panel2.Controls.Add(pnlRight);

            ConstrainedContainerCurric.Controls.Add(split);
            pnlCurriculum.Controls.Add(ConstrainedContainerCurric);
        }

        private Button CreateMiniUploadButton(string text)
        {
            Button btn = new Button { Text = text, Width = 290, Height = 35, FlatStyle = FlatStyle.Flat, BackColor = BorderLight, ForeColor = TextDark, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadInstructorCoursesList()
        {
            using (var db = new AppDbContext())
            {
                var courses = db.Courses.Where(c => c.InstructorID == _instructor.UserID).ToList();
                cmbExistingCourses.Items.Clear();
                cmbExistingCourses.Items.Add("-- Select Course to Edit --");
                foreach (var c in courses) cmbExistingCourses.Items.Add(c);
                cmbExistingCourses.DisplayMember = "Title";
                cmbExistingCourses.SelectedIndex = 0;
            }
        }

        private void CmbExistingCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExistingCourses.SelectedIndex <= 0) return;

            _editingCourse = cmbExistingCourses.SelectedItem as Course;
            if (_editingCourse == null) return;

            txtTitle.Text = _editingCourse.Title;
            txtDescription.Text = _editingCourse.Description;
            cmbCategory.Text = _editingCourse.Category;
            btnSaveMain.Text = "UPDATE DEPLOYED COURSE";
            if (btnDeleteMain != null) btnDeleteMain.Visible = true;

            // Load lessons
            using (var db = new AppDbContext())
            {
                _lessons = db.Lessons.Where(l => l.CourseID == _editingCourse.CourseID).OrderBy(l => l.Order).ToList();
                lbLessonQueue.Items.Clear();
                foreach (var l in _lessons) lbLessonQueue.Items.Add($"{l.Order}. {l.Title}");
            }
        }

        private void ResetToNewMode()
        {
            _editingCourse = null;
            cmbExistingCourses.SelectedIndex = 0;
            txtTitle.Clear(); txtDescription.Clear();
            _lessons.Clear(); lbLessonQueue.Items.Clear();
            btnSaveMain.Text = "DEPLOY FULL COURSE";
            if (btnDeleteMain != null) btnDeleteMain.Visible = false;
        }

        private void BtnAddLesson_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLessonTitle.Text)) return;
            var lesson = new Lesson { Title = txtLessonTitle.Text, Description = txtLessonDesc.Text, VideoURL = _pendingLessonVideo, ResourcePath = _pendingLessonResource, Order = _lessons.Count + 1 };
            _lessons.Add(lesson);
            lbLessonQueue.Items.Add($"{lesson.Order}. {lesson.Title}");
            txtLessonTitle.Clear(); txtLessonDesc.Clear();
            _pendingLessonVideo = _pendingLessonResource = null;
            lblVideoFileName.Text = lblResourceFileName.Text = "none";
        }

        private void BtnDeleteMain_Click(object sender, EventArgs e)
        {
            if (_editingCourse == null) return;
            var confirm = MessageBox.Show($"Are you sure you want to completely delete '{_editingCourse.Title}'? This action cannot be undone.", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        var course = db.Courses.Find(_editingCourse.CourseID);
                        if (course != null)
                        {
                            var oldLessons = db.Lessons.Where(l => l.CourseID == course.CourseID);
                            db.Lessons.RemoveRange(oldLessons);
                            var oldAssessments = db.Assessments.Where(a => a.CourseID == course.CourseID);
                            db.Assessments.RemoveRange(oldAssessments);
                            var oldEnrollments = db.Enrollments.Where(en => en.CourseID == course.CourseID);
                            db.Enrollments.RemoveRange(oldEnrollments);
                            db.Courses.Remove(course);
                            db.SaveChanges();
                        }
                    }
                    MessageBox.Show("Course deleted successfully.", "Course Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetToNewMode();
                    LoadInstructorCoursesList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting course: " + ex.Message);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Course title is mandatory."); return; }
            if (!_lessons.Any()) { MessageBox.Show("Please add at least one lesson to the curriculum."); return; }

            try
            {
                if (!Directory.Exists(LessonFilesBaseDir)) Directory.CreateDirectory(LessonFilesBaseDir);
                
                using (var db = new AppDbContext())
                {
                    Course course;
                    if (_editingCourse != null)
                    {
                        course = db.Courses.Find(_editingCourse.CourseID);
                        course.Title = txtTitle.Text;
                        course.Category = cmbCategory.Text;
                        course.Description = txtDescription.Text;

                        var oldLessons = db.Lessons.Where(l => l.CourseID == course.CourseID);
                        db.Lessons.RemoveRange(oldLessons);
                    }
                    else
                    {
                        course = new Course
                        {
                            Title = txtTitle.Text,
                            Category = cmbCategory.Text,
                            Description = txtDescription.Text,
                            InstructorID = _instructor.UserID,
                            VideoURL = "", 
                            ResourcePath = ""
                        };
                        db.Courses.Add(course);
                    }
                    
                    db.SaveChanges(); // Get/Establish CourseID

                    foreach (var lesson in _lessons)
                    {
                        string vFileName = lesson.VideoURL, rFileName = lesson.ResourcePath;

                        // Process Video
                        if (!string.IsNullOrEmpty(lesson.VideoURL) && File.Exists(lesson.VideoURL))
                        {
                            vFileName = Path.GetFileName(lesson.VideoURL);
                            string destPath = Path.Combine(LessonFilesBaseDir, vFileName);
                            if (lesson.VideoURL != destPath) File.Copy(lesson.VideoURL, destPath, true);
                        }

                        // Process Resource
                        if (!string.IsNullOrEmpty(lesson.ResourcePath) && File.Exists(lesson.ResourcePath))
                        {
                            rFileName = Path.GetFileName(lesson.ResourcePath);
                            string destPath = Path.Combine(LessonFilesBaseDir, rFileName);
                            if (lesson.ResourcePath != destPath) File.Copy(lesson.ResourcePath, destPath, true);
                        }

                        db.Lessons.Add(new Lesson
                        {
                            CourseID = course.CourseID,
                            Title = lesson.Title,
                            Description = lesson.Description,
                            VideoURL = vFileName ?? "",
                            ResourcePath = rFileName ?? "",
                            Order = lesson.Order
                        });
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Epic mastery course synchronized and deployed!", "Studio Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetToNewMode();
                LoadInstructorCoursesList();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += "\nInner: " + ex.InnerException.Message;
                MessageBox.Show("Deployment Error: " + msg);
            }
        }
    }
}
