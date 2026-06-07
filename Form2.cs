using System;
using System.IO;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class Form2 : Form
    {
        // Shared data with Form1
        public bool IsLoggedIn { get; private set; } = false;
        public string UserProfilePic { get; private set; } = "default_pic";
        public string LoggedInUsername { get; private set; } = "";

        public Form2()
        {
            InitializeComponent();
        }

        // ==================== Login Logic ====================

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (string.IsNullOrWhiteSpace(textBox_Username.Text) || string.IsNullOrWhiteSpace(textBox_Password.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = CartHelper.GetDatabasePath();

            try
            {
                // Check if database exists
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("No accounts found. Please sign up first.", "System Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool loginSuccessful = false;
                string[] lines = File.ReadAllLines(filePath);

                // Search for matching username and password
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');

                    if (parts.Length >= 5)
                    {
                        string storedUsername = parts[0];
                        string storedPassword = parts[2];

                        if (storedUsername.Equals(textBox_Username.Text, StringComparison.OrdinalIgnoreCase) &&
                            storedPassword == textBox_Password.Text)
                        {
                            loginSuccessful = true;
                            LoggedInUsername = storedUsername;
                            UserProfilePic = parts[4];
                            break;
                        }
                    }
                }

                // Handle login result
                if (loginSuccessful)
                {
                    IsLoggedIn = true;
                    MessageBox.Show($"Welcome Back {LoggedInUsername}", "Login Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while reading the database: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== Toggle Password Visibility ====================

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (textBox_Password.UseSystemPasswordChar == true)
            {
                textBox_Password.UseSystemPasswordChar = false;
                pictureBox2.Image = Properties.Resources.Hide_Pass;
            }
            else
            {
                textBox_Password.UseSystemPasswordChar = true;
                pictureBox2.Image = Properties.Resources.Show_Pass;
            }
        }

        // ==================== Navigate to Sign Up Form ====================

        private void label2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.ShowDialog();
        }
    }
}