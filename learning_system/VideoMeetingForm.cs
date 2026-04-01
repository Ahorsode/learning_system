using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class VideoMeetingForm : Form
    {
        private WebView2 webView;
        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private string _meetingUrl;

        public VideoMeetingForm(string meetingUrl, string roomName)
        {
            _meetingUrl = meetingUrl;
            InitializeLayout(roomName);
            InitWebView();
        }

        private void InitializeLayout(string roomName)
        {
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.Text = $"{roomName} - Live Meeting";
            this.Icon = SystemIcons.Information; // VideoCamera is not in SystemIcons

            // Custom Header for a premium look
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(30, 30, 30), Padding = new Padding(20, 0, 10, 0) };
            
            lblTitle = new Label { Text = $"🎥 Live Meeting: {roomName}", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            
            btnClose = new Button { Text = "✕ Close Meeting", Dock = DockStyle.Right, Width = 150, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            btnClose.Click += (s, e) => this.Close();

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);

            webView = new WebView2 { Dock = DockStyle.Fill };

            this.Controls.Add(webView);
            this.Controls.Add(pnlHeader);
        }

        private async void InitWebView()
        {
            try
            {
                // Set environment first if needed (optional for basic usage)
                await webView.EnsureCoreWebView2Async();
                
                // Automatically allow Camera and Microphone permissions
                webView.CoreWebView2.PermissionRequested += (s, e) =>
                {
                    if (e.PermissionKind == Microsoft.Web.WebView2.Core.CoreWebView2PermissionKind.Microphone ||
                        e.PermissionKind == Microsoft.Web.WebView2.Core.CoreWebView2PermissionKind.Camera)
                    {
                        e.State = Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Allow;
                    }
                };

                webView.CoreWebView2.Navigate(_meetingUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to initialize video engine. Opening in default browser instead.\n\nError: " + ex.Message, "Video Engine Error");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(_meetingUrl) { UseShellExecute = true });
                this.Close();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                webView?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
