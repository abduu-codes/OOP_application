using CheeziousSystem;
using System.Collections.Generic;
namespace CheeziousSystem
{
    public class AdminBL
    {
        private IAdminDL _dl;

        public AdminBL() 
        {
            _dl = new AdminDLDB();
        }
        public AdminBL(IAdminDL dl) 
        {
            _dl = dl; 
        }

        public bool Login(string username, string password)
        {
            return _dl.AdminExists(username, password);
        }

        
        public string GetUserRole(string username, string password)
        {
            BaseUser user = new Admin(username, password);
            return user.GetRole();
        }

        public string AddMenuItem(string category, string itemName, string price)
        {
            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(price))
                return "All fields are required!";

            int parsedPrice;
            if (!int.TryParse(price, out parsedPrice) || parsedPrice <= 0)
                return "Price must be a positive number!";

            _dl.AddMenuItem(category, itemName, price);
            return "";
        }

        public bool RemoveMenuItem(string itemName)
        {
            return _dl.RemoveMenuItem(itemName);
        }

        public List<string[]> GetAllManagers()
        {
            List<string[]> result = new List<string[]>();
            List<string> rawLines = _dl.GetAllManagers();
            foreach (string line in rawLines)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 2)
                    result.Add(new string[] { parts[0], parts[1] });
            }
            return result;
        }

        public void RegisterManager(string username, string password)
        {
            _dl.SaveManager(username, password);
        }

        public string GetAllSales()
        {
            return _dl.GetAllSalesRaw();
        }
    }
}
