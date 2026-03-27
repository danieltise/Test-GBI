namespace Project.Deal.Data
{
    public class DeleteUtilizationRequestData
    {
        public string CUFNumber { get; set; }

        public string CustomerReference { get; set; }

        public DeleteUtilizationRequestData(string cufNumber = Constants.CUF_NUMBER, 
                                            string customerReference = Constants.CUSTOMER_REFERENCE)
        {
            CUFNumber = cufNumber;
            CustomerReference = customerReference;
        }
    }
}
