namespace Resturant_Project_VS2022
{
    partial class Form2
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
            pictureBox1 = new PictureBox();
            label_UserName = new Label();
            textBox_Username = new TextBox();
            textBox_Password = new TextBox();
            label_Pasword = new Label();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.AL_IWAN_Logo;
            pictureBox1.Location = new Point(10, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(302, 428);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label_UserName
            // 
            label_UserName.AutoSize = true;
            label_UserName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label_UserName.ForeColor = Color.White;
            label_UserName.Location = new Point(71, 126);
            label_UserName.Name = "label_UserName";
            label_UserName.Size = new Size(109, 25);
            label_UserName.TabIndex = 1;
            label_UserName.Text = "User Name";
            // 
            // textBox_Username
            // 
            textBox_Username.Location = new Point(76, 161);
            textBox_Username.Name = "textBox_Username";
            textBox_Username.Size = new Size(188, 23);
            textBox_Username.TabIndex = 2;
            // 
            // textBox_Password
            // 
            textBox_Password.Location = new Point(76, 234);
            textBox_Password.Name = "textBox_Password";
            textBox_Password.Size = new Size(185, 23);
            textBox_Password.TabIndex = 4;
            textBox_Password.UseSystemPasswordChar = true;
            // 
            // label_Pasword
            // 
            label_Pasword.AutoSize = true;
            label_Pasword.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label_Pasword.ForeColor = Color.White;
            label_Pasword.Location = new Point(71, 206);
            label_Pasword.Name = "label_Pasword";
            label_Pasword.Size = new Size(97, 25);
            label_Pasword.TabIndex = 3;
            label_Pasword.Text = "Password";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13F);
            button1.Location = new Point(76, 293);
            button1.Name = "button1";
            button1.Size = new Size(85, 30);
            button1.TabIndex = 5;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(51, 354);
            label1.Name = "label1";
            label1.Size = new Size(158, 19);
            label1.TabIndex = 6;
            label1.Text = "Dont have an account?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Gold;
            label2.Location = new Point(206, 354);
            label2.Name = "label2";
            label2.Size = new Size(55, 19);
            label2.TabIndex = 7;
            label2.Text = "Sign up";
            label2.Click += label2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.White;
            pictureBox2.Image = Properties.Resources.Show_Pass;
            pictureBox2.Location = new Point(231, 236);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 18);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Form2
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(122, 17, 17);
            ClientSize = new Size(320, 450);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(textBox_Password);
            Controls.Add(label_Pasword);
            Controls.Add(textBox_Username);
            Controls.Add(label_UserName);
            Controls.Add(pictureBox1);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Login Page";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label_UserName;
        private TextBox textBox_Username;
        private TextBox textBox_Password;
        private Label label_Pasword;
        private Button button1;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox2;
    }
}