using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class Form1 : Form
    {
        private Dictionary<string, int> shoppingCart = new Dictionary<string, int>();
        private bool isUserLoggedIn = false;
        private string currentUsername = "";
        private int imageCounter = 1;

        public Form1()
        {
            InitializeComponent();
            ApplyRoundedCorners(label_MostSelling, 20);
            //UpdateCartUI();
        }

        // ==================== Helper Methods ====================

        private void AddToCart(string itemName)
        {
            if (shoppingCart.ContainsKey(itemName))
                shoppingCart[itemName]++;
            else
                shoppingCart.Add(itemName, 1);
            UpdateCartUI();
        }

        private void RemoveFromCart(string itemName)
        {
            if (shoppingCart.ContainsKey(itemName))
            {
                shoppingCart[itemName]--;
                if (shoppingCart[itemName] <= 0)
                    shoppingCart.Remove(itemName);
            }
            UpdateCartUI();
        }

        public void UpdateCartUI()
        {
            pictureBox_Cart.Image = (shoppingCart.Count > 0) ? Properties.Resources.Full_cart : Properties.Resources.Empty_Cart;

            SyncHomeItem("مقلوبة", button_Decreasement1, label_Count1, button_Increasement1);
            SyncHomeItem("صيادية", button_Decreasement2, label_Count2, button_Increasement2);
            SyncHomeItem("منسف", button_Decreasement3, label_Count3, button_Increasement3);
            SyncHomeItem("كباب مشكل", button_Decreasement4, label_Count4, button_Increasement4);
            SyncHomeItem("فتوش", button_Decreasement5, label_Count5, button_Increasement5);
            SyncHomeItem("اوزي صرر", button_Decreasement6, label_Count6, button_Increasement6);
        }

        private void SyncHomeItem(string itemName, Button btnDec, Label lblCount, Button btnInc)
        {
            bool inCart = shoppingCart.ContainsKey(itemName) && shoppingCart[itemName] > 0;
            btnDec.Visible = inCart;
            lblCount.Visible = inCart;
            btnInc.Visible = inCart;
            lblCount.Text = inCart ? shoppingCart[itemName].ToString() : "0";
        }

        // ==================== Navigation & Top Bar ====================

        private void pictureBox_Profile_Click(object sender, EventArgs e)
        {
            if (isUserLoggedIn)
            {
                Edit_profile editForm = new Edit_profile(currentUsername);
                editForm.ShowDialog();
                if (!string.IsNullOrEmpty(editForm.UpdatedUsername))
                    currentUsername = editForm.UpdatedUsername;
                UpdateProfilePicture(currentUsername);
            }
            else
            {
                Form2 f2 = new Form2();
                f2.ShowDialog();
                if (f2.IsLoggedIn)
                {
                    isUserLoggedIn = true;
                    currentUsername = f2.LoggedInUsername;
                    UpdateProfilePicture(currentUsername);
                }
            }
        }

        private void button_Menu_Click(object sender, EventArgs e)
        {
            FoodGalleryForm gallery = new FoodGalleryForm(shoppingCart, pictureBox_Cart);
            gallery.ShowDialog();
            UpdateCartUI();
        }

        private void button_Reservation_Click(object sender, EventArgs e)
        {
            ReservationsForm reservationWindow = new ReservationsForm();
            reservationWindow.ShowDialog();
        }

        private void pictureBox_Cart_Click(object sender, EventArgs e)
        {
            Form cartWindow = new Form4(shoppingCart);
            cartWindow.ShowDialog();
            UpdateCartUI();
        }

        // ==================== Carousel Slideshow ====================

        private void SlideShow_Tick(object sender, EventArgs e)
        {
            imageCounter++;
            if (imageCounter > 3) imageCounter = 1;
            UpdateSlideshowImage();
        }

        private void pictureBox_next_Click(object sender, EventArgs e)
        {
            imageCounter++;
            if (imageCounter > 3) imageCounter = 1;
            UpdateSlideshowImage();
            SlideShow.Stop();
            SlideShow.Start();
        }

        private void pictureBox_prev_Click(object sender, EventArgs e)
        {
            imageCounter--;
            if (imageCounter < 1) imageCounter = 3;
            UpdateSlideshowImage();
            SlideShow.Stop();
            SlideShow.Start();
        }

        private void UpdateSlideshowImage()
        {
            if (imageCounter == 1) pictureBox_deals.Image = Properties.Resources.family_feast;
            else if (imageCounter == 2) pictureBox_deals.Image = Properties.Resources.match_night;
            else if (imageCounter == 3) pictureBox_deals.Image = Properties.Resources.Loyalty_Card;
        }

        // ==================== Menu Item Handlers ====================

        // Item 1: مقلوبة
        private void button_ATC1_Click(object sender, EventArgs e) => AddToCart("مقلوبة");
        private void button_Decreasement1_Click(object sender, EventArgs e) => RemoveFromCart("مقلوبة");
        private void button_Increasement1_Click(object sender, EventArgs e) => AddToCart("مقلوبة");

        // Item 2: صيادية
        private void button_ATC2_Click(object sender, EventArgs e) => AddToCart("صيادية");
        private void button_Decreasement2_Click(object sender, EventArgs e) => RemoveFromCart("صيادية");
        private void button_Increasement2_Click(object sender, EventArgs e) => AddToCart("صيادية");

        // Item 3: منسف
        private void button_ATC3_Click(object sender, EventArgs e) => AddToCart("منسف");
        private void button_Decreasement3_Click(object sender, EventArgs e) => RemoveFromCart("منسف");
        private void button4_Click(object sender, EventArgs e) => AddToCart("منسف"); // Increasement3

        // Item 4: كباب مشكل
        private void button_ATC4_Click(object sender, EventArgs e) => AddToCart("كباب مشكل");
        private void button_Decreasement4_Click(object sender, EventArgs e) => RemoveFromCart("كباب مشكل");
        private void button7_Click(object sender, EventArgs e) => AddToCart("كباب مشكل"); // Increasement4

        // Item 5: فتوش
        private void button_ATC5_Click(object sender, EventArgs e) => AddToCart("فتوش");
        private void button_Decreasement5_Click(object sender, EventArgs e) => RemoveFromCart("فتوش");
        private void button_Increasement5_Click(object sender, EventArgs e) => AddToCart("فتوش");

        // Item 6: اوزي صرر
        private void button_ATC6_Click(object sender, EventArgs e) => AddToCart("اوزي صرر");
        private void button_Decreasement6_Click(object sender, EventArgs e) => RemoveFromCart("اوزي صرر");
        private void button_Increasement6_Click(object sender, EventArgs e) => AddToCart("اوزي صرر");

        // ==================== Menu Strip ====================

        private void خروجToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isUserLoggedIn)
            {
                Edit_profile editForm = new Edit_profile(currentUsername);
                editForm.ShowDialog();
                if (!string.IsNullOrEmpty(editForm.UpdatedUsername))
                    currentUsername = editForm.UpdatedUsername;
                UpdateProfilePicture(currentUsername);
            }
            else
                MessageBox.Show("Please log in to edit your profile.");
        }

        private void تسجيلالخروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isUserLoggedIn)
            {
                isUserLoggedIn = false;
                currentUsername = "";
                pictureBox_Profile.Image = Properties.Resources.default_pic;
                ApplyCircularMask(pictureBox_Profile);
                MessageBox.Show("You have been signed out.");
            }
            else
                MessageBox.Show("You are not currently logged in.");
        }

        // ==================== Social Media ====================

        private void OpenUrl(string url)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open link: {ex.Message}", "Browser Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label_ToInstagram_Click(object sender, EventArgs e) => OpenUrl("https://www.instagram.com/");
        private void pictureBox_ToInstagram_Click(object sender, EventArgs e) => OpenUrl("https://www.instagram.com/");
        private void label_ToFacebook_Click(object sender, EventArgs e) => OpenUrl("https://www.facebook.com/");
        private void pictureBox_ToFacebook_Click(object sender, EventArgs e) => OpenUrl("https://www.facebook.com/");

        // ==================== Profile Picture ====================

        public void UpdateProfilePicture(string username)
        {
            string filePath = CartHelper.GetDatabasePath();
            if (!File.Exists(filePath)) return;

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 5 && parts[0].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    string imgPath = parts[4];
                    if (File.Exists(imgPath))
                        pictureBox_Profile.Image = Image.FromFile(imgPath);
                    else
                    {
                        var res = Properties.Resources.ResourceManager.GetObject(imgPath);
                        pictureBox_Profile.Image = (res is Image img) ? img : Properties.Resources.default_pic;
                    }
                    ApplyCircularMask(pictureBox_Profile);
                    break;
                }
            }
        }

        private void ApplyCircularMask(PictureBox pb)
        {
            if (pb.Width == 0 || pb.Height == 0) return;
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddEllipse(0, 0, pb.Width, pb.Height);
                pb.Region = new Region(path);
            }
        }

        // ==================== UI Helpers ====================

        private void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width == 0 || control.Height == 0) return;
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                control.Region = new Region(path);
            }
        }

        private void button_FindUs_Click(object sender, EventArgs e)
        {
            FindUsForm findUs = new FindUsForm();
            findUs.ShowDialog();

        }
    }
}