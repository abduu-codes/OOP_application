using System;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class CustomerSignupForm : CheeziousBaseForm
    {
       
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;

        
        private CustomerBL _bl = new CustomerBL();

        public CustomerSignupForm()
        {
            this.Text = "Cheezious - Sign Up";
            this.Size = new Size(500, 460);
            BuildControls();
        }

        private void BuildControls()
        {
            
            Label lblTitle = ThemeHelper.MakeLabel("🍕  CHEEZIOUS", new Font("Segoe UI", 20, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(145, 30);
            this.Controls.Add(lblTitle);

            Label lblSub = ThemeHelper.MakeLabel("Create Your Account", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblSub.Location = new Point(155, 80);
            this.Controls.Add(lblSub);

            this.Controls.Add(ThemeHelper.MakeDivider(50, 112, 390));

            
            Label lblUser = ThemeHelper.MakeLabel("Username  (must contain @)", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblUser.Location = new Point(60, 135);
            this.Controls.Add(lblUser);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(370, 32);
            txtUsername.Location = new Point(60, 160);
            ThemeHelper.StyleTextBox(txtUsername);
            this.Controls.Add(txtUsername);

            Label lblPass = ThemeHelper.MakeLabel("Password  (min 8 chars + at least 1 number)", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblPass.Location = new Point(60, 210);
            this.Controls.Add(lblPass);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(370, 32);
            txtPassword.Location = new Point(60, 235);
            txtPassword.PasswordChar = '●';   
            ThemeHelper.StyleTextBox(txtPassword);
            this.Controls.Add(txtPassword);

            lblMessage = new Label();
            lblMessage.Size = new Size(370, 40);
            lblMessage.Location = new Point(60, 285);
            lblMessage.Font = ThemeHelper.SmallFont;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.Text = "";
            this.Controls.Add(lblMessage);

            Button btnSignup = new Button();
            btnSignup.Text = "CREATE ACCOUNT";
            btnSignup.Size = new Size(370, 42);
            btnSignup.Location = new Point(60, 330);
            ThemeHelper.StylePrimaryButton(btnSignup);
            btnSignup.Click += BtnSignup_Click;
            this.Controls.Add(btnSignup);

           
            Button btnBack = new Button();
            btnBack.Text = "← Back";
            btnBack.Size = new Size(100, 32);
            btnBack.Location = new Point(190, 385);
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void BtnSignup_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

          
            string error;
            bool success = _bl.Signup(username, password, out error);

            if (success)
            {
                lblMessage.ForeColor = ThemeHelper.GreenAccent;
                lblMessage.Text = "✓  Account created! You can now Sign In.";
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
            else
            {
                lblMessage.ForeColor = ThemeHelper.RedAccent;
                lblMessage.Text = "✗  " + error;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "CustomerSignupForm";
            this.Load += new System.EventHandler(this.CustomerSignupForm_Load);
            this.ResumeLayout(false);

        }

        private void CustomerSignupForm_Load(object sender, EventArgs e)
        {

        }
    }
}