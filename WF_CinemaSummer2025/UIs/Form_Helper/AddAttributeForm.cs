﻿using System;
using System.Drawing;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.UIs.Form_Helper
{
    public partial class AddAttributeForm : Form
    {
        public movie_attributes Attribute { get; private set; }

        public AddAttributeForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMain = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.txtAttributeValue = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAttributeValue = new System.Windows.Forms.Label();
            this.txtAttributeName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAttributeName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.BorderRadius = 12;
            this.panelMain.Controls.Add(this.btnCancel);
            this.panelMain.Controls.Add(this.btnSave);
            this.panelMain.Controls.Add(this.txtAttributeValue);
            this.panelMain.Controls.Add(this.lblAttributeValue);
            this.panelMain.Controls.Add(this.txtAttributeName);
            this.panelMain.Controls.Add(this.lblAttributeName);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelMain.Size = new System.Drawing.Size(600, 345);
            this.panelMain.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnCancel.Location = new System.Drawing.Point(460, 283);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(107, 49);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "❌ Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 8;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.btnSave.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.btnSave.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnSave.Location = new System.Drawing.Point(340, 283);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(107, 49);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "💾 Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtAttributeValue
            // 
            this.txtAttributeValue.BackColor = System.Drawing.Color.Transparent;
            this.txtAttributeValue.BorderColor = System.Drawing.Color.White;
            this.txtAttributeValue.BorderRadius = 8;
            this.txtAttributeValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAttributeValue.DefaultText = "";
            this.txtAttributeValue.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAttributeValue.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAttributeValue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAttributeValue.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAttributeValue.FillColor = System.Drawing.Color.Black;
            this.txtAttributeValue.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.txtAttributeValue.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.txtAttributeValue.ForeColor = System.Drawing.Color.White;
            this.txtAttributeValue.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.txtAttributeValue.Location = new System.Drawing.Point(33, 191);
            this.txtAttributeValue.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtAttributeValue.Multiline = true;
            this.txtAttributeValue.Name = "txtAttributeValue";
            this.txtAttributeValue.PlaceholderText = "Nhập giá trị thuộc tính...";
            this.txtAttributeValue.SelectedText = "";
            this.txtAttributeValue.Size = new System.Drawing.Size(533, 74);
            this.txtAttributeValue.TabIndex = 4;
            // 
            // lblAttributeValue
            // 
            this.lblAttributeValue.AutoSize = true;
            this.lblAttributeValue.BackColor = System.Drawing.Color.Transparent;
            this.lblAttributeValue.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblAttributeValue.ForeColor = System.Drawing.Color.White;
            this.lblAttributeValue.Location = new System.Drawing.Point(33, 160);
            this.lblAttributeValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAttributeValue.Name = "lblAttributeValue";
            this.lblAttributeValue.Size = new System.Drawing.Size(74, 26);
            this.lblAttributeValue.TabIndex = 3;
            this.lblAttributeValue.Text = "Giá Trị:";
            // 
            // txtAttributeName
            // 
            this.txtAttributeName.BackColor = System.Drawing.Color.Transparent;
            this.txtAttributeName.BorderColor = System.Drawing.Color.White;
            this.txtAttributeName.BorderRadius = 8;
            this.txtAttributeName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAttributeName.DefaultText = "";
            this.txtAttributeName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAttributeName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAttributeName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAttributeName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAttributeName.FillColor = System.Drawing.Color.Black;
            this.txtAttributeName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.txtAttributeName.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.txtAttributeName.ForeColor = System.Drawing.Color.White;
            this.txtAttributeName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.txtAttributeName.Location = new System.Drawing.Point(33, 105);
            this.txtAttributeName.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtAttributeName.Name = "txtAttributeName";
            this.txtAttributeName.PlaceholderText = "Ví dụ: Đạo diễn, Diễn viên, Thể loại...";
            this.txtAttributeName.SelectedText = "";
            this.txtAttributeName.Size = new System.Drawing.Size(533, 44);
            this.txtAttributeName.TabIndex = 2;
            // 
            // lblAttributeName
            // 
            this.lblAttributeName.AutoSize = true;
            this.lblAttributeName.BackColor = System.Drawing.Color.Transparent;
            this.lblAttributeName.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblAttributeName.ForeColor = System.Drawing.Color.White;
            this.lblAttributeName.Location = new System.Drawing.Point(33, 74);
            this.lblAttributeName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAttributeName.Name = "lblAttributeName";
            this.lblAttributeName.Size = new System.Drawing.Size(148, 26);
            this.lblAttributeName.TabIndex = 1;
            this.lblAttributeName.Text = "Tên Thuộc Tính:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTitle.Location = new System.Drawing.Point(27, 25);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(299, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏷️ Thêm Thuộc Tính";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 8;
            this.guna2Elipse1.TargetControl = this;
            // 
            // AddAttributeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 345);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddAttributeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm Thuộc Tính";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                Attribute = new movie_attributes
                {
                    attribute_name = txtAttributeName.Text.Trim(),
                    attribute_value = txtAttributeValue.Text.Trim()
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtAttributeName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thuộc tính.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAttributeName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAttributeValue.Text))
            {
                MessageBox.Show("Vui lòng nhập giá trị thuộc tính.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAttributeValue.Focus();
                return false;
            }

            return true;
        }

        private Guna.UI2.WinForms.Guna2GradientPanel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtAttributeName;
        private System.Windows.Forms.Label lblAttributeName;
        private Guna.UI2.WinForms.Guna2TextBox txtAttributeValue;
        private System.Windows.Forms.Label lblAttributeValue;
        private Guna.UI2.WinForms.Guna2GradientButton btnSave;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.ComponentModel.IContainer components;
        private Guna.UI2.WinForms.Guna2GradientButton btnCancel;
    }
}
