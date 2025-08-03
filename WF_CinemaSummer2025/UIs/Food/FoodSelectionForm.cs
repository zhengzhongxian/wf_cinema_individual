using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using WF_CinemaSummer2025.OModels;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Food
{
    public partial class FoodSelectionForm : Form
    {
        private FoodService foodService;
        private List<FoodItem> availableFoodItems;
        private List<FoodOrderItem> selectedItems;
        private decimal totalAmount = 0;

        public List<FoodOrderItem> SelectedFoodItems => selectedItems;
        public decimal TotalAmount => totalAmount;

        public FoodSelectionForm()
        {
            InitializeComponent();
            foodService = new FoodService();
            selectedItems = new List<FoodOrderItem>();
            InitializeListView();
            LoadFoodItems();
        }



        private void InitializeListView()
        {
            // Setup ListView columns
            listViewCart.Columns.Add("Tên", 180);
            listViewCart.Columns.Add("SL", 50);
            listViewCart.Columns.Add("Giá", 80);
            listViewCart.Columns.Add("Tổng", 80);
        }

        private void LoadFoodItems()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Loading food items for selection...");

                var loadTask = Task.Run(() => foodService.GetAvailableFoodItems());

                if (loadTask.Wait(TimeSpan.FromSeconds(5)))
                {
                    availableFoodItems = loadTask.Result;
                    System.Diagnostics.Debug.WriteLine($"Loaded {availableFoodItems?.Count ?? 0} available food items");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("LoadFoodItems timed out, using fallback data");
                    availableFoodItems = GetFallbackFoodItems();
                }

                if (availableFoodItems == null)
                {
                    availableFoodItems = GetFallbackFoodItems();
                }

                DisplayFoodItems();
                System.Diagnostics.Debug.WriteLine("Food selection form loaded successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading food items: {ex.Message}");
                ErrorMessageForm.Show($"Lỗi khi tải danh sách đồ ăn: {ex.Message}", false);
                availableFoodItems = GetFallbackFoodItems();
                DisplayFoodItems();
            }
        }

        private List<FoodItem> GetFallbackFoodItems()
        {
            return new List<FoodItem>
            {
                new FoodItem
                {
                    Name = "Bắp rang bơ",
                    Description = "Bắp rang bơ thơm ngon",
                    Category = "Đồ ăn",
                    Price = 50000,
                    StockQuantity = 100,
                    IsAvailable = true
                },
                new FoodItem
                {
                    Name = "Coca Cola",
                    Description = "Nước ngọt có ga",
                    Category = "Thức uống",
                    Price = 25000,
                    StockQuantity = 50,
                    IsAvailable = true
                },
                new FoodItem
                {
                    Name = "Combo Bắp + Nước",
                    Description = "Combo tiết kiệm",
                    Category = "Combo",
                    Price = 70000,
                    StockQuantity = 30,
                    IsAvailable = true
                }
            };
        }

        private void DisplayFoodItems()
        {
            flowLayoutPanel.Controls.Clear();

            if (availableFoodItems == null || !availableFoodItems.Any())
            {
                var noDataLabel = new Label
                {
                    Text = "Không có đồ ăn nào khả dụng",
                    Font = new Font("Be Vietnam Pro", 14, FontStyle.Regular),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Size = new Size(500, 60), // Mở rộng kích thước
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    AutoSize = false
                };
                flowLayoutPanel.Controls.Add(noDataLabel);
                return;
            }

            foreach (var item in availableFoodItems)
            {
                var card = CreateFoodItemCard(item);
                flowLayoutPanel.Controls.Add(card);
            }
        }

        private Panel CreateFoodItemCard(FoodItem item)
        {
            // Border panel with shadow (mở rộng kích thước)
            var borderPanel = new Guna2Panel
            {
                Size = new Size(280, 320), // Tăng từ 220x280 lên 280x320
                BorderRadius = 12,
                BorderThickness = 2,
                BorderColor = Color.White,
                ShadowDecoration = {
                    Enabled = true,
                    Depth = 6,
                    Color = Color.FromArgb(30, 0, 0, 0),
                    Shadow = new Padding(2, 2, 6, 6),
                    BorderRadius = 12
                },
                FillColor = Color.Transparent,
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            // Main card with gradient (mở rộng kích thước)
            var card = new Guna2GradientPanel
            {
                Size = new Size(276, 316), // Tăng từ 216x276 lên 276x316
                Location = new Point(2, 2),
                BorderRadius = 10,
                FillColor = Color.FromArgb(44, 48, 52),
                FillColor2 = Color.FromArgb(33, 42, 57),
                GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical,
                Cursor = Cursors.Hand
            };

            borderPanel.Controls.Add(card);

            // Image (mở rộng kích thước)
            var picImage = new PictureBox
            {
                Size = new Size(256, 140), // Tăng từ 200x120 lên 256x140
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(60, 70, 100),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            if (!string.IsNullOrEmpty(item.ImageUrl))
            {
                try
                {
                    picImage.Load(item.ImageUrl);
                }
                catch
                {
                    // Keep default background
                }
            }

            // Name (mở rộng kích thước và điều chỉnh vị trí)
            var lblName = new Label
            {
                Text = item.Name ?? "Tên món ăn",
                Font = new Font("Be Vietnam Pro", 11, FontStyle.Bold), // Tăng font size
                ForeColor = Color.FromArgb(255, 193, 7), // Màu vàng
                Location = new Point(10, 160), // Điều chỉnh vị trí xuống dưới
                Size = new Size(256, 25), // Mở rộng kích thước
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                AutoSize = false
            };

            // Price (mở rộng kích thước và điều chỉnh vị trí)
            var lblPrice = new Label
            {
                Text = $"{item.Price:N0} VNĐ",
                Font = new Font("Be Vietnam Pro", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                Location = new Point(10, 190), // Điều chỉnh vị trí
                Size = new Size(256, 22), // Mở rộng kích thước
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                AutoSize = false
            };

            // Stock (điều chỉnh vị trí để không bị khuất)
            var lblStock = new Label
            {
                Text = $"Còn: {item.StockQuantity}",
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 180),
                Location = new Point(10, 215), // Đưa lên cao hơn
                Size = new Size(150, 20), // Tăng chiều cao
                BackColor = Color.Transparent,
                AutoSize = false
            };

            // Quantity controls (điều chỉnh vị trí để có khoảng cách với label "Còn")
            var numQuantity = new NumericUpDown
            {
                Size = new Size(70, 28),
                Location = new Point(10, 240), // Đưa lên cao hơn một chút
                Minimum = 0,
                Maximum = item.StockQuantity,
                Value = 0,
                BackColor = Color.FromArgb(60, 70, 100),
                ForeColor = Color.White,
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Regular)
            };

            var btnAdd = new Guna2Button
            {
                Text = "Thêm",
                Size = new Size(80, 28),
                Location = new Point(90, 240), // Đưa lên cao hơn một chút
                BorderRadius = 6,
                FillColor = Color.FromArgb(193, 17, 25), // #c11119
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Bold),
                ForeColor = Color.White,
                UseTransparentBackground = false
            };

            btnAdd.Click += (s, e) =>
            {
                if (numQuantity.Value > 0)
                {
                    AddToCart(item, (int)numQuantity.Value);
                    numQuantity.Value = 0;
                }
            };

            // Add controls to card
            card.Controls.Add(picImage);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblStock);
            card.Controls.Add(numQuantity);
            card.Controls.Add(btnAdd);

            // Ensure all controls are visible
            lblName.Visible = true;
            lblPrice.Visible = true;
            lblStock.Visible = true;
            btnAdd.Visible = true;

            // Bring labels to front
            lblName.BringToFront();
            lblPrice.BringToFront();
            lblStock.BringToFront();
            btnAdd.BringToFront();

            // Debug output
            System.Diagnostics.Debug.WriteLine($"Created card for: {item.Name}, Price: {item.Price:N0} VNĐ");

            return borderPanel;
        }

        private void AddToCart(FoodItem item, int quantity)
        {
            var existingItem = selectedItems.FirstOrDefault(x => x.FoodItemId == item.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.Subtotal = existingItem.Quantity * existingItem.UnitPrice;
            }
            else
            {
                selectedItems.Add(new FoodOrderItem
                {
                    FoodItemId = item.Id,
                    FoodItemName = item.Name,
                    Quantity = quantity,
                    UnitPrice = item.Price,
                    Subtotal = quantity * item.Price
                });
            }

            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            listViewCart.Items.Clear();
            totalAmount = 0;

            foreach (var item in selectedItems)
            {
                var listItem = new ListViewItem(item.FoodItemName);
                listItem.SubItems.Add(item.Quantity.ToString());
                listItem.SubItems.Add($"{item.UnitPrice:N0}");
                listItem.SubItems.Add($"{item.Subtotal:N0}");
                listItem.Tag = item;

                listViewCart.Items.Add(listItem);
                totalAmount += item.Subtotal;
            }

            lblTotal.Text = $"Tổng cộng: {totalAmount:N0} VNĐ";
        }

        private void BtnClearCart_Click(object sender, EventArgs e)
        {
            selectedItems.Clear();
            UpdateCartDisplay();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedItems.Count == 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn ít nhất một món.", false);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
