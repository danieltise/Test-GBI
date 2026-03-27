namespace Project.Deal.Models
{
    public class ExistingUtilizationRequestModel
    {
        public string? TransactionType { get; set; }
        public string? CUFnumber { get; set; }
        public string? Customer { get; set; }
        public string? Residence { get; set; }
        public string? Industry { get; set; }
        public string? CustomerRecentRating { get; set; }
        public string? CustomerRatingDate { get; set; }
        public string? LiabilityCustomer { get; set; }
        public string? LiabCustomerRecentRating { get; set; }
        public string? LiabCustomerRatingDate { get; set; }
        public string? LoanAmount { get; set; }
        public string? Currency { get; set; }
        public string? ValueDate { get; set; }
        public string? MaturityDate { get; set; }
        public string? Tenor { get; set; }
        public string? TypeOfProduct { get; set; }
        public string? TRMcategory { get; set; }
        public string? InterestRate { get; set; }
        public bool HasSpecialCollateral { get; set; }
        public string[]? SpecialCollaterals { get; set; }
        public bool IsAgreementAvailable { get; set; }
        public string? AgreementAmount { get; set; }
        public string? AgreementCurrency { get; set; }
        public bool HasExplanation { get; set; }
        public string? Explanation { get; set; }
        public bool IsAddendumAvailable { get; set; }
        public bool HasInformation { get; set; }
        public string? Information { get; set; }
    }
}
