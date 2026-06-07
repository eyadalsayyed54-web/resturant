namespace Resturant_Project_VS2022
{
    partial class Edit_profile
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            button_Submit = new Button();
            textBox_Password = new TextBox();
            label_Password = new Label();
            textBox_Email = new TextBox();
            label_Email = new Label();
            textBox_Username = new TextBox();
            label_Username = new Label();
            pictureBox_Currentpfp = new PictureBox();
            label1 = new Label();
            openFileDialog1 = new OpenFileDialog();
            button_Cancel = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Currentpfp).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(122, 17, 17);
            panel1.Controls.Add(button_Cancel);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button_Submit);
            panel1.Controls.Add(textBox_Password);
            panel1.Controls.Add(label_Password);
            panel1.Controls.Add(textBox_Email);
            panel1.Controls.Add(label_Email);
            panel1.Controls.Add(textBox_Username);
            panel1.Controls.Add(label_Username);
            panel1.Controls.Add(pictureBox_Currentpfp);
            panel1.Location = new Point(56, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(678, 529);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.Edit_pfp1;
            pictureBox1.Location = new Point(358, 131);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // button_Submit
            // 
            button_Submit.Location = new Point(349, 468);
            button_Submit.Name = "button_Submit";
            button_Submit.Size = new Size(87, 23);
            button_Submit.TabIndex = 8;
            button_Submit.Text = "حفظ التعديلات";
            button_Submit.UseVisualStyleBackColor = true;
            button_Submit.Click += button1_Click;
            // 
            // textBox_Password
            // 
            textBox_Password.Location = new Point(204, 377);
            textBox_Password.Name = "textBox_Password";
            textBox_Password.Size = new Size(277, 23);
            textBox_Password.TabIndex = 6;
            // 
            // label_Password
            // 
            label_Password.AutoSize = true;
            label_Password.Font = new Font("Segoe UI", 13F);
            label_Password.ForeColor = Color.White;
            label_Password.Location = new Point(148, 349);
            label_Password.Name = "label_Password";
            label_Password.Size = new Size(194, 25);
            label_Password.TabIndex = 5;
            label_Password.Text = "كلمة المرور / Password ";
            // 
            // textBox_Email
            // 
            textBox_Email.Location = new Point(204, 317);
            textBox_Email.Name = "textBox_Email";
            textBox_Email.Size = new Size(277, 23);
            textBox_Email.TabIndex = 4;
            // 
            // label_Email
            // 
            label_Email.AutoSize = true;
            label_Email.Font = new Font("Segoe UI", 13F);
            label_Email.ForeColor = Color.White;
            label_Email.Location = new Point(148, 289);
            label_Email.Name = "label_Email";
            label_Email.Size = new Size(191, 25);
            label_Email.TabIndex = 3;
            label_Email.Text = "البريد الإلكتروني / Email";
            // 
            // textBox_Username
            // 
            textBox_Username.Location = new Point(204, 259);
            textBox_Username.Name = "textBox_Username";
            textBox_Username.Size = new Size(277, 23);
            textBox_Username.TabIndex = 2;
            // 
            // label_Username
            // 
            label_Username.AutoSize = true;
            label_Username.Font = new Font("Segoe UI", 13F);
            label_Username.ForeColor = Color.White;
            label_Username.Location = new Point(148, 231);
            label_Username.Name = "label_Username";
            label_Username.Size = new Size(218, 25);
            label_Username.TabIndex = 1;
            label_Username.Text = "اسم المستخدم / Username";
            // 
            // pictureBox_Currentpfp
            // 
            pictureBox_Currentpfp.Image = Properties.Resources.default_pic;
            pictureBox_Currentpfp.Location = new Point(263, 18);
            pictureBox_Currentpfp.Name = "pictureBox_Currentpfp";
            pictureBox_Currentpfp.Size = new Size(153, 153);
            pictureBox_Currentpfp.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox_Currentpfp.TabIndex = 0;
            pictureBox_Currentpfp.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(304, 9);
            label1.Name = "label1";
            label1.Size = new Size(182, 25);
            label1.TabIndex = 7;
            label1.Text = "    إعدادات الحساب     ";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // button_Cancel
            // 
            button_Cancel.Location = new Point(234, 468);
            button_Cancel.Name = "button_Cancel";
            button_Cancel.Size = new Size(95, 23);
            button_Cancel.TabIndex = 9;
            button_Cancel.Text = "إلغاء";
            button_Cancel.UseVisualStyleBackColor = true;
            button_Cancel.Click += button_Cancel_Click;
            // 
            // Edit_profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 588);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Edit_profile";
            Text = "Edit_profile";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Currentpfp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox_Currentpfp;
        private TextBox textBox_Password;
        private Label label_Password;
        private TextBox textBox_Email;
        private Label label_Email;
        private TextBox textBox_Username;
        private Label label_Username;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button_Submit;
        private OpenFileDialog openFileDialog1;
        private Button button_Cancel;
    }
}