using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{

    public class MT101PaymentModelBuilder
    {
        public static MT101PaymentModel BuildMT101OTPaymentDataTDDAlert()
        {
            //25. Outgoing TDD - Value date is NOT today. If it should be today, please return to PS
            //24. MT101 payment instruction needs your approval
            return new MT101PaymentModel
            {
                SenderReference = "",
                SenderBICCode = "BC1232345XX",
                DebitValueDate = DateTime.Now.ToString("yyyy-MM-dd"),
                DebitAccountNumber = "0709928602",
                DebitCustomerName = "JHON DOE",
                DebitCustomerAddress = "",
                CreditCCY = "EUR",
                CreditAmount = "0.27",
                BeneficiaryName = "CAVUSOGLU MAH 34870 TURKEY TR",
                BeneficiaryAccountNumber = "51000720",
                BeneficiaryBank = "TESTESXX",
                BeneficiaryAddress = "",
                IntermediaryBank = "ICBKTRISBAK",
                PaymentDetails = "PAYMENT FOR TESTING",
                ChargeCode = "OUR",
                CommissionAccountNumber = "",
                TreasuryRate = "0",
                InstructionCode = "",
                TransactionReference = "",
                OriginalOrderedCCY = "",
                OriginalOrderedAmount = "0.1",
                POMID = ""
            };
        }
        public static MT101PaymentModel BuildMT101ACPaymentDataTDDAlert()
        {
            //25. Outgoing TDD - Value date is NOT today. If it should be today, please return to PS
            //24. MT101 payment instruction needs your approval
            return new MT101PaymentModel
            {
                SenderReference = "",
                SenderBICCode = "BC1232345XX",
                DebitValueDate = DateTime.Now.ToString("yyyy-MM-dd"),
                DebitAccountNumber = "0709928602",
                DebitCustomerName = "JHON DOE",
                DebitCustomerAddress = "",
                CreditCCY = "EUR",
                CreditAmount = "0.26",
                BeneficiaryName = "",
                BeneficiaryAccountNumber = "0709895852",
                BeneficiaryBank = "",
                BeneficiaryAddress = "",
                IntermediaryBank = "",
                PaymentDetails = "PAYMENT FOR TESTING",
                ChargeCode = "",
                CommissionAccountNumber = "0709928602",
                TreasuryRate = "0",
                InstructionCode = "",
                TransactionReference = "",
                OriginalOrderedCCY = "",
                OriginalOrderedAmount = "0.1",
                POMID = ""
            };
        }
        public static MT101PaymentModel BuildMT101SEPAPaymentDataTDDAlert()
        {
            //25. Outgoing TDD - Value date is NOT today. If it should be today, please return to PS
            //24. MT101 payment instruction needs your approval
            return new MT101PaymentModel
            {
                SenderReference = "",
                SenderBICCode = "BC1232345XX",
                DebitValueDate = DateTime.Now.ToString("yyyy-MM-dd"),
                DebitAccountNumber = "0709928602",
                DebitCustomerName = "JHON DOE",
                DebitCustomerAddress = "",
                CreditCCY = "EUR",
                CreditAmount = "0.25",
                BeneficiaryName = "CAVUSOGLU MAH 34870 TURKEY TR",
                BeneficiaryAccountNumber = "NL38UGBI8263380855",
                BeneficiaryBank = "UGBINL2AXXX",
                BeneficiaryAddress = "",
                IntermediaryBank = "",
                PaymentDetails = "PAYMENT FOR TESTING",
                ChargeCode = "",
                CommissionAccountNumber = "0709928602",
                TreasuryRate = "0",
                InstructionCode = "",
                TransactionReference = "",
                OriginalOrderedCCY = "",
                OriginalOrderedAmount = "0.1",
                POMID = ""
            };
        }
    }
}
