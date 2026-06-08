using System;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class CustomerPortalForm : CheeziousBaseForm
    {
        public CustomerPortalForm()
        {
            this.Text = "Cheezious - Customer Portal";
            this.Size = new Size(480, 380);
            BuildControls();
        }

        private void BuildControls()
        {
            Label lblTitle = ThemeHelper.MakeLabel("🍕  CHEEZIOUS", new Font("Segoe UI", 22, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(130, 35);
            this.Controls.Add(lblTitle);

            Label lblSub = ThemeHelper.MakeLabel("Customer Portal", ThemeHelper.HeadingFont, ThemeHelper.TextLight);
            lblSub.Location = new Point(165, 90);
            this.Controls.Add(lblSub);

            this.Controls.Add(ThemeHelper.MakeDivider(50, 120, 370));

            Label lblAsk = ThemeHelper.MakeLabel("Are you a new customer or returning?", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblAsk.Location = new Point(90, 140);
            this.Controls.Add(lblAsk);

            Button btnSignup = new Button();
            btnSignup.Text = "NEW CUSTOMER\n(Sign Up)";
            btnSignup.Size = new Size(160, 80);
            btnSignup.Location = new Point(60, 185);
            ThemeHelper.StylePrimaryButton(btnSignup);
            btnSignup.Click += (s, e) => {
                CustomerSignupForm f = new CustomerSignupForm();
                f.FormClosed += (fs, fe) => this.Show();
                this.Hide();
                f.Show();
            };
            this.Controls.Add(btnSignup);

            Button btnSignin = new Button();
            btnSignin.Text = "RETURNING\n(Sign In)";
            btnSignin.Size = new Size(160, 80);
            btnSignin.Location = new Point(250, 185);
            ThemeHelper.StyleSecondaryButton(btnSignin);
            btnSignin.Click += (s, e) => {
                CustomerSigninForm f = new CustomerSigninForm();
                f.FormClosed += (fs, fe) => this.Show();
                this.Hide();
                f.Show();
            };
            this.Controls.Add(btnSignin);

            Button btnBack = new Button();
            btnBack.Text = "← Back";
            btnBack.Size = new Size(100, 32);
            btnBack.Location = new Point(180, 300);
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
           
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "CustomerPortalForm";
            this.Load += new System.EventHandler(this.CustomerPortalForm_Load);
            this.ResumeLayout(false);

        }

        private void CustomerPortalForm_Load(object sender, EventArgs e)
        {

        }
    }
}