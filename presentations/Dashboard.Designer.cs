namespace presentations
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            TBitemType = new TextBox();
            TBitemName = new TextBox();
            TBitemQuantityNumeric = new NumericUpDown();
            btnAddItem = new Button();
            button2 = new Button();
            btndeleteitem = new Button();
            radioButtonMountain = new RadioButton();
            radioButtonRoad = new RadioButton();
            DataGridItems = new DataGridView();
            exitbtn = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)TBitemQuantityNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DataGridItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // TBitemType
            // 
            TBitemType.Location = new Point(416, 88);
            TBitemType.Name = "TBitemType";
            TBitemType.Size = new Size(136, 23);
            TBitemType.TabIndex = 0;
            // 
            // TBitemName
            // 
            TBitemName.Location = new Point(579, 88);
            TBitemName.Name = "TBitemName";
            TBitemName.Size = new Size(136, 23);
            TBitemName.TabIndex = 1;
            // 
            // TBitemQuantityNumeric
            // 
            TBitemQuantityNumeric.Location = new Point(744, 88);
            TBitemQuantityNumeric.Name = "TBitemQuantityNumeric";
            TBitemQuantityNumeric.Size = new Size(138, 23);
            TBitemQuantityNumeric.TabIndex = 2;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(441, 118);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(81, 26);
            btnAddItem.TabIndex = 3;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // button2
            // 
            button2.Location = new Point(609, 118);
            button2.Name = "button2";
            button2.Size = new Size(81, 26);
            button2.TabIndex = 4;
            button2.Text = "Refresh";
            button2.UseVisualStyleBackColor = true;
            // 
            // btndeleteitem
            // 
            btndeleteitem.Location = new Point(770, 118);
            btndeleteitem.Name = "btndeleteitem";
            btndeleteitem.Size = new Size(81, 26);
            btndeleteitem.TabIndex = 5;
            btndeleteitem.Text = "Delete Item";
            btndeleteitem.UseVisualStyleBackColor = true;
            btndeleteitem.Click += btndeleteitem_Click;
            // 
            // radioButtonMountain
            // 
            radioButtonMountain.AutoSize = true;
            radioButtonMountain.Location = new Point(273, 88);
            radioButtonMountain.Name = "radioButtonMountain";
            radioButtonMountain.Size = new Size(77, 19);
            radioButtonMountain.TabIndex = 6;
            radioButtonMountain.TabStop = true;
            radioButtonMountain.Text = "Mountain";
            radioButtonMountain.UseVisualStyleBackColor = true;
            // 
            // radioButtonRoad
            // 
            radioButtonRoad.AutoSize = true;
            radioButtonRoad.Location = new Point(273, 113);
            radioButtonRoad.Name = "radioButtonRoad";
            radioButtonRoad.Size = new Size(52, 19);
            radioButtonRoad.TabIndex = 7;
            radioButtonRoad.TabStop = true;
            radioButtonRoad.Text = "Road";
            radioButtonRoad.UseVisualStyleBackColor = true;
            radioButtonRoad.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // DataGridItems
            // 
            DataGridItems.BackgroundColor = SystemColors.Control;
            DataGridItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridItems.Location = new Point(273, 214);
            DataGridItems.Name = "DataGridItems";
            DataGridItems.Size = new Size(630, 224);
            DataGridItems.TabIndex = 19;
            // 
            // exitbtn
            // 
            exitbtn.BackColor = SystemColors.Control;
            exitbtn.Location = new Point(18, 412);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(92, 23);
            exitbtn.TabIndex = 23;
            exitbtn.Text = "Log Out";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += exitbtn_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Control;
            button6.Location = new Point(39, 340);
            button6.Name = "button6";
            button6.Size = new Size(92, 23);
            button6.TabIndex = 22;
            button6.Text = "Products";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.Location = new Point(39, 298);
            button5.Name = "button5";
            button5.Size = new Size(92, 23);
            button5.TabIndex = 21;
            button5.Text = "Accessories";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.Control;
            button4.Location = new Point(39, 258);
            button4.Name = "button4";
            button4.Size = new Size(92, 23);
            button4.TabIndex = 20;
            button4.Text = "Dashboard";
            button4.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(284, 70);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 24;
            label1.Text = "Bike Category:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(416, 70);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 25;
            label2.Text = "Item Type:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(579, 70);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 26;
            label3.Text = "Item Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(744, 70);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 27;
            label4.Text = "Item Quantity:";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaption;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 162);
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(770, 172);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 36);
            btnRefresh.TabIndex = 29;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(923, 450);
            Controls.Add(btnRefresh);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(exitbtn);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(DataGridItems);
            Controls.Add(radioButtonRoad);
            Controls.Add(radioButtonMountain);
            Controls.Add(btndeleteitem);
            Controls.Add(button2);
            Controls.Add(btnAddItem);
            Controls.Add(TBitemQuantityNumeric);
            Controls.Add(TBitemName);
            Controls.Add(TBitemType);
            Name = "Dashboard";
            Text = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)TBitemQuantityNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)DataGridItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TBitemType;
        private TextBox TBitemName;
        private NumericUpDown TBitemQuantityNumeric;
        private Button btnAddItem;
        private Button button2;
        private Button btndeleteitem;
        private RadioButton radioButtonMountain;
        private RadioButton radioButtonRoad;
        private DataGridView DataGridItems;
        private Button exitbtn;
        private Button button6;
        private Button button5;
        private Button button4;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private Button btnRefresh;
    }
}