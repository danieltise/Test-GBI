using System.Collections.Generic;
using Project.POM.Enums;

namespace Project.POM
{
    public class Constants
    {
        public const string TST_ENVIRONMENT = "https://gin-tst.outsystemsenterprise.com/CentralDashboard/Login";
        public const string USER_NAME_AUTH = "POM_Automation_GBIDirect";
        public const string USER_PASSWORD = "Testing123!";
        public const string INDIVIDUAL_CUSTOMER_OLD = "POM ROX CORPORATE WITH LOTS OF ACCOUNTS";
        public const string INDIVIDUAL_CUSTOMER = "VUVS YRVWVRRVS RNTVRNZTRONZO N.V";
        public const string NO_TR_ALERTS = "No TR alerts to show...";
        public const string NO_TDD_ALERTS = "No TDD alerts to show...";
        public const string PENDING_PS_STATUS = "PENDING PS";
        public const string POM_APPLICATION = "POM";
        // Outgoing payment details
        public const string CREDIT_ACCOUNT_NO = "EUR STANDARD CHARTERED BANK";
        public const string AC_CREDIT_ACCOUNT_NO = "0709905947";
        public const string AC_CURRENCY = "EUR";
        public const string DEBIT_AMOUNT = "0.15";
        public const string BENEFICIARY_NAME = "TEST NAME";
        public const string OT_BENEFICIARY_ACCOUNT_NO = "12345678";
        public const string ACCT_BENEFICIARY_ACCOUNT_NO = "NL58INGB0000003050";
        public const string BENEFICIARY_BANK = "YAPITRIS";
        public const string PAYMENT_DETAIL = "TEST PAYMENT";
        public const string CHARGE_CODE = "BEN";
        // Outgoing payment types
        public const string INTERNATIONAL = "INTERNATIONAL";
        public const string SEPA = "SEPA";
        public const string INTERNAL = "INTERNAL";
        // GBI DIRECT payment types urls for the webservice
        public const string OT_URL = "InputInternationalFundsTransfer";
        public const string AC_URL = "InputInternalFundsTransfer";
        public const string SEPA_URL = "InputSEPAFundsTransfer";
        // Alert types
        public const string TR_ALERT = "TR";
        public const string TDD_ALERT = "TDD";
        public const string IB_ALERT = "IB";
        public const string RESTRICTED_BANK_ALERT = "Restricted Bank";
        public const string AFAS_TDD_ALERT = "AFAS_TDD";
        public static Dictionary<TabName, List<string>> TabsStatuses { get; set; } = new Dictionary<TabName, List<string>> {
                { TabName.InputQueue, new List<string>(){ "OPEN FOR INPUT", "IN PROGRESS" }},
                { TabName.AuthorizeQueue, new List<string>(){"INPUTTED", "TO BE REVERSED", "HOLD BY PS"} },
                { TabName.AllPending, new List<string>() {"OPEN FOR INPUT", "IN PROGRESS", "INPUTTED", "TO BE REVERSED", "HOLD BY PS"} },
                { TabName.AllOutgoings, new List<string>() {"OPEN FOR INPUT", "IN PROGRESS", "INPUTTED", "TO BE REVERSED", "HOLD BY PS", "PENDING PS", "AUTHORIZED", "FINALIZED"} }
        };
    }
}