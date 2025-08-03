using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Helpers.Extensions;

namespace WF_CinemaSummer2025.UIs.Admin
{
    /// <summary>
    /// Form quản lý người dùng - Chỉ dành cho Admin
    /// </summary>
    public partial class UserManagementForm : Form
    {
        private UserManagementService userService;
        private List<user> currentUsers;

        public UserManagementForm()
        {
            InitializeComponent();
            InitializeServices();
            InitializeUI();
            LoadUsers();
        }

        private void InitializeServices()
        {
            userService = new UserManagementService();
        }

        private void InitializeUI()
        {
            // Kiểm tra quyền truy cập
            if (!AuthorizationManager.CheckAccess(UserRole.Admin, "quản lý người dùng"))
            {
                Close();
                return;
            }

            SetupDataGridView();
            SetupEventHandlers();
        }

        private void SetupDataGridView()
        {
            // Setup columns for DataGridView with beautiful styling
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            // ID Column (hidden)
            var idColumn = new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID",
                DataPropertyName = "user_id",
                Visible = false
            };
            dgvUsers.Columns.Add(idColumn);

            // Username Column with icon
            var usernameColumn = new DataGridViewTextBoxColumn
            {
                Name = "Username",
                HeaderText = "👤 TÊN ĐĂNG NHẬP",
                DataPropertyName = "user_name",
                Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 152, 219),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvUsers.Columns.Add(usernameColumn);

            // CCCD Column with icon
            var cccdColumn = new DataGridViewTextBoxColumn
            {
                Name = "CCCD",
                HeaderText = "🆔 CCCD",
                DataPropertyName = "cccd",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvUsers.Columns.Add(cccdColumn);

            // Role Column with icon
            var roleColumn = new DataGridViewTextBoxColumn
            {
                Name = "Role",
                HeaderText = "🎭 VAI TRÒ",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvUsers.Columns.Add(roleColumn);

            // Created Date Column with icon
            var createdDateColumn = new DataGridViewTextBoxColumn
            {
                Name = "CreatedDate",
                HeaderText = "📅 NGÀY TẠO",
                DataPropertyName = "created_at",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm",
                    Font = new Font("Be Vietnam Pro", 9F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvUsers.Columns.Add(createdDateColumn);

            // Actions Column with icon
            var actionsColumn = new DataGridViewTextBoxColumn
            {
                Name = "Actions",
                HeaderText = "⚙️ THAO TÁC",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(230, 126, 34),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvUsers.Columns.Add(actionsColumn);

            // Add cell formatting and hover events
            dgvUsers.CellFormatting += DgvUsers_CellFormatting;
            dgvUsers.CellMouseEnter += DgvUsers_CellMouseEnter;
            dgvUsers.CellMouseLeave += DgvUsers_CellMouseLeave;
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "Role" && e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                var user = currentUsers?.ElementAtOrDefault(e.RowIndex);

                if (user != null)
                {
                    var cellStyle = new DataGridViewCellStyle();
                    cellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cellStyle.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);

                    switch (user.roleid)
                    {
                        case 0: // Admin
                            cellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                            cellStyle.BackColor = Color.FromArgb(33, 42, 57);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
                            e.Value = "👑 ADMIN";
                            break;
                        case 1: // Staff
                            cellStyle.ForeColor = Color.FromArgb(46, 204, 113);
                            cellStyle.BackColor = Color.FromArgb(33, 42, 57);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
                            e.Value = "👨‍💼 STAFF";
                            break;
                        case 2: // Manager
                            cellStyle.ForeColor = Color.FromArgb(241, 196, 15);
                            cellStyle.BackColor = Color.FromArgb(33, 42, 57);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
                            e.Value = "👔 MANAGER";
                            break;
                        default:
                            cellStyle.ForeColor = Color.FromArgb(149, 165, 166);
                            cellStyle.BackColor = Color.FromArgb(33, 42, 57);
                            cellStyle.SelectionForeColor = Color.White;
                            cellStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
                            e.Value = "❓ UNKNOWN";
                            break;
                    }

                    e.CellStyle = cellStyle;
                    e.FormattingApplied = true;
                }
            }
            else if (dgvUsers.Columns[e.ColumnIndex].Name == "Actions" && e.RowIndex >= 0)
            {
                e.Value = "✏️ Chỉnh sửa";
                e.FormattingApplied = true;
            }
        }

        private void DgvUsers_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Columns[e.ColumnIndex].Name == "Actions")
            {
                dgvUsers.Cursor = Cursors.Hand;
            }
        }

        private void DgvUsers_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dgvUsers.Cursor = Cursors.Default;
        }

        private void SetupEventHandlers()
        {
            btnAddUser.Click += BtnAddUser_Click;
            btnRefresh.Click += BtnRefresh_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cmbRoleFilter.SelectedIndexChanged += CmbRoleFilter_SelectedIndexChanged;
            dgvUsers.CellDoubleClick += DgvUsers_CellDoubleClick;
            dgvUsers.CellMouseClick += DgvUsers_CellMouseClick;
        }

        private void LoadUsers()
        {
            try
            {
                currentUsers = userService.GetAllUsers();
                DisplayUsers(currentUsers);
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayUsers(List<user> users)
        {
            try
            {
                // Store current users for cell formatting
                currentUsers = users;

                // Use DataBinding for better performance and automatic formatting
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;

                // Refresh the display to trigger cell formatting
                dgvUsers.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị danh sách người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void UpdateStatistics()
        {
            try
            {
                var totalUsers = currentUsers.Count;
                var adminCount = currentUsers.Count(u => u.roleid == 0);
                var staffCount = currentUsers.Count(u => u.roleid == 1);
                var managerCount = currentUsers.Count(u => u.roleid == 2);

                // Tạo text với HTML-like formatting (sẽ được render bằng RichTextBox hoặc custom drawing)
                CreateColoredStatisticsText(totalUsers, adminCount, staffCount, managerCount);
            }
            catch (Exception)
            {
                rtbStats.Text = "Lỗi khi tải thống kê";
                rtbStats.ForeColor = Color.FromArgb(231, 76, 60); // Red for error
            }
        }

        private void CreateColoredStatisticsText(int total, int admin, int staff, int manager)
        {
            // Sử dụng RichTextBox để tạo text với màu sắc
            SetupColoredStatistics(total, admin, staff, manager);
        }

        private void SetupColoredStatistics(int total, int admin, int staff, int manager)
        {
            // Clear existing text
            rtbStats.Clear();

            // Tổng - màu hồng đậm (cùng màu cho text và số)
            rtbStats.SelectionColor = Color.FromArgb(255, 105, 180); // Hot Pink đậm
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("Tổng: ");
            rtbStats.SelectionColor = Color.FromArgb(255, 105, 180); // Hot Pink đậm (cùng màu)
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText($"{total}");

            rtbStats.SelectionColor = Color.White;
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("   ");

            // Admin - màu đỏ
            rtbStats.SelectionColor = Color.FromArgb(231, 76, 60); // Red
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("Admin: ");
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText($"{admin}");

            rtbStats.SelectionColor = Color.White;
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("   ");

            // Staff - màu xanh lá
            rtbStats.SelectionColor = Color.FromArgb(46, 204, 113); // Green
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("Staff: ");
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText($"{staff}");

            rtbStats.SelectionColor = Color.White;
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("   ");

            // Manager - màu xanh dương
            rtbStats.SelectionColor = Color.FromArgb(52, 152, 219); // Blue
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText("Manager: ");
            rtbStats.SelectionFont = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            rtbStats.AppendText($"{manager}");

            // Reset selection
            rtbStats.SelectionStart = 0;
            rtbStats.SelectionLength = 0;
        }

        private void FilterUsers()
        {
            try
            {
                var filteredUsers = currentUsers.AsEnumerable();

                // Filter by search text
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    var searchText = txtSearch.Text.ToLower();
                    filteredUsers = filteredUsers.Where(u =>
                        u.user_name.ToLower().Contains(searchText) ||
                        (u.cccd != null && u.cccd.ToLower().Contains(searchText)));
                }

                // Filter by role
                if (cmbRoleFilter.SelectedIndex > 0)
                {
                    var selectedRole = cmbRoleFilter.SelectedItem.ToString();
                    int roleId = GetRoleId(selectedRole);
                    filteredUsers = filteredUsers.Where(u => u.roleid == roleId);
                }

                DisplayUsers(filteredUsers.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc danh sách người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetRoleId(string roleName)
        {
            switch (roleName)
            {
                case "Admin": return 0;
                case "Staff": return 1;
                case "Manager": return 2;
                default: return -1;
            }
        }

        #region Event Handlers

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                var addUserForm = new AddUserForm();
                if (addUserForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the user list after adding
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void CmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void DgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedUser();
            }
        }

        private void DgvUsers_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                ShowContextMenu(e.RowIndex);
            }
        }

        #endregion

        #region Helper Methods

        private void EditSelectedUser()
        {
            try
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    var selectedRow = dgvUsers.SelectedRows[0];
                    var userId = selectedRow.Cells["ID"].Value.ToString();
                    var user = currentUsers.FirstOrDefault(u => u.user_id == userId);

                    if (user != null)
                    {
                        MessageBox.Show($"Chỉnh sửa người dùng: {user.user_name}\nChức năng sẽ được triển khai sau.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chỉnh sửa người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowContextMenu(int rowIndex)
        {
            try
            {
                var contextMenu = new ContextMenuStrip();
                contextMenu.Items.Add("Chỉnh sửa", null, (s, e) => EditSelectedUser());
                contextMenu.Items.Add("Xóa", null, (s, e) => DeleteSelectedUser());
                contextMenu.Items.Add("Đặt lại mật khẩu", null, (s, e) => ResetUserPassword());

                var cellRect = dgvUsers.GetCellDisplayRectangle(0, rowIndex, false);
                contextMenu.Show(dgvUsers, cellRect.Location);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị menu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelectedUser()
        {
            try
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    var selectedRow = dgvUsers.SelectedRows[0];
                    var userId = selectedRow.Cells["ID"].Value.ToString();
                    var username = selectedRow.Cells["Username"].Value.ToString();

                    var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa người dùng '{username}'?",
                        "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        userService.DeleteUser(userId);
                        LoadUsers(); // Refresh the list
                        MessageBox.Show("Xóa người dùng thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetUserPassword()
        {
            try
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    var selectedRow = dgvUsers.SelectedRows[0];
                    var userId = selectedRow.Cells["ID"].Value.ToString();
                    var username = selectedRow.Cells["Username"].Value.ToString();

                    var result = MessageBox.Show($"Bạn có chắc chắn muốn đặt lại mật khẩu cho người dùng '{username}'?",
                        "Xác nhận đặt lại mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show($"Chức năng đặt lại mật khẩu cho '{username}' sẽ được triển khai sau.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lại mật khẩu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}