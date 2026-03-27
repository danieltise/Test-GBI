namespace Project.Deal.Models
{
    public class NewUtilizationRequestModel
    {
        public string? TransactionType { get; set; }
        public string? Status { get; set; }
        public List<Task>? Tasks { get; set; }
        public string? CUFnumber { get; set; }
        public string? Customer { get; set; }
        public string? ProfitCustomer { get; set; }
        public string? Amount { get; set; }
        public string? Currency { get; set; }
        public string? ValueDate { get; set; }
        public string? MaturityDate { get; set; }
        public string? TypeOfProduct { get; set; }
        public string? LineCode { get; set; }
        public string? ChargeCode { get; set; }
        public Dictionary<string, string>? InterestRateDetails { get; set; }
        public List<Dictionary<string, string>>? Suppliers { get; set; }
        public List<Dictionary<string, string>>? Buyers { get; set; }
        public Dictionary<string, string>? NonCashInformation { get; set; }
        public Dictionary<string, string>? LetterOfCreditDetails { get; set; }
        public Dictionary<string, string>? SubproductConfigDetails { get; set; }
        public string? DocumentaryCreditNo { get; set; }
        public string? Operation { get; set; }
        public string? T24Id { get; set; }
        public string? DepartmentCode { get; set; }
        public string? PaymentAccountNo { get; set; }
        public string? CollateralAccountNo { get; set; }
        public List<Dictionary<string, string>>? SpecialCollaterals { get; set; }
        public string? SpecialCollateralExplanation { get; set; }
        public bool AgreementAvailable { get; set; }
        public string? AgreementAmount { get; set; }
        public string? AgreementCurrency { get; set; }
        public string? RegistryCode { get; set; }
        public string? Explanation { get; set; }
        public bool AddendumAvailable { get; set; }
        public string? AddendumInformation { get; set; }
        public List<Comment>? Comments { get; set; }
    }

    public class Task
    {
        public string Department { get; set; }
        public string TaskStatus { get; set; }
        public string? Assignee { get; set; }
        public string? InputtedBy { get; set; }
        public Task(string department, string taskStatus, string assignee, string? inputtedBy)
        {
            Department = department;
            TaskStatus = taskStatus;
            Assignee = assignee;
            InputtedBy = inputtedBy;
        }
        public Task(string department, string taskStatus, string assignee)
        {
            Department = department;
            TaskStatus = taskStatus;
            Assignee = assignee;
        }

        public Task(string department, string taskStatus)
        {
            Department = department;
            TaskStatus = taskStatus;
        }
    }

    public class Comment
    {
        public string CommentText { get; set; }
        public List<string> DepartmentList { get; set; }

        public Comment(string commentText, List<string> departmentList)
        {
            CommentText = commentText;
            DepartmentList = departmentList;
        }
    }
}
