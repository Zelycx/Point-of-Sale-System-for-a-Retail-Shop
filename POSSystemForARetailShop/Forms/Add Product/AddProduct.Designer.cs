namespace POSSystemForRetailShop
{
    partial class AddProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddProduct));
            ProductNameTxt = new TextBox();
            label1 = new Label();
            label2 = new Label();
            CategorySelection = new ComboBox();
            label3 = new Label();
            Price = new TextBox();
            CancelButton = new Button();
            AddButton = new Button();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            label6 = new Label();
            label5 = new Label();
            NewCategory = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // ProductNameTxt
            // 
            ProductNameTxt.BorderStyle = BorderStyle.FixedSingle;
            ProductNameTxt.Location = new Point(13, 89);
            ProductNameTxt.Name = "ProductNameTxt";
            ProductNameTxt.Size = new Size(154, 27);
            ProductNameTxt.TabIndex = 0;
            ProductNameTxt.TextChanged += ProductNameTxt_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F);
            label1.Location = new Point(126, 10);
            label1.Name = "label1";
            label1.Size = new Size(94, 19);
            label1.TabIndex = 1;
            label1.Text = "Add Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 7.8F);
            label2.Location = new Point(13, 66);
            label2.Name = "label2";
            label2.Size = new Size(63, 16);
            label2.TabIndex = 2;
            label2.Text = "Product : ";
            // 
            // CategorySelection
            // 
            CategorySelection.Enabled = false;
            CategorySelection.FormattingEnabled = true;
            CategorySelection.Location = new Point(198, 253);
            CategorySelection.Name = "CategorySelection";
            CategorySelection.Size = new Size(154, 28);
            CategorySelection.TabIndex = 3;
            CategorySelection.SelectedIndexChanged += CategorySelection_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 7.8F);
            label3.Location = new Point(196, 66);
            label3.Name = "label3";
            label3.Size = new Size(48, 16);
            label3.TabIndex = 5;
            label3.Text = "Price : ";
            // 
            // Price
            // 
            Price.BorderStyle = BorderStyle.FixedSingle;
            Price.Location = new Point(196, 89);
            Price.Name = "Price";
            Price.Size = new Size(154, 27);
            Price.TabIndex = 4;
            Price.TextChanged += Price_TextChanged;
            // 
            // CancelButton
            // 
            CancelButton.Font = new Font("Tahoma", 7.8F);
            CancelButton.Location = new Point(52, 304);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(94, 29);
            CancelButton.TabIndex = 6;
            CancelButton.Text = "Go Back";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // AddButton
            // 
            AddButton.Font = new Font("Tahoma", 7.8F);
            AddButton.Location = new Point(230, 304);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(94, 29);
            AddButton.TabIndex = 7;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.PaleGoldenrod;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(NewCategory);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(AddButton);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(CancelButton);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Price);
            panel1.Controls.Add(CategorySelection);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ProductNameTxt);
            panel1.Location = new Point(259, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(361, 395);
            panel1.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(221, 184);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 13;
            button2.Text = "Existing";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(41, 184);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 12;
            button1.Text = "New";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 7.8F);
            label6.Location = new Point(198, 231);
            label6.Name = "label6";
            label6.Size = new Size(96, 16);
            label6.TabIndex = 11;
            label6.Text = "Existing Section";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 7.8F);
            label5.Location = new Point(15, 231);
            label5.Name = "label5";
            label5.Size = new Size(78, 16);
            label5.TabIndex = 10;
            label5.Text = "New Section";
            // 
            // NewCategory
            // 
            NewCategory.Enabled = false;
            NewCategory.Location = new Point(15, 254);
            NewCategory.Name = "NewCategory";
            NewCategory.Size = new Size(154, 27);
            NewCategory.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F);
            label4.Location = new Point(138, 137);
            label4.Name = "label4";
            label4.Size = new Size(80, 19);
            label4.TabIndex = 8;
            label4.Text = "Category :";
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(12, 40);
            panel2.Name = "panel2";
            panel2.Size = new Size(241, 222);
            panel2.TabIndex = 9;
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LemonChiffon;
            ClientSize = new Size(629, 415);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "AddProduct";
            Text = "AddProduct";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox ProductNameTxt;
        private Label label1;
        private Label label2;
        private ComboBox CategorySelection;
        private Label label3;
        private TextBox Price;
        private Button CancelButton;
        private Button AddButton;
        private Panel panel1;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox NewCategory;
        private Panel panel2;
        private Button button2;
        private Button button1;
    }
}