using System.Collections.Generic;

namespace CheeziousSystem
{
    public interface IManagerDL
    {
        bool ManagerExists(string username, string password);
        List<string> GetOrdersByUser(string targetUsername);
        List<string> GetAllMenuItemNames();
        List<string> GetAllOrderLines();
    }
    public interface IAdminDL
    {
        bool AdminExists(string username, string password);
        void AddMenuItem(string category, string itemName, string price);
        bool RemoveMenuItem(string itemName);
        List<string> GetAllManagers();
        void SaveManager(string username, string password);
        string GetAllSalesRaw();
    }
}