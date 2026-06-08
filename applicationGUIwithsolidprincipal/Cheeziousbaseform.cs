using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class CheeziousBaseForm : Form
    {
        public CheeziousBaseForm()
        {
            this.BackColor = ThemeHelper.DarkBg;
            this.ForeColor = ThemeHelper.TextLight;
            this.Font = ThemeHelper.NormalFont;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawFoodBackground(e.Graphics);
        }
        private void DrawFoodBackground(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int W = this.ClientSize.Width;
            int H = this.ClientSize.Height;

            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(18, 255, 193, 7)))
            using (Pen outlinePen = new Pen(Color.FromArgb(35, 255, 193, 7), 1.5f))
            {
                

               
                g.FillPie(fillBrush, -40, -40, 160, 160, 10, 60);
                g.DrawPie(outlinePen, -40, -40, 160, 160, 10, 60);

                g.FillPie(fillBrush, W - 120, -40, 160, 160, 120, 60);
                g.DrawPie(outlinePen, W - 120, -40, 160, 160, 120, 60);

               
                g.FillPie(fillBrush, -40, H - 120, 160, 160, 290, 60);
                g.DrawPie(outlinePen, -40, H - 120, 160, 160, 290, 60);

                
                g.FillPie(fillBrush, W - 120, H - 120, 160, 160, 200, 60);
                g.DrawPie(outlinePen, W - 120, H - 120, 160, 160, 200, 60);

                
                DrawBurgerShape(g, fillBrush, outlinePen, 10, H / 3);
                DrawBurgerShape(g, fillBrush, outlinePen, W - 70, H / 2);

                int[] cx = { 60, W - 80, W / 3, W / 2, 80, W - 60 };
                int[] cy = { H - 60, 50, H - 40, 20, H / 2 + 80, H - 80 };
                for (int i = 0; i < cx.Length; i++)
                    g.FillEllipse(fillBrush, cx[i], cy[i], 28, 28);

                
                g.FillPie(fillBrush, W / 2 - 25, H - 70, 70, 70, 0, 50);
                g.FillPie(fillBrush, 20, H / 2, 60, 60, 180, 50);

               
                using (Pen dotPen = new Pen(Color.FromArgb(22, 255, 193, 7), 1))
                {
                    dotPen.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(dotPen, 8, 8, W - 16, H - 16);
                }

                DrawRoundRect(g, fillBrush, outlinePen, W - 100, H / 4, 70, 50, 12);
                DrawRoundRect(g, fillBrush, outlinePen, 15, H / 4 * 3, 60, 42, 10);
            }
        }

 
        private void DrawBurgerShape(Graphics g, SolidBrush fill, Pen pen, int x, int y)
        {
          
            g.FillPie(fill, x, y, 55, 38, 180, 180);
            g.DrawArc(pen, x, y, 55, 38, 180, 180);
            
            g.FillRectangle(fill, x, y + 18, 55, 7);
          
            g.DrawLine(pen, x, y + 27, x + 55, y + 27);
           
            g.FillPie(fill, x, y + 27, 55, 22, 0, 180);
            g.DrawArc(pen, x, y + 27, 55, 22, 0, 180);
        }

        private void DrawRoundRect(Graphics g, SolidBrush fill, Pen pen, int x, int y, int w, int h, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
                path.AddArc(x + w - radius * 2, y, radius * 2, radius * 2, 270, 90);
                path.AddArc(x + w - radius * 2, y + h - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(x, y + h - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseAllFigures();
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "CheeziousBaseForm";
            this.Load += new System.EventHandler(this.CheeziousBaseForm_Load);
            this.ResumeLayout(false);

        }
        private void CheeziousBaseForm_Load(object sender, EventArgs e)
        {

        }
    }
}