using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public class GBIDirectPaymentModelBuilder
    {
        public static GBIDirectPaymentModel BuildGBIDirectOTPaymentDataTDDAlert()
        {
            //18. Outgoing-Transactions without explanation - TDD alert will be triggered by this request, using PaymentDetails
            //32. Outgoing transaction to a risky counterparty - TDD alert will be triggered by this request, using BeneficiaryBank
            return new GBIDirectPaymentModel
            {
                DebitAccountNumber = "0709896859",
                DebitAmount = "0.1",
                PaymentDetails = "YOUR",
                IntermediaryBank = "EEEEEEEE",
                BeneficiaryCustomerName = "JHOE DOE",
                BeneficiaryBank = "RKBZCHZZ",
                BeneficiaryAccountNumber = "19518601",
                BenOurCharges = "SHA",
                Reference = "",
                POMID = ""
            };
        }

        public static GBIDirectPaymentModel BuildGBIDirectACPaymentDataTDDAlert()
        {
            //18. Outgoing-Transactions without explanation - TDD alert will be triggered by this request, using PaymentDetails
            return new GBIDirectPaymentModel
            {
                DebitAccountNumber = "0709896859",
                CreditAccountNumber = "0709937776",
                DebitCurrency = "EUR",
                DebitAmount = "0.1",
                PaymentDetails = "YOUR",
                Reference = "",
                POMID = ""
            };
        }

        public static GBIDirectPaymentModel BuildGBIDirectSEPAPaymentDataTDDAlert()
        {
            //18. Outgoing-Transactions without explanation - TDD alert will be triggered by this request, using PaymentDetails
            return new GBIDirectPaymentModel
            {
                DebitAccountNumber = "0709896859",
                DebitAmount = "0.1",
                BeneficiaryAccountNumber = "NL50ABNA0431037590",
                BeneficiaryCustomerName = "JHOE DOE",
                PaymentDetails = "YOUR",
                Reference = "",
                POMID = ""
            };
        }

        public static GBIDirectPaymentModel BuildGBIDirectOTPaymentDataIBAlert()
        {
            //1. GBIDirect Threshold Excess - IB alert will be trigerred by this request
            return new GBIDirectPaymentModel
            {
                DebitAccountNumber = "0709898029",
                DebitAmount = "1001.0",
                PaymentDetails = "DETAILS",
                IntermediaryBank = "",
                CreditAccountNumber = "0709938446",
                DebitCurrency = "EUR",
                BeneficiaryCustomerName = "TVZCZM SZRRZU",
                BeneficiaryBank = "ABNASG2A",
                BeneficiaryAccountNumber = "19002601",
                BenOurCharges = "OUR",
                Reference = DateTime.Now.ToString("ddMMyyHHmmss"),
                POMID = ""
            };
        }

        public static GBIDirectPaymentModel BuildGBIDirectOTPaymentDataRestrictedBankAlert()
        {
            //30. Restricted bank BIC-IB - alert will be trigerred by this request
            return new GBIDirectPaymentModel
            {
                DebitAccountNumber = "0709896859",
                DebitAmount = "0.1",
                PaymentDetails = "DETAILS",
                IntermediaryBank = "",
                CreditAccountNumber = "0709938446",
                DebitCurrency = "EUR",
                BeneficiaryCustomerName = "TVZCZM SZRRZU",
                BeneficiaryBank = "CRESGIGIXXX",
                BeneficiaryAccountNumber = "19002601",
                BenOurCharges = "OUR",
                Reference = DateTime.Now.ToString("ddMMyyHHmmss"),
                POMID = ""
            };
        }
    }
}
