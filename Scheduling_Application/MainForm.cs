// Updated MainForm.cs: Removed 'district' from address INSERT to fix "Unknown column 'District'" error.
// Retained all previous fixes: DateTime Kind, transaction-based deletion, appointment validation, etc.
// Added cityId validation for address insert.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Scheduling_Application
{
    public partial class MainForm : Form
    {
        private System.Windows.Forms.Timer alertTimer; // Explicitly using Windows Forms Timer
        private int currentUserId;

        public MainForm(int userId)
        {
            currentUserId = userId;
            InitializeComponent();
            LoadCustomers();
            LoadAppointments(); // Load all appointments initially
            dgvAppointments.SelectionChanged += dgvAppointments_SelectionChanged;

            // Set up the timer to check every minute
            alertTimer = new System.Windows.Forms.Timer();
            alertTimer.Interval = 60000; // 60000 milliseconds = 1 minute
            alertTimer.Tick += AlertTimer_Tick;
            alertTimer.Start(); // Start the timer

            // Check for upcoming appointments immediately on login
            CheckForUpcomingAppointments();

            // Set initial calendar date to today
            monthCalendar.SetDate(DateTime.Today);
        }

        private void LoadCustomers()
        {
            dgvCustomers.Rows.Clear();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT c.customerId, c.customerName, a.address, a.phone " +
                                       "FROM customer c JOIN address a ON c.addressId = a.addressId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    dgvCustomers.Rows.Add(reader["customerId"], reader["customerName"],
                                                          reader["address"], reader["phone"]);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading customers: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void LoadAppointments()
        {
            dgvAppointments.Rows.Clear();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT appointmentId, title, description, location, contact, type, url, start, end " +
                                       "FROM appointment"; // Load all appointments
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    DateTime startUtc = reader.GetDateTime("start");
                                    DateTime endUtc = reader.GetDateTime("end");
                                    DateTime startLocal = startUtc.ToLocalTime();
                                    DateTime endLocal = endUtc.ToLocalTime();
                                    dgvAppointments.Rows.Add(reader["appointmentId"], reader["title"],
                                                             reader["description"], reader["location"],
                                                             reader["contact"], reader["type"],
                                                             reader["url"], startLocal, endLocal);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading appointments: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void FilterAppointmentsByDate(DateTime selectedDate)
        {
            dgvAppointments.Rows.Clear();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT appointmentId, title, description, location, contact, type, url, start, end " +
                                       "FROM appointment WHERE DATE(start) = @selectedDate";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@selectedDate", selectedDate.ToUniversalTime().Date);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    DateTime startUtc = reader.GetDateTime("start");
                                    DateTime endUtc = reader.GetDateTime("end");
                                    DateTime startLocal = startUtc.ToLocalTime();
                                    DateTime endLocal = endUtc.ToLocalTime();
                                    dgvAppointments.Rows.Add(reader["appointmentId"], reader["title"],
                                                             reader["description"], reader["location"],
                                                             reader["contact"], reader["type"],
                                                             reader["url"], startLocal, endLocal);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error filtering appointments: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please fill all fields: Customer Name, Address, and Phone.");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[0-9-]+$"))
            {
                MessageBox.Show("Phone number must contain only digits and dashes.");
                return;
            }

            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        // Validate cityId exists (default to 1, but check if valid)
                        int cityId = 1;
                        string cityCheckQuery = "SELECT COUNT(*) FROM city WHERE cityId = @cityId";
                        using (MySqlCommand cmdCheck = new MySqlCommand(cityCheckQuery, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@cityId", cityId);
                            long cityExists = (long)cmdCheck.ExecuteScalar();
                            if (cityExists == 0)
                            {
                                MessageBox.Show("Invalid city ID. Please ensure the city exists in the database.");
                                return;
                            }
                        }

                        string query = "INSERT INTO address (address, address2, cityId, postalCode, phone, createDate, createdBy, lastUpdate, lastUpdateBy) " +
                                       "VALUES (@address, @address2, @cityId, @postalCode, @phone, NOW(), 'admin', NOW(), 'admin')";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@address", address);
                            cmd.Parameters.AddWithValue("@address2", ""); // Default to empty
                            cmd.Parameters.AddWithValue("@cityId", cityId); // Validated cityId
                            cmd.Parameters.AddWithValue("@postalCode", ""); // Default to empty
                            cmd.Parameters.AddWithValue("@phone", phone);
                            cmd.ExecuteNonQuery();
                            int addressId = (int)cmd.LastInsertedId;
                            query = "INSERT INTO customer (customerName, addressId, active, createDate, createdBy, lastUpdate, lastUpdateBy) " +
                                    "VALUES (@customerName, @addressId, 1, NOW(), 'admin', NOW(), 'admin')";
                            using (MySqlCommand cmd2 = new MySqlCommand(query, conn))
                            {
                                cmd2.Parameters.AddWithValue("@customerName", customerName);
                                cmd2.Parameters.AddWithValue("@addressId", addressId);
                                cmd2.ExecuteNonQuery();
                            }
                        }
                        LoadCustomers();
                        ClearCustomerFields();
                        MessageBox.Show("Customer added successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding customer: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to update.");
                return;
            }

            int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["customerId"].Value);
            string customerName = txtCustomerName.Text.Trim();
            string addressText = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(addressText) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please fill all fields: Customer Name, Address, and Phone.");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[0-9-]+$"))
            {
                MessageBox.Show("Phone number must contain only digits and dashes.");
                return;
            }

            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "UPDATE address a " +
                                       "JOIN customer c ON a.addressId = c.addressId " +
                                       "SET a.address = @address, a.phone = @phone, a.lastUpdate = NOW(), a.lastUpdateBy = 'admin', " +
                                       "c.customerName = @customerName, c.lastUpdate = NOW(), c.lastUpdateBy = 'admin' " +
                                       "WHERE c.customerId = @customerId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@address", addressText);
                            cmd.Parameters.AddWithValue("@phone", phone);
                            cmd.Parameters.AddWithValue("@customerName", customerName);
                            cmd.Parameters.AddWithValue("@customerId", customerId);
                            cmd.ExecuteNonQuery();
                        }
                        LoadCustomers();
                        ClearCustomerFields();
                        MessageBox.Show("Customer updated successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating customer: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to delete.");
                return;
            }
            int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["customerId"].Value);
            if (MessageBox.Show("Are you sure you want to delete this customer and all associated appointments?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection conn = DataService.GetConnection())
                {
                    if (conn != null)
                    {
                        try
                        {
                            conn.Open();
                            // Start a transaction to ensure atomicity
                            using (MySqlTransaction transaction = conn.BeginTransaction())
                            {
                                try
                                {
                                    // Delete appointments explicitly
                                    string query = "DELETE FROM appointment WHERE customerId = @customerId";
                                    using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@customerId", customerId);
                                        int rowsAffected = cmd.ExecuteNonQuery();
                                        // Log for debugging
                                        if (rowsAffected > 0)
                                        {
                                            MessageBox.Show($"Deleted {rowsAffected} appointment(s) for customer ID {customerId}.");
                                        }
                                    }

                                    // Delete customer and address
                                    query = "DELETE c, a FROM customer c JOIN address a ON c.addressId = a.addressId WHERE c.customerId = @customerId";
                                    using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@customerId", customerId);
                                        int rowsAffected = cmd.ExecuteNonQuery();
                                        if (rowsAffected == 0)
                                        {
                                            throw new Exception("No customer or address records were deleted.");
                                        }
                                    }

                                    // Commit transaction
                                    transaction.Commit();
                                    LoadCustomers();
                                    LoadAppointments(); // Refresh appointments to reflect deletions
                                    ClearCustomerFields();
                                    MessageBox.Show("Customer and associated appointments deleted successfully!");
                                }
                                catch (Exception ex)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Error during deletion: " + ex.Message);
                                    return;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error deleting customer: " + ex.Message);
                        }
                        finally
                        {
                            if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                        }
                    }
                }
            }
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to link the appointment.");
                return;
            }
            int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["customerId"].Value);

            DateTime startLocal = DateTime.SpecifyKind(dtpStart.Value, DateTimeKind.Local); // Set Kind to Local
            DateTime endLocal = DateTime.SpecifyKind(dtpEnd.Value, DateTimeKind.Local); // Set Kind to Local

            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtType.Text))
            {
                MessageBox.Show("Please fill required fields: Title and Type.");
                return;
            }

            if (startLocal >= endLocal)
            {
                MessageBox.Show("Start time must be before end time.");
                return;
            }

            TimeZoneInfo estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime startEst = TimeZoneInfo.ConvertTime(startLocal, TimeZoneInfo.Local, estZone);
            DateTime endEst = TimeZoneInfo.ConvertTime(endLocal, TimeZoneInfo.Local, estZone);

            if (startEst.DayOfWeek == DayOfWeek.Saturday || startEst.DayOfWeek == DayOfWeek.Sunday ||
                startEst.Hour < 9 || (startEst.Hour == 17 && startEst.Minute > 0) ||
                endEst.DayOfWeek == DayOfWeek.Saturday || endEst.DayOfWeek == DayOfWeek.Sunday ||
                endEst.Hour < 9 || (endEst.Hour == 17 && endEst.Minute > 0))
            {
                MessageBox.Show("Appointments must be scheduled during business hours: 9:00 a.m. to 5:00 p.m. EST, Monday–Friday.");
                return;
            }

            DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, TimeZoneInfo.Local);
            DateTime endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, TimeZoneInfo.Local);

            if (IsOverlap(startUtc, endUtc, 0))
            {
                MessageBox.Show("This appointment overlaps with an existing one for this user.");
                return;
            }

            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "INSERT INTO appointment (customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdate, lastUpdateBy) " +
                                       "VALUES (@customerId, @userId, @title, @description, @location, @contact, @type, @url, @start, @end, NOW(), 'admin', NOW(), 'admin')";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@customerId", customerId);
                            cmd.Parameters.AddWithValue("@userId", currentUserId);
                            cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@location", txtLocation.Text.Trim());
                            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                            cmd.Parameters.AddWithValue("@type", txtType.Text.Trim());
                            cmd.Parameters.AddWithValue("@url", txtUrl.Text.Trim());
                            cmd.Parameters.AddWithValue("@start", startUtc);
                            cmd.Parameters.AddWithValue("@end", endUtc);
                            cmd.ExecuteNonQuery();
                        }
                        LoadAppointments();
                        ClearAppointmentFields();
                        MessageBox.Show("Appointment added successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding appointment: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void btnUpdateAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment to update.");
                return;
            }
            int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["appointmentId"].Value);
            int customerId = GetCustomerIdForAppointment(appointmentId);

            DateTime startLocal = DateTime.SpecifyKind(dtpStart.Value, DateTimeKind.Local); // Set Kind to Local
            DateTime endLocal = DateTime.SpecifyKind(dtpEnd.Value, DateTimeKind.Local); // Set Kind to Local

            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtType.Text))
            {
                MessageBox.Show("Please fill required fields: Title and Type.");
                return;
            }

            if (startLocal >= endLocal)
            {
                MessageBox.Show("Start time must be before end time.");
                return;
            }

            TimeZoneInfo estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime startEst = TimeZoneInfo.ConvertTime(startLocal, TimeZoneInfo.Local, estZone);
            DateTime endEst = TimeZoneInfo.ConvertTime(endLocal, TimeZoneInfo.Local, estZone);

            if (startEst.DayOfWeek == DayOfWeek.Saturday || startEst.DayOfWeek == DayOfWeek.Sunday ||
                startEst.Hour < 9 || (startEst.Hour == 17 && startEst.Minute > 0) ||
                endEst.DayOfWeek == DayOfWeek.Saturday || endEst.DayOfWeek == DayOfWeek.Sunday ||
                endEst.Hour < 9 || (endEst.Hour == 17 && endEst.Minute > 0))
            {
                MessageBox.Show("Appointments must be scheduled during business hours: 9:00 a.m. to 5:00 p.m. EST, Monday–Friday.");
                return;
            }

            DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, TimeZoneInfo.Local);
            DateTime endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, TimeZoneInfo.Local);

            if (IsOverlap(startUtc, endUtc, appointmentId))
            {
                MessageBox.Show("This appointment overlaps with an existing one for this user.");
                return;
            }

            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "UPDATE appointment SET customerId = @customerId, userId = @userId, title = @title, description = @description, " +
                                       "location = @location, contact = @contact, type = @type, url = @url, start = @start, end = @end, " +
                                       "lastUpdate = NOW(), lastUpdateBy = 'admin' WHERE appointmentId = @appointmentId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@appointmentId", appointmentId);
                            cmd.Parameters.AddWithValue("@customerId", customerId);
                            cmd.Parameters.AddWithValue("@userId", currentUserId);
                            cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@location", txtLocation.Text.Trim());
                            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                            cmd.Parameters.AddWithValue("@type", txtType.Text.Trim());
                            cmd.Parameters.AddWithValue("@url", txtUrl.Text.Trim());
                            cmd.Parameters.AddWithValue("@start", startUtc);
                            cmd.Parameters.AddWithValue("@end", endUtc);
                            cmd.ExecuteNonQuery();
                        }
                        LoadAppointments(); // Reload all appointments
                        ClearAppointmentFields();
                        MessageBox.Show("Appointment updated successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating appointment: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private int GetCustomerIdForAppointment(int appointmentId)
        {
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT customerId FROM appointment WHERE appointmentId = @appointmentId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@appointmentId", appointmentId);
                            object result = cmd.ExecuteScalar();
                            return result != null ? Convert.ToInt32(result) : 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error retrieving customer ID: " + ex.Message);
                        return 0;
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
            return 0;
        }

        private void btnDeleteAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment to delete.");
                return;
            }
            int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["appointmentId"].Value);
            if (MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection conn = DataService.GetConnection())
                {
                    if (conn != null)
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM appointment WHERE appointmentId = @appointmentId";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@appointmentId", appointmentId);
                                cmd.ExecuteNonQuery();
                            }
                            LoadAppointments(); // Reload all appointments
                            ClearAppointmentFields();
                            MessageBox.Show("Appointment deleted successfully!");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error deleting appointment: " + ex.Message);
                        }
                        finally
                        {
                            if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                        }
                    }
                }
            }
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                var row = dgvAppointments.SelectedRows[0];
                txtTitle.Text = row.Cells["title"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["description"].Value?.ToString() ?? "";
                txtLocation.Text = row.Cells["location"].Value?.ToString() ?? "";
                txtContact.Text = row.Cells["contact"].Value?.ToString() ?? "";
                txtType.Text = row.Cells["type"].Value?.ToString() ?? "";
                txtUrl.Text = row.Cells["url"].Value?.ToString() ?? "";
                if (row.Cells["start"].Value != null && DateTime.TryParse(row.Cells["start"].Value.ToString(), out DateTime start))
                    dtpStart.Value = start;
                if (row.Cells["end"].Value != null && DateTime.TryParse(row.Cells["end"].Value.ToString(), out DateTime end))
                    dtpEnd.Value = end;
            }
        }

        private void ClearCustomerFields()
        {
            txtCustomerName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
        }

        private void ClearAppointmentFields()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtLocation.Text = "";
            txtContact.Text = "";
            txtType.Text = "";
            txtUrl.Text = "";
            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now.AddHours(1);
        }

        private bool IsOverlap(DateTime startUtc, DateTime endUtc, int currentAppointmentId)
        {
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT COUNT(*) FROM appointment WHERE userId = @userId AND appointmentId != @currentAppointmentId " +
                                       "AND ((start < @endUtc AND end > @startUtc) OR (start = @startUtc AND end = @endUtc))";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", currentUserId);
                            cmd.Parameters.AddWithValue("@startUtc", startUtc);
                            cmd.Parameters.AddWithValue("@endUtc", endUtc);
                            cmd.Parameters.AddWithValue("@currentAppointmentId", currentAppointmentId);
                            int count = Convert.ToInt32(cmd.ExecuteScalar());
                            return count > 0; // True if overlap exists
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error checking for overlapping appointments: " + ex.Message);
                        return true; // Assume overlap on error to prevent saving
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
            return true; // Default to true if connection fails
        }

        private void CheckForUpcomingAppointments()
        {
            DateTime nowUtc = DateTime.UtcNow;
            DateTime futureUtc = nowUtc.AddMinutes(15);

            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT title, start FROM appointment WHERE userId = @userId AND start BETWEEN @nowUtc AND @futureUtc";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", currentUserId);
                            cmd.Parameters.AddWithValue("@nowUtc", nowUtc);
                            cmd.Parameters.AddWithValue("@futureUtc", futureUtc);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string title = reader["title"].ToString();
                                    DateTime start = reader.GetDateTime("start");
                                    TimeSpan timeUntil = start - nowUtc;
                                    MessageBox.Show($"Alert: Your appointment '{title}' starts in {timeUntil.TotalMinutes:F0} minutes at {start.ToLocalTime():MM/dd/yyyy hh:mm tt}!");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error checking upcoming appointments: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        private void AlertTimer_Tick(object sender, EventArgs e)
        {
            CheckForUpcomingAppointments(); // Reuse the check method
        }

        private void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            FilterAppointmentsByDate(e.Start.Date); // Filter appointments for the selected date
        }

        // Report buttons click events
        private void btnReport1_Click(object sender, EventArgs e)
        {
            var appointments = GetAllAppointments();
            var reportData = appointments
                .GroupBy(a => new { Month = a.Start.ToString("yyyy-MM"), a.Type })
                .Select(g => new { g.Key.Month, g.Key.Type, Count = g.Count() })
                .OrderBy(r => r.Month).ThenBy(r => r.Type);

            string reportText = "Number of Appointment Types by Month:\n\n";
            foreach (var item in reportData)
            {
                reportText += $"{item.Month} - {item.Type}: {item.Count}\n";
            }
            richTextBoxReports.Text = reportText;
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            var appointments = GetAllAppointments();
            var userNames = GetUserNames();

            var userSchedules = appointments
                .GroupBy(a => a.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    UserName = userNames.ContainsKey(g.Key) ? userNames[g.Key] : "Unknown",
                    Schedule = g.OrderBy(ap => ap.Start)
                                .Select(ap => $"{ap.Start.ToLocalTime():MM/dd/yyyy hh:mm tt} - {ap.End.ToLocalTime():hh:mm tt}: {ap.Title}")
                });

            string reportText = "Schedule for Each User:\n\n";
            foreach (var sch in userSchedules)
            {
                reportText += $"Schedule for {sch.UserName}:\n";
                foreach (var item in sch.Schedule)
                {
                    reportText += item + "\n";
                }
                reportText += "\n";
            }
            richTextBoxReports.Text = reportText;
        }

        private void btnReport3_Click(object sender, EventArgs e)
        {
            var appointments = GetAllAppointments();
            var customerNames = GetCustomerNames();

            var customerCounts = appointments
                .GroupBy(a => a.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    CustomerName = customerNames.ContainsKey(g.Key) ? customerNames[g.Key] : "Unknown",
                    Count = g.Count()
                })
                .OrderBy(c => c.CustomerName);

            string reportText = "Number of Appointments per Customer:\n\n";
            foreach (var item in customerCounts)
            {
                reportText += $"{item.CustomerName}: {item.Count} appointments\n";
            }
            richTextBoxReports.Text = reportText;
        }

        private List<Appointment> GetAllAppointments()
        {
            List<Appointment> list = new List<Appointment>();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT appointmentId, customerId, userId, title, description, location, contact, type, url, start, end FROM appointment";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    list.Add(new Appointment
                                    {
                                        AppointmentId = reader.GetInt32("appointmentId"),
                                        CustomerId = reader.GetInt32("customerId"),
                                        UserId = reader.GetInt32("userId"),
                                        Title = reader["title"].ToString(),
                                        Description = reader["description"].ToString(),
                                        Location = reader["location"].ToString(),
                                        Contact = reader["contact"].ToString(),
                                        Type = reader["type"].ToString(),
                                        Url = reader["url"].ToString(),
                                        Start = reader.GetDateTime("start"),
                                        End = reader.GetDateTime("end")
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading appointments for report: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
            return list;
        }

        private Dictionary<int, string> GetUserNames()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT userId, userName FROM user";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    dict.Add(reader.GetInt32("userId"), reader["userName"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading user names: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
            return dict;
        }

        private Dictionary<int, string> GetCustomerNames()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();
            using (MySqlConnection conn = DataService.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT customerId, customerName FROM customer";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    dict.Add(reader.GetInt32("customerId"), reader["customerName"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading customer names: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                    }
                }
            }
            return dict;
        }
    }

    internal class Appointment
    {
        public int AppointmentId { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Contact { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}