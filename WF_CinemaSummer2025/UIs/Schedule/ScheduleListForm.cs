using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;
using WF_CinemaSummer2025.UIs.Ticket;

namespace WF_CinemaSummer2025.UIs.Schedule
{
    public partial class ScheduleListForm : Form
    {
        private ScheduleService scheduleService;
        private List<schedule> schedules;
        private List<schedule> filteredSchedules;
        private List<room> allRooms;
        private user currentUser;

        private int currentPage = 1;
        private int itemsPerPage = 12;
        private int totalPages = 1;

        public ScheduleListForm()
        {
            InitializeComponent();
            scheduleService = new ScheduleService();

            currentUser = new user { roleid = 0 }; // default user role

            this.Text = "Quản Lý Lịch Chiếu";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeSearchControls();
            LoadScheduleData();
        }

        public ScheduleListForm(user user)
        {
            InitializeComponent();
            scheduleService = new ScheduleService();
            currentUser = user;

            this.Text = "Quản Lý Lịch Chiếu";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeSearchControls();
            LoadScheduleData();
        }

        private void InitializeSearchControls()
        {
            try
            {
                allRooms = scheduleService.GetAllActiveRooms();
                cmbRoom.Items.Clear();
                cmbRoom.Items.Add("-- Tất cả phòng --");

                if (allRooms != null)
                {
                    foreach (var room in allRooms.OrderBy(r => r.room_name))
                    {
                        cmbRoom.Items.Add($"{room.room_name} (Sức chứa: {room.capacity})");
                    }
                }

                cmbRoom.SelectedIndex = 0;

                txtMovieSearch.KeyDown += (sender, e) => {
                    if (e.KeyCode == Keys.Enter)
                    {
                        btnSearch_Click(sender, e);
                    }
                };
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi khởi tạo controls tìm kiếm: {ex.Message}", false);
            }
        }

        private void LoadScheduleData()
        {
            try
            {
                schedules = scheduleService.GetAllSchedules();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách lịch chiếu: {ex.Message}", false);
            }
        }

        private void ApplyFilters()
        {
            if (schedules == null)
            {
                filteredSchedules = new List<schedule>();
                DisplaySchedules();
                return;
            }

            filteredSchedules = schedules.ToList();

            var movieSearchText = txtMovieSearch?.Text?.Trim();
            if (!string.IsNullOrEmpty(movieSearchText))
            {
                filteredSchedules = filteredSchedules.Where(s =>
                    s.movy?.movie_name?.ToLower().Contains(movieSearchText.ToLower()) == true).ToList();
            }

            if (cmbRoom?.SelectedIndex > 0 && allRooms != null)
            {
                var selectedRoomIndex = cmbRoom.SelectedIndex - 1;
                if (selectedRoomIndex < allRooms.Count)
                {
                    var selectedRoom = allRooms[selectedRoomIndex];
                    filteredSchedules = filteredSchedules.Where(s => s.room_id == selectedRoom.room_id).ToList();
                }
            }

            currentPage = 1;
            CalculatePagination();
            DisplaySchedules();
        }

        private void CalculatePagination()
        {
            if (filteredSchedules == null || !filteredSchedules.Any())
            {
                totalPages = 1;
                currentPage = 1;
            }
            else
            {
                totalPages = (int)Math.Ceiling((double)filteredSchedules.Count / itemsPerPage);
                if (currentPage > totalPages) currentPage = totalPages;
                if (currentPage < 1) currentPage = 1;
            }

            UpdatePaginationControls();
        }

        private void UpdatePaginationControls()
        {
            lblPageInfo.Text = $"Trang {currentPage} / {totalPages}";
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;

            var totalCount = filteredSchedules?.Count ?? 0;
            var startItem = totalCount > 0 ? ((currentPage - 1) * itemsPerPage) + 1 : 0;
            var endItem = Math.Min(currentPage * itemsPerPage, totalCount);

            lblPageInfo.Text = $"Trang {currentPage}/{totalPages} ({startItem}-{endItem} / {totalCount})";
        }

        private void DisplaySchedules()
        {
            flpSchedules.Controls.Clear();
            flpSchedules.AutoScroll = true;
            flpSchedules.WrapContents = true;
            flpSchedules.FlowDirection = FlowDirection.LeftToRight;

            if (filteredSchedules == null || !filteredSchedules.Any())
            {
                // Display "No Data" message
                var noDataPanel = new Guna.UI2.WinForms.Guna2Panel
                {
                    Size = new Size(500, 250),
                    Margin = new Padding(50),
                    BorderRadius = 15,
                    FillColor = Color.FromArgb(248, 249, 250),
                    BorderColor = Color.FromArgb(220, 221, 225),
                    BorderThickness = 2
                };

                var noDataIcon = new Label
                {
                    Text = "🗓️", // Calendar emoji
                    Font = new Font("Segoe UI Emoji", 56),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Location = new Point(220, 40),
                    Size = new Size(60, 70),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var noDataLabel = new Label
                {
                    Text = "Chưa có lịch chiếu nào",
                    Font = new Font("Be Vietnam Pro", 18, FontStyle.Bold),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Location = new Point(50, 130),
                    Size = new Size(400, 35),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var noDataSubLabel = new Label
                {
                    Text = "Nhấn 'Thêm lịch' để tạo lịch chiếu mới",
                    Font = new Font("Be Vietnam Pro", 12, FontStyle.Regular),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Location = new Point(50, 175),
                    Size = new Size(400, 30),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                noDataPanel.Controls.Add(noDataIcon);
                noDataPanel.Controls.Add(noDataLabel);
                noDataPanel.Controls.Add(noDataSubLabel);
                flpSchedules.Controls.Add(noDataPanel);
                return;
            }

            var startIndex = (currentPage - 1) * itemsPerPage;
            var pageItems = filteredSchedules.Skip(startIndex).Take(itemsPerPage).ToList();

            foreach (var schedule in pageItems)
            {
                var scheduleCard = CreateScheduleCard(schedule);
                flpSchedules.Controls.Add(scheduleCard);
            }
        }

        private Guna.UI2.WinForms.Guna2Panel CreateScheduleCard(schedule schedule)
        {
            var cardContainer = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size((int)(380 * 1.35), (int)(170 * 1.35)),
                Margin = new Padding(15),
                BorderRadius = 8,
                FillColor = Color.FromArgb(40, 40, 40),
                ShadowDecoration = { Enabled = false },
                Tag = schedule
            };

            cardContainer.BorderColor = Color.FromArgb(60, 60, 60);
            cardContainer.BorderThickness = 1;
            cardContainer.BorderStyle = System.Drawing.Drawing2D.DashStyle.Solid;

            var headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel
            {
                Size = new Size((int)(380 * 1.35), (int)(50 * 1.35)),
                Location = new Point(0, 0),
                BorderRadius = 0,
                FillColor = Color.FromArgb(220, 220, 220),
                FillColor2 = Color.FromArgb(200, 200, 200),
                GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
            };

            var movieName = schedule.movy != null ? schedule.movy.movie_name : "N/A";
            var titleLabel = new Label
            {
                Text = $"🎬 {movieName}",
                Font = new Font("Be Vietnam Pro", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point((int)(15 * 1.35), (int)(12 * 1.35)),
                Size = new Size((int)(350 * 1.35), (int)(25 * 1.35)),
                BackColor = Color.Transparent
            };

            var contentPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size((int)(380 * 1.35), (int)(120 * 1.35)),
                Location = new Point(0, (int)(50 * 1.35)),
                FillColor = Color.FromArgb(40, 40, 40),
                BorderRadius = 0
            };

            var roomName = schedule.room != null ? schedule.room.room_name : "N/A";
            var roomLabel = new Label
            {
                Text = $"🏠 {roomName}",
                Font = new Font("Be Vietnam Pro", (int)(10 * 1.35), FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 180),
                Location = new Point((int)(20 * 1.35), (int)(15 * 1.35)),
                Size = new Size((int)(160 * 1.35), (int)(20 * 2)),
                BackColor = Color.Transparent
            };

            var capacity = schedule.room != null ? schedule.room.capacity.ToString() : "N/A";
            var capacityLabel = new Label
            {
                Text = $"👥 {capacity} chỗ",
                Font = new Font("Be Vietnam Pro", (int)(9 * 1.35), FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                Location = new Point((int)(200 * 1.35), (int)(15 * 1.35)),
                Size = new Size((int)(160 * 1.35), (int)(20 * 1.35)),
                BackColor = Color.Transparent
            };

            var showTime = schedule.show_time.ToString("dd/MM/yyyy HH:mm");
            var timeLabel = new Label
            {
                Text = $"🕒 {showTime}",
                Font = new Font("Be Vietnam Pro", (int)(10 * 1.35), FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point((int)(20 * 1.35), (int)(40 * 1.35)),
                Size = new Size((int)(200 * 1.35), (int)(25 * 1.35)),
                BackColor = Color.Transparent
            };

            var duration = schedule.movy != null ? schedule.movy.duration.ToString() : "N/A";
            var durationLabel = new Label
            {
                Text = $"⏱️ {duration} phút",
                Font = new Font("Be Vietnam Pro", (int)(9 * 1.35), FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 160, 160),
                Location = new Point((int)(200 * 1.44), (int)(40 * 1.35)),
                Size = new Size((int)(160 * 1.35), (int)(20 * 1.35)),
                BackColor = Color.Transparent
            };

            var statusPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size((int)(340 * 1.35), (int)(35 * 1.35)),
                Location = new Point((int)(20 * 1.35), (int)(75 * 1.35)),
                BorderRadius = 12,
                BackColor = Color.Transparent,
                FillColor = GetStatusColor(schedule)
            };

            var statusLabel = new Label
            {
                Text = GetStatusText(schedule),
                Font = new Font("Be Vietnam Pro", (int)(10 * 1.35), FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point((int)(10 * 1.35), (int)(8 * 1.35)),
                Size = new Size((int)(320 * 1.35), (int)(25 * 1.35)),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
            };

            headerPanel.Controls.Add(titleLabel);
            contentPanel.Controls.Add(roomLabel);
            contentPanel.Controls.Add(capacityLabel);
            contentPanel.Controls.Add(timeLabel);
            contentPanel.Controls.Add(durationLabel);
            statusPanel.Controls.Add(statusLabel);
            contentPanel.Controls.Add(statusPanel);

            cardContainer.Controls.Add(headerPanel);
            cardContainer.Controls.Add(contentPanel);

            var normalBorderColor = Color.FromArgb(60, 60, 60);
            var hoverBorderColor = Color.FromArgb(100, 100, 100);
            var currentBorderColor = normalBorderColor;

            cardContainer.MouseEnter += (s, e) => {
                currentBorderColor = hoverBorderColor;
                cardContainer.FillColor = Color.FromArgb(50, 50, 50);
                cardContainer.Invalidate();
            };

            cardContainer.MouseLeave += (s, e) => {
                currentBorderColor = normalBorderColor;
                cardContainer.FillColor = Color.FromArgb(40, 40, 40);
                cardContainer.Invalidate();
            };

            cardContainer.Paint += (sender, e) => {
                var rect = new Rectangle(1, 1, cardContainer.Width - 2, cardContainer.Height - 2);
                using (var pen = new Pen(currentBorderColor, 2))
                {
                    using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        int radius = 15;
                        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                        path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
                        path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
                        path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
                        path.CloseFigure();
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };

            AddClickEventToCard(cardContainer, schedule);
            AddClickEventToCard(headerPanel, schedule);
            AddClickEventToCard(contentPanel, schedule);
            AddClickEventToCard(titleLabel, schedule);
            AddClickEventToCard(roomLabel, schedule);
            AddClickEventToCard(timeLabel, schedule);

            if (currentUser != null && currentUser.roleid == 0) // Assuming roleid 0 is for administrators/managers
            {
                var contextMenu = CreateScheduleContextMenu(schedule);
                cardContainer.ContextMenuStrip = contextMenu;
                headerPanel.ContextMenuStrip = contextMenu;
                contentPanel.ContextMenuStrip = contextMenu;
            }

            return cardContainer;
        }

        private void AddClickEventToCard(Control control, schedule schedule)
        {
            control.Click += (sender, e) => ScheduleCard_Click(schedule);
            control.Cursor = Cursors.Hand;
        }

        private ContextMenuStrip CreateScheduleContextMenu(schedule schedule)
        {
            var contextMenu = new ContextMenuStrip();
            contextMenu.Font = new Font("Be Vietnam Pro", 10F);

            bool isCurrentlyShowing = IsScheduleCurrentlyShowing(schedule);
            bool hasPassedShowTime = HasSchedulePassedShowTime(schedule);
            bool canEdit = !isCurrentlyShowing && !hasPassedShowTime;

            var viewTicketsItem = new ToolStripMenuItem("🎟️ Hiển thị danh sách vé");
            viewTicketsItem.Click += (sender, e) => ViewTickets_Click(schedule);
            contextMenu.Items.Add(viewTicketsItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var editItem = new ToolStripMenuItem("📝 Chỉnh sửa lịch chiếu");
            editItem.Click += (sender, e) => EditSchedule_Click(schedule);
            editItem.Enabled = canEdit;
            if (!canEdit)
            {
                editItem.ForeColor = Color.Gray;
                if (isCurrentlyShowing)
                    editItem.ToolTipText = "Không thể chỉnh sửa lịch chiếu đang diễn ra";
                else if (hasPassedShowTime)
                    editItem.ToolTipText = "Không thể chỉnh sửa lịch chiếu đã kết thúc";
            }
            contextMenu.Items.Add(editItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var deleteItem = new ToolStripMenuItem("🗑️ Xóa lịch chiếu");
            deleteItem.ForeColor = Color.FromArgb(220, 53, 69);
            deleteItem.Click += (sender, e) => DeleteSchedule_Click(schedule);
            deleteItem.Enabled = canEdit;
            if (!canEdit)
            {
                deleteItem.ForeColor = Color.Gray;
                if (isCurrentlyShowing)
                    deleteItem.ToolTipText = "Không thể xóa lịch chiếu đang diễn ra";
                else if (hasPassedShowTime)
                    deleteItem.ToolTipText = "Không thể xóa lịch chiếu đã kết thúc";
            }
            contextMenu.Items.Add(deleteItem);

            return contextMenu;
        }

        private void ScheduleCard_Click(schedule schedule)
        {
            var movieName = schedule.movy != null ? schedule.movy.movie_name : "N/A";
            var roomName = schedule.room != null ? schedule.room.room_name : "N/A";
            var showTime = schedule.show_time.ToString("dd/MM/yyyy HH:mm");
            var duration = schedule.movy != null ? schedule.movy.duration.ToString() : "N/A";
            var capacity = schedule.room != null ? schedule.room.capacity.ToString() : "N/A";

            string scheduleInfo = $"🎬 Phim: {movieName}\n" +
                                  $"🏠 Phòng: {roomName}\n" +
                                  $"🕒 Giờ chiếu: {showTime}\n" +
                                  $"⏱️ Thời lượng: {duration} phút\n" +
                                  $"👥 Sức chứa: {capacity} chỗ";

            ErrorMessageForm.Show(scheduleInfo, true);
        }

        private void ViewTickets_Click(schedule schedule)
        {
            var mainForm = FindMainForm();
            if (mainForm != null)
            {
                var ticketListForm = new TicketListForm(schedule, currentUser);
                mainForm.OpenChildForm(ticketListForm);
            }
            else
            {
                // Fallback if not embedded in a MainForm (e.g., for direct testing)
                var ticketListForm = new TicketListForm(schedule, currentUser);
                ticketListForm.ShowDialog();
            }
        }

        private MainForm FindMainForm()
        {
            // Traverse up the control hierarchy to find the MainForm
            Control parent = this.Parent;
            while (parent != null && !(parent is MainForm))
            {
                parent = parent.Parent;
            }
            return parent as MainForm;
        }

        private void EditSchedule_Click(schedule schedule)
        {
            if (IsScheduleCurrentlyShowing(schedule))
            {
                ErrorMessageForm.Show("Không thể chỉnh sửa lịch chiếu đang diễn ra!", false);
                return;
            }

            if (HasSchedulePassedShowTime(schedule))
            {
                ErrorMessageForm.Show("Không thể chỉnh sửa lịch chiếu đã kết thúc!", false);
                return;
            }

            var editForm = new AddEditScheduleForm(schedule);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadScheduleData();
            }
        }

        private void DeleteSchedule_Click(schedule schedule)
        {
            if (IsScheduleCurrentlyShowing(schedule))
            {
                ErrorMessageForm.Show("Không thể xóa lịch chiếu đang diễn ra!", false);
                return;
            }

            if (HasSchedulePassedShowTime(schedule))
            {
                ErrorMessageForm.Show("Không thể xóa lịch chiếu đã kết thúc!", false);
                return;
            }

            var movieName = schedule.movy != null ? schedule.movy.movie_name : "N/A";
            var showTime = schedule.show_time.ToString("dd/MM/yyyy HH:mm");
            var scheduleName = $"{movieName} - {showTime}";

            var result = ConfirmDeleteForm.ShowDialog(scheduleName, "lịch chiếu");

            if (result == DialogResult.OK)
            {
                try
                {
                    bool deleteSuccess = scheduleService.DeleteSchedule(schedule.schedule_id);
                    if (deleteSuccess)
                    {
                        ErrorMessageForm.Show($"✅ Xóa lịch chiếu \"{scheduleName}\" thành công!", true);
                        LoadScheduleData();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Không tìm thấy lịch chiếu cần xóa!", false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessageForm.Show($"Lỗi khi xóa lịch chiếu: {ex.Message}", false);
                }
            }
        }

        private void btnAddSchedule_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditScheduleForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadScheduleData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadScheduleData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtMovieSearch.Text = "";
            cmbRoom.SelectedIndex = 0;
            ApplyFilters();
        }

        private bool IsScheduleCurrentlyShowing(schedule schedule)
        {
            var now = DateTime.Now;
            var showTime = schedule.show_time;
            var movieDuration = schedule.movy?.duration ?? 120; // Default to 120 minutes if duration is null
            var endTime = showTime.AddMinutes(movieDuration);

            return now >= showTime && now <= endTime;
        }

        private bool HasSchedulePassedShowTime(schedule schedule)
        {
            var now = DateTime.Now;
            var showTime = schedule.show_time;
            var movieDuration = schedule.movy?.duration ?? 120; // Default to 120 minutes if duration is null
            var endTime = showTime.AddMinutes(movieDuration);

            return now > endTime;
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                CalculatePagination();
                DisplaySchedules();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                CalculatePagination();
                DisplaySchedules();
            }
        }

        private Color GetStatusColor(schedule schedule)
        {
            var now = DateTime.Now;
            var showTime = schedule.show_time;
            var duration = schedule.movy?.duration ?? 0;
            var endTime = showTime.AddMinutes(duration);

            if (showTime > now)
            {
                // Upcoming
                return Color.FromArgb(52, 152, 219); // Blue
            }
            else if (showTime <= now && now < endTime)
            {
                // Currently showing
                return Color.FromArgb(241, 196, 15); // Yellow/Orange
            }
            else
            {
                // Ended
                return Color.FromArgb(193, 17, 25); // Red
            }
        }

        private string GetStatusText(schedule schedule)
        {
            var now = DateTime.Now;
            var showTime = schedule.show_time;
            var duration = schedule.movy?.duration ?? 0;
            var endTime = showTime.AddMinutes(duration);

            if (showTime > now)
            {
                return "🟢 Sắp chiếu";
            }
            else if (showTime <= now && now < endTime)
            {
                return "🟡 Đang chiếu";
            }
            else
            {
                return "🔴 Đã chiếu";
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
            {
                LoadScheduleData();
            }
        }

        private void ScheduleListForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar1.BindingContainer = flpSchedules;
            guna2VScrollBar1.AutoScroll = true;
        }
    }
}