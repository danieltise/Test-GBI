using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public class AFASPaymentModelBuilder
    {
        public static List<AFASPaymentModel> BuildAFASPaymentDataTDDAlert()
        {
            //32. Outgoing transaction to a risky counterparty - TDD alert will be triggered by this request
            return new List<AFASPaymentModel>() { new AFASPaymentModel
                {
                    Creditor_ID = "uwv1",
                    Creditor_name = "QWERTYU",
                    Invoicenr_Supplier = "ERDWGA0053123",
                    Invoicenr_GBI = "20001322",
                    Currency = "EUR",
                    Amount_Currency = "3.15",
                    Amount_EUR = "",
                    Bank_account = "94017-33396",
                    Payment_Order_ID = "414",
                    Payment_Order_Seqnr = "2",
                    Preferred_Processing_Date = "2023-01-17T00:00:00Z",
                    Invoice_Reference = "",
                    Payment_Reference = "",
                    Created_By = "2020-08-06T10:52:58Z",
                    Bank_Name = "",
                    Bank_Affiliate = "",
                    Bank_Address = "",
                    Bank_Domicile = "",
                    SWIFT = "RKBZCHZZ",
                    ABA = "",
                    IBAN = "",
                    Bankaccount_GBI = "EUR11903",
                    Deviating_Name = "QWERTYUIOP",
                    POMID = "",
                    Payment_Batch = "",
                }
            };
        }
    }
}
