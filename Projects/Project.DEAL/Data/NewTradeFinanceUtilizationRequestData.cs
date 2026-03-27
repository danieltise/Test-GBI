using Project.Deal.Models;

namespace Project.Deal.Data
{
    public class NewTradeFinanceUtilizationRequestData : NewUtilizationRequestModel
    {
        public NewTradeFinanceUtilizationRequestData(string department, string status, List<Models.Task>? taskList = null,
                                                    List<Comment>? commentList = null)
        {
            this.Status = status;
            this.Tasks = taskList;
            this.CUFnumber = "999999";
            this.Customer = "DEAL AUTOMATION - DO NOT USE";
            this.ProfitCustomer = "DEAL AUTOM BOOKING - DO NOT TOUCH";
            this.Amount = "1000000";
            this.Currency = "EUR";
            this.ValueDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.MaturityDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.TypeOfProduct = "Mixed Payment Letter of Credit Unconfirmed (EXP)";
            this.Buyers = new List<Dictionary<string, string>>(){
                new Dictionary<string, string>(){
                    { "BuyerName", "RELATION FOR DEAL" },
                    { "Tonnage", "0" },
                    { "SalesPrice", "0" },
                    { "SalesCurrency", "EUR" },
                    { "RepaymentInstrument", "" },
                    { "CountryOfRepayment", "" },
                    { "SalesTerms", "" },
                    { "QualityOfBuyer", "" },
                    { "Country", "" },
                    { "PortStation", "" },
                    { "Commodity", "ALUMINUM" }
                }};
            this.LetterOfCreditDetails = new Dictionary<string, string>()
            {
                { "IssuingBankName", "DEAL AUTOMATION BANK - DO NOT TOUCH" },
                { "IssuingBank1", "TGBATRIS NAME" },
                { "IssuingBank2", "TGBATRIS STREET" },
                { "IssuingBank3", "TGBATRIS TOWNCOUNTRY" },
                { "IssuingBank4", "TEST" },
                { "ApplicantName", "TEST APPLICANT" },
                { "ApplicantAddress", "TEST ADDRESS" },
                { "BeneficiaryCustomerNumber", "405857" },
                { "Supplier_BeneficiaryName", "TEST BENEFICIARY NAME" },
                { "Supplier_BeneficiaryAddress", "TEST BENEFICIARY ADDRESS" },
                { "DateOfIssue", "2024-03-13" },
                { "LimitDateOfExpiry", "2026-03-14" },
                { "PlaceOfExpiry", "EXPIRY PLACE" },
                { "PartialShipments", "NO" },
                { "ReimbursingBankNumber", "" },
                { "ReimbursingBankDetails", "" },
                { "AdviseThroughBankNumber", "" },
                { "AdviseThroughBankDetails", "" },
                { "NegativeTolerance", "1" },
                { "PositiveTolerance", "1" },
                { "MaxAmount", "50.00" },
                { "AvailableWithBankNumber", "ABANKA D.D." },
                { "AvailableWithBankDetails", "" },
                { "PresentationPeriod", "" },
                { "DeferredMixedPaymentDetails", "" },
                { "PortOfLoading_AirportOfDeparture", "" },
                { "OtherPortOfLoading_AirportOfDeparture", "" },
                { "PortOfDischarge_AirportOfDestination", "" },
                { "PlaceOfFinalDestination_PlaceOfDelivery", "" },
                { "LatestDateOfShipment", "" },
                { "ShipmentPeriod", "" },
                { "Negotiation", "" },
                { "Discounting", "" },
                { "Deferred", "" },
                { "CustomerExpiryDate", "" }
            };
            this.SubproductConfigDetails = new Dictionary<string, string>()
            {
                { "IsStandbyLCOption", "true"},
                { "IsSilentConfirmationOption", "false"},
                { "SilentConfirmationDate", ""}
            };
            this.DepartmentCode = department;
            this.PaymentAccountNo = "0709899327";
            this.CollateralAccountNo = "";
            this.SpecialCollaterals = new List<Dictionary<string, string>>()
                                    { new Dictionary<string, string>() { { "Label", "PLEDGE ON GOODS" } } };
            this.SpecialCollateralExplanation = "test explanation for special collateral";
            this.AgreementAvailable = true;
            this.AgreementAmount = "200000";
            this.AgreementCurrency = "TRY";
            this.RegistryCode = "REG169854740";
            this.Explanation = "test automation";
            this.Comments = commentList;
            this.DocumentaryCreditNo = "";
            this.Operation = "O";
            this.T24Id = "TF9999999999";
        }
    }
}