using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // Ensure MySQL.Data is installed

namespace POSSystemForRetailShop
{
    public partial class ManageStocks : Form
    {
        private string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
        private List<ListViewItem> originalItems = new List<ListViewItem>(); // Store original data

        public ManageStocks()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            LoadStocks();
        }

        private void LoadStocks()
        {
            try
            {
                listView1.Items.Clear();
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "SELECT id, productn, stocks FROM Products";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    con.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    originalItems.Clear(); // Clear previous stored items

                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string productn = reader.GetString("productn");
                        int stocks = reader.GetInt32("stocks");
                        string status = GetStockStatus(stocks);

                        ListViewItem item = new ListViewItem(id.ToString());
                        item.SubItems.Add(productn);
                        item.SubItems.Add(stocks.ToString());
                        item.SubItems.Add(status);

                        originalItems.Add((ListViewItem)item.Clone()); // Store for searching
                        listView1.Items.Add(item);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stocks: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetStockStatus(int stocks)
        {
            if (stocks == 0) return "Out of Stocks";
            else if (stocks <= 5) return "Low Stocks";
            else return "In Stocks";
        }

        private void UpdateStocks_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a product to update stock.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
                int newStock = (int)numericUpDown1.Value;

                if (newStock < 0)
                {
                    MessageBox.Show("Stock amount cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "UPDATE Products SET stocks = @newStock WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@newStock", newStock);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStocks(); // Refresh list

                        textBox1.Clear();
                        numericUpDown1.Value = 0;
                    }
                    else
                    {
                        MessageBox.Show("No records were updated. The product might have been deleted.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
                MainForm mainForm = new MainForm();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning to main form: " + ex.Message, "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.ToLower().Trim();
            listView1.Items.Clear();

            if (string.IsNullOrEmpty(searchText))
            {
                listView1.Items.AddRange(originalItems.ToArray()); // Reset to full list
                return;
            }

            var filteredItems = originalItems
                .Where(item => item.SubItems[0].Text.ToLower().Contains(searchText) ||
                               item.SubItems[1].Text.ToLower().Contains(searchText))
                .OrderByDescending(item => GetRelevance(item, searchText)) // Sort by relevance
                .ToList();

            listView1.Items.AddRange(filteredItems.ToArray());
        }

        // Relevance sorting function
        private int GetRelevance(ListViewItem item, string searchText)
        {
            string id = item.SubItems[0].Text.ToLower();
            string name = item.SubItems[1].Text.ToLower();

            if (id == searchText || name == searchText) return 2;  // Exact match
            if (id.StartsWith(searchText) || name.StartsWith(searchText)) return 1; // Starts with search term
            return 0; // Partial match
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a product to add stock.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
                int addedStock = (int)numericUpDown1.Value;

                if (addedStock <= 0)
                {
                    MessageBox.Show("Please enter a valid stock amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    // Get current stock from database
                    string getStockQuery = "SELECT stocks FROM Products WHERE id = @id";
                    MySqlCommand getStockCmd = new MySqlCommand(getStockQuery, con);
                    getStockCmd.Parameters.AddWithValue("@id", id);
                    int currentStock = Convert.ToInt32(getStockCmd.ExecuteScalar());

                    // Calculate new stock
                    int newStock = currentStock + addedStock;

                    // Update stock in database
                    string updateQuery = "UPDATE Products SET stocks = @newStock WHERE id = @id";
                    MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@newStock", newStock);
                    updateCmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Stock added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStocks(); // Refresh list

                        textBox1.Clear();
                        numericUpDown1.Value = 0;
                    }
                    else
                    {
                        MessageBox.Show("Stock update failed. The product might have been deleted.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a product to remove stock.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
                int subtractedStock = (int)numericUpDown1.Value;

                if (subtractedStock <= 0)
                {
                    MessageBox.Show("Please enter a valid stock amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    // Get current stock from database
                    string getStockQuery = "SELECT stocks FROM Products WHERE id = @id";
                    MySqlCommand getStockCmd = new MySqlCommand(getStockQuery, con);
                    getStockCmd.Parameters.AddWithValue("@id", id);
                    int currentStock = Convert.ToInt32(getStockCmd.ExecuteScalar());

                    // Check if subtraction is valid
                    if (currentStock < subtractedStock)
                    {
                        MessageBox.Show("Insufficient stock to subtract the requested amount.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Calculate new stock
                    int newStock = currentStock - subtractedStock;

                    // Update stock in database
                    string updateQuery = "UPDATE Products SET stocks = @newStock WHERE id = @id";
                    MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@newStock", newStock);
                    updateCmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Stock removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStocks(); // Refresh list

                        textBox1.Clear();
                        numericUpDown1.Value = 0;
                    }
                    else
                    {
                        MessageBox.Show("Stock update failed. The product might have been deleted.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
