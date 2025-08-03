using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.Helpers.Extensions
{
    /// <summary>
    /// quản lý phân quyền và kiểm soát truy cập trong hệ thống (này là extension hỗ trợ nhé)
    /// làm tạm phân quyền bằng giao diện thôi
    /// </summary>
    public static class AuthorizationManager
    {
        public static user CurrentUser { get; private set; }

        public static UserRole CurrentUserRole
        {
            get
            {
                if (CurrentUser == null) return UserRole.Customer;
                return GetUserRole(CurrentUser.roleid);
            }
        }


        private static UserRole GetUserRole(int roleId) //đây là các role nhé ae
        {
            switch (roleId)
            {
                case 0:
                    return UserRole.Admin;
                case 1:
                    return UserRole.Staff;
                case 2:
                    return UserRole.Manager;
                case 3:
                    return UserRole.Customer;
                default:
                    return UserRole.Customer;
            }
        }

        public static void Login(user user)
        {
            CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsAuthenticated => CurrentUser != null;

        public static bool HasMinimumRole(UserRole minimumRole)
        {
            if (!IsAuthenticated) return false;

            if (CurrentUserRole == UserRole.Admin) return true;

            switch (minimumRole)
            {
                case UserRole.Admin:
                    return CurrentUserRole == UserRole.Admin;

                case UserRole.Manager:
                    return CurrentUserRole == UserRole.Admin || CurrentUserRole == UserRole.Manager;

                case UserRole.Staff:
                    return CurrentUserRole == UserRole.Admin || CurrentUserRole == UserRole.Manager || CurrentUserRole == UserRole.Staff;

                case UserRole.Customer:
                    return true; //tất cả user đã đăng nhập đều có quyền Customer

                default:
                    return false;
            }
        }

        public static bool CheckAccess(UserRole requiredRole, string feature = "chức năng này")
        {

            if (!IsAuthenticated)
            {
                MessageBox.Show("Bạn cần đăng nhập để sử dụng chức năng này!",
                    "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!HasMinimumRole(requiredRole))
            {
                MessageBox.Show($"Bạn không có quyền truy cập {feature}!\n" +
                    $"Yêu cầu: {requiredRole.GetDisplayName()}\n" +
                    $"Vai trò hiện tại: {CurrentUserRole.GetDisplayName()}",
                    "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public static void SetControlVisibility(Control control, UserRole requiredRole)
        {
            if (control != null)
            {
                control.Visible = HasMinimumRole(requiredRole);
            }
        }

        ///// <summary>
        ///// Lấy danh sách các chức năng mà người dùng hiện tại có quyền truy cập
        ///// </summary>
        //public static List<string> GetAvailableFeatures()
        //{
        //    var features = new List<string>();

        //    if (!IsAuthenticated) return features;

        //    // Chức năng cơ bản cho tất cả người dùng đã đăng nhập
        //    features.Add("Xem thông tin cá nhân");
        //    features.Add("Đổi mật khẩu");

        //    // Chức năng cho Staff trở lên
        //    if (HasMinimumRole(UserRole.Staff))
        //    {
        //        features.Add("Bán vé");
        //        features.Add("Quản lý đồ ăn & thức uống");
        //        features.Add("Xem danh sách khách hàng");
        //    }

        //    // Chức năng cho Manager trở lên
        //    if (HasMinimumRole(UserRole.Manager))
        //    {
        //        features.Add("Quản lý phim");
        //        features.Add("Quản lý lịch chiếu");
        //        features.Add("Quản lý phòng chiếu");
        //        features.Add("Xem báo cáo");
        //        features.Add("Quản lý nhân viên");
        //    }

        //    // Chức năng chỉ dành cho Admin
        //    if (HasRole(UserRole.Admin))
        //    {
        //        features.Add("Quản lý người dùng");
        //        features.Add("Phân quyền hệ thống");
        //        features.Add("Cấu hình hệ thống");
        //        features.Add("Backup & Restore");
        //        features.Add("Xem log hệ thống");
        //    }

        //    return features;
        //}
    }
}
