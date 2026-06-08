using System;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public static class ThemeHelper
    {
        public static Color DarkBg = Color.FromArgb(15, 15, 15);      
        public static Color CardBg = Color.FromArgb(28, 28, 28);     
        public static Color PanelBg = Color.FromArgb(22, 22, 22);     
        public static Color YellowPrimary = Color.FromArgb(255, 193, 7);   
        public static Color YellowDark = Color.FromArgb(200, 150, 0);    
        public static Color YellowDim = Color.FromArgb(80, 60, 0);       
        public static Color TextLight = Color.FromArgb(230, 230, 230);   
        public static Color TextDim = Color.FromArgb(140, 140, 140);   
        public static Color RedAccent = Color.FromArgb(200, 50, 50);     
        public static Color GreenAccent = Color.FromArgb(50, 180, 80);     
        public static Font TitleFont = new Font("Segoe UI", 28, FontStyle.Bold);
        public static Font SubFont = new Font("Segoe UI", 11, FontStyle.Italic);
        public static Font HeadingFont = new Font("Segoe UI", 13, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 10);
        public static Font SmallFont = new Font("Segoe UI", 9);
        public static Font BoldFont = new Font("Segoe UI", 10, FontStyle.Bold);

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = YellowPrimary;
            btn.ForeColor = Color.Black;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = YellowDark;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = YellowPrimary;
            btn.BackColor = CardBg;
            btn.ForeColor = YellowPrimary;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = RedAccent;
            btn.ForeColor = Color.White;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 40, 40);
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BackColor = Color.FromArgb(38, 38, 38);
            txt.ForeColor = TextLight;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = NormalFont;
        }

        public static Label MakeLabel(string text, Font font, Color color)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = font;
            lbl.ForeColor = color;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true;
            return lbl;
        }

        public static Panel MakeDivider(int x, int y, int width)
        {
            Panel divider = new Panel();
            divider.Location = new Point(x, y);
            divider.Size = new Size(width, 2);
            divider.BackColor = YellowDim;
            return divider;
        }
    }
}