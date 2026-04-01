using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem.Controls
{
    public class DocSubmissionCard : UserControl
    {
        private Assessment _assessment;
        private Label lblPrompt;
        private Button btnUpload;
        private Label lblFileName;
        public string SelectedFilePath { get; private set; }

        public DocSubmissionCard()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(750, 200);
            this.BackColor = Color.White;
            this.Padding = new Padding(20);
            this.Margin = new Padding(0, 0, 0, 20);

            lblPrompt = new Label { Text = "Prompt...", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 60, AutoSize = false };
            
            Panel pnlAction = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            btnUpload = new Button { Text = "SELECT WORD DOC (.docx)", Width = 250, Height = 45, FlatStyle = FlatStyle.Flat, BackColor = Theme.BootstrapBlue, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnUpload.FlatAppearance.BorderSize = 0;
            btnUpload.Click += BtnUpload_Click;
            Theme.ApplyHoverEffect(btnUpload, Theme.BootstrapBlue, Theme.LightBootstrapBlue);

            lblFileName = new Label { Text = "No file selected", Left = 270, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Italic), ForeColor = Color.Gray };
            pnlAction.Controls.Add(btnUpload);
            pnlAction.Controls.Add(lblFileName);

            this.Controls.Add(pnlAction);
            this.Controls.Add(lblPrompt);

            // Subtle border
            this.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.FromArgb(230, 233, 235), ButtonBorderStyle.Solid);
            };
        }

        public void Populate(Assessment a)
        {
            _assessment = a;
            lblPrompt.Text = a.Prompt;
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Word Document|*.docx;*.doc" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    SelectedFilePath = ofd.FileName;
                    lblFileName.Text = Path.GetFileName(ofd.FileName);
                    lblFileName.ForeColor = Color.ForestGreen;
                }
            }
        }
    }
}
