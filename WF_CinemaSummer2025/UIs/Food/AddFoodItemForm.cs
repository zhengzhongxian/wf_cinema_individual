using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using WF_CinemaSummer2025.OModels;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Food
{
    public partial class AddFoodItemForm : Form
    {
        private FoodService foodService;
        private string selectedImagePath;

        public AddFoodItemForm()
        {
            InitializeComponent();
            foodService = new FoodService();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Load categories
            cmbCategory.Items.AddRange(foodService.GetCategories().ToArray());
            cmbCategory.SelectedIndex = 0;
            chkIsAvailable.Checked = true;
        }

        private void TxtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Only allow digits and decimal point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Only allow one decimal point
            if (e.KeyChar == '.' && (sender as Guna2TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void TxtStockQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Only allow digits
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Chọn hình ảnh sản phẩm";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        selectedImagePath = openFileDialog.FileName;
                        picImagePreview.Image = new Bitmap(selectedImagePath);
                        btnSelectImage.Text = "✅ Đã chọn ảnh";
                        btnSelectImage.FillColor = Color.FromArgb(46, 204, 113);
                        btnSelectImage.FillColor2 = Color.FromArgb(39, 174, 96);
                    }
                    catch (Exception ex)
                    {
                        ErrorMessageForm.Show($"Lỗi khi tải hình ảnh: {ex.Message}", false);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            // Disable button to prevent double-click
            btnSave.Enabled = false;
            btnSave.Text = "⏳ Đang lưu...";

            try
            {
                System.Diagnostics.Debug.WriteLine("Creating new food item...");

                var newFoodItem = new FoodItem
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    Category = cmbCategory.SelectedItem.ToString(),
                    Price = decimal.Parse(txtPrice.Text),
                    StockQuantity = int.Parse(txtStockQuantity.Text),
                    IsAvailable = chkIsAvailable.Checked,
                    ImageUrl = selectedImagePath // In production, upload to cloud storage
                };

                System.Diagnostics.Debug.WriteLine("Calling foodService.AddFoodItem...");
                string result = foodService.AddFoodItem(newFoodItem);

                if (!string.IsNullOrEmpty(result))
                {
                    System.Diagnostics.Debug.WriteLine("Food item added successfully");
                    ErrorMessageForm.Show("Thêm đồ ăn thành công!", true);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Failed to add food item");
                    ErrorMessageForm.Show("Có lỗi xảy ra khi thêm đồ ăn. Vui lòng thử lại.", false);
                    btnSave.Enabled = true;
                    btnSave.Text = "💾 Lưu";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception in BtnSave_Click: {ex.Message}");
                ErrorMessageForm.Show($"Lỗi khi thêm đồ ăn: {ex.Message}", false);
                btnSave.Enabled = true;
                btnSave.Text = "💾 Lưu";
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ErrorMessageForm.Show("Vui lòng nhập tên đồ ăn/thức uống.", false);
                txtName.Focus();
                return false;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn danh mục.", false);
                cmbCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                ErrorMessageForm.Show("Vui lòng nhập giá hợp lệ (lớn hơn 0).", false);
                txtPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStockQuantity.Text) || !int.TryParse(txtStockQuantity.Text, out int stock) || stock < 0)
            {
                ErrorMessageForm.Show("Vui lòng nhập số lượng kho hợp lệ (>= 0).", false);
                txtStockQuantity.Focus();
                return false;
            }

            return true;
        }
    }
}
