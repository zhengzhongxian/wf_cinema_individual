using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BCrypt.Net;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Helpers.Extensions;

namespace WF_CinemaSummer2025.Services
{
    public class UserManagementService
    {
        private readonly demo_wfsummerEntities context;

        public UserManagementService()
        {
            context = new demo_wfsummerEntities();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            try
            {
                var adminExists = context.users.Any(u => u.roleid == 0 && (u.isdeleted == false || u.isdeleted == null));
                
                if (!adminExists)
                {
                    // Tạo admin mặc định
                    var admin = new user
                    {
                        user_id = "ADMIN001",
                        user_name = "admin",
                        password = HashPassword("admin123"),
                        cccd = "000000000000",
                        roleid = 0, // Admin
                        isdeleted = false,
                        created_at = DateTime.Now
                    };

                    context.users.Add(admin);

                    // Tạo manager mẫu
                    var manager = new user
                    {
                        user_id = "MNGR0001", // ID 8 ký tự
                        user_name = "manager",
                        password = HashPassword("manager123"),
                        cccd = "111111111111",
                        roleid = 2, // Manager
                        isdeleted = false,
                        created_at = DateTime.Now
                    };

                    context.users.Add(manager);

                    // Tạo staff mẫu
                    var staff = new user
                    {
                        user_id = "STAFF001", // ID 8 ký tự
                        user_name = "staff",
                        password = HashPassword("staff123"),
                        cccd = "222222222222",
                        roleid = 1, // Staff
                        isdeleted = false,
                        created_at = DateTime.Now
                    };

                    context.users.Add(staff);

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo dữ liệu mẫu: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<user> GetAllUsers()
        {
            if (!AuthorizationManager.CheckAccess(UserRole.Admin, "quản lý người dùng"))
                return new List<user>();

            try
            {
                return context.users
                    .Where(u => u.isdeleted == false || u.isdeleted == null)
                    .OrderBy(u => u.roleid)
                    .ThenBy(u => u.user_name)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy danh sách người dùng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<user>();
            }
        }


        public bool AddUser(string username, string password, string cccd, int roleId)
        {
            if (!AuthorizationManager.CheckAccess(UserRole.Admin, "thêm người dùng"))
                return false;

            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || 
                    string.IsNullOrWhiteSpace(cccd))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (context.users.Any(u => u.user_name.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                    (u.isdeleted == false || u.isdeleted == null)))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (context.users.Any(u => u.cccd == cccd && (u.isdeleted == false || u.isdeleted == null)))
                {
                    MessageBox.Show("CCCD đã tồn tại!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var newUser = new user
                {
                    user_id = GenerateUserId(), 
                    user_name = username,
                    password = HashPassword(password),
                    cccd = cccd,
                    roleid = roleId,
                    isdeleted = false,
                    created_at = DateTime.Now
                };

                context.users.Add(newUser);
                context.SaveChanges();

                MessageBox.Show("Thêm người dùng thành công!", "Thành công", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm người dùng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateUser(string userId, string username, string password, string cccd, int roleId)
        {
            if (!AuthorizationManager.CheckAccess(UserRole.Admin, "cập nhật người dùng"))
                return false;

            try
            {
                var existingUser = context.users.FirstOrDefault(u => u.user_id == userId);
                if (existingUser == null)
                {
                    MessageBox.Show("Không tìm thấy người dùng!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Kiểm tra username trùng (trừ chính user đó)
                if (context.users.Any(u => u.user_id != userId && 
                    u.user_name.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                    (u.isdeleted == false || u.isdeleted == null)))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (context.users.Any(u => u.user_id != userId && u.cccd == cccd && 
                    (u.isdeleted == false || u.isdeleted == null)))
                {
                    MessageBox.Show("CCCD đã tồn tại!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Cập nhật thông tin
                existingUser.user_name = username;
                existingUser.cccd = cccd;
                existingUser.roleid = roleId;

                if (!string.IsNullOrWhiteSpace(password))
                {
                    existingUser.password = HashPassword(password);
                }

                context.SaveChanges();

                MessageBox.Show("Cập nhật người dùng thành công!", "Thành công", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật người dùng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteUser(string userId)
        {
            if (!AuthorizationManager.CheckAccess(UserRole.Admin, "xóa người dùng"))
                return false;

            try
            {
                var user = context.users.FirstOrDefault(u => u.user_id == userId);
                if (user == null)
                {
                    MessageBox.Show("Không tìm thấy người dùng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (AuthorizationManager.CurrentUser?.user_id == userId)
                {
                    MessageBox.Show("Không thể xóa tài khoản của chính mình!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (user.roleid == 0)
                {
                    var adminCount = context.users.Count(u => u.roleid == 0 &&
                        (u.isdeleted == false || u.isdeleted == null));
                    if (adminCount <= 1)
                    {
                        MessageBox.Show("Không thể xóa Admin cuối cùng trong hệ thống!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                user.isdeleted = true;
                context.SaveChanges();

                MessageBox.Show("Xóa người dùng thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa người dùng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string GenerateUserId()
        {
            string userId;
            do
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd");
                var random = new Random().Next(10, 99);
                userId = $"U{timestamp.Substring(2)}{random}";
                if (userId.Length > 8)
                    userId = userId.Substring(0, 8);

            } while (context.users.Any(u => u.user_id == userId));

            return userId;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public void Dispose()
        {
            context?.Dispose();
        }
    }
}