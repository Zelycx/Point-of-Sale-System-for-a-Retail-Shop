using POSSystemForRetailShop.DTOs;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace POSSystemForRetailShop
{
    public partial class Switch : Form
    {
        public Switch()
        {
            if (Application.OpenForms["Switch"] != null)
            {
                Application.OpenForms["Switch"].Close();
            }

            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            comboBoxRole.SelectedIndex = 0; // Default selection
        }

        private void checkBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkBoxShowPass.Checked ? '\0' : '•';
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }

        private void btnSwitch_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string selectedRole = comboBoxRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT username, role FROM RSAccounts WHERE BINARY username = @username AND BINARY password = @password";

                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbRole = reader["role"].ToString();

                                if (dbRole != selectedRole)
                                {
                                    MessageBox.Show("Selected role does not match the registered role.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                // Store role in session
                                UserSession.Role = dbRole;
                                UserSession.Username = username;

                                MessageBox.Show("Account switched successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();

                                if (Application.OpenForms["MainForm"] != null)
                                {
                                    Application.OpenForms["MainForm"].Close();
                                }
                                // Navigate to main application
                                MainForm MainForm = new MainForm();
                                MainForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
