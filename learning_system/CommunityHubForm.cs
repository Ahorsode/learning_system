using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.Text.RegularExpressions;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;
using LearningEcosystem.Data;
using LearningEcosystem.Models;
using LearningEcosystem.Helpers;

namespace LearningEcosystem
{
    public class CommunityHubForm : Form
    {
        // ── Fields ──────────────────────────────────────────────────────────
        private readonly Person _user;
        private int _selectedRoomID = -1;
        private string _selectedRoomName = "";
        private FlowLayoutPanel flpMessages;
        private FlowLayoutPanel flpInstructors;
        private TextBox txtInput;
        private Label lblRoomName;
        private Button btnStartJitsi;
        private System.Windows.Forms.Timer _refreshTimer;

        private static readonly Color BubbleOwn     = ColorTranslator.FromHtml("#6C63FF");
        private static readonly Color BubbleOther   = Color.White;
        private static readonly Color BubbleOwnText = Color.White;
        private static readonly Color BubbleOtherText = ColorTranslator.FromHtml("#1E293B");

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_refreshTimer != null)
                {
                    _refreshTimer.Stop();
                    _refreshTimer.Dispose();
                    _refreshTimer = null;
                }
            }
            base.Dispose(disposing);
        }

        // ── Constructor ──────────────────────────────────────────────────────
        public CommunityHubForm(Person user)
        {
            _user = user;
            InitializeLayout();
            SetupRefreshTimer();

            // Instructors auto-enter their own room on open
            if (_user.Role == "Instructor")
                SelectRoom(_user.UserID, _user.FullName);
        }

        // ── Layout ───────────────────────────────────────────────────────────
        private void InitializeLayout()
        {
            this.Size = new Size(1100, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.OffWhite;
            this.Font = new Font("Segoe UI", 10);

            if (_user.Role == "Instructor")
            {
                // Full-screen chatroom for instructors
                Panel main = new Panel { Dock = DockStyle.Fill };
                BuildChatPanel(main);
                this.Controls.Add(main);
            }
            else
            {
                SplitContainer split = new SplitContainer
                {
                    Name = "splitMain",
                    Dock = DockStyle.Fill,
                    IsSplitterFixed = true,
                    FixedPanel = System.Windows.Forms.FixedPanel.Panel2,
                    BackColor = Theme.BorderGray
                };
                
                // Ensure width is established before setting min sizes to avoid crash
                split.Width = this.ClientSize.Width > 0 ? this.ClientSize.Width : 1100;
                split.Panel2MinSize = 280;

                BuildChatPanel(split.Panel1);
                BuildInstructorPanel(split.Panel2);
                this.Controls.Add(split);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Re-adjust splitter if docked Fill into a different sized container
            var split = this.Controls.Find("splitMain", true).FirstOrDefault() as SplitContainer;
            if (split != null && split.Width > 400)
            {
                split.SplitterDistance = split.Width - 300;
            }
        }

        private void BuildInstructorPanel(Panel container)
        {
            container.BackColor = Theme.OffWhite;

            Panel pnlHead = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Theme.DeepIndigo, Padding = new Padding(20, 0, 20, 0) };
            Label lblHead = new Label { Text = "Instructor Classrooms", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            pnlHead.Controls.Add(lblHead);

            flpInstructors = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.OffWhite, Padding = new Padding(10) };

            container.Controls.Add(flpInstructors);
            container.Controls.Add(pnlHead);

            // Populate list
            using (var db = new AppDbContext())
            {
                var instructors = db.Users.Where(u => u.Role == "Instructor").ToList();
                foreach (var p in instructors)
                    flpInstructors.Controls.Add(BuildInstructorCard(p.UserID, p.FullName));
            }
        }

        private Panel BuildInstructorCard(int id, string name)
        {
            Panel card = new Panel { Width = 265, Height = 72, BackColor = Color.White, Margin = new Padding(0, 0, 0, 8), Cursor = Cursors.Hand };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Theme.BorderGray, ButtonBorderStyle.Solid);

            // Avatar circle with initials
            Panel av = new Panel { Size = new Size(42, 42), Location = new Point(14, 15) };
            string ini = string.Join("", name.Split(' ').Take(2).Select(w => w.Length > 0 ? w[0].ToString().ToUpper() : ""));
            av.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Theme.VibrantPurple), 0, 0, 42, 42);
                using var f = new Font("Segoe UI", 13, FontStyle.Bold);
                SizeF ts = e.Graphics.MeasureString(ini, f);
                e.Graphics.DrawString(ini, f, Brushes.White, (42 - ts.Width) / 2, (42 - ts.Height) / 2);
            };

            Label lblN = new Label { Text = name, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Theme.DarkSlate, Location = new Point(66, 14), Width = 188, AutoEllipsis = true };
            Label lblS = new Label { Text = "Office Hours Classroom", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Location = new Point(66, 36), AutoSize = true };
            card.Controls.AddRange(new Control[] { av, lblN, lblS });

            EventHandler click = (s, e) => SelectRoom(id, name);
            card.Click += click; foreach (Control c in card.Controls) c.Click += click;

            EventHandler enter = (s, e) => card.BackColor = Color.FromArgb(245, 243, 255);
            EventHandler leave = (s, e) => card.BackColor = Color.White;
            card.MouseEnter += enter; card.MouseLeave += leave;
            foreach (Control c in card.Controls) { c.MouseEnter += enter; c.MouseLeave += leave; }

            return card;
        }

        private void BuildChatPanel(Panel container)
        {
            container.BackColor = Color.White;

            // ── Header ──
            Panel pnlHdr = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(25, 0, 20, 0) };
            pnlHdr.Paint += (s, e) => { using var p = new Pen(Theme.BorderGray); e.Graphics.DrawLine(p, 0, pnlHdr.Height - 1, pnlHdr.Width, pnlHdr.Height - 1); };

            lblRoomName = new Label { Text = "← Choose a classroom", Font = new Font("Segoe UI", 15, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.DarkSlate };
            btnStartJitsi = new Button { Text = "  Start Live Class", Dock = DockStyle.Right, Width = 195, FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml("#059669"), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, Visible = false };
            btnStartJitsi.FlatAppearance.BorderSize = 0;
            btnStartJitsi.Click += BtnStartJitsi_Click;
            pnlHdr.Controls.Add(btnStartJitsi);
            pnlHdr.Controls.Add(lblRoomName);

            // ── Messages area (with extra side padding for focus) ──
            flpMessages = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.FromArgb(249, 250, 252), Padding = new Padding(30, 20, 30, 20) };

            // ── Input bar ──
            Panel pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.White };
            pnlInput.Paint += (s, e) => { using var p = new Pen(Theme.BorderGray); e.Graphics.DrawLine(p, 0, 0, pnlInput.Width, 0); };
            Panel pnlInner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 20, 12) };
            txtInput = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(245, 247, 250) };
            txtInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter && !e.Shift) { e.SuppressKeyPress = true; SendMessage(); } };
            Button btnSend = new Button { Text = "Send →", Dock = DockStyle.Right, Width = 105, FlatStyle = FlatStyle.Flat, BackColor = Theme.VibrantPurple, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => SendMessage();
            pnlInner.Controls.Add(btnSend);
            pnlInner.Controls.Add(txtInput);
            pnlInput.Controls.Add(pnlInner);

            container.Controls.Add(pnlInput);
            container.Controls.Add(flpMessages);
            container.Controls.Add(pnlHdr);
        }

        // ── Room Selection ────────────────────────────────────────────────────
        private void SelectRoom(int instructorID, string instructorName)
        {
            _selectedRoomID = instructorID;
            _selectedRoomName = instructorName;

            if (lblRoomName != null)
                lblRoomName.Text = $"  {instructorName}'s Classroom";

            // Show Jitsi start button only when instructor views their OWN room
            if (btnStartJitsi != null)
                btnStartJitsi.Visible = (_user.Role == "Instructor" && _user.UserID == instructorID);

            LoadChatHistory();
        }

        // ── Chat Logic ────────────────────────────────────────────────────────
        private void LoadChatHistory()
        {
            if (this.IsDisposed || this.Disposing || flpMessages == null || flpMessages.IsDisposed || !flpMessages.IsHandleCreated || _selectedRoomID < 0) return;
            flpMessages.Controls.Clear();

            using (var db = new AppDbContext())
            {
                var msgs = db.ChatMessages
                    .Where(m => m.InstructorRoomID == _selectedRoomID)
                    .OrderBy(m => m.Timestamp)
                    .ToList();

                if (!msgs.Any())
                {
                    Label lbl = new Label { Text = "No messages yet. Be the first to say hello!", AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 10, FontStyle.Italic), Margin = new Padding(5, 30, 0, 0) };
                    flpMessages.Controls.Add(lbl);
                    return;
                }

                foreach (var m in msgs)
                    RenderMessage(m);
            }
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text) || _selectedRoomID < 0) return;
            string text = txtInput.Text.Trim();
            txtInput.Clear();

            using (var db = new AppDbContext())
            {
                db.ChatMessages.Add(new ChatMessage
                {
                    InstructorRoomID = _selectedRoomID,
                    SenderName = _user.FullName,
                    MessageText = text,
                    Timestamp = DateTime.Now,
                    IsJitsiLink = false
                });
                db.SaveChanges();
            }
            LoadChatHistory();
        }

        private void RenderMessage(ChatMessage msg)
        {
            bool isOwn = msg.SenderName == _user.FullName;
            int availWidth = Math.Max(500, flpMessages.ClientSize.Width - 50);

            if (msg.IsJitsiLink || msg.MessageText.StartsWith("[JITSI_MEETING]:"))
            {
                // Robust extraction of the meeting code
                string code = msg.MessageText;
                if (code.StartsWith("[JITSI_MEETING]:"))
                    code = code.Substring("[JITSI_MEETING]:".Length).Trim();
                
                Panel joinWrap = new Panel { Width = availWidth, Height = 90, BackColor = Color.Transparent, Margin = new Padding(0, 10, 0, 10) };
                
                // Vibrant 'Join' button
                Button btnJoin = new Button { 
                    Text = "🎥  JOIN LIVE CLASS NOW", 
                    Width = 320, 
                    Height = 60, 
                    FlatStyle = FlatStyle.Flat, 
                    BackColor = ColorTranslator.FromHtml("#10B981"), // Vibrant Emerald
                    ForeColor = Color.White, 
                    Font = new Font("Segoe UI", 13, FontStyle.Bold), 
                    Cursor = Cursors.Hand 
                };
                btnJoin.FlatAppearance.BorderSize = 0;
                btnJoin.Click += (s, e) => JoinJitsiClass(code);
                btnJoin.Left = (availWidth - 320) / 2;
                btnJoin.Top = 15;
                
                // Add subtle shadow or border to the button
                btnJoin.Paint += (s, e) => {
                    using var p = new Pen(Color.White, 2);
                    e.Graphics.DrawRectangle(p, 1, 1, btnJoin.Width - 3, btnJoin.Height - 3);
                };

                joinWrap.Controls.Add(btnJoin);
                flpMessages.Controls.Add(joinWrap);
                flpMessages.ScrollControlIntoView(joinWrap);
                return;
            }

            if (flpMessages == null || flpMessages.IsDisposed || !flpMessages.IsHandleCreated) return;
            
            // Compute bubble text size before placing
            int maxBubbleW = (int)(availWidth * 0.62);
            string fullText = msg.MessageText;
            Font bubbleFont = new Font("Segoe UI", 10);
            SizeF measured;
            using (Graphics g = flpMessages.CreateGraphics())
                measured = g.MeasureString(fullText, bubbleFont, maxBubbleW - 24);

            int bubW = Math.Min(maxBubbleW, (int)measured.Width + 28);
            int bubH = (int)measured.Height + 22;

            Panel wrapper = new Panel { Width = availWidth, Height = bubH + 26, BackColor = Color.Transparent, Margin = new Padding(0, 3, 0, 3) };

            Label lblSender = new Label { Text = isOwn ? "You" : msg.SenderName + $"  •  {msg.Timestamp:HH:mm}", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = isOwn ? Theme.VibrantPurple : Color.Gray, AutoSize = true };
            lblSender.Top = 0;
            lblSender.Left = isOwn ? availWidth - bubW - 5 : 0;

            Panel bubble = new Panel { Width = bubW, Height = bubH, BackColor = isOwn ? BubbleOwn : BubbleOther, Top = lblSender.Height + 2 };
            if (!isOwn) { bubble.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, bubble.ClientRectangle, Theme.BorderGray, ButtonBorderStyle.Solid); }
            bubble.Left = isOwn ? availWidth - bubW - 5 : 0;

            Label lblText = new Label { Text = fullText, Font = bubbleFont, ForeColor = isOwn ? BubbleOwnText : BubbleOtherText, Location = new Point(10, 8), MaximumSize = new Size(bubW - 20, 0), AutoSize = true };
            bubble.Controls.Add(lblText);

            wrapper.Controls.Add(lblSender);
            wrapper.Controls.Add(bubble);
            flpMessages.Controls.Add(wrapper);
            flpMessages.ScrollControlIntoView(wrapper);
        }

        // ── Jitsi Integration ─────────────────────────────────────────────────
        private void BtnStartJitsi_Click(object sender, EventArgs e)
        {
            if (_selectedRoomID != _user.UserID) { MessageBox.Show("You can only start a class in your own room."); return; }

            // Modern Jitsi Meeting Code Prompt
            string defaultCode = "Class-" + DateTime.Now.ToString("yyyyMMdd");
            string meetingCode = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a custom Meeting Code for your live class (e.g., GanuClass2026):",
                "Start Live Jitsi Class", 
                defaultCode);

            if (string.IsNullOrWhiteSpace(meetingCode)) return;

            // Broadcast the special system message
            string broadcastMsg = $"[JITSI_MEETING]:{meetingCode}";

            using (var db = new AppDbContext())
            {
                db.ChatMessages.Add(new ChatMessage 
                { 
                    InstructorRoomID = _selectedRoomID, 
                    SenderName = _user.FullName, 
                    MessageText = broadcastMsg, 
                    Timestamp = DateTime.Now, 
                    IsJitsiLink = true 
                });
                db.SaveChanges();
            }

            JoinJitsiClass(meetingCode);
            LoadChatHistory();
        }

        private void JoinJitsiClass(string codeOrUrl)
        {
            if (string.IsNullOrWhiteSpace(codeOrUrl)) return;

            // Final fallback to clean prefix if it somehow leaked through
            string finalCode = codeOrUrl.Replace("[JITSI_MEETING]:", "").Trim();
            
            string url = finalCode.StartsWith("http") ? finalCode : $"https://meet.jit.si/{finalCode}";
            var vid = new VideoMeetingForm(url, _selectedRoomName);
            vid.Show();
        }

        // ── Timer ─────────────────────────────────────────────────────────────

        private void SetupRefreshTimer()
        {
            _refreshTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            _refreshTimer.Tick += (s, e) => {
                if (!this.IsDisposed && !this.Disposing && flpMessages != null && !flpMessages.IsDisposed && flpMessages.IsHandleCreated)
                    LoadChatHistory();
                else
                    _refreshTimer?.Stop();
            };
            _refreshTimer.Start();
        }
    }
}
