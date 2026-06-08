using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
  
    public class ManagerLoginForm : CheeziousBaseForm
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;
        private ManagerBL _bl = new ManagerBL();

        public ManagerLoginForm()
        {
            this.Text = "Cheezious - Manager Login";
            this.Size = new Size(500, 420);
            BuildControls();
        }

        private void BuildControls()
        {
            Label lblTitle = ThemeHelper.MakeLabel("🍕  CHEEZIOUS", new Font("Segoe UI", 20, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(145, 30);
            this.Controls.Add(lblTitle);

            Label lblSub = ThemeHelper.MakeLabel("📊  Manager Login", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblSub.Location = new Point(160, 80);
            this.Controls.Add(lblSub);

            this.Controls.Add(ThemeHelper.MakeDivider(50, 112, 390));

            Label lblUser = ThemeHelper.MakeLabel("Manager Username", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblUser.Location = new Point(60, 135);
            this.Controls.Add(lblUser);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(370, 32);
            txtUsername.Location = new Point(60, 158);
            ThemeHelper.StyleTextBox(txtUsername);
            this.Controls.Add(txtUsername);

            Label lblPass = ThemeHelper.MakeLabel("Password", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblPass.Location = new Point(60, 205);
            this.Controls.Add(lblPass);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(370, 32);
            txtPassword.Location = new Point(60, 228);
            txtPassword.PasswordChar = '●';
            ThemeHelper.StyleTextBox(txtPassword);
            this.Controls.Add(txtPassword);

            lblMessage = new Label();
            lblMessage.Size = new Size(370, 30);
            lblMessage.Location = new Point(60, 272);
            lblMessage.Font = ThemeHelper.SmallFont;
            lblMessage.BackColor = Color.Transparent;
            this.Controls.Add(lblMessage);

            Button btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Size = new Size(370, 42);
            btnLogin.Location = new Point(60, 305);
            ThemeHelper.StylePrimaryButton(btnLogin);
            btnLogin.Click += (s, e) => {
                if (_bl.Login(txtUsername.Text.Trim(), txtPassword.Text))
                {
                    ManagerDashboardForm dash = new ManagerDashboardForm();
                    dash.FormClosed += (fs, fe) => this.Show();
                    this.Hide(); dash.Show();
                }
                else
                {
                    lblMessage.ForeColor = ThemeHelper.RedAccent;
                    lblMessage.Text = "✗  Invalid manager credentials!";
                }
            };
            this.Controls.Add(btnLogin);

            Button btnBack = new Button();
            btnBack.Text = "← Back";
            btnBack.Size = new Size(100, 32);
            btnBack.Location = new Point(190, 360);
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
      
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "ManagerLoginForm";
            this.Load += new System.EventHandler(this.ManagerLoginForm_Load);
            this.ResumeLayout(false);

        }

        private void ManagerLoginForm_Load(object sender, EventArgs e)
        {

        }
    }

   
    public class ManagerDashboardForm : CheeziousBaseForm
    {
        private ManagerBL _bl = new ManagerBL();
        private Panel contentPanel;

        public ManagerDashboardForm()
        {
            this.Text = "Cheezious - Manager Dashboard";
            this.Size = new Size(850, 580);
            BuildControls();
        }

        private void BuildControls()
        {
            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(850, 65);
            header.BackColor = ThemeHelper.CardBg;

            PictureBox pbLogo = new PictureBox();
            pbLogo.Location = new Point(10, 5);
            pbLogo.Size = new Size(95, 55);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            try { pbLogo.Image = Image.FromFile("cheezious.png"); }
            catch { /* skip silently if file not found */ }
            header.Controls.Add(pbLogo);
            Label lblTitle = ThemeHelper.MakeLabel(
                "MANAGER DASHBOARD",
                new Font("Segoe UI", 14, FontStyle.Bold),
                ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(115, 20);
            header.Controls.Add(lblTitle);

            this.Controls.Add(header);
            Panel navPanel = new Panel();
            navPanel.Location = new Point(0, 65);
            navPanel.Size = new Size(190, 490);
            navPanel.BackColor = ThemeHelper.PanelBg;

            Label lblNav = ThemeHelper.MakeLabel("TOOLS", ThemeHelper.SmallFont, ThemeHelper.TextDim);
            lblNav.Location = new Point(60, 20);
            navPanel.Controls.Add(lblNav);

            Button btnSearch = MakeNavButton("🔍  Search Orders", 10, 50);
            Button btnSales = MakeNavButton("📈  Most Sold Item", 10, 100);
            Button btnLogout = MakeNavButton("🚪  Logout", 10, 440);

            btnSearch.Click += (s, e) => ShowSearchOrders();
            btnSales.Click += (s, e) => ShowMostSold();
            btnLogout.Click += (s, e) => this.Close();

            navPanel.Controls.Add(btnSearch);
            navPanel.Controls.Add(btnSales);
            navPanel.Controls.Add(btnLogout);
            this.Controls.Add(navPanel);
            contentPanel = new Panel();
            contentPanel.Location = new Point(190, 65);
            contentPanel.Size = new Size(645, 490);
            contentPanel.BackColor = ThemeHelper.DarkBg;

            Label lblWelcome = ThemeHelper.MakeLabel(
                "Select an option from the left panel.",
                ThemeHelper.NormalFont,
                ThemeHelper.TextDim);
            lblWelcome.Location = new Point(200, 220);
            contentPanel.Controls.Add(lblWelcome);

            this.Controls.Add(contentPanel);
        }

        private Button MakeNavButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(170, 40);
            btn.Location = new Point(x, y);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = ThemeHelper.TextDim;
            btn.Font = ThemeHelper.NormalFont;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 35);
            return btn;
        }

        private void ShowSearchOrders()
        {
            contentPanel.Controls.Clear();

            Label lbl = ThemeHelper.MakeLabel("Search Orders by Customer Username", ThemeHelper.HeadingFont, ThemeHelper.YellowPrimary);
            lbl.Location = new Point(20, 20);
            contentPanel.Controls.Add(lbl);
            contentPanel.Controls.Add(ThemeHelper.MakeDivider(10, 55, 620));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(380, 32);
            txtSearch.Location = new Point(20, 75);
            ThemeHelper.StyleTextBox(txtSearch);
            contentPanel.Controls.Add(txtSearch);

            Button btnGo = new Button();
            btnGo.Text = "SEARCH";
            btnGo.Size = new Size(120, 32);
            btnGo.Location = new Point(415, 75);
            ThemeHelper.StylePrimaryButton(btnGo);
            contentPanel.Controls.Add(btnGo);

            RichTextBox rtb = new RichTextBox();
            rtb.Size = new Size(610, 340);
            rtb.Location = new Point(15, 120);
            rtb.BackColor = ThemeHelper.CardBg;
            rtb.ForeColor = ThemeHelper.TextLight;
            rtb.Font = ThemeHelper.NormalFont;
            rtb.ReadOnly = true;
            rtb.BorderStyle = BorderStyle.FixedSingle;
            contentPanel.Controls.Add(rtb);

            btnGo.Click += (s, e) => {
                List<string> orders = _bl.SearchOrderByUser(txtSearch.Text.Trim());
                rtb.Clear();
                rtb.Text = orders.Count == 0
                    ? "No orders found for: " + txtSearch.Text
                    : string.Join("\n", orders);
            };
        }

        private void ShowMostSold()
        {
            contentPanel.Controls.Clear();

            Label lbl = ThemeHelper.MakeLabel("Sales Analytics — Most Sold Item", ThemeHelper.HeadingFont, ThemeHelper.YellowPrimary);
            lbl.Location = new Point(20, 20);
            contentPanel.Controls.Add(lbl);
            contentPanel.Controls.Add(ThemeHelper.MakeDivider(10, 55, 620));

            int soldCount;
            string winner = _bl.GetMostSoldItem(out soldCount);

            Panel resultCard = new Panel();
            resultCard.Size = new Size(400, 200);
            resultCard.Location = new Point(120, 120);
            resultCard.BackColor = ThemeHelper.CardBg;

            if (winner != "")
            {
                Label lblIcon = ThemeHelper.MakeLabel("🏆", new Font("Segoe UI", 40), ThemeHelper.YellowPrimary);
                lblIcon.Location = new Point(170, 15);
                resultCard.Controls.Add(lblIcon);

                Label lblWinner = ThemeHelper.MakeLabel(winner, new Font("Segoe UI", 16, FontStyle.Bold), ThemeHelper.TextLight);
                lblWinner.Location = new Point(20, 90);
                lblWinner.Size = new Size(360, 30);
                lblWinner.TextAlign = ContentAlignment.MiddleCenter;
                resultCard.Controls.Add(lblWinner);

                Label lblCount = ThemeHelper.MakeLabel("Sold " + soldCount + " times", new Font("Segoe UI", 12), ThemeHelper.YellowPrimary);
                lblCount.Location = new Point(120, 130);
                resultCard.Controls.Add(lblCount);
            }
            else
            {
                Label lblNone = ThemeHelper.MakeLabel("No sales recorded yet.", ThemeHelper.NormalFont, ThemeHelper.TextDim);
                lblNone.Location = new Point(120, 90);
                resultCard.Controls.Add(lblNone);
            }
            contentPanel.Controls.Add(resultCard);
        }
    }
}