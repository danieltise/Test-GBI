using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public class OutgoingPaymentDataInDashboard
    {
        public string PomID { get; set; }
        public string Status { get; set; }

        public OutgoingPaymentDataInDashboard(string pomID="", string status="")
        {
            PomID = pomID;
            Status = status;
        }
    }
}
