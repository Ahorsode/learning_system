using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public partial class QuizBuilderForm : Form
    {
        private Instructor _instructor;
        
        // Settings Card
        private ComboBox cmbCourses, cmbAssessmentType;
        
        // Question Card
        private TextBox txtQuestionOrPrompt;
        private TextBox[] txtOptions;
        private ComboBox cmbCorrectAnswer;
        private Panel pnlQuizControls, pnlPromptControls;
        private Panel cardQuestion; 

        // Queue
        private ListBox lbQueue;
        private List<Assessment> _pendingAssessments = new List<Assessment>();

        // Palette
        private Color PureWhite = ColorTranslator.FromHtml("#FFFFFF");
        private Color BackgroundGray = ColorTranslator.FromHtml("#F9FAFB");
        private Color BorderLight = ColorTranslator.FromHtml("#E2E8F0");
        private Color PrimaryVibrant = ColorTranslator.FromHtml("#2563EB");
        private Color SecondaryDark = ColorTranslator.FromHtml("#475569");
        private Color TextDark = ColorTranslator.FromHtml("#0F172A");

        public QuizBuilderForm(Instructor instructor)
        {
            _instructor = instructor;
            InitializeComponentLayout();
            LoadInstructorCourses();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1100, 800);
            this.BackColor = PureWhite;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Font = new Font("Segoe UI", 10);

            // Header Section
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = PureWhite, Padding = new Padding(30, 20, 0, 0) };
            Label lblHeader = new Label { Text = "Classwork & Assessment Builder", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = TextDark, AutoSize = true };
            pnlHeader.Controls.Add(lblHeader);
            Panel pnlLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = BorderLight };
            pnlHeader.Controls.Add(pnlLine);

            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 650, IsSplitterFixed = true, BackColor = BorderLight };
            
            // Left Panel (Builder)
            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = BackgroundGray, Padding = new Padding(30) };
            FlowLayoutPanel flpBuilder = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

            flpBuilder.SizeChanged += (s, e) => {
                flpBuilder.SuspendLayout();
                foreach (Control c in flpBuilder.Controls) c.Width = flpBuilder.ClientSize.Width - 10;
                flpBuilder.ResumeLayout(true);
            };

            // 1. Settings Card
            Panel cardSettings = CreateCardPanel(590, 160);
            Label lblSettingsTitle = new Label { Text = "Target Coordinates & Mode", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(15, 15) };
            
            Label lblCourse = new Label { Text = "Target Course Module", Top = 55, Left = 15, AutoSize = true, ForeColor = Color.Gray };
            cmbCourses = new ComboBox { Top = 75, Left = 15, Width = 350, Height = 35, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, BackColor = BackgroundGray };

            Label lblType = new Label { Text = "Assessment Type", Top = 55, Left = 385, AutoSize = true, ForeColor = Color.Gray };
            cmbAssessmentType = new ComboBox { Top = 75, Left = 385, Width = 190, Height = 35, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, BackColor = BackgroundGray };
            cmbAssessmentType.Items.AddRange(new string[] { "Multiple Choice Quiz", "Word Doc Submission" });
            cmbAssessmentType.SelectedIndex = 0;
            cmbAssessmentType.SelectedIndexChanged += (s, e) => ToggleInputs();

            cardSettings.Controls.AddRange(new Control[] { lblSettingsTitle, lblCourse, cmbCourses, lblType, cmbAssessmentType });
            
            cardSettings.Resize += (s, e) => {
                int gap = 20;
                int totalW = cardSettings.Width - 30; 
                cmbCourses.Width = (int)(totalW * 0.6) - (gap / 2);
                lblType.Left = cmbCourses.Right + gap;
                cmbAssessmentType.Left = cmbCourses.Right + gap;
                cmbAssessmentType.Width = totalW - cmbCourses.Width - gap;
            };

            flpBuilder.Controls.Add(cardSettings);

            // 2. Question Card
            cardQuestion = CreateCardPanel(590, 480);
            Label lblQTitle = new Label { Text = "Assignment Task Formulation", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(15, 15) };

            Label lblQ = new Label { Text = "Task Prompt or Question Text", Top = 55, Left = 15, AutoSize = true, ForeColor = Color.Gray };
            txtQuestionOrPrompt = new TextBox { Top = 75, Left = 15, Width = 560, Height = 90, Multiline = true, BorderStyle = BorderStyle.FixedSingle, BackColor = BackgroundGray };
            txtQuestionOrPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            cardQuestion.Controls.AddRange(new Control[] { lblQTitle, lblQ, txtQuestionOrPrompt });

            // MCQ Controls Wrapper
            pnlQuizControls = new Panel { Top = 180, Left = 15, Width = 560, Height = 280, Visible = true };
            pnlQuizControls.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            
            txtOptions = new TextBox[4];
            char[] labels = { 'A', 'B', 'C', 'D' };
            for (int i = 0; i < 4; i++)
            {
                Label l = new Label { Text = labels[i].ToString(), Top = 10 + (i * 45), Left = 0, Width = 30, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = PrimaryVibrant };
                txtOptions[i] = new TextBox { Top = 5 + (i * 45), Left = 40, Width = 510, Height = 35, BorderStyle = BorderStyle.FixedSingle, BackColor = BackgroundGray };
                txtOptions[i].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                pnlQuizControls.Controls.Add(l);
                pnlQuizControls.Controls.Add(txtOptions[i]);
            }

            Label lblAns = new Label { Text = "Verified Correct Answer", Top = 190, Left = 40, AutoSize = true, ForeColor = Color.Gray };
            cmbCorrectAnswer = new ComboBox { Top = 210, Left = 40, Width = 250, Height = 35, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, BackColor = BackgroundGray };
            cmbCorrectAnswer.Items.AddRange(new string[] { "Option A", "Option B", "Option C", "Option D" });
            cmbCorrectAnswer.SelectedIndex = 0;
            pnlQuizControls.Controls.Add(lblAns);
            pnlQuizControls.Controls.Add(cmbCorrectAnswer);
            cardQuestion.Controls.Add(pnlQuizControls);

            // Prompt / Doc Controls Wrapper
            pnlPromptControls = new Panel { Top = 180, Left = 15, Width = 560, Height = 100, Visible = false };
            pnlPromptControls.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label lblDocInfo = new Label { Text = "Student will be required to upload a strict .docx file format in direct response to the task prompt above.", ForeColor = SecondaryDark, Top = 20, Left = 10, Width = 500, Height = 50, Font = new Font("Segoe UI", 10, FontStyle.Italic) };
            pnlPromptControls.Controls.Add(lblDocInfo);
            cardQuestion.Controls.Add(pnlPromptControls);

            flpBuilder.Controls.Add(cardQuestion);
            
            pnlLeft.Controls.Add(flpBuilder);
            split.Panel1.Controls.Add(pnlLeft);

            // Right Panel (Queue & Actions)
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 20), BackColor = PureWhite };
            
            Label lblQueueHeader = new Label { Text = "Syllabus Injection Queue", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = TextDark, Dock = DockStyle.Top, Height = 30 };
            
            // Queue List Wrapper
            Panel pnlQueueBorder = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = BorderLight };
            lbQueue = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10), BackColor = BackgroundGray };
            pnlQueueBorder.Controls.Add(lbQueue);
            
            // Bottom Action Cluster
            Panel pnlActions = new Panel { Dock = DockStyle.Bottom, Height = 150, BackColor = PureWhite, Padding = new Padding(0, 20, 0, 0) };
            
            Button btnAdd = new Button { Text = "QUEUE FOR PUBLICATION", Top = 20, Left = pnlRight.Width - 250 - 40, Width = 250, Height = 45, FlatStyle = FlatStyle.Flat, BackColor = PureWhite, ForeColor = SecondaryDark, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderColor = SecondaryDark;
            btnAdd.Click += BtnAdd_Click;

            Button btnPublish = new Button { Text = "PUBLISH EVERYTHING", Top = 75, Left = pnlRight.Width - 250 - 40, Width = 250, Height = 55, FlatStyle = FlatStyle.Flat, BackColor = PrimaryVibrant, ForeColor = PureWhite, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPublish.FlatAppearance.BorderSize = 0;
            btnPublish.Click += BtnPublish_Click;
            
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Controls.Add(btnPublish);

            // Keep buttons anchored right dynamically
            pnlRight.Resize += (s, e) => {
                btnAdd.Left = pnlRight.Width - 250 - 20;
                btnPublish.Left = pnlRight.Width - 250 - 20;
            };

            pnlRight.Controls.Add(pnlQueueBorder);
            pnlRight.Controls.Add(pnlActions);
            pnlRight.Controls.Add(lblQueueHeader);
            split.Panel2.Controls.Add(pnlRight);

            this.Controls.Add(split);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateCardPanel(int initialWidth, int height)
        {
            Panel card = new Panel
            {
                Width = initialWidth,
                Height = height,
                BackColor = PureWhite,
                Margin = new Padding(0, 0, 0, 20)
            };
            
            card.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, BorderLight, ButtonBorderStyle.Solid);
            };

            return card;
        }

        private void ToggleInputs()
        {
            bool isQuiz = cmbAssessmentType.SelectedIndex == 0;
            pnlQuizControls.Visible = isQuiz;
            pnlPromptControls.Visible = !isQuiz;
            
            cardQuestion.Height = isQuiz ? 480 : 300;
        }

        private void LoadInstructorCourses()
        {
            using (var db = new AppDbContext())
            {
                var courses = db.Courses.Where(c => c.InstructorID == _instructor.UserID).ToList();
                cmbCourses.DataSource = courses;
                cmbCourses.DisplayMember = "Title";
                cmbCourses.ValueMember = "CourseID";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestionOrPrompt.Text)) { MessageBox.Show("Text content required."); return; }
            if (cmbCourses.SelectedValue == null) { MessageBox.Show("Please select a valid course."); return; }

            var a = new Assessment
            {
                CourseID = (int)cmbCourses.SelectedValue,
                AssessmentType = cmbAssessmentType.SelectedIndex == 0 ? "Quiz" : "DocSubmission",
                Title = cmbAssessmentType.Text
            };

            if (a.AssessmentType == "Quiz")
            {
                if (txtOptions.Any(t => string.IsNullOrWhiteSpace(t.Text))) { MessageBox.Show("All 4 MCQ options must be completed."); return; }
                string optionsStr = string.Join(",", txtOptions.Select(t => t.Text.Trim()));
                a.QuestionData = $"{txtQuestionOrPrompt.Text.Trim()}|{optionsStr}";
                a.AutomaticGradingLogic = txtOptions[cmbCorrectAnswer.SelectedIndex].Text.Trim();
            }
            else
            {
                a.Prompt = txtQuestionOrPrompt.Text.Trim();
            }

            _pendingAssessments.Add(a);
            lbQueue.Items.Add($"[{a.AssessmentType}] {txtQuestionOrPrompt.Text.Substring(0, Math.Min(25, txtQuestionOrPrompt.Text.Length))}...");
            
            txtQuestionOrPrompt.Clear();
            foreach (var t in txtOptions) t.Clear();
            cmbCorrectAnswer.SelectedIndex = 0;
        }

        private void BtnPublish_Click(object sender, EventArgs e)
        {
            if (!_pendingAssessments.Any()) { MessageBox.Show("No items in queue to publish."); return; }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Assessments.AddRange(_pendingAssessments);
                    db.SaveChanges();
                }
                MessageBox.Show($"Successfully published {_pendingAssessments.Count} assessment module(s)!", "Published to Network", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _pendingAssessments.Clear();
                lbQueue.Items.Clear();
            }
            catch (Exception ex) { MessageBox.Show("Error publishing: " + ex.Message); }
        }
    }
}
