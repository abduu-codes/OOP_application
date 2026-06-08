using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
namespace CheeziousSystem
{
    public class AdminDLDB : IAdminDL
    {
        public bool AdminExists(string username, string password)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM admins WHERE username=@u AND password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void AddMenuItem(string category, string itemName, string price)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO menu (category, item_name, price) VALUES (@cat, @name, @price)", conn);
                cmd.Parameters.AddWithValue("@cat", category);
                cmd.Parameters.AddWithValue("@name", itemName);
                cmd.Parameters.AddWithValue("@price", int.Parse(price));
                cmd.ExecuteNonQuery();
            }
        }

        public bool RemoveMenuItem(string itemName)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM menu WHERE item_name=@name", conn);
                cmd.Parameters.AddWithValue("@name", itemName);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<string> GetAllManagers()
        {
            List<string> managers = new List<string>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT username, password FROM managers", conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    managers.Add(reader["username"] + " " + reader["password"]);
            }
            return managers;
        }

        public void SaveManager(string username, string password)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO managers (username, password) VALUES (@u, @p)", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.ExecuteNonQuery();
            }
        }

        public string GetAllSalesRaw()
        {
            StringBuilder sb = new StringBuilder();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand orderCmd = new MySqlCommand("SELECT order_id, username, total_bill FROM orders", conn);
                MySqlDataReader orderReader = orderCmd.ExecuteReader();

                List<(long id, string user, int total)> list = new List<(long, string, int)>();
                while (orderReader.Read())
                    list.Add((Convert.ToInt64(orderReader["order_id"]),
                              orderReader["username"].ToString(),
                              Convert.ToInt32(orderReader["total_bill"])));
                orderReader.Close();

                foreach (var order in list)
                {
                    sb.AppendLine("Customer: " + order.user);
                    MySqlCommand itemCmd = new MySqlCommand(
                        "SELECT item_name, quantity, total_price FROM order_items WHERE order_id=@oid", conn);
                    itemCmd.Parameters.AddWithValue("@oid", order.id);
                    MySqlDataReader itemReader = itemCmd.ExecuteReader();
                    while (itemReader.Read())
                        sb.AppendLine(itemReader["item_name"] + " x" + itemReader["quantity"]
                                      + " = " + itemReader["total_price"]);
                    itemReader.Close();
                    sb.AppendLine("TOTAL BILL = " + order.total);
                    sb.AppendLine("--------------------------------");
                }
            }
            return sb.ToString();
        }
    }
}