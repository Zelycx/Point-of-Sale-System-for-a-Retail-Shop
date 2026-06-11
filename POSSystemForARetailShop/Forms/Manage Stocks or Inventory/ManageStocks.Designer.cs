namespace POSSystemForRetailShop
{
    partial class ManageStocks
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            UpdateStocks = new Button();
            button3 = new Button();
            numericUpDown1 = new NumericUpDown();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            textBox1 = new TextBox();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            panel7 = new Panel();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(25, 106);
            listView1.Name = "listView1";
            listView1.Size = new Size(487, 373);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Name";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Stocks";
            columnHeader3.Width = 120;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Status";
            columnHeader4.Width = 120;
            // 
            // UpdateStocks
            // 
            UpdateStocks.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UpdateStocks.Location = new Point(17, 86);
            UpdateStocks.Name = "UpdateStocks";
            UpdateStocks.Size = new Size(194, 29);
            UpdateStocks.TabIndex = 2;
            UpdateStocks.Text = "Update";
            UpdateStocks.UseVisualStyleBackColor = true;
            UpdateStocks.Click += UpdateStocks_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(535, 450);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "Go Back";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(17, 20);
            numericUpDown1.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(194, 27);
            numericUpDown1.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaGreen;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(UpdateStocks);
            panel1.Controls.Add(numericUpDown1);
            panel1.Location = new Point(518, 241);
            panel1.Name = "panel1";
            panel1.Size = new Size(224, 163);
            panel1.TabIndex = 7;
            // 
            // button2
            // 
            button2.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(17, 114);
            button2.Name = "button2";
            button2.Size = new Size(194, 29);
            button2.TabIndex = 8;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(17, 58);
            button1.Name = "button1";
            button1.Size = new Size(194, 29);
            button1.TabIndex = 7;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MediumOrchid;
            panel2.Controls.Add(textBox1);
            panel2.Location = new Point(21, 67);
            panel2.Name = "panel2";
            panel2.Size = new Size(155, 106);
            panel2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(8, 6);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(140, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DeepPink;
            panel3.Location = new Point(365, 90);
            panel3.Name = "panel3";
            panel3.Size = new Size(202, 107);
            panel3.TabIndex = 9;
            // 
            // panel4
            // 
            panel4.BackColor = Color.PaleGoldenrod;
            panel4.Location = new Point(8, 408);
            panel4.Name = "panel4";
            panel4.Size = new Size(404, 94);
            panel4.TabIndex = 10;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Red;
            panel5.Location = new Point(486, 388);
            panel5.Name = "panel5";
            panel5.Size = new Size(49, 74);
            panel5.TabIndex = 11;
            // 
            // panel6
            // 
            panel6.BackColor = Color.PaleGoldenrod;
            panel6.Location = new Point(258, 43);
            panel6.Name = "panel6";
            panel6.Size = new Size(66, 38);
            panel6.TabIndex = 12;
            // 
            // panel7
            // 
            panel7.BackColor = Color.DeepPink;
            panel7.Location = new Point(415, 9);
            panel7.Name = "panel7";
            panel7.Size = new Size(66, 38);
            panel7.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 47);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 14;
            label2.Text = "Search: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Honeydew;
            label1.Location = new Point(283, 16);
            label1.Name = "label1";
            label1.Size = new Size(182, 49);
            label1.TabIndex = 15;
            label1.Text = "Inventory";
            // 
            // ManageStocks
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumSeaGreen;
            ClientSize = new Size(751, 510);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(listView1);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button3);
            Name = "ManageStocks";
            Text = "ManageStocks";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private Button UpdateStocks;
        private Button button3;
        private NumericUpDown numericUpDown1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private Button button1;
        private Button button2;
    }
}