namespace Project.Deal
{
    public class Constants
    {
        public const string TST_ENVIRONMENT = "https://gin-tst.outsystemsenterprise.com/CentralDashboard/Login";
        public const string CUSTOMER_REFERENCE = "405857";
        public const string AUTOMATIC_BOOK_CUSTOMER_REFERENCE = "432063";
        public const string LINE_CODE = "405857";
        public const string AUTOMATIC_BOOK_LINE_CODE = "432063";
        public const string CUSTOMER_MNEMONIC = "CLM405857";
        public const string CUSTOMER_NAME = "DEAL AUTOMATION - DO NOT USE";
        public const string AUTOMATIC_BOOK_CUSTOMER_NAME = "DEAL AUTOM BOOKING - DO NOT TOUCH";
        public const string CUSTOMER_NAME_IN_BO_GRID = "DEAL AUTOMATIO...";
        public const string CUSTOMER_NAME_IN_FO_GRID = "DEAL AUTOMATION - DO NOT USE";
        public const string CUF_NUMBER = "999999";
        public const string AUTOMATIC_BOOK_CUF_NUMBER = "2000";
        /* the cloned CUF number may require update based
           on the latest CUF existing in database (TST environment) */
        public const string CLONED_CUF_NUMBER = "1000000";
        public const string AMENDED_CUF_NUMBER = "999999.1";
        public const string AMOUNT = "1000000";
        public const string CLONED_AMOUNT = "5000000";
        public const string CLONED_AMOUNT_IN_FO_GRID = "5,000,000.00";
        public const string CURRENCY = "EUR";
        public const string CLONED_CURRENCY = "EUR";
        public const string CASH_LOAN_TYPE = "Working Capital Loans";
        public const string NONCASH_LOAN_TYPE = "Stand-by L/Cs";
        public const string GMS_USER = "DealGMS";
        public const string TF1_USER = "DealTF1";
        public const string TF2_USER = "DealTF2";
        public const string TF3_USER = "DealTF3";
        public const string CLS_USER = "DealCLS";
        public const string CL_USER = "DealCL";
        public const string ISF_USER = "DealISF";
        public const string SHF_USER = "DealSHF";
        public const string CM_USER = "DealCM";
        public const string CCB_USER = "DealCCB";
        public const string BSS_USER = "DealBSS";
        public const string CCD_USER = "DealCCD";
        public const string CFI_USER = "DealCFI";
        public const string CS_USER = "DealCS";
        public const string CS_AUTHORIZER = "DealCS_Auth";
        public const string CS_INPUTTER = "DealCS_Input";
        public const string TFS_USER = "DealTFS";
        public const string TFS_AUTHORIZER = "DealTFS_Auth";
        public const string TFS_INPUTTER = "DealTFS_Input";
        public const string TCFMO_USER = "DealTCFMO";
        public const string TCFMO_AUTHORIZER = "DealTCFMO_Auth";
        public const string TCFMO_INPUTTER = "DealTCFMO_Input";
        public const string USER_PASSWORD = "Testing123!";
        public const string CCD_DEP_IN_GRID = "CCD";
        public const string CFI_DEP_IN_GRID = "CFI";
        public const string CS_DEP_IN_GRID = "CS";
        public const string BSS_DEP_IN_GRID = "BSS";
        public const string TFS_DEP_IN_GRID = "TFS";
        public const string CCD_DEP_IN_POPUP = "Corporate Credit Department (CCD)";
        public const string CFI_DEP_IN_POPUP = "Credit FI and Sovereign (CFI)";
        public const string CS_DEP_IN_POPUP = "Credit Services (CS)";
        public const string BSS_DEP_IN_POPUP = "Business Support Services (BSS)";
        public const string TFS_DEP_IN_POPUP = "Trade Finance Services (TFS)";
        public const string DETAILS_RESIDENCE = "TURKEY";
        public const string DETAILS_NATIONALITY = "NETHERLANDS";
        public const string DETAILS_INDUSTRY = "1047 - HOLDING COMPANY";
        public const string DETAILS_LIABILITY_CUSTOMER = "405857 - DEAL AUTOMATION - DO NOT USE";
        public const string DETAILS_AMOUNT = "1,000,000.00";
        public const string DETAILS_TENOR = "0";
        public const string DETAILS_CASH_TYPE_OF_LOAN = "Working Capital Loans";
        public const string DETAILS_NONCASH_TYPE_OF_LOAN = "Stand-by L/Cs";
        public const string DETAILS_TRADEFINANCE_TYPE_OF_LOAN = "Mixed Payment Letter of Credit Unconfirmed (EXP)";
        public const string DETAILS_CASH_LINE_CODE = "405857.27463";
        public const string DETAILS_NONCASH_LINE_CODE = "405857.28122";
        public const string DETAILS_RECEIVER = "ABANSI2X - ABANKA D.D.";
        public const string DETAILS_AVAILABLE_WITH= "ABANSI2X - ABANKA D.D.";
        public const string DETAILS_ISSUING_BANK = "DEALRO2L - DEAL AUTOMATION BANK - DO NOT TOUCH";
        public const string DETAILS_APPLICANT = "TEST APPLICANT TEST ADDRESS";
        public const string DETAILS_PROFIT_CUSTOMER = "432063 - DEAL AUTOM BOOKING - DO NOT TOUCH"; 
        public const string DETAILS_PLACE_OF_EXPIRY = "EXPIRY PLACE"; 
        public const string DETAILS_FORM_OF_DOCUMENTARY_CREDIT = "IRREVOCABLE";
        public const string DETAILS_SUPPLIER = "DEAL RELATION";
        public const string DETAILS_BUYER = "RELATION FOR DEAL";
        public const string SOLD_AMOUNT = "50000";
        public const string DETAILS_DEPARTMENT = "127 - Trade and Commodity Finance 1";
        public const string DETAILS_SPECIAL_COLLATERAL = "PLEDGE ON GOODS";
        public const string DETAILS_TRANSACTION_COMPLETES = "with Payment Instruction";
        public const string DETAILS_AGREEMENT_AVAILABLE = "Yes";
        public const string DETAILS_AGREEMENT_AMOUNT = "200,000.00";
        public const string DETAILS_AGREEMENT_CURRENCY = "TRY";
        public const string DETAILS_REGISTRY_CODE = "REG169854740";
        public const string AUTOMATIC_BOOK_DETAILS_REGISTRY_CODE = "REG2100896791";
        public const string DETAILS_AGREEMENT_EXPLANATION = "test automation";
        public const string DETAILS_ADDENDUM_AVAILABLE = "No";
        public const string DETAILS_INFORMATION = "no info here";
        public const string AMENDMENT_REASON_IN_GRID = "Initial booking";
        public static string[] INTEREST_RESET_FREQUENCY = new string[]
        {
            "Overnight",
            "Monthly",
            "Quarterly",
            "Semi-Annually",
            "Annualy",
            "At Creditor Discretion"
        };
        public const string INTEREST_RATE = "1.99";
        public const string INCREASE_AMOUNT = "1,000.00";
        public const string AMENDMENT_LOAN_INCREASE = "Loan Increase";
        public const string CASH_UTILIZATION = "cash";
        public const string NONCASH_UTILIZATION = "non-cash";
        public const string TRADEFINANCE_UTILIZATION = "trade finance";
        public const string AUTOMATIC_BOOK_DRAWDOWNACCOUNTNO = "5000138309";
        public const string AUTOMATIC_BOOK_PRIMARYCOLLATERALCODE = "101";
        public const string DEAL_APPLICATION = "DEAL";
        public const string NONCASH_BANK = "HBUKGB4B";
    }
}