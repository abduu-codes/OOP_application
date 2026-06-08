using System;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class MainForm : CheeziousBaseForm
    {
        public MainForm()
        {
            this.Text = "Cheezious - Welcome";
            this.Size = new Size(720, 540);
            BuildControls();
        }

        private void BuildControls()
        {
            // ---- LOGO IMAGE (replaces the old emoji text title) ----------
            // The logo is centered at the top of the form.
            // Form width = 720. Logo width = 220. Center = (720 - 220) / 2 = 250.
            PictureBox pbLogo = new PictureBox();
            pbLogo.Location = new Point(250, 20);
            pbLogo.Size = new Size(220, 120);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;  // keeps logo proportions
            // Load the logo image file from the same folder as the .exe
            // If file not found, catch silently so app doesn't crash
            try { pbLogo.Image = Image.FromFile("cheezious.png"); }
            catch { /* logo file not found - form still works */ }
            this.Controls.Add(pbLogo);

            // ---- DIVIDER under the logo ----------------------------------
            // Pushed down to y=155 to give logo space (was y=135 before)
            this.Controls.Add(ThemeHelper.MakeDivider(60, 158, 580));

            // ---- CHOOSE ROLE label ---------------------------------------
            Label lblChoose = ThemeHelper.MakeLabel("Choose Your Role", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblChoose.Location = new Point(280, 175);
            this.Controls.Add(lblChoose);

            // ---- THREE ROLE BUTTONS (same as before, slightly lower) -----
            Button btnCustomer = MakeRoleButton("🛒\n\nCUSTOMER", 75, 220);
            Button btnManager = MakeRoleButton("📊\n\nMANAGER", 280, 220);
            Button btnAdmin = MakeRoleButton("⚙️\n\nADMIN", 485, 220);

            btnCustomer.Click += (s, e) => {
                CustomerPortalForm f = new CustomerPortalForm();
                f.FormClosed += (fs, fe) => this.Show();
                this.Hide(); f.Show();
            };
            btnManager.Click += (s, e) => {
                ManagerLoginForm f = new ManagerLoginForm();
                f.FormClosed += (fs, fe) => this.Show();
                this.Hide(); f.Show();
            };
            btnAdmin.Click += (s, e) => {
                AdminLoginForm f = new AdminLoginForm();
                f.FormClosed += (fs, fe) => this.Show();
                this.Hide(); f.Show();
            };

            this.Controls.Add(btnCustomer);
            this.Controls.Add(btnManager);
            this.Controls.Add(btnAdmin);

            // ---- EXIT BUTTON --------------------------------------------
            Button btnExit = new Button();
            btnExit.Text = "EXIT";
            btnExit.Size = new Size(120, 38);
            btnExit.Location = new Point(295, 430);
            ThemeHelper.StyleSecondaryButton(btnExit);
            btnExit.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnExit);

            // ---- FOOTER -------------------------------------------------
            Label lblFooter = ThemeHelper.MakeLabel("© 2025 Cheezious Management System", ThemeHelper.SmallFont, ThemeHelper.TextDim);
            lblFooter.Location = new Point(225, 478);
            this.Controls.Add(lblFooter);
        }

        private Button MakeRoleButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(140, 140);
            btn.Location = new Point(x, y);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = ThemeHelper.YellowPrimary;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 20);
            btn.BackColor = ThemeHelper.CardBg;
            btn.ForeColor = ThemeHelper.YellowPrimary;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}