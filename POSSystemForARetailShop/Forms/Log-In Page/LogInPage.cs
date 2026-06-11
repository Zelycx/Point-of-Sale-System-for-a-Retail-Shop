using POSSystemForRetailShop.DTOs;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace POSSystemForRetailShop
{
    public partial class LogInPage : Form
    {
        public LogInPage()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0'; // Show password
            }
            else
            {
                textBox2.PasswordChar = '•'; // Hide password
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            // For staying logged in (future implementation)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.SelectedItem?.ToString()))
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            try
            {
                string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = "SELECT * FROM RSAccounts WHERE BINARY username = @username AND BINARY password = @password";

                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", textBox1.Text);
                        command.Parameters.AddWithValue("@password", textBox2.Text);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string accountRole = reader["role"].ToString();
                                string selectedRole = comboBox1.SelectedItem.ToString();

                                if (accountRole != selectedRole)
                                {
                                    MessageBox.Show($"Your account is for {accountRole}. You cannot log in as {selectedRole}.");
                                }
                                else
                                {
                                    UserSession.Username = textBox1.Text;
                                    UserSession.Role = accountRole;
                                    this.Hide();
                                    MainForm mainForm = new MainForm(); // Pass role
                                    mainForm.Show();
                                    MessageBox.Show("LogIn Successful");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("MySql Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to quit the program?",
                                                        "Confirm Exit",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
