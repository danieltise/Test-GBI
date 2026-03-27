using System.Collections.Generic;

namespace Project.Tom
{
	public class TomUser
	{
        public string Type { get; private set; }
		public string Username { get; private set; }
		public string Password { get; private set; }

		public TomUser(string type, string username, string password)
		{
            this.Type = type;
            this.Username = username;
            this.Password = password;
		}
	}

    public class Constants
    {
        public const string TOM_APPLICATION = "TOM";
    }

    public class TomDepartment
    {
        public TomUser User { get; private set; }
        public string Portofolio { get { return "1"; } }
        public string CustomerRate { get { return "1.12"; } }
        public string OverrideRate { get { return "1.2"; } }
        public string ReverseOverrideRate { get { return "1.18"; } }
        public string Action { get { return "Sell"; } }
        public string OrderDate { get { return "current date"; } }
        public string OrderT { get { return "T+0"; } }
        public int Amount { get { return 10; } }

		public string Customer { get; private set; }
		public Dictionary<string, string>? Currency { get; private set; }

		public TomDepartment(TomUser user, string customer,
                             Dictionary<string, string>? currency = null)
		{
            this.User = user;
			this.Customer = customer;
			this.Currency = currency;
		}
	}

    public class TomTreasuryUser : TomUser
    {
        public string DealerRate { get; private set; }
        public string ExpiryTime { get; private set; }

        public TomTreasuryUser(string type, string username, string password,
                              string dealerRate, string expiryTime)
                              : base(type, username, password)
        {
            this.DealerRate = dealerRate;
            this.ExpiryTime = expiryTime;
        }
    }

    public static class TomData
    {
        public static class Status
        {
            public const string Overrides = "Overrides";
            public const string Error = "Error";
	        public const string Finalized = "Finalized";
	        public const string Executed = "Executed";
            public const string OnHold = "On hold";
        }

        public static class OverrideType
        {
	        public const string GMS = "GMS";
	        public const string MultipleGMS = "multipleGMS";
	        public const string CS = "CS";
	        public const string MO = "MO";
	        public const string TBO = "TBO";
	        public const string CSO = "CSO";
	        public const string ALL = "All";
	        public const string GMSError = "GMS error";
	        public const string GMSFinalized = "GMS finalized";
        }

        public static class CustomerName
        {
            public const string FWCustomerGMS = "NEW TOM CATEGORY AND NOT A RETAIL";
            public const string ReverseCustomerGMS = "TOM CATEGORY AND NOT A RETAIL";
            public const string DecisionMakerCustomer = "TOM CATEGORY AND NOT A RETAIL";
            public const string DecisionMakerCustomerMnemonic = "CLM415005";
        }

        public static class ChangedOrder
        {
            public const string currencyPairChanged = "AUTTST";
            public const string buySellChanged = "Sell";
            public const string amountChanged = "150";
            public const string typeChanged = "TST";
            public const string valueDateChanged = "T+1";
        }

        public static class FIMarketOrder
        {
            public const string SecurityName = "Short.name 28092099";
            public const string SecurityNameNew = "testSecurity";
            public const string SecurityID = "28092099";
            public const string SecurityISIN = "............";
            public const string Nominal = "100";
            public const string Direction = "Buy";
            public const string ValueDate = "T+2";
            public const string RequestSummaryMaturity = "28 September 2099";
            public const string RequestSummaryCouponRate = "-";
            public const string RequestSummaryNominal = "Buy 100 USD";
            public const string RequestSummaryNominalNewSecurity = "Buy 100";
            public const string RequestSummaryChannel = "Telephone";
            public const string RequestSummaryDate = "(T+2)";
        }

        public static class FILImitOrder
        {
            public const string SecurityName = "Short.name 28092099";
            public const string SecurityNameNew = "testSecurity";
            public const string SecurityID = "28092099";
            public const string SecurityISIN = "............";
            public const string Nominal = "100";
            public const string Direction = "Buy";
            public const string Limit = "Limit";
            public const string LimitPrice = "87.56";
            public const string OrderType = "GTSV";
            public const string ExecutionPrice = "78.56";
            public const string ExternalID = "test1234";
            public const string RequestSummaryMaturity = "28 September 2099";
            public const string RequestSummaryCouponRate = "-";
            public const string RequestSummaryNominal = "Buy 100 USD";
            public const string RequestSummaryNominalNewSecurity = "Buy 100";
            public const string RequestSummaryLimitPrice = "87.560 USD";
            public const string RequestSummaryLimitExpiryTime = "18:00:00";
            public const string RequestSummaryChannel = "Telephone";
            public const string RequestSummaryOrderType = "Good-Till-Specified Date and Time";
            public const string RequestSummaryPartialExecution = "YES";
        }

        public static class FXSPLImitOrder
        {
            public const string DecisionMaker = "DECISION MAKER CREATED FOR MERT";
            public const string Currency = "AUTTST";
            public const string Amount = "1000";
            public const string Direction = "Buy";
            public const string Limit = "Limit";
            public const string LimitRate = "1.19";
            public const string AncillaryService = "NO";
            public const string RequestSummaryPartialBuy = "Buy1,000.00 AUT";
            public const string RequestSummaryPartialSell = "Sell TST";
            public const string RequestSummaryLimitRate = "1.1900";
            public const string RequestSummaryLimitType = "TP (Take Profit)";
            public const string RequestSummaryOrderType = "Good-Till-Cancelled";
            public const string RequestSummaryPartialExecution = "YES";
        }


        public static class FXSPOptionExerciseOrder
        {
            public const string Customer = "CLM415005";
            public const string DecisionMaker = "DECISION MAKER CREATED FOR MERT";
            public const string Currency = "AUTTST";
            public const string Amount = "150";
            public const string Direction = "Buy";
            public const string FXOptionRate = "1.19";
            public const string OptionID = "32058";
            public const string AncillaryService = "NO";
            public const string RequestSummaryDecisionMaker = "Fatih Terim";
            public const string RequestSummaryBuy = "Buy 150.00 AUT";
            public const string RequestSummarySell = "Sell TST";
            public const string RequestSummaryChannel = "Telephone";
            public const string RequestSummaryFXOptionRate = "1.1900";
            public const string GMSDepartment = "GMS";
            public const string TRDepartment = "TR";
        }

        public static TomUser GMSUser = new TomUser("GMSuser", "YonderGMS", "Ab12345678!");
        public static TomUser TRUser = new TomUser("TRuser", "YonderTR", "Ab12345678!");
        public static TomUser CMUser = new TomUser("CMuser", "YonderCM", "Ab12345678!");
        public static TomUser MOUser = new TomUser("MOuser", "YonderMO", "Ab12345678!");
        public static TomUser CCDUser = new TomUser("CCDuser", "YonderCCD", "Ab12345678!");
        public static TomUser TBOUser = new TomUser("TBOuser", "YonderTBO", "Ab12345678!");
        public static TomUser ISUser = new TomUser("ISuser", "YonderIS", "Ab12345678!");
        public static TomUser CSUser = new TomUser("CSuser", "YonderCS", "Ab12345678!");
        public static TomUser TF1User = new TomUser("TF1user", "YonderTF1", "Ab12345678!");
        public static TomUser TF2User = new TomUser("TF2user", "YonderTF2", "Ab12345678!");
        public static TomUser TF3User = new TomUser("TF3user", "YonderTF3", "Ab12345678!");
        public static TomUser AuditUser = new TomUser("Audituser", "YonderAudit", "Ab12345678!");

        public static Dictionary<string, TomUser> Users = new Dictionary<string, TomUser>
		{
            {GMSUser.Type, GMSUser},
            {TRUser.Type, TRUser},
            {CMUser.Type, CMUser},
            {MOUser.Type, MOUser},
            {CCDUser.Type, CCDUser},
            {TBOUser.Type, TBOUser},
			{ISUser.Type, ISUser},
            {CSUser.Type, CSUser},
            {TF1User.Type, TF1User},
            {TF2User.Type, TF2User},
            {TF3User.Type, TF3User},
            {AuditUser.Type, AuditUser}
        };

        public static TomTreasuryUser TreasuryUser = new TomTreasuryUser(
            "TRuser",
            "YonderTR",
            "Ab12345678!",
            "1.14",
            "360"
        );

        public static Dictionary<string, int> OverrideAmounts = new Dictionary<string, int>
        {
            {OverrideType.GMS, 47},
            {OverrideType.MultipleGMS, 49},
            {OverrideType.CS, 48},
            {OverrideType.MO, 50},
            {OverrideType.TBO, 51},
            {OverrideType.CSO, 52},
            {OverrideType.ALL, 53},
            {OverrideType.GMSError, 60},
            {OverrideType.GMSFinalized, 61}
        };

        public static Dictionary<string, TomDepartment> departments = new Dictionary<string, TomDepartment>
        {
            {ISUser.Type,
                new TomDepartment(
                    ISUser, "OSSAS NAM", 
                    new Dictionary<string, string> {
                        {Status.Finalized, "USDEUR"},
                        {Status.Overrides, "USDEUR"},
						{Status.Error, "AUTTST"},
                        {Status.Executed, "AUTTST"},
                        {Status.OnHold, "USDEUR"}
			        }
                )
            },
			{CMUser.Type,
				new TomDepartment(
					CMUser, "SAM CORPORATE CUSTOMER FROM CM",
					new Dictionary<string, string> {
						{Status.Executed, "AUTTST"},
                        {Status.Error, "AUTTST"},
                        {Status.Overrides, "USDEUR"},
                        {Status.OnHold, "USDEUR"},
					}
				)
			},
			{TF2User.Type,
				new TomDepartment(
					TF2User, "SAM CUSTOMER FROM TF TWO",
					new Dictionary<string, string> {
						{Status.Executed, "AUTTST"},
                        {Status.Error, "AUTTST"},
						{Status.Overrides, "USDEUR"},
						{Status.OnHold, "USDEUR"}
					}
				)
			},
			{GMSUser.Type,
				new TomDepartment(
					GMSUser, "NEW SAM CORPORATE CUSTOMER FROM GMS",
					new Dictionary<string, string> {
						{Status.Executed, "AUTTST"},
						{Status.Error, "AUTTST"},
                        {Status.Finalized, "USDEUR"},
                        {Status.Overrides, "USDEUR"},
                        {Status.OnHold, "USDEUR"}
					}
				)
			},
			{TF1User.Type,
				new TomDepartment(
					TF1User, "SAM CORPORATE CUSTOMER FROM TF ONE",
					new Dictionary<string, string> {
						{Status.Executed, "AUTTST"},
						{Status.Error, "AUTTST"},
						{Status.Overrides, "USDEUR"},
						{Status.OnHold, "USDEUR"}
					}
				)
			},
			{TF3User.Type,
				new TomDepartment(
					TF3User, "SAM CORPORATE CUSTOMER FROM TF THREE",
					new Dictionary<string, string> {
						{Status.Executed, "AUTTST"},
                        {Status.Error, "AUTTST"},
						{Status.Overrides, "USDEUR"},
						{Status.OnHold, "USDEUR"}
					}
				)
			},
		};
    }
}