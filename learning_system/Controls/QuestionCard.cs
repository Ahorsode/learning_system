using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using LearningEcosystem.Helpers;
using LearningEcosystem.Models;

namespace LearningEcosystem.Controls
{
    public partial class QuestionCard : UserControl
    {
        private Label lblQuestion;
        private Panel pnlOptions;
        private RadioButton[] rbOptions;
        private string _correctAnswer;

        public QuestionCard()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(750, 300);
            this.BackColor = Color.White;
            this.Padding = new Padding(35);
            this.Margin = new Padding(0, 15, 0, 15);
            
            lblQuestion = new Label
            {
                Text = "Question text goes here?",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Theme.DarkSlate,
                Dock = DockStyle.Top,
                Height = 70,
                AutoSize = false
            };

            pnlOptions = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 0, 0) };
            
            rbOptions = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                rbOptions[i] = new RadioButton
                {
                    Text = $"Option {i + 1}",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.DimGray,
                    Top = i * 45,
                    Width = 650,
                    Height = 35,
                    Cursor = Cursors.Hand
                };
                pnlOptions.Controls.Add(rbOptions[i]);
            }

            this.Controls.Add(pnlOptions);
            this.Controls.Add(lblQuestion);

            this.MouseEnter += (s, e) => this.BackColor = Theme.HoverBackground;
            this.MouseLeave += (s, e) => this.BackColor = Color.White;

            this.Paint += (s, e) => {
                using (Pen p = new Pen(Theme.BorderGray, 2))
                {
                    e.Graphics.DrawRectangle(p, 1, 1, this.Width - 3, this.Height - 3);
                }
            };
        }

        public void Populate(Assessment a)
        {
            _correctAnswer = a.AutomaticGradingLogic;
            var parts = a.QuestionData.Split('|');
            lblQuestion.Text = parts[0];

            if (parts.Length > 1)
            {
                var opts = parts[1].Split(',');
                for (int i = 0; i < 4; i++)
                {
                    if (i < opts.Length)
                    {
                        rbOptions[i].Text = opts[i].Trim();
                        rbOptions[i].Visible = true;
                        rbOptions[i].Checked = false;
                    }
                    else
                    {
                        rbOptions[i].Visible = false;
                    }
                }
            }
            
            int visibleOptions = rbOptions.Count(r => r.Visible);
            this.Height = 140 + (visibleOptions * 45);
        }

        public bool IsCorrect()
        {
            var selected = rbOptions.FirstOrDefault(r => r.Checked);
            if (selected == null) return false;
            return selected.Text.Equals(_correctAnswer?.Trim() ?? "", StringComparison.OrdinalIgnoreCase);
        }
    }
}
