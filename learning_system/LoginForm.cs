using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LearningEcosystem
{
    public class LoginForm : Form
    {
        private Panel pnlLeft;
        private Panel pnlRight;
        private Panel pnlLogin;
        private Panel pnlSignUp;

        // Login Controls
        private TextBox txtLoginEmail;
        private TextBox txtLoginPassword;
        private Button btnLogin;
        private Label lblSwitchToSignUp;

        // Sign-Up Controls
        private TextBox txtRegName;
        private TextBox txtRegEmail;
        private TextBox txtRegPassword;
        private ComboBox cmbRole;
        private Button btnRegister;
        private Label lblSwitchToLogin;

        // Colors
        private Color AccentBlue = ColorTranslator.FromHtml("#0056b3");
        private Color AccentHover = ColorTranslator.FromHtml("#004494");
        private Color UdemyPurple = ColorTranslator.FromHtml("#A435F0");
        private Color LightGray = Color.FromArgb(240, 240, 240);

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Learning Ecosystem - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 12F);

            // Brand Panel (Left)
            pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 450
            };
            pnlLeft.Paint += PnlLeft_Paint;

            Label lblBrandTitle = new Label
            {
                Text = "Welcome to the Future of Learning",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(350, 100),
                Location = new Point(50, 200),
                TextAlign = ContentAlignment.TopLeft
            };

            Label lblBrandSubtitle = new Label
            {
                Text = "Group 6 E-Learning Ecosystem",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 220, 220),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(50, 310)
            };

            pnlLeft.Controls.Add(lblBrandTitle);
            pnlLeft.Controls.Add(lblBrandSubtitle);

            // Form Panel (Right)
            pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 450,
                BackColor = Color.White
            };
            
            // End Brand Panel

            // --- BUILD PANELS ---
            BuildLoginPanel();
            BuildSignUpPanel();

            pnlRight.Controls.Add(pnlLogin);
            pnlRight.Controls.Add(pnlSignUp);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);

            // Show Login First
            pnlSignUp.Visible = false;
            pnlLogin.Visible = true;
            pnlLogin.BringToFront();
        }

        private void PnlLeft_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(pnlLeft.ClientRectangle, UdemyPurple, AccentBlue, LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, pnlLeft.ClientRectangle);
            }
        }

        private void BuildLoginPanel()
        {
            pnlLogin = new Panel
            {
                Location = new Point(50, 100),
                Size = new Size(350, 450),
                BackColor = Color.White
            };

            Label lblTitle = new Label { Text = "Sign In", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.Black, AutoSize = true, Location = new Point(0, 0) };
            
            Label lblE = new Label { Text = "Email", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 60) };
            Panel pnlE = CreateMaterialInput(out txtLoginEmail, false, 85);

            Label lblP = new Label { Text = "Password", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 150) };
            Panel pnlP = CreateMaterialInput(out txtLoginPassword, true, 175);

            btnLogin = CreateMaterialButton("LOGIN", 260);
            btnLogin.Click += BtnLogin_Click;

            lblSwitchToSignUp = new Label
            {
                Text = "Don't have an account? Sign Up",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = AccentBlue,
                AutoSize = true,
                Cursor = Cursors.Hand,
                Location = new Point(0, 330)
            };
            lblSwitchToSignUp.Click += (s, e) => { pnlLogin.Visible = false; pnlSignUp.Visible = true; pnlSignUp.BringToFront(); };

            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Controls.Add(lblE);
            pnlLogin.Controls.Add(pnlE);
            pnlLogin.Controls.Add(lblP);
            pnlLogin.Controls.Add(pnlP);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblSwitchToSignUp);
        }

        private void BuildSignUpPanel()
        {
            pnlSignUp = new Panel
            {
                Location = new Point(50, 50),
                Size = new Size(350, 500),
                BackColor = Color.White
            };

            Label lblTitle = new Label { Text = "Create Account", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.Black, AutoSize = true, Location = new Point(0, 0) };

            Label lblN = new Label { Text = "Full Name", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 50) };
            Panel pnlN = CreateMaterialInput(out txtRegName, false, 75);

            Label lblE = new Label { Text = "Email Address", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 140) };
            Panel pnlE = CreateMaterialInput(out txtRegEmail, false, 165);

            Label lblP = new Label { Text = "Password", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 230) };
            Panel pnlP = CreateMaterialInput(out txtRegPassword, true, 255);

            Label lblR = new Label { Text = "Account Type", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(0, 320) };
            cmbRole = new ComboBox
            {
                Font = new Font("Segoe UI", 12F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = LightGray,
                Location = new Point(0, 345),
                Size = new Size(350, 36)
            };
            cmbRole.Items.AddRange(new object[] { "Student", "Instructor" });
            cmbRole.SelectedIndex = 0;

            btnRegister = CreateMaterialButton("SIGN UP", 400);
            btnRegister.Click += BtnRegister_Click;

            lblSwitchToLogin = new Label
            {
                Text = "Already have an account? Login",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = AccentBlue,
                AutoSize = true,
                Cursor = Cursors.Hand,
                Location = new Point(0, 465)
            };
            lblSwitchToLogin.Click += (s, e) => { pnlSignUp.Visible = false; pnlLogin.Visible = true; pnlLogin.BringToFront(); };

            pnlSignUp.Controls.Add(lblTitle);
            pnlSignUp.Controls.Add(lblN);
            pnlSignUp.Controls.Add(pnlN);
            pnlSignUp.Controls.Add(lblE);
            pnlSignUp.Controls.Add(pnlE);
            pnlSignUp.Controls.Add(lblP);
            pnlSignUp.Controls.Add(pnlP);
            pnlSignUp.Controls.Add(lblR);
            pnlSignUp.Controls.Add(cmbRole);
            pnlSignUp.Controls.Add(btnRegister);
            pnlSignUp.Controls.Add(lblSwitchToLogin);
        }

        private Panel CreateMaterialInput(out TextBox txt, bool isPassword, int yPos)
        {
            Panel pnl = new Panel
            {
                BackColor = LightGray,
                Size = new Size(350, 45),
                Location = new Point(0, yPos),
                Cursor = Cursors.IBeam
            };

            TextBox localTxt = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = LightGray,
                Font = new Font("Segoe UI", 12F),
                Width = 330,
                Location = new Point(10, 12)
            };
            
            txt = localTxt;

            if (isPassword)
            {
                localTxt.PasswordChar = '•';
            }

            pnl.Click += (s, e) => { localTxt.Focus(); };
            pnl.Controls.Add(localTxt);
            return pnl;
        }

        private Button CreateMaterialButton(string text, int yPos)
        {
            Button btn = new Button
            {
                Text = text,
                BackColor = AccentBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(350, 50),
                Location = new Point(0, yPos),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = AccentHover;
            btn.MouseLeave += (s, e) => btn.BackColor = AccentBlue;
            return btn;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            // Ensure background initialization is complete before proceeding
            var originalText = btnLogin.Text;
            try
            {
                if (!Program.DatabaseInitialization.IsCompleted)
                {
                    btnLogin.Enabled = false;
                    btnLogin.Text = "Initializing Database...";
                    this.Cursor = Cursors.WaitCursor;
                    await Program.DatabaseInitialization;
                }

                this.Cursor = Cursors.WaitCursor;
                btnLogin.Enabled = false;
                btnLogin.Text = "Authenticating...";

                btnLogin.Text = "Checking Account...";
                using (var db = new AppDbContext())
                {
                    var email = txtLoginEmail.Text.Trim();
                    var user = await db.Users.FirstOrDefaultAsync(u => u.EmailAddress == email);
                    
                    if (user != null)
                    {
                        btnLogin.Text = "Verifying Password...";
                        // Offload BCrypt to a background thread to keep UI alive
                        bool isValid = await Task.Run(() => BCrypt.Net.BCrypt.Verify(txtLoginPassword.Text, user.PasswordHash));
                        
                        if (isValid)
                        {
                            btnLogin.Text = "Loading Dashboard...";
                            this.Hide();
                            Person person = user.Role switch
                            {
                                "Student" => new Student { UserID = user.UserID, FullName = user.FullName, EmailAddress = user.EmailAddress, Role = user.Role },
                                "Instructor" => new Instructor { UserID = user.UserID, FullName = user.FullName, EmailAddress = user.EmailAddress, Role = user.Role },
                                _ => new Admin { UserID = user.UserID, FullName = user.FullName, EmailAddress = user.EmailAddress, Role = user.Role }
                            };

                            using (var dashboard = new AppMainDashboardForm(person))
                            {
                                dashboard.ShowDialog();
                            }

                            txtLoginPassword.Clear();
                            this.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid credentials.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}\n\nPlease ensure your local database server is running.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnLogin.Text = originalText;
                btnLogin.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                if (db.Users.Any(u => u.EmailAddress == txtRegEmail.Text)) 
                { 
                    MessageBox.Show("Email already registered."); 
                    return; 
                }

                if (string.IsNullOrWhiteSpace(txtRegName.Text) || string.IsNullOrWhiteSpace(txtRegPassword.Text))
                {
                    MessageBox.Show("Please fill out all fields.");
                    return;
                }

                var newUser = new Person 
                { 
                    FullName = txtRegName.Text, 
                    EmailAddress = txtRegEmail.Text, 
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtRegPassword.Text), 
                    Role = cmbRole.Text 
                };
                
                db.Users.Add(newUser);
                db.SaveChanges();
            }
            MessageBox.Show("Account created! Please sign in.", "Welcome");
            
            // Switch to Login Panel
            txtRegPassword.Clear();
            pnlSignUp.Visible = false;
            pnlLogin.Visible = true;
            pnlLogin.BringToFront();
            txtLoginEmail.Text = txtRegEmail.Text;
        }
    }
}
