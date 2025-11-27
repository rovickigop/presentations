namespace presentations
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pictureBox1 = new PictureBox();
            TBuser = new TextBox();
            TBpass = new TextBox();
            Login = new Button();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(294, 59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 162);
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // TBuser
            // 
            TBuser.Location = new Point(318, 267);
            TBuser.Name = "TBuser";
            TBuser.Size = new Size(142, 23);
            TBuser.TabIndex = 28;
            // 
            // TBpass
            // 
            TBpass.Location = new Point(318, 312);
            TBpass.Name = "TBpass";
            TBpass.Size = new Size(142, 23);
            TBpass.TabIndex = 29;
            // 
            // Login
            // 
            Login.BackColor = SystemColors.Control;
            Login.Location = new Point(346, 352);
            Login.Name = "Login";
            Login.Size = new Size(92, 25);
            Login.TabIndex = 30;
            Login.Text = "login";
            Login.UseVisualStyleBackColor = false;
            Login.Click += btnLogin_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(318, 294);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 31;
            label2.Text = "Password:";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(318, 249);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 32;
            label1.Text = "Username:";
            label1.Click += label1_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(Login);
            Controls.Add(TBpass);
            Controls.Add(TBuser);
            Controls.Add(pictureBox1);
            Name = "LoginForm";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox TBuser;
        private TextBox TBpass;
        private Button Login;
        private Label label2;
        private Label label1;
    }
}