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
    public class AssessmentQuizForm : Form
    {
        private Person _user;
        private TabControl tcAssessment;
        private TabPage tpInstructor, tpStudent;
        private TextBox txtCourseId, txtQuestion, txtCorrectAnswer;
        private Button btnSaveQuestion;
        private ComboBox cmbMyEnrolledCourses;
        private Label lblCurrentQuestion;
        private RadioButton[] rbOptions;
        private Button btnSubmitQuiz;
        private List<Assessment> _currentQuiz;

        public AssessmentQuizForm(Person user)
        {
            _user = user;
            InitializeComponent();
            SetupRoleView();
        }

        private void InitializeComponent()
        {
            this.Text = "Assessment Hub";
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.Background;
            this.ForeColor = Theme.TextPrimary;
            this.Font = new Font("Segoe UI", 12);

            tcAssessment = new TabControl();
            tcAssessment.Dock = DockStyle.Fill;
            tcAssessment.Appearance = TabAppearance.FlatButtons;

            tpInstructor = new TabPage();
            tpInstructor.BackColor = Theme.Background;
            tpInstructor.Text = "INSTRUCTOR";
            
            tpStudent = new TabPage();
            tpStudent.BackColor = Theme.Background;
            tpStudent.Text = "STUDENT";

            // Instructor View
            Panel pnlInst = new Panel();
            pnlInst.Dock = DockStyle.Fill;
            pnlInst.Padding = new Padding(40);
            
            Label lblHeaderI = new Label { Text = "ASSESSMENT DESIGNER", Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleLeft, BackColor = Theme.SecondaryAccent, ForeColor = Theme.TextPrimary, Padding = new Padding(15,0,0,0) };
            
            Panel pnlIForm = new Panel();
            pnlIForm.Dock = DockStyle.Fill;
            pnlIForm.Padding = new Padding(0, 30, 0, 0);

            Label lblCId = new Label { Text = "Target Course ID", Top = 20, Left = 0, AutoSize = true };
            txtCourseId = new TextBox { Top = 60, Left = 0, Width = 200, Height = 40, AutoSize = false, BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.DarkSidebar, ForeColor = Theme.TextPrimary };
            
            Label lblQ = new Label { Text = "Question (Format: Question?|A,B,C,D)", Top = 120, Left = 0, AutoSize = true };
            txtQuestion = new TextBox { Top = 160, Left = 0, Width = 800, Height = 120, Multiline = true, AutoSize = false, BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.DarkSidebar, ForeColor = Theme.TextPrimary };
            
            Label lblA = new Label { Text = "Correct Answer Choice", Top = 300, Left = 0, AutoSize = true };
            txtCorrectAnswer = new TextBox { Top = 340, Left = 0, Width = 400, Height = 40, AutoSize = false, BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.DarkSidebar, ForeColor = Theme.TextPrimary };

            btnSaveQuestion = new Button();
            btnSaveQuestion.Text = "PUBLISH ASSESSMENT";
            btnSaveQuestion.Top = 410;
            btnSaveQuestion.Left = 0;
            btnSaveQuestion.Width = 280;
            btnSaveQuestion.Height = 60;
            btnSaveQuestion.AutoSize = false;
            btnSaveQuestion.BackColor = Theme.PrimaryAccent;
            btnSaveQuestion.ForeColor = Theme.TextPrimary;
            btnSaveQuestion.FlatStyle = FlatStyle.Flat;
            btnSaveQuestion.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSaveQuestion.FlatAppearance.BorderSize = 0;
            btnSaveQuestion.Click += BtnSaveQuestion_Click;

            pnlIForm.Controls.AddRange(new Control[] { lblCId, txtCourseId, lblQ, txtQuestion, lblA, txtCorrectAnswer, btnSaveQuestion });
            pnlInst.Controls.Add(pnlIForm);
            pnlInst.Controls.Add(lblHeaderI);
            tpInstructor.Controls.Add(pnlInst);

            // Student View
            Panel pnlStud = new Panel();
            pnlStud.Dock = DockStyle.Fill;
            pnlStud.Padding = new Padding(40);
            
            Label lblHeaderS = new Label { Text = "EXAMINATION ENGINE", Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleLeft, BackColor = Theme.SecondaryAccent, ForeColor = Theme.TextPrimary, Padding = new Padding(15,0,0,0) };
            
            Panel pnlSContent = new Panel();
            pnlSContent.Dock = DockStyle.Fill;
            pnlSContent.Padding = new Padding(0, 30, 0, 0);

            Label lblSelect = new Label { Text = "Course Selection:", Top = 20, Left = 0, AutoSize = true };
            cmbMyEnrolledCourses = new ComboBox();
            cmbMyEnrolledCourses.Top = 60;
            cmbMyEnrolledCourses.Left = 0;
            cmbMyEnrolledCourses.Width = 500;
            cmbMyEnrolledCourses.Height = 40;
            cmbMyEnrolledCourses.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMyEnrolledCourses.FlatStyle = FlatStyle.Flat;
            cmbMyEnrolledCourses.BackColor = Theme.DarkSidebar;
            cmbMyEnrolledCourses.ForeColor = Theme.TextPrimary;
            cmbMyEnrolledCourses.SelectedIndexChanged += CmbMyEnrolledCourses_SelectedIndexChanged;

            lblCurrentQuestion = new Label();
            lblCurrentQuestion.Text = "Choose a module to initiate verification.";
            lblCurrentQuestion.Font = new Font("Segoe UI", 16);
            lblCurrentQuestion.ForeColor = Theme.SecondaryAccent;
            lblCurrentQuestion.Top = 130;
            lblCurrentQuestion.Left = 0;
            lblCurrentQuestion.Width = 900;
            lblCurrentQuestion.Height = 80;
            lblCurrentQuestion.TextAlign = ContentAlignment.MiddleLeft;
            
            rbOptions = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                rbOptions[i] = new RadioButton();
                rbOptions[i].Top = 220 + (i * 55);
                rbOptions[i].Left = 10;
                rbOptions[i].Width = 800;
                rbOptions[i].Height = 40;
                rbOptions[i].Visible = false;
                rbOptions[i].Font = new Font("Segoe UI", 12);
                rbOptions[i].ForeColor = Theme.TextPrimary;
                pnlSContent.Controls.Add(rbOptions[i]);
            }

            btnSubmitQuiz = new Button();
            btnSubmitQuiz.Text = "SUBMIT VERIFICATION";
            btnSubmitQuiz.Top = 460;
            btnSubmitQuiz.Left = 0;
            btnSubmitQuiz.Width = 280;
            btnSubmitQuiz.Height = 60;
            btnSubmitQuiz.AutoSize = false;
            btnSubmitQuiz.BackColor = Theme.PrimaryAccent;
            btnSubmitQuiz.ForeColor = Theme.TextPrimary;
            btnSubmitQuiz.FlatStyle = FlatStyle.Flat;
            btnSubmitQuiz.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSubmitQuiz.Visible = false;
            btnSubmitQuiz.FlatAppearance.BorderSize = 0;
            btnSubmitQuiz.Click += BtnSubmitQuiz_Click;

            pnlSContent.Controls.AddRange(new Control[] { lblSelect, cmbMyEnrolledCourses, lblCurrentQuestion, btnSubmitQuiz });
            pnlStud.Controls.Add(pnlSContent);
            pnlStud.Controls.Add(lblHeaderS);
            tpStudent.Controls.Add(pnlStud);

            tcAssessment.TabPages.Add(tpInstructor);
            tcAssessment.TabPages.Add(tpStudent);
            this.Controls.Add(tcAssessment);
        }

        private void SetupRoleView()
        {
            if (_user is Student)
            {
                tcAssessment.TabPages.Remove(tpInstructor);
                LoadEnrolledCourses();
            }
            else
            {
                tcAssessment.TabPages.Remove(tpStudent);
            }
        }

        private void BtnSaveQuestion_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCourseId.Text, out int cId)) { MessageBox.Show("Valid Course ID is required."); return; }
            if (string.IsNullOrWhiteSpace(txtQuestion.Text)) { MessageBox.Show("Context required."); return; }
            using (var db = new AppDbContext())
            {
                db.Assessments.Add(new Assessment { CourseID = cId, QuestionData = txtQuestion.Text, AutomaticGradingLogic = txtCorrectAnswer.Text });
                db.SaveChanges();
            }
            MessageBox.Show("Assessment live!", "Published"); 
            txtQuestion.Clear(); txtCorrectAnswer.Clear();
        }

        private void LoadEnrolledCourses()
        {
            using (var db = new AppDbContext())
            {
                var en = db.Enrollments.Where(e => e.UserID == _user.UserID).Select(e => e.CourseID).ToList();
                var courses = db.Courses.Where(c => en.Contains(c.CourseID)).ToList();
                cmbMyEnrolledCourses.DataSource = courses;
                cmbMyEnrolledCourses.DisplayMember = "Title";
                cmbMyEnrolledCourses.ValueMember = "CourseID";
            }
        }

        private void CmbMyEnrolledCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMyEnrolledCourses.SelectedValue is int cId)
            {
                using (var db = new AppDbContext())
                {
                    _currentQuiz = db.Assessments.Where(a => a.CourseID == cId).ToList();
                    if (_currentQuiz.Any()) DisplayNextQuestion();
                    else { lblCurrentQuestion.Text = "No assessment available."; btnSubmitQuiz.Visible = false; foreach(var rb in rbOptions) rb.Visible = false; }
                }
            }
        }

        private void DisplayNextQuestion()
        {
            if (_currentQuiz == null || !_currentQuiz.Any()) return;
            var q = _currentQuiz.First();
            var parts = q.QuestionData.Split('|');
            lblCurrentQuestion.Text = parts[0];
            if (parts.Length > 1)
            {
                var opts = parts[1].Split(',');
                for (int i = 0; i < 4; i++)
                {
                    if (i < opts.Length) { rbOptions[i].Text = opts[i]; rbOptions[i].Visible = true; rbOptions[i].Checked = false; }
                    else rbOptions[i].Visible = false;
                }
                btnSubmitQuiz.Visible = true;
            }
        }

        private void BtnSubmitQuiz_Click(object sender, EventArgs e)
        {
            var selected = rbOptions.FirstOrDefault(r => r.Checked);
            if (selected == null) { MessageBox.Show("Select an answer."); return; }
            var q = _currentQuiz.First();
            bool isCorrect = selected.Text.Trim().Equals(q.AutomaticGradingLogic.Trim(), StringComparison.OrdinalIgnoreCase);
            if (isCorrect) MessageBox.Show("ACCURATE!", "Validation Success");
            else MessageBox.Show($"INACCURATE. Expected: {q.AutomaticGradingLogic}", "Validation Fail");
        }
    }
}
