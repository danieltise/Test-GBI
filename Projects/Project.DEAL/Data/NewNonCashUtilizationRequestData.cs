using Project.Deal.Models;

namespace Project.Deal.Data
{
    public class NewNonCashUtilizationRequestData : NewUtilizationRequestModel
    {
        public NewNonCashUtilizationRequestData(string department, string status, List<Models.Task>? taskList = null,
                                                List<Comment>? commentList = null)
        {
            this.TransactionType = "2";
            this.Status = status;
            this.Tasks = taskList;
            this.CUFnumber = "999999";
            this.Customer = "DEAL AUTOMATION - DO NOT USE";
            this.Amount = "1000000";
            this.Currency = "EUR";
            this.ValueDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.MaturityDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            this.TypeOfProduct = "Stand-by L/Cs";
            this.LineCode = "405857.28122";
            this.ChargeCode = "0 - N/A";
            this.Suppliers = new List<Dictionary<string, string>>(){
                new Dictionary<string, string>(){
                    { "SupplierName", "DEAL RELATION" },
                    { "Tonnage", "0" },
                    { "BuyPrice", "0" },
                    { "BuyingCurrency", "EUR" },
                    { "BuyingTerms", "" },
                    { "Country", "ROMANIA" },
                    { "PortStation", "ANY PORT IN ROMANIA" },
                    { "Commodity", "" }
                }};
            this.NonCashInformation = new Dictionary<string, string>()
            {
                { "ReceiverBank", "ABANKA D.D." },
                { "SequenceOfTotal", "200" },
                { "FormOfDocumentaryCredit", "IRREVOCABLE" },
                { "DateOfIssue", "2021-10-21" },
                { "ApplicableRules", "OTHR" },
                { "DateOfExpiry", "2022-10-21" },
                { "PlaceOfExpiry", "ROMANIA" },
                { "AvailableWithBank", "CREDIT SUISSE GIBRALTAR" },
                { "AvailableByPaymentTerm", "Payment" },
                { "SupplierAddress", "Romania" },
                { "Tolerance", "1"},
                { "NegativeTolerance", "1"},
                { "DeferredPaymentDetails", ""},
                { "PartialShipment", ""},
                { "Transshipment", ""},
                { "LatestDateOfShipment", "2014-12-31"},
                { "DescriptionOfGoods", ""},
                { "DocumentsRequired", ""},
                { "AdditionalConditions", ""},
                { "Charges", ""},
                { "PeriodForPresentationInDays", ""},
                { "InstructionsToTheBank", ""},
                { "ConfirmationPartyBank", ""},
                { "ReimbursingBank", ""},
                { "AdviseThroughBank", ""}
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
        }
    }
}