﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.UIs.Auth;
using WF_CinemaSummer2025.UIs;

namespace WF_CinemaSummer2025
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var loginForm = new LoginForm())
                {
                    var loginResult = loginForm.ShowDialog();
                    System.Diagnostics.Debug.WriteLine($"Login result: {loginResult}");

                    if (loginResult == DialogResult.OK)
                    {

                        if (loginForm.LoggedInUser != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Creating MainForm for user: {loginForm.LoggedInUser.user_name}");
                            var mainForm = new MainForm(loginForm.LoggedInUser);
                            System.Diagnostics.Debug.WriteLine("MainForm created, starting Application.Run");
                            Application.Run(mainForm);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi: Thông tin người dùng không hợp lệ!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Login was cancelled or failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi động ứng dụng: {ex.Message}\n\nStack trace: {ex.StackTrace}",
                    "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
