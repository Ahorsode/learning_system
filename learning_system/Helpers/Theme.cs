using System.Drawing;
using System.Windows.Forms;

namespace LearningEcosystem.Helpers
{
    public static class Theme
    {
        // Primary Palette from User Input
        public static readonly Color Background = ColorTranslator.FromHtml("#E8D8C8"); // Beige
        public static readonly Color PrimaryAccent = ColorTranslator.FromHtml("#B29B52"); // Gold
        public static readonly Color SecondaryAccent = ColorTranslator.FromHtml("#AAADB2"); // Gray-Blue
        public static readonly Color TertiaryAccent = ColorTranslator.FromHtml("#D1D3CE"); // Light Gray-Green
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#000000"); // Black
        public static readonly Color TextSecondary = Color.FromArgb(180, 0, 0, 0); // Transparent Black
        public static readonly Color SidebarText = ColorTranslator.FromHtml("#E8D8C8"); // Light Beige for contrast over DarkSidebar
        
        // Brand Colors
        public static readonly Color UdemyPurple = ColorTranslator.FromHtml("#A435F0");
        public static readonly Color LightUdemyPurple = Color.FromArgb(180, 100, 250); // Lighter shade for hover
        public static readonly Color BootstrapBlue = ColorTranslator.FromHtml("#007BFF");
        public static readonly Color LightBootstrapBlue = Color.FromArgb(50, 160, 255);
        
        // UI Enhancement Colors
        public static readonly Color BorderGray = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color HoverBackground = ColorTranslator.FromHtml("#F7F9FA");
        
        // Premium SaaS Palette
        public static readonly Color DeepIndigo = ColorTranslator.FromHtml("#1E1B4B");
        public static readonly Color DarkSlate = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color ElectricTeal = ColorTranslator.FromHtml("#0D9488");
        public static readonly Color VibrantPurple = ColorTranslator.FromHtml("#8B5CF6");
        public static readonly Color OffWhite = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color LightSyllabusOffWhite = ColorTranslator.FromHtml("#F1F5F9");
        public static readonly Color TranslucentActive = Color.FromArgb(50, 255, 255, 255);
        
        // Derived UI Colors
        public static readonly Color DarkSidebar = ColorTranslator.FromHtml("#000000"); // Black
        public static readonly Color CardBackground = ColorTranslator.FromHtml("#FFFFFF"); // White Background for cards
        public static readonly Color DeepCard = ColorTranslator.FromHtml("#D1D3CE"); // Light Gray-Green
        
        public static readonly int CornerRadius = 12; // Standard for modern look

        public static void ApplyHoverEffect(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }
    }
}
