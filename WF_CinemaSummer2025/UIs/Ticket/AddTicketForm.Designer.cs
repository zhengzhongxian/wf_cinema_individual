﻿namespace WF_CinemaSummer2025.UIs.Ticket
{
    partial class AddTicketForm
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
            this.panelHeader = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2VScrollBar1 = new Guna.UI2.WinForms.Guna2VScrollBar();
            this.panelSeatSelection = new Guna.UI2.WinForms.Guna2Panel();
            this.flpSeats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSeatSelection = new System.Windows.Forms.Label();
            this.panelTicketInfo = new Guna.UI2.WinForms.Guna2Panel();
            this.panelTicketTypeSelection = new Guna.UI2.WinForms.Guna2Panel();
            this.flpTicketTypes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBackToTicketInfo = new Guna.UI2.WinForms.Guna2Button();
            this.lblTicketTypeTitle = new System.Windows.Forms.Label();
            this.btnPayment = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSelectFood = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblFoodTotal = new System.Windows.Forms.Label();
            this.btnSelectTicketTypes = new Guna.UI2.WinForms.Guna2GradientButton();
            this.cmbPaymentMethod = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.lblSelectedSeat = new System.Windows.Forms.Label();
            this.lblTicketInfo = new System.Windows.Forms.Label();
            this.panelButtons = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2VScrollBar2 = new Guna.UI2.WinForms.Guna2VScrollBar();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelSeatSelection.SuspendLayout();
            this.panelTicketInfo.SuspendLayout();
            this.panelTicketTypeSelection.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.panelHeader.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 80);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(183, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🎫 Thêm Vé";
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.guna2VScrollBar2);
            this.panelContent.Controls.Add(this.guna2VScrollBar1);
            this.panelContent.Controls.Add(this.panelSeatSelection);
            this.panelContent.Controls.Add(this.panelTicketInfo);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelContent.Location = new System.Drawing.Point(0, 80);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(1200, 620);
            this.panelContent.TabIndex = 1;
            // 
            // guna2VScrollBar1
            // 
            this.guna2VScrollBar1.FillColor = System.Drawing.Color.Black;
            this.guna2VScrollBar1.InUpdate = false;
            this.guna2VScrollBar1.LargeChange = 10;
            this.guna2VScrollBar1.Location = new System.Drawing.Point(0, 43);
            this.guna2VScrollBar1.Name = "guna2VScrollBar1";
            this.guna2VScrollBar1.ScrollbarSize = 10;
            this.guna2VScrollBar1.Size = new System.Drawing.Size(10, 300);
            this.guna2VScrollBar1.TabIndex = 0;
            this.guna2VScrollBar1.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            // 
            // panelSeatSelection
            // 
            this.panelSeatSelection.Controls.Add(this.flpSeats);
            this.panelSeatSelection.Controls.Add(this.lblSeatSelection);
            this.panelSeatSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSeatSelection.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelSeatSelection.Location = new System.Drawing.Point(20, 20);
            this.panelSeatSelection.Name = "panelSeatSelection";
            this.panelSeatSelection.Padding = new System.Windows.Forms.Padding(20);
            this.panelSeatSelection.Size = new System.Drawing.Size(760, 580);
            this.panelSeatSelection.TabIndex = 0;
            // 
            // flpSeats
            // 
            this.flpSeats.BackColor = System.Drawing.Color.Transparent;
            this.flpSeats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSeats.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSeats.Location = new System.Drawing.Point(20, 20);
            this.flpSeats.Name = "flpSeats";
            this.flpSeats.Size = new System.Drawing.Size(720, 540);
            this.flpSeats.TabIndex = 1;
            this.flpSeats.WrapContents = false;
            // 
            // lblSeatSelection
            // 
            this.lblSeatSelection.AutoSize = true;
            this.lblSeatSelection.BackColor = System.Drawing.Color.Transparent;
            this.lblSeatSelection.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblSeatSelection.ForeColor = System.Drawing.Color.White;
            this.lblSeatSelection.Location = new System.Drawing.Point(20, 20);
            this.lblSeatSelection.Name = "lblSeatSelection";
            this.lblSeatSelection.Size = new System.Drawing.Size(177, 36);
            this.lblSeatSelection.TabIndex = 0;
            this.lblSeatSelection.Text = "🪑 Chọn Ghế";
            // 
            // panelTicketInfo
            // 
            this.panelTicketInfo.Controls.Add(this.panelTicketTypeSelection);
            this.panelTicketInfo.Controls.Add(this.btnPayment);
            this.panelTicketInfo.Controls.Add(this.btnSelectFood);
            this.panelTicketInfo.Controls.Add(this.lblTotalPrice);
            this.panelTicketInfo.Controls.Add(this.lblFoodTotal);
            this.panelTicketInfo.Controls.Add(this.btnSelectTicketTypes);
            this.panelTicketInfo.Controls.Add(this.cmbPaymentMethod);
            this.panelTicketInfo.Controls.Add(this.lblPaymentMethod);
            this.panelTicketInfo.Controls.Add(this.lblSelectedSeat);
            this.panelTicketInfo.Controls.Add(this.lblTicketInfo);
            this.panelTicketInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelTicketInfo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelTicketInfo.Location = new System.Drawing.Point(780, 20);
            this.panelTicketInfo.Name = "panelTicketInfo";
            this.panelTicketInfo.Padding = new System.Windows.Forms.Padding(20);
            this.panelTicketInfo.Size = new System.Drawing.Size(400, 580);
            this.panelTicketInfo.TabIndex = 1;
            // 
            // panelTicketTypeSelection
            // 
            this.panelTicketTypeSelection.Controls.Add(this.flpTicketTypes);
            this.panelTicketTypeSelection.Controls.Add(this.btnBackToTicketInfo);
            this.panelTicketTypeSelection.Controls.Add(this.lblTicketTypeTitle);
            this.panelTicketTypeSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTicketTypeSelection.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelTicketTypeSelection.Location = new System.Drawing.Point(20, 20);
            this.panelTicketTypeSelection.Name = "panelTicketTypeSelection";
            this.panelTicketTypeSelection.Padding = new System.Windows.Forms.Padding(20);
            this.panelTicketTypeSelection.Size = new System.Drawing.Size(360, 540);
            this.panelTicketTypeSelection.TabIndex = 12;
            this.panelTicketTypeSelection.Visible = false;
            // 
            // flpTicketTypes
            // 
            this.flpTicketTypes.BackColor = System.Drawing.Color.Transparent;
            this.flpTicketTypes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpTicketTypes.Location = new System.Drawing.Point(0, 70);
            this.flpTicketTypes.Name = "flpTicketTypes";
            this.flpTicketTypes.Size = new System.Drawing.Size(360, 390);
            this.flpTicketTypes.TabIndex = 2;
            this.flpTicketTypes.WrapContents = false;
            // 
            // btnBackToTicketInfo
            // 
            this.btnBackToTicketInfo.BorderColor = System.Drawing.Color.White;
            this.btnBackToTicketInfo.BorderRadius = 8;
            this.btnBackToTicketInfo.BorderThickness = 2;
            this.btnBackToTicketInfo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBackToTicketInfo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBackToTicketInfo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBackToTicketInfo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBackToTicketInfo.FillColor = System.Drawing.Color.Black;
            this.btnBackToTicketInfo.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToTicketInfo.ForeColor = System.Drawing.Color.White;
            this.btnBackToTicketInfo.Location = new System.Drawing.Point(20, 470);
            this.btnBackToTicketInfo.Name = "btnBackToTicketInfo";
            this.btnBackToTicketInfo.Size = new System.Drawing.Size(132, 40);
            this.btnBackToTicketInfo.TabIndex = 1;
            this.btnBackToTicketInfo.Text = "← Quay lại";
            this.btnBackToTicketInfo.Click += new System.EventHandler(this.btnBackToTicketInfo_Click);
            // 
            // lblTicketTypeTitle
            // 
            this.lblTicketTypeTitle.AutoSize = true;
            this.lblTicketTypeTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTicketTypeTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblTicketTypeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTicketTypeTitle.Location = new System.Drawing.Point(14, 31);
            this.lblTicketTypeTitle.Name = "lblTicketTypeTitle";
            this.lblTicketTypeTitle.Size = new System.Drawing.Size(219, 36);
            this.lblTicketTypeTitle.TabIndex = 0;
            this.lblTicketTypeTitle.Text = "🎫 Chọn Loại Vé";
            // 
            // btnPayment
            // 
            this.btnPayment.BorderRadius = 10;
            this.btnPayment.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPayment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPayment.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPayment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPayment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPayment.Enabled = false;
            this.btnPayment.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnPayment.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnPayment.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.btnPayment.ForeColor = System.Drawing.Color.White;
            this.btnPayment.Location = new System.Drawing.Point(20, 420);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(360, 50);
            this.btnPayment.TabIndex = 9;
            this.btnPayment.Text = "💳 Thanh Toán";
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // btnSelectFood
            // 
            this.btnSelectFood.BorderRadius = 10;
            this.btnSelectFood.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSelectFood.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSelectFood.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSelectFood.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSelectFood.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSelectFood.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSelectFood.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSelectFood.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnSelectFood.ForeColor = System.Drawing.Color.White;
            this.btnSelectFood.Location = new System.Drawing.Point(20, 287);
            this.btnSelectFood.Name = "btnSelectFood";
            this.btnSelectFood.Size = new System.Drawing.Size(360, 40);
            this.btnSelectFood.TabIndex = 10;
            this.btnSelectFood.Text = "🍿 Chọn Đồ Ăn & Thức Uống";
            this.btnSelectFood.Click += new System.EventHandler(this.btnSelectFood_Click);
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPrice.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 360);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(167, 36);
            this.lblTotalPrice.TabIndex = 8;
            this.lblTotalPrice.Text = "Tổng: 0 VNĐ";
            // 
            // lblFoodTotal
            // 
            this.lblFoodTotal.AutoSize = true;
            this.lblFoodTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblFoodTotal.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblFoodTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblFoodTotal.Location = new System.Drawing.Point(20, 330);
            this.lblFoodTotal.Name = "lblFoodTotal";
            this.lblFoodTotal.Size = new System.Drawing.Size(126, 26);
            this.lblFoodTotal.TabIndex = 11;
            this.lblFoodTotal.Text = "Đồ ăn: 0 VNĐ";
            // 
            // btnSelectTicketTypes
            // 
            this.btnSelectTicketTypes.BorderRadius = 10;
            this.btnSelectTicketTypes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSelectTicketTypes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSelectTicketTypes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSelectTicketTypes.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSelectTicketTypes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSelectTicketTypes.Enabled = false;
            this.btnSelectTicketTypes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnSelectTicketTypes.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnSelectTicketTypes.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnSelectTicketTypes.ForeColor = System.Drawing.Color.White;
            this.btnSelectTicketTypes.Location = new System.Drawing.Point(20, 231);
            this.btnSelectTicketTypes.Name = "btnSelectTicketTypes";
            this.btnSelectTicketTypes.Size = new System.Drawing.Size(360, 40);
            this.btnSelectTicketTypes.TabIndex = 6;
            this.btnSelectTicketTypes.Text = "🎫 Chọn Loại Ghế";
            this.btnSelectTicketTypes.Click += new System.EventHandler(this.btnSelectTicketTypes_Click);
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.BackColor = System.Drawing.Color.Transparent;
            this.cmbPaymentMethod.BorderRadius = 8;
            this.cmbPaymentMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cmbPaymentMethod.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbPaymentMethod.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.cmbPaymentMethod.ForeColor = System.Drawing.Color.White;
            this.cmbPaymentMethod.ItemHeight = 30;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(20, 180);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(360, 36);
            this.cmbPaymentMethod.TabIndex = 5;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.BackColor = System.Drawing.Color.Transparent;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.White;
            this.lblPaymentMethod.Location = new System.Drawing.Point(20, 150);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(247, 26);
            this.lblPaymentMethod.TabIndex = 4;
            this.lblPaymentMethod.Text = "💳 Phương thức thanh toán:";
            // 
            // lblSelectedSeat
            // 
            this.lblSelectedSeat.AutoSize = true;
            this.lblSelectedSeat.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedSeat.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedSeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblSelectedSeat.Location = new System.Drawing.Point(20, 80);
            this.lblSelectedSeat.Name = "lblSelectedSeat";
            this.lblSelectedSeat.Size = new System.Drawing.Size(163, 30);
            this.lblSelectedSeat.TabIndex = 1;
            this.lblSelectedSeat.Text = "Chưa chọn ghế";
            // 
            // lblTicketInfo
            // 
            this.lblTicketInfo.AutoSize = true;
            this.lblTicketInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblTicketInfo.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblTicketInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTicketInfo.Location = new System.Drawing.Point(20, 20);
            this.lblTicketInfo.Name = "lblTicketInfo";
            this.lblTicketInfo.Size = new System.Drawing.Size(216, 36);
            this.lblTicketInfo.TabIndex = 0;
            this.lblTicketInfo.Text = "📋 Thông Tin Vé";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelButtons.Location = new System.Drawing.Point(0, 700);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(20);
            this.panelButtons.Size = new System.Drawing.Size(1200, 80);
            this.panelButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnCancel.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(1080, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "✖ Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 10;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2VScrollBar2
            // 
            this.guna2VScrollBar2.FillColor = System.Drawing.Color.Black;
            this.guna2VScrollBar2.InUpdate = false;
            this.guna2VScrollBar2.LargeChange = 10;
            this.guna2VScrollBar2.Location = new System.Drawing.Point(0, 131);
            this.guna2VScrollBar2.Name = "guna2VScrollBar2";
            this.guna2VScrollBar2.ScrollbarSize = 10;
            this.guna2VScrollBar2.Size = new System.Drawing.Size(10, 300);
            this.guna2VScrollBar2.TabIndex = 2;
            this.guna2VScrollBar2.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            // 
            // AddTicketForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddTicketForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm Vé";
            this.Load += new System.EventHandler(this.AddTicketForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelSeatSelection.ResumeLayout(false);
            this.panelSeatSelection.PerformLayout();
            this.panelTicketInfo.ResumeLayout(false);
            this.panelTicketInfo.PerformLayout();
            this.panelTicketTypeSelection.ResumeLayout(false);
            this.panelTicketTypeSelection.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel panelContent;
        private Guna.UI2.WinForms.Guna2Panel panelSeatSelection;
        private System.Windows.Forms.FlowLayoutPanel flpSeats;
        private System.Windows.Forms.Label lblSeatSelection;
        private Guna.UI2.WinForms.Guna2Panel panelTicketInfo;
        private Guna.UI2.WinForms.Guna2GradientButton btnSelectTicketTypes;
        private System.Windows.Forms.Label lblTicketInfo;
        private System.Windows.Forms.Label lblSelectedSeat;
        private System.Windows.Forms.Label lblPaymentMethod;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblTotalPrice;
        private Guna.UI2.WinForms.Guna2GradientButton btnPayment;
        private Guna.UI2.WinForms.Guna2GradientButton btnSelectFood;
        private System.Windows.Forms.Label lblFoodTotal;
        private Guna.UI2.WinForms.Guna2Panel panelButtons;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel panelTicketTypeSelection;
        private System.Windows.Forms.FlowLayoutPanel flpTicketTypes;
        private Guna.UI2.WinForms.Guna2Button btnBackToTicketInfo;
        private System.Windows.Forms.Label lblTicketTypeTitle;
        private Guna.UI2.WinForms.Guna2VScrollBar guna2VScrollBar1;
        private Guna.UI2.WinForms.Guna2VScrollBar guna2VScrollBar2;
    }
}
