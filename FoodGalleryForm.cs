using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class FoodGalleryForm : Form
    {
        // Grid Layout Settings
        private int columns = 3;
        private int cardWidth = 220;
        private int cardHeight = 270;
        private int spacing = 25;

        // References for shared cart state
        private Dictionary<string, int> sharedCart;
        private PictureBox mainCartIcon;

        public FoodGalleryForm(Dictionary<string, int> cart, PictureBox cartIcon)
        {
            InitializeComponent();

            this.sharedCart = cart;
            this.mainCartIcon = cartIcon;

            // Apply premium window styles
            this.Size = new Size(820, 700);
            this.Text = "معرض المأكولات - مطعم الإيوان";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Create dynamic navbar
            Panel navBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(122, 17, 17)
            };

            Label lblTitle = new Label
            {
                Text = "قائمة الطعام",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(300, 40),
                Location = new Point((800 - 300) / 2, 10),
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes
            };
            navBar.Controls.Add(lblTitle);

            // Add Cart PictureBox to top right
            PictureBox pbCart = new PictureBox
            {
                Name = "pictureBox_GalleryCart",
                Size = new Size(56, 46),
                Location = new Point(730, 7),
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand,
                Image = sharedCart.Count > 0 ? Properties.Resources.Full_cart : Properties.Resources.Empty_Cart
            };
            pbCart.Click += (s, e) =>
            {
                Form4 cartWindow = new Form4(sharedCart);
                cartWindow.ShowDialog();
                RefreshAllCards();
            };
            navBar.Controls.Add(pbCart);

            this.Controls.Add(navBar);

            // Position panel_Gallery below navBar
            panel_Gallery.Location = new Point(10, 65);
            panel_Gallery.Size = new Size(785, 580);
            panel_Gallery.BackColor = Color.FromArgb(248, 245, 242);

            // Render the gallery grid
            LoadGallery();
        }

        // ==================== Load Gallery ====================

        private void LoadGallery()
        {
            panel_Gallery.Controls.Clear();

            // Full menu catalog matching CartHelper.MenuPrices
            string[] menu = {
                "منسف", "مقلوبة", "صيادية", "كباب مشكل",
                "ورق عنب وكوسا", "اوزي صرر", "مسخن بلدي", "فخارة لحم", "شيش برك",
                "حمص باللحمة", "متبل باذنجان", "فتوش", "تبولة لبنانية", "كبة مقلية", "سمبوسك جبنة",
                "كنافة نابلسية", "عصير ليمون نعناع", "شراب الورد"
            };

            for (int i = 0; i < menu.Length; i++)
            {
                int row = i / columns;
                int col = i % columns;

                int xPos = (col * (cardWidth + spacing)) + spacing;
                int yPos = (row * (cardHeight + spacing)) + spacing;

                Panel newCard = CreateSingleFoodCard(menu[i]);
                newCard.Location = new Point(xPos, yPos);

                panel_Gallery.Controls.Add(newCard);
            }
        }

        // ==================== Create Food Card ====================

        private Panel CreateSingleFoodCard(string foodName)
        {
            // Base Card Container
            Panel card = new Panel
            {
                Name = "card_" + foodName,
                Tag = foodName,
                Size = new Size(cardWidth, cardHeight),
                BackColor = Color.White
            };

            card.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Color.FromArgb(230, 225, 220), ButtonBorderStyle.Solid);
            };

            // Food Image
            PictureBox pic = new PictureBox
            {
                Size = new Size(cardWidth - 20, 130),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(250, 250, 250),
                Image = CartHelper.GetFoodImage(foodName)
            };

            // Food Name
            Label lblName = new Label
            {
                Text = foodName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(cardWidth - 20, 30),
                Location = new Point(10, 145),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Food Price
            double price = CartHelper.GetFoodPrice(foodName);
            Label lblPrice = new Label
            {
                Name = "lblPrice",
                Text = $"{price:0.00} JOD",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.DimGray,
                Size = new Size(cardWidth - 20, 20),
                Location = new Point(10, 180),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Add to Cart Button
            Button btnAdd = new Button
            {
                Name = "btnAdd",
                Text = "Add to cart",
                Size = new Size(130, 35),
                Location = new Point((cardWidth - 130) / 2, 215),
                Tag = foodName,
                Cursor = Cursors.Hand,
                BackColor = Color.Khaki,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += AddToCart_Click;

            // Decrement Button
            Button btnDec = new Button
            {
                Name = "btnDec",
                Text = "-",
                Size = new Size(35, 35),
                Location = new Point((cardWidth - 130) / 2, 215),
                Tag = foodName,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnDec.FlatAppearance.BorderSize = 0;
            btnDec.Click += Decrement_Click;

            // Count Label
            Label lblCount = new Label
            {
                Name = "lblCount",
                Text = "0",
                Size = new Size(60, 35),
                Location = new Point(((cardWidth - 130) / 2) + 35, 215),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            // Increment Button
            Button btnInc = new Button
            {
                Name = "btnInc",
                Text = "+",
                Size = new Size(35, 35),
                Location = new Point(((cardWidth - 130) / 2) + 95, 215),
                Tag = foodName,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnInc.FlatAppearance.BorderSize = 0;
            btnInc.Click += Increment_Click;

            // Assemble card
            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnDec);
            card.Controls.Add(lblCount);
            card.Controls.Add(btnInc);

            // Render initial cart status
            RefreshCardState(card, foodName);

            return card;
        }

        // ==================== Refresh Single Card ====================

        private void RefreshCardState(Panel card, string foodName)
        {
            Button? btnAdd = card.Controls.Find("btnAdd", true).FirstOrDefault() as Button;
            Button? btnDec = card.Controls.Find("btnDec", true).FirstOrDefault() as Button;
            Button? btnInc = card.Controls.Find("btnInc", true).FirstOrDefault() as Button;
            Label? lblCount = card.Controls.Find("lblCount", true).FirstOrDefault() as Label;

            if (btnAdd == null || btnDec == null || btnInc == null || lblCount == null) return;

            bool inCart = sharedCart.ContainsKey(foodName) && sharedCart[foodName] > 0;
            if (inCart)
            {
                btnAdd.Visible = false;
                btnDec.Visible = true;
                btnInc.Visible = true;
                lblCount.Visible = true;
                lblCount.Text = sharedCart[foodName].ToString();
            }
            else
            {
                btnAdd.Visible = true;
                btnDec.Visible = false;
                btnInc.Visible = false;
                lblCount.Visible = false;
            }
        }

        // ==================== Refresh All Cards ====================

        private void RefreshAllCards()
        {
            foreach (Control control in panel_Gallery.Controls)
            {
                if (control is Panel card && card.Tag != null)
                {
                    string? foodName = card.Tag.ToString();
                    if (foodName != null)
                    {
                        RefreshCardState(card, foodName);
                    }
                }
            }
            UpdateCartIcons();
        }

        // ==================== Update Cart Icons ====================

        private void UpdateCartIcons()
        {
            Image cartImg = sharedCart.Count > 0 ? Properties.Resources.Full_cart : Properties.Resources.Empty_Cart;

            if (mainCartIcon != null)
            {
                mainCartIcon.Image = cartImg;
            }

            PictureBox? galleryCart = this.Controls.Find("pictureBox_GalleryCart", true).FirstOrDefault() as PictureBox;
            if (galleryCart != null)
            {
                galleryCart.Image = cartImg;
            }
        }

        // ==================== Cart Action Handlers ====================

        private void AddToCart_Click(object? sender, EventArgs e)
        {
            Button? clickedButton = sender as Button;
            if (clickedButton == null || clickedButton.Tag == null) return;
            string? foodName = clickedButton.Tag.ToString();
            if (foodName == null) return;

            if (sharedCart.ContainsKey(foodName))
                sharedCart[foodName]++;
            else
                sharedCart.Add(foodName, 1);

            UpdateCartIcons();

            if (clickedButton.Parent is Panel card)
            {
                RefreshCardState(card, foodName);
            }
        }

        private void Increment_Click(object? sender, EventArgs e)
        {
            Button? clickedButton = sender as Button;
            if (clickedButton == null || clickedButton.Tag == null) return;
            string? foodName = clickedButton.Tag.ToString();
            if (foodName == null) return;

            if (sharedCart.ContainsKey(foodName))
                sharedCart[foodName]++;
            else
                sharedCart.Add(foodName, 1);

            UpdateCartIcons();

            if (clickedButton.Parent is Panel card)
            {
                RefreshCardState(card, foodName);
            }
        }

        private void Decrement_Click(object? sender, EventArgs e)
        {
            Button? clickedButton = sender as Button;
            if (clickedButton == null || clickedButton.Tag == null) return;
            string? foodName = clickedButton.Tag.ToString();
            if (foodName == null) return;

            if (sharedCart.ContainsKey(foodName) && sharedCart[foodName] > 0)
            {
                sharedCart[foodName]--;
                if (sharedCart[foodName] <= 0)
                {
                    sharedCart.Remove(foodName);
                }
            }

            UpdateCartIcons();

            if (clickedButton.Parent is Panel card)
            {
                RefreshCardState(card, foodName);
            }
        }

        // ==================== Empty Paint Event (kept for designer compatibility) ====================

        private void panel_Gallery_Paint(object sender, PaintEventArgs e)
        {
            // Intentionally empty - kept for designer compatibility
        }
    }
}