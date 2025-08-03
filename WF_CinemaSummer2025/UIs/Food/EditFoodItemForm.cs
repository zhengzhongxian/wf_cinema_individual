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
    public partial class EditFoodItemForm : Form
    {
        private FoodService foodService;
        private FoodItem currentFoodItem;
        private string selectedImagePath;
        private bool isNewImageSelected = false;

        public EditFoodItemForm(FoodItem foodItem)
        {
            InitializeComponent();
            foodService = new FoodService();
            currentFoodItem = foodItem;
            InitializeUI();
            LoadFoodItemData();
        }

        private void InitializeUI()
        {
            // Load categories
            cmbCategory.Items.AddRange(foodService.GetCategories().ToArray());
        }

        private void LoadFoodItemData()
        {
            if (currentFoodItem == null) return;

            txtName.Text = currentFoodItem.Name;
            txtDescription.Text = currentFoodItem.Description ?? "";
            txtPrice.Text = currentFoodItem.Price.ToString();
            txtStockQuantity.Text = currentFoodItem.StockQuantity.ToString();
            chkIsAvailable.Checked = currentFoodItem.IsAvailable;

            // Set category
            var categoryIndex = cmbCategory.Items.IndexOf(currentFoodItem.Category);
            if (categoryIndex >= 0)
                cmbCategory.SelectedIndex = categoryIndex;
            else
                cmbCategory.SelectedIndex = 0;

            // Load image if exists
            if (!string.IsNullOrEmpty(currentFoodItem.ImageUrl))
            {
                try
                {
                    picImagePreview.Load(currentFoodItem.ImageUrl);
                    btnSelectImage.Text = "✅ Đã có ảnh";
                    btnSelectImage.FillColor = Color.FromArgb(46, 204, 113);
                    btnSelectImage.FillColor2 = Color.FromArgb(39, 174, 96);
                }
                catch
                {
                    // Image load failed, keep default state
                }
            }
        }

        private void TxtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as Guna2TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void TxtStockQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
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
                        isNewImageSelected = true;
                        picImagePreview.Image = new Bitmap(selectedImagePath);
                        btnSelectImage.Text = "✅ Đã chọn ảnh mới";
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

            try
            {
                // Update food item properties
                currentFoodItem.Name = txtName.Text.Trim();
                currentFoodItem.Description = txtDescription.Text.Trim();
                currentFoodItem.Category = cmbCategory.SelectedItem.ToString();
                currentFoodItem.Price = decimal.Parse(txtPrice.Text);
                currentFoodItem.StockQuantity = int.Parse(txtStockQuantity.Text);
                currentFoodItem.IsAvailable = chkIsAvailable.Checked;

                // Update image if new one selected
                if (isNewImageSelected && !string.IsNullOrEmpty(selectedImagePath))
                {
                    currentFoodItem.ImageUrl = selectedImagePath; // In production, upload to cloud storage
                }

                bool result = foodService.UpdateFoodItem(currentFoodItem);
                if (result)
                {
                    ErrorMessageForm.Show("Cập nhật đồ ăn thành công!", true);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    ErrorMessageForm.Show("Có lỗi xảy ra khi cập nhật đồ ăn. Vui lòng thử lại.", false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi cập nhật đồ ăn: {ex.Message}", false);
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
