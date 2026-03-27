using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Data
{
    public class AFASPaymentDataInDashboard
    {
        public string PaymentBATCH { get; set; }

        public AFASPaymentDataInDashboard (string paymentBatch = "")
        {
            this.PaymentBATCH = paymentBatch;
        }
    }
}
