namespace Resturant_Project_VS2022
{
    partial class ReservationsForm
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
            dateTimePicker_Reservation = new DateTimePicker();
            comboBox_TimeSlots = new ComboBox();
            numericUpDown_Guests = new NumericUpDown();
            textBox_Notes = new TextBox();
            button_ConfirmReservation = new Button();
            label_Title = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Guests).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker_Reservation
            // 
            dateTimePicker_Reservation.Location = new Point(0, 0);
            dateTimePicker_Reservation.MinDate = new DateTime(2026, 5, 18, 0, 0, 0, 0);
            dateTimePicker_Reservation.Name = "dateTimePicker_Reservation";
            dateTimePicker_Reservation.Size = new Size(250, 27);
            dateTimePicker_Reservation.TabIndex = 0;
            // 
            // comboBox_TimeSlots
            // 
            comboBox_TimeSlots.FormattingEnabled = true;
            comboBox_TimeSlots.Location = new Point(0, 59);
            comboBox_TimeSlots.Name = "comboBox_TimeSlots";
            comboBox_TimeSlots.Size = new Size(151, 28);
            comboBox_TimeSlots.TabIndex = 1;
            // 
            // numericUpDown_Guests
            // 
            numericUpDown_Guests.Location = new Point(1, 114);
            numericUpDown_Guests.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numericUpDown_Guests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_Guests.Name = "numericUpDown_Guests";
            numericUpDown_Guests.Size = new Size(150, 27);
            numericUpDown_Guests.TabIndex = 2;
            numericUpDown_Guests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // textBox_Notes
            // 
            textBox_Notes.Location = new Point(1, 171);
            textBox_Notes.Multiline = true;
            textBox_Notes.Name = "textBox_Notes";
            textBox_Notes.Size = new Size(125, 34);
            textBox_Notes.TabIndex = 3;
            // 
            // button_ConfirmReservation
            // 
            button_ConfirmReservation.Location = new Point(1, 249);
            button_ConfirmReservation.Name = "button_ConfirmReservation";
            button_ConfirmReservation.Size = new Size(207, 29);
            button_ConfirmReservation.TabIndex = 4;
            button_ConfirmReservation.Text = "Confirm Reservation";
            button_ConfirmReservation.UseVisualStyleBackColor = true;
            // 
            // label_Title
            // 
            label_Title.AutoSize = true;
            label_Title.Location = new Point(412, 9);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(50, 20);
            label_Title.TabIndex = 5;
            label_Title.Text = "label1";
            // 
            // ReservationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label_Title);
            Controls.Add(button_ConfirmReservation);
            Controls.Add(textBox_Notes);
            Controls.Add(numericUpDown_Guests);
            Controls.Add(comboBox_TimeSlots);
            Controls.Add(dateTimePicker_Reservation);
            Name = "ReservationsForm";
            Text = "ReservationsForm";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Guests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker_Reservation;
        private ComboBox comboBox_TimeSlots;
        private NumericUpDown numericUpDown_Guests;
        private TextBox textBox_Notes;
        private Button button_ConfirmReservation;
        private Label label_Title;
    }
}