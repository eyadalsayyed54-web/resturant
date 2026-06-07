using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class Form4 : Form
    {
        // Menu prices dictionary
        private Dictionary<string, double> menuPrices = new Dictionary<string, double>()
        {
            { "مقلوبة", 4.50 }, { "صيادية", 5.00 }, { "منسف", 6.00 }, { "كباب مشكل", 5.50 },
            { "ورق عنب وكوسا", 4.00 }, { "اوزي صرر", 6.50 }, { "مسخن بلدي", 5.00 },
            { "فخارة لحم", 5.50 }, { "شيش برك", 4.50 }, { "حمص باللحمة", 2.50 },
            { "متبل باذنجان", 2.00 }, { "فتوش", 1.50 }, { "تبولة لبنانية", 1.50 },
            { "كبة مقلية", 3.00 }, { "سمبوسك جبنة", 2.50 }, { "كنافة نابلسية", 2.50 },
            { "عصير ليمون نعناع", 1.50 }, { "شراب الورد", 1.50 }
        };

        // Shared cart data from Form1
        private Dictionary<string, int> cart;

        // Track currently selected item in ListBox
        private string selectedFoodName = "";

        public Form4(Dictionary<string, int> cart = null)
        {
            InitializeComponent();
            this.cart = cart ?? new Dictionary<string, int>();

            // Hook up selection event
            Receipt.SelectedIndexChanged += Receipt_SelectedIndexChanged;

            // Hook up clear cart button event
            btnClearCart.Click += btnClearCart_Click;
        }

        // ==================== Load Event ====================

        private void Form4_Load(object sender, EventArgs e)
        {
            RefreshReceipt();
        }

        // ==================== Track Selected Item ====================

        private void Receipt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Receipt.SelectedItem != null)
            {
                string selectedText = Receipt.SelectedItem.ToString();
                // Extract food name from the receipt line (format: "name | العدد: X | XX.XX JOD")
                int pipeIndex = selectedText.IndexOf(" |");
                if (pipeIndex > 0)
                {
                    selectedFoodName = selectedText.Substring(0, pipeIndex).Trim();
                }
            }
        }

        // ==================== Refresh Receipt ====================

        private void RefreshReceipt()
        {
            Receipt.Items.Clear();

            if (cart == null || cart.Count == 0)
            {
                Receipt.Items.Add("⚠️ سلة المشتريات فارغة");
                Receipt.Items.Add("أضف بعض الأطباق من القائمة");
                ResetTotals();
                selectedFoodName = "";
                return;
            }

            double subtotal = 0;
            int totalMeals = 0;

            foreach (var item in cart)
            {
                string name = item.Key;
                int qty = item.Value;

                if (menuPrices.ContainsKey(name))
                {
                    double price = menuPrices[name];
                    double total = qty * price;

                    subtotal += total;
                    totalMeals += qty;

                    Receipt.Items.Add($"{name}  |  العدد: {qty}  |  \u200E{total:0.00} JOD");
                }
            }

            double tax = subtotal * 0.16;
            double finalTotal = subtotal + tax;

            label1.Text = $"عدد الأصناف: {cart.Count}";
            label2.Text = $"عدد الوجبات: {totalMeals}";
            label3.Text = $"المجموع: \u200E{subtotal:0.00} JOD";
            label4.Text = $"الضريبة: \u200E{tax:0.00} JOD";
            label5.Text = $"الإجمالي:   \u200E{finalTotal:0.00} JOD";
        }

        // ==================== Reset Totals ====================

        private void ResetTotals()
        {
            label1.Text = "عدد الأصناف: 0";
            label2.Text = "عدد الوجبات: 0";
            label3.Text = "المجموع: 0.00 JOD";
            label4.Text = "الضريبة: 0.00 JOD";
            label5.Text = "الإجمالي: 0.00 JOD";
        }

        // ==================== Increase Button (+) ====================

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFoodName))
            {
                MessageBox.Show("الرجاء اختيار صنف أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.ContainsKey(selectedFoodName))
                cart[selectedFoodName]++;
            else
                cart.Add(selectedFoodName, 1);

            RefreshReceipt();

            // Reselect the same item to maintain selection
            for (int i = 0; i < Receipt.Items.Count; i++)
            {
                if (Receipt.Items[i].ToString().StartsWith(selectedFoodName))
                {
                    Receipt.SelectedIndex = i;
                    break;
                }
            }
        }

        // ==================== Decrease Button (-) ====================

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFoodName))
            {
                MessageBox.Show("الرجاء اختيار صنف أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.ContainsKey(selectedFoodName))
            {
                cart[selectedFoodName]--;
                if (cart[selectedFoodName] <= 0)
                {
                    cart.Remove(selectedFoodName);
                    selectedFoodName = "";
                }
                RefreshReceipt();
            }
        }

        // ==================== Delete Button (إزالة) ====================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFoodName))
            {
                MessageBox.Show("الرجاء اختيار صنف أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.ContainsKey(selectedFoodName))
            {
                cart.Remove(selectedFoodName);
                selectedFoodName = "";
                RefreshReceipt();
            }
        }

        // ==================== Clear Cart Button (تفريغ السلة) ====================

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            // Check if cart is already empty
            if (cart.Count == 0)
            {
                MessageBox.Show("السلة فارغة بالفعل!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ask for confirmation before clearing
            DialogResult result = MessageBox.Show("هل أنت متأكد من تفريغ السلة بالكامل؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                cart.Clear();
                selectedFoodName = "";
                RefreshReceipt();
                MessageBox.Show("تم تفريغ السلة بنجاح!", "تم التنفيذ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== Checkout Button (تأكيد الطلب) ====================

        public void button1_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("سلة المشتريات فارغة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cart.Clear();
            MessageBox.Show("تم إنهاء الطلب بنجاح. شكراً لزيارتكم مطعم الإيوان!", "نجاح الدفع", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}