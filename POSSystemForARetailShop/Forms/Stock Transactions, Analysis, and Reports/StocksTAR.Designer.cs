namespace POSSystemForRetailShop
{
    partial class StocksTAR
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StocksTAR));
            label1 = new Label();
            panel1 = new Panel();
            listView1 = new ListView();
            StocksRemainingC = new ColumnHeader();
            ProductC = new ColumnHeader();
            ProductPC = new ColumnHeader();
            ClassC = new ColumnHeader();
            StatsC = new ColumnHeader();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel6 = new Panel();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            panel14 = new Panel();
            button6 = new Button();
            panel12 = new Panel();
            panel13 = new Panel();
            panel10 = new Panel();
            textBox7 = new TextBox();
            label5 = new Label();
            label8 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            textBox6 = new TextBox();
            panel11 = new Panel();
            label6 = new Label();
            textBox5 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            button5 = new Button();
            panel8 = new Panel();
            panel7 = new Panel();
            panel9 = new Panel();
            panel5 = new Panel();
            dateTimePicker1 = new DateTimePicker();
            panel3 = new Panel();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            panel4 = new Panel();
            button7 = new Button();
            panel1.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            panel14.SuspendLayout();
            panel12.SuspendLayout();
            panel13.SuspendLayout();
            panel10.SuspendLayout();
            panel11.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LemonChiffon;
            label1.Location = new Point(343, 9);
            label1.Name = "label1";
            label1.Size = new Size(514, 32);
            label1.TabIndex = 0;
            label1.Text = "Stock Transactions, Analysis, and Reports";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SlateBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1114, 53);
            panel1.TabIndex = 1;
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.ActiveCaptionText;
            listView1.Columns.AddRange(new ColumnHeader[] { StocksRemainingC, ProductC, ProductPC, ClassC, StatsC });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(11, 15);
            listView1.Name = "listView1";
            listView1.Size = new Size(754, 510);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // StocksRemainingC
            // 
            StocksRemainingC.Text = "Stocks Remaining";
            StocksRemainingC.Width = 150;
            // 
            // ProductC
            // 
            ProductC.Text = "Product";
            ProductC.Width = 150;
            // 
            // ProductPC
            // 
            ProductPC.DisplayIndex = 4;
            ProductPC.Text = "Price";
            ProductPC.Width = 150;
            // 
            // ClassC
            // 
            ClassC.DisplayIndex = 2;
            ClassC.Text = "Class";
            ClassC.Width = 150;
            // 
            // StatsC
            // 
            StatsC.DisplayIndex = 3;
            StatsC.Text = "Stock Status";
            StatsC.Width = 150;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(489, 565);
            button1.Name = "button1";
            button1.Size = new Size(122, 90);
            button1.TabIndex = 5;
            button1.Text = "Stocks Condition";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(632, 568);
            button2.Name = "button2";
            button2.Size = new Size(122, 87);
            button2.TabIndex = 6;
            button2.Text = "Show Sales History";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(157, 24);
            button3.Name = "button3";
            button3.Size = new Size(138, 60);
            button3.TabIndex = 7;
            button3.Text = "Manage Stocks";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(14, 24);
            button4.Name = "button4";
            button4.Size = new Size(138, 60);
            button4.TabIndex = 8;
            button4.Text = "Main Page";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.MintCream;
            panel6.Controls.Add(pictureBox2);
            panel6.Location = new Point(305, 13);
            panel6.Name = "panel6";
            panel6.Size = new Size(135, 134);
            panel6.TabIndex = 9;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Teal;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Location = new Point(3, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(128, 124);
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Controls.Add(panel14);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(panel12);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(panel8);
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(listView1);
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(27, 82);
            panel2.Name = "panel2";
            panel2.Size = new Size(1062, 716);
            panel2.TabIndex = 10;
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(224, 224, 224);
            panel14.Controls.Add(button6);
            panel14.Location = new Point(843, 210);
            panel14.Name = "panel14";
            panel14.Size = new Size(140, 64);
            panel14.TabIndex = 19;
            // 
            // button6
            // 
            button6.Location = new Point(3, 3);
            button6.Name = "button6";
            button6.Size = new Size(134, 58);
            button6.TabIndex = 17;
            button6.Text = "Mark Refunded";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // panel12
            // 
            panel12.BackColor = Color.MediumSlateBlue;
            panel12.Controls.Add(panel13);
            panel12.Location = new Point(777, 328);
            panel12.Name = "panel12";
            panel12.Size = new Size(271, 369);
            panel12.TabIndex = 31;
            // 
            // panel13
            // 
            panel13.BackColor = Color.DarkSlateBlue;
            panel13.Controls.Add(panel10);
            panel13.Controls.Add(panel11);
            panel13.Location = new Point(8, 9);
            panel13.Name = "panel13";
            panel13.Size = new Size(251, 352);
            panel13.TabIndex = 32;
            // 
            // panel10
            // 
            panel10.BackColor = Color.SlateBlue;
            panel10.Controls.Add(textBox7);
            panel10.Controls.Add(label5);
            panel10.Controls.Add(label8);
            panel10.Controls.Add(textBox4);
            panel10.Controls.Add(label7);
            panel10.Controls.Add(textBox6);
            panel10.Location = new Point(10, 11);
            panel10.Name = "panel10";
            panel10.Size = new Size(228, 199);
            panel10.TabIndex = 29;
            // 
            // textBox7
            // 
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Enabled = false;
            textBox7.Location = new Point(10, 162);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(210, 27);
            textBox7.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(7, 6);
            label5.Name = "label5";
            label5.Size = new Size(126, 20);
            label5.TabIndex = 24;
            label5.Text = "Current Day Sale :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(7, 139);
            label8.Name = "label8";
            label8.Size = new Size(143, 20);
            label8.TabIndex = 28;
            label8.Text = "Current Month Sale :";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Enabled = false;
            textBox4.Location = new Point(10, 29);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(210, 27);
            textBox4.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(7, 66);
            label7.Name = "label7";
            label7.Size = new Size(136, 20);
            label7.TabIndex = 26;
            label7.Text = "Current Week Sale :";
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Enabled = false;
            textBox6.Location = new Point(10, 89);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(210, 27);
            textBox6.TabIndex = 25;
            // 
            // panel11
            // 
            panel11.BackColor = Color.SlateBlue;
            panel11.Controls.Add(label6);
            panel11.Controls.Add(textBox5);
            panel11.Controls.Add(label4);
            panel11.Controls.Add(textBox3);
            panel11.Location = new Point(10, 216);
            panel11.Name = "panel11";
            panel11.Size = new Size(228, 129);
            panel11.TabIndex = 30;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(13, 12);
            label6.Name = "label6";
            label6.Size = new Size(101, 20);
            label6.TabIndex = 27;
            label6.Text = "Weekly Sales :";
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Enabled = false;
            textBox5.Location = new Point(13, 35);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(207, 27);
            textBox5.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(13, 64);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 25;
            label4.Text = "Monthly Sales :";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Enabled = false;
            textBox3.Location = new Point(13, 87);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(207, 27);
            textBox3.TabIndex = 23;
            // 
            // button5
            // 
            button5.Location = new Point(777, 281);
            button5.Name = "button5";
            button5.Size = new Size(271, 35);
            button5.TabIndex = 12;
            button5.Text = "Refresh Table";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.LightSlateGray;
            panel8.Location = new Point(896, 87);
            panel8.Name = "panel8";
            panel8.Size = new Size(25, 49);
            panel8.TabIndex = 20;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(128, 64, 64);
            panel7.Controls.Add(panel9);
            panel7.Location = new Point(843, 54);
            panel7.Name = "panel7";
            panel7.Size = new Size(219, 46);
            panel7.TabIndex = 20;
            panel7.Paint += panel7_Paint;
            // 
            // panel9
            // 
            panel9.BackColor = Color.DarkSlateGray;
            panel9.Location = new Point(42, 25);
            panel9.Name = "panel9";
            panel9.Size = new Size(45, 16);
            panel9.TabIndex = 20;
            // 
            // panel5
            // 
            panel5.Location = new Point(853, 125);
            panel5.Name = "panel5";
            panel5.Size = new Size(116, 20);
            panel5.TabIndex = 19;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(774, 15);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(271, 27);
            dateTimePicker1.TabIndex = 11;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Teal;
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(11, 525);
            panel3.Name = "panel3";
            panel3.Size = new Size(455, 162);
            panel3.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Enabled = false;
            textBox2.Location = new Point(167, 125);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 27);
            textBox2.TabIndex = 14;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(24, 125);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(107, 27);
            textBox1.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(16, 102);
            label2.Name = "label2";
            label2.Size = new Size(127, 20);
            label2.TabIndex = 15;
            label2.Text = "No. of Low Stocks";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(157, 102);
            label3.Name = "label3";
            label3.Size = new Size(142, 20);
            label3.TabIndex = 16;
            label3.Text = "No. of Out of Stocks";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(224, 224, 224);
            panel4.Controls.Add(button7);
            panel4.Location = new Point(843, 112);
            panel4.Name = "panel4";
            panel4.Size = new Size(140, 102);
            panel4.TabIndex = 18;
            // 
            // button7
            // 
            button7.Location = new Point(3, 39);
            button7.Name = "button7";
            button7.Size = new Size(134, 54);
            button7.TabIndex = 18;
            button7.Text = "Export Data";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // StocksTAR
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(1114, 824);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "StocksTAR";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel14.ResumeLayout(false);
            panel12.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel7.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private ListView listView1;
        private ColumnHeader StocksRemainingC;
        private ColumnHeader ProductC;
        private ColumnHeader ClassC;
        private ColumnHeader StatsC;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Panel panel6;
        private ColumnHeader ProductPC;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Panel panel3;
        private DateTimePicker dateTimePicker1;
        private Label label3;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button5;
        private Panel panel4;
        private Button button6;
        private Panel panel5;
        private Button button7;
        private Panel panel8;
        private Panel panel7;
        private Panel panel9;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox3;
        private Label label6;
        private TextBox textBox7;
        private Label label8;
        private TextBox textBox6;
        private Label label7;
        private TextBox textBox5;
        private Panel panel13;
        private Panel panel11;
        private Panel panel12;
        private Panel panel10;
        private Panel panel14;
    }
}