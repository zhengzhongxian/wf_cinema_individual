using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WF_CinemaSummer2025.OModels.PayOs;

namespace WF_CinemaSummer2025.Services
{
    public class MockPayOSService : PayOSService
    {
        public new async Task<PayOSPaymentResponse> CreatePaymentLinkAsync(PaymentData request)
        {

            await Task.Delay(1000);


            return new PayOSPaymentResponse
            {
                code = "00",
                desc = "Success",
                data = new CreatePaymentResult
                {
                    bin = "970415",
                    accountNumber = "113366668888",
                    amount = request.amount,
                    description = request.description,
                    orderCode = request.orderCode,
                    currency = "VND",
                    paymentLinkId = Guid.NewGuid().ToString(),
                    status = "PENDING",
                    expiredAt = request.expiredAt,
                    checkoutUrl = "https://pay.payos.vn/web/mock-checkout",
                    qrCode = "https://img.vietqr.io/image/970415-113366668888-compact.jpg?amount=" + request.amount
                }
            };
        }

        public new async Task<PayOSPaymentResponse> CheckPaymentStatusAsync(string orderCode)
        {

            await Task.Delay(500);


            var random = new Random();
            var isPaid = random.Next(1, 10) > 7;

            if (!long.TryParse(orderCode, out long orderCodeLong))
            {
                orderCodeLong = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }

            return new PayOSPaymentResponse
            {
                code = "00",
                desc = "Success",
                data = new CreatePaymentResult
                {
                    bin = "970415",
                    accountNumber = "113366668888",
                    amount = 0,
                    description = "Payment status check",
                    orderCode = orderCodeLong,
                    currency = "VND",
                    paymentLinkId = Guid.NewGuid().ToString(),
                    status = isPaid ? "PAID" : "PENDING",
                    expiredAt = null,
                    checkoutUrl = "",
                    qrCode = ""
                }
            };
        }
    }
}
