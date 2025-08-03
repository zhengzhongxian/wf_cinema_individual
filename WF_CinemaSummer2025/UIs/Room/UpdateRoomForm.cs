﻿using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.UIs;

namespace WF_CinemaSummer2025.UIs.Room
{
    public partial class UpdateRoomForm : Form
    {
        private RoomService roomService;
        private user currentUser;
        private room currentRoom;
        private List<room_sections> roomSections;

        public UpdateRoomForm(user loggedInUser, room roomToUpdate)
        {
            InitializeComponent();
            roomService = new RoomService();
            currentUser = loggedInUser;
            currentRoom = roomToUpdate;
            roomSections = new List<room_sections>();

            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Cập Nhật Phòng Chiếu";

            if (this.TopLevel)
            {
                this.WindowState = FormWindowState.Maximized;
            }

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();

            this.Load += UpdateRoomForm_Load;

            btnAddSection.Click += BtnAddSection_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Hoạt động", "Bảo trì", "Ngưng hoạt động" });
        }

        private void LoadRoomData()
        {
            try
            {
                txtRoomName.Text = currentRoom.room_name ?? "";
                txtDescription.Text = currentRoom.description ?? "";

                string statusToSet = currentRoom.status;

                cmbStatus.SelectedIndex = -1;
                cmbStatus.SelectedItem = null;

                bool found = false;
                for (int i = 0; i < cmbStatus.Items.Count; i++)
                {
                    string itemText = cmbStatus.Items[i].ToString();

                    if (itemText.Equals(statusToSet, StringComparison.Ordinal))
                    {
                        cmbStatus.SelectedIndex = i;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    for (int i = 0; i < cmbStatus.Items.Count; i++)
                    {
                        string itemText = cmbStatus.Items[i].ToString();
                        if (itemText.Equals(statusToSet, StringComparison.OrdinalIgnoreCase))
                        {
                            cmbStatus.SelectedIndex = i;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    cmbStatus.SelectedIndex = 0;
                }

                var sections = roomService.GetRoomSections(currentRoom.room_id);
                roomSections.Clear();
                roomSections.AddRange(sections);

                if (roomSections.Count == 0)
                {
                    AddDefaultSection();
                }

                this.BeginInvoke(new Action(() => {
                    RefreshSectionList();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu phòng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddDefaultSection()
        {
            var defaultSection = new room_sections
            {
                section_id = Guid.NewGuid(),
                section_name = "A",
                room_id = currentRoom.room_id,
                seat_per_row = 10,
                num_rows = 8,
                row_num_vip = 2,
                start_row_num_vip = 1,
                created_at = DateTime.Now,
                updated_at = DateTime.Now
            };

            roomSections.Add(defaultSection);
        }

        private (Color primary, Color secondary, Color shadow) GetSectionColors(int index)
        {
            var colorPalette = new[]
            {
                (Color.FromArgb(74, 144, 226), Color.FromArgb(52, 152, 219), Color.FromArgb(52, 152, 219)),
                (Color.FromArgb(155, 89, 182), Color.FromArgb(142, 68, 173), Color.FromArgb(155, 89, 182)),
                (Color.FromArgb(46, 204, 113), Color.FromArgb(39, 174, 96), Color.FromArgb(46, 204, 113)),
                (Color.FromArgb(230, 126, 34), Color.FromArgb(211, 84, 0), Color.FromArgb(230, 126, 34)),
                (Color.FromArgb(231, 76, 60), Color.FromArgb(192, 57, 43), Color.FromArgb(231, 76, 60)),
                (Color.FromArgb(26, 188, 156), Color.FromArgb(22, 160, 133), Color.FromArgb(26, 188, 156)),
                (Color.FromArgb(233, 30, 99), Color.FromArgb(194, 24, 91), Color.FromArgb(233, 30, 99)),
                (Color.FromArgb(103, 58, 183), Color.FromArgb(81, 45, 168), Color.FromArgb(103, 58, 183))
            };

            return colorPalette[index % colorPalette.Length];
        }

        private void UpdateRoomForm_Load(object sender, EventArgs e)
        {
            if (!this.TopLevel)
            {
                this.Dock = DockStyle.Fill;
                this.WindowState = FormWindowState.Normal;
            }

            LoadRoomData();

            this.BeginInvoke(new Action(() => {
                RefreshSectionPreview();
            }));
        }

        private void BtnAddSection_Click(object sender, EventArgs e)
        {
            char nextSectionName = (char)('A' + roomSections.Count);

            var newSection = new room_sections
            {
                section_id = Guid.NewGuid(),
                section_name = nextSectionName.ToString(),
                room_id = currentRoom.room_id,
                seat_per_row = 10,
                num_rows = 8,
                row_num_vip = 2,
                start_row_num_vip = 1,
                created_at = DateTime.Now,
                updated_at = DateTime.Now
            };

            roomSections.Add(newSection);
            RefreshSectionList();
            RefreshSectionPreview();
        }

        private void RefreshSectionList()
        {
            flowLayoutPanelSections.SuspendLayout();
            flowLayoutPanelSections.Controls.Clear();

            for (int i = 0; i < roomSections.Count; i++)
            {
                var section = roomSections[i];
                var sectionPanel = CreateSectionPanel(section, i);
                sectionPanel.Margin = new Padding(5, 5, 5, 10);
                sectionPanel.Tag = i;
                flowLayoutPanelSections.Controls.Add(sectionPanel);
            }

            flowLayoutPanelSections.ResumeLayout(true);
            flowLayoutPanelSections.PerformLayout();

            this.BeginInvoke(new Action(() => {
                flowLayoutPanelSections.Refresh();
            }));
        }

        private void RefreshSectionPreview()
        {
            panelPreview.Controls.Clear();

            int startX = 20;
            int currentX = startX;
            int sectionSpacing = 40;

            foreach (var section in roomSections)
            {
                var sectionPreview = CreateSectionPreview(section);
                sectionPreview.Location = new Point(currentX, 20);
                panelPreview.Controls.Add(sectionPreview);

                currentX += sectionPreview.Width + sectionSpacing;
            }

            panelPreview.AutoScroll = true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ForceCommitAllControlValues();

                this.Validate();

                UpdateSectionDataFromControls();

                if (cmbStatus.SelectedItem == null || cmbStatus.SelectedIndex < 0)
                {
                    cmbStatus.SelectedIndex = 0;
                }

                if (string.IsNullOrWhiteSpace(txtRoomName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên phòng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRoomName.Focus();
                    return;
                }

                if (roomService.IsRoomNameExists(txtRoomName.Text.Trim(), currentRoom.room_id))
                {
                    MessageBox.Show("Tên phòng đã tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRoomName.Focus();
                    return;
                }

                if (roomSections == null || roomSections.Count == 0)
                {
                    MessageBox.Show("Phòng phải có ít nhất một khu vực ghế!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (var section in roomSections)
                {
                    if (section.num_rows <= 0 || section.seat_per_row <= 0)
                    {
                        MessageBox.Show($"Khu vực {section.section_name} phải có ít nhất 1 hàng và 1 ghế mỗi hàng!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                int totalCapacity = roomSections.Sum(s => s.seat_per_row * s.num_rows);

                currentRoom.room_name = txtRoomName.Text.Trim();
                currentRoom.description = txtDescription.Text.Trim();
                currentRoom.capacity = totalCapacity;

                string selectedStatus = null;

                if (cmbStatus.SelectedItem != null)
                {
                    selectedStatus = cmbStatus.SelectedItem.ToString();
                }

                if (string.IsNullOrWhiteSpace(selectedStatus) && !string.IsNullOrWhiteSpace(cmbStatus.Text))
                {
                    selectedStatus = cmbStatus.Text.Trim();
                }

                if (string.IsNullOrWhiteSpace(selectedStatus) && cmbStatus.SelectedIndex >= 0 && cmbStatus.SelectedIndex < cmbStatus.Items.Count)
                {
                    selectedStatus = cmbStatus.Items[cmbStatus.SelectedIndex].ToString();
                }

                if (string.IsNullOrWhiteSpace(selectedStatus))
                {
                    selectedStatus = "Hoạt động";
                }

                currentRoom.status = selectedStatus;
                currentRoom.updated_at = DateTime.Now;

                if (roomService.UpdateRoomWithSections(currentRoom, roomSections))
                {
                    MessageBox.Show("Cập nhật phòng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    NavigateBackToRoomList();
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra khi cập nhật phòng!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật phòng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            NavigateBackToRoomList();
        }

        private void ForceCommitAllControlValues()
        {

            for (int i = 0; i < flowLayoutPanelSections.Controls.Count && i < roomSections.Count; i++)
            {
                var panel = flowLayoutPanelSections.Controls[i] as Guna.UI2.WinForms.Guna2Panel;
                if (panel != null)
                {
                    var section = roomSections[i];

                    var numericControls = new List<Guna.UI2.WinForms.Guna2NumericUpDown>();
                    FindNumericControls(panel, numericControls);

                    foreach (var numControl in numericControls)
                    {
                        numControl.Validate();
                        numControl.Update();

                        var currentValue = numControl.Value;
                        var controlTag = numControl.Tag?.ToString();

                        switch (controlTag)
                        {
                            case "seat_per_row":
                                section.seat_per_row = (int)currentValue;
                                break;
                            case "num_rows":
                                section.num_rows = (int)currentValue;
                                break;
                            case "row_num_vip":
                                section.row_num_vip = (int)currentValue;
                                break;
                            case "start_row_num_vip":
                                section.start_row_num_vip = (int)currentValue;
                                break;
                        }
                    }

                    section.updated_at = DateTime.Now;
                }
            }
        }

        private void FindNumericControls(Control parent, List<Guna.UI2.WinForms.Guna2NumericUpDown> numericControls)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Guna.UI2.WinForms.Guna2NumericUpDown numericControl)
                {
                    numericControls.Add(numericControl);
                }
                else if (control.HasChildren)
                {
                    FindNumericControls(control, numericControls);
                }
            }
        }

        private void UpdateSectionDataFromControls()
        {
            for (int i = 0; i < flowLayoutPanelSections.Controls.Count && i < roomSections.Count; i++)
            {
                var panel = flowLayoutPanelSections.Controls[i] as Guna.UI2.WinForms.Guna2Panel;
                if (panel != null)
                {
                    var section = roomSections[i];

                    foreach (Control childControl in panel.Controls)
                    {
                        if (childControl is Guna.UI2.WinForms.Guna2NumericUpDown numericControl)
                        {
                            numericControl.Validate();
                            numericControl.Update();
                        }
                    }

                    section.updated_at = DateTime.Now;
                }
            }
        }

        private void NavigateBackToRoomList()
        {
            if (!this.TopLevel)
            {
                Control currentControl = this;
                while (currentControl.Parent != null)
                {
                    currentControl = currentControl.Parent;
                    if (currentControl is MainForm mainForm)
                    {
                        var roomListForm = new RoomListForm(currentUser);
                        mainForm.OpenChildForm(roomListForm);
                        return;
                    }
                }
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private Guna.UI2.WinForms.Guna2Panel CreateSectionPanel(room_sections section, int index)
        {
            var panel = new Guna.UI2.WinForms.Guna2Panel();
            panel.Size = new Size(560, 190);
            panel.Margin = new Padding(5, 5, 5, 10);
            panel.BackColor = Color.White;
            panel.BorderRadius = 12;
            panel.BorderColor = Color.FromArgb(230, 230, 230);
            panel.BorderThickness = 1;
            panel.ShadowDecoration.Enabled = true;
            panel.ShadowDecoration.Color = Color.FromArgb(200, 200, 200);
            panel.ShadowDecoration.Depth = 8;
            panel.ShadowDecoration.BorderRadius = 12;

            var btnSectionHeader = new Guna.UI2.WinForms.Guna2GradientButton();
            btnSectionHeader.Text = $"🎭 KHU VỰC {section.section_name}";
            btnSectionHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSectionHeader.ForeColor = Color.White;
            btnSectionHeader.Size = new Size(530, 50);
            btnSectionHeader.Location = new Point(15, 10);
            btnSectionHeader.BorderRadius = 15;

            var colors = GetSectionColors(index);
            btnSectionHeader.FillColor = colors.primary;
            btnSectionHeader.FillColor2 = colors.secondary;
            btnSectionHeader.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            btnSectionHeader.ShadowDecoration.Enabled = true;
            btnSectionHeader.ShadowDecoration.Color = colors.shadow;
            btnSectionHeader.ShadowDecoration.Depth = 12;
            btnSectionHeader.ShadowDecoration.BorderRadius = 15;
            btnSectionHeader.HoverState.FillColor = colors.secondary;
            btnSectionHeader.HoverState.FillColor2 = colors.primary;

            var lblColumns = new Label();
            lblColumns.Text = "Số cột ghế:";
            lblColumns.Location = new Point(20, 75);
            lblColumns.Size = new Size(90, 25);
            lblColumns.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);
            lblColumns.ForeColor = Color.FromArgb(0, 255, 127);

            var numColumns = new Guna.UI2.WinForms.Guna2NumericUpDown();
            numColumns.Location = new Point(115, 73);
            numColumns.Size = new Size(100, 40);
            numColumns.Minimum = 1;
            numColumns.Maximum = 50;
            numColumns.Value = section.seat_per_row;
            numColumns.Font = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);
            numColumns.BorderRadius = 8;
            numColumns.FillColor = Color.Black;
            numColumns.ForeColor = Color.FromArgb(0, 255, 127);
            numColumns.BorderColor = Color.FromArgb(0, 255, 127);
            numColumns.FocusedState.BorderColor = Color.FromArgb(0, 255, 127);
            numColumns.UpDownButtonFillColor = Color.FromArgb(0, 255, 127);
            numColumns.UpDownButtonForeColor = Color.White;
            numColumns.Tag = "seat_per_row";
            numColumns.ValueChanged += (s, e) => {
                section.seat_per_row = (int)numColumns.Value;
                section.updated_at = DateTime.Now;
                RefreshSectionPreview();
            };

            var lblRows = new Label();
            lblRows.Text = "Số hàng ghế:";
            lblRows.Location = new Point(220, 75);
            lblRows.Size = new Size(100, 25);
            lblRows.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);
            lblRows.ForeColor = Color.FromArgb(0, 255, 127);

            var numRows = new Guna.UI2.WinForms.Guna2NumericUpDown();
            numRows.Location = new Point(325, 73);
            numRows.Size = new Size(100, 40);
            numRows.Minimum = 1;
            numRows.Maximum = 50;
            numRows.Value = section.num_rows;
            numRows.Font = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);
            numRows.BorderRadius = 8;
            numRows.FillColor = Color.Black;
            numRows.ForeColor = Color.FromArgb(0, 255, 127);
            numRows.BorderColor = Color.FromArgb(0, 255, 127);
            numRows.FocusedState.BorderColor = Color.FromArgb(0, 255, 127);
            numRows.UpDownButtonFillColor = Color.FromArgb(0, 255, 127);
            numRows.UpDownButtonForeColor = Color.White;
            numRows.Tag = "num_rows";
            numRows.ValueChanged += (s, e) => {
                section.num_rows = (int)numRows.Value;
                section.updated_at = DateTime.Now;
                RefreshSectionPreview();
            };

            var lblVipRows = new Label();
            lblVipRows.Text = "👑 Số hàng VIP:";
            lblVipRows.Location = new Point(20, 115);
            lblVipRows.Size = new Size(120, 25);
            lblVipRows.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVipRows.ForeColor = Color.FromArgb(255, 193, 7);

            var numVipRows = new Guna.UI2.WinForms.Guna2NumericUpDown();
            numVipRows.Location = new Point(145, 113);
            numVipRows.Size = new Size(90, 40);
            numVipRows.Minimum = 0;
            numVipRows.Maximum = 20;
            numVipRows.Value = section.row_num_vip ?? 0;
            numVipRows.Font = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);
            numVipRows.BorderRadius = 8;
            numVipRows.FillColor = Color.Black;
            numVipRows.ForeColor = Color.FromArgb(255, 215, 0);
            numVipRows.BorderColor = Color.FromArgb(255, 193, 7);
            numVipRows.FocusedState.BorderColor = Color.FromArgb(255, 215, 0);
            numVipRows.UpDownButtonFillColor = Color.FromArgb(255, 193, 7);
            numVipRows.UpDownButtonForeColor = Color.White;
            numVipRows.Tag = "row_num_vip";
            numVipRows.ValueChanged += (s, e) => {
                section.row_num_vip = (int)numVipRows.Value;
                section.updated_at = DateTime.Now;
                if ((section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) > section.num_rows)
                {
                    section.row_num_vip = Math.Max(0, section.num_rows - (section.start_row_num_vip ?? 1) + 1);
                    numVipRows.Value = section.row_num_vip ?? 0;
                }
                RefreshSectionPreview();
            };

            var lblVipStart = new Label();
            lblVipStart.Text = "🥇 Hàng VIP bắt đầu:";
            lblVipStart.Location = new Point(240, 115);
            lblVipStart.Size = new Size(150, 25);
            lblVipStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVipStart.ForeColor = Color.FromArgb(255, 193, 7);

            var numVipStart = new Guna.UI2.WinForms.Guna2NumericUpDown();
            numVipStart.Location = new Point(395, 113);
            numVipStart.Size = new Size(90, 40);
            numVipStart.Minimum = 1;
            numVipStart.Maximum = 50;
            numVipStart.Value = section.start_row_num_vip ?? 1;
            numVipStart.Font = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);
            numVipStart.BorderRadius = 8;
            numVipStart.FillColor = Color.Black;
            numVipStart.ForeColor = Color.FromArgb(255, 215, 0);
            numVipStart.BorderColor = Color.FromArgb(255, 193, 7);
            numVipStart.FocusedState.BorderColor = Color.FromArgb(255, 215, 0);
            numVipStart.UpDownButtonFillColor = Color.FromArgb(255, 193, 7);
            numVipStart.UpDownButtonForeColor = Color.White;
            numVipStart.ValueChanged += (s, e) => {
                section.start_row_num_vip = (int)numVipStart.Value;
                section.updated_at = DateTime.Now;
                if ((section.start_row_num_vip ?? 1) > section.num_rows)
                {
                    section.start_row_num_vip = section.num_rows;
                    numVipStart.Value = section.start_row_num_vip ?? 1;
                }
                if ((section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) > section.num_rows)
                {
                    section.row_num_vip = Math.Max(0, section.num_rows - (section.start_row_num_vip ?? 1) + 1);
                    numVipRows.Value = section.row_num_vip ?? 0;
                }
                RefreshSectionPreview();
            };

            var lblSummary = new Label();
            int totalSeats = section.seat_per_row * section.num_rows;
            int vipSeats = (section.row_num_vip ?? 0) * section.seat_per_row;
            lblSummary.Text = $"📊 Tổng cộng: {totalSeats} ghế (💺 Thường: {totalSeats - vipSeats} | 👑 VIP: {vipSeats})";
            lblSummary.Location = new Point(20, 155);
            lblSummary.Size = new Size(400, 25);
            lblSummary.Font = new Font("Be Vietnam Pro", 9.5F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(255, 105, 180);

            var btnRemove = new Guna.UI2.WinForms.Guna2GradientButton();
            btnRemove.Text = "🗑️ XÓA";
            btnRemove.Size = new Size(100, 35);
            btnRemove.Location = new Point(420, 160);
            btnRemove.FillColor = Color.FromArgb(220, 53, 69);
            btnRemove.FillColor2 = Color.FromArgb(176, 42, 55);
            btnRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.BorderRadius = 8;
            btnRemove.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            btnRemove.Visible = roomSections.Count > 1;
            btnRemove.Click += (s, e) => {
                roomSections.RemoveAt(index);
                RefreshSectionList();
                RefreshSectionPreview();
            };

            panel.Controls.Add(btnSectionHeader);
            panel.Controls.Add(lblColumns);
            panel.Controls.Add(numColumns);
            panel.Controls.Add(lblRows);
            panel.Controls.Add(numRows);
            panel.Controls.Add(lblVipRows);
            panel.Controls.Add(numVipRows);
            panel.Controls.Add(lblVipStart);
            panel.Controls.Add(numVipStart);
            panel.Controls.Add(lblSummary);
            panel.Controls.Add(btnRemove);

            return panel;
        }

        private Guna.UI2.WinForms.Guna2Panel CreateSectionPreview(room_sections section)
        {
            var panel = new Guna.UI2.WinForms.Guna2Panel();
            int buttonWidth = 55;
            int buttonHeight = 35;
            int buttonSpacingX = 60;
            int buttonSpacingY = 40;

            panel.Size = new Size(section.seat_per_row * buttonSpacingX + 80, section.num_rows * buttonSpacingY + 120);
            panel.BackColor = Color.White;
            panel.BorderRadius = 12;
            panel.BorderColor = Color.FromArgb(230, 230, 230);
            panel.BorderThickness = 1;
            panel.ShadowDecoration.Enabled = true;
            panel.ShadowDecoration.Color = Color.FromArgb(200, 200, 200);
            panel.ShadowDecoration.Depth = 6;
            panel.ShadowDecoration.BorderRadius = 12;

            var btnSectionTitle = new Guna.UI2.WinForms.Guna2GradientButton();
            btnSectionTitle.Text = $"🎭 KHU VỰC {section.section_name}";
            btnSectionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSectionTitle.ForeColor = Color.White;
            btnSectionTitle.Size = new Size(panel.Width - 20, 40);
            btnSectionTitle.Location = new Point(10, 8);
            btnSectionTitle.BorderRadius = 12;

            int sectionIndex = roomSections.FindIndex(s => s.section_name == section.section_name);
            var colors = GetSectionColors(sectionIndex);
            btnSectionTitle.FillColor = colors.primary;
            btnSectionTitle.FillColor2 = colors.secondary;
            btnSectionTitle.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            btnSectionTitle.ShadowDecoration.Enabled = true;
            btnSectionTitle.ShadowDecoration.Color = colors.shadow;
            btnSectionTitle.ShadowDecoration.Depth = 8;
            btnSectionTitle.ShadowDecoration.BorderRadius = 12;
            panel.Controls.Add(btnSectionTitle);

            int seatNumber = 1;
            for (int row = 1; row <= section.num_rows; row++)
            {
                for (int col = 1; col <= section.seat_per_row; col++)
                {
                    var btnSeat = new Guna.UI2.WinForms.Guna2GradientButton();
                    btnSeat.Size = new Size(buttonWidth, buttonHeight);
                    btnSeat.Location = new Point(20 + (col - 1) * buttonSpacingX, 55 + (row - 1) * buttonSpacingY);

                    btnSeat.Text = seatNumber.ToString();
                    btnSeat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    btnSeat.BorderRadius = 8;

                    bool isVip = (section.row_num_vip ?? 0) > 0 &&
                                row >= (section.start_row_num_vip ?? 1) &&
                                row < (section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) &&
                                (section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) <= section.num_rows;

                    if (isVip)
                    {
                        btnSeat.FillColor = Color.FromArgb(255, 215, 0);
                        btnSeat.FillColor2 = Color.FromArgb(255, 193, 7);
                        btnSeat.ForeColor = Color.FromArgb(139, 69, 19);
                        btnSeat.BorderColor = Color.FromArgb(184, 134, 11);
                        btnSeat.BorderThickness = 2;
                        btnSeat.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;

                        btnSeat.ShadowDecoration.Enabled = true;
                        btnSeat.ShadowDecoration.Color = Color.FromArgb(255, 193, 7);
                        btnSeat.ShadowDecoration.Depth = 8;
                        btnSeat.ShadowDecoration.BorderRadius = 8;

                        btnSeat.HoverState.FillColor = Color.FromArgb(255, 235, 59);
                        btnSeat.HoverState.FillColor2 = Color.FromArgb(255, 215, 0);
                    }
                    else
                    {
                        btnSeat.FillColor = Color.FromArgb(52, 152, 219);
                        btnSeat.FillColor2 = Color.FromArgb(74, 144, 226);
                        btnSeat.ForeColor = Color.White;
                        btnSeat.BorderColor = Color.FromArgb(45, 85, 180);
                        btnSeat.BorderThickness = 1;
                        btnSeat.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;

                        btnSeat.ShadowDecoration.Enabled = true;
                        btnSeat.ShadowDecoration.Color = Color.FromArgb(100, 52, 152, 219);
                        btnSeat.ShadowDecoration.Depth = 6;
                        btnSeat.ShadowDecoration.BorderRadius = 8;

                        btnSeat.HoverState.FillColor = Color.FromArgb(74, 144, 226);
                        btnSeat.HoverState.FillColor2 = Color.FromArgb(94, 164, 246);
                    }

                    panel.Controls.Add(btnSeat);
                    seatNumber++;
                }
            }

            int totalSeats = section.seat_per_row * section.num_rows;
            int vipSeats = (section.row_num_vip ?? 0) > 0 &&
                          (section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) <= section.num_rows ?
                          section.seat_per_row * (section.row_num_vip ?? 0) : 0;
            int regularSeats = totalSeats - vipSeats;

            var lblLegend = new Label();
            lblLegend.Text = $"💺 Regular: {regularSeats} | 👑 VIP: {vipSeats} | 📊 Total: {totalSeats}";
            lblLegend.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);
            lblLegend.ForeColor = Color.FromArgb(255, 105, 180);
            lblLegend.Location = new Point(10, panel.Height - 30);
            lblLegend.AutoSize = true;
            panel.Controls.Add(lblLegend);

            return panel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            roomService?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
