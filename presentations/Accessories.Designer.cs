namespace presentations
{
    partial class Accessories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Accessories));
            btnRefreshAccessories = new Button();
            button6 = new Button();
            button2 = new Button();
            button5 = new Button();
            DataGridAccessories = new DataGridView();
            exitbtn = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)DataGridAccessories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefreshAccessories
            // 
            btnRefreshAccessories.BackColor = SystemColors.Control;
            btnRefreshAccessories.Location = new Point(657, 171);
            btnRefreshAccessories.Name = "btnRefreshAccessories";
            btnRefreshAccessories.Size = new Size(100, 38);
            btnRefreshAccessories.TabIndex = 13;
            btnRefreshAccessories.Text = "Refresh";
            btnRefreshAccessories.UseVisualStyleBackColor = false;
            btnRefreshAccessories.Click += btnRefreshAccessories_Click_1;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Control;
            button6.Location = new Point(33, 343);
            button6.Name = "button6";
            button6.Size = new Size(92, 23);
            button6.TabIndex = 11;
            button6.Text = "Products";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Control;
            button2.Location = new Point(33, 301);
            button2.Name = "button2";
            button2.Size = new Size(92, 23);
            button2.TabIndex = 10;
            button2.Text = "Accessories";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button5_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.Location = new Point(33, 261);
            button5.Name = "button5";
            button5.Size = new Size(92, 23);
            button5.TabIndex = 9;
            button5.Text = "Dashboard";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click_1;
            // 
            // DataGridAccessories
            // 
            DataGridAccessories.BackgroundColor = SystemColors.Control;
            DataGridAccessories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridAccessories.Location = new Point(215, 215);
            DataGridAccessories.Name = "DataGridAccessories";
            DataGridAccessories.Size = new Size(573, 223);
            DataGridAccessories.TabIndex = 12;
            // 
            // exitbtn
            // 
            exitbtn.BackColor = SystemColors.Control;
            exitbtn.Location = new Point(12, 415);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(92, 23);
            exitbtn.TabIndex = 14;
            exitbtn.Text = "Log Out";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += exitbtn_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaption;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 162);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // Accessories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(exitbtn);
            Controls.Add(btnRefreshAccessories);
            Controls.Add(DataGridAccessories);
            Controls.Add(button6);
            Controls.Add(button2);
            Controls.Add(button5);
            Name = "Accessories";
            Text = "Accessories";
            ((System.ComponentModel.ISupportInitialize)DataGridAccessories).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnRefreshAccessories;
        private Button button6;
        private Button button2;
        private Button button5;
        private DataGridView DataGridAccessories;
        private Button exitbtn;
        private PictureBox pictureBox1;
    }
}