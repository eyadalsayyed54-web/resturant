namespace Resturant_Project_VS2022
{
    partial class Form4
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
            Receipt = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            label6 = new Label();
            panel1 = new Panel();
            btnIncrease = new Button();
            btnDecrease = new Button();
            btnDelete = new Button();
            btnClearCart = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Receipt
            // 
            Receipt.Font = new Font("Segoe UI", 11F);
            Receipt.FormattingEnabled = true;
            Receipt.ItemHeight = 20;
            Receipt.Location = new Point(12, 64);
            Receipt.Margin = new Padding(3, 2, 3, 2);
            Receipt.Name = "Receipt";
            Receipt.RightToLeft = RightToLeft.Yes;
            Receipt.Size = new Size(319, 104);
            Receipt.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(19, 13);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 1;
            label1.Text = "عدد الأصناف";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(19, 41);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 2;
            label2.Text = "عدد الوجبات";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(208, 13);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 3;
            label3.Text = "المجموع";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(208, 50);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 4;
            label4.Text = "الضريبة";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(104, 89);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 5;
            label5.Text = "الإجمالي";
            // 
            // button1
            // 
            button1.Location = new Point(129, 305);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(82, 22);
            button1.TabIndex = 6;
            button1.Text = "تاكيد الطلب";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(146, 25);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 7;
            label6.Text = "الفاتورة";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(12, 193);
            panel1.Name = "panel1";
            panel1.Size = new Size(319, 110);
            panel1.TabIndex = 8;
            // 
            // btnIncrease
            // 
            btnIncrease.Location = new Point(193, 169);
            btnIncrease.Name = "btnIncrease";
            btnIncrease.Size = new Size(75, 23);
            btnIncrease.TabIndex = 9;
            btnIncrease.Text = "+";
            btnIncrease.UseVisualStyleBackColor = true;
            btnIncrease.Click += btnIncrease_Click;
            // 
            // btnDecrease
            // 
            btnDecrease.Location = new Point(66, 168);
            btnDecrease.Name = "btnDecrease";
            btnDecrease.Size = new Size(75, 23);
            btnDecrease.TabIndex = 10;
            btnDecrease.Text = "-";
            btnDecrease.UseVisualStyleBackColor = true;
            btnDecrease.Click += btnDecrease_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(146, 169);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(41, 23);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "ازالة";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(285, 305);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(46, 23);
            btnClearCart.TabIndex = 12;
            btnClearCart.Text = "تفريغ";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(122, 17, 17);
            ClientSize = new Size(343, 338);
            Controls.Add(btnClearCart);
            Controls.Add(btnDelete);
            Controls.Add(btnDecrease);
            Controls.Add(btnIncrease);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(Receipt);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Receipt;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private Label label6;
        private Panel panel1;
        private Button btnIncrease;
        private Button btnDecrease;
        private Button btnDelete;
        private Button btnClearCart;
    }
}