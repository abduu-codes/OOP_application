using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CheeziousSystem
{
    public class CustomerDLDB : ICustomerDL
    {
        public bool UserExists(string username, string password)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM customers WHERE username=@u AND password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void SaveCustomer(string username, string password)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO customers (username, password) VALUES (@u, @p)", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.ExecuteNonQuery();
            }
        }

        public List<CartItem> GetMenuByCategory(string category)
        {
            List<CartItem> items = new List<CartItem>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT item_name, price FROM menu WHERE category=@cat", conn);
                cmd.Parameters.AddWithValue("@cat", category);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader["item_name"].ToString().Replace('_', ' ');
                    int price = Convert.ToInt32(reader["price"]);
                    items.Add(new CartItem(name, 1, price));
                }
            }
            return items;
        }

        public void SaveOrder(string username, List<CartItem> cart, int totalBill)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand orderCmd = new MySqlCommand(
                    "INSERT INTO orders (username, total_bill) VALUES (@u, @t)", conn);
                orderCmd.Parameters.AddWithValue("@u", username);
                orderCmd.Parameters.AddWithValue("@t", totalBill);
                orderCmd.ExecuteNonQuery();
                long orderId = orderCmd.LastInsertedId;
                foreach (CartItem item in cart)
                {
                    MySqlCommand itemCmd = new MySqlCommand(
                        "INSERT INTO order_items (order_id, item_name, quantity, total_price) " +
                        "VALUES (@oid, @name, @qty, @total)", conn);
                    itemCmd.Parameters.AddWithValue("@oid", orderId);
                    itemCmd.Parameters.AddWithValue("@name", item.GetItemName());
                    itemCmd.Parameters.AddWithValue("@qty", item.GetQuantity());
                    itemCmd.Parameters.AddWithValue("@total", item.GetPrice() * item.GetQuantity());
                    itemCmd.ExecuteNonQuery();
                }
            }
        }
        public List<string> GetOrderHistory(string username)
        {
            List<string> result = new List<string>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand orderCmd = new MySqlCommand(
                    "SELECT order_id, total_bill FROM orders WHERE username=@u", conn);
                orderCmd.Parameters.AddWithValue("@u", username);
                MySqlDataReader orderReader = orderCmd.ExecuteReader();

                List<(long id, int total)> orderList = new List<(long, int)>();
                while (orderReader.Read())
                    orderList.Add((Convert.ToInt64(orderReader["order_id"]),
                                   Convert.ToInt32(orderReader["total_bill"])));
                orderReader.Close();

                foreach (var order in orderList)
                {
                    result.Add("Customer: " + username);
                    MySqlCommand itemCmd = new MySqlCommand(
                        "SELECT item_name, quantity, total_price FROM order_items WHERE order_id=@oid", conn);
                    itemCmd.Parameters.AddWithValue("@oid", order.id);
                    MySqlDataReader itemReader = itemCmd.ExecuteReader();
                    while (itemReader.Read())
                        result.Add(itemReader["item_name"] + " x" + itemReader["quantity"]
                                   + " = " + itemReader["total_price"]);
                    itemReader.Close();
                    result.Add("TOTAL BILL = " + order.total);
                    result.Add("--------------------------------");
                }
            }
            return result;
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE customers SET password=@newp WHERE username=@u AND password=@oldp", conn);
                cmd.Parameters.AddWithValue("@newp", newPassword);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@oldp", oldPassword);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}