using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public static class CartHelper
    {
        // ==================== Menu Prices Dictionary ====================

        public static readonly Dictionary<string, double> MenuPrices = new Dictionary<string, double>()
        {
            { "مقلوبة", 4.50 },
            { "صيادية", 5.00 },
            { "منسف", 6.00 },
            { "كباب مشكل", 5.50 },
            { "ورق عنب وكوسا", 4.00 },
            { "اوزي صرر", 6.50 },
            { "مسخن بلدي", 5.00 },
            { "فخارة لحم", 5.50 },
            { "شيش برك", 4.50 },
            { "حمص باللحمة", 2.50 },
            { "متبل باذنجان", 2.00 },
            { "فتوش", 1.50 },
            { "تبولة لبنانية", 1.50 },
            { "كبة مقلية", 3.00 },
            { "سمبوسك جبنة", 2.50 },
            { "كنافة نابلسية", 2.50 },
            { "عصير ليمون نعناع", 1.50 },
            { "شراب الورد", 1.50 }
        };

        // ==================== Food Images Dictionary ====================

        private static Dictionary<string, Image> foodImages = new Dictionary<string, Image>();

        // ==================== Static Constructor ====================

        static CartHelper()
        {
            try
            {
                // Main Dishes
                foodImages.Add("مقلوبة", Properties.Resources.magloba);
                foodImages.Add("صيادية", Properties.Resources.syadeh);
                foodImages.Add("منسف", Properties.Resources.Mansaf);
                foodImages.Add("كباب مشكل", Properties.Resources.Kabab_mix);

                // Traditional Mains
                foodImages.Add("ورق عنب وكوسا", Properties.Resources.Mahashe);
                foodImages.Add("اوزي صرر", Properties.Resources.Auzi);
                foodImages.Add("مسخن بلدي", Properties.Resources.msakhan);
                foodImages.Add("فخارة لحم", Properties.Resources.fkharet_lahm);
                foodImages.Add("شيش برك", Properties.Resources.shoshbarak);

                // Appetizers & Mezza
                foodImages.Add("حمص باللحمة", Properties.Resources.hommos_meat);
                foodImages.Add("متبل باذنجان", Properties.Resources.mtabal);
                foodImages.Add("فتوش", Properties.Resources.fatosh);
                foodImages.Add("تبولة لبنانية", Properties.Resources.taboleh);
                foodImages.Add("كبة مقلية", Properties.Resources.kobeh);
                foodImages.Add("سمبوسك جبنة", Properties.Resources.sambosek);

                // Desserts & Drinks
                foodImages.Add("كنافة نابلسية", Properties.Resources.knafeh);
                foodImages.Add("عصير ليمون نعناع", Properties.Resources.lemon_juice);
                foodImages.Add("شراب الورد", Properties.Resources.ward_juice);
            }
            catch (Exception)
            {
                // Fallback handled gracefully - images will default to Empty_Cart
            }
        }

        // ==================== Get Database Path ====================

        /// <summary>
        /// Returns the path to the credentials.txt file.
        /// First checks the project root directory (development mode),
        /// then falls back to the startup path (build folder).
        /// </summary>
        public static string GetDatabasePath()
        {
            // Look for credentials.txt in the project root directory (development mode)
            string rootPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\.."));
            string rootFile = Path.Combine(rootPath, "credentials.txt");

            if (File.Exists(rootFile))
            {
                return rootFile;
            }

            // Fallback to startup path (build folder)
            return Path.Combine(Application.StartupPath, "credentials.txt");
        }

        // ==================== Get Food Image ====================

        /// <summary>
        /// Returns the image for the specified food item.
        /// If no image is found, returns the empty cart image.
        /// </summary>
        public static Image GetFoodImage(string foodName)
        {
            if (foodImages.ContainsKey(foodName))
            {
                return foodImages[foodName];
            }
            return Properties.Resources.Empty_Cart;
        }

        // ==================== Get Food Price ====================

        /// <summary>
        /// Returns the price for the specified food item.
        /// If no price is found, returns 0.00.
        /// </summary>
        public static double GetFoodPrice(string foodName)
        {
            if (MenuPrices.ContainsKey(foodName))
            {
                return MenuPrices[foodName];
            }
            return 0.00;
        }
    }
}