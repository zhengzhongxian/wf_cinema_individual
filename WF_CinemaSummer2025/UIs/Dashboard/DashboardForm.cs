using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;
using System.Windows.Forms.DataVisualization.Charting;

namespace WF_CinemaSummer2025.UIs.Dashboard
{
    public partial class DashboardForm : Form
    {
        private TicketService ticketService;
        private MainForm parentForm;
        private MovieService movieService;
        private FoodService foodService;
        private ScheduleService scheduleService;
        private Timer sparkleTimer;
        private int sparkleIndex = 0;
        private Timer paymentRotationTimer;
        private int rotationAngle = 270;
        private Timer seatColorTimer;
        private int colorIndex = 0;
        private List<ticket> cachedTickets;
        private List<schedule> cachedSchedules;
        private List<user> cachedUsers;
        private DateTime lastDataLoad;

        // Guna Chart is now defined in Designer

        public DashboardForm(MainForm parent)
        {
            try
            {
                InitializeComponent();
                parentForm = parent;
                ticketService = new TicketService();
                movieService = new MovieService();
                foodService = new FoodService();
                scheduleService = new ScheduleService();
                LoadCachedData();
                LoadGunaRevenueChart();
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;
                InitializeYearComboBox();

                LoadRevenueChart(DateTime.Now.Year);
                System.Diagnostics.Debug.WriteLine("Revenue chart loaded");

                LoadPaymentMethodsChart(DateTime.Now.Year);

                LoadTopRoomsChart(DateTime.Now.Year);

                LoadTopMoviesChart(DateTime.Now.Year);

                LoadSeatOccupancyChart(DateTime.Now.Year);

                LoadTimeSlotChart(DateTime.Now.Year);

                LoadStatsBoxes();

                InitializeSeatColorTimer();
                guna2VScrollBar1.BindingContainer = panelContent;
                guna2VScrollBar1.AutoScroll = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DashboardForm constructor: {ex.Message}");
                MessageBox.Show($"Lỗi khởi tạo Dashboard: {ex.Message}\n\nStack trace: {ex.StackTrace}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
            rbColumnChart.Checked = true;
            this.AutoScroll = true;
        }

        private void InitializeYearComboBox()
        {
            int currentYear = DateTime.Now.Year;
            for (int year = 2020; year <= currentYear + 1; year++)
            {
                cmbYear.Items.Add(year);
            }
            
            cmbYear.SelectedItem = currentYear;
        }

        private void LoadRevenueChart(int year)
        {
            try
            {
                // Show loading state
                if (lblLoading != null)
                {
                    lblLoading.Text = "Đang tải biểu đồ doanh thu...";
                    lblLoading.Visible = true;
                }
                if (chartRevenue != null) chartRevenue.Visible = false;

                // Get data (this should be fast since we're using cached data)
                var revenueData = GetMonthlyRevenueData(year);

                chartRevenue.Series.Clear();
                chartRevenue.ChartAreas.Clear();
                ChartArea chartArea = new ChartArea("RevenueArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);

                // X-Axis (Months)
                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LabelStyle.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
                chartArea.AxisX.LineColor = Color.Gray;
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisX.Title = "Tháng";
                chartArea.AxisX.TitleForeColor = Color.White;
                chartArea.AxisX.TitleFont = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);
                chartArea.AxisX.Interval = 1; // Hiển thị tất cả các tháng

                // Y-Axis (Revenue)
                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.Font = new Font("Be Vietnam Pro", 10F);
                chartArea.AxisY.LineColor = Color.Gray;
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisY.Title = "Doanh thu (VNĐ)";
                chartArea.AxisY.TitleForeColor = Color.White;
                chartArea.AxisY.TitleFont = new Font("Be Vietnam Pro", 12F, FontStyle.Bold);

                chartRevenue.ChartAreas.Add(chartArea);
                Series series = new Series("Doanh thu");
                if (rbColumnChart.Checked)
                {
                    series.ChartType = SeriesChartType.Column;
                    series.Color = Color.FromArgb(255, 165, 0); //màu cam vàng
                    series.BorderColor = Color.FromArgb(255, 140, 0); //màu cam đậm hơn cho viền
                    series.BorderWidth = 2;
                }
                else
                {
                    series.ChartType = SeriesChartType.Line;
                    series.Color = Color.FromArgb(193, 17, 25);
                    series.BorderWidth = 3;
                    series.MarkerStyle = MarkerStyle.Circle;
                    series.MarkerSize = 8;
                    series.MarkerColor = Color.FromArgb(193, 17, 25);
                    series.MarkerBorderColor = Color.White;
                    series.MarkerBorderWidth = 2;
                }

                string[] monthNames = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
                for (int i = 0; i < 12; i++)
                {
                    decimal revenue = revenueData.ContainsKey(i + 1) ? revenueData[i + 1] : 0;
                    var point = series.Points.Add((double)revenue);
                    point.AxisLabel = monthNames[i];
                    point.Label = revenue > 0 ? FormatCurrency(revenue) : "";
                    point.LabelForeColor = Color.White;
                    point.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
                }

                chartRevenue.Series.Add(series);
                chartRevenue.BackColor = Color.FromArgb(32, 32, 32);

                chartRevenue.MouseClick += ChartRevenue_MouseClick;
                chartRevenue.Legends.Clear();

                UpdateSummaryLabels(revenueData, year);
                lblLoading.Visible = false;
                chartRevenue.Visible = true;
            }
            catch (Exception ex)
            {
                lblLoading.Visible = false;
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}\n\nChi tiết: {ex.InnerException?.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Dictionary<int, decimal> GetMonthlyRevenueData(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var monthlyRevenue = new Dictionary<int, decimal>();

                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();
                for (int month = 1; month <= 12; month++)
                {
                    var ticketRevenue = filteredTickets
                        .Where(t => t.created_at.Value.Month == month)
                        .Sum(t => t.price);
                    decimal foodRevenue = 0;
                    try
                    {
                        foodRevenue = foodService.GetTotalRevenueByMonth(year, month);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error getting food revenue for {year}/{month}: {ex.Message}");
                    }

                    var totalRevenue = ticketRevenue + foodRevenue;

                    if (totalRevenue > 0)
                    {
                        monthlyRevenue[month] = totalRevenue;
                    }
                }

                return monthlyRevenue;
            }
            catch (Exception ex)
            {
                throw new Exception($"Không thể lấy dữ liệu doanh thu: {ex.Message}");
            }
        }

        private void UpdateSummaryLabels(Dictionary<int, decimal> revenueData, int year)
        {
            decimal totalRevenue = revenueData.Values.Sum();
            decimal averageRevenue = revenueData.Count > 0 ? totalRevenue / 12 : 0;
            
            var maxMonth = revenueData.Count > 0 ? revenueData.OrderByDescending(x => x.Value).First() : new KeyValuePair<int, decimal>(0, 0);
            
            lblTotalRevenue.Text = $"Tổng doanh thu {year}: {FormatCurrency(totalRevenue)}";
            lblAverageRevenue.Text = $"Trung bình/tháng: {FormatCurrency(averageRevenue)}";
            lblBestMonth.Text = maxMonth.Key > 0 ? $"Tháng cao nhất: Tháng {maxMonth.Key} ({FormatCurrency(maxMonth.Value)})" : "Chưa có dữ liệu";
        }

        private string FormatCurrency(decimal amount)
        {
            return amount.ToString("#,##0") + " ₫";
        }

        private void LoadPaymentMethodsChart(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();

                var cashCount = filteredTickets.Count(t => t.payment == 0);
                var payosCount = filteredTickets.Count(t => t.payment == 1);
                var totalCount = cashCount + payosCount;
                var cashPercent = totalCount > 0 ? (cashCount * 100.0 / totalCount) : 0;
                var payosPercent = totalCount > 0 ? (payosCount * 100.0 / totalCount) : 0;
                chartPaymentMethods.Series.Clear();
                chartPaymentMethods.ChartAreas.Clear();
                chartPaymentMethods.Legends.Clear();
                ChartArea chartArea = new ChartArea("PaymentArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);
                chartPaymentMethods.ChartAreas.Add(chartArea);

                // Create legend
                Legend legend = new Legend("PaymentLegend");
                legend.BackColor = Color.FromArgb(32, 32, 32);
                legend.ForeColor = Color.White;
                legend.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Regular);
                legend.Docking = Docking.Bottom;
                legend.Alignment = StringAlignment.Center;
                legend.LegendStyle = LegendStyle.Table; 
                chartPaymentMethods.Legends.Add(legend);

                // Create series
                Series series = new Series("Payment Methods");
                series.ChartType = SeriesChartType.Pie;
                series["PieLabelStyle"] = "Inside";
                series["PieStartAngle"] = "270"; 
                series.IsVisibleInLegend = true; 
                var cashPoint = series.Points.Add(cashCount);
                cashPoint.Name = "Tiền mặt";
                cashPoint.Color = Color.FromArgb(128, 128, 128); 
                cashPoint.Label = $"{cashPercent:F1}%";
                cashPoint.LabelForeColor = Color.White;
                cashPoint.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
                cashPoint.LegendText = "Tiền mặt"; 

                var payosPoint = series.Points.Add(payosCount);
                payosPoint.Name = "PayOS";
                payosPoint.Color = Color.FromArgb(244, 67, 54);
                payosPoint.Label = $"{payosPercent:F1}%";
                payosPoint.LabelForeColor = Color.White;
                payosPoint.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
                payosPoint.LegendText = "PayOS";

                chartPaymentMethods.Series.Add(series);
                chartPaymentMethods.BackColor = Color.FromArgb(32, 32, 32);
                chartPaymentMethods.MouseMove += ChartPaymentMethods_MouseMove;
                chartPaymentMethods.Visible = true;
            }
            catch (Exception ex)
            {
                // Handle error silently for now
            }
        }

        private void LoadTopRoomsChart(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();
                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();
                var roomTicketCounts = filteredTickets
                    .GroupBy(t => t.schedule.room_id)
                    .Select(g => new {
                        RoomId = g.Key,
                        TicketCount = g.Count(),
                        RoomName = g.First().schedule.room.room_name
                    })
                    .OrderByDescending(x => x.TicketCount)
                    .Take(4)
                    .ToList();
                chartTopRooms.Series.Clear();
                chartTopRooms.ChartAreas.Clear();

                ChartArea chartArea = new ChartArea("TopRoomsArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);

                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LabelStyle.Font = new Font("Be Vietnam Pro", 9F);
                chartArea.AxisX.LineColor = Color.Gray;
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisX.Title = "Số vé bán";
                chartArea.AxisX.TitleForeColor = Color.White;
                chartArea.AxisX.TitleFont = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);

                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
                chartArea.AxisY.LineColor = Color.Gray;
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisY.Interval = 4;

                chartTopRooms.ChartAreas.Add(chartArea);

                Series series = new Series("Top Rooms");
                series.ChartType = SeriesChartType.Bar;
                series.Color = Color.FromArgb(76, 175, 80);
                series.BorderColor = Color.FromArgb(56, 142, 60);
                series.BorderWidth = 2;

                for (int i = 0; i < roomTicketCounts.Count; i++)
                {
                    var roomData = roomTicketCounts[i];
                    var point = series.Points.Add(roomData.TicketCount);
                    point.AxisLabel = roomData.RoomName;
                    point.Label = $"{roomData.TicketCount} vé";
                    point.LabelForeColor = Color.White;
                    point.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold);
                }

                chartTopRooms.Series.Add(series);
                chartTopRooms.BackColor = Color.FromArgb(32, 32, 32);
            }
            catch (Exception ex)
            {

            }
        }

        private void LoadTopMoviesChart(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();

                var movieRevenue = filteredTickets
                    .GroupBy(t => t.schedule.movie_id)
                    .Select(g => new {
                        MovieId = g.Key,
                        MovieName = g.First().schedule.movy.movie_name,
                        Revenue = g.Sum(t => t.price),
                        TicketCount = g.Count()
                    })
                    .OrderByDescending(x => x.Revenue)
                    .Take(5)
                    .ToList();

                chartTopMovies.Series.Clear();
                chartTopMovies.ChartAreas.Clear();

                if (!movieRevenue.Any())
                {
                    return;
                }

                ChartArea chartArea = new ChartArea("TopMoviesArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);
                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LineColor = Color.Gray;
                chartArea.AxisY.LineColor = Color.Gray;
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisX.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisY.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisY.LabelStyle.Format = "C0";
                chartTopMovies.ChartAreas.Add(chartArea);
                Series series = new Series("Top Movies");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.FromArgb(52, 152, 219);
                for (int i = 0; i < movieRevenue.Count; i++)
                {
                    var movieData = movieRevenue[i];
                    var point = series.Points.Add((double)movieData.Revenue);
                    point.AxisLabel = movieData.MovieName.Length > 15 ?
                        movieData.MovieName.Substring(0, 12) + "..." :
                        movieData.MovieName;
                    point.Label = $"{movieData.Revenue:C0}";
                    point.LabelForeColor = Color.White;
                    point.Font = new Font("Be Vietnam Pro", 8F, FontStyle.Bold);
                }

                chartTopMovies.Series.Add(series);
                chartTopMovies.BackColor = Color.FromArgb(32, 32, 32);
                chartTopMovies.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading top movies chart: {ex.Message}");
            }
        }

        private void LoadSeatOccupancyChart(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();

                var roomOccupancy = filteredTickets
                    .GroupBy(t => t.schedule.room_id)
                    .Select(g => {
                        var room = g.First().schedule.room;
                        var totalSeats = room.capacity > 0 ? room.capacity : 50;
                        var occupiedSeats = g.Count();
                        var occupancyRate = totalSeats > 0 ? (double)occupiedSeats / totalSeats * 100 : 0;

                        return new {
                            RoomName = room.room_name,
                            OccupancyRate = occupancyRate,
                            OccupiedSeats = occupiedSeats,
                            TotalSeats = totalSeats
                        };
                    })
                    .OrderByDescending(x => x.OccupancyRate)
                    .ToList();

                chartSeatOccupancy.Series.Clear();
                chartSeatOccupancy.ChartAreas.Clear();

                if (!roomOccupancy.Any())
                {
                    return;
                }

                ChartArea chartArea = new ChartArea("SeatOccupancyArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);
                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LineColor = Color.Gray;
                chartArea.AxisY.LineColor = Color.Gray;
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisX.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisY.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisY.LabelStyle.Format = "0'%'";
                chartArea.AxisY.Maximum = 100;

                chartSeatOccupancy.ChartAreas.Add(chartArea);

                Series series = new Series("Seat Occupancy");
                series.ChartType = SeriesChartType.Column;

                for (int i = 0; i < roomOccupancy.Count; i++)
                {
                    var roomData = roomOccupancy[i];
                    var point = series.Points.Add(roomData.OccupancyRate);
                    point.AxisLabel = roomData.RoomName;
                    point.Label = $"{roomData.OccupancyRate:F1}%";
                    point.LabelForeColor = Color.White;
                    point.Font = new Font("Be Vietnam Pro", 8F, FontStyle.Bold);
                    point.Color = Color.FromArgb(52, 152, 219);
                }

                chartSeatOccupancy.Series.Add(series);
                chartSeatOccupancy.BackColor = Color.FromArgb(32, 32, 32);
                chartSeatOccupancy.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading seat occupancy chart: {ex.Message}");
            }
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbYear.SelectedItem != null)
            {
                int selectedYear = (int)cmbYear.SelectedItem;
                LoadRevenueChart(selectedYear);
                LoadPaymentMethodsChart(selectedYear);
                LoadTopRoomsChart(selectedYear);
                LoadTopMoviesChart(selectedYear);
                LoadSeatOccupancyChart(selectedYear);
                LoadTimeSlotChart(selectedYear);
            }
        }

        private void LoadTimeSlotChart(int year)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var filteredTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.ispaid == true)
                    .ToList();

                var timeSlotData = filteredTickets
                    .GroupBy(t => {
                        var hour = t.schedule.show_time.Hour;
                        if (hour >= 6 && hour < 8) return "06:00-08:00";
                        else if (hour >= 8 && hour < 10) return "08:00-10:00";
                        else if (hour >= 10 && hour < 12) return "10:00-12:00";
                        else if (hour >= 12 && hour < 14) return "12:00-14:00";
                        else if (hour >= 14 && hour < 16) return "14:00-16:00";
                        else if (hour >= 16 && hour < 18) return "16:00-18:00";
                        else if (hour >= 18 && hour < 20) return "18:00-20:00";
                        else if (hour >= 20 && hour < 22) return "20:00-22:00";
                        else if (hour >= 22 || hour < 2) return "22:00-02:00";
                        else return "02:00-06:00";
                    })
                    .Select(g => new {
                        TimeSlot = g.Key,
                        TicketCount = g.Count(),
                        Revenue = g.Sum(t => t.price)
                    })
                    .OrderBy(x => x.TimeSlot)
                    .ToList();

                // Clear existing data
                chartTimeSlot.Series.Clear();
                chartTimeSlot.ChartAreas.Clear();

                if (!timeSlotData.Any())
                {
                    return;
                }

                // Create chart area
                ChartArea chartArea = new ChartArea("TimeSlotArea");
                chartArea.BackColor = Color.FromArgb(32, 32, 32);
                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LineColor = Color.Gray;
                chartArea.AxisY.LineColor = Color.Gray;
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64);
                chartArea.AxisX.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisY.LabelStyle.Font = new Font("Be Vietnam Pro", 8F);
                chartArea.AxisX.LabelStyle.Angle = -45;

                chartTimeSlot.ChartAreas.Add(chartArea);

                // Create series
                Series series = new Series("Time Slots");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.FromArgb(155, 89, 182);

                // Add data points
                foreach (var timeData in timeSlotData)
                {
                    var point = series.Points.Add(timeData.TicketCount);
                    point.AxisLabel = timeData.TimeSlot;
                    point.Label = $"{timeData.TicketCount} vé";
                    point.LabelForeColor = Color.White;
                    point.Font = new Font("Be Vietnam Pro", 8F, FontStyle.Bold);
                }

                chartTimeSlot.Series.Add(series);
                chartTimeSlot.BackColor = Color.FromArgb(32, 32, 32);
                chartTimeSlot.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading time slot chart: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbYear.SelectedItem != null)
            {
                int selectedYear = (int)cmbYear.SelectedItem;
                LoadCachedData();
                LoadRevenueChart(selectedYear);
                LoadPaymentMethodsChart(selectedYear);
                LoadTopRoomsChart(selectedYear);
                LoadTopMoviesChart(selectedYear);
                LoadSeatOccupancyChart(selectedYear);
                LoadTimeSlotChart(selectedYear);
                LoadStatsBoxes();
            }
        }

        private void rbLineChart_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLineChart.Checked && cmbYear.SelectedItem != null)
            {
                int selectedYear = (int)cmbYear.SelectedItem;
                LoadRevenueChart(selectedYear);
            }
        }

        private void rbColumnChart_CheckedChanged(object sender, EventArgs e)
        {
            if (rbColumnChart.Checked && cmbYear.SelectedItem != null)
            {
                int selectedYear = (int)cmbYear.SelectedItem;
                LoadRevenueChart(selectedYear);
            }
        }

        private void LoadCachedData()
        {
            try
            {
                cachedTickets = ticketService.GetAllTicketsSync();
                cachedSchedules = scheduleService.GetAllSchedules();

                using (var context = new demo_wfsummerEntities())
                {
                    cachedUsers = context.users.Where(u => u.isdeleted != true).ToList();
                }

                lastDataLoad = DateTime.Now;
                System.Diagnostics.Debug.WriteLine($"Cached data loaded: {cachedTickets.Count} tickets, {cachedSchedules.Count} schedules, {cachedUsers.Count} users");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading cached data: {ex.Message}");
                cachedTickets = new List<ticket>();
                cachedSchedules = new List<schedule>();
                cachedUsers = new List<user>();
            }
        }

        private void RefreshCachedDataIfNeeded()
        {
            if (DateTime.Now - lastDataLoad > TimeSpan.FromMinutes(5))
            {
                LoadCachedData();
            }
        }

        private void LoadStatsBoxes()
        {
            try
            {
                RefreshCachedDataIfNeeded();
                LoadTopMoviesThisMonth();
                LoadRevenue24Hours();
                LoadCurrentMovies();
                LoadUserCount();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading stats boxes: {ex.Message}");
            }
        }

        private void LoadTopMoviesThisMonth()
        {
            try
            {
                var currentDate = DateTime.Now;
                var startOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                var monthlyTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value >= startOfMonth &&
                               t.created_at.Value <= endOfMonth &&
                               t.ispaid == true)
                    .ToList();

                var topMovies = monthlyTickets
                    .GroupBy(t => t.schedule.movie_id)
                    .Select(g => new {
                        MovieName = g.First().schedule.movy.movie_name,
                        TicketCount = g.Count()
                    })
                    .OrderByDescending(x => x.TicketCount)
                    .Take(5)
                    .ToList();

                if (topMovies.Any())
                {
                    var movieList = string.Join("\n", topMovies.Select((m, i) =>
                        $"{i + 1}. {(m.MovieName.Length > 20 ? m.MovieName.Substring(0, 20) + "..." : m.MovieName)} ({m.TicketCount} vé)"));
                    lblTopMoviesList.Text = movieList;
                }
                else
                {
                    lblTopMoviesList.Text = "Chưa có dữ liệu tháng này";
                }
            }
            catch (Exception ex)
            {
                lblTopMoviesList.Text = "Lỗi khi tải dữ liệu";
                System.Diagnostics.Debug.WriteLine($"Error loading top movies: {ex.Message}");
            }
        }

        private void LoadRevenue24Hours()
        {
            try
            {
                var yesterday = DateTime.Now.AddDays(-1);

                // Calculate ticket revenue from cached data
                var ticketRevenue24h = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value >= yesterday &&
                               t.ispaid == true)
                    .Sum(t => t.price);

                // Calculate food revenue for last 24 hours
                decimal foodRevenue24h = 0;
                try
                {
                    // Get food revenue for today and yesterday to cover 24h period
                    var today = DateTime.Now;
                    var todayFoodRevenue = foodService.GetTotalRevenueByMonth(today.Year, today.Month);
                    var yesterdayFoodRevenue = foodService.GetTotalRevenueByMonth(yesterday.Year, yesterday.Month);

                    // For simplicity, estimate 24h food revenue as a portion of monthly revenue
                    // This is an approximation - in production you'd want more precise tracking
                    var daysInCurrentMonth = DateTime.DaysInMonth(today.Year, today.Month);
                    foodRevenue24h = todayFoodRevenue / daysInCurrentMonth;

                    System.Diagnostics.Debug.WriteLine($"Food revenue 24h estimate: {foodRevenue24h:N0} VNĐ");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting food revenue for 24h: {ex.Message}");
                    foodRevenue24h = 0;
                }

                var totalRevenue24h = ticketRevenue24h + foodRevenue24h;
                lblRevenue24hValue.Text = FormatCurrency(totalRevenue24h);

                System.Diagnostics.Debug.WriteLine($"24h Revenue - Tickets: {ticketRevenue24h:N0}, Food: {foodRevenue24h:N0}, Total: {totalRevenue24h:N0}");
            }
            catch (Exception ex)
            {
                lblRevenue24hValue.Text = "Lỗi";
                System.Diagnostics.Debug.WriteLine($"Error loading 24h revenue: {ex.Message}");
            }
        }

        private void LoadCurrentMovies()
        {
            try
            {
                var currentTime = DateTime.Now;

                // Use cached data instead of service call
                var currentMoviesCount = cachedSchedules
                    .Where(s => s.show_time <= currentTime &&
                               s.show_time.AddMinutes(s.movy?.duration ?? 120) >= currentTime)
                    .Select(s => s.movy.movie_name)
                    .Distinct()
                    .Count();

                lblCurrentMoviesList.Text = currentMoviesCount.ToString();
            }
            catch (Exception ex)
            {
                lblCurrentMoviesList.Text = "Lỗi khi tải dữ liệu";
                System.Diagnostics.Debug.WriteLine($"Error loading current movies: {ex.Message}");
            }
        }

        private void LoadUserCount()
        {
            try
            {
                // Use cached data instead of database query
                var userCount = cachedUsers.Count;
                lblUserCountValue.Text = userCount.ToString();
            }
            catch (Exception ex)
            {
                lblUserCountValue.Text = "Lỗi";
                System.Diagnostics.Debug.WriteLine($"Error loading user count: {ex.Message}");
            }
        }


        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void panelTopRoomsChart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelChart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ChartRevenue_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                var chart = sender as Chart;
                if (chart == null) return;

                var result = chart.HitTest(e.X, e.Y);

                if (result.ChartElementType == ChartElementType.DataPoint)
                {
                    var pointIndex = result.PointIndex;
                    var month = pointIndex + 1; // Month is 1-based
                    var year = (int)cmbYear.SelectedItem;

                    ShowMonthlyMovieRevenue(year, month);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xử lý click: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMonthlyMovieRevenue(int year, int month)
        {
            try
            {
                RefreshCachedDataIfNeeded();

                // Use cached data instead of service call
                var monthlyTickets = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.created_at.Value.Month == month &&
                               t.ispaid == true)
                    .ToList();

                if (!monthlyTickets.Any())
                {
                    MessageBox.Show($"Không có dữ liệu doanh thu cho tháng {month}/{year}", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var movieRevenue = monthlyTickets
                    .GroupBy(t => t.schedule.movy.movie_name)
                    .Select(g => new
                    {
                        MovieTitle = g.Key,
                        Revenue = g.Sum(t => t.price),
                        TicketCount = g.Count()
                    })
                    .OrderByDescending(x => x.Revenue)
                    .Take(10)
                    .ToList();

                ShowMovieRevenuePopup(year, month, movieRevenue.Cast<dynamic>().ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMovieRevenuePopup(int year, int month, List<dynamic> movieRevenue)
        {
            chartRevenue.Visible = false;
            panelChartOptions.Visible = false;

            if (panelChart.Controls.OfType<Guna.UI2.WinForms.Guna2Button>().FirstOrDefault(b => b.Name == "btnBack") == null)
            {
                Guna.UI2.WinForms.Guna2Button btnBack = new Guna.UI2.WinForms.Guna2Button();
                btnBack.Name = "btnBack";
                btnBack.Text = "← Quay lại";
                btnBack.Size = new Size(120, 40);
                btnBack.Location = new Point(20, 20);
                btnBack.FillColor = Color.FromArgb(193, 17, 25);
                btnBack.ForeColor = Color.White;
                btnBack.BorderRadius = 8;
                btnBack.Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold);
                btnBack.Click += BtnBack_Click;
                panelChart.Controls.Add(btnBack);
                btnBack.BringToFront();
            }

            Chart movieChart = new Chart();
            movieChart.Name = "chartMovieRevenue";
            movieChart.Location = new Point(20, 70);
            movieChart.Size = new Size(panelChart.Width - 40, panelChart.Height - 90);
            movieChart.BackColor = Color.FromArgb(32, 32, 32);

            // Create chart area
            ChartArea chartArea = new ChartArea("MovieArea");
            chartArea.BackColor = Color.FromArgb(32, 32, 32);
            movieChart.ChartAreas.Add(chartArea);

            // Create legend
            Legend legend = new Legend("MovieLegend");
            legend.BackColor = Color.FromArgb(32, 32, 32);
            legend.ForeColor = Color.White;
            legend.Font = new Font("Be Vietnam Pro", 9F, FontStyle.Regular);
            legend.Docking = Docking.Right;
            legend.LegendStyle = LegendStyle.Table;
            movieChart.Legends.Add(legend);

            // Create series
            Series series = new Series("Movie Revenue");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside"; // Show % inside pie slices
            series["PieStartAngle"] = "270";
            series.IsVisibleInLegend = true;

            // Add data points with different colors
            Color[] colors = {
                Color.FromArgb(255, 99, 132),   // Red
                Color.FromArgb(54, 162, 235),   // Blue
                Color.FromArgb(255, 205, 86),   // Yellow
                Color.FromArgb(75, 192, 192),   // Teal
                Color.FromArgb(153, 102, 255),  // Purple
                Color.FromArgb(255, 159, 64),   // Orange
                Color.FromArgb(199, 199, 199),  // Gray
                Color.FromArgb(83, 102, 255),   // Indigo
                Color.FromArgb(255, 99, 255),   // Pink
                Color.FromArgb(99, 255, 132)    // Green
            };

            int colorIndex = 0;
            decimal totalRevenue = movieRevenue.Sum((Func<dynamic, decimal>)(m => m.Revenue));

            foreach (var movie in movieRevenue)
            {
                var point = series.Points.Add((double)movie.Revenue);
                point.Name = movie.MovieTitle;
                point.Color = colors[colorIndex % colors.Length];

                decimal percentage = totalRevenue > 0 ? (movie.Revenue * 100 / totalRevenue) : 0;
                point.Label = $"{percentage:F1}%";
                point.LabelForeColor = Color.White;
                point.Font = new Font("Be Vietnam Pro", 8F, FontStyle.Bold);
                point.LegendText = $"{movie.MovieTitle} ({FormatCurrency(movie.Revenue)})";

                colorIndex++;
            }

            movieChart.Series.Add(series);


            movieChart.MouseMove += MovieChart_MouseMove;

            Title title = new Title($"Top phim có doanh thu cao nhất - Tháng {month}/{year}");
            title.Font = new Font("Be Vietnam Pro", 14F, FontStyle.Bold);
            title.ForeColor = Color.White;
            movieChart.Titles.Add(title);
            var existingChart = panelChart.Controls.OfType<Chart>().FirstOrDefault(c => c.Name == "chartMovieRevenue");
            if (existingChart != null)
            {
                panelChart.Controls.Remove(existingChart);
            }

            panelChart.Controls.Add(movieChart);
            movieChart.BringToFront();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            // Remove movie chart and back button
            var movieChart = panelChart.Controls.OfType<Chart>().FirstOrDefault(c => c.Name == "chartMovieRevenue");
            if (movieChart != null)
            {
                panelChart.Controls.Remove(movieChart);
            }

            var backButton = panelChart.Controls.OfType<Guna.UI2.WinForms.Guna2Button>().FirstOrDefault(b => b.Name == "btnBack");
            if (backButton != null)
            {
                panelChart.Controls.Remove(backButton);
            }

            chartRevenue.Visible = true;
            panelChartOptions.Visible = true;
        }

        private void InitializePaymentRotationTimer()
        {
            paymentRotationTimer = new Timer();
            paymentRotationTimer.Interval = 30;
            paymentRotationTimer.Tick += PaymentRotationTimer_Tick;
            paymentRotationTimer.Start();
        }

        private void PaymentRotationTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (chartPaymentMethods.Series.Count > 0)
                {
                    var series = chartPaymentMethods.Series[0];
                    rotationAngle += 4;
                    if (rotationAngle >= 360)
                        rotationAngle = 0;

                    series["PieStartAngle"] = rotationAngle.ToString();
                    chartPaymentMethods.Invalidate();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Payment rotation error: {ex.Message}");
            }
        }

        private void InitializeSeatColorTimer()
        {
            seatColorTimer = new Timer();
            seatColorTimer.Interval = 600; // 600ms for smooth RGB transition like PC gaming
            seatColorTimer.Tick += SeatColorTimer_Tick;
            seatColorTimer.Start();
        }

        private void SeatColorTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (chartSeatOccupancy.Series.Count > 0)
                {
                    var series = chartSeatOccupancy.Series[0];

                    // RGB Gaming Colors like PC LED
                    Color[] rgbColors = {
                        Color.FromArgb(255, 0, 0),      // Red
                        Color.FromArgb(255, 127, 0),    // Orange
                        Color.FromArgb(255, 255, 0),    // Yellow
                        Color.FromArgb(127, 255, 0),    // Lime
                        Color.FromArgb(0, 255, 0),      // Green
                        Color.FromArgb(0, 255, 127),    // Spring Green
                        Color.FromArgb(0, 255, 255),    // Cyan
                        Color.FromArgb(0, 127, 255),    // Sky Blue
                        Color.FromArgb(0, 0, 255),      // Blue
                        Color.FromArgb(127, 0, 255),    // Purple
                        Color.FromArgb(255, 0, 255),    // Magenta
                        Color.FromArgb(255, 0, 127)     // Pink
                    };

                    // Update color index for RGB cycle
                    colorIndex = (colorIndex + 1) % rgbColors.Length;

                    // Apply RGB color to all points
                    foreach (DataPoint point in series.Points)
                    {
                        point.Color = rgbColors[colorIndex];
                    }

                    chartSeatOccupancy.Invalidate(); //chartx charty series
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Seat color timer error: {ex.Message}");
            }
        }

        private void ChartPaymentMethods_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                var chart = sender as Chart;
                if (chart == null || chart.Series.Count == 0) return;

                var result = chart.HitTest(e.X, e.Y);
                var series = chart.Series[0];
                if (series.Points.Count >= 2)
                {
                    series.Points[0].Color = Color.FromArgb(128, 128, 128);
                    series.Points[1].Color = Color.FromArgb(244, 67, 54);
                }

                if (result.ChartElementType == ChartElementType.DataPoint && result.PointIndex >= 0)
                {
                    var hoveredPoint = series.Points[result.PointIndex];
                    if (result.PointIndex == 0) // Tiền mặt
                    {
                        hoveredPoint.Color = Color.FromArgb(160, 160, 160);
                    }
                    else if (result.PointIndex == 1) // PayOS
                    {
                        hoveredPoint.Color = Color.FromArgb(255, 87, 74);
                    }
                }

                chart.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Payment chart hover error: {ex.Message}");
            }
        }

        private Color[] originalMovieColors;

        private void MovieChart_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                var chart = sender as Chart;
                if (chart == null || chart.Series.Count == 0) return;

                var result = chart.HitTest(e.X, e.Y);
                var series = chart.Series[0];

                if (originalMovieColors == null && series.Points.Count > 0)
                {
                    originalMovieColors = new Color[series.Points.Count];
                    for (int i = 0; i < series.Points.Count; i++)
                    {
                        originalMovieColors[i] = series.Points[i].Color;
                    }
                }

                for (int i = 0; i < series.Points.Count && i < originalMovieColors.Length; i++)
                {
                    series.Points[i].Color = originalMovieColors[i];
                }

                if (result.ChartElementType == ChartElementType.DataPoint && result.PointIndex >= 0)
                {
                    var hoveredPoint = series.Points[result.PointIndex];
                    var originalColor = originalMovieColors[result.PointIndex];
                    int r = Math.Min(255, originalColor.R + 40);
                    int g = Math.Min(255, originalColor.G + 40);
                    int b = Math.Min(255, originalColor.B + 40);

                    hoveredPoint.Color = Color.FromArgb(r, g, b);
                }

                chart.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Movie chart hover error: {ex.Message}");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Clean up timers
            if (sparkleTimer != null)
            {
                sparkleTimer.Stop();
                sparkleTimer.Dispose();
            }

            // Payment rotation timer disabled
            // if (paymentRotationTimer != null)
            // {
            //     paymentRotationTimer.Stop();
            //     paymentRotationTimer.Dispose();
            // }

            if (seatColorTimer != null)
            {
                seatColorTimer.Stop();
                seatColorTimer.Dispose();
            }

            base.OnFormClosed(e);
        }

        #region Guna Revenue Chart Methods

        // InitializeGunaRevenueChart method removed - chart is now created in Designer

        private void LoadGunaRevenueChart()
        {
            try
            {
                // Clear existing data
                gunaRevenueChart.Datasets.Clear();

                // Get current year
                int currentYear = DateTime.Now.Year;

                // Create dataset for ticket revenue
                var ticketDataset = new Guna.Charts.WinForms.GunaAreaDataset();
                ticketDataset.Label = "Doanh thu vé";
                ticketDataset.BorderColor = Color.FromArgb(255, 193, 7); // Yellow
                ticketDataset.FillColor = Color.FromArgb(100, 255, 193, 7); // Semi-transparent yellow
                ticketDataset.BorderWidth = 3;
                ticketDataset.PointRadius = 6;
                ticketDataset.PointStyle = Guna.Charts.WinForms.PointStyle.Circle;

                // Add monthly ticket revenue data
                var monthlyTicketRevenue = GetMonthlyTicketRevenue(currentYear);
                foreach (var data in monthlyTicketRevenue)
                {
                    ticketDataset.DataPoints.Add(new Guna.Charts.WinForms.LPoint(data.Key, data.Value));
                }

                // Create dataset for food revenue (placeholder for now)
                var foodDataset = new Guna.Charts.WinForms.GunaAreaDataset();
                foodDataset.Label = "Doanh thu đồ ăn";
                foodDataset.BorderColor = Color.FromArgb(30, 100, 180); // Darker blue
                foodDataset.FillColor = Color.FromArgb(180, 30, 100, 180); // More visible darker blue fill
                foodDataset.BorderWidth = 3;
                foodDataset.PointRadius = 6;
                foodDataset.PointStyle = Guna.Charts.WinForms.PointStyle.Circle;

                var monthlyFoodRevenue = GetMonthlyFoodRevenue(currentYear);
                foreach (var data in monthlyFoodRevenue)
                {
                    foodDataset.DataPoints.Add(new Guna.Charts.WinForms.LPoint(data.Key, data.Value));
                }

                // Create dataset for total revenue
                var totalDataset = new Guna.Charts.WinForms.GunaAreaDataset();
                totalDataset.Label = "Tổng doanh thu";
                totalDataset.BorderColor = Color.FromArgb(46, 204, 113); // Green
                totalDataset.FillColor = Color.FromArgb(100, 46, 204, 113); // Semi-transparent green
                totalDataset.BorderWidth = 4;
                totalDataset.PointRadius = 8;
                totalDataset.PointStyle = Guna.Charts.WinForms.PointStyle.Circle;

                var monthlyTotalRevenue = GetMonthlyTotalRevenue(currentYear);
                foreach (var data in monthlyTotalRevenue)
                {
                    totalDataset.DataPoints.Add(new Guna.Charts.WinForms.LPoint(data.Key, data.Value));
                }

                // Add datasets to chart
                gunaRevenueChart.Datasets.Add(ticketDataset);
                gunaRevenueChart.Datasets.Add(foodDataset);
                gunaRevenueChart.Datasets.Add(totalDataset);

                // Configure chart appearance
                gunaRevenueChart.Legend.Display = true;
                gunaRevenueChart.Legend.Position = Guna.Charts.WinForms.LegendPosition.Top;

                // Configure chart style
                gunaRevenueChart.BackColor = Color.FromArgb(32, 32, 32);

                // Configure axes (simplified)
                gunaRevenueChart.XAxes.Display = true;
                gunaRevenueChart.YAxes.Display = true;

                // Update chart
                gunaRevenueChart.Update();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading Guna revenue chart: {ex.Message}");
            }
        }

        private Dictionary<string, double> GetMonthlyTicketRevenue(int year)
        {
            var result = new Dictionary<string, double>();

            for (int month = 1; month <= 12; month++)
            {
                // Calculate ticket revenue
                var ticketRevenue = cachedTickets
                    .Where(t => t.created_at.HasValue &&
                               t.created_at.Value.Year == year &&
                               t.created_at.Value.Month == month &&
                               t.ispaid == true)
                    .Sum(t => (double)t.price);

                // Calculate food revenue
                double foodRevenue = 0;
                try
                {
                    foodRevenue = (double)foodService.GetTotalRevenueByMonth(year, month);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting food revenue for {year}/{month}: {ex.Message}");
                }

                var totalRevenue = ticketRevenue + foodRevenue;
                result.Add($"T{month}", totalRevenue);
            }

            return result;
        }

        private Dictionary<string, double> GetMonthlyFoodRevenue(int year)
        {
            var result = new Dictionary<string, double>();

            for (int month = 1; month <= 12; month++)
            {
                double foodRevenue = 0;
                try
                {
                    // Use real food revenue from MongoDB
                    foodRevenue = (double)foodService.GetTotalRevenueByMonth(year, month);
                    System.Diagnostics.Debug.WriteLine($"Food revenue for {year}/{month}: {foodRevenue:N0}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting food revenue for {year}/{month}: {ex.Message}");
                    foodRevenue = 0;
                }

                result.Add($"T{month}", foodRevenue);
            }

            return result;
        }

        private Dictionary<string, double> GetMonthlyTotalRevenue(int year)
        {
            var ticketRevenue = GetMonthlyTicketRevenue(year);
            var foodRevenue = GetMonthlyFoodRevenue(year);
            var result = new Dictionary<string, double>();

            foreach (var month in ticketRevenue.Keys)
            {
                var total = ticketRevenue[month] + (foodRevenue.ContainsKey(month) ? foodRevenue[month] : 0);
                result.Add(month, total);
            }

            return result;
        }

        #endregion




    }
}
