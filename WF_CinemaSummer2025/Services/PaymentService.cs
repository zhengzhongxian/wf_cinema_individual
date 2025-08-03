using System;
using System.Threading.Tasks;
using WF_CinemaSummer2025.Helpers;

namespace WF_CinemaSummer2025.Services
{
    /// <summary>
    /// Service xử lý thanh toán qua PayOS
    /// </summary>
    public class PaymentService
    {
        private readonly string clientId;
        private readonly string apiKey;
        private readonly string checksumKey;
        private readonly bool isProduction;

        public PaymentService()
        {
            // Đọc config từ app.config
            clientId = ConfigHelper.PayOSClientId;
            apiKey = ConfigHelper.PayOSApiKey;
            checksumKey = ConfigHelper.PayOSChecksumKey;
            isProduction = ConfigHelper.PayOSEnvironment.Equals("production", StringComparison.OrdinalIgnoreCase);

            // Kiểm tra cấu hình
            if (!ConfigHelper.IsPayOSConfigured)
            {
                throw new InvalidOperationException("PayOS chưa được cấu hình đầy đủ trong app.config");
            }

            System.Diagnostics.Debug.WriteLine($"PaymentService initialized - Environment: {(isProduction ? "Production" : "Sandbox")}");
        }

        /// <summary>
        /// Tạo link thanh toán
        /// </summary>
        /// <param name="orderCode">Mã đơn hàng</param>
        /// <param name="amount">Số tiền</param>
        /// <param name="description">Mô tả</param>
        /// <param name="returnUrl">URL trả về sau thanh toán</param>
        /// <param name="cancelUrl">URL hủy thanh toán</param>
        /// <returns>URL thanh toán</returns>
        public async Task<string> CreatePaymentLinkAsync(
            string orderCode, 
            decimal amount, 
            string description,
            string returnUrl = null,
            string cancelUrl = null)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(orderCode))
                    throw new ArgumentException("Order code không được để trống");

                if (amount <= 0)
                    throw new ArgumentException("Số tiền phải lớn hơn 0");

                // Set default URLs if not provided
                returnUrl = returnUrl ?? GetDefaultReturnUrl();
                cancelUrl = cancelUrl ?? GetDefaultCancelUrl();

                // TODO: Implement PayOS API call here
                // Đây là nơi bạn sẽ gọi PayOS API để tạo payment link
                
                System.Diagnostics.Debug.WriteLine($"Creating payment link:");
                System.Diagnostics.Debug.WriteLine($"- Order Code: {orderCode}");
                System.Diagnostics.Debug.WriteLine($"- Amount: {amount:N0} VNĐ");
                System.Diagnostics.Debug.WriteLine($"- Description: {description}");
                System.Diagnostics.Debug.WriteLine($"- Return URL: {returnUrl}");
                System.Diagnostics.Debug.WriteLine($"- Cancel URL: {cancelUrl}");

                // Tạm thời return mock URL cho testing
                var mockPaymentUrl = $"https://pay.payos.vn/web/{orderCode}?amount={amount}&desc={Uri.EscapeDataString(description)}";
                
                return await Task.FromResult(mockPaymentUrl);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating payment link: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Kiểm tra trạng thái thanh toán
        /// </summary>
        /// <param name="orderCode">Mã đơn hàng</param>
        /// <returns>Trạng thái thanh toán</returns>
        public async Task<PaymentStatus> CheckPaymentStatusAsync(string orderCode)
        {
            try
            {
                if (string.IsNullOrEmpty(orderCode))
                    throw new ArgumentException("Order code không được để trống");

                // TODO: Implement PayOS API call to check payment status
                System.Diagnostics.Debug.WriteLine($"Checking payment status for order: {orderCode}");

                // Mock response for testing
                return await Task.FromResult(new PaymentStatus
                {
                    OrderCode = orderCode,
                    Status = "PENDING",
                    Amount = 0,
                    PaidAt = null,
                    Description = "Mock payment status"
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking payment status: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Hủy thanh toán
        /// </summary>
        /// <param name="orderCode">Mã đơn hàng</param>
        /// <returns>Kết quả hủy</returns>
        public async Task<bool> CancelPaymentAsync(string orderCode)
        {
            try
            {
                if (string.IsNullOrEmpty(orderCode))
                    throw new ArgumentException("Order code không được để trống");

                // TODO: Implement PayOS API call to cancel payment
                System.Diagnostics.Debug.WriteLine($"Cancelling payment for order: {orderCode}");

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cancelling payment: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Tạo mã đơn hàng duy nhất
        /// </summary>
        /// <returns>Mã đơn hàng</returns>
        public string GenerateOrderCode()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"ORDER_{timestamp}_{random}";
        }

        /// <summary>
        /// Validate webhook từ PayOS
        /// </summary>
        /// <param name="webhookData">Dữ liệu webhook</param>
        /// <param name="signature">Chữ ký</param>
        /// <returns>True nếu hợp lệ</returns>
        public bool ValidateWebhook(string webhookData, string signature)
        {
            try
            {
                // TODO: Implement webhook validation using checksum key
                System.Diagnostics.Debug.WriteLine($"Validating webhook signature");
                return true; // Mock validation
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error validating webhook: {ex.Message}");
                return false;
            }
        }

        #region Private Methods

        private string GetDefaultReturnUrl()
        {
            return "http://localhost:8080/payment/success";
        }

        private string GetDefaultCancelUrl()
        {
            return "http://localhost:8080/payment/cancel";
        }

        #endregion
    }

    /// <summary>
    /// Model trạng thái thanh toán
    /// </summary>
    public class PaymentStatus
    {
        public string OrderCode { get; set; }
        public string Status { get; set; } // PENDING, PAID, CANCELLED, EXPIRED
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; }
        public string Description { get; set; }
        public string TransactionId { get; set; }
    }
}
