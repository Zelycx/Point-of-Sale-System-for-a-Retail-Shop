using iText.Layout.Properties;
using System;
using System.IO;
using System.Windows.Forms;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Data;
using System.Reflection.Metadata;
using System.Windows.Forms;
using iText.IO.Font.Constants;
using MySql.Data.MySqlClient;
using iText.Barcodes;
using iText.Layout.Element;
using iText.Kernel.Pdf;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Barcodes;
using WF = System.Windows.Forms;
using iText.Layout.Properties;
using POSSystemForRetailShop.DTOs;



namespace POSSystemForRetailShop
{
    public partial class MainForm : Form
    {
        private string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
        public MainForm()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            LoadProductClasses();
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            LoadDataToListView();
            if (UserSession.Role == "Member")
            {
                toolStripMenuItem5.Visible = false;
                toolStripMenuItem11.Visible = false;
            }
            else
            {
                toolStripMenuItem5.Visible = true;
                toolStripMenuItem11.Visible = true;
            }
        }
        private void UpdateTotal()
        {
            decimal total = 0;

            foreach (ListViewItem item in listView1.Items)
            {
                decimal price = decimal.Parse(item.SubItems[2].Text);
                total += price;
            }

            textBox4.Text = total.ToString("F2"); 
        }
        private void cb_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to cancel the transaction and return all items to stock?",
                                                        "Confirm Cancellation",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem item in listView1.Items)
                    {
                        int quantity = int.Parse(item.SubItems[0].Text); // Get quantity
                        string productName = item.SubItems[1].Text; // Get product name

                        // Update stock in the database
                        string query = "UPDATE Products SET stocks = stocks + @StockToAdd WHERE productn = @ProductName";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StockToAdd", quantity);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                listView1.Items.Clear();
                UpdateTotal();
                CalculateExchange();
            }
            else
            {
                MessageBox.Show("Transaction cancellation aborted. Please refresh the list view to update the items.");
            }
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want Log out?",
                                                        "Confirm Cancellation",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem item in listView1.Items)
                    {
                        int quantity = int.Parse(item.SubItems[0].Text); // Get quantity
                        string productName = item.SubItems[1].Text; // Get product name

                        // Update stock in the database
                        string query = "UPDATE Products SET stocks = stocks + @StockToAdd WHERE productn = @ProductName";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StockToAdd", quantity);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                listView1.Items.Clear();
                UpdateTotal();
                CalculateExchange();

                LogInPage logInPage = new LogInPage();
                logInPage.Show();
                this.Dispose();
                MessageBox.Show("Log Out Successfully");
            }
        }
        private void LoadDataToListView()
        {
            listView2.Items.Clear(); // Clear existing items

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT id, productn, productp FROM Products WHERE stocks > 0 ORDER BY productn ASC"; // Sort alphabetically

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["id"].ToString()); // ID column
                                item.SubItems.Add(reader["productn"].ToString()); // Name column
                                item.SubItems.Add(reader["productp"].ToString()); // Price column

                                listView2.Items.Add(item); // Add to ListView2
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void button20_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item from the list.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection("Server=localhost; Database=retailshop; Uid=root; Pwd=;"))
            {
                conn.Open();

                foreach (ListViewItem selectedItem in listView2.SelectedItems)
                {
                    string productName = selectedItem.SubItems[1].Text; // Product Name
                    string productPrice = selectedItem.SubItems[2].Text; // Product Price
                    int quantity = (int)numericUpDown1.Value; // Get quantity from numericUpDown1

                    if (quantity <= 0)
                    {
                        MessageBox.Show("Please enter a valid quantity greater than 0.");
                        continue;
                    }

                    // Get stock from the database
                    int stock = 0;
                    string stockQuery = "SELECT stocks FROM Products WHERE productn = @ProductName";
                    using (MySqlCommand cmdStock = new MySqlCommand(stockQuery, conn))
                    {
                        cmdStock.Parameters.AddWithValue("@ProductName", productName);
                        object result = cmdStock.ExecuteScalar();
                        if (result != null)
                        {
                            stock = Convert.ToInt32(result);
                        }
                    }

                    if (quantity > stock)
                    {
                        MessageBox.Show($"Not enough stock for {productName}. Available: {stock}");
                        continue;
                    }

                    bool productExists = false;
                    decimal unitPrice = decimal.Parse(productPrice);

                    // Update listView1 (Cart)
                    foreach (ListViewItem item in listView1.Items)
                    {
                        if (item.SubItems[1].Text == productName) // Compare product names
                        {
                            int currentQuantity = int.Parse(item.SubItems[0].Text);
                            int newQuantity = currentQuantity + quantity;
                            item.SubItems[0].Text = newQuantity.ToString(); // Update quantity

                            decimal newTotalPrice = unitPrice * newQuantity;
                            item.SubItems[2].Text = newTotalPrice.ToString("0.00"); // Update total price

                            productExists = true;
                            break;
                        }
                    }

                    if (!productExists)
                    {
                        ListViewItem newItem = new ListViewItem(quantity.ToString()); // Quantity
                        newItem.SubItems.Add(productName); // Product Name
                        newItem.SubItems.Add((unitPrice * quantity).ToString("0.00")); // Total Price
                        listView1.Items.Add(newItem);
                    }

                    // Subtract stock
                    int newStock = stock - quantity;

                    // Update database
                    string updateQuery = "UPDATE Products SET stocks = @NewStock WHERE productn = @ProductName";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewStock", newStock);
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.ExecuteNonQuery();
                    }

                    // Update listView2 stock (if stock column is available)
                    if (newStock == 0)
                    {
                        listView2.Items.Remove(selectedItem); // Remove from ListView2 if stock is 0
                    }
                }
            }

            UpdateTotal();
            CalculateExchange();
        }
        private void button21_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to remove the selected item(s)?",
                                                        "Confirm Removal",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem selectedItem in listView1.SelectedItems)
                    {
                        int currentQuantity = int.Parse(selectedItem.SubItems[0].Text); // Get current quantity
                        int removeQuantity = (int)numericUpDown1.Value; // Get quantity to remove
                        string productName = selectedItem.SubItems[1].Text; // Get product name

                        if (removeQuantity <= 0)
                        {
                            MessageBox.Show("Please enter a valid quantity greater than 0.");
                            return;
                        }

                        if (removeQuantity >= currentQuantity)
                        {
                            listView1.Items.Remove(selectedItem); // Remove the item completely
                        }
                        else
                        {
                            int newQuantity = currentQuantity - removeQuantity;
                            selectedItem.SubItems[0].Text = newQuantity.ToString(); // Update quantity
                        }

                        // Update stock in database
                        string query = "UPDATE Products SET stocks = stocks + @StockToAdd WHERE productn = @ProductName";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StockToAdd", removeQuantity);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                UpdateTotal();
                CalculateExchange();
            }
            else
            {
                MessageBox.Show("Item removal canceled. Please refresh the list view to update the items.");
            }
        }

        private void fb_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.Items.Count == 0)
                {
                    MessageBox.Show("No items in the list. Please add items before proceeding.",
                                    "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please enter the payment amount.",
                                    "Missing Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(textBox2.Text, out double payment))
                {
                    MessageBox.Show("Invalid payment amount. Please enter a valid number.",
                                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double totalPrice = 0;
                foreach (ListViewItem item in listView1.Items)
                {
                    if (double.TryParse(item.SubItems[2].Text, out double price))
                    {
                        totalPrice += price;
                    }
                }

                if (payment < totalPrice)
                {
                    double missingAmount = totalPrice - payment;
                    MessageBox.Show($"Payment is insufficient. You need ₱{missingAmount:F2} more.",
                                    "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double exchange = payment - totalPrice;
                textBox3.Text = exchange.ToString("F2");

                string filePath = @"C:\Receipts\receipt_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                using (PdfWriter writer = new PdfWriter(filePath))
                using (PdfDocument pdf = new PdfDocument(writer))
                {
                    // Set custom page size for a thinner PDF (width: 300 points, height: 842 points)
                    pdf.SetDefaultPageSize(new iText.Kernel.Geom.PageSize(300, 842));

                    using (iText.Layout.Document document = new iText.Layout.Document(pdf))
                    {
                        PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                        PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                        PdfFont italicFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);

                        // Header Section
                        document.Add(new Paragraph("Slime Basket \n")
                            .SetFont(boldFont)
                            .SetFontSize(25)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        document.Add(new Paragraph("\"Your All Around Retail Shop!\"")
                            .SetFont(italicFont)
                            .SetFontSize(10)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        document.Add(new Paragraph("-------------------------------------------------------")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        document.Add(new Paragraph("\nBlk 33 lot 11, Southville 3A, San Antonio, San Pedro, Laguna, 4023\n\n")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        document.Add(new Paragraph("-------------------------------------------------------")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        // Purchased Items Section
                        document.Add(new Paragraph("\nPurchased Items\n")
                            .SetFont(boldFont)
                            .SetFontSize(14)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT));

                        // Create a table with three columns and remove cell borders.
                        Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 2 }))
                            .UseAllAvailableWidth();

                        // Header cells (no borders)
                        table.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Qty").SetFont(boldFont))
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        table.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Product").SetFont(boldFont))
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        table.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Price").SetFont(boldFont))
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                        // Item rows (no borders)
                        foreach (ListViewItem item in listView1.Items)
                        {
                            string quantity = item.SubItems[0].Text;
                            string productName = item.SubItems[1].Text;
                            string price = item.SubItems[2].Text;

                            table.AddCell(new Cell()
                                .Add(new Paragraph(quantity).SetFont(regularFont))
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                            table.AddCell(new Cell()
                                .Add(new Paragraph(productName).SetFont(regularFont))
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                            table.AddCell(new Cell()
                                .Add(new Paragraph("₱" + price).SetFont(regularFont))
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        }

                        document.Add(table);
                        document.Add(new Paragraph("\n").SetFontSize(10));

                        // Totals Section
                        document.Add(new Paragraph("Total: ₱" + totalPrice)
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT));
                        document.Add(new Paragraph("Payment: ₱" + payment)
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT));
                        document.Add(new Paragraph("Exchange: ₱" + exchange)
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT));

                        // Footer Section
                        document.Add(new Paragraph("-------------------------------------------------------")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                        document.Add(new Paragraph("\nThis serves as your official receipt. For inquiries, please call 09*********. Happy shopping!\n\n")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                        document.Add(new Paragraph("-------------------------------------------------------")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                        document.Add(new Paragraph("\nThank you for buying in our store!\nHope to see you again!")
                            .SetFont(boldFont)
                            .SetFontSize(12)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                    }
                }

                MessageBox.Show("Receipt generated successfully!\nSaved at: " + filePath,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = filePath,
                    UseShellExecute = true
                });

                // Update sales history in the database.
                string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    foreach (ListViewItem item in listView1.Items)
                    {
                        string productName = item.SubItems[1].Text;
                        int quantity = int.Parse(item.SubItems[0].Text);
                        decimal price = Convert.ToDecimal(item.SubItems[2].Text);

                        string insertQuery = "INSERT INTO sales_history (quantity, product, price, sale_date) " +
                                             "VALUES (@quantity, @product, @price, @sale_date)";
                        MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@quantity", quantity);
                        insertCmd.Parameters.AddWithValue("@product", productName);
                        insertCmd.Parameters.AddWithValue("@price", price);
                        insertCmd.Parameters.AddWithValue("@sale_date", DateTime.Now);

                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sales history updated successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listView1.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void n1_Click(object sender, EventArgs e)
        {
            textBox2.Text += "1";  // Append '1' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n2_Click(object sender, EventArgs e)
        {
            textBox2.Text += "2";  // Append '2' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n3_Click(object sender, EventArgs e)
        {
            textBox2.Text += "3";  // Append '3' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n4_Click(object sender, EventArgs e)
        {
            textBox2.Text += "4";  // Append '4' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n5_Click(object sender, EventArgs e)
        {
            textBox2.Text += "5";  // Append '5' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n6_Click(object sender, EventArgs e)
        {
            textBox2.Text += "6";  // Append '6' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n7_Click(object sender, EventArgs e)
        {
            textBox2.Text += "7";  // Append '7' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n8_Click(object sender, EventArgs e)
        {
            textBox2.Text += "8";  // Append '8' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n9_Click(object sender, EventArgs e)
        {
            textBox2.Text += "9";  // Append '9' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void nb_Click(object sender, EventArgs e)
        {
            textBox2.Text += ".";  // Append '.' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n0_Click(object sender, EventArgs e)
        {
            textBox2.Text += "0";  // Append '0' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void n00_Click(object sender, EventArgs e)
        {
            textBox2.Text += "00";  // Append '00' to the text in textBox2
            CalculateExchange();    // Recalculate exchange after each button press
        }
        private void rb_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length > 0)
            {
                textBox2.Text = textBox2.Text.Substring(0, textBox2.Text.Length - 1);  // Removes the last character
                CalculateExchange();  // Recalculate exchange after backspace
            }
        }
        private void CalculateExchange()
        {
            // Check if both textBox2 (customer's payment) and textBox4 (total price) have values
            if (!string.IsNullOrEmpty(textBox2.Text) && !string.IsNullOrEmpty(textBox4.Text))
            {
                // Check if both textBox2 and textBox4 contain valid numbers
                if (decimal.TryParse(textBox2.Text, out decimal customerPayment) &&
                    decimal.TryParse(textBox4.Text, out decimal totalPrice))
                {
                    // Perform the exchange calculation (change = payment - total price)
                    decimal exchangeAmount = customerPayment - totalPrice;

                    // If the exchangeAmount is negative, show an error message
                    if (exchangeAmount < 0)
                    {
                        textBox3.Text = "Insufficient Payment";
                    }
                    else
                    {
                        // Display the exchange (change) in textBox3
                        textBox3.Text = exchangeAmount.ToString("F2");  // Display result with 2 decimal places
                    }
                }
                else
                {
                    // Show error message if either textBox2 or textBox4 does not contain valid numbers
                    MessageBox.Show("Please enter the costumer's payment");
                }
            }
            else
            {
                // nothing will happen
            }
        }
        private void AllClearButton_Click(object sender, EventArgs e)
        {
            textBox2.Clear(); // Clears all text inside textBox2
            CalculateExchange(); // call CalculateExchange to update the exchange value (if needed)
        }
        private void ST_Click(object sender, EventArgs e)
        {
            this.Hide();
            StocksTAR stocksTAR = new StocksTAR();
            stocksTAR.Show();
        }
        private void MS_Click(object sender, EventArgs e)
        {
            this.Close();
            ManageStocks manageStocks = new ManageStocks();
            manageStocks.Show();
        }
        private int GetProductStock(string productId)
        {
            int stock = 1; // Default minimum stock

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT stocks FROM products WHERE id = @productId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@productId", productId);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            stock = Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching stock: " + ex.Message);
                }
            }
            return stock;
        }
        private void listView2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 1)
            {
                string productId = listView2.SelectedItems[0].SubItems[0].Text; // Get product ID (Column 1)
                int stock = GetProductStock(productId); // Fetch stock from DB

                numericUpDown1.Enabled = true;
                numericUpDown1.Minimum = 1;
                numericUpDown1.Maximum = stock;
            }
            else
            {
                numericUpDown1.Enabled = false;
                numericUpDown1.Value = 1;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = textBox1.Text.Trim();
            LoadFilteredProducts(searchQuery);
        }
        private void LoadFilteredProducts(string searchQuery)
        {
            listView2.Items.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, productn, productp FROM products " +
                                   "WHERE productn LIKE @search OR id LIKE @id " +
                                   "ORDER BY " +
                                   "CASE " +
                                   "WHEN productn = @exact OR id = @exact THEN 1 " +
                                   "WHEN productn LIKE @start THEN 2 " +
                                   "WHEN productn LIKE @any THEN 3 " +
                                   "ELSE 4 END, productn ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchQuery + "%");
                        cmd.Parameters.AddWithValue("@id", "%" + searchQuery + "%");
                        cmd.Parameters.AddWithValue("@exact", searchQuery);
                        cmd.Parameters.AddWithValue("@start", searchQuery + "%");
                        cmd.Parameters.AddWithValue("@any", "%" + searchQuery + "%");

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["id"].ToString());
                                item.SubItems.Add(reader["productn"].ToString());
                                item.SubItems.Add(reader["productp"].ToString());

                                listView2.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching products: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string text = textBox2.Text;

            if (text.Contains("."))
            {
                string[] parts = text.Split('.');

                if (parts.Length > 1 && parts[1].Length > 2)
                {
                    textBox2.Text = parts[0] + "." + parts[1].Substring(0, 2);
                    textBox2.SelectionStart = textBox2.Text.Length;
                }
            }

            CalculateExchange();
        }
        private void switchAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                foreach (ListViewItem item in listView1.Items)
                {
                    int quantity = int.Parse(item.SubItems[0].Text); // Get quantity
                    string productName = item.SubItems[1].Text; // Get product name

                    // Update stock in the database
                    string query = "UPDATE Products SET stocks = stocks + @StockToAdd WHERE productn = @ProductName";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StockToAdd", quantity);
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            listView1.Items.Clear();
            UpdateTotal();
            CalculateExchange();

            this.Close();
            Switch Switch = new Switch();
            Switch.Show();
        }
        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            this.Close();
            AddProduct addProduct = new AddProduct();
            addProduct.Show();
        }
        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            this.Close();
            EditProductss editProduct = new EditProductss();
            editProduct.Show();
        }
        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            this.Close();
            DeleteProduct deleteProduct = new DeleteProduct();
            deleteProduct.Show();
        }
        private void LoadProductClasses()
        {
            comboBox1.Items.Clear(); // Clear existing items
            comboBox1.Items.Add("All"); // Add "All" option to the comboBox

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
                                comboBox1.Items.Add(reader["class"].ToString()); // Add product classes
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
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedClass = comboBox1.SelectedItem.ToString();

                // Check if "All" is selected
                if (selectedClass == "All")
                {
                    LoadDataToListView(); // Load all products if "All" is selected
                }
                else
                {
                    LoadProductsByClass(selectedClass); // Load products by the selected class
                }
            }
        }
        private void LoadProductsByClass(string productClass)
        {
            listView2.Items.Clear(); // Clear previous items

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, productn, productp FROM Products WHERE class = @Class AND stocks > 0 ORDER BY productn ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Class", productClass);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["id"].ToString());
                                item.SubItems.Add(reader["productn"].ToString());
                                item.SubItems.Add(reader["productp"].ToString());

                                listView2.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedClass = comboBox1.SelectedItem.ToString();
                if (selectedClass == "All")
                {
                    LoadDataToListView(); // Load all products if "All" is selected
                }
                else
                {
                    LoadProductsByClass(selectedClass); // Load products by class
                }
            }
            else
            {
                MessageBox.Show("Please select a product class first.");
            }
        }

        private void GenerateBarCode_Click(object sender, EventArgs e)
        {
            this.Close();
            BarCodeGenerator barCodeGenerator = new BarCodeGenerator();
            barCodeGenerator.Show();
        }
    }
}
