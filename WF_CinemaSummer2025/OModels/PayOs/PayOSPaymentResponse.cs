using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_CinemaSummer2025.OModels.PayOs
{
    public class PayOSPaymentResponse
    {
        public string code { get; set; }
        public string desc { get; set; }
        public CreatePaymentResult data { get; set; }
    }
}
