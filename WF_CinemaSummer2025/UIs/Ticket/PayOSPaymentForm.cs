using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.OModels;
using WF_CinemaSummer2025.OModels.PayOs;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Ticket
{
    public partial class PayOSPaymentForm : Form
    {
        private PayOSService payosService;
        private TicketService ticketService;
        private ScheduleService scheduleService;
        private FoodService foodService;
        private ticket currentTicket;
        private string customerName;
        private string paymentLinkId;
        private List<FoodOrderItem> selectedFoodItems;
        private decimal ticketPrice;
        private decimal foodTotalAmount;
        private List<ticket> allTickets;
        private Timer statusCheckTimer;
        private Timer countdownTimer;
        private DateTime paymentExpiry;

        public PayOSPaymentForm(ticket ticket, string customer, List<FoodOrderItem> foodItems = null, decimal ticketOnlyPrice = 0, List<ticket> tickets = null)
        {
            InitializeComponent();
            payosService = new PayOSService();
            ticketService = new TicketService();
            scheduleService = new ScheduleService();
            foodService = new FoodService();
            currentTicket = ticket;
            customerName = customer;
            selectedFoodItems = foodItems ?? new List<FoodOrderItem>();
            ticketPrice = ticketOnlyPrice > 0 ? ticketOnlyPrice : ticket.price;
            foodTotalAmount = selectedFoodItems.Sum(x => x.Subtotal);
            allTickets = tickets ?? new List<ticket> { ticket };

            InitializeForm();
            CreatePaymentLink();
        }

        private void InitializeForm()
        {
            lblTicketId.Visible = false;
            lblSeat.Visible = false;
            lblCustomer.Location = new System.Drawing.Point(lblCustomer.Location.X, lblTicketId.Location.Y);
            lblCustomer.Text = $"👤 Khách hàng: {customerName}";
            var totalAmount = ticketPrice + foodTotalAmount;
            var costBreakdown = $"💰 Tổng cộng: {totalAmount:N0} VNĐ";

            lblAmount.Text = costBreakdown;
            lblAmount.Location = new System.Drawing.Point(lblAmount.Location.X, lblCustomer.Location.Y + 40);

            lblStatus.Location = new System.Drawing.Point(lblStatus.Location.X, lblAmount.Location.Y + 30);

            statusCheckTimer = new Timer();
            statusCheckTimer.Interval = 5000;
            statusCheckTimer.Tick += StatusCheckTimer_Tick;
        }

        private string GetSeatDisplayText()
        {
            try
            {
                // Check if seat_label contains multiple seats (comma-separated)
                if (currentTicket.seat_label.Contains(","))
                {
                    // Multiple seats - return as is with count
                    var seatCount = currentTicket.seat_label.Split(',').Length;
                    return $"{currentTicket.seat_label.Trim()} ({seatCount} ghế)";
                }

                // Single seat - use original logic
                var schedule = scheduleService.GetScheduleById(currentTicket.schedule_id);
                if (schedule != null)
                {
                    var seatInfos = ticketService.GenerateSeatLayoutBySections(schedule.room_id);

                    // Use the seat_label directly to find matching seat info
                    var seatInfo = seatInfos.FirstOrDefault(s => s.SeatLabel == currentTicket.seat_label);

                    if (seatInfo != null)
                    {
                        return $"{seatInfo.SeatNumber} - {seatInfo.SectionName} {(seatInfo.IsVip ? "(VIP)" : "")}";
                    }
                }

                return currentTicket.seat_label;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetSeatDisplayText: {ex.Message}");
                return currentTicket.seat_label;
            }
        }

        private async void CreatePaymentLink()
        {
            try
            {
                lblStatus.Text = "⏳ Đang tạo link thanh toán...";
                lblStatus.ForeColor = Color.FromArgb(241, 196, 15);

                long orderCode;
                if (!long.TryParse(currentTicket.ticket_id.Replace("-", "").Substring(0, Math.Min(12, currentTicket.ticket_id.Length)), out orderCode))
                {

                    orderCode = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                }

                var seatCount = currentTicket.seat_label.Contains(",") ?
                    currentTicket.seat_label.Split(',').Length : 1;

                var simpleDescription = $"Thanh toan {seatCount} ve";
                var totalAmount = ticketPrice + foodTotalAmount;

                var request = new PaymentData
                {
                    orderCode = orderCode,
                    amount = (int)totalAmount,
                    description = simpleDescription,
                    items = new System.Collections.Generic.List<ItemData>
                    {
                        new ItemData
                        {
                            name = simpleDescription,
                            quantity = 1,
                            price = (int)totalAmount
                        }
                    },
                    cancelUrl = "https://your-domain.com/payment/cancel",
                    returnUrl = "https://your-domain.com/payment/success",
                    buyerName = customerName,
                    expiredAt = DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds()
                };

                var response = await payosService.CreatePaymentLinkAsync(request);

                if (response.code == "00" && response.data != null)
                {
                    paymentLinkId = response.data.paymentLinkId;

                    paymentExpiry = DateTime.Now.AddMinutes(15);

                    var qrBitmap = payosService.GenerateQRCode(response.data.qrCode);
                    picQRCode.Image = qrBitmap;

                    lblStatus.Text = "⏳ Đang chờ thanh toán...";
                    lblStatus.ForeColor = Color.FromArgb(241, 196, 15);

                    statusCheckTimer.Start();
                    StartCountdownTimer();
                }
                else
                {
                    lblStatus.Text = "❌ Lỗi tạo thanh toán";
                    lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                    ErrorMessageForm.Show($"Lỗi tạo link thanh toán: {response.desc}", false);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Lỗi tạo thanh toán";
                lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                ErrorMessageForm.Show($"Lỗi khi tạo link thanh toán: {ex.Message}", false);
            }
        }

        private async void StatusCheckTimer_Tick(object sender, EventArgs e)
        {
            await CheckPaymentStatus();
        }

        private async void btnCheckStatus_Click(object sender, EventArgs e)
        {
            btnCheckStatus.Enabled = false;
            try
            {
                await CheckPaymentStatus();
            }
            finally
            {
                btnCheckStatus.Enabled = true;
            }
        }

        private async Task CheckPaymentStatus()
        {
            try
            {
                if (string.IsNullOrEmpty(currentTicket.ticket_id)) return;

                var response = await payosService.CheckPaymentStatusAsync(currentTicket.ticket_id);

                if (response.code == "00" && response.data != null)
                {
                    if (response.data.status == "PAID")
                    {

                        statusCheckTimer.Stop();
                        countdownTimer?.Stop();

                        bool allUpdated = true;
                        foreach (var ticket in allTickets)
                        {
                            if (!ticketService.UpdateTicketPaymentStatus(ticket.ticket_id, true))
                            {
                                allUpdated = false;
                                break;
                            }
                        }

                        if (!allUpdated)
                        {
                            ErrorMessageForm.Show("Thanh toán thành công nhưng có lỗi khi cập nhật trạng thái một số vé.", false);
                            return;
                        }

                        if (selectedFoodItems.Count > 0)
                        {
                            var foodOrder = new FoodOrder
                            {
                                CustomerName = customerName,
                                CustomerPhone = "",
                                Items = selectedFoodItems,
                                TotalAmount = foodTotalAmount,
                                Status = "Completed",
                                StaffId = currentTicket.staff_id,
                                PaymentMethod = "PayOS",
                                IsPaid = true
                            };

                            foodService.AddFoodOrder(foodOrder);
                        }

                        lblStatus.Text = "✅ Thanh toán thành công!";
                        lblStatus.ForeColor = Color.FromArgb(46, 204, 113);

                        ErrorMessageForm.Show($"Thanh toán thành công! Đã tạo {allTickets.Count} vé.", true);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else if (response.data.status == "CANCELLED")
                    {
                        statusCheckTimer.Stop();
                        countdownTimer?.Stop();
                        lblStatus.Text = "❌ Thanh toán bị hủy";
                        lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            statusCheckTimer?.Stop();

            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy thanh toán?\nVé sẽ bị xóa nếu chưa thanh toán.",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                foreach (var ticket in allTickets)
                {
                    if (ticket.ispaid != true)
                    {
                        ticketService.DeleteTicket(ticket.ticket_id);
                    }
                }

                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            else
            {

                if (!string.IsNullOrEmpty(paymentLinkId))
                {
                    statusCheckTimer?.Start();
                }
            }
        }

        private void StartCountdownTimer()
        {
            countdownTimer = new Timer();
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            var timeLeft = paymentExpiry - DateTime.Now;

            if (timeLeft.TotalSeconds <= 0)
            {

                countdownTimer?.Stop();
                statusCheckTimer?.Stop();

                lblStatus.Text = "⏰ Hết thời gian thanh toán";
                lblStatus.ForeColor = Color.FromArgb(231, 76, 60);

                MessageBox.Show("Thời gian thanh toán đã hết hạn. Vui lòng thử lại.",
                    "Hết thời gian", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            else
            {

                var minutes = (int)timeLeft.TotalMinutes;
                var seconds = timeLeft.Seconds;
                lblStatus.Text = $"⏳ Đang chờ thanh toán... ({minutes:D2}:{seconds:D2})";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            statusCheckTimer?.Stop();
            statusCheckTimer?.Dispose();
            countdownTimer?.Stop();
            countdownTimer?.Dispose();
            payosService?.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.None)
            {

                statusCheckTimer?.Stop();
                countdownTimer?.Stop();

                var result = MessageBox.Show(
                    "Thanh toán chưa hoàn tất. Bạn có muốn tiếp tục chờ thanh toán?",
                    "Thanh toán chưa hoàn tất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    e.Cancel = true;
                    statusCheckTimer?.Start();
                    countdownTimer?.Start();
                }
                else
                {
                    // Delete all unpaid tickets
                    foreach (var ticket in allTickets)
                    {
                        if (ticket.ispaid != true)
                        {
                            ticketService.DeleteTicket(ticket.ticket_id);
                        }
                    }
                    this.DialogResult = DialogResult.Cancel;
                }
            }

            base.OnFormClosing(e);
        }
    }
}

