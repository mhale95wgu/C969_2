// Updated LoginForm.cs to return userId, log to file on successful login.

using System;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Scheduling_Application
{
    public partial class LoginForm : Form
    {
        // Dictionary to hold translations (English and Spanish)
        private Dictionary<string, string> translations = new Dictionary<string, string>();

        public LoginForm()
        {
            InitializeComponent();
            LoadTranslations(); // Load translations when form starts
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Show the time zone when the form loads
            try
            {
                TimeZoneInfo tz = TimeZoneInfo.Local; // Gets the lab's UTC time zone
                string tzDisplay = tz.IsDaylightSavingTime(DateTime.Now) ? tz.DaylightName : tz.StandardName;
                string timeZoneText = translations.ContainsKey("timeZone") ? translations["timeZone"] : "Time Zone";
                lblTimeZone.Text = $"{timeZoneText}: {tzDisplay} (UTC{tz.BaseUtcOffset:hh\\:mm})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error setting time zone: " + ex.Message);
            }
        }

        private void LoadTranslations()
        {
            // Simple translation for English and Spanish
            string language = System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            if (language == "es")
            {
                translations["username"] = "Nombre de usuario";
                translations["password"] = "Contraseña";
                translations["login"] = "Iniciar sesión";
                translations["timeZone"] = "Zona horaria";
                translations["errorLogin"] = "Error: Credenciales inválidas";
            }
            else // Default to English
            {
                translations["username"] = "Username";
                translations["password"] = "Password";
                translations["login"] = "Login";
                translations["timeZone"] = "Time Zone";
                translations["errorLogin"] = "Error: Invalid credentials";
            }

            // Update labels with translations
            lblUsername.Text = translations["username"];
            lblPassword.Text = translations["password"];
            btnLogin.Text = translations["login"];
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check username and password against database
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            MySqlConnection conn = DataService.GetConnection();
            if (conn == null)
            {
                MessageBox.Show("Database connection error.");
                return;
            }

            int userId = CheckLogin(username, password, conn);
            conn.Close(); // Close connection after use
            if (userId > 0)
            {
                // Log the login
                File.AppendAllText("Login_History.txt", $"{DateTime.Now} - {username}\n");

                // Open MainForm if login succeeds
                MainForm mainForm = new MainForm(userId);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(translations["errorLogin"]);
            }
        }

        private int CheckLogin(string username, string password, MySqlConnection conn)
        {
            // Connect to database and check credentials
            try
            {
                conn.Open(); // Open the connection here
                string query = "SELECT userId FROM user WHERE userName = @username AND password = @password";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32("userId");
                        }
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login check error: " + ex.Message);
                return 0;
            }
            finally
            {
                // Ensure connection is closed if open
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}