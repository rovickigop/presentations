namespace presentations
{
    partial class Products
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Products));
            pictureBox1 = new PictureBox();
            exitbtn = new Button();
            btnRefreshAccessories = new Button();
            DataGridProducts = new DataGridView();
            button6 = new Button();
            button2 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DataGridProducts).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaption;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 162);
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // exitbtn
            // 
            exitbtn.BackColor = SystemColors.Control;
            exitbtn.Location = new Point(12, 415);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(92, 23);
            exitbtn.TabIndex = 32;
            exitbtn.Text = "Log Out";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += exitbtn_Click;
            // 
            // btnRefreshAccessories
            // 
            btnRefreshAccessories.BackColor = SystemColors.Control;
            btnRefreshAccessories.Location = new Point(657, 171);
            btnRefreshAccessories.Name = "btnRefreshAccessories";
            btnRefreshAccessories.Size = new Size(100, 38);
            btnRefreshAccessories.TabIndex = 31;
            btnRefreshAccessories.Text = "Refresh";
            btnRefreshAccessories.UseVisualStyleBackColor = false;
            btnRefreshAccessories.Click += btnRefreshAccessories_Click;
            // 
            // DataGridProducts
            // 
            DataGridProducts.BackgroundColor = SystemColors.Control;
            DataGridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridProducts.Location = new Point(215, 215);
            DataGridProducts.Name = "DataGridProducts";
            DataGridProducts.Size = new Size(573, 223);
            DataGridProducts.TabIndex = 30;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Control;
            button6.Location = new Point(33, 343);
            button6.Name = "button6";
            button6.Size = new Size(92, 23);
            button6.TabIndex = 29;
            button6.Text = "Products";
            button6.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Control;
            button2.Location = new Point(33, 301);
            button2.Name = "button2";
            button2.Size = new Size(92, 23);
            button2.TabIndex = 28;
            button2.Text = "Accessories";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.Control;
            button4.Location = new Point(33, 261);
            button4.Name = "button4";
            button4.Size = new Size(92, 23);
            button4.TabIndex = 27;
            button4.Text = "Dashboard";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Products
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(exitbtn);
            Controls.Add(btnRefreshAccessories);
            Controls.Add(DataGridProducts);
            Controls.Add(button6);
            Controls.Add(button2);
            Controls.Add(button4);
            Name = "Products";
            Text = "Products";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)DataGridProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button exitbtn;
        private Button btnRefreshAccessories;
        private DataGridView DataGridProducts;
        private Button button6;
        private Button button2;
        private Button button4;
    }
}