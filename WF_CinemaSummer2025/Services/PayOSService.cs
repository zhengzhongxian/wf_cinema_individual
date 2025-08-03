using Newtonsoft.Json;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WF_CinemaSummer2025.Helpers;
using WF_CinemaSummer2025.OModels.PayOs;

namespace WF_CinemaSummer2025.Services
{
    public class PayOSService
    {
        private readonly string clientId;
        private readonly string apiKey;
        private readonly string checksumKey;
        private readonly string baseUrl;
        private readonly HttpClient httpClient;

        public PayOSService()
        {
            // Load configuration from app.config
            clientId = ConfigurationHelper.PayOSClientId;
            apiKey = ConfigurationHelper.PayOSApiKey;
            checksumKey = ConfigurationHelper.PayOSChecksumKey;
            baseUrl = ConfigurationHelper.PayOSBaseUrl;

            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(baseUrl);
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Add("x-client-id", clientId);
            httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }


        public async Task<PayOSPaymentResponse> CreatePaymentLinkAsync(PaymentData request)
        {
            try
            {

                var signature = CreatePaymentSignature(request);
                request.signature = signature;

                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("/v2/payment-requests", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<PayOSPaymentResponse>(responseContent);
            }
            catch (Exception ex)
            {
                return new PayOSPaymentResponse
                {
                    code = "500",
                    desc = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<PayOSPaymentResponse> CheckPaymentStatusAsync(string orderCode)
        {
            try
            {
                var response = await httpClient.GetAsync($"/v2/payment-requests/{orderCode}");
                var responseContent = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<PayOSPaymentResponse>(responseContent);
            }
            catch (Exception ex)
            {
                return new PayOSPaymentResponse
                {
                    code = "500",
                    desc = $"Error: {ex.Message}"
                };
            }
        }

        private string CreatePaymentSignature(PaymentData paymentData)
        {

            var signatureString = $"amount={paymentData.amount}&cancelUrl={paymentData.cancelUrl}&description={paymentData.description}&orderCode={paymentData.orderCode}&returnUrl={paymentData.returnUrl}";

            var keyBytes = Encoding.UTF8.GetBytes(checksumKey);
            var dataBytes = Encoding.UTF8.GetBytes(signatureString);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }



        public Bitmap GenerateQRCode(string qrData)
        {
            try
            {
                using (var qrGenerator = new QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                    using (var qrCode = new QRCode(qrCodeData))
                    {
                        return qrCode.GetGraphic(20);
                    }
                }
            }
            catch
            {

                var placeholder = new Bitmap(200, 200);
                using (var g = Graphics.FromImage(placeholder))
                {
                    g.Clear(Color.White);
                    g.DrawString("QR Code\nError", new Font("Arial", 12), Brushes.Black, 50, 80);
                }
                return placeholder;
            }
        }

        public void Dispose()
        {
            httpClient?.Dispose();
        }
    }
}
