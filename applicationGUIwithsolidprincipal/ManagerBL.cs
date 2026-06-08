using System;
using System.Collections.Generic;

namespace CheeziousSystem
{
    public class ManagerBL
    {
        private IManagerDL _dl;

        public ManagerBL()
        {
            _dl = new ManagerDLDB(); 
        }
        public ManagerBL(IManagerDL dl) 
        {
            _dl = dl; 
        }

        public bool Login(string username, string password)
        {
            return _dl.ManagerExists(username, password);
        }
        public string GetUserRole(string username, string password)
        {
            BaseUser user = new Manager(username, password);
            return user.GetRole();
        }

        public List<string> SearchOrderByUser(string username)
        {
            return _dl.GetOrdersByUser(username);
        }

        public string GetMostSoldItem(out int soldCount)
        {
            soldCount = 0;
            List<CartItem> tracker = new List<CartItem>();
            List<string> menuNames = _dl.GetAllMenuItemNames();
            foreach (string name in menuNames)
                tracker.Add(new CartItem(name, 0, 0));

            List<string> orderLines = _dl.GetAllOrderLines();
            foreach (string line in orderLines)
            {
                string[] parts = line.Split(' ');
                if (parts.Length == 0) continue;
                string itemInOrder = parts[0];
                foreach (CartItem tracked in tracker)
                {
                    if (tracked.GetItemName() == itemInOrder)
                    { tracked.SetQuantity(tracked.GetQuantity() + 1); break; }
                }
            }

            CartItem winner = null;
            foreach (CartItem item in tracker)
                if (winner == null || item.GetQuantity() > winner.GetQuantity())
                    winner = item;

            if (winner != null && winner.GetQuantity() > 0)
            {
                soldCount = winner.GetQuantity();
                return winner.GetItemName().Replace('_', ' ');
            }
            return "";
        }
    }
}