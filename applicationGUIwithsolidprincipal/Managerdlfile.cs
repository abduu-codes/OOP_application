using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace CheeziousSystem
{
    public class ManagerDLDB : IManagerDL
    {
        public bool ManagerExists(string username, string password)
        {
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand( "SELECT COUNT(*) FROM managers WHERE username=@u AND password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public List<string> GetOrdersByUser(string targetUsername)
        {
            List<string> result = new List<string>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand orderCmd = new MySqlCommand(
                    "SELECT order_id, total_bill FROM orders WHERE username=@u", conn);
                orderCmd.Parameters.AddWithValue("@u", targetUsername);
                MySqlDataReader orderReader = orderCmd.ExecuteReader();

                List<(long id, int total)> orderList = new List<(long, int)>();
                while (orderReader.Read())
                    orderList.Add((Convert.ToInt64(orderReader["order_id"]),
                                   Convert.ToInt32(orderReader["total_bill"])));
                orderReader.Close();

                foreach (var order in orderList)
                {
                    result.Add("Customer: " + targetUsername);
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

        public List<string> GetAllMenuItemNames()
        {
            List<string> names = new List<string>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT item_name FROM menu", conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    names.Add(reader["item_name"].ToString());
            }
            return names;
        }

        public List<string> GetAllOrderLines()
        {
            List<string> result = new List<string>();
            using (MySqlConnection conn = DBHelper.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("SELECT item_name FROM order_items", conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    result.Add(reader["item_name"].ToString());
            }
            return result;
        }
    }
}