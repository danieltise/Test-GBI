using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Models
{
    public class AFASPaymentModel
    {
        public string? Creditor_ID { get; set; }
        public string? Creditor_name { get; set; }
        public string? Invoicenr_Supplier { get; set; }
        public string? Invoicenr_GBI { get; set; }
        public string? Currency { get; set; }
        public string? Amount_Currency { get; set; }
        public string? Amount_EUR { get; set; }
        public string? Bank_account { get; set; }
        public string? Payment_Order_ID { get; set; }
        public string? Payment_Order_Seqnr { get; set; }
        public string? Preferred_Processing_Date { get; set; }
        public string? Invoice_Reference { get; set; }
        public string? Payment_Reference { get; set; }
        public string? Created_By { get; set; }
        public string? Bank_Name { get; set; }
        public string? Bank_Affiliate { get; set; }
        public string? Bank_Address { get; set; }
        public string? Bank_Domicile { get; set; }
        public string? SWIFT { get; set; }
        public string? ABA { get; set; }
        public string? IBAN { get; set; }
        public string? Bankaccount_GBI { get; set; }
        public string? Deviating_Name { get; set; }
        public string? POMID { get; set; }
        public string? Payment_Batch { get; set; }
    }
}
