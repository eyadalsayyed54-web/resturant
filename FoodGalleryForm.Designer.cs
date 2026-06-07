namespace Resturant_Project_VS2022
{
    partial class FoodGalleryForm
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
            panel_Gallery = new Panel();
            SuspendLayout();
            // 
            // panel_Gallery
            // 
            panel_Gallery.AutoScroll = true;
            panel_Gallery.Location = new Point(20, 14);
            panel_Gallery.Margin = new Padding(3, 2, 3, 2);
            panel_Gallery.Name = "panel_Gallery";
            panel_Gallery.Size = new Size(752, 579);
            panel_Gallery.TabIndex = 0;
            panel_Gallery.Paint += panel_Gallery_Paint;
            // 
            // FoodGalleryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 604);
            Controls.Add(panel_Gallery);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FoodGalleryForm";
            Text = "FoodGalleryForm";
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_Gallery;
    }
}