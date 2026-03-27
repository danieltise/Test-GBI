using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Models
{
    public class GBIDirectPaymentModel
    {
        public string? DebitAccountNumber { get; set; }
        public string? CreditAccountNumber { get; set; }
        public string? DebitAmount { get; set; }
        public string? DebitCurrency { get; set; }
        public string? DebitValueDate { get; set; }
        public string? CreditValueDate {get;set;}
        public string? PaymentDetails { get; set; }
        public string? IntermediaryBank { get; set; }
        public string? BeneficiaryCustomerName { get; set; }
        public string? BeneficiaryBank { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public string? BenOurCharges { get; set; }
        public string? Reference { get; set; }
        public string? POMID { get; set; }
    }
}
