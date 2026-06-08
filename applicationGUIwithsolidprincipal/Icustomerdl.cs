using System.Collections.Generic;

namespace CheeziousSystem
{
    public interface ICustomerDL
    {
        bool UserExists(string username, string password);
        void SaveCustomer(string username, string password);
        List<CartItem> GetMenuByCategory(string category);
        void SaveOrder(string username, List<CartItem> cart, int totalBill);
        List<string> GetOrderHistory(string username);
        bool ChangePassword(string username, string oldPassword, string newPassword);
    }
}