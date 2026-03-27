using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Models
{
    public class MT101PaymentModel
    {
        public string? SenderReference { get; set; }
        public string? SenderBICCode { get; set; }
        public string? DebitValueDate { get; set; }
        public string? DebitAccountNumber { get; set; }
        public string? DebitCustomerName { get; set; }
        public string? DebitCustomerAddress { get; set; }
        public string? CreditCCY { get; set; }
        public string? CreditAmount { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public string? BeneficiaryBank { get; set; }
        public string? BeneficiaryAddress { get; set; }
        public string? IntermediaryBank { get; set; }
        public string? PaymentDetails { get; set; }
        public string? ChargeCode { get; set; }
        public string? CommissionAccountNumber { get; set; }
        public string? TreasuryRate { get; set; }
        public string? InstructionCode { get; set; }
        public string? TransactionReference { get; set; }
        public string? OriginalOrderedCCY { get; set; }
        public string? OriginalOrderedAmount { get; set; }
        public string? POMID { get; set; }
    }
}
