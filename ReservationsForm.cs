using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class ReservationsForm : Form
    {
        // File path for saving reservations
        private string reservationsFilePath;

        // ==================== Constructor ====================

        public ReservationsForm()
        {
            InitializeComponent();
            SetupFormLayout();
            PopulateTimeSlots();

            // Set up reservations file path
            reservationsFilePath = Path.Combine(Application.StartupPath, "reservations.txt");

            // Hook up button click event
            button_ConfirmReservation.Click += button_ConfirmReservation_Click;

            // Check availability when date or time changes
            dateTimePicker_Reservation.ValueChanged += (s, e) => CheckAvailability();
            comboBox_TimeSlots.SelectedIndexChanged += (s, e) => CheckAvailability();
        }

        // ==================== Setup Form Layout ====================

        private void SetupFormLayout()
        {
            // Form properties
            this.Text = "حجز طاولة - Al-Iwan";
            this.Size = new Size(540, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 249, 250);

            // Hide any existing label_Title from designer
            if (this.Controls.ContainsKey("label_Title"))
            {
                this.Controls["label_Title"].Visible = false;
            }

            // Heading Label
            Label lblHeading = new Label
            {
                Text = "حجز طاولة جديدة",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 0),
                Size = new Size(460, 40),
                Location = new Point(30, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Field Labels
            Label lblDate = new Label
            {
                Text = "تاريخ الحجز:",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(110, 25),
                Location = new Point(380, 92),
                RightToLeft = RightToLeft.Yes
            };

            Label lblTime = new Label
            {
                Text = "وقت الحجز:",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(110, 25),
                Location = new Point(380, 172),
                RightToLeft = RightToLeft.Yes
            };

            Label lblGuests = new Label
            {
                Text = "عدد الأفراد:",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(110, 25),
                Location = new Point(380, 252),
                RightToLeft = RightToLeft.Yes
            };

            Label lblNotes = new Label
            {
                Text = "ملاحظات خاصة:",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(110, 25),
                Location = new Point(380, 332),
                RightToLeft = RightToLeft.Yes
            };

            // Configure DateTimePicker
            dateTimePicker_Reservation.Size = new Size(320, 32);
            dateTimePicker_Reservation.Location = new Point(40, 90);
            dateTimePicker_Reservation.Font = new Font("Arial", 12);
            dateTimePicker_Reservation.MinDate = DateTime.Today;

            // Configure ComboBox
            comboBox_TimeSlots.Size = new Size(320, 32);
            comboBox_TimeSlots.Location = new Point(40, 170);
            comboBox_TimeSlots.Font = new Font("Arial", 12);
            comboBox_TimeSlots.DropDownStyle = ComboBoxStyle.DropDownList;

            // Configure NumericUpDown
            numericUpDown_Guests.Size = new Size(320, 32);
            numericUpDown_Guests.Location = new Point(40, 250);
            numericUpDown_Guests.Font = new Font("Arial", 12);
            numericUpDown_Guests.Minimum = 1;
            numericUpDown_Guests.Maximum = 20;
            numericUpDown_Guests.Value = 2;

            // Configure TextBox
            textBox_Notes.Size = new Size(320, 100);
            textBox_Notes.Location = new Point(40, 330);
            textBox_Notes.Font = new Font("Arial", 12);
            textBox_Notes.Multiline = true;
            textBox_Notes.ScrollBars = ScrollBars.Vertical;

            // Configure Confirm Button
            button_ConfirmReservation.Size = new Size(450, 50);
            button_ConfirmReservation.Location = new Point(40, 480);
            button_ConfirmReservation.Text = "تأكيد الحجز";
            button_ConfirmReservation.BackColor = Color.FromArgb(128, 0, 0);
            button_ConfirmReservation.ForeColor = Color.White;
            button_ConfirmReservation.Font = new Font("Arial", 14, FontStyle.Bold);
            button_ConfirmReservation.FlatStyle = FlatStyle.Flat;
            button_ConfirmReservation.FlatAppearance.BorderSize = 0;
            button_ConfirmReservation.Cursor = Cursors.Hand;

            // Add controls to form
            this.Controls.Add(lblHeading);
            this.Controls.Add(lblDate);
            this.Controls.Add(lblTime);
            this.Controls.Add(lblGuests);
            this.Controls.Add(lblNotes);
        }

        // ==================== Populate Time Slots ====================

        private void PopulateTimeSlots()
        {
            comboBox_TimeSlots.Items.Clear();

            string[] slots = {
                "01:00 PM", "02:00 PM", "03:00 PM", "04:00 PM",
                "05:00 PM", "06:00 PM", "07:00 PM", "08:00 PM",
                "09:00 PM", "10:00 PM", "11:00 PM"
            };

            comboBox_TimeSlots.Items.AddRange(slots);

            if (comboBox_TimeSlots.Items.Count > 0)
            {
                comboBox_TimeSlots.SelectedIndex = 0;
            }
        }

        // ==================== Check if Time Slot is Available ====================

        private bool IsTimeSlotAvailable(DateTime date, string time)
        {
            // If file doesn't exist, no reservations yet
            if (!File.Exists(reservationsFilePath))
                return true;

            string dateStr = date.ToString("yyyy-MM-dd");
            string[] lines = File.ReadAllLines(reservationsFilePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 2 && parts[0] == dateStr && parts[1] == time)
                {
                    return false; // Time slot is already booked
                }
            }
            return true; // Time slot is available
        }

        // ==================== Check and Update Availability ====================

        private void CheckAvailability()
        {
            DateTime selectedDate = dateTimePicker_Reservation.Value;
            string selectedTime = comboBox_TimeSlots.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedTime))
            {
                button_ConfirmReservation.Enabled = true;
                return;
            }

            bool isAvailable = IsTimeSlotAvailable(selectedDate, selectedTime);
            button_ConfirmReservation.Enabled = isAvailable;

            // Change button appearance based on availability
            if (isAvailable)
            {
                button_ConfirmReservation.BackColor = Color.FromArgb(128, 0, 0);
                button_ConfirmReservation.Text = "تأكيد الحجز";
            }
            else
            {
                button_ConfirmReservation.BackColor = Color.Gray;
                button_ConfirmReservation.Text = "❌ هذا الوقت محجوز";
            }
        }

        // ==================== Save Reservation to File ====================

        private void SaveReservationToFile(DateTime date, string time, int guests, string notes)
        {
            string dateStr = date.ToString("yyyy-MM-dd");
            string reservationTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Format: Date|Time|Guests|Notes|ReservedAt
            string reservationLine = $"{dateStr}|{time}|{guests}|{notes}|{reservationTime}";

            // Append to file (creates file if it doesn't exist)
            File.AppendAllText(reservationsFilePath, reservationLine + Environment.NewLine);
        }

        // ==================== Confirm Reservation Button Click ====================

        private void button_ConfirmReservation_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime selectedDate = dateTimePicker_Reservation.Value;
                string selectedTime = comboBox_TimeSlots.SelectedItem?.ToString() ?? "لم يتم اختيار وقت";
                int guestCount = (int)numericUpDown_Guests.Value;
                string specialNotes = textBox_Notes.Text.Trim();

                // Final availability check before saving
                if (!IsTimeSlotAvailable(selectedDate, selectedTime))
                {
                    MessageBox.Show("عذراً، هذا الوقت تم حجزه بالفعل. الرجاء اختيار وقت آخر.",
                        "وقت محجوز", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CheckAvailability();
                    return;
                }

                // Save to file
                SaveReservationToFile(selectedDate, selectedTime, guestCount, specialNotes);

                // Show success message (without file path)
                string reservationSummary =
                    $"✅ تم الحجز بنجاح!\n\n" +
                    $"📅 التاريخ: {selectedDate.ToString("yyyy-MM-dd")}\n" +
                    $"⏰ الوقت: {selectedTime}\n" +
                    $"👥 عدد الأفراد: {guestCount}\n" +
                    $"📝 ملاحظات: {(string.IsNullOrEmpty(specialNotes) ? "لا يوجد" : specialNotes)}";

                MessageBox.Show(reservationSummary, "تأكيد الحجز", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء الحجز: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}