namespace Project.MORe.Models
{
    public class ApplicationListDetails
    {
        public string AppId { get; set; } = null!;

        public string Type { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string OnBoardingStatus { get; set; } = null!;

        public string ExitStatus { get; set; } = null!;

        public string CreationDate { get; set; } = null!;

        public string LastUpdated { get; set; } = null!;

        public string LastUpdatedBy { get; set; } = null!;

        public string Action { get; set; } = null!;

        public static string ExistingSingleTaxId { get; set; } = null!;

        public static string ExistingMainConjointTaxId { get; set; } = null!;

        public static string ExistingSecondConjointTaxId { get; set; } = null!;

        public static string ExistingChildTaxId { get; set; } = null!;

        public static string ExistingEmpoweredOneTaxId { get; set; } = null!;

        public static string ExistingEmpoweredTwoTaxId { get; set; } = null!;

        public static string ExistingEmpoweredTaxId { get; set; } = null!;

        public static string ExistingPOATaxId { get; set; } = null!;
    }
}
