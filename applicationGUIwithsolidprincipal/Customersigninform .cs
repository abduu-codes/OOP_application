using System;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class CustomerSigninForm : CheeziousBaseForm
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;

        private CustomerBL _bl = new CustomerBL();

        public CustomerSigninForm()
        {
            this.Text = "Cheezious - Sign In";
            this.Size = new Size(500, 420);
            BuildControls();
        }

        private void BuildControls()
        {
            Label lblTitle = ThemeHelper.MakeLabel("🍕  CHEEZIOUS", new Font("Segoe UI", 20, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(145, 30);
            this.Controls.Add(lblTitle);

            Label lblSub = ThemeHelper.MakeLabel("Welcome Back! Sign In", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblSub.Location = new Point(145, 80);
            this.Controls.Add(lblSub);

            this.Controls.Add(ThemeHelper.MakeDivider(50, 112, 390));

            Label lblUser = ThemeHelper.MakeLabel("Username", ThemeHelper.NormalFont, ThemeHelper.TextDim);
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
            lblMessage.Text = "";
            this.Controls.Add(lblMessage);

            Button btnSignin = new Button();
            btnSignin.Text = "SIGN IN";
            btnSignin.Size = new Size(370, 42);
            btnSignin.Location = new Point(60, 305);
            ThemeHelper.StylePrimaryButton(btnSignin);
            btnSignin.Click += BtnSignin_Click;
            this.Controls.Add(btnSignin);

            Button btnBack = new Button();
            btnBack.Text = "← Back";
            btnBack.Size = new Size(100, 32);
            btnBack.Location = new Point(190, 360);
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void BtnSignin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (_bl.Login(username, password))
            {
                
                CustomerDashboardForm dashboard = new CustomerDashboardForm(username, _bl);
                dashboard.FormClosed += (fs, fe) => this.Show();
                this.Hide();
                dashboard.Show();
            }
            else
            {
                lblMessage.ForeColor = ThemeHelper.RedAccent;
                lblMessage.Text = "✗  Invalid username or password!";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
           
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "CustomerSigninForm";
            this.Load += new System.EventHandler(this.CustomerSigninForm_Load);
            this.ResumeLayout(false);

        }

        private void CustomerSigninForm_Load(object sender, EventArgs e)
        {

        }
    }
}