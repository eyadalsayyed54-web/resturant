using System;
using System.IO;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        // ==================== Account Creation Logic ====================

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate required text fields (Username, Email, Password)
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate gender selection
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Please select a gender.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = CartHelper.GetDatabasePath();

            try
            {
                // Prevent duplicate usernames
                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length > 0 && parts[0].Equals(textBox1.Text, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This username is already taken. Please choose another.", "Username Taken",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // Prepare user data for saving
                string gender = radioButton1.Checked ? "Male" : "Female";
                string profilePicPath = "default_pic";
                string userData = $"{textBox1.Text}|{textBox2.Text}|{textBox3.Text}|{gender}|{profilePicPath}";

                // Prevent merging bug by ensuring file ends with a newline before saving
                if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
                {
                    string currentText = File.ReadAllText(filePath);
                    if (!currentText.EndsWith(Environment.NewLine))
                    {
                        File.AppendAllText(filePath, Environment.NewLine);
                    }
                }

                // Save the new account
                File.AppendAllText(filePath, userData + Environment.NewLine);

                MessageBox.Show($"Account created successfully for {textBox1.Text}!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving your account: {ex.Message}", "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== Toggle Password Visibility ====================

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (textBox3.UseSystemPasswordChar == true)
            {
                textBox3.UseSystemPasswordChar = false;
                pictureBox1.Image = Properties.Resources.Hide_Pass;
            }
            else
            {
                textBox3.UseSystemPasswordChar = true;
                pictureBox1.Image = Properties.Resources.Show_Pass;
            }
        }
    }
}