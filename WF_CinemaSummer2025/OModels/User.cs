using System;
using WF_CinemaSummer2025.Helpers.Extensions;

namespace WF_CinemaSummer2025.OModels
{
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }


        public string Email { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }


        public UserRole Role { get; set; }


        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }


        public DateTime LastUpdated { get; set; }


        public DateTime? LastLogin { get; set; }

        public User()
        {
            CreatedDate = DateTime.Now;
            LastUpdated = DateTime.Now;
            IsActive = true;
            Role = UserRole.Customer;
        }

        public User(string username, string password, string email, string fullName, UserRole role = UserRole.Customer)
        {
            Username = username;
            Password = password;
            Email = email;
            FullName = fullName;
            Role = role;
            IsActive = true;
            CreatedDate = DateTime.Now;
            LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Lấy tên hiển thị của vai trò
        /// </summary>
        public string RoleDisplayName => Role.GetDisplayName();

        /// <summary>
        /// Kiểm tra xem người dùng có vai trò cụ thể không
        /// </summary>
        public bool HasRole(UserRole role) => Role == role;

        /// <summary>
        /// Kiểm tra xem người dùng có quyền cao hơn hoặc bằng vai trò yêu cầu không
        /// </summary>
        public bool HasMinimumRole(UserRole minimumRole) => (int)Role <= (int)minimumRole;

        /// <summary>
        /// Cập nhật thời gian đăng nhập cuối
        /// </summary>
        public void UpdateLastLogin()
        {
            LastLogin = DateTime.Now;
            LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Override ToString để hiển thị thông tin người dùng
        /// </summary>
        public override string ToString()
        {
            return $"{FullName} ({Username}) - {RoleDisplayName}";
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của thông tin người dùng
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(FullName);
        }
    }
}
