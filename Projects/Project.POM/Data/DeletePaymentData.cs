using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Data
{
    public class DeletePaymentData
    {
        public string POMID { get; set; }
        public string T24ID { get; set; }
        public bool DeleteAllPayments { get; set; }
        public bool DeleteFromT24 { get; set; }

        public DeletePaymentData (string t24ID = "", bool deleteAllPayments = false, string pomID = "", bool deleteFromT24 = false)
        {
            POMID = pomID;
            T24ID = t24ID;
            DeleteAllPayments = deleteAllPayments;
            DeleteFromT24 = deleteFromT24;
        }
    }
}
