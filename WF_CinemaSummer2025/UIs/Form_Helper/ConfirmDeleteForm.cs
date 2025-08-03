﻿using System;
using System.Drawing;
using System.Windows.Forms;

namespace WF_CinemaSummer2025.UIs.Form_Helper
{
    public partial class ConfirmDeleteForm : Form
    {
        public ConfirmDeleteForm(string itemName, string itemType = "mục")
        {
            InitializeComponent();
            SetupDialog(itemName, itemType);
        }

        private void SetupDialog(string itemName, string itemType)
        {
            this.lblMessage.Text = $"Bạn có chắc chắn muốn xóa {itemType}:\n\n\"{itemName}\"\n\nHành động này không thể hoàn tác!";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void PictureBoxIcon_Paint(object sender, PaintEventArgs e)
        {
            // Draw warning triangle icon
            using (var brush = new SolidBrush(Color.FromArgb(255, 193, 7)))
            {
                var points = new Point[]
                {
                    new Point(24, 8),   // Top
                    new Point(8, 40),   // Bottom left
                    new Point(40, 40)   // Bottom right
                };
                e.Graphics.FillPolygon(brush, points);
            }

            // Draw exclamation mark
            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(brush, 22, 16, 4, 16); // Line
                e.Graphics.FillRectangle(brush, 22, 34, 4, 4);  // Dot
            }
        }

        public static DialogResult ShowDialog(string itemName, string itemType = "mục")
        {
            using (var dialog = new ConfirmDeleteForm(itemName, itemType))
            {
                return dialog.ShowDialog();
            }
        }
    }
}
