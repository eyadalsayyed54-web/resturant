using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Resturant_Project_VS2022
{
    public partial class Edit_profile : Form
    {
        private string usernameToEdit;
        private string currentImagePath = "";
        private string originalUsername;

        public string UpdatedUsername { get; private set; }

        // ==================== Constructor ====================

        public Edit_profile(string username)
        {
            InitializeComponent();
            this.usernameToEdit = username;
            this.originalUsername = username;
            this.UpdatedUsername = username;

            LoadUserData();
            ApplyCircularMask(pictureBox_Currentpfp);
            ApplyCircularMask(pictureBox1);

            // Hook up cancel button event
            button_Cancel.Click += button_Cancel_Click;
        }

        // ==================== Check Username Availability ====================

        private bool IsUsernameAvailable(string username)
        {
            if (username.Equals(originalUsername, StringComparison.OrdinalIgnoreCase))
                return true;

            string filePath = CartHelper.GetDatabasePath();
            if (!File.Exists(filePath)) return true;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length > 0 && parts[0].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }

        // ==================== Load User Data ====================

        private void LoadUserData()
        {
            string filePath = CartHelper.GetDatabasePath();
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 5 && parts[0].Equals(usernameToEdit, StringComparison.OrdinalIgnoreCase))
                {
                    textBox_Username.Text = parts[0];
                    textBox_Email.Text = parts[1];
                    textBox_Password.Text = parts[2];
                    currentImagePath = parts[4];

                    if (File.Exists(currentImagePath))
                    {
                        pictureBox_Currentpfp.Image = Image.FromFile(currentImagePath);
                    }
                    else
                    {
                        var img = Properties.Resources.ResourceManager.GetObject(currentImagePath);
                        pictureBox_Currentpfp.Image = (img is Image i) ? i : Properties.Resources.default_pic;
                    }

                    ApplyCircularMask(pictureBox_Currentpfp);
                    break;
                }
            }
        }

        // ==================== Circular Mask Helper ====================

        private void ApplyCircularMask(PictureBox pb)
        {
            if (pb.Width == 0 || pb.Height == 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, pb.Width, pb.Height);
                pb.Region = new Region(path);
            }
        }

        // ==================== Change Profile Picture ====================

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox_Currentpfp.Image = Image.FromFile(openFileDialog1.FileName);
                    currentImagePath = openFileDialog1.FileName;
                    ApplyCircularMask(pictureBox_Currentpfp);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء تحميل الصورة: {ex.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== Cancel Button ====================

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            // Close without saving - no double confirmation
            this.Close();
        }

        // ==================== Submit/Save Button ====================

        private void button1_Click(object sender, EventArgs e)
        {
            string newUsername = textBox_Username.Text.Trim();
            string newEmail = textBox_Email.Text.Trim();
            string newPassword = textBox_Password.Text.Trim();

            // Validate all fields
            if (string.IsNullOrWhiteSpace(newUsername) ||
                string.IsNullOrWhiteSpace(newEmail) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("يرجى ملء جميع الحقول!", "حقول فارغة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate email format
            if (!newEmail.Contains("@") || !newEmail.Contains("."))
            {
                MessageBox.Show("يرجى إدخال بريد إلكتروني صالح!", "بريد غير صالح",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate password length
            if (newPassword.Length < 6)
            {
                MessageBox.Show("يجب أن تكون كلمة المرور 6 خانات على الأقل!", "كلمة مرور ضعيفة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check username availability
            if (!IsUsernameAvailable(newUsername))
            {
                MessageBox.Show("اسم المستخدم هذا مأخوذ بالفعل! يرجى اختيار اسم آخر.", "اسم مستخدم مكرر",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string filePath = CartHelper.GetDatabasePath();
            if (!File.Exists(filePath))
            {
                MessageBox.Show("لم يتم العثور على قاعدة البيانات!", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<string> lines = File.ReadAllLines(filePath).ToList();

            // Update user record
            for (int i = 0; i < lines.Count; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length >= 5 && parts[0].Equals(usernameToEdit, StringComparison.OrdinalIgnoreCase))
                {
                    string gender = parts.Length >= 4 ? parts[3] : "Male";
                    lines[i] = $"{newUsername}|{newEmail}|{newPassword}|{gender}|{currentImagePath}";
                    break;
                }
            }

            try
            {
                File.WriteAllLines(filePath, lines);
                UpdatedUsername = newUsername;
                MessageBox.Show("تم تحديث البيانات بنجاح!", "تعديل ناجح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء الحفظ: {ex.Message}", "خطأ في النظام",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}