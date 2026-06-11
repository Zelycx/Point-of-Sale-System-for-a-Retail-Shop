namespace POSSystemForRetailShop
{
    partial class EditProductss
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
            BackButton = new Button();
            UpdateBttn = new Button();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            NameLabel = new Label();
            listView1 = new ListView();
            NameC = new ColumnHeader();
            PriceC = new ColumnHeader();
            SectionC = new ColumnHeader();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            label1 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // BackButton
            // 
            BackButton.Location = new Point(18, 201);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(94, 29);
            BackButton.TabIndex = 18;
            BackButton.Text = "Go Back";
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += BackButton_Click_1;
            // 
            // UpdateBttn
            // 
            UpdateBttn.Location = new Point(143, 201);
            UpdateBttn.Name = "UpdateBttn";
            UpdateBttn.Size = new Size(94, 29);
            UpdateBttn.TabIndex = 17;
            UpdateBttn.Text = "Update";
            UpdateBttn.UseVisualStyleBackColor = true;
            UpdateBttn.Click += UpdateBttn_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(73, 96);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(138, 28);
            comboBox1.TabIndex = 16;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(73, 54);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(138, 27);
            textBox2.TabIndex = 15;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(72, 7);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(139, 27);
            textBox1.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 99);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 13;
            label3.Text = "Section : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 57);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 12;
            label2.Text = "Price : ";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NameLabel.Location = new Point(4, 10);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(52, 20);
            NameLabel.TabIndex = 11;
            NameLabel.Text = "Name : ";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { NameC, PriceC, SectionC });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(5, 5);
            listView1.Name = "listView1";
            listView1.Size = new Size(473, 342);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // NameC
            // 
            NameC.Text = "Product Name";
            NameC.Width = 220;
            // 
            // PriceC
            // 
            PriceC.Text = "Price";
            PriceC.Width = 120;
            // 
            // SectionC
            // 
            SectionC.Text = "Section";
            SectionC.Width = 120;
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Controls.Add(listView1);
            panel1.Location = new Point(12, 62);
            panel1.Name = "panel1";
            panel1.Size = new Size(488, 354);
            panel1.TabIndex = 19;
            // 
            // panel2
            // 
            panel2.BackColor = Color.IndianRed;
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(NameLabel);
            panel2.Location = new Point(18, 63);
            panel2.Name = "panel2";
            panel2.Size = new Size(219, 132);
            panel2.TabIndex = 20;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Firebrick;
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(BackButton);
            panel3.Controls.Add(UpdateBttn);
            panel3.Location = new Point(505, 63);
            panel3.Name = "panel3";
            panel3.Size = new Size(264, 352);
            panel3.TabIndex = 21;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Control;
            panel4.Controls.Add(label1);
            panel4.Location = new Point(18, 37);
            panel4.Name = "panel4";
            panel4.Size = new Size(100, 27);
            panel4.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Arial Narrow", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 3);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 21;
            label1.Text = "Edit Product";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(83, 29);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(214, 27);
            textBox3.TabIndex = 22;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(17, 32);
            label4.Name = "label4";
            label4.Size = new Size(62, 18);
            label4.TabIndex = 23;
            label4.Text = "Search :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(632, 9);
            label5.Name = "label5";
            label5.Size = new Size(106, 22);
            label5.TabIndex = 24;
            label5.Text = "Edit Product";
            // 
            // EditProductss
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(779, 427);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "EditProductss";
            Text = "EditProductss";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BackButton;
        private Button UpdateBttn;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Label NameLabel;
        private ListView listView1;
        private ColumnHeader NameC;
        private ColumnHeader PriceC;
        private ColumnHeader SectionC;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Label label1;
        private TextBox textBox3;
        private Label label4;
        private Label label5;
    }
}