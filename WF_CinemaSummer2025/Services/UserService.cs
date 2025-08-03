﻿using System;
using System.Linq;
using WF_CinemaSummer2025.Repositories;
using BCrypt.Net;

namespace WF_CinemaSummer2025.Services
{
    public class UserService
    {
        private demo_wfsummerEntities db;

        public UserService()
        {
            db = new demo_wfsummerEntities();
        }

        public user Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    return null;

                var user = db.users.FirstOrDefault(u => u.user_name == username && u.isdeleted != true);
                
                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.password))
                {
                    return user;
                }

                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetUserRole(user user)
        {
            if (user == null) return "Unknown";
            
            switch (user.roleid)
            {
                case 0:
                    return "Admin";
                case 1:
                    return "Staff";
                default:
                    return "Unknown";
            }
        }

        public bool IsAdmin(user user)
        {
            return user != null && user.roleid == 0;
        }

        public bool IsStaff(user user)
        {
            return user != null && user.roleid == 1;
        }

        public void Dispose()
        {
            db?.Dispose();
        }
    }
}
