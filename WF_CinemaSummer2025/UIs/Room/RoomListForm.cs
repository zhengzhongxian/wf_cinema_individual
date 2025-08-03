﻿using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Room
{
    public partial class RoomListForm : Form
    {
        private RoomService roomService;
        private user currentUser;

private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private int totalPages = 0;

        public RoomListForm(user loggedInUser)
        {
            InitializeComponent();

this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();

            roomService = new RoomService();
            currentUser = loggedInUser;

            InitializeUI();
            LoadRoomData();

            this.Load += RoomListForm_Load;
            this.Resize += RoomListForm_Resize;
        }

        private void RoomListForm_Load(object sender, EventArgs e)
        {

        }

        private void RoomListForm_Resize(object sender, EventArgs e)
        {

        }

private void AddBackButton()
        {
            var lblTitle = new Label();
            lblTitle.Text = "🏢 Quản lý Phòng Chiếu";
            lblTitle.Font = new Font("Be Vietnam Pro", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 18);

            panelTop.Controls.Add(lblTitle);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void InitializeUI()
        {
            this.Text = "Quản lý Phòng Chiếu";

AddBackButton();

if (this.TopLevel)
            {
                this.WindowState = FormWindowState.Maximized;
                this.StartPosition = FormStartPosition.CenterScreen;
            }

SetupDataGridView();

cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Tất cả");
            cmbStatusFilter.Items.Add("Hoạt động");
            cmbStatusFilter.Items.Add("Bảo trì");
            cmbStatusFilter.Items.Add("Ngưng hoạt động");
            cmbStatusFilter.SelectedIndex = 0;

cmbPageSize.Items.Clear();
            cmbPageSize.Items.AddRange(new object[] { 5, 10, 20, 50 });
            cmbPageSize.SelectedItem = pageSize;

cmbStatusFilter.SelectedIndexChanged += cmbstatusFilter_SelectedIndexChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbPageSize.SelectedIndexChanged += CmbPageSize_SelectedIndexChanged;

UpdatePaginationControls();
        }

        private void SetupDataGridView()
        {

            dgvRooms.AutoGenerateColumns = false;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.ReadOnly = true;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.MultiSelect = false;

dgvRooms.BackgroundColor = Color.FromArgb(15, 16, 18);
            dgvRooms.BorderStyle = BorderStyle.None;
            dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRooms.GridColor = Color.FromArgb(45, 45, 48);

dgvRooms.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 31, 33);
            dgvRooms.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvRooms.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
            dgvRooms.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgvRooms.DefaultCellStyle.BackColor = Color.FromArgb(25, 26, 28);
            dgvRooms.DefaultCellStyle.ForeColor = Color.White;
            dgvRooms.DefaultCellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
            dgvRooms.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRooms.DefaultCellStyle.Font = new Font("Be Vietnam Pro", 10F);
            dgvRooms.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRooms.RowTemplate.Height = 50;

dgvRooms.RowHeadersVisible = false;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgvRooms.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRooms.ColumnHeadersDefaultCellStyle.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
            dgvRooms.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRooms.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 6, 5, 6);
            dgvRooms.ColumnHeadersHeight = 45;

dgvRooms.Columns.Clear();

dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RoomName",
                HeaderText = "🏛️ TÊN PHÒNG",
                DataPropertyName = "room_name",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 152, 219),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "📝 MÔ TẢ",
                DataPropertyName = "description",
                Width = 350,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    WrapMode = DataGridViewTriState.True
                }
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Capacity",
                HeaderText = "👥 SỨC CHỨA",
                DataPropertyName = "capacity",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 204, 113)
                }
            });

var statusColumn = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "📊 TRẠNG THÁI",
                DataPropertyName = "status",
                Width = 160
            };
            dgvRooms.Columns.Add(statusColumn);

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "📅 NGÀY TẠO",
                DataPropertyName = "created_at",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm",
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Be Vietnam Pro", 9F),
                    ForeColor = Color.FromArgb(149, 165, 166)
                }
            });

dgvRooms.CellMouseEnter += (sender, e) => {
                if (e.RowIndex >= 0)
                {
                    dgvRooms.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                }
            };

            dgvRooms.CellMouseLeave += (sender, e) => {
                if (e.RowIndex >= 0)
                {

                    if (e.RowIndex % 2 == 0)
                        dgvRooms.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(25, 26, 28);
                    else
                        dgvRooms.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(30, 31, 33);
                }
            };

dgvRooms.CellFormatting += DgvRooms_CellFormatting;
        }

        private void DgvRooms_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (dgvRooms.Columns[e.ColumnIndex].Name == "Status" && e.RowIndex >= 0)
            {
                var roomData = dgvRooms.Rows[e.RowIndex].DataBoundItem as room;
                if (roomData != null && !string.IsNullOrEmpty(roomData.status))
                {
                    string status = roomData.status.Trim();

var cellStyle = new DataGridViewCellStyle();
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cellStyle.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);

switch (status)
                    {
                        case "Hoạt động":
                            cellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                            cellStyle.BackColor = Color.FromArgb(25, 26, 28);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
                            e.Value = "✅ HOẠT ĐỘNG";
                            break;
                        case "Bảo trì":
                            cellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                            cellStyle.BackColor = Color.FromArgb(25, 26, 28);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
                            e.Value = "🔧 BẢO TRÌ";
                            break;
                        case "Ngưng hoạt động":
                            cellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                            cellStyle.BackColor = Color.FromArgb(25, 26, 28);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
                            e.Value = "❌ NGƯNG HOẠT ĐỘNG";
                            break;
                        default:
                            cellStyle.ForeColor = Color.FromArgb(149, 165, 166);
                            cellStyle.BackColor = Color.FromArgb(25, 26, 28);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(193, 17, 25);
                            e.Value = "❓ KHÔNG XÁC ĐỊNH";
                            break;
                    }

e.CellStyle = cellStyle;
                    e.FormattingApplied = true;
                }
            }
        }

        private void LoadRoomData()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "Tất cả";

                var result = roomService.GetRoomsWithPaging(currentPage, pageSize, searchText, statusFilter);

dgvRooms.DataSource = null;
                dgvRooms.Refresh();

dgvRooms.DataSource = result.rooms;

dgvRooms.Invalidate();
                dgvRooms.Update();
                dgvRooms.Refresh();

                totalRecords = result.totalRecords;
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

var allRooms = roomService.GetAllRooms();
                UpdateStatistics(allRooms);

UpdatePaginationControls();

foreach (DataGridViewRow row in dgvRooms.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvRooms.Columns[cell.ColumnIndex].Name == "Status")
                        {
                            dgvRooms.InvalidateCell(cell);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePaginationControls()
        {

            lblPageInfo.Text = $"Trang {currentPage} / {Math.Max(totalPages, 1)} (Tổng: {totalRecords} bản ghi)";

btnFirstPage.Enabled = currentPage > 1;
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
            btnLastPage.Enabled = currentPage < totalPages;

txtCurrentPage.Text = currentPage.ToString();
        }

        private void UpdateStatistics(System.Collections.Generic.List<room> rooms)
        {
            lblTotalRooms.Text = $"Tổng số phòng: {rooms.Count}";
            lblActiveRooms.Text = $"Hoạt động: {rooms.Count(r => r.status == "Hoạt động")}";
            lblMaintenanceRooms.Text = $"Bảo trì: {rooms.Count(r => r.status == "Bảo trì")}";
        }

private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRoomData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {

                Control currentControl = this;
                while (currentControl.Parent != null)
                {
                    currentControl = currentControl.Parent;
                    if (currentControl is MainForm mainForm)
                    {
                        var addForm = new AddRoomForm(currentUser);
                        mainForm.OpenChildForm(addForm);
                        return;
                    }
                }

var addFormFallback = new AddRoomForm(currentUser);
                if (addFormFallback.ShowDialog() == DialogResult.OK)
                {
                    LoadRoomData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form thêm phòng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần chỉnh sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

var selectedRoom = (room)dgvRooms.SelectedRows[0].DataBoundItem;

            try
            {

                Control currentControl = this;
                while (currentControl.Parent != null)
                {
                    currentControl = currentControl.Parent;
                    if (currentControl is MainForm mainForm)
                    {
                        var updateForm = new UpdateRoomForm(currentUser, selectedRoom);
                        mainForm.OpenChildForm(updateForm);
                        return;
                    }
                }

var updateFormFallback = new UpdateRoomForm(currentUser, selectedRoom);
                if (updateFormFallback.ShowDialog() == DialogResult.OK)
                {
                    LoadRoomData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form chỉnh sửa phòng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRoom = (room)dgvRooms.SelectedRows[0].DataBoundItem;

var result = UIs.Form_Helper.ConfirmDeleteForm.ShowDialog(selectedRoom.room_name, "phòng");

            if (result == DialogResult.OK)
            {
                try
                {
                    bool deleteSuccess = roomService.SoftDeleteRoom(selectedRoom.room_id);
                    if (deleteSuccess)
                    {
                        MessageBox.Show("Xóa phòng thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRoomData();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng cần xóa!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phòng: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbstatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadRoomData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadRoomData();
        }

        private void CmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPageSize.SelectedItem != null)
            {
                pageSize = (int)cmbPageSize.SelectedItem;
                currentPage = 1;
                LoadRoomData();
            }
        }

private void btnFirstPage_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadRoomData();
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadRoomData();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadRoomData();
            }
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadRoomData();
        }

        private void txtCurrentPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (int.TryParse(txtCurrentPage.Text, out int pageNumber))
                {
                    if (pageNumber >= 1 && pageNumber <= totalPages)
                    {
                        currentPage = pageNumber;
                        LoadRoomData();
                    }
                    else
                    {
                        MessageBox.Show($"Số trang phải từ 1 đến {totalPages}!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCurrentPage.Text = currentPage.ToString();
                    }
                }
                else
                {
                    txtCurrentPage.Text = currentPage.ToString();
                }
            }
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbPageSize.SelectedItem.ToString(), out int newPageSize))
            {
                pageSize = newPageSize;
                currentPage = 1;
                LoadRoomData();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

if (!this.TopLevel)
            {
                this.SuspendLayout();
                try
                {
                    this.Dock = DockStyle.Fill;
                    this.WindowState = FormWindowState.Normal;
                }
                finally
                {
                    this.ResumeLayout(false);
                }

var layoutTimer = new System.Windows.Forms.Timer();
                layoutTimer.Interval = 10;
                layoutTimer.Tick += (sender, args) => {
                    layoutTimer.Stop();
                    layoutTimer.Dispose();

                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.PerformLayout();
                    }
                };
                layoutTimer.Start();
            }
        }

        protected override void OnResize(EventArgs e)
        {

            if (this.WindowState == FormWindowState.Minimized) return;

            base.OnResize(e);

if (!this.TopLevel)
            {

                var resizeTimer = new System.Windows.Forms.Timer();
                resizeTimer.Interval = 50;
                resizeTimer.Tick += (timerSender, timerArgs) => {
                    resizeTimer.Stop();
                    resizeTimer.Dispose();

                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.PerformLayout();
                    }
                };
                resizeTimer.Start();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            roomService?.Dispose();
            base.OnFormClosed(e);
        }

        private void panelControls_Paint(object sender, PaintEventArgs e)
        {

        }

private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0) return;

            var selectedRoom = (room)dgvRooms.SelectedRows[0].DataBoundItem;

var result = ConfirmDeleteForm.ShowDialog(selectedRoom.room_name, "phòng");

            if (result == DialogResult.OK)
            {
                try
                {
                    bool deleteSuccess = roomService.SoftDeleteRoom(selectedRoom.room_id);
                    if (deleteSuccess)
                    {
                        MessageBox.Show("Xóa phòng thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRoomData();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng cần xóa!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phòng: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
