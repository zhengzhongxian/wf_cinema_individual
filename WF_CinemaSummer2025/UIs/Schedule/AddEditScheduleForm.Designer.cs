﻿namespace WF_CinemaSummer2025.UIs.Schedule
{
    partial class AddEditScheduleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMain = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblRoomInfo = new System.Windows.Forms.Label();
            this.lblTimeInfo = new System.Windows.Forms.Label();
            this.cmbRoom = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.dtpShowTime = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblShowTime = new System.Windows.Forms.Label();
            this.cmbMovie = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblMovie = new System.Windows.Forms.Label();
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
            this.panelMain.Controls.Add(this.lblRoomInfo);
            this.panelMain.Controls.Add(this.lblTimeInfo);
            this.panelMain.Controls.Add(this.cmbRoom);
            this.panelMain.Controls.Add(this.lblRoom);
            this.panelMain.Controls.Add(this.dtpShowTime);
            this.panelMain.Controls.Add(this.lblShowTime);
            this.panelMain.Controls.Add(this.cmbMovie);
            this.panelMain.Controls.Add(this.lblMovie);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(600, 500);
            this.panelMain.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 10;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.Font = new System.Drawing.Font("Be Vietnam Pro SemiBold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnCancel.Location = new System.Drawing.Point(460, 430);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(107, 49);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "❌ Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 10;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.btnSave.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.btnSave.Font = new System.Drawing.Font("Be Vietnam Pro SemiBold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnSave.Location = new System.Drawing.Point(317, 430);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(135, 49);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "💾 Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblRoomInfo
            // 
            this.lblRoomInfo.AutoSize = true;
            this.lblRoomInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomInfo.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Italic);
            this.lblRoomInfo.ForeColor = System.Drawing.Color.Yellow;
            this.lblRoomInfo.Location = new System.Drawing.Point(40, 380);
            this.lblRoomInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRoomInfo.Name = "lblRoomInfo";
            this.lblRoomInfo.Size = new System.Drawing.Size(249, 26);
            this.lblRoomInfo.TabIndex = 10;
            this.lblRoomInfo.Text = "Chọn thời gian để xem phòng";
            // 
            // lblTimeInfo
            // 
            this.lblTimeInfo.AutoSize = true;
            this.lblTimeInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblTimeInfo.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Italic);
            this.lblTimeInfo.ForeColor = System.Drawing.Color.Yellow;
            this.lblTimeInfo.Location = new System.Drawing.Point(43, 259);
            this.lblTimeInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTimeInfo.Name = "lblTimeInfo";
            this.lblTimeInfo.Size = new System.Drawing.Size(237, 26);
            this.lblTimeInfo.TabIndex = 9;
            this.lblTimeInfo.Text = "Chọn phim để xem thời gian";
            // 
            // cmbRoom
            // 
            this.cmbRoom.BackColor = System.Drawing.Color.Transparent;
            this.cmbRoom.BorderRadius = 8;
            this.cmbRoom.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoom.FillColor = System.Drawing.Color.Black;
            this.cmbRoom.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbRoom.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbRoom.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.cmbRoom.ForeColor = System.Drawing.Color.White;
            this.cmbRoom.ItemHeight = 30;
            this.cmbRoom.Location = new System.Drawing.Point(40, 340);
            this.cmbRoom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.Size = new System.Drawing.Size(527, 36);
            this.cmbRoom.TabIndex = 4;
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblRoom.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblRoom.ForeColor = System.Drawing.Color.White;
            this.lblRoom.Location = new System.Drawing.Point(40, 310);
            this.lblRoom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(144, 30);
            this.lblRoom.TabIndex = 7;
            this.lblRoom.Text = "Phòng chiếu:";
            // 
            // dtpShowTime
            // 
            this.dtpShowTime.BackColor = System.Drawing.Color.Transparent;
            this.dtpShowTime.BorderColor = System.Drawing.Color.White;
            this.dtpShowTime.BorderRadius = 8;
            this.dtpShowTime.BorderThickness = 1;
            this.dtpShowTime.Checked = true;
            this.dtpShowTime.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpShowTime.FillColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpShowTime.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.dtpShowTime.ForeColor = System.Drawing.Color.White;
            this.dtpShowTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpShowTime.Location = new System.Drawing.Point(40, 210);
            this.dtpShowTime.Margin = new System.Windows.Forms.Padding(4);
            this.dtpShowTime.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpShowTime.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpShowTime.Name = "dtpShowTime";
            this.dtpShowTime.ShowUpDown = true;
            this.dtpShowTime.Size = new System.Drawing.Size(527, 45);
            this.dtpShowTime.TabIndex = 3;
            this.dtpShowTime.Value = new System.DateTime(2025, 7, 16, 14, 30, 0, 0);
            this.dtpShowTime.ValueChanged += new System.EventHandler(this.dtpShowTime_ValueChanged);
            // 
            // lblShowTime
            // 
            this.lblShowTime.AutoSize = true;
            this.lblShowTime.BackColor = System.Drawing.Color.Transparent;
            this.lblShowTime.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblShowTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblShowTime.Location = new System.Drawing.Point(40, 180);
            this.lblShowTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShowTime.Name = "lblShowTime";
            this.lblShowTime.Size = new System.Drawing.Size(174, 30);
            this.lblShowTime.TabIndex = 5;
            this.lblShowTime.Text = "Thời gian chiếu:";
            // 
            // cmbMovie
            // 
            this.cmbMovie.BackColor = System.Drawing.Color.Transparent;
            this.cmbMovie.BorderRadius = 8;
            this.cmbMovie.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMovie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMovie.FillColor = System.Drawing.Color.Black;
            this.cmbMovie.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbMovie.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbMovie.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.cmbMovie.ForeColor = System.Drawing.Color.White;
            this.cmbMovie.ItemHeight = 30;
            this.cmbMovie.Location = new System.Drawing.Point(40, 140);
            this.cmbMovie.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbMovie.Name = "cmbMovie";
            this.cmbMovie.Size = new System.Drawing.Size(527, 36);
            this.cmbMovie.TabIndex = 2;
            this.cmbMovie.SelectedIndexChanged += new System.EventHandler(this.cmbMovie_SelectedIndexChanged);
            // 
            // lblMovie
            // 
            this.lblMovie.AutoSize = true;
            this.lblMovie.BackColor = System.Drawing.Color.Transparent;
            this.lblMovie.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblMovie.ForeColor = System.Drawing.Color.White;
            this.lblMovie.Location = new System.Drawing.Point(40, 110);
            this.lblMovie.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMovie.Name = "lblMovie";
            this.lblMovie.Size = new System.Drawing.Size(70, 30);
            this.lblMovie.TabIndex = 1;
            this.lblMovie.Text = "Phim:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTitle.Location = new System.Drawing.Point(40, 40);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(387, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "➕ Thêm Lịch Chiếu Mới";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this;
            // 
            // AddEditScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm Lịch Chiếu";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMovie;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMovie;
        private System.Windows.Forms.Label lblShowTime;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpShowTime;
        private System.Windows.Forms.Label lblRoom;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRoom;
        private System.Windows.Forms.Label lblTimeInfo;
        private System.Windows.Forms.Label lblRoomInfo;
        private Guna.UI2.WinForms.Guna2GradientButton btnSave;
        private Guna.UI2.WinForms.Guna2GradientButton btnCancel;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}
