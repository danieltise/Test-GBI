namespace Garanti.Automation.Project.MORe.Models
{
    public class ApplicationListDetails
    {
        public string AppId { get; set; }

        public string Type { get; set; }        

        public string Name { get; set; }        

        public string OnBoardingStatus { get; set; }

        public string ExitStatus { get; set; }

        public string CreationDate { get; set; }        

        public string LastUpdated { get; set; }        

        public string LastUpdatedBy { get; set; }

        public string Action { get; set; }

        public static string ExistingSingleTaxId { get; set; }

        public static string ExistingMainConjointTaxId { get; set; }

        public static string ExistingSecondConjointTaxId { get; set; }

        public static string ExistingChildTaxId { get; set; }

        public static string ExistingEmpoweredOneTaxId { get; set; }

        public static string ExistingEmpoweredTwoTaxId { get; set; }

        public static string ExistingEmpoweredTaxId { get; set; }

        public static string ExistingPOATaxId { get; set; }
    }
}
