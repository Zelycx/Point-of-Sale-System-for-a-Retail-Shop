using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace POSSystemForRetailShop
{
    public partial class StocksTAR : Form
    {
        public StocksTAR()
        {
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            dateTimePicker1.Visible = false;
            button5.Visible = false;
            panel12.Visible = false;
            panel14.Visible = false;
            LoadProductsCondition();
        }

        private void LoadProductsCondition()
        {
            // Update ListView columns for product stocks
            listView1.Columns.Clear();
            listView1.Columns.Add("Stocks Remaining", 150);
            listView1.Columns.Add("Product", 150);
            listView1.Columns.Add("Class", 150);
            listView1.Columns.Add("Stock Status", 150);
            listView1.Columns.Add("Price", 150);

            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string query = "SELECT stocks, productn, class, productp FROM products";

            int lowStockCount = 0;
            int outOfStockCount = 0;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();

                    listView1.Items.Clear();

                    while (reader.Read())
                    {
                        int stocksRemaining = reader.GetInt32("stocks");
                        string product = reader.GetString("productn");
                        string productClass = reader.GetString("class");
                        decimal price = reader.GetDecimal("productp");

                        // Determine stock status
                        string stockStatus = "In Stock";
                        if (stocksRemaining == 0)
                        {
                            stockStatus = "Out of Stock";
                            outOfStockCount++;
                        }
                        else if (stocksRemaining <= 5)
                        {
                            stockStatus = "Low Stock";
                            lowStockCount++;
                        }

                        // Create and populate the ListViewItem
                        ListViewItem item = new ListViewItem(stocksRemaining.ToString());
                        item.SubItems.Add(product);
                        item.SubItems.Add(productClass);
                        item.SubItems.Add(stockStatus);
                        item.SubItems.Add(price.ToString("C"));

                        listView1.Items.Add(item);

                        // Set color based on stock status (only for the "Stock Status" column)
                        if (stockStatus == "Out of Stock")
                            item.SubItems[3].ForeColor = Color.Red;
                        else if (stockStatus == "Low Stock")
                            item.SubItems[3].ForeColor = Color.Yellow;
                        else
                            item.SubItems[3].ForeColor = Color.Green;

                        // Set the rest of the text to white
                        foreach (ListViewItem.ListViewSubItem subItem in item.SubItems)
                        {
                            subItem.ForeColor = Color.White;
                        }
                    }

                    // Update low/out-of-stock counts in UI
                    textBox1.Text = lowStockCount.ToString();
                    textBox2.Text = outOfStockCount.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadProductsCondition();

            label2.Visible = true;
            label3.Visible = true;
            textBox1.Visible = true;
            textBox2.Visible = true;

            dateTimePicker1.Visible = false;
            button5.Visible = false;
            panel12.Visible = false;
            button2.Enabled = true;
            button1.Enabled = false;
            panel14.Visible = false;
        }

        private void UpdateSalesHistoryListView()
        {
            listView1.View = View.Details;
            listView1.Columns.Clear();
            listView1.Items.Clear();

            // Define columns including a new "Status" column
            listView1.Columns.Add("Quantity", 200);
            listView1.Columns.Add("Name", 200);
            listView1.Columns.Add("Price", 200);
            listView1.Columns.Add("Date", 200);
            listView1.Columns.Add("Status", 100);

            listView1.ForeColor = Color.White;

            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Include 'id' in your SELECT so we can store it in the Tag.
            string query = @"
                SELECT id, quantity, product, price, sale_date, status 
                FROM sales_history 
                WHERE DATE(sale_date) = @SaleDate
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SaleDate", selectedDate);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Retrieve the ID
                                int recordId = reader.GetInt32("id");
                                int quantity = reader.GetInt32("quantity");
                                string name = reader.GetString("product");
                                decimal price = reader.GetDecimal("price");
                                string status = reader.GetString("status");

                                string saleDate = reader["sale_date"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["sale_date"]).ToString("MM/dd/yyyy")
                                    : "N/A";

                                // Build ListViewItem
                                ListViewItem item = new ListViewItem(quantity.ToString());

                                // Store the record's ID in the Tag property
                                item.Tag = recordId;

                                // Add subitems
                                item.SubItems.Add(name);

                                // If Refunded, show "Refunded" for price
                                if (status.Equals("Refunded", StringComparison.OrdinalIgnoreCase))
                                    item.SubItems.Add("Refunded");
                                else
                                    item.SubItems.Add(price.ToString("C"));

                                item.SubItems.Add(saleDate);
                                item.SubItems.Add(status);

                                // Color refunded items gray
                                if (status.Equals("Refunded", StringComparison.OrdinalIgnoreCase))
                                {
                                    item.ForeColor = Color.Red;
                                    foreach (ListViewItem.ListViewSubItem subItem in item.SubItems)
                                    {
                                        subItem.ForeColor = Color.DeepPink;
                                    }
                                }
                                else
                                {
                                    item.ForeColor = Color.White;
                                    foreach (ListViewItem.ListViewSubItem subItem in item.SubItems)
                                    {
                                        subItem.ForeColor = Color.White;
                                    }
                                }

                                listView1.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales history: " + ex.Message);
            }

            // Then refresh your summaries...
            ShowAverageWeeklySalesForSelectedMonth();
            ShowTotalSalesForSelectedDate();
            ShowWeeklySalesForSelectedDate();
            ShowMonthlySalesForSelectedDate();
            ShowAverageMonthlySalesForSelectedYear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Update sales history view and summaries
            ShowAverageWeeklySalesForSelectedMonth();
            ShowWeeklySalesForSelectedDate();
            UpdateSalesHistoryListView();
            ShowTotalSalesForSelectedDate();
            ShowMonthlySalesForSelectedDate();
            ShowAverageMonthlySalesForSelectedYear();

            // Toggle visibility of controls
            label2.Visible = false;
            label3.Visible = false;
            textBox1.Visible = false;
            textBox2.Visible = false;

            dateTimePicker1.Visible = true;
            button5.Visible = true;
            button1.Enabled = true;
            button2.Enabled = false;
            panel12.Visible = true;
            panel14.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm AdminPage = new MainForm();
            AdminPage.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            ManageStocks manageStocks = new ManageStocks();
            manageStocks.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateSalesHistoryListView();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            // Optional painting logic here
        }

        private void ShowTotalSalesForSelectedDate()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Removed multiplication. Sum price directly.
            string query = @"
                SELECT SUM(price) AS TotalSales
                FROM sales_history
                WHERE DATE(sale_date) = @SaleDate
                  AND status <> 'Refunded';
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SaleDate", selectedDate);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal totalSales = Convert.ToDecimal(result);
                            textBox4.Text = totalSales.ToString("C");
                        }
                        else
                        {
                            textBox4.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating total sales: " + ex.Message);
            }
        }

        private void ShowWeeklySalesForSelectedDate()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Removed multiplication. Sum price directly.
            string query = @"
                SELECT SUM(price) AS WeeklySales
                FROM sales_history
                WHERE YEARWEEK(sale_date, 1) = YEARWEEK(@SelectedDate, 1)
                  AND status <> 'Refunded';
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SelectedDate", selectedDate);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal weeklySales = Convert.ToDecimal(result);
                            textBox6.Text = weeklySales.ToString("C");
                        }
                        else
                        {
                            textBox6.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating weekly sales: " + ex.Message);
            }
        }

        private void ShowMonthlySalesForSelectedDate()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Removed multiplication. Sum price directly.
            string query = @"
                SELECT SUM(price) AS MonthlySales
                FROM sales_history
                WHERE YEAR(sale_date) = YEAR(@SelectedDate)
                  AND MONTH(sale_date) = MONTH(@SelectedDate)
                  AND status <> 'Refunded';
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SelectedDate", selectedDate);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal monthlySales = Convert.ToDecimal(result);
                            textBox7.Text = monthlySales.ToString("C");
                        }
                        else
                        {
                            textBox7.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating monthly sales: " + ex.Message);
            }
        }

        private void ShowAverageWeeklySalesForSelectedMonth()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Removed multiplication in the subquery.
            string query = @"
                SELECT AVG(WeeklyTotal) AS AvgWeeklySales FROM (
                    SELECT YEARWEEK(sale_date, 1) AS week, SUM(price) AS WeeklyTotal
                    FROM sales_history
                    WHERE YEAR(sale_date) = YEAR(@SelectedDate)
                      AND MONTH(sale_date) = MONTH(@SelectedDate)
                      AND status <> 'Refunded'
                    GROUP BY YEARWEEK(sale_date, 1)
                ) AS WeeklySales;
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SelectedDate", selectedDate);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal avgWeeklySales = Convert.ToDecimal(result);
                            textBox5.Text = avgWeeklySales.ToString("C");
                        }
                        else
                        {
                            textBox5.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating average weekly sales: " + ex.Message);
            }
        }

        private void ShowAverageMonthlySalesForSelectedYear()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Removed multiplication in the subquery.
            string query = @"
                SELECT AVG(MonthlyTotal) AS AvgMonthlySales FROM (
                    SELECT MONTH(sale_date) AS Month, SUM(price) AS MonthlyTotal
                    FROM sales_history
                    WHERE YEAR(sale_date) = YEAR(@SelectedDate)
                      AND status <> 'Refunded'
                    GROUP BY MONTH(sale_date)
                ) AS MonthlySales;
            ";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SelectedDate", selectedDate);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal avgMonthlySales = Convert.ToDecimal(result);
                            textBox3.Text = avgMonthlySales.ToString("C");
                        }
                        else
                        {
                            textBox3.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating average monthly sales: " + ex.Message);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            UpdateSalesHistoryListView();
            ShowTotalSalesForSelectedDate();
            ShowWeeklySalesForSelectedDate();
            ShowMonthlySalesForSelectedDate();
            ShowAverageWeeklySalesForSelectedMonth();
            ShowAverageMonthlySalesForSelectedYear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // This button marks the selected sales history item as Refunded.
            if (listView1.SelectedItems.Count > 0)
            {
                // Prompt the user for confirmation.
                DialogResult confirm = MessageBox.Show("Are you sure you want to mark the selected item as Refunded?",
                    "Confirm Refund", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    // Retrieve the unique id from the Tag property.
                    int id = Convert.ToInt32(listView1.SelectedItems[0].Tag);
                    string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
                    string query = "UPDATE sales_history SET status = 'Refunded' WHERE id = @id";

                    try
                    {
                        using (MySqlConnection connection = new MySqlConnection(connectionString))
                        {
                            connection.Open();
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@id", id);
                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Item marked as Refunded.");
                                    UpdateSalesHistoryListView();
                                }
                                else
                                {
                                    MessageBox.Show("Item not found or update failed.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating record: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an item from the list.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Let user select where to save the PDF
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                sfd.FileName = "Report.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Create a new PDF document
                    Document document = new Document();
                    try
                    {
                        PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(sfd.FileName, FileMode.Create));
                        document.Open();

                        // Add a title to the document
                        Paragraph title = new Paragraph("Report")
                        {
                            Alignment = Element.ALIGN_CENTER,
                            SpacingAfter = 20f
                        };
                        document.Add(title);

                        // Create a PDF table with the same number of columns as the ListView
                        PdfPTable pdfTable = new PdfPTable(listView1.Columns.Count)
                        {
                            WidthPercentage = 100
                        };

                        // Add header cells from the ListView column headers
                        foreach (ColumnHeader header in listView1.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(header.Text))
                            {
                                BackgroundColor = new BaseColor(200, 200, 200)
                            };
                            pdfTable.AddCell(cell);
                        }

                        // Add data rows from the ListView items
                        foreach (ListViewItem item in listView1.Items)
                        {
                            foreach (ListViewItem.ListViewSubItem subItem in item.SubItems)
                            {
                                pdfTable.AddCell(new Phrase(subItem.Text));
                            }
                        }

                        // Add the table to the document
                        document.Add(pdfTable);

                        // Prepare summary paragraph
                        Paragraph summary = new Paragraph
                        {
                            SpacingBefore = 20f
                        };

                        // Determine which view is active:
                        // If the stock condition view is active (textBox1 visible),
                        // then append the low stocks and out-of-stock counts.
                        if (textBox1.Visible)
                        {
                            summary.Add("Low Stocks: " + textBox1.Text + "\n");
                            summary.Add("Out of Stocks: " + textBox2.Text + "\n");
                        }
                        // Otherwise, assume it is the history view and add the sales summary.
                        else
                        {
                            summary.Add("Current Day Sales: " + textBox4.Text + "\n");
                            summary.Add("Current Week Sales: " + textBox6.Text + "\n");
                            summary.Add("Current Month Sales: " + textBox7.Text + "\n");
                            summary.Add("Weekly Sales: " + textBox5.Text + "\n");
                            summary.Add("Monthly Sales: " + textBox3.Text + "\n");
                        }

                        // Add the summary to the document
                        document.Add(summary);

                        MessageBox.Show("PDF generated successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error generating PDF: " + ex.Message);
                    }
                    finally
                    {
                        document.Close();
                    }
                }
            }
        }
    }
}
