using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class AdminLoginForm : CheeziousBaseForm
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;
        private AdminBL _bl = new AdminBL();

        public AdminLoginForm()
        {
            this.Text = "Cheezious - Admin Login";
            this.Size = new Size(500, 420);
            BuildControls();
        }

        private void BuildControls()
        {
            Label lblTitle = ThemeHelper.MakeLabel("🍕  CHEEZIOUS", new Font("Segoe UI", 20, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(145, 30);
            this.Controls.Add(lblTitle);

            Label lblSub = ThemeHelper.MakeLabel("⚙️  Admin Login", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblSub.Location = new Point(175, 80);
            this.Controls.Add(lblSub);

            this.Controls.Add(ThemeHelper.MakeDivider(50, 112, 390));

            Label lblUser = ThemeHelper.MakeLabel("Admin Username", ThemeHelper.NormalFont, ThemeHelper.TextDim);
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
                    AdminDashboardForm dash = new AdminDashboardForm();
                    dash.FormClosed += (fs, fe) => this.Show();
                    this.Hide(); dash.Show();
                }
                else
                {
                    lblMessage.ForeColor = ThemeHelper.RedAccent;
                    lblMessage.Text = "✗  Access Denied! Wrong credentials.";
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
            this.Name = "AdminLoginForm";
            this.Load += new System.EventHandler(this.AdminLoginForm_Load);
            this.ResumeLayout(false);

        }

        private void AdminLoginForm_Load(object sender, EventArgs e)
        {

        }
    }
    public class AdminDashboardForm : CheeziousBaseForm
    {
        private AdminBL _bl = new AdminBL();
        private Panel contentPanel;

        public AdminDashboardForm()
        {
            this.Text = "Cheezious - Admin Dashboard";
            this.Size = new Size(980, 640);
            BuildControls();
        }

        private void BuildControls()
        {
            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(980, 65);
            header.BackColor = ThemeHelper.CardBg;

            PictureBox pbLogo = new PictureBox();
            pbLogo.Location = new Point(10, 5);
            pbLogo.Size = new Size(95, 55);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            try { pbLogo.Image = Image.FromFile("cheezious.png"); }
            catch { /* skip silently if file not found */ }
            header.Controls.Add(pbLogo);
            Label lblTitle = ThemeHelper.MakeLabel(
                "ADMIN DASHBOARD",
                new Font("Segoe UI", 14, FontStyle.Bold),
                ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(115, 20);
            header.Controls.Add(lblTitle);

            this.Controls.Add(header);

            Panel navPanel = new Panel();
            navPanel.Location = new Point(0, 65);
            navPanel.Size = new Size(210, 550);
            navPanel.BackColor = ThemeHelper.PanelBg;

            Label lblNav = ThemeHelper.MakeLabel("MANAGEMENT", ThemeHelper.SmallFont, ThemeHelper.TextDim);
            lblNav.Location = new Point(45, 20);
            navPanel.Controls.Add(lblNav);

            Button btnAddItem = MakeNavBtn("➕  Add Menu Item", 10, 50);
            Button btnRemoveItem = MakeNavBtn("➖  Remove Menu Item", 10, 100);
            Button btnViewMgr = MakeNavBtn("👥  View Managers", 10, 150);
            Button btnRegMgr = MakeNavBtn("✍️  Register Manager", 10, 200);
            Button btnSales = MakeNavBtn("📊  View All Sales", 10, 250);
            Button btnLogout = MakeNavBtn("🚪  Logout", 10, 510);

            btnAddItem.Click += (s, e) => ShowAddMenuItem();
            btnRemoveItem.Click += (s, e) => ShowRemoveMenuItem();
            btnViewMgr.Click += (s, e) => ShowViewManagers();
            btnRegMgr.Click += (s, e) => ShowRegisterManager();
            btnSales.Click += (s, e) => ShowAllSales();
            btnLogout.Click += (s, e) => this.Close();

            navPanel.Controls.AddRange(new Control[] { btnAddItem, btnRemoveItem, btnViewMgr, btnRegMgr, btnSales, btnLogout });
            this.Controls.Add(navPanel);

            contentPanel = new Panel();
            contentPanel.Location = new Point(210, 65);
            contentPanel.Size = new Size(755, 550);
            contentPanel.BackColor = ThemeHelper.DarkBg;

            Label lblWelcome = ThemeHelper.MakeLabel(
                "Select an option from the left menu.",
                ThemeHelper.NormalFont,
                ThemeHelper.TextDim);
            lblWelcome.Location = new Point(250, 260);
            contentPanel.Controls.Add(lblWelcome);

            this.Controls.Add(contentPanel);
        }

        private Button MakeNavBtn(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(190, 42);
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

        private void ShowAddMenuItem()
        {
            contentPanel.Controls.Clear();
            AddSectionTitle("➕  Add New Menu Item");

            MakeFieldLabel("Category  (Pizza / Burger / Pasta / Sides / Deals)", 20, 80);
            TextBox txtCat = MakeField(20, 105);

            MakeFieldLabel("Item Name  (use_underscores  e.g. Spicy_Burger)", 20, 155);
            TextBox txtName = MakeField(20, 180);

            MakeFieldLabel("Price  (numbers only)", 20, 230);
            TextBox txtPrice = MakeField(20, 255);

            Label lblMsg = new Label(); lblMsg.Size = new Size(500, 30); lblMsg.Location = new Point(20, 305);
            lblMsg.BackColor = Color.Transparent; lblMsg.Font = ThemeHelper.NormalFont;
            contentPanel.Controls.Add(lblMsg);

            Button btnAdd = new Button();
            btnAdd.Text = "ADD ITEM";
            btnAdd.Size = new Size(500, 42);
            btnAdd.Location = new Point(20, 340);
            ThemeHelper.StylePrimaryButton(btnAdd);
            btnAdd.Click += (s, e) => {
                string err = _bl.AddMenuItem(txtCat.Text.Trim(), txtName.Text.Trim(), txtPrice.Text.Trim());
                if (err == "")
                { lblMsg.ForeColor = ThemeHelper.GreenAccent; lblMsg.Text = "✓  Item added!"; txtCat.Clear(); txtName.Clear(); txtPrice.Clear(); }
                else
                { lblMsg.ForeColor = ThemeHelper.RedAccent; lblMsg.Text = "✗  " + err; }
            };
            contentPanel.Controls.Add(btnAdd);
        }

        private void ShowRemoveMenuItem()
        {
            contentPanel.Controls.Clear();
            AddSectionTitle("➖  Remove Menu Item");

            MakeFieldLabel("Enter exact item name to remove", 20, 80);
            TextBox txtName = MakeField(20, 105);
            txtName.Size = new Size(400, 32);

            Label lblMsg = new Label(); lblMsg.Size = new Size(500, 30); lblMsg.Location = new Point(20, 160);
            lblMsg.BackColor = Color.Transparent; lblMsg.Font = ThemeHelper.NormalFont;
            contentPanel.Controls.Add(lblMsg);

            Button btnRemove = new Button();
            btnRemove.Text = "REMOVE ITEM";
            btnRemove.Size = new Size(400, 42);
            btnRemove.Location = new Point(20, 195);
            ThemeHelper.StyleDangerButton(btnRemove);
            btnRemove.Click += (s, e) => {
                if (MessageBox.Show("Remove '" + txtName.Text + "'?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool removed = _bl.RemoveMenuItem(txtName.Text.Trim());
                    if (removed)
                    { lblMsg.ForeColor = ThemeHelper.GreenAccent; lblMsg.Text = "✓  Item removed!"; txtName.Clear(); }
                    else
                    { lblMsg.ForeColor = ThemeHelper.RedAccent; lblMsg.Text = "✗  Item not found."; }
                }
            };
            contentPanel.Controls.Add(btnRemove);
        }

        private void ShowViewManagers()
        {
            contentPanel.Controls.Clear();
            AddSectionTitle("👥  Registered Managers");

            DataGridView dgv = MakeDataGrid(20, 70, 700, 420);
            dgv.Columns.Add("Username", "Username");
            dgv.Columns.Add("Password", "Password");
            dgv.Columns[0].Width = 300;
            dgv.Columns[1].Width = 300;

            foreach (string[] m in _bl.GetAllManagers())
                dgv.Rows.Add(m[0], m[1]);

            contentPanel.Controls.Add(dgv);
        }

        private void ShowRegisterManager()
        {
            contentPanel.Controls.Clear();
            AddSectionTitle("✍️  Register New Manager");

            MakeFieldLabel("Manager Username", 20, 80);
            TextBox txtUser = MakeField(20, 105);

            MakeFieldLabel("Manager Password", 20, 155);
            TextBox txtPass = MakeField(20, 180);

            Label lblMsg = new Label(); lblMsg.Size = new Size(500, 30); lblMsg.Location = new Point(20, 230);
            lblMsg.BackColor = Color.Transparent; lblMsg.Font = ThemeHelper.NormalFont;
            contentPanel.Controls.Add(lblMsg);

            Button btnReg = new Button();
            btnReg.Text = "REGISTER MANAGER";
            btnReg.Size = new Size(500, 42);
            btnReg.Location = new Point(20, 265);
            ThemeHelper.StylePrimaryButton(btnReg);
            btnReg.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
                { lblMsg.ForeColor = ThemeHelper.RedAccent; lblMsg.Text = "✗  Both fields required!"; return; }
                _bl.RegisterManager(txtUser.Text.Trim(), txtPass.Text.Trim());
                lblMsg.ForeColor = ThemeHelper.GreenAccent;
                lblMsg.Text = "✓  Manager '" + txtUser.Text + "' registered!";
                txtUser.Clear(); txtPass.Clear();
            };
            contentPanel.Controls.Add(btnReg);
        }

        private void ShowAllSales()
        {
            contentPanel.Controls.Clear();
            AddSectionTitle("📊  All Sales Records");

            RichTextBox rtb = new RichTextBox();
            rtb.Size = new Size(710, 450);
            rtb.Location = new Point(20, 65);
            rtb.BackColor = ThemeHelper.CardBg;
            rtb.ForeColor = ThemeHelper.TextLight;
            rtb.Font = ThemeHelper.NormalFont;
            rtb.ReadOnly = true;
            rtb.BorderStyle = BorderStyle.FixedSingle;

            string sales = _bl.GetAllSales();
            rtb.Text = string.IsNullOrWhiteSpace(sales) ? "No sales records yet." : sales;
            contentPanel.Controls.Add(rtb);
        }

        private void AddSectionTitle(string text)
        {
            Label lbl = ThemeHelper.MakeLabel(text, ThemeHelper.HeadingFont, ThemeHelper.YellowPrimary);
            lbl.Location = new Point(20, 20);
            contentPanel.Controls.Add(lbl);
            contentPanel.Controls.Add(ThemeHelper.MakeDivider(10, 55, 720));
        }

        private void MakeFieldLabel(string text, int x, int y)
        {
            Label lbl = ThemeHelper.MakeLabel(text, ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lbl.Location = new Point(x, y);
            contentPanel.Controls.Add(lbl);
        }

        private TextBox MakeField(int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Size = new Size(500, 32);
            txt.Location = new Point(x, y);
            ThemeHelper.StyleTextBox(txt);
            contentPanel.Controls.Add(txt);
            return txt;
        }

        private DataGridView MakeDataGrid(int x, int y, int w, int h)
        {
            DataGridView dgv = new DataGridView();
            dgv.Size = new Size(w, h);
            dgv.Location = new Point(x, y);
            dgv.BackgroundColor = ThemeHelper.CardBg;
            dgv.ForeColor = ThemeHelper.TextLight;
            dgv.GridColor = Color.FromArgb(50, 50, 50);
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.Font = ThemeHelper.NormalFont;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ThemeHelper.CardBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ThemeHelper.YellowPrimary;
            dgv.ColumnHeadersDefaultCellStyle.Font = ThemeHelper.BoldFont;
            dgv.DefaultCellStyle.BackColor = ThemeHelper.CardBg;
            dgv.DefaultCellStyle.ForeColor = ThemeHelper.TextLight;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 20);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            return dgv;
        }
    }
}