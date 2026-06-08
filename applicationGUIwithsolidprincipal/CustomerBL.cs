using System;
using System.Collections.Generic;

namespace CheeziousSystem
{
    public class CustomerBL
    {
        private ICustomerDL _dl;
        public CustomerBL()
        {
            _dl = new CustomerDLDB();
        }

        public CustomerBL(ICustomerDL dl)
        {
            _dl = dl;
        }
        private List<CartItem> _cart = new List<CartItem>();
        private int _totalBill = 0;
        public string GetUserRole(string username, string password)
        {
            BaseUser user = new Customer(username, password);
            return user.GetRole();
        }

        public bool IsUsernameValid(string username)
        {
            foreach (char c in username)
                if (c == '@') return true;
            return false;
        }

        public bool IsPasswordValid(string password)
        {
            if (password.Length < 8) return false;
            bool hasDigit = false;
            foreach (char c in password)
                if (c >= '0' && c <= '9') { hasDigit = true; break; }
            return hasDigit;
        }

        public bool Signup(string username, string password, out string errorMessage)
        {
            errorMessage = "";
            if (!IsUsernameValid(username))
            { errorMessage = "Invalid username! '@' is required."; 
                return false; }
            if (!IsPasswordValid(password))
            { errorMessage = "Password must be at least 8 characters and contain a number!";
                return false; }
            _dl.SaveCustomer(username, password);
            return true;
        }
        public bool Login(string username, string password)
        {
            return _dl.UserExists(username, password);
        }

        public List<CartItem> GetMenuItems(string category)
        {
            return _dl.GetMenuByCategory(category);
        }

        public void AddToCart(CartItem selectedItem, int quantity)
        {
            _cart.Add(new CartItem(selectedItem.GetItemName(), quantity, selectedItem.GetPrice()));
            _totalBill += (selectedItem.GetPrice() * quantity);
        }

        public bool RemoveFromCart(int index)
        {
            if (index < 0 || index >= _cart.Count) 
                return false;
            _totalBill -= (_cart[index].GetPrice() * _cart[index].GetQuantity());
            _cart.RemoveAt(index);
            return true;
        }

        public bool UpdateItemQuantity(int index, int newQty)
        {
            if (index < 0 || index >= _cart.Count) 
                return false;
            if (newQty < 0) return false;
            _totalBill -= (_cart[index].GetPrice() * _cart[index].GetQuantity());
            _cart[index].SetQuantity(newQty);
            _totalBill += (_cart[index].GetPrice() * _cart[index].GetQuantity());
            return true;
        }

        public void ClearCart()
        {
            _cart.Clear();
            _totalBill = 0;
        }

        public List<CartItem> GetCart() 
        {
            return _cart; 
        }
        public int GetTotalBill() 
        {
            return _totalBill; 
        }

        public void PlaceOrder(string username)
        {
            _dl.SaveOrder(username, _cart, _totalBill);
            ClearCart();
        }

        public List<string> GetOrderHistory(string username)
        {
            return _dl.GetOrderHistory(username);
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword, out string errorMessage)
        {
            errorMessage = "";
            if (!IsPasswordValid(newPassword))
            { errorMessage = "New password must be at least 8 characters and contain a number!"; return false; }
            bool success = _dl.ChangePassword(username, oldPassword, newPassword);
            if (!success) errorMessage = "Incorrect old password!";
            return success;
        }
    }
}