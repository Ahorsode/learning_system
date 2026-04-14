using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using LearningEcosystem.Controls;

namespace LearningEcosystem
{
    public partial class TakeQuizForm : Form
    {
        private Course _course;
        private Student _student;
        private FlowLayoutPanel flpContent;
        private List<QuestionCard> _questionCards = new List<QuestionCard>();
        private List<DocSubmissionCard> _docCards = new List<DocSubmissionCard>();

        // Parameterless constructor to allow Visual Studio Designer to instantiate the form
        public TakeQuizForm()
        {
            // Do not call LoadQuiz here because it accesses the database and other runtime-only resources.
            InitializeComponentLayout();
        }

        public TakeQuizForm(Course course, Student student)
        {
            _course = course;
            _student = student;
            InitializeComponentLayout();
            LoadQuiz();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(1000, 800);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.Sizable; 
            this.StartPosition = FormStartPosition.CenterParent;
            // Use a safe fallback title when _course is null (design-time)
            this.Text = $"Assessments: {_course?.Title ?? "Course Preview"}";

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White, Padding = new Padding(30, 0, 0, 0) };
            Label lblHeader = new Label { Text = "Knowledge Check & Assignments", Font = new Font("Segoe UI", 22, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            pnlHeader.Controls.Add(lblHeader);

            flpContent = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(50), BackColor = Theme.OffWhite };

            Panel pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.White };
            
            Button btnSubmit = new Button { Text = "COMPLETE ALL TASKS", Width = 350, Height = 50, FlatStyle = FlatStyle.Flat, BackColor = Theme.ElectricTeal, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSubmit.FlatAppearance.BorderSize = 0;
            // Center horizontal
            btnSubmit.Location = new Point((this.Size.Width - btnSubmit.Width) / 2, 25);
            btnSubmit.Anchor = AnchorStyles.Top; 
            btnSubmit.Click += BtnSubmit_Click;
            Theme.ApplyHoverEffect(btnSubmit, Theme.ElectricTeal, Theme.VibrantPurple);
            pnlFooter.Controls.Add(btnSubmit);

            this.Controls.Add(flpContent);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlHeader);
        }

        private void LoadQuiz()
        {
            flpContent.Controls.Clear();
            _questionCards.Clear();
            _docCards.Clear();

            // === ATTEMPT LOCK: Check if already submitted ===
            using (var db = new AppDbContext())
            {
                var existing = db.QuizAttempts.FirstOrDefault(a => a.UserID == _student.UserID && a.CourseID == _course.CourseID);
                if (existing != null)
                {
                    ShowResultsScreen(existing.Score, existing.Total);
                    return;
                }
            }

            using (var db = new AppDbContext())
            {
                var assessments = db.Assessments.Where(a => a.CourseID == _course.CourseID).ToList();
                
                if (!assessments.Any())
                {
                    Label lblEmpty = new Label { Text = "No assessments or assignments found for this course yet.", AutoSize = true, Font = new Font("Segoe UI", 12), ForeColor = Color.Gray };
                    flpContent.Controls.Add(lblEmpty);
                    return;
                }

                foreach (var a in assessments)
                {
                    if (a.AssessmentType == "Quiz")
                    {
                        var card = new QuestionCard();
                        card.Populate(a);
                        _questionCards.Add(card);
                        flpContent.Controls.Add(card);
                    }
                    else
                    {
                        var dCard = new DocSubmissionCard();
                        dCard.Populate(a);
                        _docCards.Add(dCard);
                        flpContent.Controls.Add(dCard);
                    }
                }
            }
        }

        private void ShowResultsScreen(int score, int total)
        {
            flpContent.Controls.Clear();
            _questionCards.Clear();

            Panel pnlResult = new Panel { Width = 700, Height = 400, Margin = new Padding(0, 40, 0, 0), BackColor = Color.White };
            pnlResult.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlResult.ClientRectangle, Theme.BorderGray, ButtonBorderStyle.Solid);

            Label lblDone = new Label
            {
                Text = "✓  Assessment Already Submitted",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Theme.ElectricTeal,
                AutoSize = false, Width = 660, Height = 50,
                Location = new Point(20, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            double pct = total > 0 ? Math.Round((double)score / total * 100, 1) : 0;
            Label lblScore = new Label
            {
                Text = $"Your Score: {score} / {total}   ({pct}%)",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = pct >= 50 ? Theme.ElectricTeal : Color.Firebrick,
                AutoSize = false, Width = 660, Height = 80,
                Location = new Point(20, 110),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblMsg = new Label
            {
                Text = pct >= 50 ? "Well done! You passed this assessment." : "Keep studying and ask your instructor for guidance.",
                Font = new Font("Segoe UI", 13),
                ForeColor = Color.DimGray,
                AutoSize = false, Width = 660, Height = 40,
                Location = new Point(20, 210),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblLock = new Label
            {
                Text = "🔒  You may only attempt each quiz once.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = false, Width = 660, Height = 30,
                Location = new Point(20, 280),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlResult.Controls.AddRange(new Control[] { lblDone, lblScore, lblMsg, lblLock });
            flpContent.Controls.Add(pnlResult);

            // Hide the submit button since there's nothing to submit
            foreach (Control c in this.Controls)
            {
                if (c is Panel p)
                    foreach (Control pc in p.Controls)
                        if (pc is Button b && b.Text.Contains("COMPLETE"))
                            b.Visible = false;
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            int quizScore = 0;
            int quizTotal = _questionCards.Count;
            bool submissionsMade = false;

            foreach (var card in _questionCards)
            {
                if (card.IsCorrect()) quizScore++;
            }

            string subDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "StudentSubmissions");
            if (!Directory.Exists(subDir)) Directory.CreateDirectory(subDir);

            using (var db = new AppDbContext())
            {
                foreach (var dCard in _docCards)
                {
                    if (!string.IsNullOrEmpty(dCard.SelectedFilePath) && File.Exists(dCard.SelectedFilePath))
                    {
                        string fileName = $"{_student.UserID}_{DateTime.Now.Ticks}_{Path.GetFileName(dCard.SelectedFilePath)}";
                        string destPath = Path.Combine(subDir, fileName);
                        File.Copy(dCard.SelectedFilePath, destPath, true);

                        db.Submissions.Add(new Submission
                        {
                            QuizID = 0, 
                            UserID = _student.UserID,
                            SubmittedFilePath = Path.Combine("StudentSubmissions", fileName),
                            SubmissionDate = DateTime.Now
                        });
                        submissionsMade = true;
                    }
                }

                // Save quiz attempt so it can't be retaken
                if (quizTotal > 0)
                {
                    db.QuizAttempts.Add(new QuizAttempt
                    {
                        UserID = _student.UserID,
                        CourseID = _course.CourseID,
                        Score = quizScore,
                        Total = quizTotal,
                        SubmittedAt = DateTime.Now
                    });
                }

                db.SaveChanges();

                // Check if entire course is now completed (quiz could be the final step)
                CompletionHelper.CheckAndAwardCertificate(_student.UserID, _course.CourseID);
            }

            string resultMsg = "Assessment Complete!";
            if (quizTotal > 0) resultMsg += $"\nQuiz Score: {quizScore} / {quizTotal}";
            if (submissionsMade) resultMsg += "\nYour document assignments have been uploaded successfully.";
            
            MessageBox.Show(resultMsg, "Submission Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
