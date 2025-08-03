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
    public partial class FoodListForm : Form
    {
        private FoodService foodService;
        private List<FoodItem> currentFoodItems;

        // Card dimensions
        private const int CARD_WIDTH = 280;
        private const int CARD_HEIGHT = 420; // Tăng height để chứa buttons
        private const int CARD_MARGIN = 15;

        public FoodListForm()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Initializing FoodListForm...");
                InitializeComponent();

                System.Diagnostics.Debug.WriteLine("Creating FoodService...");
                foodService = new FoodService();

                System.Diagnostics.Debug.WriteLine("Loading food items...");
                LoadFoodItems();

                System.Diagnostics.Debug.WriteLine("Initializing UI...");
                InitializeUI();

                System.Diagnostics.Debug.WriteLine("FoodListForm initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in FoodListForm constructor: {ex.Message}");
                ErrorMessageForm.Show($"Lỗi khởi tạo form: {ex.Message}", false);
            }
        }



        private void InitializeUI()
        {
            // Load categories into ComboBox first (without triggering events)
            cmbCategory.Items.AddRange(new[] { "Tất cả", "Đồ ăn", "Thức uống", "Combo" });
            cmbCategory.SelectedIndex = 0;

            // Setup event handlers for controls created in Designer AFTER data is loaded
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            btnAdd.Click += BtnAdd_Click;
            btnRefresh.Click += BtnRefresh_Click;
        }

        private void LoadFoodItems()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Getting all food items...");

                // Set a hard timeout for the entire operation
                var loadTask = Task.Run(() => foodService.GetAllFoodItems());

                if (loadTask.Wait(TimeSpan.FromSeconds(5)))
                {
                    currentFoodItems = loadTask.Result;
                    System.Diagnostics.Debug.WriteLine($"Retrieved {currentFoodItems?.Count ?? 0} food items");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("LoadFoodItems timed out, using fallback data");
                    currentFoodItems = GetFallbackData();
                }

                if (currentFoodItems == null)
                {
                    currentFoodItems = new List<FoodItem>();
                }

                // If no items found, create sample data synchronously
                if (currentFoodItems.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("No food items found, using local sample data...");
                    currentFoodItems = GetFallbackData();
                }

                System.Diagnostics.Debug.WriteLine("Displaying food items...");
                DisplayFoodItems(currentFoodItems);
                System.Diagnostics.Debug.WriteLine("LoadFoodItems completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading food items: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                ErrorMessageForm.Show($"Lỗi khi tải danh sách đồ ăn: {ex.Message}", false);
                currentFoodItems = GetFallbackData();
                DisplayFoodItems(currentFoodItems);
            }
        }

        private List<FoodItem> GetFallbackData()
        {
            System.Diagnostics.Debug.WriteLine("Creating fallback data...");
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

        private void CreateSampleDataSync()
        {
            try
            {
                var sampleItems = new List<FoodItem>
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

                foreach (var item in sampleItems)
                {
                    foodService.AddFoodItem(item);
                }

                System.Diagnostics.Debug.WriteLine("Sample data created successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating sample data: {ex.Message}");
            }
        }

        private void DisplayFoodItems(List<FoodItem> items)
        {
            try
            {
                flowLayoutPanel.Controls.Clear();

                if (items == null || items.Count == 0)
                {
                    ShowNoDataMessage();
                    return;
                }

                foreach (var item in items)
                {
                    if (item != null)
                    {
                        var card = CreateFoodItemCard(item);
                        if (card != null)
                        {
                            flowLayoutPanel.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error displaying food items: {ex.Message}");
                ShowNoDataMessage();
            }
        }

        private void ShowNoDataMessage()
        {
            var noDataLabel = new Label
            {
                Text = "Không có dữ liệu để hiển thị",
                Font = new Font("Be Vietnam Pro", 14),
                ForeColor = Color.FromArgb(149, 165, 166),
                Size = new Size(400, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var noDataPanel = new Panel
            {
                Size = new Size(400, 100),
                BackColor = Color.Transparent
            };
            noDataPanel.Controls.Add(noDataLabel);

            flowLayoutPanel.Controls.Add(noDataPanel);
        }

        private Panel CreateFoodItemCard(FoodItem item)
        {
            if (item == null) return null;

            try
            {
                // Border panel with shadow (like movie card)
                var borderPanel = new Guna2Panel
                {
                    Size = new Size(CARD_WIDTH, CARD_HEIGHT),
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
                    Margin = new Padding(CARD_MARGIN),
                    Cursor = Cursors.Hand
                };

                // Main card with gradient
                var card = new Guna2GradientPanel
                {
                    Size = new Size(CARD_WIDTH - 4, CARD_HEIGHT - 4),
                    Location = new Point(2, 2),
                    BorderRadius = 10,
                    FillColor = Color.FromArgb(44, 48, 52),
                    FillColor2 = Color.FromArgb(33, 42, 57),
                    GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical,
                    Cursor = Cursors.Hand
                };

                borderPanel.Controls.Add(card);

                // Image panel (like movie thumbnail)
                var imagePanel = new Guna2Panel
                {
                    Size = new Size(CARD_WIDTH - 30, 180),
                    Location = new Point(15, 15),
                    BorderRadius = 12,
                    FillColor = Color.FromArgb(60, 60, 60)
                };

                var picImage = new PictureBox
                {
                    Size = new Size(CARD_WIDTH - 30, 180),
                    Location = new Point(0, 0),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill,
                    BackColor = Color.Transparent
                };

                imagePanel.Controls.Add(picImage);

                if (!string.IsNullOrEmpty(item.ImageUrl))
                {
                    try
                    {
                        picImage.Load(item.ImageUrl);
                    }
                    catch
                    {
                        // Keep default background if image fails to load
                    }
                }

                card.Controls.Add(imagePanel);

                // Content area
                var contentY = 210;

                // Name
                var lblName = new Label
                {
                    Text = item.Name,
                    Font = new Font("Be Vietnam Pro", 14, FontStyle.Bold),
                    ForeColor = Color.FromArgb(255, 193, 7), // Màu vàng
                    Location = new Point(15, contentY),
                    Size = new Size(CARD_WIDTH - 30, 30),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                card.Controls.Add(lblName);

                // Category
                var lblCategory = new Label
                {
                    Text = $"📂 {item.Category}",
                    Font = new Font("Be Vietnam Pro", 10),
                    ForeColor = Color.FromArgb(180, 180, 180),
                    Location = new Point(15, contentY + 35),
                    Size = new Size(CARD_WIDTH - 30, 25)
                };
                card.Controls.Add(lblCategory);

                // Price
                var lblPrice = new Label
                {
                    Text = $"💰 {item.Price:N0} VNĐ",
                    Font = new Font("Be Vietnam Pro", 12, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 204, 113),
                    Location = new Point(15, contentY + 65),
                    Size = new Size(150, 30)
                };
                card.Controls.Add(lblPrice);

                // Stock
                var lblStock = new Label
                {
                    Text = $"📦 Kho: {item.StockQuantity}",
                    Font = new Font("Be Vietnam Pro", 10),
                    ForeColor = item.StockQuantity > 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60),
                    Location = new Point(170, contentY + 65),
                    Size = new Size(90, 30)
                };
                card.Controls.Add(lblStock);

                // Status
                var lblStatus = new Label
                {
                    Text = item.IsAvailable ? "✅ Có sẵn" : "❌ Không có",
                    Font = new Font("Be Vietnam Pro", 10),
                    ForeColor = item.IsAvailable ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60),
                    Location = new Point(15, contentY + 100),
                    Size = new Size(120, 25)
                };
                card.Controls.Add(lblStatus);

                // Buttons area
                var buttonY = contentY + 140; // Tăng khoảng cách để không bị che

                var btnToggleStatus = new Guna2Button
                {
                    Text = item.IsAvailable ? "🚫" : "✅",
                    Size = new Size(50, 40),
                    Location = new Point(15, buttonY),
                    BorderRadius = 8,
                    FillColor = item.IsAvailable ? Color.FromArgb(243, 156, 18) : Color.FromArgb(46, 204, 113),
                    Font = new Font("Be Vietnam Pro", 14, FontStyle.Bold),
                    ForeColor = Color.White
                };
                btnToggleStatus.Click += (s, e) => ToggleAvailability(item);

                // Tooltip
                var tooltip1 = new ToolTip();
                tooltip1.SetToolTip(btnToggleStatus, item.IsAvailable ? "Ẩn sản phẩm" : "Hiện sản phẩm");

                card.Controls.Add(btnToggleStatus);

                var btnEdit = new Guna2Button
                {
                    Text = "✏️",
                    Size = new Size(50, 40),
                    Location = new Point(75, buttonY),
                    BorderRadius = 8,
                    FillColor = Color.FromArgb(52, 152, 219),
                    Font = new Font("Be Vietnam Pro", 14, FontStyle.Bold),
                    ForeColor = Color.White
                };
                btnEdit.Click += (s, e) => EditFoodItem(item);

                // Tooltip
                var tooltip2 = new ToolTip();
                tooltip2.SetToolTip(btnEdit, "Chỉnh sửa sản phẩm");

                card.Controls.Add(btnEdit);

                var btnDelete = new Guna2Button
                {
                    Text = "🗑️",
                    Size = new Size(50, 40),
                    Location = new Point(135, buttonY),
                    BorderRadius = 8,
                    FillColor = Color.FromArgb(193, 17, 25), // Màu #c11119
                    Font = new Font("Be Vietnam Pro", 14, FontStyle.Bold),
                    ForeColor = Color.White
                };
                btnDelete.Click += (s, e) => DeleteFoodItem(item);

                // Tooltip
                var tooltip3 = new ToolTip();
                tooltip3.SetToolTip(btnDelete, "Xóa sản phẩm");

                card.Controls.Add(btnDelete);

                return borderPanel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating food item card: {ex.Message}");
                return null;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterFoodItems();
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterFoodItems();
        }

        private void FilterFoodItems()
        {
            try
            {
                if (currentFoodItems == null)
                {
                    return;
                }

                var searchTerm = txtSearch.Text.Trim();
                var selectedCategory = cmbCategory.SelectedItem?.ToString();

                var filteredItems = currentFoodItems.AsEnumerable();

                // Filter by search term
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    filteredItems = filteredItems.Where(x =>
                        x.Name.ToLower().Contains(searchTerm.ToLower()) ||
                        x.Description?.ToLower().Contains(searchTerm.ToLower()) == true);
                }

                // Filter by category
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả")
                {
                    filteredItems = filteredItems.Where(x => x.Category == selectedCategory);
                }

                DisplayFoodItems(filteredItems.ToList());
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi lọc dữ liệu: {ex.Message}", false);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Opening AddFoodItemForm...");
                var addForm = new AddFoodItemForm();

                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    System.Diagnostics.Debug.WriteLine("AddFoodItemForm completed successfully, refreshing list...");
                    LoadFoodItems();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("AddFoodItemForm was cancelled");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in BtnAdd_Click: {ex.Message}");
                ErrorMessageForm.Show($"Lỗi khi mở form thêm mới: {ex.Message}", false);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadFoodItems();
        }

        private void EditFoodItem(FoodItem item)
        {
            var editForm = new EditFoodItemForm(item);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadFoodItems();
            }
        }

        private void DeleteFoodItem(FoodItem item)
        {
            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa '{item.Name}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = foodService.SoftDeleteFoodItem(item.Id);
                    if (success)
                    {
                        ErrorMessageForm.Show("Xóa đồ ăn thành công!", true);
                        LoadFoodItems();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Có lỗi xảy ra khi xóa đồ ăn.", false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessageForm.Show($"Lỗi khi xóa đồ ăn: {ex.Message}", false);
                }
            }
        }

        private void ToggleAvailability(FoodItem item)
        {
            try
            {
                item.IsAvailable = !item.IsAvailable;
                bool success = foodService.UpdateFoodItem(item);

                if (success)
                {
                    string status = item.IsAvailable ? "có sẵn" : "không có sẵn";
                    ErrorMessageForm.Show($"Đã cập nhật trạng thái thành '{status}'!", true);
                    LoadFoodItems();
                }
                else
                {
                    ErrorMessageForm.Show("Có lỗi xảy ra khi cập nhật trạng thái.", false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi cập nhật trạng thái: {ex.Message}", false);
            }
        }
    }
}
