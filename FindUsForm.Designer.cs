namespace Resturant_Project_VS2022
{
    partial class FindUsForm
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
            panel_Header = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            pictureBoxMap = new PictureBox();
            panel3 = new Panel();
            label3 = new Label();
            pictureBox_ToFacebook = new PictureBox();
            pictureBox_ToInstagram = new PictureBox();
            panel_Header.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMap).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_ToFacebook).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_ToInstagram).BeginInit();
            SuspendLayout();
            // 
            // panel_Header
            // 
            panel_Header.BackColor = Color.FromArgb(122, 17, 17);
            panel_Header.Controls.Add(label1);
            panel_Header.Dock = DockStyle.Top;
            panel_Header.Location = new Point(0, 0);
            panel_Header.Name = "panel_Header";
            panel_Header.Size = new Size(800, 46);
            panel_Header.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(321, 14);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 1;
            label1.Text = "موقعنا / Find Us";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(248, 245, 242);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(579, 61);
            panel1.Name = "panel1";
            panel1.Size = new Size(209, 295);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(6, 7);
            label2.Name = "label2";
            label2.Size = new Size(197, 275);
            label2.TabIndex = 0;
            label2.Text = "🏛️ University of Petra\r\n\r\n📍 Airport Rd, Amman\r\n\r\n☎️ +962 6 571 1111\r\n\r\n🕒 ساعات العمل\r\n\r\nالسبت - الخميس\r\n\r\n9:00 ص - 11:00 م";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(248, 245, 242);
            panel2.Controls.Add(pictureBoxMap);
            panel2.Location = new Point(12, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(347, 304);
            panel2.TabIndex = 2;
            // 
            // pictureBoxMap
            // 
            pictureBoxMap.Image = Properties.Resources.university_petra_map;
            pictureBoxMap.Location = new Point(3, 3);
            pictureBoxMap.Name = "pictureBoxMap";
            pictureBoxMap.Size = new Size(341, 298);
            pictureBoxMap.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMap.TabIndex = 4;
            pictureBoxMap.TabStop = false;
            pictureBoxMap.Click += PictureBoxMap_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(248, 245, 242);
            panel3.Controls.Add(pictureBox_ToFacebook);
            panel3.Controls.Add(pictureBox_ToInstagram);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(187, 371);
            panel3.Name = "panel3";
            panel3.Size = new Size(440, 67);
            panel3.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(183, 3);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 0;
            label3.Text = "تابعنا على";
            // 
            // pictureBox_ToFacebook
            // 
            pictureBox_ToFacebook.Image = Properties.Resources.Facebook;
            pictureBox_ToFacebook.Location = new Point(202, 31);
            pictureBox_ToFacebook.Name = "pictureBox_ToFacebook";
            pictureBox_ToFacebook.Size = new Size(28, 21);
            pictureBox_ToFacebook.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_ToFacebook.TabIndex = 6;
            pictureBox_ToFacebook.TabStop = false;
            pictureBox_ToFacebook.Click += PictureBox_ToFacebook_Click;
            // 
            // pictureBox_ToInstagram
            // 
            pictureBox_ToInstagram.Image = Properties.Resources.instagram;
            pictureBox_ToInstagram.Location = new Point(232, 31);
            pictureBox_ToInstagram.Name = "pictureBox_ToInstagram";
            pictureBox_ToInstagram.Size = new Size(28, 21);
            pictureBox_ToInstagram.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_ToInstagram.TabIndex = 5;
            pictureBox_ToInstagram.TabStop = false;
            pictureBox_ToInstagram.Click += PictureBox_ToInstagram_Click;
            // 
            // FindUsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel_Header);
            Name = "FindUsForm";
            Text = "FindUsForm";
            panel_Header.ResumeLayout(false);
            panel_Header.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxMap).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_ToFacebook).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_ToInstagram).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_Header;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Panel panel3;
        private PictureBox pictureBoxMap;
        private Label label3;
        private PictureBox pictureBox_ToFacebook;
        private PictureBox pictureBox_ToInstagram;
    }
}