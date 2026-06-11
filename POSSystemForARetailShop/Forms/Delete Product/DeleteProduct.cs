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

namespace POSSystemForRetailShop
{
    public partial class DeleteProduct : Form
    {
        private string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
        public DeleteProduct()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            listView1.Items.Clear(); // Clear previous items
            listView1.View = View.Details; // Ensure it's in Details View

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, productn, productp, class FROM Products ORDER BY productn ASC"; // Sort by Name

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create a new ListView item with ID as the first column
                            ListViewItem item = new ListViewItem(reader["id"].ToString()); // Index 0 - Product ID
                            item.SubItems.Add(reader["productn"].ToString()); // Index 1 - Product Name
                            item.SubItems.Add(reader["productp"].ToString()); // Index 2 - Product Price
                            item.SubItems.Add(reader["class"].ToString()); // Index 3 - Product Class

                            listView1.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected item
            ListViewItem selectedItem = listView1.SelectedItems[0];
            string productId = selectedItem.SubItems[0].Text; // Product ID (Index 0)
            string productName = selectedItem.SubItems[1].Text; // Product Name (Index 1)

            // Confirm deletion
            DialogResult dialogResult = MessageBox.Show($"Are you sure you want to delete '{productName}'?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            // Database connection
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Products WHERE id = @productId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@productId", productId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            listView1.Items.Remove(selectedItem); // Remove from ListView1
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete the product. It may no longer exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim().ToLower(); // Get the search text and convert to lowercase
            listView1.Items.Clear(); // Clear current list

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // Update the query to filter by product name (case-insensitive)
                    string query = "SELECT id, productn, productp, class FROM Products WHERE LOWER(productn) LIKE @searchText ORDER BY productn ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["id"].ToString()); // Index 0 - Product ID
                                item.SubItems.Add(reader["productn"].ToString()); // Index 1 - Product Name
                                item.SubItems.Add(reader["productp"].ToString()); // Index 2 - Product Price
                                item.SubItems.Add(reader["class"].ToString()); // Index 3 - Product Class

                                listView1.Items.Add(item); // Add the item to the ListView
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
