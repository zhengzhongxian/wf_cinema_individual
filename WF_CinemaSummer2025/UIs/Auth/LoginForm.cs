﻿using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Auth
{
    public partial class LoginForm : Form
    {
        private UserService userService;
        public user LoggedInUser { get; private set; }

        // Event được trigger khi login thành công
        public event EventHandler<user> LoginSuccessful;

        public LoginForm()
        {
            InitializeComponent();
            userService = new UserService();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorMessageForm.Show("Vui lòng nhập đầy đủ thông tin!", false);
                return;
            }

            // Show progress bar
            ShowProgressBar(true);
            btnLogin.Enabled = false;
            btnExit.Enabled = false;

            try
            {
                // Simulate loading time for better UX
                await Task.Delay(1000);

                LoggedInUser = userService.Login(username, password);

                if (LoggedInUser != null)
                {
                    // Success - show progress complete
                    progressBar.Value = 100;
                    await Task.Delay(500);

                    ErrorMessageForm.Show($"Đăng nhập thành công! Chào mừng {userService.GetUserRole(LoggedInUser)}", true);

                    // Debug: Check user info
                    System.Diagnostics.Debug.WriteLine($"LoggedInUser: {LoggedInUser.user_name}, ID: {LoggedInUser.user_id}");

                    // Trigger event cho MainForm
                    LoginSuccessful?.Invoke(this, LoggedInUser);

                    // Close form after success message
                    await Task.Delay(1000);
                    System.Diagnostics.Debug.WriteLine("Setting DialogResult to OK and closing LoginForm");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    ShowProgressBar(false);
                    ErrorMessageForm.Show("Tên đăng nhập hoặc mật khẩu không đúng!", false);
                    ResetLoginButton();
                }
            }
            catch (Exception ex)
            {
                ShowProgressBar(false);
                ErrorMessageForm.Show($"Lỗi đăng nhập: {ex.Message}", false);
                ResetLoginButton();
            }
        }

        private void ResetLoginButton()
        {
            btnLogin.Text = "🔑 ĐĂNG NHẬP";
            btnLogin.Enabled = true;
            btnExit.Enabled = true;
        }

        private void ShowProgressBar(bool show)
        {
            if (show)
            {
                progressBar.Visible = true;
                progressBar.Value = 0;

                // Animate progress bar
                Timer progressTimer = new Timer();
                progressTimer.Interval = 50;
                progressTimer.Tick += (s, e) =>
                {
                    if (progressBar.Value < 90)
                    {
                        progressBar.Value += 5;
                    }
                    else
                    {
                        progressTimer.Stop();
                        progressTimer.Dispose();
                    }
                };
                progressTimer.Start();
            }
            else
            {
                progressBar.Visible = false;
                progressBar.Value = 0;
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {

            // Ẩn message sau 3 giây
            Timer timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
            };
            timer.Start();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Seed data khi form load
            try
            {
                var seeder = new DatabaseSeeder();
                seeder.SeedAll();
                seeder.Dispose();
            }
            catch (Exception ex)
            {
                // Nếu có lỗi database, hiển thị thông báo nhưng vẫn cho phép thử đăng nhập
                ShowMessage("Không thể kết nối database. Vui lòng kiểm tra cấu hình!", false);
            }

            txtUsername.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            userService?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
