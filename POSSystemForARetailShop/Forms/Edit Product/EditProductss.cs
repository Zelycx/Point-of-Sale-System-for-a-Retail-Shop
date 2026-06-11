using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace POSSystemForRetailShop
{

    public partial class EditProductss : Form
    {
        private string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
        public EditProductss()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            LoadProducts();
            textBox2.KeyPress += TextBox2_KeyPress; // Restrict input
            textBox2.TextChanged += TextBox2_TextChanged; // Enforce length limit
            LoadProductClasses();
            comboBox1.SelectedIndex = 0;
        }

        private void TextBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block non-numeric input
            }
        }

        private void TextBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text.Length > 2)
            {
                textBox2.Text = textBox2.Text.Substring(0, 3); // Trim excess input
                textBox2.SelectionStart = textBox2.Text.Length; // Maintain cursor position
            }
        }

        private void LoadProducts()
        {
            listView1.Items.Clear(); // Clear previous items
            listView1.View = View.Details; // Ensure details view is set

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT productn, productp, class FROM Products ORDER BY productn ASC"; // Fetch product name, price, and class

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["productn"].ToString()); // Index 0 - Product Name
                            item.SubItems.Add(reader["productp"].ToString()); // Index 1 - Product Price
                            item.SubItems.Add(reader["class"].ToString()); // Index 2 - Product Class
                            listView1.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) // Ensure an item is selected
            {
                ListViewItem selectedItem = listView1.SelectedItems[0]; // Get selected row

                textBox1.Text = selectedItem.SubItems[0].Text; // Index 0 to TextBox1
                textBox2.Text = selectedItem.SubItems[1].Text; // Index 1 to TextBox2
                comboBox1.Text = selectedItem.SubItems[2].Text; // Index 2 to ComboBox1
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }

        private void UpdateBttn_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem selectedItem = listView1.SelectedItems[0];
            string oldProductName = selectedItem.SubItems[0].Text.Trim(); // Current product name

            string newProductName = textBox1.Text.Trim();
            string newPrice = textBox2.Text.Trim();
            string newClass = comboBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(newProductName) || string.IsNullOrWhiteSpace(newPrice) || string.IsNullOrWhiteSpace(newClass))
            {
                MessageBox.Show("All fields must be filled out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(newPrice, out int price) || price < 0 || price > 999)
            {
                MessageBox.Show("Price must be a number between 0 and 99.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Products WHERE productn = @newProductName AND productn <> @oldProductName";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@newProductName", newProductName);
                        checkCmd.Parameters.AddWithValue("@oldProductName", oldProductName);

                        int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existingCount > 0)
                        {
                            MessageBox.Show("Product name already exists. Please choose a different name.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = "UPDATE Products SET productn = @newProductName, productp = @newPrice, class = @newClass WHERE productn = @oldProductName";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@newProductName", newProductName);
                        cmd.Parameters.AddWithValue("@newPrice", newPrice);
                        cmd.Parameters.AddWithValue("@newClass", newClass);
                        cmd.Parameters.AddWithValue("@oldProductName", oldProductName);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            selectedItem.SubItems[0].Text = newProductName;
                            selectedItem.SubItems[1].Text = newPrice;
                            selectedItem.SubItems[2].Text = newClass;
                        }
                        else
                        {
                            MessageBox.Show("No product was updated. Ensure the product exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void LoadProductClasses()
        {
            comboBox1.Items.Clear(); // Clear existing items

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT class FROM Products"; // Assuming 'class' is the category column

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                comboBox1.Items.Add(reader["class"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product classes: " + ex.Message);
                }
            }
        }


        private void BackButton_Click_1(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox3.Text.Trim().ToLower();
            listView1.Items.Clear(); // Clear current items

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT productn, productp, class FROM Products WHERE LOWER(productn) LIKE @searchText ORDER BY productn ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["productn"].ToString());
                                item.SubItems.Add(reader["productp"].ToString());
                                item.SubItems.Add(reader["class"].ToString());
                                listView1.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
