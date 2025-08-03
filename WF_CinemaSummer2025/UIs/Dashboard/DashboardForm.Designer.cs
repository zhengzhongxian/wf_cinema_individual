using System.Windows.Forms.DataVisualization.Charting;

namespace WF_CinemaSummer2025.UIs.Dashboard
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            Guna.Charts.WinForms.ChartFont chartFont1 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont2 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont3 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont4 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid1 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.Tick tick1 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont5 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid2 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.Tick tick2 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont6 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid3 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.PointLabel pointLabel1 = new Guna.Charts.WinForms.PointLabel();
            Guna.Charts.WinForms.ChartFont chartFont7 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Tick tick3 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont8 = new Guna.Charts.WinForms.ChartFont();
            this.panelMain = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2VScrollBar1 = new Guna.UI2.WinForms.Guna2VScrollBar();
            this.panelContent = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.panelNewCharts = new Guna.UI2.WinForms.Guna2Panel();
            this.panelSeatOccupancyChart = new Guna.UI2.WinForms.Guna2Panel();
            this.chartSeatOccupancy = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSeatOccupancyTitle = new System.Windows.Forms.Label();
            this.panelTimeSlotChart = new Guna.UI2.WinForms.Guna2Panel();
            this.chartTimeSlot = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTimeSlotTitle = new System.Windows.Forms.Label();
            this.panelChart = new Guna.UI2.WinForms.Guna2Panel();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblLoading = new System.Windows.Forms.Label();
            this.panelChartOptions = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.rbLineChart = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.rbColumnChart = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.panelSummary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblBestMonth = new System.Windows.Forms.Label();
            this.lblAverageRevenue = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.panelStatsBoxes = new Guna.UI2.WinForms.Guna2Panel();
            this.panelTopMovies = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTopMoviesTitle = new System.Windows.Forms.Label();
            this.lblTopMoviesList = new System.Windows.Forms.Label();
            this.panelRevenue24h = new Guna.UI2.WinForms.Guna2Panel();
            this.lblRevenue24hTitle = new System.Windows.Forms.Label();
            this.lblRevenue24hValue = new System.Windows.Forms.Label();
            this.panelCurrentMovies = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCurrentMoviesTitle = new System.Windows.Forms.Label();
            this.lblCurrentMoviesList = new System.Windows.Forms.Label();
            this.panelUserCount = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUserCountTitle = new System.Windows.Forms.Label();
            this.lblUserCountValue = new System.Windows.Forms.Label();
            this.panelBottomCharts = new Guna.UI2.WinForms.Guna2Panel();
            this.panelPaymentChart = new Guna.UI2.WinForms.Guna2Panel();
            this.chartPaymentMethods = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelPaymentLegend = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCashLegend = new System.Windows.Forms.Label();
            this.lblPayOSLegend = new System.Windows.Forms.Label();
            this.lblPaymentTitle = new System.Windows.Forms.Label();
            this.panelTopRoomsChart = new Guna.UI2.WinForms.Guna2Panel();
            this.chartTopRooms = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTopRoomsTitle = new System.Windows.Forms.Label();
            this.panelGunaRevenueChart = new Guna.UI2.WinForms.Guna2Panel();
            this.gunaRevenueChart = new Guna.Charts.WinForms.GunaChart();
            this.lblGunaRevenueTitle = new System.Windows.Forms.Label();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.cmbYear = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblYearSelect = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.chartTopMovies = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelMain.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelNewCharts.SuspendLayout();
            this.panelSeatOccupancyChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSeatOccupancy)).BeginInit();
            this.panelTimeSlotChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTimeSlot)).BeginInit();
            this.panelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.panelChartOptions.SuspendLayout();
            this.panelSummary.SuspendLayout();
            this.panelStatsBoxes.SuspendLayout();
            this.panelTopMovies.SuspendLayout();
            this.panelRevenue24h.SuspendLayout();
            this.panelCurrentMovies.SuspendLayout();
            this.panelUserCount.SuspendLayout();
            this.panelBottomCharts.SuspendLayout();
            this.panelPaymentChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPaymentMethods)).BeginInit();
            this.panelPaymentLegend.SuspendLayout();
            this.panelTopRoomsChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopRooms)).BeginInit();
            this.panelGunaRevenueChart.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopMovies)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelMain.Controls.Add(this.guna2VScrollBar1);
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1271, 1055);
            this.panelMain.TabIndex = 0;
            // 
            // guna2VScrollBar1
            // 
            this.guna2VScrollBar1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.guna2VScrollBar1.InUpdate = false;
            this.guna2VScrollBar1.LargeChange = 10;
            this.guna2VScrollBar1.Location = new System.Drawing.Point(0, 0);
            this.guna2VScrollBar1.Name = "guna2VScrollBar1";
            this.guna2VScrollBar1.ScrollbarSize = 18;
            this.guna2VScrollBar1.Size = new System.Drawing.Size(18, 300);
            this.guna2VScrollBar1.TabIndex = 5;
            this.guna2VScrollBar1.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelContent.Controls.Add(this.guna2Panel1);
            this.panelContent.Controls.Add(this.panelNewCharts);
            this.panelContent.Controls.Add(this.panelChart);
            this.panelContent.Controls.Add(this.panelSummary);
            this.panelContent.Controls.Add(this.panelStatsBoxes);
            this.panelContent.Controls.Add(this.panelBottomCharts);
            this.panelContent.Controls.Add(this.panelGunaRevenueChart);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 100);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(1271, 955);
            this.panelContent.TabIndex = 1;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel1.Location = new System.Drawing.Point(20, 934);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1231, 1);
            this.guna2Panel1.TabIndex = 5;
            // 
            // panelNewCharts
            // 
            this.panelNewCharts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelNewCharts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelNewCharts.Controls.Add(this.panelSeatOccupancyChart);
            this.panelNewCharts.Controls.Add(this.panelTimeSlotChart);
            this.panelNewCharts.Location = new System.Drawing.Point(20, 1652);
            this.panelNewCharts.Name = "panelNewCharts";
            this.panelNewCharts.Padding = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.panelNewCharts.Size = new System.Drawing.Size(1231, 313);
            this.panelNewCharts.TabIndex = 3;
            // 
            // panelSeatOccupancyChart
            // 
            this.panelSeatOccupancyChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelSeatOccupancyChart.BorderRadius = 10;
            this.panelSeatOccupancyChart.Controls.Add(this.chartSeatOccupancy);
            this.panelSeatOccupancyChart.Controls.Add(this.lblSeatOccupancyTitle);
            this.panelSeatOccupancyChart.Location = new System.Drawing.Point(0, 20);
            this.panelSeatOccupancyChart.Name = "panelSeatOccupancyChart";
            this.panelSeatOccupancyChart.Padding = new System.Windows.Forms.Padding(15);
            this.panelSeatOccupancyChart.Size = new System.Drawing.Size(580, 313);
            this.panelSeatOccupancyChart.TabIndex = 0;
            // 
            // chartSeatOccupancy
            // 
            this.chartSeatOccupancy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.chartSeatOccupancy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSeatOccupancy.Location = new System.Drawing.Point(15, 69);
            this.chartSeatOccupancy.Name = "chartSeatOccupancy";
            this.chartSeatOccupancy.Size = new System.Drawing.Size(550, 229);
            this.chartSeatOccupancy.TabIndex = 1;
            // 
            // lblSeatOccupancyTitle
            // 
            this.lblSeatOccupancyTitle.AutoSize = true;
            this.lblSeatOccupancyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSeatOccupancyTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblSeatOccupancyTitle.ForeColor = System.Drawing.Color.White;
            this.lblSeatOccupancyTitle.Location = new System.Drawing.Point(15, 15);
            this.lblSeatOccupancyTitle.Name = "lblSeatOccupancyTitle";
            this.lblSeatOccupancyTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.lblSeatOccupancyTitle.Size = new System.Drawing.Size(263, 54);
            this.lblSeatOccupancyTitle.TabIndex = 0;
            this.lblSeatOccupancyTitle.Text = "🪑 Tỷ lệ lấp đầy ghế";
            // 
            // panelTimeSlotChart
            // 
            this.panelTimeSlotChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTimeSlotChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelTimeSlotChart.BorderRadius = 10;
            this.panelTimeSlotChart.Controls.Add(this.chartTimeSlot);
            this.panelTimeSlotChart.Controls.Add(this.lblTimeSlotTitle);
            this.panelTimeSlotChart.Location = new System.Drawing.Point(586, 20);
            this.panelTimeSlotChart.Name = "panelTimeSlotChart";
            this.panelTimeSlotChart.Padding = new System.Windows.Forms.Padding(15);
            this.panelTimeSlotChart.Size = new System.Drawing.Size(642, 313);
            this.panelTimeSlotChart.TabIndex = 1;
            // 
            // chartTimeSlot
            // 
            this.chartTimeSlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.chartTimeSlot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTimeSlot.Location = new System.Drawing.Point(15, 69);
            this.chartTimeSlot.Name = "chartTimeSlot";
            this.chartTimeSlot.Size = new System.Drawing.Size(612, 229);
            this.chartTimeSlot.TabIndex = 1;
            // 
            // lblTimeSlotTitle
            // 
            this.lblTimeSlotTitle.AutoSize = true;
            this.lblTimeSlotTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTimeSlotTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold);
            this.lblTimeSlotTitle.ForeColor = System.Drawing.Color.White;
            this.lblTimeSlotTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTimeSlotTitle.Name = "lblTimeSlotTitle";
            this.lblTimeSlotTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.lblTimeSlotTitle.Size = new System.Drawing.Size(290, 54);
            this.lblTimeSlotTitle.TabIndex = 0;
            this.lblTimeSlotTitle.Text = "⏰ Khung giờ phổ biến";
            // 
            // panelChart
            // 
            this.panelChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelChart.BorderRadius = 10;
            this.panelChart.Controls.Add(this.chartRevenue);
            this.panelChart.Controls.Add(this.lblLoading);
            this.panelChart.Controls.Add(this.panelChartOptions);
            this.panelChart.Location = new System.Drawing.Point(20, 368);
            this.panelChart.Name = "panelChart";
            this.panelChart.Padding = new System.Windows.Forms.Padding(20);
            this.panelChart.Size = new System.Drawing.Size(1231, 526);
            this.panelChart.TabIndex = 4;
            this.panelChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelChart_Paint);
            // 
            // chartRevenue
            // 
            this.chartRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            this.chartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(20, 20);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.Size = new System.Drawing.Size(1191, 446);
            this.chartRevenue.TabIndex = 0;
            this.chartRevenue.Text = "chart1";
            // 
            // lblLoading
            // 
            this.lblLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoading.AutoSize = true;
            this.lblLoading.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoading.ForeColor = System.Drawing.Color.White;
            this.lblLoading.Location = new System.Drawing.Point(555, -66);
            this.lblLoading.Name = "lblLoading";
            this.lblLoading.Size = new System.Drawing.Size(137, 36);
            this.lblLoading.TabIndex = 1;
            this.lblLoading.Text = "Đang tải...";
            this.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelChartOptions
            // 
            this.panelChartOptions.BackColor = System.Drawing.Color.Transparent;
            this.panelChartOptions.Controls.Add(this.guna2HtmlLabel2);
            this.panelChartOptions.Controls.Add(this.guna2HtmlLabel1);
            this.panelChartOptions.Controls.Add(this.rbLineChart);
            this.panelChartOptions.Controls.Add(this.rbColumnChart);
            this.panelChartOptions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelChartOptions.Location = new System.Drawing.Point(20, 466);
            this.panelChartOptions.Name = "panelChartOptions";
            this.panelChartOptions.Size = new System.Drawing.Size(1191, 40);
            this.panelChartOptions.TabIndex = 2;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.AutoSize = false;
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Be Vietnam Pro", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(81, 6);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(45, 23);
            this.guna2HtmlLabel2.TabIndex = 3;
            this.guna2HtmlLabel2.Text = "Cột";
            this.guna2HtmlLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Be Vietnam Pro", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(158, 6);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(90, 23);
            this.guna2HtmlLabel1.TabIndex = 2;
            this.guna2HtmlLabel1.Text = "Đường";
            this.guna2HtmlLabel1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rbLineChart
            // 
            this.rbLineChart.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbLineChart.CheckedState.BorderThickness = 0;
            this.rbLineChart.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.rbLineChart.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rbLineChart.Location = new System.Drawing.Point(132, 8);
            this.rbLineChart.Name = "rbLineChart";
            this.rbLineChart.Size = new System.Drawing.Size(20, 20);
            this.rbLineChart.TabIndex = 1;
            this.rbLineChart.Text = "guna2CustomRadioButton1";
            this.rbLineChart.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbLineChart.UncheckedState.BorderThickness = 2;
            this.rbLineChart.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbLineChart.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            this.rbLineChart.CheckedChanged += new System.EventHandler(this.rbLineChart_CheckedChanged);
            // 
            // rbColumnChart
            // 
            this.rbColumnChart.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rbColumnChart.CheckedState.BorderThickness = 0;
            this.rbColumnChart.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.rbColumnChart.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rbColumnChart.ForeColor = System.Drawing.Color.White;
            this.rbColumnChart.Location = new System.Drawing.Point(39, 8);
            this.rbColumnChart.Name = "rbColumnChart";
            this.rbColumnChart.Size = new System.Drawing.Size(53, 20);
            this.rbColumnChart.TabIndex = 0;
            this.rbColumnChart.Text = "Cột";
            this.rbColumnChart.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbColumnChart.UncheckedState.BorderThickness = 2;
            this.rbColumnChart.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbColumnChart.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            this.rbColumnChart.CheckedChanged += new System.EventHandler(this.rbColumnChart_CheckedChanged);
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelSummary.BorderRadius = 10;
            this.panelSummary.Controls.Add(this.lblBestMonth);
            this.panelSummary.Controls.Add(this.lblAverageRevenue);
            this.panelSummary.Controls.Add(this.lblTotalRevenue);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.Location = new System.Drawing.Point(20, 220);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Padding = new System.Windows.Forms.Padding(20);
            this.panelSummary.Size = new System.Drawing.Size(1231, 120);
            this.panelSummary.TabIndex = 1;
            // 
            // lblBestMonth
            // 
            this.lblBestMonth.AutoSize = true;
            this.lblBestMonth.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBestMonth.ForeColor = System.Drawing.Color.Orchid;
            this.lblBestMonth.Location = new System.Drawing.Point(23, 80);
            this.lblBestMonth.Name = "lblBestMonth";
            this.lblBestMonth.Size = new System.Drawing.Size(200, 30);
            this.lblBestMonth.TabIndex = 2;
            this.lblBestMonth.Text = "Tháng cao nhất: T1";
            // 
            // lblAverageRevenue
            // 
            this.lblAverageRevenue.AutoSize = true;
            this.lblAverageRevenue.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageRevenue.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblAverageRevenue.Location = new System.Drawing.Point(23, 50);
            this.lblAverageRevenue.Name = "lblAverageRevenue";
            this.lblAverageRevenue.Size = new System.Drawing.Size(225, 30);
            this.lblAverageRevenue.TabIndex = 1;
            this.lblAverageRevenue.Text = "Trung bình/tháng: 0 ₫";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Be Vietnam Pro", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalRevenue.Location = new System.Drawing.Point(23, 20);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(256, 36);
            this.lblTotalRevenue.TabIndex = 0;
            this.lblTotalRevenue.Text = "Tổng doanh thu: 0 ₫";
            // 
            // panelStatsBoxes
            // 
            this.panelStatsBoxes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelStatsBoxes.Controls.Add(this.panelTopMovies);
            this.panelStatsBoxes.Controls.Add(this.panelRevenue24h);
            this.panelStatsBoxes.Controls.Add(this.panelCurrentMovies);
            this.panelStatsBoxes.Controls.Add(this.panelUserCount);
            this.panelStatsBoxes.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStatsBoxes.Location = new System.Drawing.Point(20, 20);
            this.panelStatsBoxes.Name = "panelStatsBoxes";
            this.panelStatsBoxes.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.panelStatsBoxes.Size = new System.Drawing.Size(1231, 200);
            this.panelStatsBoxes.TabIndex = 3;
            // 
            // panelTopMovies
            // 
            this.panelTopMovies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelTopMovies.BorderRadius = 10;
            this.panelTopMovies.Controls.Add(this.lblTopMoviesTitle);
            this.panelTopMovies.Controls.Add(this.lblTopMoviesList);
            this.panelTopMovies.Location = new System.Drawing.Point(0, 0);
            this.panelTopMovies.Name = "panelTopMovies";
            this.panelTopMovies.Padding = new System.Windows.Forms.Padding(15);
            this.panelTopMovies.Size = new System.Drawing.Size(301, 180);
            this.panelTopMovies.TabIndex = 0;
            // 
            // lblTopMoviesTitle
            // 
            this.lblTopMoviesTitle.AutoSize = true;
            this.lblTopMoviesTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblTopMoviesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTopMoviesTitle.Location = new System.Drawing.Point(6, 15);
            this.lblTopMoviesTitle.Name = "lblTopMoviesTitle";
            this.lblTopMoviesTitle.Size = new System.Drawing.Size(268, 30);
            this.lblTopMoviesTitle.TabIndex = 0;
            this.lblTopMoviesTitle.Text = "🎬 Phim chiếu nhiều nhất";
            // 
            // lblTopMoviesList
            // 
            this.lblTopMoviesList.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.lblTopMoviesList.ForeColor = System.Drawing.Color.White;
            this.lblTopMoviesList.Location = new System.Drawing.Point(18, 70);
            this.lblTopMoviesList.Name = "lblTopMoviesList";
            this.lblTopMoviesList.Size = new System.Drawing.Size(250, 85);
            this.lblTopMoviesList.TabIndex = 1;
            this.lblTopMoviesList.Text = "Đang tải...";
            // 
            // panelRevenue24h
            // 
            this.panelRevenue24h.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelRevenue24h.BorderRadius = 10;
            this.panelRevenue24h.Controls.Add(this.lblRevenue24hTitle);
            this.panelRevenue24h.Controls.Add(this.lblRevenue24hValue);
            this.panelRevenue24h.Location = new System.Drawing.Point(307, 0);
            this.panelRevenue24h.Name = "panelRevenue24h";
            this.panelRevenue24h.Padding = new System.Windows.Forms.Padding(15);
            this.panelRevenue24h.Size = new System.Drawing.Size(301, 180);
            this.panelRevenue24h.TabIndex = 1;
            // 
            // lblRevenue24hTitle
            // 
            this.lblRevenue24hTitle.AutoSize = true;
            this.lblRevenue24hTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenue24hTitle.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblRevenue24hTitle.Location = new System.Drawing.Point(27, 15);
            this.lblRevenue24hTitle.Name = "lblRevenue24hTitle";
            this.lblRevenue24hTitle.Size = new System.Drawing.Size(238, 30);
            this.lblRevenue24hTitle.TabIndex = 0;
            this.lblRevenue24hTitle.Text = "💰 Doanh thu 24h qua";
            // 
            // lblRevenue24hValue
            // 
            this.lblRevenue24hValue.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblRevenue24hValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblRevenue24hValue.Location = new System.Drawing.Point(15, 70);
            this.lblRevenue24hValue.Name = "lblRevenue24hValue";
            this.lblRevenue24hValue.Size = new System.Drawing.Size(250, 80);
            this.lblRevenue24hValue.TabIndex = 1;
            this.lblRevenue24hValue.Text = "0 ₫";
            this.lblRevenue24hValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelCurrentMovies
            // 
            this.panelCurrentMovies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelCurrentMovies.BorderRadius = 10;
            this.panelCurrentMovies.Controls.Add(this.lblCurrentMoviesTitle);
            this.panelCurrentMovies.Controls.Add(this.lblCurrentMoviesList);
            this.panelCurrentMovies.Location = new System.Drawing.Point(613, 0);
            this.panelCurrentMovies.Name = "panelCurrentMovies";
            this.panelCurrentMovies.Padding = new System.Windows.Forms.Padding(15);
            this.panelCurrentMovies.Size = new System.Drawing.Size(301, 180);
            this.panelCurrentMovies.TabIndex = 2;
            // 
            // lblCurrentMoviesTitle
            // 
            this.lblCurrentMoviesTitle.AutoSize = true;
            this.lblCurrentMoviesTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblCurrentMoviesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblCurrentMoviesTitle.Location = new System.Drawing.Point(29, 15);
            this.lblCurrentMoviesTitle.Name = "lblCurrentMoviesTitle";
            this.lblCurrentMoviesTitle.Size = new System.Drawing.Size(215, 30);
            this.lblCurrentMoviesTitle.TabIndex = 0;
            this.lblCurrentMoviesTitle.Text = "🎭 Phim đang chiếu";
            // 
            // lblCurrentMoviesList
            // 
            this.lblCurrentMoviesList.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblCurrentMoviesList.ForeColor = System.Drawing.Color.Fuchsia;
            this.lblCurrentMoviesList.Location = new System.Drawing.Point(15, 70);
            this.lblCurrentMoviesList.Name = "lblCurrentMoviesList";
            this.lblCurrentMoviesList.Size = new System.Drawing.Size(250, 80);
            this.lblCurrentMoviesList.TabIndex = 1;
            this.lblCurrentMoviesList.Text = "0";
            this.lblCurrentMoviesList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelUserCount
            // 
            this.panelUserCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelUserCount.BorderRadius = 10;
            this.panelUserCount.Controls.Add(this.lblUserCountTitle);
            this.panelUserCount.Controls.Add(this.lblUserCountValue);
            this.panelUserCount.Location = new System.Drawing.Point(920, 0);
            this.panelUserCount.Name = "panelUserCount";
            this.panelUserCount.Padding = new System.Windows.Forms.Padding(15);
            this.panelUserCount.Size = new System.Drawing.Size(290, 180);
            this.panelUserCount.TabIndex = 3;
            // 
            // lblUserCountTitle
            // 
            this.lblUserCountTitle.AutoSize = true;
            this.lblUserCountTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserCountTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblUserCountTitle.Location = new System.Drawing.Point(26, 15);
            this.lblUserCountTitle.Name = "lblUserCountTitle";
            this.lblUserCountTitle.Size = new System.Drawing.Size(208, 30);
            this.lblUserCountTitle.TabIndex = 0;
            this.lblUserCountTitle.Text = "👥 Tổng thành viên";
            // 
            // lblUserCountValue
            // 
            this.lblUserCountValue.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblUserCountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.lblUserCountValue.Location = new System.Drawing.Point(18, 70);
            this.lblUserCountValue.Name = "lblUserCountValue";
            this.lblUserCountValue.Size = new System.Drawing.Size(250, 80);
            this.lblUserCountValue.TabIndex = 1;
            this.lblUserCountValue.Text = "0";
            this.lblUserCountValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBottomCharts
            // 
            this.panelBottomCharts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBottomCharts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelBottomCharts.Controls.Add(this.panelPaymentChart);
            this.panelBottomCharts.Controls.Add(this.panelTopRoomsChart);
            this.panelBottomCharts.Location = new System.Drawing.Point(20, 1306);
            this.panelBottomCharts.Name = "panelBottomCharts";
            this.panelBottomCharts.Padding = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.panelBottomCharts.Size = new System.Drawing.Size(1231, 340);
            this.panelBottomCharts.TabIndex = 2;
            // 
            // panelPaymentChart
            // 
            this.panelPaymentChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelPaymentChart.BorderRadius = 10;
            this.panelPaymentChart.Controls.Add(this.chartPaymentMethods);
            this.panelPaymentChart.Controls.Add(this.panelPaymentLegend);
            this.panelPaymentChart.Controls.Add(this.lblPaymentTitle);
            this.panelPaymentChart.Location = new System.Drawing.Point(0, 20);
            this.panelPaymentChart.Name = "panelPaymentChart";
            this.panelPaymentChart.Padding = new System.Windows.Forms.Padding(15);
            this.panelPaymentChart.Size = new System.Drawing.Size(500, 320);
            this.panelPaymentChart.TabIndex = 0;
            // 
            // chartPaymentMethods
            // 
            this.chartPaymentMethods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.chartPaymentMethods.Dock = System.Windows.Forms.DockStyle.Left;
            this.chartPaymentMethods.Location = new System.Drawing.Point(15, 48);
            this.chartPaymentMethods.Name = "chartPaymentMethods";
            this.chartPaymentMethods.Size = new System.Drawing.Size(300, 257);
            this.chartPaymentMethods.TabIndex = 1;
            // 
            // panelPaymentLegend
            // 
            this.panelPaymentLegend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelPaymentLegend.Controls.Add(this.lblCashLegend);
            this.panelPaymentLegend.Controls.Add(this.lblPayOSLegend);
            this.panelPaymentLegend.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPaymentLegend.Location = new System.Drawing.Point(15, 48);
            this.panelPaymentLegend.Name = "panelPaymentLegend";
            this.panelPaymentLegend.Padding = new System.Windows.Forms.Padding(10);
            this.panelPaymentLegend.Size = new System.Drawing.Size(470, 257);
            this.panelPaymentLegend.TabIndex = 2;
            // 
            // lblCashLegend
            // 
            this.lblCashLegend.AutoSize = true;
            this.lblCashLegend.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashLegend.ForeColor = System.Drawing.Color.White;
            this.lblCashLegend.Location = new System.Drawing.Point(13, 30);
            this.lblCashLegend.Name = "lblCashLegend";
            this.lblCashLegend.Size = new System.Drawing.Size(108, 26);
            this.lblCashLegend.TabIndex = 0;
            this.lblCashLegend.Text = "⬜ Tiền mặt";
            // 
            // lblPayOSLegend
            // 
            this.lblPayOSLegend.AutoSize = true;
            this.lblPayOSLegend.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.lblPayOSLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(43)))), ((int)(((byte)(226)))));
            this.lblPayOSLegend.Location = new System.Drawing.Point(13, 70);
            this.lblPayOSLegend.Name = "lblPayOSLegend";
            this.lblPayOSLegend.Size = new System.Drawing.Size(98, 26);
            this.lblPayOSLegend.TabIndex = 1;
            this.lblPayOSLegend.Text = "🟥 PayOS";
            // 
            // lblPaymentTitle
            // 
            this.lblPaymentTitle.AutoSize = true;
            this.lblPaymentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaymentTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblPaymentTitle.ForeColor = System.Drawing.Color.White;
            this.lblPaymentTitle.Location = new System.Drawing.Point(15, 15);
            this.lblPaymentTitle.Name = "lblPaymentTitle";
            this.lblPaymentTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblPaymentTitle.Size = new System.Drawing.Size(290, 33);
            this.lblPaymentTitle.TabIndex = 0;
            this.lblPaymentTitle.Text = "💳 Phương thức thanh toán";
            // 
            // panelTopRoomsChart
            // 
            this.panelTopRoomsChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTopRoomsChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelTopRoomsChart.BorderRadius = 10;
            this.panelTopRoomsChart.Controls.Add(this.chartTopRooms);
            this.panelTopRoomsChart.Controls.Add(this.lblTopRoomsTitle);
            this.panelTopRoomsChart.Location = new System.Drawing.Point(520, 20);
            this.panelTopRoomsChart.Name = "panelTopRoomsChart";
            this.panelTopRoomsChart.Padding = new System.Windows.Forms.Padding(15);
            this.panelTopRoomsChart.Size = new System.Drawing.Size(711, 320);
            this.panelTopRoomsChart.TabIndex = 1;
            this.panelTopRoomsChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopRoomsChart_Paint);
            // 
            // chartTopRooms
            // 
            this.chartTopRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.chartTopRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTopRooms.Location = new System.Drawing.Point(15, 48);
            this.chartTopRooms.Name = "chartTopRooms";
            this.chartTopRooms.Size = new System.Drawing.Size(681, 257);
            this.chartTopRooms.TabIndex = 1;
            // 
            // lblTopRoomsTitle
            // 
            this.lblTopRoomsTitle.AutoSize = true;
            this.lblTopRoomsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTopRoomsTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Bold);
            this.lblTopRoomsTitle.ForeColor = System.Drawing.Color.White;
            this.lblTopRoomsTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTopRoomsTitle.Name = "lblTopRoomsTitle";
            this.lblTopRoomsTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblTopRoomsTitle.Size = new System.Drawing.Size(322, 33);
            this.lblTopRoomsTitle.TabIndex = 0;
            this.lblTopRoomsTitle.Text = "🏆 Top 4 phòng bán chạy nhất";
            // 
            // panelGunaRevenueChart
            // 
            this.panelGunaRevenueChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGunaRevenueChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelGunaRevenueChart.BorderRadius = 10;
            this.panelGunaRevenueChart.Controls.Add(this.gunaRevenueChart);
            this.panelGunaRevenueChart.Controls.Add(this.lblGunaRevenueTitle);
            this.panelGunaRevenueChart.Location = new System.Drawing.Point(20, 900);
            this.panelGunaRevenueChart.Name = "panelGunaRevenueChart";
            this.panelGunaRevenueChart.Padding = new System.Windows.Forms.Padding(15);
            this.panelGunaRevenueChart.Size = new System.Drawing.Size(1231, 400);
            this.panelGunaRevenueChart.TabIndex = 4;
            // 
            // gunaRevenueChart
            // 
            this.gunaRevenueChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.gunaRevenueChart.Dock = System.Windows.Forms.DockStyle.Fill;
            chartFont1.FontName = "Arial";
            this.gunaRevenueChart.Legend.LabelFont = chartFont1;
            this.gunaRevenueChart.Location = new System.Drawing.Point(15, 74);
            this.gunaRevenueChart.Name = "gunaRevenueChart";
            this.gunaRevenueChart.Size = new System.Drawing.Size(1201, 311);
            this.gunaRevenueChart.TabIndex = 1;
            chartFont2.FontName = "Arial";
            chartFont2.Size = 12;
            chartFont2.Style = Guna.Charts.WinForms.ChartFontStyle.Bold;
            this.gunaRevenueChart.Title.Font = chartFont2;
            chartFont3.FontName = "Arial";
            this.gunaRevenueChart.Tooltips.BodyFont = chartFont3;
            chartFont4.FontName = "Arial";
            chartFont4.Size = 9;
            chartFont4.Style = Guna.Charts.WinForms.ChartFontStyle.Bold;
            this.gunaRevenueChart.Tooltips.TitleFont = chartFont4;
            this.gunaRevenueChart.XAxes.GridLines = grid1;
            chartFont5.FontName = "Arial";
            tick1.Font = chartFont5;
            this.gunaRevenueChart.XAxes.Ticks = tick1;
            this.gunaRevenueChart.YAxes.GridLines = grid2;
            chartFont6.FontName = "Arial";
            tick2.Font = chartFont6;
            this.gunaRevenueChart.YAxes.Ticks = tick2;
            this.gunaRevenueChart.ZAxes.GridLines = grid3;
            chartFont7.FontName = "Arial";
            pointLabel1.Font = chartFont7;
            this.gunaRevenueChart.ZAxes.PointLabels = pointLabel1;
            chartFont8.FontName = "Arial";
            tick3.Font = chartFont8;
            this.gunaRevenueChart.ZAxes.Ticks = tick3;
            // 
            // lblGunaRevenueTitle
            // 
            this.lblGunaRevenueTitle.AutoSize = true;
            this.lblGunaRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGunaRevenueTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 16F, System.Drawing.FontStyle.Bold);
            this.lblGunaRevenueTitle.ForeColor = System.Drawing.Color.White;
            this.lblGunaRevenueTitle.Location = new System.Drawing.Point(15, 15);
            this.lblGunaRevenueTitle.Name = "lblGunaRevenueTitle";
            this.lblGunaRevenueTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.lblGunaRevenueTitle.Size = new System.Drawing.Size(335, 59);
            this.lblGunaRevenueTitle.TabIndex = 0;
            this.lblGunaRevenueTitle.Text = "📈 Xu hướng doanh thu";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.cmbYear);
            this.panelHeader.Controls.Add(this.lblYearSelect);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20);
            this.panelHeader.Size = new System.Drawing.Size(1271, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BorderRadius = 8;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.btnRefresh.Font = new System.Drawing.Font("Be Vietnam Pro", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1111, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 40);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbYear
            // 
            this.cmbYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbYear.BackColor = System.Drawing.Color.Transparent;
            this.cmbYear.BorderRadius = 8;
            this.cmbYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbYear.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(165)))), ((int)(((byte)(0)))));
            this.cmbYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(165)))), ((int)(((byte)(0)))));
            this.cmbYear.Font = new System.Drawing.Font("Be Vietnam Pro", 10F);
            this.cmbYear.ForeColor = System.Drawing.Color.White;
            this.cmbYear.ItemHeight = 30;
            this.cmbYear.Location = new System.Drawing.Point(971, 35);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(120, 36);
            this.cmbYear.TabIndex = 2;
            this.cmbYear.SelectedIndexChanged += new System.EventHandler(this.cmbYear_SelectedIndexChanged);
            // 
            // lblYearSelect
            // 
            this.lblYearSelect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYearSelect.AutoSize = true;
            this.lblYearSelect.Font = new System.Drawing.Font("Be Vietnam Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYearSelect.ForeColor = System.Drawing.Color.White;
            this.lblYearSelect.Location = new System.Drawing.Point(891, 40);
            this.lblYearSelect.Name = "lblYearSelect";
            this.lblYearSelect.Size = new System.Drawing.Size(65, 30);
            this.lblYearSelect.TabIndex = 1;
            this.lblYearSelect.Text = "Năm:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Be Vietnam Pro", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(17)))), ((int)(((byte)(25)))));
            this.lblTitle.Location = new System.Drawing.Point(23, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(372, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 Thống kê doanh thu";
            // 
            // chartTopMovies
            // 
            this.chartTopMovies.Location = new System.Drawing.Point(0, 0);
            this.chartTopMovies.Name = "chartTopMovies";
            this.chartTopMovies.Size = new System.Drawing.Size(300, 300);
            this.chartTopMovies.TabIndex = 0;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1271, 1055);
            this.Controls.Add(this.panelMain);
            this.Name = "DashboardForm";
            this.Text = "Dashboard - Thống kê doanh thu";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.panelMain.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelNewCharts.ResumeLayout(false);
            this.panelSeatOccupancyChart.ResumeLayout(false);
            this.panelSeatOccupancyChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSeatOccupancy)).EndInit();
            this.panelTimeSlotChart.ResumeLayout(false);
            this.panelTimeSlotChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTimeSlot)).EndInit();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.panelChartOptions.ResumeLayout(false);
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.panelStatsBoxes.ResumeLayout(false);
            this.panelTopMovies.ResumeLayout(false);
            this.panelTopMovies.PerformLayout();
            this.panelRevenue24h.ResumeLayout(false);
            this.panelRevenue24h.PerformLayout();
            this.panelCurrentMovies.ResumeLayout(false);
            this.panelCurrentMovies.PerformLayout();
            this.panelUserCount.ResumeLayout(false);
            this.panelUserCount.PerformLayout();
            this.panelBottomCharts.ResumeLayout(false);
            this.panelPaymentChart.ResumeLayout(false);
            this.panelPaymentChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPaymentMethods)).EndInit();
            this.panelPaymentLegend.ResumeLayout(false);
            this.panelPaymentLegend.PerformLayout();
            this.panelTopRoomsChart.ResumeLayout(false);
            this.panelTopRoomsChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopRooms)).EndInit();
            this.panelGunaRevenueChart.ResumeLayout(false);
            this.panelGunaRevenueChart.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopMovies)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelMain;
        private Guna.UI2.WinForms.Guna2Panel panelContent;
        private Guna.UI2.WinForms.Guna2Panel panelChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.Label lblLoading;
        private Guna.UI2.WinForms.Guna2Panel panelSummary;
        private System.Windows.Forms.Label lblBestMonth;
        private System.Windows.Forms.Label lblAverageRevenue;
        private System.Windows.Forms.Label lblTotalRevenue;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2ComboBox cmbYear;
        private System.Windows.Forms.Label lblYearSelect;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel panelBottomCharts;
        private Guna.UI2.WinForms.Guna2Panel panelNewCharts;
        private Guna.UI2.WinForms.Guna2Panel panelPaymentChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPaymentMethods;
        private System.Windows.Forms.Label lblPaymentTitle;
        private Guna.UI2.WinForms.Guna2Panel panelTopRoomsChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopRooms;
        private System.Windows.Forms.Label lblTopRoomsTitle;
        private Guna.UI2.WinForms.Guna2Panel panelPaymentLegend;
        private System.Windows.Forms.Label lblCashLegend;
        private System.Windows.Forms.Label lblPayOSLegend;
        private Guna.UI2.WinForms.Guna2Panel panelStatsBoxes;
        private Guna.UI2.WinForms.Guna2Panel panelTopMovies;
        private Chart chartTopMovies;
        private System.Windows.Forms.Label lblTopMoviesTitle;
        private System.Windows.Forms.Label lblTopMoviesList;
        private Guna.UI2.WinForms.Guna2Panel panelRevenue24h;
        private System.Windows.Forms.Label lblRevenue24hTitle;
        private System.Windows.Forms.Label lblRevenue24hValue;
        private Guna.UI2.WinForms.Guna2Panel panelCurrentMovies;
        private System.Windows.Forms.Label lblCurrentMoviesTitle;
        private System.Windows.Forms.Label lblCurrentMoviesList;
        private Guna.UI2.WinForms.Guna2Panel panelUserCount;
        private System.Windows.Forms.Label lblUserCountTitle;
        private System.Windows.Forms.Label lblUserCountValue;
        private Guna.UI2.WinForms.Guna2Panel panelChartOptions;
        private Guna.UI2.WinForms.Guna2VScrollBar guna2VScrollBar1;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rbLineChart;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rbColumnChart;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Panel panelSeatOccupancyChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSeatOccupancy;
        private System.Windows.Forms.Label lblSeatOccupancyTitle;
        private Guna.UI2.WinForms.Guna2Panel panelTimeSlotChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTimeSlot;
        private System.Windows.Forms.Label lblTimeSlotTitle;
        private Guna.UI2.WinForms.Guna2Panel panelGunaRevenueChart;
        private Guna.Charts.WinForms.GunaChart gunaRevenueChart;
        private System.Windows.Forms.Label lblGunaRevenueTitle;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
    }
}
