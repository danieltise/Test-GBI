using Project.Deal.Models;

namespace Project.Deal.Data
{
    public class NewCashUtilizationRequestDataForAutomaticBooking : NewUtilizationRequestModel
    {
        public NewCashUtilizationRequestDataForAutomaticBooking(string department, string status, List<Models.Task>? taskList = null,
                                                                List<Comment>? commentList = null)
        {
            this.TransactionType = "1";
            this.Status = status;
            this.Tasks = taskList;
            this.CUFnumber = "999999";
            this.Customer = "DEAL AUTOM BOOKING - DO NOT TOUCH";
            this.Amount = "1000000";
            this.Currency = "EUR";
            this.ValueDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.MaturityDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.TypeOfProduct = "Working Capital Loans";
            this.LineCode = "432063.27463";
            this.ChargeCode = "0 - N/A";
            this.InterestRateDetails = new Dictionary<string, string>()
            {
                { "InterestRateType", "Fixed" },
                { "ReferenceRate", "EURIBOR" },
                { "ReferenceTerm", "Overnight" },
                { "Spread", "" },
                { "Rate", "1.99" },
                { "PrinciplePaymentFrequency", "4 Months" },
                { "InterestPaymentFrequency", "Quarterly" },
                { "InterestResetFrequency", "Monthly" },
                { "Other", "" }
            };
            this.DepartmentCode = department;
            this.PaymentAccountNo = "5000138309";
            this.CollateralAccountNo = "";
            this.SpecialCollaterals = new List<Dictionary<string, string>>()
                                    { new Dictionary<string, string>() { { "Label", "PLEDGE ON GOODS" } } };
            this.SpecialCollateralExplanation = "test explanation for special collateral";
            this.AgreementAvailable = true;
            this.AgreementAmount = "200000";
            this.AgreementCurrency = "TRY";
            this.RegistryCode = "REG2100896791";
            this.Explanation = "test automation";
            this.AddendumAvailable = false;
            this.AddendumInformation = "no info here";
            this.Comments = commentList;
        }
    }
}