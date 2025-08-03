﻿using System;
using System.Drawing;
using System.Windows.Forms;

namespace WF_CinemaSummer2025.UIs.Form_Helper
{
    public partial class ErrorMessageForm : Form
    {
        private Timer fadeInTimer;
        private Timer autoCloseTimer;
        private int fadeStep = 0;
        private Guna.UI2.WinForms.Guna2Elipse formElipse;

        public ErrorMessageForm(string message, bool isSuccess = false)
        {
            InitializeComponent();
            SetupProfessionalForm(message, isSuccess);
            SetupAnimations();
        }

        private void SetupProfessionalForm(string message, bool isSuccess)
        {
            // Form properties - smaller size for notifications
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(420, 180);
            this.BackColor = Color.White;
            this.TopMost = true;
            this.Opacity = 0; // Start invisible for fade-in effect

            // Add rounded corners to the form itself to match header
            formElipse = new Guna.UI2.WinForms.Guna2Elipse();
            formElipse.BorderRadius = 12;
            formElipse.TargetControl = this;

            // Main container panel with CinePlex styling
            var mainPanel = new Guna.UI2.WinForms.Guna2Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.White;
            mainPanel.BorderRadius = 12;
            mainPanel.ShadowDecoration.Enabled = true;
            mainPanel.ShadowDecoration.Color = isSuccess ?
                Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
            mainPanel.ShadowDecoration.Depth = 15;
            this.Controls.Add(mainPanel);

            // Header panel with gradient background
            var headerPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
            headerPanel.FillColor = isSuccess ?
                Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
            headerPanel.FillColor2 = isSuccess ?
                Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
            headerPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Size = new Size(420, 50);
            // Only round the top corners to match form's top corners
            headerPanel.CustomizableEdges.TopLeft = true;
            headerPanel.CustomizableEdges.TopRight = true;
            headerPanel.CustomizableEdges.BottomLeft = false;
            headerPanel.CustomizableEdges.BottomRight = false;
            headerPanel.BorderRadius = 10;
            mainPanel.Controls.Add(headerPanel);

            // Icon with better styling
            var iconPanel = new Guna.UI2.WinForms.Guna2CircleButton();
            iconPanel.FillColor = Color.White;
            iconPanel.Size = new Size(35, 35);
            iconPanel.Location = new Point(15, 8);
            iconPanel.Text = isSuccess ? "✓" : "✕";
            iconPanel.Font = new Font("Be Vietnam Pro", 14F, FontStyle.Bold);
            iconPanel.ForeColor = isSuccess ?
                Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
            iconPanel.ShadowDecoration.Enabled = true;
            iconPanel.Enabled = false; // Make it non-clickable
            headerPanel.Controls.Add(iconPanel);

            // Title label
            var titleLabel = new Label();
            titleLabel.Text = isSuccess ? "THÀNH CÔNG" : "THÔNG BÁO";
            titleLabel.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(60, 15);
            titleLabel.Size = new Size(340, 25);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            headerPanel.Controls.Add(titleLabel);

            // Message area with better typography
            var messageLabel = new Label();
            messageLabel.Text = message;
            messageLabel.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Regular);
            messageLabel.ForeColor = Color.FromArgb(64, 64, 64);
            messageLabel.Location = new Point(20, 65);
            messageLabel.Size = new Size(380, 50);
            messageLabel.TextAlign = ContentAlignment.MiddleCenter;
            messageLabel.AutoSize = false;
            // Enable text wrapping for longer messages
            messageLabel.MaximumSize = new Size(380, 0);
            messageLabel.AutoSize = true;
            mainPanel.Controls.Add(messageLabel);

            // Professional gradient button
            var btnOK = new Guna.UI2.WinForms.Guna2GradientButton();
            btnOK.Text = "ĐỒNG Ý";
            btnOK.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);
            btnOK.ForeColor = Color.White;

            if (isSuccess)
            {
                btnOK.FillColor = Color.FromArgb(46, 204, 113);
                btnOK.FillColor2 = Color.FromArgb(39, 174, 96);
            }
            else
            {
                btnOK.FillColor = Color.FromArgb(52, 152, 219);
                btnOK.FillColor2 = Color.FromArgb(63, 81, 181);
            }

            btnOK.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            btnOK.BorderRadius = 8;
            btnOK.Size = new Size(120, 40);
            btnOK.Location = new Point(150, 125);
            btnOK.ShadowDecoration.Enabled = true;
            btnOK.ShadowDecoration.Color = isSuccess ?
                Color.FromArgb(46, 204, 113) : Color.FromArgb(52, 152, 219);
            btnOK.ShadowDecoration.Depth = 8;

            // Add hover effects
            btnOK.HoverState.FillColor = isSuccess ?
                Color.FromArgb(39, 174, 96) : Color.FromArgb(41, 128, 185);
            btnOK.HoverState.FillColor2 = isSuccess ?
                Color.FromArgb(34, 153, 84) : Color.FromArgb(52, 73, 94);

            btnOK.Click += (s, e) => this.Close();
            mainPanel.Controls.Add(btnOK);

            // Auto-adjust form height based on message length
            if (messageLabel.Height > 50)
            {
                int extraHeight = messageLabel.Height - 50;
                this.Height += extraHeight;
                btnOK.Location = new Point(150, 125 + extraHeight);
            }
        }

        private void SetupAnimations()
        {
            // Fade-in animation
            fadeInTimer = new Timer();
            fadeInTimer.Interval = 30;
            fadeInTimer.Tick += FadeInTimer_Tick;
            fadeInTimer.Start();

            // Auto-close timer (optional - can be removed if not desired)
            autoCloseTimer = new Timer();
            autoCloseTimer.Interval = 4000; // 4 seconds
            autoCloseTimer.Tick += (s, e) => {
                autoCloseTimer.Stop();
                this.Close();
            };
            autoCloseTimer.Start();
        }

        private void FadeInTimer_Tick(object sender, EventArgs e)
        {
            fadeStep++;
            this.Opacity = Math.Min(1.0, fadeStep * 0.1);

            if (this.Opacity >= 1.0)
            {
                fadeInTimer.Stop();
                fadeInTimer.Dispose();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            fadeInTimer?.Stop();
            fadeInTimer?.Dispose();
            autoCloseTimer?.Stop();
            autoCloseTimer?.Dispose();
            formElipse?.Dispose();
            base.OnFormClosed(e);
        }

        public static void Show(string message, bool isSuccess = false)
        {
            using (var form = new ErrorMessageForm(message, isSuccess))
            {
                form.ShowDialog();
            }
        }
    }
}
