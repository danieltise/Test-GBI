using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public class IncomingPaymentDataInDashboard
    {
        public string T24ID { get; set; }
        public string Status { get; set; }

        public IncomingPaymentDataInDashboard(string t24id="", string status="")
        {
            T24ID = t24id;
            Status = status;
        }
    }
}
