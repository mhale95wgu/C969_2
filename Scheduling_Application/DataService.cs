using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Scheduling_Application
{
    public class DataService
    {
        // Connection string for MySQL (update with your lab details)
        private static string connectionString = "Server=localhost;Port=3306;Database=client_schedule;Uid=root;Pwd=Gameju!ce1;";

        public static MySqlConnection GetConnection()
        {
            // Create and return a new connection without opening it
            MySqlConnection conn = new MySqlConnection(connectionString);
            try
            {
                // Just create the connection, don't open yet
                return conn;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message);
                return null; // Return null if connection creation fails
            }
        }
    }
}