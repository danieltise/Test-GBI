using Project.Deal.Models;

namespace Project.Deal.Data
{
    public class ExistingUtilizationRequestData : ExistingUtilizationRequestModel
    {
        public ExistingUtilizationRequestData()
        {
            this.TransactionType = "0";
            this.CUFnumber = "999999";
            this.Customer = "DEAL AUTOMATION - DO NOT USE";
            this.Residence = "";
            this.Industry = "";
            this.CustomerRecentRating = "";
            this.CustomerRatingDate = "";
            this.LiabilityCustomer = "";
            this.LiabCustomerRecentRating = "";
            this.LiabCustomerRatingDate = "";
            this.LoanAmount = "1,000,000.00";
            this.Currency = "EUR";
            this.ValueDate = "";
            this.MaturityDate = "";
            this.Tenor = "";
            this.TypeOfProduct = "Working Capital Loans";
            this.TRMcategory = "";
            this.InterestRate = Constants.INTEREST_RATE;
            this.HasSpecialCollateral = false;
            this.SpecialCollaterals = null;
            this.IsAgreementAvailable = true;
            this.AgreementAmount = null;
            this.AgreementCurrency = null;
            this.HasExplanation = false;
            this.Explanation = null;
            this.IsAddendumAvailable = true;
            this.HasInformation = false;
            this.Information = null;
        }
    }
}
