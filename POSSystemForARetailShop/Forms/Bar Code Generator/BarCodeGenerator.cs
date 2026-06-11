using iText.Barcodes.Qrcode;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.Rendering;
using System.Drawing;
using System.Drawing.Imaging;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics; // For ProcessStartInfo

namespace POSSystemForRetailShop
{
    public partial class BarCodeGenerator : Form
    {
        public BarCodeGenerator()
        {

            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            PopulateListView();
        }

        // Populates the ListView with product info from MySQL
        private void PopulateListView()
        {
            string connectionString = "Server=localhost; Database=retailshop; Uid=root; Pwd=;";
            string query = "SELECT id, productn FROM products"; // Adjust table name if necessary

            listView1.Items.Clear(); // Clear existing items

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["id"].ToString());
                            item.SubItems.Add(reader["productn"].ToString());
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

        // When a product is selected, generate its barcode
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                string selectedId = listView1.SelectedItems[0].Text;
                GenerateBarcode(selectedId);
            }
        }

        // Generates and displays the barcode in pictureBox1
        private void GenerateBarcode(string data)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Width = pictureBox1.Width,
                    Height = pictureBox1.Height,
                    Margin = 1
                }
            };

            var pixelData = writer.Write(data);

            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb))
            {
                var bitmapData = bitmap.LockBits(
                    new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    ImageLockMode.WriteOnly,
                    bitmap.PixelFormat);

                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(
                        pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                // Display the bitmap in pictureBox1
                pictureBox1.Image = new Bitmap(bitmap);
            }
        }

        // Closes current form and opens MainForm
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }

        // Creates a PDF with the barcode image and saves it to C:\BarCodes
        private void button2_Click(object sender, EventArgs e)
        {
            // Ensure a product is selected so we have barcode data
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("No product selected for barcode generation!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Use the selected product's ID (or modify if you want another data field)
            string barcodeData = listView1.SelectedItems[0].Text;

            try
            {
                // Define PDF directory and file path
                string pdfDirectory = @"C:\BarCodes";
                if (!Directory.Exists(pdfDirectory))
                {
                    Directory.CreateDirectory(pdfDirectory);
                }
                string pdfPath = Path.Combine(pdfDirectory, "Barcode.pdf");

                // Create a new PDF document using iTextSharp
                Document doc = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(pdfPath, FileMode.Create));
                doc.Open();

                // Generate the barcode using iTextSharp's Barcode128
                Barcode128 barcode = new Barcode128();
                barcode.Code = barcodeData; // Set the barcode text (product ID)
                barcode.CodeType = iTextSharp.text.pdf.Barcode.CODE128;
                // Optional: customize barcode appearance
                barcode.StartStopText = false;
                barcode.BarHeight = 50f; // adjust height as needed

                // Create the barcode image from the barcode object
                iTextSharp.text.Image barcodeImage = barcode.CreateImageWithBarcode(writer.DirectContent, null, null);
                barcodeImage.Alignment = Element.ALIGN_CENTER;  // Center the barcode image on the page
                barcodeImage.ScaleToFit(250, 100);                // Optionally resize the image

                // Add the barcode image to the PDF
                doc.Add(barcodeImage);
                doc.Close();

                MessageBox.Show("PDF saved successfully at: " + pdfPath,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Optionally open the PDF with the default PDF viewer
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = pdfPath,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
