using System;

namespace WF_CinemaSummer2025.Helpers.Extensions
{
    public enum UserRole
    {
        Admin = 0,
        Staff = 1,
        Manager = 2,
        Customer = 3
    }

    public static class UserRoleExtensions
    {
        public static string GetDisplayName(this UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Quản trị viên";
                case UserRole.Manager:
                    return "Quản lý";
                case UserRole.Staff:
                    return "Nhân viên";
                case UserRole.Customer:
                    return "Khách hàng";
                default:
                    return "Không xác định";
            }
        }

        //này ko cần thiết t cmt nhé
        //public static string GetDescription(this UserRole role)
        //{
        //    switch (role)
        //    {
        //        case UserRole.Admin:
        //            return "Có toàn quyền truy cập và quản lý hệ thống";
        //        case UserRole.Manager:
        //            return "Quản lý phim, lịch chiếu, phòng chiếu và báo cáo";
        //        case UserRole.Staff:
        //            return "Bán vé, quản lý đồ ăn và hỗ trợ khách hàng";
        //        case UserRole.Customer:
        //            return "Xem phim, mua vé và đồ ăn";
        //        default:
        //            return "Vai trò không xác định";
        //    }
        //}
    }
}
