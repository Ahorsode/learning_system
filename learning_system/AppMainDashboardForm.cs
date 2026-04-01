using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class AppMainDashboardForm : Form
    {
        private Person _user;
        private Panel pnlSidebar, pnlContent;
        private Label lblRoleStatus;
        
        private List<Button> _navButtons = new List<Button>();
        private Button _activeNavButton = null;

        private Color CharcoalDeep = Theme.DeepIndigo;
        private Color CharcoalActive = Theme.TranslucentActive;
        private Color PrimaryVibrant = Theme.VibrantPurple;
        private Color PureWhite = ColorTranslator.FromHtml("#FFFFFF");
        private Color TextSubdued = Color.Gray;

        public AppMainDashboardForm(Person user)
        {
            _user = user;
            InitializeComponent();
            SetupSidebar();
            DefaultLandingPage();
        }

        private void DefaultLandingPage()
        {
            if (_user is Student stud) OpenChildForm(new CourseLibraryForm(stud));
            else OpenChildForm(new ManagementWelcomeForm(_user));
            
            // Set first button as active
            if (_navButtons.Count > 0)
                SetActiveTab(_navButtons[0]);
        }

        private void InitializeComponent()
        {
            this.Text = "Learning Ecosystem Dashboard";
            this.Size = new Size(1300, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Font = new Font("Segoe UI", 10);
            this.BackColor = Theme.OffWhite;

            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = CharcoalDeep }; 

            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Theme.OffWhite }; 

            Label lblBrand = new Label
            {
                Text = "ECOSYSTEM",
                ForeColor = PureWhite,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Top = 30,
                Left = 30,
                AutoSize = true
            };
            pnlSidebar.Controls.Add(lblBrand);

            lblRoleStatus = new Label
            {
                Text = _user.Role.ToUpper(),
                ForeColor = PrimaryVibrant,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Top = 65,
                Left = 32,
                AutoSize = true
            };
            pnlSidebar.Controls.Add(lblRoleStatus);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
        }

        private void SetupSidebar()
        {
            int y = 140;
            if (_user is Admin)
            {
                AddSidebarButton("Dashboard", y, () => OpenChildForm(new ManagementWelcomeForm(_user)));
                y += 55;
                AddSidebarButton("User Control", y, () => OpenChildForm(new AdminManagementForm()));
            }
            else if (_user is Instructor inst)
            {
                AddSidebarButton("Dashboard", y, () => OpenChildForm(new ManagementWelcomeForm(_user)));
                y += 55;
                AddSidebarButton("Content Manager", y, () => OpenChildForm(new CourseManagementForm(inst)));
                y += 55;
                AddSidebarButton("Performance Hub", y, () => OpenChildForm(new AnalyticsForm(_user)));
                y += 55;
                AddSidebarButton("Classwork Builder", y, () => OpenChildForm(new QuizBuilderForm(inst)));
                y += 55;
                AddSidebarButton("Community Hub", y, () => OpenChildForm(new CommunityHubForm(_user)));
            }
            else if (_user is Student stud)
            {
                AddSidebarButton("Course Catalog", y, () => OpenChildForm(new CourseLibraryForm(stud)));
                y += 55;
                AddSidebarButton("Assignments", y, () => OpenChildForm(new MyStudiesForm(stud)));
                y += 55;
                AddSidebarButton("Achievement Hub", y, () => OpenChildForm(new AnalyticsForm(_user)));
                y += 55;
                AddSidebarButton("Community Hub", y, () => OpenChildForm(new CommunityHubForm(_user)));
            }
            
            Label lblUser = new Label
            {
                Text = $"Welcome, {_user.FullName}\nRole: {_user.Role}",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                Dock = DockStyle.Bottom,
                Height = 80,
                TextAlign = ContentAlignment.TopCenter,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Logout is special, don't add to nav list for active state
            Button btnLogout = CreateBaseButton("Logout", 0, Color.Transparent);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.ForeColor = Color.IndianRed;
            btnLogout.Click += (s, e) => this.Close();

            // Add bottom-up (lblUser first, then btnLogout will be above it)
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(lblUser);
        }

        private Button CreateBaseButton(string text, int y, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Top = y,
                Left = 0,
                Width = 280,
                Height = 55,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(30, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AddSidebarButton(string text, int y, Action onClick)
        {
            Button btn = CreateBaseButton(text, y, Color.Transparent);
            
            btn.Click += (s, e) => 
            {
                SetActiveTab(btn);
                onClick();
            };
            
            btn.MouseEnter += (s, e) => { 
                if (_activeNavButton != btn) 
                    btn.BackColor = Color.FromArgb(50, 255, 255, 255); // translucent hover
            };
            btn.MouseLeave += (s, e) => { 
                if (_activeNavButton != btn) 
                    btn.BackColor = Color.Transparent; 
            };
            
            btn.Paint += Btn_Paint; // Draw left accent

            _navButtons.Add(btn);
            pnlSidebar.Controls.Add(btn);
        }

        private void SetActiveTab(Button clickedBtn)
        {
            _activeNavButton = clickedBtn;
            foreach (var btn in _navButtons)
            {
                if (btn == clickedBtn)
                {
                    btn.BackColor = CharcoalActive;
                    btn.ForeColor = PureWhite;
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(220, 220, 220);
                }
                btn.Invalidate(); // Trigger repaint
            }
        }

        private void Btn_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn == _activeNavButton)
            {
                using (SolidBrush brush = new SolidBrush(PrimaryVibrant))
                {
                    e.Graphics.FillRectangle(brush, new Rectangle(0, 0, 4, btn.Height));
                }
            }
        }

        public void OpenChildForm(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
