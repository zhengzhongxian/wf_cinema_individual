﻿using System;
using System.Drawing;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Room;
using WF_CinemaSummer2025.UIs.Schedule;
using WF_CinemaSummer2025.UIs.Dashboard;
using WF_CinemaSummer2025.Helpers.Extensions;
using WF_CinemaSummer2025.UIs.Admin;
using WF_CinemaSummer2025.UIs.Auth;

namespace WF_CinemaSummer2025.UIs
{
    public partial class MainForm : Form
    {
        private user currentUser;
        private UserService userService;
        private Form currentChildForm;
        private bool sidebarExpanded = true;
        private const int SIDEBAR_EXPANDED_WIDTH = 373;
        private const int SIDEBAR_COLLAPSED_WIDTH = 80; 
        private Timer sidebarAnimationTimer;
        private Timer toggleButtonVisibilityTimer;

        public MainForm(user loggedInUser)
        {
            try
            {
                InitializeComponent();
                this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.UserPaint |
                             ControlStyles.DoubleBuffer |
                             ControlStyles.ResizeRedraw, true);
                this.UpdateStyles();

                currentUser = loggedInUser;
                userService = new UserService();

                if (currentUser != null)
                {
                    AuthorizationManager.Login(currentUser);
                    System.Diagnostics.Debug.WriteLine("User logged into authorization system: " + currentUser.user_name);
                }

                System.Diagnostics.Debug.WriteLine("Services initialized");

                this.WindowState = FormWindowState.Maximized;
                this.StartPosition = FormStartPosition.CenterScreen;
                System.Diagnostics.Debug.WriteLine("Window properties set");

                this.Resize += MainForm_Resize;
                this.SizeChanged += MainForm_SizeChanged;
                InitializeUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo MainForm: {ex.Message}\n\nStack trace: {ex.StackTrace}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void InitializeUI()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("InitializeUI started");
                lblUserName.Text = currentUser?.user_name ?? "Unknown User";

                lblUserRole.Text = userService.GetUserRole(currentUser);

                ApplyPermissions();
                this.Visible = true;
                this.WindowState = FormWindowState.Maximized;

                SetRoleBasedPermissions();

                this.Text = $"CinePlex - {userService.GetUserRole(currentUser)}";

                UpdateSidebarContent();

                EnsureAllMenuButtonsVisible();

                EnsureToggleButtonVisibility();

                SetupToggleButton();

                EnsureProperLayout();

                ShowHomeContent();
                StartToggleButtonVisibilityTimer();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in InitializeUI: {ex.Message}");
                MessageBox.Show($"Lỗi trong InitializeUI: {ex.Message}\n\nStack trace: {ex.StackTrace}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void SetRoleBasedPermissions()
        {
            ApplyPermissions();
        }

        public void OpenChildForm(Form childForm)
        {
            panelContent.SuspendLayout();
            this.SuspendLayout();

            try
            {
                if (currentChildForm != null)
                {
                    currentChildForm.Hide();
                    currentChildForm.Close();
                    if (!currentChildForm.IsDisposed)
                    {
                        currentChildForm.Dispose();
                    }
                    currentChildForm = null;
                }
                panelContent.Controls.Clear();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                currentChildForm = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;
                childForm.WindowState = FormWindowState.Normal;

                panelContent.Controls.Add(childForm);
                panelContent.Tag = childForm;
                childForm.BringToFront();
            }
            finally
            {
                panelContent.ResumeLayout(true);
                this.ResumeLayout(true);
            }
            childForm.Show();
            var layoutTimer = new Timer();
            layoutTimer.Interval = 10; 
            layoutTimer.Tick += (timerSender, timerArgs) => {
                layoutTimer.Stop();
                layoutTimer.Dispose();

                if (!childForm.IsDisposed && childForm.IsHandleCreated)
                {
                    childForm.PerformLayout();
                }
            };
            layoutTimer.Start();
        }

        private void ShowHomeContent()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ShowHomeContent started");

                if (currentChildForm != null)
                {
                    currentChildForm.Close();
                    System.Diagnostics.Debug.WriteLine("Previous child form closed");
                }

                System.Diagnostics.Debug.WriteLine("Skipping DashboardForm for now...");

                var welcomeLabel = new Label
                {
                    Text = "🎬 Chào mừng đến với CinePlex Management System!\n\nHệ thống quản lý rạp chiếu phim",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font("Be Vietnam Pro", 16, System.Drawing.FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(24, 30, 54)
                };

                panelContent.Controls.Clear();
                panelContent.Controls.Add(welcomeLabel);
                System.Diagnostics.Debug.WriteLine("Welcome content shown successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ShowHomeContent: {ex.Message}");
                MessageBox.Show($"Lỗi khi hiển thị Dashboard: {ex.Message}\n\nStack trace: {ex.StackTrace}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                var errorLabel = new Label
                {
                    Text = "Lỗi khi tải Dashboard. Vui lòng thử lại sau.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font("Be Vietnam Pro", 14),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(24, 30, 54)
                };

                panelContent.Controls.Clear();
                panelContent.Controls.Add(errorLabel);
            }
        }

        private void ApplyPermissions()
        {
            try
            {
                // Hiển thị thông tin user hiện tại
                var currentRole = AuthorizationManager.CurrentUserRole;
                System.Diagnostics.Debug.WriteLine("Current user role: " + currentRole.GetDisplayName());

                switch (currentRole)
                {
                    case UserRole.Admin:
                        // Admin có toàn quyền tất cả chức năng
                        SetButtonVisibility(btnMovies, true);    // Quản lý phim
                        SetButtonVisibility(btnSchedule, true);  // Lịch chiếu
                        SetButtonVisibility(btnRooms, true);     // Phòng chiếu
                        SetButtonVisibility(btnFood, true);      // Đồ ăn
                        SetButtonVisibility(btnReports, true);   // Thống kê
                        SetButtonVisibility(btnStaff, true);     // Quản lý nhân viên
                        break;

                    case UserRole.Manager:
                        SetButtonVisibility(btnMovies, true);    // Quản lý phim
                        SetButtonVisibility(btnSchedule, true);  // Lịch chiếu
                        SetButtonVisibility(btnRooms, true);     // Phòng chiếu
                        SetButtonVisibility(btnFood, true);      // Đồ ăn
                        SetButtonVisibility(btnReports, true);   // Thống kê
                        SetButtonVisibility(btnStaff, false);    // Không quản lý nhân viên
                        break;

                    case UserRole.Staff:
                        // Staff chỉ quản lý lịch chiếu và đồ ăn
                        SetButtonVisibility(btnMovies, false);   // Không quản lý phim
                        SetButtonVisibility(btnSchedule, true);  // Xem lịch chiếu
                        SetButtonVisibility(btnRooms, false);    // Không quản lý phòng chiếu
                        SetButtonVisibility(btnFood, true);      // Quản lý đồ ăn & thức uống
                        SetButtonVisibility(btnReports, false);  // Không xem thống kê
                        SetButtonVisibility(btnStaff, false);    // Không quản lý nhân viên
                        break;

                    case UserRole.Customer:
                        SetButtonVisibility(btnMovies, true);    // Xem phim (read-only)
                        SetButtonVisibility(btnSchedule, true);  // Xem lịch chiếu
                        SetButtonVisibility(btnRooms, false);    // Không xem phòng chiếu
                        SetButtonVisibility(btnFood, true);      // Mua đồ ăn
                        SetButtonVisibility(btnReports, false);  // Không xem thống kê
                        SetButtonVisibility(btnStaff, false);    // Không quản lý nhân viên
                        break;
                }

                System.Diagnostics.Debug.WriteLine("Permissions applied successfully for role: " + currentRole.GetDisplayName());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error applying permissions: " + ex.Message);
                MessageBox.Show("Lỗi khi áp dụng phân quyền: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetButtonVisibility(Control button, bool visible)
        {
            if (button != null)
            {
                button.Visible = visible;
            }
        }



        private void ResetButtonColors()
        {
            btnHome.FillColor = Color.Transparent;
            btnMovies.FillColor = Color.Transparent;
            btnSchedule.FillColor = Color.Transparent;
            btnRooms.FillColor = Color.Transparent;
            btnFood.FillColor = Color.Transparent;
            btnReports.FillColor = Color.Transparent;
            btnStaff.FillColor = Color.Transparent;
        }

        private void SetActiveButton(Guna.UI2.WinForms.Guna2Button activeButton)
        {
            ResetButtonColors();
            activeButton.FillColor = Color.FromArgb(244, 67, 54);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHome);
            try
            {
                System.Diagnostics.Debug.WriteLine("btnHome_Click started");
                ShowHomeContent();
                System.Diagnostics.Debug.WriteLine("btnHome_Click completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in btnHome_Click: {ex.Message}");
                MessageBox.Show($"Lỗi khi hiển thị trang chủ: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMovies_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnMovies);

            try
            {
                if (AuthorizationManager.CheckAccess(UserRole.Manager, "quản lý phim"))
                {
                    ShowMovieList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form quản lý phim: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ShowMovieList()
        {
            var movieListForm = new Movie.MovieListForm(currentUser);
            OpenChildForm(movieListForm);
        }

        public void ShowAddMovieForm()
        {
            var addMovieForm = new Movie.AddMovieForm(this);
            OpenChildForm(addMovieForm);
        }

        public void ShowUpdateMovieForm(movy movie)
        {
            var updateMovieForm = new Movie.UpdateMovieForm(this, movie);
            OpenChildForm(updateMovieForm);
        }

        public void ShowScheduleList()
        {
            var scheduleListForm = new ScheduleListForm(currentUser);
            OpenChildForm(scheduleListForm);
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSchedule);
            ShowScheduleList();
        }



        private void btnRooms_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRooms);

            try
            {
                // Kiểm tra quyền truy cập phòng chiếu - chỉ Admin và Manager
                if (AuthorizationManager.CheckAccess(UserRole.Manager, "quản lý phòng chiếu"))
                {
                    var roomListForm = new RoomListForm(currentUser);
                    OpenChildForm(roomListForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form quản lý phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFood_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnFood);
            try
            {
                var foodListForm = new WF_CinemaSummer2025.UIs.Food.FoodListForm();
                OpenChildForm(foodListForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở Food List Form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReports);

            try
            {
                // Kiểm tra quyền truy cập thống kê - chỉ Admin và Manager
                if (AuthorizationManager.CheckAccess(UserRole.Manager, "xem thống kê và báo cáo"))
                {
                    var dashboardForm = new WF_CinemaSummer2025.UIs.Dashboard.DashboardForm(this);
                    OpenChildForm(dashboardForm);
                }
            }
            catch (Exception ex)
            {
                var errorLabel = new Label
                {
                    Text = "❌ Lỗi khi tải Dashboard\n\nVui lòng kiểm tra kết nối database và thử lại.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font("Be Vietnam Pro", 14),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(24, 30, 54)
                };

                panelContent.Controls.Clear();
                panelContent.Controls.Add(errorLabel);
            }
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnStaff);

            try
            {
                // Kiểm tra quyền truy cập - chỉ Admin mới được quản lý nhân viên/người dùng
                if (AuthorizationManager.CheckAccess(UserRole.Admin, "quản lý nhân viên và người dùng"))
                {
                    // Mở form quản lý người dùng
                    var userManagementForm = new UserManagementForm();
                    OpenChildForm(userManagementForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form quản lý nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            ToggleSidebar();
        }

        private void ToggleSidebar()
        {
            if (sidebarAnimationTimer != null)
            {
                sidebarAnimationTimer.Stop();
                sidebarAnimationTimer.Dispose();
                sidebarAnimationTimer = null;
            }

            sidebarAnimationTimer = new Timer();
            sidebarAnimationTimer.Interval = 15; // Slower animation to reduce flicker

            int targetWidth = sidebarExpanded ? SIDEBAR_COLLAPSED_WIDTH : SIDEBAR_EXPANDED_WIDTH;
            int currentWidth = panelSidebar.Width;
            int totalDistance = Math.Abs(targetWidth - currentWidth);

            // Debug logging
            System.Diagnostics.Debug.WriteLine($"ToggleSidebar: Current={currentWidth}, Target={targetWidth}, Expanded={sidebarExpanded}");

            int step = Math.Max(8, totalDistance / 12); // Smaller steps for smoother animation
            if (sidebarExpanded) step = -step;

            sidebarAnimationTimer.Tick += (s, e) =>
            {
                int currentPanelWidth = panelSidebar.Width;
                int newWidth = currentPanelWidth + step;

                // Check if we've reached or passed the target
                bool shouldStop = false;
                if (step > 0) // Expanding
                {
                    shouldStop = newWidth >= targetWidth;
                }
                else // Collapsing
                {
                    shouldStop = newWidth <= targetWidth;
                }

                if (shouldStop)
                {
                    // Always force exact target width to prevent drift
                    panelSidebar.Width = targetWidth;
                    sidebarAnimationTimer.Stop();
                    sidebarAnimationTimer.Dispose();
                    sidebarAnimationTimer = null;

                    sidebarExpanded = !sidebarExpanded;

                    // Debug logging
                    System.Diagnostics.Debug.WriteLine($"Animation complete: Width={panelSidebar.Width}, Expanded={sidebarExpanded}");

                    // Double-check width is exactly correct
                    if (panelSidebar.Width != targetWidth)
                    {
                        System.Diagnostics.Debug.WriteLine($"Width correction needed: {panelSidebar.Width} -> {targetWidth}");
                        panelSidebar.Width = targetWidth;
                    }

                    UpdateSidebarContent();
                    EnsureToggleButtonVisibility();

                    // Delay child form refresh to reduce flicker
                    var refreshTimer = new Timer();
                    refreshTimer.Interval = 100; // Longer delay
                    refreshTimer.Tick += (refreshSender, refreshArgs) =>
                    {
                        refreshTimer.Stop();
                        refreshTimer.Dispose();

                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            // Final validation of width
                            EnsureSidebarWidth();
                            RefreshChildFormLayout();
                        }
                    };
                    refreshTimer.Start();
                }
                else
                {
                    // Suspend all layout calculations during animation
                    this.SuspendLayout();
                    panelMain.SuspendLayout();
                    panelSidebar.SuspendLayout();
                    if (currentChildForm != null && !currentChildForm.IsDisposed)
                    {
                        currentChildForm.SuspendLayout();
                    }

                    try
                    {
                        panelSidebar.Width = newWidth;
                        UpdateMainPanelLayout();
                    }
                    finally
                    {
                        if (currentChildForm != null && !currentChildForm.IsDisposed)
                        {
                            currentChildForm.ResumeLayout(false);
                        }
                        panelSidebar.ResumeLayout(false);
                        panelMain.ResumeLayout(false);
                        this.ResumeLayout(false);
                    }
                }
            };

            sidebarAnimationTimer.Start();
        }

        private void UpdateSidebarContent()
        {
            // Suspend all layout and painting to prevent flicker
            this.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelLogo.SuspendLayout();

            // Suspend painting for all menu buttons
            var allMenuButtons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff };
            foreach (var btn in allMenuButtons)
            {
                if (btn != null) btn.SuspendLayout();
            }

            try
            {
                if (sidebarExpanded)
            {
                // Expanded state - show all content
                lblLogo.Visible = true;
                lblUserName.Visible = true;
                lblUserRole.Visible = true;
                picUserAvatar.Visible = true;

                btnToggleSidebar.Text = "◀";
                    btnToggleSidebar.Location = new Point(303, 31); // Keep original Designer position
                btnToggleSidebar.Size = new Size(53, 49);
                btnToggleSidebar.Visible = true;
                btnToggleSidebar.BringToFront(); 

                // Show full text on buttons
                btnHome.Text = "🏠 Trang chủ";
                btnMovies.Text = "🎭 Quản lý Phim";
                btnSchedule.Text = "📅 Lịch chiếu";
                btnRooms.Text = "🏛️ Phòng chiếu";
                btnFood.Text = "🍿 Đồ ăn & Thức uống";
                btnReports.Text = "📊 Thống kê";
                btnStaff.Text = "👥 Quản lý nhân viên";

                SetButtonTextAlignment(HorizontalAlignment.Left);
                SetButtonPadding(new Padding(20, 0, 0, 0));

                // Restore original button sizes and positions for expanded state
                SetButtonSizes(SIDEBAR_EXPANDED_WIDTH, 60);
                SetButtonPositions(false); // Restore original positions

                // Update panelMenu size to match expanded sidebar
                panelMenu.Width = SIDEBAR_EXPANDED_WIDTH;

                // Restore original font for expanded state
                var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff, guna2Button1 };
                foreach (var btn in buttons)
                {
                    if (btn != null)
                    {
                        btn.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold); // Original font size
                    }
                }
            }
                else
                {
                    lblLogo.Visible = false;
                    lblUserName.Visible = false;
                    lblUserRole.Visible = false;
                    picUserAvatar.Visible = false;

                    btnToggleSidebar.Text = "▶";
                    btnToggleSidebar.Location = new Point(5, 25); 
                    btnToggleSidebar.Size = new Size(40, 35);
                    btnToggleSidebar.Visible = true;
                    btnToggleSidebar.BringToFront(); 

                // First set icon text - show only icons
                btnHome.Text = "🏠";
                btnMovies.Text = "🎭";
                btnSchedule.Text = "📅";
                btnRooms.Text = "🏛️";
                btnFood.Text = "🍿";
                btnReports.Text = "📊";
                btnStaff.Text = "👥";

                // Debug: Check if text was set correctly
                System.Diagnostics.Debug.WriteLine($"After setting icon text - btnHome.Text: '{btnHome.Text}'");
                System.Diagnostics.Debug.WriteLine($"After setting icon text - btnMovies.Text: '{btnMovies.Text}'");

                // Then set text alignment and padding
                SetButtonTextAlignment(HorizontalAlignment.Center);
                SetButtonPadding(new Padding(0, 0, 0, 0));

                // Update panelMenu size to match collapsed sidebar
                panelMenu.Width = SIDEBAR_COLLAPSED_WIDTH;
                System.Diagnostics.Debug.WriteLine($"panelMenu width set to: {panelMenu.Width}");

                // Configure buttons for collapsed state
                var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff, guna2Button1 };
                int currentY = 0;

                foreach (var btn in buttons)
                {
                    if (btn != null)
                    {
                        // Set size and position directly
                        btn.Size = new Size(SIDEBAR_COLLAPSED_WIDTH, 50);
                        btn.Location = new Point(0, currentY);
                        btn.Visible = true;
                        btn.Enabled = true;
                        btn.BringToFront();

                        // Adjust font size for collapsed state
                        btn.Font = new Font("Be Vietnam Pro", 16F, FontStyle.Bold); // Larger font for better icon visibility

                        // Force complete refresh
                        btn.Invalidate();
                        btn.Update();
                        btn.Refresh();

                        currentY += 50;

                        System.Diagnostics.Debug.WriteLine($"Collapsed button {btn.Name}: Size=({btn.Width},{btn.Height}), Pos=({btn.Location.X},{btn.Location.Y}), Text='{btn.Text}', Visible={btn.Visible}");
                    }
                }

                // Force refresh of the entire menu panel
                panelMenu.Invalidate();
                panelMenu.Update();
                panelMenu.Refresh();

                // Debug: Check if buttons are visible and positioned correctly
                System.Diagnostics.Debug.WriteLine($"Collapsed state - Icons set. Sidebar width: {panelSidebar.Width}, Menu panel size: {panelMenu.Size}");
                System.Diagnostics.Debug.WriteLine($"btnHome: Visible={btnHome.Visible}, Text='{btnHome.Text}', Position={btnHome.Location}, Size={btnHome.Size}");
                System.Diagnostics.Debug.WriteLine($"btnMovies: Visible={btnMovies.Visible}, Text='{btnMovies.Text}', Position={btnMovies.Location}, Size={btnMovies.Size}");
                System.Diagnostics.Debug.WriteLine($"btnSchedule: Visible={btnSchedule.Visible}, Text='{btnSchedule.Text}', Position={btnSchedule.Location}, Size={btnSchedule.Size}");
                System.Diagnostics.Debug.WriteLine($"SIDEBAR_COLLAPSED_WIDTH: {SIDEBAR_COLLAPSED_WIDTH}");
                }
            }
            finally
            {
                // Resume layout for all menu buttons
                foreach (var btn in allMenuButtons)
                {
                    if (btn != null) btn.ResumeLayout(false);
                }

                panelLogo.ResumeLayout(false);
                panelSidebar.ResumeLayout(false);
                this.ResumeLayout(false); // Don't auto-layout yet

                EnsureAllMenuButtonsVisible();

                // Force complete refresh
                panelSidebar.Invalidate();
                panelSidebar.Update();
                panelMenu.Invalidate();
                panelMenu.Update();
                this.PerformLayout();
                this.Invalidate();

                // Add a small delay and then re-apply collapsed state if needed
                if (!sidebarExpanded)
                {
                    Timer delayTimer = new Timer();
                    delayTimer.Interval = 100; // 100ms delay
                    delayTimer.Tick += (s, e) =>
                    {
                        delayTimer.Stop();
                        delayTimer.Dispose();

                        // Re-apply collapsed state to ensure it sticks
                        ApplyCollapsedState();
                    };
                    delayTimer.Start();
                }
            }
        }

        private void SetButtonTextAlignment(HorizontalAlignment alignment)
        {
            btnHome.TextAlign = alignment;
            btnMovies.TextAlign = alignment;
            btnSchedule.TextAlign = alignment;
            btnRooms.TextAlign = alignment;
            btnFood.TextAlign = alignment;
            btnReports.TextAlign = alignment;
            btnStaff.TextAlign = alignment;
        }

        private void SetButtonPadding(Padding padding)
        {
            btnHome.Padding = padding;
            btnMovies.Padding = padding;
            btnSchedule.Padding = padding;
            btnRooms.Padding = padding;
            btnFood.Padding = padding;
            btnReports.Padding = padding;
            btnStaff.Padding = padding;
        }

        private void SetButtonSizes(int width, int height)
        {
            var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff };
            foreach (var btn in buttons)
            {
                if (btn != null)
                {
                    btn.Size = new Size(width, height);
                    btn.Width = width;  // Explicitly set width
                    btn.Height = height; // Explicitly set height

                    // Debug output
                    System.Diagnostics.Debug.WriteLine($"SetButtonSizes - {btn.Name}: Size set to ({width}, {height}), Actual size: ({btn.Width}, {btn.Height})");
                }
            }
        }

        private void SetButtonPositions(bool collapsed)
        {
            var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff, guna2Button1 };

            if (collapsed)
            {
                // Position buttons to fill the collapsed sidebar width
                int buttonX = 0; // Start from left edge
                int currentY = 0;

                foreach (var btn in buttons)
                {
                    if (btn != null)
                    {
                        btn.Location = new Point(buttonX, currentY);
                        currentY += btn.Height; // Stack buttons vertically with no gap

                        // Force the button to refresh its display
                        btn.Invalidate();
                        btn.Update();

                        // Debug output
                        System.Diagnostics.Debug.WriteLine($"Button {btn.Name}: Position=({btn.Location.X}, {btn.Location.Y}), Size=({btn.Width}, {btn.Height}), Text='{btn.Text}'");
                    }
                }
            }
            else
            {
                // Restore original positions for expanded sidebar
                btnHome.Location = new Point(0, 0);
                btnMovies.Location = new Point(0, 60);
                btnSchedule.Location = new Point(0, 120);
                btnRooms.Location = new Point(0, 180);
                btnFood.Location = new Point(0, 240);
                btnReports.Location = new Point(0, 300);
                btnStaff.Location = new Point(0, 360);
            }
        }



        private void SetupToggleButton()
        {
            if (btnToggleSidebar != null)
            {
                // Ensure toggle button is properly configured
                btnToggleSidebar.Visible = true;
                btnToggleSidebar.Enabled = true;
                btnToggleSidebar.Text = sidebarExpanded ? "◀" : "▶";

                if (sidebarExpanded)
                {
                    btnToggleSidebar.Location = new Point(303, 31);
                    btnToggleSidebar.Size = new Size(53, 49);
                }
                else
                {
                    btnToggleSidebar.Location = new Point(5, 25);
                    btnToggleSidebar.Size = new Size(40, 35);
                }

                // Ensure it's on top
                btnToggleSidebar.BringToFront();

                // Force refresh
                btnToggleSidebar.Invalidate();
                btnToggleSidebar.Update();

                System.Diagnostics.Debug.WriteLine($"SetupToggleButton: Position={btnToggleSidebar.Location}, Visible={btnToggleSidebar.Visible}, Text='{btnToggleSidebar.Text}'");
            }
        }

        private void EnsureSidebarWidth()
        {
            int expectedWidth = sidebarExpanded ? SIDEBAR_EXPANDED_WIDTH : SIDEBAR_COLLAPSED_WIDTH;
            if (panelSidebar.Width != expectedWidth)
            {
                System.Diagnostics.Debug.WriteLine($"Width drift detected! Correcting sidebar width: {panelSidebar.Width} -> {expectedWidth}");
                panelSidebar.Width = expectedWidth;
                UpdateMainPanelLayout();
                this.SuspendLayout();
                panelSidebar.SuspendLayout();
                try
                {
                    panelSidebar.Invalidate();
                    this.PerformLayout();
                }
                finally
                {
                    panelSidebar.ResumeLayout(false);
                    this.ResumeLayout(false);
                }
            }
        }

        private void EnsureToggleButtonVisibility()
        {
            EnsureSidebarWidth();
            if (btnToggleSidebar != null && !this.IsDisposed && this.IsHandleCreated)
            {
                if (sidebarExpanded)
                {
                    btnToggleSidebar.Location = new Point(303, 31); // Keep original Designer position
                    btnToggleSidebar.Size = new Size(53, 49);
                    btnToggleSidebar.Text = "◀";
                }
                else
                {
                    btnToggleSidebar.Location = new Point(5, 25);
                    btnToggleSidebar.Size = new Size(40, 35);
                    btnToggleSidebar.Text = "▶";
                }

                btnToggleSidebar.Visible = true;
                btnToggleSidebar.BringToFront();
                //System.Diagnostics.Debug.WriteLine($"Toggle button - Position: {btnToggleSidebar.Location}, Size: {btnToggleSidebar.Size}, Visible: {btnToggleSidebar.Visible}, Parent: {btnToggleSidebar.Parent?.Name}");

                btnToggleSidebar.Invalidate();
                btnToggleSidebar.Update();

                if (panelLogo != null)
                {
                    panelLogo.Visible = true;
                    panelLogo.BringToFront();
                    panelLogo.Invalidate();
                }

                if (panelSidebar != null)
                {
                    panelSidebar.BringToFront();
                }
            }
        }

        private void RefreshChildFormLayout()
        {
            this.SuspendLayout();
            panelMain.SuspendLayout();
            panelContent.SuspendLayout();

            // Suspend child form layout if exists
            if (currentChildForm != null && !currentChildForm.IsDisposed)
            {
                currentChildForm.SuspendLayout();
            }

            try
            {
                UpdateMainPanelLayout();

                this.PerformLayout();
                panelMain.PerformLayout();
                panelContent.PerformLayout();

                if (currentChildForm != null && !currentChildForm.IsDisposed)
                {
                    currentChildForm.PerformLayout();
                }
            }
            finally
            {
                // Resume all layouts at once
                if (currentChildForm != null && !currentChildForm.IsDisposed)
                {
                    currentChildForm.ResumeLayout(false);
                }
                panelContent.ResumeLayout(false);
                panelMain.ResumeLayout(false);
                this.ResumeLayout(true);
            }

            var refreshTimer = new Timer();
            refreshTimer.Interval = 10; 
            refreshTimer.Tick += (refreshSender, refreshArgs) => {
                refreshTimer.Stop();
                refreshTimer.Dispose();

                if (currentChildForm != null && !currentChildForm.IsDisposed && currentChildForm.IsHandleCreated)
                {
                    currentChildForm.Invalidate();
                }
            };
            refreshTimer.Start();
        }

        private void EnsureProperLayout()
        {
            panelSidebar.Dock = DockStyle.Left;

            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContent.Dock = DockStyle.Fill;
            UpdateMainPanelLayout();

            this.PerformLayout();
            panelMain.PerformLayout();
            panelContent.PerformLayout();
            this.Refresh();
        }

        private void UpdateMainPanelLayout()
        {
            // Calculate the exact position and size for panelMain
            int leftPosition = panelSidebar.Width;
            int availableWidth = this.ClientSize.Width - leftPosition;
            int availableHeight = this.ClientSize.Height;

            // Set panelMain to fill the remaining space
            panelMain.Location = new Point(leftPosition, 0);
            panelMain.Size = new Size(availableWidth, availableHeight);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            // Ensure panelMain always fills the remaining space
            if (panelMain != null && panelSidebar != null && this.ClientSize.Width > 0)
            {
                UpdateMainPanelLayout();
            }

            // Ensure toggle button remains visible after layout changes
            EnsureToggleButtonVisibility();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            // Ensure all buttons visibility when form is resized
            EnsureAllMenuButtonsVisible();
            if (btnToggleSidebar != null)
            {
                EnsureToggleButtonVisibility();
            }
        }

        private void MainForm_SizeChanged(object sender, EventArgs e)
        {
            // Ensure all buttons visibility when form size changes
            EnsureAllMenuButtonsVisible();
            if (btnToggleSidebar != null)
            {
                EnsureToggleButtonVisibility();
            }
        }

        private void EnsureAllMenuButtonsVisible()
        {
            if (!this.IsDisposed && this.IsHandleCreated)
            {
                if (sidebarExpanded)
                {
                    btnHome.Location = new Point(0, 0);
                    btnHome.Size = new Size(373, 60);
                    btnHome.Visible = true;
                    btnHome.BringToFront();

                    btnMovies.Location = new Point(0, 60);
                    btnMovies.Size = new Size(373, 60);
                    btnMovies.Visible = true;
                    btnMovies.BringToFront();

                    btnSchedule.Location = new Point(0, 120);
                    btnSchedule.Size = new Size(373, 60);
                    btnSchedule.Visible = true;
                    btnSchedule.BringToFront();

                    btnRooms.Location = new Point(0, 180);
                    btnRooms.Size = new Size(373, 60);
                    btnRooms.Visible = true;
                    btnRooms.BringToFront();

                    btnFood.Location = new Point(0, 240);
                    btnFood.Size = new Size(373, 60);
                    btnFood.Visible = true;
                    btnFood.BringToFront();

                    btnReports.Location = new Point(0, 300);
                    btnReports.Size = new Size(373, 60);
                    btnReports.Visible = true;
                    btnReports.BringToFront();

                    btnStaff.Location = new Point(0, 360);
                    btnStaff.Size = new Size(373, 60);
                    btnStaff.Visible = true;
                    btnStaff.BringToFront();

                    // Force refresh of panelMenu
                    panelMenu.Invalidate();
                    panelMenu.Update();
                }
                else
                {
                    var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff };
                    foreach (var btn in buttons)
                    {
                        if (btn != null)
                        {
                            btn.Visible = true;
                            btn.BringToFront();
                        }
                    }

                    //System.Diagnostics.Debug.WriteLine("EnsureAllMenuButtonsVisible: Collapsed state - only ensuring visibility");
                }
            }
        }

        private void StartToggleButtonVisibilityTimer()
        {
            // Stop existing timer if any
            if (toggleButtonVisibilityTimer != null)
            {
                toggleButtonVisibilityTimer.Stop();
                toggleButtonVisibilityTimer.Dispose();
            }

            toggleButtonVisibilityTimer = new Timer();
            toggleButtonVisibilityTimer.Interval = 1000; 
            toggleButtonVisibilityTimer.Tick += (s, e) =>
            {
                if (!this.IsDisposed && this.IsHandleCreated && btnToggleSidebar != null)
                {
                    if (!btnToggleSidebar.Visible)
                    {
                        EnsureToggleButtonVisibility();
                    }
                }
            };
            toggleButtonVisibilityTimer.Start();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (this.WindowState != FormWindowState.Minimized)
            {
                EnsureProperLayout();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (sidebarAnimationTimer != null)
            {
                sidebarAnimationTimer.Stop();
                sidebarAnimationTimer.Dispose();
                sidebarAnimationTimer = null;
            }

            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            userService?.Dispose();

            base.OnFormClosed(e);
        }

        private void ApplyCollapsedState()
        {
            if (!sidebarExpanded)
            {
                var buttons = new[] { btnHome, btnMovies, btnSchedule, btnRooms, btnFood, btnReports, btnStaff, guna2Button1 };

                btnHome.Text = "🏠";
                btnMovies.Text = "🎭";
                btnSchedule.Text = "📅";
                btnRooms.Text = "🏛️";
                btnFood.Text = "🍿";
                btnReports.Text = "📊";
                btnStaff.Text = "👥";

                int currentY = 0;
                foreach (var btn in buttons)
                {
                    if (btn != null)
                    {
                        btn.Size = new Size(SIDEBAR_COLLAPSED_WIDTH, 50);
                        btn.Location = new Point(0, currentY);
                        btn.TextAlign = HorizontalAlignment.Center;
                        btn.Padding = new Padding(0, 0, 0, 0);
                        btn.Font = new Font("Be Vietnam Pro", 16F, FontStyle.Bold);
                        btn.Visible = true;
                        btn.BringToFront();
                        btn.Invalidate();

                        currentY += 50;

                        System.Diagnostics.Debug.WriteLine($"ApplyCollapsedState - {btn.Name}: Text='{btn.Text}', Size=({btn.Width},{btn.Height})");
                    }
                }

                panelMenu.Width = SIDEBAR_COLLAPSED_WIDTH;
                panelMenu.Invalidate();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            AuthorizationManager.Logout();

            var formLogin = new Auth.LoginForm();
            formLogin.LoginSuccessful += (loginSender, loginUser) =>
            {
                this.currentUser = loginUser;
                AuthorizationManager.Login(this.currentUser);
                this.InitializeUI();
                this.Show();

                formLogin.Close();
            };

            formLogin.FormClosed += (closeSender, closeArgs) =>
            {
                if (this.currentUser == null || !AuthorizationManager.IsAuthenticated)
                {
                    Application.Exit();
                }
            };

            this.Hide();
            formLogin.Show();
        }
    }
}
