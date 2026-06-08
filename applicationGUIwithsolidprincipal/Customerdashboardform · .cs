using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CheeziousSystem
{
    public class CustomerDashboardForm : CheeziousBaseForm
    {
        private string _username;
        private CustomerBL _bl;

        private ListBox lbMenuItems;
        private TextBox txtQty;
        private Label lblMenuCategory;
        private DataGridView dgvCart;
        private Label lblTotal;
        private DataTable cartTable;

        private List<CartItem> _currentMenuItems = new List<CartItem>();

        public CustomerDashboardForm(string username, CustomerBL bl)
        {
            _username = username;
            _bl = bl;
            this.Text = "Cheezious - Dashboard";
            this.Size = new Size(1020, 660);
            this.MaximizeBox = true;
            BuildControls();
        }

        private void BuildControls()
        {
            
            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(1020, 65);
            header.BackColor = ThemeHelper.CardBg;

            PictureBox pbLogo = new PictureBox();
            pbLogo.Location = new Point(10, 5);
            pbLogo.Size = new Size(95, 55);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;  
            try { pbLogo.Image = Image.FromFile("cheezious.png"); }
            catch { /* logo file not found - header still shows without it */ }
            header.Controls.Add(pbLogo);
            Label lblTitle = ThemeHelper.MakeLabel(
                "CUSTOMER DASHBOARD",
                new Font("Segoe UI", 14, FontStyle.Bold),
                ThemeHelper.YellowPrimary);
            lblTitle.Location = new Point(115, 20);
            header.Controls.Add(lblTitle);
            Label lblUser = ThemeHelper.MakeLabel(
                "Logged in as:  " + _username,
                ThemeHelper.NormalFont,
                ThemeHelper.TextDim);
            lblUser.Location = new Point(700, 25);
            header.Controls.Add(lblUser);

            this.Controls.Add(header);

     
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(0, 65);
            leftPanel.Size = new Size(170, 555);
            leftPanel.BackColor = ThemeHelper.PanelBg;

            Label lblCat = ThemeHelper.MakeLabel("MENU", ThemeHelper.BoldFont, ThemeHelper.YellowPrimary);
            lblCat.Location = new Point(55, 15);
            leftPanel.Controls.Add(lblCat);

            string[] categories = { "🍕  Pizza", "🍔  Burger", "🍝  Pasta", "🍟  Sides", "🎁  Deals" };
            string[] catKeys = { "Pizza", "Burger", "Pasta", "Sides", "Deals" };
            for (int i = 0; i < categories.Length; i++)
            {
                Button btn = MakeCategoryButton(categories[i], 10, 50 + i * 52, catKeys[i]);
                leftPanel.Controls.Add(btn);
            }

            leftPanel.Controls.Add(ThemeHelper.MakeDivider(10, 325, 150));
            Label lblActions = ThemeHelper.MakeLabel("ACTIONS", ThemeHelper.SmallFont, ThemeHelper.TextDim);
            lblActions.Location = new Point(48, 335);
            leftPanel.Controls.Add(lblActions);

            Button btnHistory = MakeUtilButton("📋  Order History", 10, 360);
            Button btnChgPwd = MakeUtilButton("🔑  Change Password", 10, 405);
            Button btnLogout = MakeUtilButton("🚪  Logout", 10, 450);

            btnHistory.Click += (s, e) => ShowOrderHistory();
            btnChgPwd.Click += (s, e) => ShowChangePassword();
            btnLogout.Click += (s, e) => { _bl.ClearCart(); this.Close(); };

            leftPanel.Controls.Add(btnHistory);
            leftPanel.Controls.Add(btnChgPwd);
            leftPanel.Controls.Add(btnLogout);
            this.Controls.Add(leftPanel);

            // ---- MIDDLE PANEL: Menu items + Add to Cart -----------------
            Panel midPanel = new Panel();
            midPanel.Location = new Point(170, 65);
            midPanel.Size = new Size(420, 555);
            midPanel.BackColor = ThemeHelper.DarkBg;

            lblMenuCategory = ThemeHelper.MakeLabel("← Select a category", ThemeHelper.HeadingFont, ThemeHelper.YellowPrimary);
            lblMenuCategory.Location = new Point(15, 15);
            midPanel.Controls.Add(lblMenuCategory);

            midPanel.Controls.Add(ThemeHelper.MakeDivider(10, 48, 395));

            lbMenuItems = new ListBox();
            lbMenuItems.Size = new Size(395, 340);
            lbMenuItems.Location = new Point(10, 58);
            lbMenuItems.BackColor = ThemeHelper.CardBg;
            lbMenuItems.ForeColor = ThemeHelper.TextLight;
            lbMenuItems.Font = ThemeHelper.NormalFont;
            lbMenuItems.BorderStyle = BorderStyle.FixedSingle;
            lbMenuItems.ItemHeight = 26;
            midPanel.Controls.Add(lbMenuItems);

            Label lblQtyPrompt = ThemeHelper.MakeLabel("Quantity:", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblQtyPrompt.Location = new Point(10, 415);
            midPanel.Controls.Add(lblQtyPrompt);

            txtQty = new TextBox();
            txtQty.Size = new Size(80, 30);
            txtQty.Location = new Point(90, 412);
            txtQty.Text = "1";
            ThemeHelper.StyleTextBox(txtQty);
            midPanel.Controls.Add(txtQty);

            Button btnAddCart = new Button();
            btnAddCart.Text = "ADD TO CART  +";
            btnAddCart.Size = new Size(200, 38);
            btnAddCart.Location = new Point(180, 408);
            ThemeHelper.StylePrimaryButton(btnAddCart);
            btnAddCart.Click += BtnAddCart_Click;
            midPanel.Controls.Add(btnAddCart);

            Button btnUpdateQty = new Button();
            btnUpdateQty.Text = "Update Qty";
            btnUpdateQty.Size = new Size(120, 34);
            btnUpdateQty.Location = new Point(10, 460);
            ThemeHelper.StyleSecondaryButton(btnUpdateQty);
            btnUpdateQty.Click += BtnUpdateQty_Click;
            midPanel.Controls.Add(btnUpdateQty);

            this.Controls.Add(midPanel);

            // ---- RIGHT PANEL: Cart + Total + Checkout -------------------
            Panel rightPanel = new Panel();
            rightPanel.Location = new Point(590, 65);
            rightPanel.Size = new Size(420, 555);
            rightPanel.BackColor = ThemeHelper.PanelBg;

            Label lblCartTitle = ThemeHelper.MakeLabel("🛒  YOUR CART", ThemeHelper.HeadingFont, ThemeHelper.YellowPrimary);
            lblCartTitle.Location = new Point(120, 15);
            rightPanel.Controls.Add(lblCartTitle);

            rightPanel.Controls.Add(ThemeHelper.MakeDivider(10, 48, 395));

            cartTable = new DataTable();
            cartTable.Columns.Add("Item", typeof(string));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("Price", typeof(int));
            cartTable.Columns.Add("Total", typeof(int));

            dgvCart = new DataGridView();
            dgvCart.Size = new Size(395, 300);
            dgvCart.Location = new Point(10, 58);
            dgvCart.DataSource = cartTable;
            dgvCart.BackgroundColor = ThemeHelper.CardBg;
            dgvCart.ForeColor = ThemeHelper.TextLight;
            dgvCart.GridColor = Color.FromArgb(50, 50, 50);
            dgvCart.BorderStyle = BorderStyle.FixedSingle;
            dgvCart.Font = ThemeHelper.SmallFont;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = ThemeHelper.CardBg;
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = ThemeHelper.YellowPrimary;
            dgvCart.ColumnHeadersDefaultCellStyle.Font = ThemeHelper.BoldFont;
            dgvCart.DefaultCellStyle.BackColor = ThemeHelper.CardBg;
            dgvCart.DefaultCellStyle.ForeColor = ThemeHelper.TextLight;
            dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 20);
            dgvCart.DefaultCellStyle.SelectionForeColor = ThemeHelper.YellowPrimary;
            dgvCart.RowHeadersVisible = false;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            rightPanel.Controls.Add(dgvCart);

            lblTotal = ThemeHelper.MakeLabel("TOTAL:  Rs. 0", new Font("Segoe UI", 13, FontStyle.Bold), ThemeHelper.YellowPrimary);
            lblTotal.Location = new Point(130, 370);
            rightPanel.Controls.Add(lblTotal);

            Button btnRemove = new Button();
            btnRemove.Text = "Remove Selected";
            btnRemove.Size = new Size(185, 36);
            btnRemove.Location = new Point(10, 410);
            ThemeHelper.StyleDangerButton(btnRemove);
            btnRemove.Click += BtnRemove_Click;
            rightPanel.Controls.Add(btnRemove);

            Button btnClear = new Button();
            btnClear.Text = "Clear Cart";
            btnClear.Size = new Size(185, 36);
            btnClear.Location = new Point(210, 410);
            ThemeHelper.StyleDangerButton(btnClear);
            btnClear.Click += (s, e) => {
                if (MessageBox.Show("Clear entire cart?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { _bl.ClearCart(); RefreshCart(); }
            };
            rightPanel.Controls.Add(btnClear);

            Button btnCheckout = new Button();
            btnCheckout.Text = "✓  CHECKOUT & PAY";
            btnCheckout.Size = new Size(395, 48);
            btnCheckout.Location = new Point(10, 460);
            ThemeHelper.StylePrimaryButton(btnCheckout);
            btnCheckout.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCheckout.Click += BtnCheckout_Click;
            rightPanel.Controls.Add(btnCheckout);

            this.Controls.Add(rightPanel);
        }

        private Button MakeCategoryButton(string text, int x, int y, string category)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(150, 40);
            btn.Location = new Point(x, y);
            btn.Tag = category;
            ThemeHelper.StyleSecondaryButton(btn);
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Click += (s, e) => LoadMenuCategory((string)((Button)s).Tag);
            return btn;
        }

        private Button MakeUtilButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(150, 38);
            btn.Location = new Point(x, y);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = ThemeHelper.TextDim;
            btn.Font = ThemeHelper.SmallFont;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 35);
            return btn;
        }

        private void LoadMenuCategory(string category)
        {
            lblMenuCategory.Text = category.ToUpper() + " MENU";
            lbMenuItems.Items.Clear();
            _currentMenuItems = _bl.GetMenuItems(category);
            foreach (CartItem item in _currentMenuItems)
                lbMenuItems.Items.Add(string.Format("{0,-28} Rs. {1}", item.GetItemName(), item.GetPrice()));
        }

        private void BtnAddCart_Click(object sender, EventArgs e)
        {
            if (lbMenuItems.SelectedIndex < 0)
            { MessageBox.Show("Please select an item from the menu first."); return; }

            int qty;
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            { MessageBox.Show("Please enter a valid quantity."); return; }

            _bl.AddToCart(_currentMenuItems[lbMenuItems.SelectedIndex], qty);
            RefreshCart();
            txtQty.Text = "1";
            MessageBox.Show(_currentMenuItems[lbMenuItems.SelectedIndex].GetItemName() + " added to cart!");
        }

        private void BtnUpdateQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            { MessageBox.Show("Select a row in the cart first."); return; }

            int newQty;
            if (!int.TryParse(txtQty.Text, out newQty) || newQty < 0)
            { MessageBox.Show("Enter a valid quantity."); return; }

            _bl.UpdateItemQuantity(dgvCart.SelectedRows[0].Index, newQty);
            RefreshCart();
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            { MessageBox.Show("Select a row in the cart to remove."); return; }

            _bl.RemoveFromCart(dgvCart.SelectedRows[0].Index);
            RefreshCart();
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_bl.GetCart().Count == 0)
            { MessageBox.Show("Your cart is empty!"); return; }

            string summary = "ORDER SUMMARY\n─────────────────────────\n";
            foreach (CartItem item in _bl.GetCart())
                summary += $"{item.GetItemName()}  x{item.GetQuantity()}  =  Rs. {item.GetPrice() * item.GetQuantity()}\n";
            summary += $"─────────────────────────\nTOTAL: Rs. {_bl.GetTotalBill()}\n\nConfirm order?";

            if (MessageBox.Show(summary, "Confirm Order", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _bl.PlaceOrder(_username);
                RefreshCart();
                MessageBox.Show("✓  Order placed! Thank you for ordering from Cheezious!");
            }
        }

        private void RefreshCart()
        {
            cartTable.Rows.Clear();
            foreach (CartItem item in _bl.GetCart())
                cartTable.Rows.Add(item.GetItemName(), item.GetQuantity(), item.GetPrice(), item.GetPrice() * item.GetQuantity());
            dgvCart.DataSource = cartTable;
            lblTotal.Text = "TOTAL:  Rs. " + _bl.GetTotalBill();
        }

        private void ShowOrderHistory()
        {
            List<string> history = _bl.GetOrderHistory(_username);
            Form popup = new Form();
            popup.Text = "Order History - " + _username;
            popup.Size = new Size(500, 500);
            popup.BackColor = ThemeHelper.DarkBg;
            popup.StartPosition = FormStartPosition.CenterParent;
            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.BackColor = ThemeHelper.CardBg; rtb.ForeColor = ThemeHelper.TextLight;
            rtb.Font = ThemeHelper.NormalFont; rtb.ReadOnly = true; rtb.BorderStyle = BorderStyle.None;
            rtb.Text = history.Count == 0 ? "No orders found." : string.Join("\n", history);
            popup.Controls.Add(rtb);
            popup.ShowDialog(this);
        }

        private void ShowChangePassword()
        {
            Form popup = new Form();
            popup.Text = "Change Password"; popup.Size = new Size(400, 320);
            popup.BackColor = ThemeHelper.DarkBg; popup.StartPosition = FormStartPosition.CenterParent;
            popup.FormBorderStyle = FormBorderStyle.FixedDialog; popup.MaximizeBox = false;

            Label lblOld = ThemeHelper.MakeLabel("Old Password:", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblOld.Location = new Point(30, 30); popup.Controls.Add(lblOld);
            TextBox txtOld = new TextBox(); txtOld.Size = new Size(320, 30); txtOld.Location = new Point(30, 55);
            txtOld.PasswordChar = '●'; ThemeHelper.StyleTextBox(txtOld); popup.Controls.Add(txtOld);

            Label lblNew = ThemeHelper.MakeLabel("New Password:", ThemeHelper.NormalFont, ThemeHelper.TextDim);
            lblNew.Location = new Point(30, 100); popup.Controls.Add(lblNew);
            TextBox txtNew = new TextBox(); txtNew.Size = new Size(320, 30); txtNew.Location = new Point(30, 125);
            txtNew.PasswordChar = '●'; ThemeHelper.StyleTextBox(txtNew); popup.Controls.Add(txtNew);

            Label lblMsg = new Label(); lblMsg.Size = new Size(320, 30); lblMsg.Location = new Point(30, 168);
            lblMsg.BackColor = Color.Transparent; lblMsg.Font = ThemeHelper.SmallFont; popup.Controls.Add(lblMsg);

            Button btnOk = new Button(); btnOk.Text = "Change Password";
            btnOk.Size = new Size(320, 40); btnOk.Location = new Point(30, 205);
            ThemeHelper.StylePrimaryButton(btnOk);
            btnOk.Click += (s, e) => {
                string err;
                if (_bl.ChangePassword(_username, txtOld.Text, txtNew.Text, out err))
                { MessageBox.Show("Password changed!"); popup.Close(); }
                else { lblMsg.ForeColor = ThemeHelper.RedAccent; lblMsg.Text = "✗  " + err; }
            };
            popup.Controls.Add(btnOk);
            popup.ShowDialog(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CustomerDashboardForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "CustomerDashboardForm";
            this.Load += new System.EventHandler(this.CustomerDashboardForm_Load);
            this.ResumeLayout(false);

        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}