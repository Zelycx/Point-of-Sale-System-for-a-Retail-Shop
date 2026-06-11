namespace POSSystemForRetailShop
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel1 = new Panel();
            listView2 = new ListView();
            ITC = new ColumnHeader();
            NTC = new ColumnHeader();
            PTC = new ColumnHeader();
            panel5 = new Panel();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            panel2 = new Panel();
            panel12 = new Panel();
            button21 = new Button();
            label1 = new Label();
            button20 = new Button();
            numericUpDown1 = new NumericUpDown();
            fb = new Button();
            cb = new Button();
            flowLayoutPanel2 = new FlowLayoutPanel();
            n1 = new Button();
            n2 = new Button();
            n3 = new Button();
            n4 = new Button();
            n5 = new Button();
            n6 = new Button();
            n7 = new Button();
            n8 = new Button();
            n9 = new Button();
            nb = new Button();
            n0 = new Button();
            n00 = new Button();
            rb = new Button();
            AllClearButton = new Button();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem9 = new ToolStripMenuItem();
            switchAccountToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem11 = new ToolStripMenuItem();
            ST = new ToolStripMenuItem();
            MS = new ToolStripMenuItem();
            panel3 = new Panel();
            textBox4 = new TextBox();
            label4 = new Label();
            listView1 = new ListView();
            QColumn = new ColumnHeader();
            NameColumn = new ColumnHeader();
            PriceColumn = new ColumnHeader();
            pictureBox1 = new PictureBox();
            panel4 = new Panel();
            panel6 = new Panel();
            label5 = new Label();
            panel7 = new Panel();
            panel9 = new Panel();
            label6 = new Label();
            pictureBox4 = new PictureBox();
            panel8 = new Panel();
            panel13 = new Panel();
            button1 = new Button();
            comboBox1 = new ComboBox();
            fileSystemWatcher1 = new FileSystemWatcher();
            panel10 = new Panel();
            label7 = new Label();
            panel11 = new Panel();
            label8 = new Label();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            panel7.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            panel10.SuspendLayout();
            panel11.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(listView2);
            panel1.Location = new Point(367, 65);
            panel1.Name = "panel1";
            panel1.Size = new Size(504, 443);
            panel1.TabIndex = 1;
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { ITC, NTC, PTC });
            listView2.FullRowSelect = true;
            listView2.GridLines = true;
            listView2.Location = new Point(0, -1);
            listView2.Name = "listView2";
            listView2.Size = new Size(504, 444);
            listView2.TabIndex = 0;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            listView2.SelectedIndexChanged += listView2_SelectedIndexChanged_1;
            // 
            // ITC
            // 
            ITC.Text = "ID";
            ITC.Width = 150;
            // 
            // NTC
            // 
            NTC.Text = "Name";
            NTC.Width = 200;
            // 
            // PTC
            // 
            PTC.Text = "Price";
            PTC.Width = 150;
            // 
            // panel5
            // 
            panel5.BackColor = Color.SkyBlue;
            panel5.Controls.Add(textBox2);
            panel5.Controls.Add(textBox3);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(5, 33);
            panel5.Name = "panel5";
            panel5.Size = new Size(356, 96);
            panel5.TabIndex = 14;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(3, 46);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(169, 27);
            textBox2.TabIndex = 8;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Enabled = false;
            textBox3.Location = new Point(178, 46);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(164, 27);
            textBox3.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 16);
            label2.Name = "label2";
            label2.Size = new Size(60, 17);
            label2.TabIndex = 10;
            label2.Text = "Payment";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(178, 16);
            label3.Name = "label3";
            label3.Size = new Size(66, 17);
            label3.TabIndex = 11;
            label3.Text = "Exchange";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Location = new Point(400, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(309, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SkyBlue;
            panel2.Controls.Add(panel12);
            panel2.Controls.Add(button21);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(button20);
            panel2.Controls.Add(numericUpDown1);
            panel2.Controls.Add(fb);
            panel2.Controls.Add(cb);
            panel2.Location = new Point(367, 544);
            panel2.Name = "panel2";
            panel2.Size = new Size(774, 115);
            panel2.TabIndex = 2;
            // 
            // panel12
            // 
            panel12.BackgroundImage = (Image)resources.GetObject("panel12.BackgroundImage");
            panel12.BackgroundImageLayout = ImageLayout.Zoom;
            panel12.Location = new Point(318, 0);
            panel12.Name = "panel12";
            panel12.Size = new Size(186, 115);
            panel12.TabIndex = 25;
            // 
            // button21
            // 
            button21.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button21.Location = new Point(33, 62);
            button21.Name = "button21";
            button21.Size = new Size(115, 38);
            button21.TabIndex = 3;
            button21.Text = "REMOVE";
            button21.UseVisualStyleBackColor = true;
            button21.Click += button21_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 27);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 2;
            label1.Text = "Quantity : ";
            // 
            // button20
            // 
            button20.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button20.Location = new Point(154, 62);
            button20.Name = "button20";
            button20.Size = new Size(123, 38);
            button20.TabIndex = 1;
            button20.Text = "ADD";
            button20.UseVisualStyleBackColor = true;
            button20.Click += button20_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown1.Location = new Point(126, 20);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(137, 27);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // fb
            // 
            fb.BackColor = SystemColors.ControlLightLight;
            fb.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fb.ForeColor = SystemColors.ControlText;
            fb.Location = new Point(645, 39);
            fb.Name = "fb";
            fb.Size = new Size(113, 46);
            fb.TabIndex = 11;
            fb.Text = "FINISH";
            fb.UseVisualStyleBackColor = false;
            fb.Click += fb_Click;
            // 
            // cb
            // 
            cb.BackColor = Color.White;
            cb.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cb.ForeColor = SystemColors.ActiveCaptionText;
            cb.Location = new Point(518, 39);
            cb.Name = "cb";
            cb.Size = new Size(113, 46);
            cb.TabIndex = 9;
            cb.Text = "CANCEL";
            cb.UseVisualStyleBackColor = false;
            cb.Click += cb_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = Color.MidnightBlue;
            flowLayoutPanel2.Controls.Add(n1);
            flowLayoutPanel2.Controls.Add(n2);
            flowLayoutPanel2.Controls.Add(n3);
            flowLayoutPanel2.Controls.Add(n4);
            flowLayoutPanel2.Controls.Add(n5);
            flowLayoutPanel2.Controls.Add(n6);
            flowLayoutPanel2.Controls.Add(n7);
            flowLayoutPanel2.Controls.Add(n8);
            flowLayoutPanel2.Controls.Add(n9);
            flowLayoutPanel2.Controls.Add(nb);
            flowLayoutPanel2.Controls.Add(n0);
            flowLayoutPanel2.Controls.Add(n00);
            flowLayoutPanel2.Controls.Add(rb);
            flowLayoutPanel2.Controls.Add(AllClearButton);
            flowLayoutPanel2.ForeColor = SystemColors.ControlText;
            flowLayoutPanel2.Location = new Point(36, 483);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(301, 176);
            flowLayoutPanel2.TabIndex = 8;
            // 
            // n1
            // 
            n1.Location = new Point(3, 3);
            n1.Name = "n1";
            n1.Size = new Size(94, 29);
            n1.TabIndex = 0;
            n1.Text = "1";
            n1.UseVisualStyleBackColor = true;
            n1.Click += n1_Click;
            // 
            // n2
            // 
            n2.Location = new Point(103, 3);
            n2.Name = "n2";
            n2.Size = new Size(94, 29);
            n2.TabIndex = 1;
            n2.Text = "2";
            n2.UseVisualStyleBackColor = true;
            n2.Click += n2_Click;
            // 
            // n3
            // 
            n3.Location = new Point(203, 3);
            n3.Name = "n3";
            n3.Size = new Size(94, 29);
            n3.TabIndex = 2;
            n3.Text = "3";
            n3.UseVisualStyleBackColor = true;
            n3.Click += n3_Click;
            // 
            // n4
            // 
            n4.Location = new Point(3, 38);
            n4.Name = "n4";
            n4.Size = new Size(94, 29);
            n4.TabIndex = 3;
            n4.Text = "4";
            n4.UseVisualStyleBackColor = true;
            n4.Click += n4_Click;
            // 
            // n5
            // 
            n5.Location = new Point(103, 38);
            n5.Name = "n5";
            n5.Size = new Size(94, 29);
            n5.TabIndex = 4;
            n5.Text = "5";
            n5.UseVisualStyleBackColor = true;
            n5.Click += n5_Click;
            // 
            // n6
            // 
            n6.Location = new Point(203, 38);
            n6.Name = "n6";
            n6.Size = new Size(94, 29);
            n6.TabIndex = 15;
            n6.Text = "6";
            n6.UseVisualStyleBackColor = true;
            n6.Click += n6_Click;
            // 
            // n7
            // 
            n7.Location = new Point(3, 73);
            n7.Name = "n7";
            n7.Size = new Size(94, 29);
            n7.TabIndex = 6;
            n7.Text = "7";
            n7.UseVisualStyleBackColor = true;
            n7.Click += n7_Click;
            // 
            // n8
            // 
            n8.Location = new Point(103, 73);
            n8.Name = "n8";
            n8.Size = new Size(94, 29);
            n8.TabIndex = 7;
            n8.Text = "8";
            n8.UseVisualStyleBackColor = true;
            n8.Click += n8_Click;
            // 
            // n9
            // 
            n9.Location = new Point(203, 73);
            n9.Name = "n9";
            n9.Size = new Size(94, 29);
            n9.TabIndex = 8;
            n9.Text = "9";
            n9.UseVisualStyleBackColor = true;
            n9.Click += n9_Click;
            // 
            // nb
            // 
            nb.Location = new Point(3, 108);
            nb.Name = "nb";
            nb.Size = new Size(94, 29);
            nb.TabIndex = 12;
            nb.Text = ".";
            nb.UseVisualStyleBackColor = true;
            nb.Click += nb_Click;
            // 
            // n0
            // 
            n0.Location = new Point(103, 108);
            n0.Name = "n0";
            n0.Size = new Size(94, 29);
            n0.TabIndex = 10;
            n0.Text = "0";
            n0.UseVisualStyleBackColor = true;
            n0.Click += n0_Click;
            // 
            // n00
            // 
            n00.BackColor = SystemColors.ButtonHighlight;
            n00.Location = new Point(203, 108);
            n00.Name = "n00";
            n00.Size = new Size(94, 29);
            n00.TabIndex = 13;
            n00.Text = "00";
            n00.UseVisualStyleBackColor = false;
            n00.Click += n00_Click;
            // 
            // rb
            // 
            rb.BackColor = Color.Black;
            rb.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rb.ForeColor = SystemColors.ControlLightLight;
            rb.Location = new Point(3, 143);
            rb.Name = "rb";
            rb.Size = new Size(145, 29);
            rb.TabIndex = 14;
            rb.Text = "ERASE";
            rb.UseVisualStyleBackColor = false;
            rb.Click += rb_Click;
            // 
            // AllClearButton
            // 
            AllClearButton.BackColor = SystemColors.ActiveCaptionText;
            AllClearButton.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AllClearButton.ForeColor = SystemColors.ControlLightLight;
            AllClearButton.Location = new Point(154, 143);
            AllClearButton.Name = "AllClearButton";
            AllClearButton.Size = new Size(141, 29);
            AllClearButton.TabIndex = 16;
            AllClearButton.Text = "AC";
            AllClearButton.UseVisualStyleBackColor = false;
            AllClearButton.Click += AllClearButton_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem6, toolStripMenuItem7, toolStripMenuItem8 });
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(138, 24);
            toolStripMenuItem5.Text = "Manage Products";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Image = (Image)resources.GetObject("toolStripMenuItem6.Image");
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(203, 26);
            toolStripMenuItem6.Text = "Add Product";
            toolStripMenuItem6.Click += toolStripMenuItem6_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Image = (Image)resources.GetObject("toolStripMenuItem7.Image");
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(203, 26);
            toolStripMenuItem7.Text = "Edit Product Info";
            toolStripMenuItem7.Click += toolStripMenuItem7_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Image = (Image)resources.GetObject("toolStripMenuItem8.Image");
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(203, 26);
            toolStripMenuItem8.Text = "Delete Product";
            toolStripMenuItem8.Click += toolStripMenuItem8_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(224, 224, 224);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem9, toolStripMenuItem5, toolStripMenuItem11 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1153, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem9
            // 
            toolStripMenuItem9.DropDownItems.AddRange(new ToolStripItem[] { switchAccountToolStripMenuItem, logOutToolStripMenuItem });
            toolStripMenuItem9.Name = "toolStripMenuItem9";
            toolStripMenuItem9.Size = new Size(76, 24);
            toolStripMenuItem9.Text = "Settings";
            // 
            // switchAccountToolStripMenuItem
            // 
            switchAccountToolStripMenuItem.Image = (Image)resources.GetObject("switchAccountToolStripMenuItem.Image");
            switchAccountToolStripMenuItem.Name = "switchAccountToolStripMenuItem";
            switchAccountToolStripMenuItem.Size = new Size(224, 26);
            switchAccountToolStripMenuItem.Text = "Switch Account";
            switchAccountToolStripMenuItem.Click += switchAccountToolStripMenuItem_Click;
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.Image = (Image)resources.GetObject("logOutToolStripMenuItem.Image");
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Size = new Size(224, 26);
            logOutToolStripMenuItem.Text = "Log Out";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // toolStripMenuItem11
            // 
            toolStripMenuItem11.DropDownItems.AddRange(new ToolStripItem[] { ST, MS });
            toolStripMenuItem11.Name = "toolStripMenuItem11";
            toolStripMenuItem11.Size = new Size(65, 24);
            toolStripMenuItem11.Text = "Stocks";
            // 
            // ST
            // 
            ST.Image = (Image)resources.GetObject("ST.Image");
            ST.Name = "ST";
            ST.Size = new Size(308, 26);
            ST.Text = "Transaction Analysis and Reports";
            ST.Click += ST_Click;
            // 
            // MS
            // 
            MS.Image = (Image)resources.GetObject("MS.Image");
            MS.Name = "MS";
            MS.Size = new Size(308, 26);
            MS.Text = "Manage Stocks";
            MS.Click += MS_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(textBox4);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(listView1);
            panel3.Location = new Point(5, 35);
            panel3.Name = "panel3";
            panel3.Size = new Size(355, 427);
            panel3.TabIndex = 3;
            panel3.Paint += panel3_Paint;
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Enabled = false;
            textBox4.Location = new Point(132, 385);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(188, 27);
            textBox4.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 387);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 12;
            label4.Text = "TOTAL PRICE : ";
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.WindowFrame;
            listView1.Columns.AddRange(new ColumnHeader[] { QColumn, NameColumn, PriceColumn });
            listView1.ForeColor = SystemColors.ControlLightLight;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(2, 93);
            listView1.Name = "listView1";
            listView1.Size = new Size(355, 274);
            listView1.TabIndex = 7;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // QColumn
            // 
            QColumn.Text = "Quantity";
            QColumn.Width = 100;
            // 
            // NameColumn
            // 
            NameColumn.Text = "Name";
            NameColumn.Width = 150;
            // 
            // PriceColumn
            // 
            PriceColumn.Text = "Price";
            PriceColumn.Width = 100;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(27, 27);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightSlateGray;
            panel4.Controls.Add(pictureBox1);
            panel4.Location = new Point(366, 28);
            panel4.Name = "panel4";
            panel4.Size = new Size(358, 43);
            panel4.TabIndex = 10;
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightSlateGray;
            panel6.Location = new Point(724, 46);
            panel6.Name = "panel6";
            panel6.Size = new Size(147, 19);
            panel6.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Desktop;
            label5.Location = new Point(19, 105);
            label5.Name = "label5";
            label5.Size = new Size(164, 19);
            label5.TabIndex = 17;
            label5.Text = "Sections / Categories: ";
            // 
            // panel7
            // 
            panel7.BackColor = Color.SkyBlue;
            panel7.Controls.Add(panel9);
            panel7.Location = new Point(885, 286);
            panel7.Name = "panel7";
            panel7.Size = new Size(256, 43);
            panel7.TabIndex = 18;
            // 
            // panel9
            // 
            panel9.BackColor = Color.LightSlateGray;
            panel9.Controls.Add(label6);
            panel9.Location = new Point(6, 6);
            panel9.Name = "panel9";
            panel9.Size = new Size(247, 32);
            panel9.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(59, 7);
            label6.Name = "label6";
            label6.Size = new Size(128, 22);
            label6.TabIndex = 0;
            label6.Text = "Table Controls";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox4.Location = new Point(885, 46);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(261, 234);
            pictureBox4.TabIndex = 21;
            pictureBox4.TabStop = false;
            // 
            // panel8
            // 
            panel8.BackColor = Color.SkyBlue;
            panel8.Controls.Add(panel13);
            panel8.Controls.Add(button1);
            panel8.Controls.Add(label5);
            panel8.Controls.Add(comboBox1);
            panel8.Location = new Point(885, 334);
            panel8.Name = "panel8";
            panel8.Size = new Size(256, 174);
            panel8.TabIndex = 22;
            // 
            // panel13
            // 
            panel13.BackgroundImage = (Image)resources.GetObject("panel13.BackgroundImage");
            panel13.BackgroundImageLayout = ImageLayout.Stretch;
            panel13.Location = new Point(57, 37);
            panel13.Name = "panel13";
            panel13.Size = new Size(34, 35);
            panel13.TabIndex = 19;
            // 
            // button1
            // 
            button1.Location = new Point(46, 23);
            button1.Name = "button1";
            button1.Size = new Size(166, 61);
            button1.TabIndex = 18;
            button1.Text = "        Refresh Table";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(18, 123);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(222, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // panel10
            // 
            panel10.BackColor = Color.Lavender;
            panel10.Controls.Add(label7);
            panel10.Location = new Point(400, 517);
            panel10.Name = "panel10";
            panel10.Size = new Size(244, 38);
            panel10.TabIndex = 23;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(58, 7);
            label7.Name = "label7";
            label7.Size = new Size(117, 22);
            label7.TabIndex = 1;
            label7.Text = "Cart Controls";
            // 
            // panel11
            // 
            panel11.BackColor = Color.Lavender;
            panel11.Controls.Add(label8);
            panel11.Location = new Point(885, 517);
            panel11.Name = "panel11";
            panel11.Size = new Size(244, 38);
            panel11.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(37, 7);
            label8.Name = "label8";
            label8.Size = new Size(175, 22);
            label8.TabIndex = 2;
            label8.Text = "Transaction Controls";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1153, 671);
            Controls.Add(panel11);
            Controls.Add(panel10);
            Controls.Add(panel8);
            Controls.Add(pictureBox4);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(textBox1);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Controls.Add(panel2);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel7);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private TextBox textBox1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button n1;
        private Button n2;
        private Button n3;
        private Button n4;
        private Button n5;
        private Button n7;
        private Button n8;
        private Button n9;
        private Button cb;
        private Button n0;
        private Button fb;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem8;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem9;
        private ToolStripMenuItem logOutToolStripMenuItem;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private Panel panel3;
        private Button nb;
        private Button button21;
        private Button n00;
        private Button rb;
        private ToolStripMenuItem toolStripMenuItem11;
        private ToolStripMenuItem ST;
        private TextBox textBox4;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBox3;
        private ListView listView1;
        private ColumnHeader QColumn;
        private ColumnHeader NameColumn;
        private ColumnHeader PriceColumn;
        private TextBox textBox2;
        private ListView listView2;
        private ColumnHeader ITC;
        private ColumnHeader NTC;
        private ColumnHeader PTC;
        private Button n6;
        private Button AllClearButton;
        private ToolStripMenuItem MS;
        private PictureBox pictureBox1;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label label5;
        private Panel panel7;
        private PictureBox pictureBox4;
        private ToolStripMenuItem switchAccountToolStripMenuItem;
        private Panel panel8;
        private Label label6;
        private ComboBox comboBox1;
        private FileSystemWatcher fileSystemWatcher1;
        private Panel panel9;
        private Button button1;
        private Panel panel12;
        private Panel panel11;
        private Panel panel10;
        private Label label8;
        private Label label7;
        private Panel panel13;
        private Button button20;
    }
}