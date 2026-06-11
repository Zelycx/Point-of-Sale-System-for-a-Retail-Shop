using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // ✅ Correct MySQL namespace

namespace POSSystemForRetailShop
{
    public partial class AddProduct : Form
    {
        private string connectionString = "Server=localhost;Database=retailshop;Uid=root;Pwd=;";

        private void ProductNameTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Price_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadProductClasses()
        {
            CategorySelection.Items.Clear(); // Clear existing items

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
                                CategorySelection.Items.Add(reader["class"].ToString());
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

        private void CategorySelection_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public AddProduct()
        {
            if (Application.OpenForms["AddProduct"] != null)
            {
                Application.OpenForms["AddProduct"].Close();
            }
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            LoadProductClasses();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Close();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string productName = ProductNameTxt.Text.Trim();
            string priceText = Price.Text.Trim();
            string category = string.Empty;

            // ✅ Check for empty fields
            if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("All fields are required. Please fill in the Product Name and Price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Validate price (ensure it's a valid decimal)
            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Invalid price. Please enter a valid number greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Automatically choose category based on the button clicked
            if (NewCategory.Enabled) // Button 1 was clicked (New Category)
            {
                category = NewCategory.Text.Trim();
                if (string.IsNullOrEmpty(category))
                {
                    MessageBox.Show("Please enter a category name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (CategorySelection.Enabled) // Button 2 was clicked (Select Category)
            {
                if (CategorySelection.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a valid category.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                category = CategorySelection.SelectedItem?.ToString();
            }

            // ✅ Ensure category is not empty (double validation)
            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("The product class cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ Check if product already exists
                    string checkQuery = "SELECT COUNT(*) FROM Products WHERE productn = @productName";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@productName", productName);
                        int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existingCount > 0)
                        {
                            MessageBox.Show("This product already exists in the database.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // ✅ Insert into database
                    string insertQuery = "INSERT INTO Products (productn, productp, class, stocks) VALUES (@productName, @price, @category, 0)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@productName", productName);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@category", category);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ✅ Reset input fields
                ProductNameTxt.Clear();
                Price.Clear();
                CategorySelection.SelectedIndex = -1;
                NewCategory.Clear();
                NewCategory.Enabled = false;
                CategorySelection.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while adding product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Enable NewCategory textbox for creating a new category
            NewCategory.Enabled = true;
            NewCategory.Clear();

            // Disable and reset CategorySelection combobox
            CategorySelection.Enabled = false;
            CategorySelection.SelectedIndex = -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Enable CategorySelection combobox for choosing an existing category
            CategorySelection.Enabled = true;
            CategorySelection.SelectedIndex = 0;

            // Disable and clear NewCategory textbox
            NewCategory.Enabled = false;
            NewCategory.Clear();
        }

    }
}
