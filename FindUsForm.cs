using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class FindUsForm : Form
    {
        public FindUsForm()
        {
            InitializeComponent();

            // Make picturebox clickable
            pictureBoxMap.Cursor = Cursors.Hand;
            pictureBoxMap.Click += PictureBoxMap_Click!;

            // Optional: Add a background text or color so user knows it's clickable
            pictureBoxMap.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Hook up social media buttons
            pictureBox_ToInstagram.Click += PictureBox_ToInstagram_Click!;
            pictureBox_ToFacebook.Click += PictureBox_ToFacebook_Click!;
        }

        private void PictureBoxMap_Click(object? sender, EventArgs e)
        {
            // Opens University of Petra in Google Maps
            string url = "https://www.google.com/maps/search/?api=1&query=University+of+Petra+Amman+Jordan";

            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PictureBox_ToInstagram_Click(object? sender, EventArgs e)
        {
            // University of Petra Instagram page
            string url = "https://www.instagram.com/universityofpetra/";

            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PictureBox_ToFacebook_Click(object? sender, EventArgs e)
        {
            // University of Petra Facebook page
            string url = "https://www.facebook.com/UniversityOfPetra/";

            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}