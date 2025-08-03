using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WF_CinemaSummer2025.Services.PayOSService;

namespace WF_CinemaSummer2025.OModels.PayOs
{
    public class PaymentData
    {
        public long orderCode { get; set; }
        public int amount { get; set; }
        public string description { get; set; }
        public List<ItemData> items { get; set; }
        public string cancelUrl { get; set; }
        public string returnUrl { get; set; }
        public string signature { get; set; }
        public string buyerName { get; set; }
        public string buyerEmail { get; set; }
        public string buyerPhone { get; set; }
        public string buyerAddress { get; set; }
        public long? expiredAt { get; set; }
    }
}
