using System;
using System.Drawing;
using System.Windows.Forms;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem.Controls
{
    public partial class CourseCard : UserControl
    {
        private PictureBox picThumbnail;
        private Label lblTitle;
        private Label lblInstructor;
        private ProgressBar pbProgress;
        private Button btnAction;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action<Course> OnActionClick { get; set; }
        private Course _course;
        private int _studentID;
        private Enrollment _enrollment;

        public CourseCard()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.Size = new Size(280, 320);
            this.BackColor = Color.White;
            this.Margin = new Padding(15);
            this.Padding = new Padding(1); // Border effect
            
            // Header Image Placeholder
            picThumbnail = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = Theme.TertiaryAccent,
                SizeMode = PictureBoxSizeMode.CenterImage
            };

            // Info Container
            Panel pnlInfo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 10, 15, 10) };

            lblTitle = new Label
            {
                Text = "Course Title",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 55,
                AutoEllipsis = true
            };

            lblInstructor = new Label
            {
                Text = "Instructor Name",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 25
            };

            // Progress Bar
            pbProgress = new ProgressBar
            {
                Dock = DockStyle.Bottom,
                Height = 8,
                Style = ProgressBarStyle.Continuous,
                Visible = false
            };

            // Action Button
            btnAction = new Button
            {
                Text = "Enroll Now",
                Dock = DockStyle.Bottom,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.VibrantPurple,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.Click += (s, e) => HandleActionClick();

            // Button Hover Logic relies on manual check now
            btnAction.MouseEnter += (s, e) => { 
                btnAction.BackColor = (_enrollment != null) ? ColorTranslator.FromHtml("#0B7A70") : Theme.ElectricTeal; 
            };
            btnAction.MouseLeave += (s, e) => { 
                btnAction.BackColor = (_enrollment != null) ? Theme.ElectricTeal : Theme.VibrantPurple; 
            };

            pnlInfo.Controls.Add(lblInstructor);
            pnlInfo.Controls.Add(lblTitle);
            
            this.Controls.Add(pnlInfo);
            this.Controls.Add(pbProgress);
            this.Controls.Add(btnAction);
            this.Controls.Add(picThumbnail);

            // Card Hover logic
            this.MouseEnter += (s, e) => this.BackColor = Theme.HoverBackground;
            this.MouseLeave += (s, e) => this.BackColor = Color.White;

            this.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = GetRoundedPath(new Rectangle(0, 0, this.Width - 1, this.Height - 1), Theme.CornerRadius))
                using (Pen p = new Pen(Theme.BorderGray, 1))
                {
                    e.Graphics.DrawPath(p, path);
                }
            };
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            using (var path = GetRoundedPath(new Rectangle(0, 0, this.Width, this.Height), Theme.CornerRadius))
            {
                this.Region = new Region(path);
            }
        }

        private System.Drawing.Drawing2D.GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void Populate(Course course, string instructorName, Enrollment enrollment, int studentID)
        {
            _course = course;
            _studentID = studentID;
            _enrollment = enrollment;
            lblTitle.Text = course.Title;
            lblInstructor.Text = instructorName;
            
            // Set a random consistent color block for visual variety if no image
            int colorIndex = course.CourseID % 5;
            Color[] placeholderColors = { Color.CadetBlue, Color.IndianRed, Color.MediumSeaGreen, Color.SlateGray, Color.Goldenrod };
            picThumbnail.BackColor = placeholderColors[colorIndex];

            UpdateUIState();
        }

        private void UpdateUIState()
        {
            if (_enrollment != null)
            {
                btnAction.Text = "Continue Learning";
                btnAction.BackColor = Theme.ElectricTeal;
                pbProgress.Visible = true;
                
                // Progress Logic
                int progress = 0;
                if (_enrollment.CompletionStatus == "Completed") progress = 100;
                else if (int.TryParse(_enrollment.CompletionStatus.Replace("%", ""), out int p)) progress = p;
                
                pbProgress.Value = Math.Min(100, Math.Max(0, progress));
            }
            else
            {
                btnAction.Text = "Enroll Now";
                btnAction.BackColor = Theme.VibrantPurple;
                pbProgress.Visible = false;
            }
        }

        private void HandleActionClick()
        {
            if (_enrollment == null)
            {
                // Logic to Enroll
                using (var db = new LearningEcosystem.Data.AppDbContext())
                {
                    _enrollment = new Enrollment
                    {
                        UserID = _studentID,
                        CourseID = _course.CourseID,
                        CompletionStatus = "Not Started"
                    };
                    db.Enrollments.Add(_enrollment);
                    db.SaveChanges();
                }
                
                // Immediately update UI
                UpdateUIState();
            }
            else
            {
                // Trigger navigation to player
                OnActionClick?.Invoke(_course);
            }
        }
    }
}
