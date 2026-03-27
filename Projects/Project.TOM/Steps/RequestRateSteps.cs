﻿using System.Threading;
using TechTalk.SpecFlow;
using Automation.Common;
using Project.Tom.Pages;

namespace Project.Tom.Steps
{
    [Binding]
    public class RequestRateSteps
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;

        public RequestRateSteps(FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
            this.featureContext = featureContext;
        }

        private LoginPage LoginPage = new LoginPage();
        private RequestRatePage RequestRatePage = new RequestRatePage();
        private TreasuryPage TreasuryPage = new TreasuryPage();
        private InboxPage InboxPage = new InboxPage();
        private HistoryPage HistoryPage = new HistoryPage();
        private OverridesDetailPage OverridesDetailPage = new OverridesDetailPage();
        private ServiceCenterPage ServiceCenterPage = new ServiceCenterPage();

		public async void GenerateOrder(int amount = 1000, string? userType = null, string customer = "NEW SAM CORPORATE CUSTOMER FROM GMS",
					 string csold = "TST", string cbuy = "AUT")
		{
            if (String.IsNullOrEmpty(userType)) userType = TomData.GMSUser.Type;
            var user = TomData.Users[userType];

            string orderNumber = await RequestRatePage.GenerateRequest(amount, user.Username, customer,
																 csold, cbuy);
			scenarioContext.Add("OrderNumber", orderNumber);
			scenarioContext.Add("UserType", userType);
			scenarioContext.Add("Customer", customer);
		}

		public async void GenerateQuotedOrder(int amount = 1000, string username = "YonderGMS", string customer = "NEW SAM CORPORATE CUSTOMER FROM GMS",
					 string csold = "TST", string cbuy = "AUT")
        {
			// Make the request by calling the unit test
			string orderNumber = await RequestRatePage.GenerateRequest(amount, username, customer,
																 csold, cbuy);
			scenarioContext.Add("OrderNumber", orderNumber);

			// Login as TR user
			LoginPage.FillUsername(TomData.TreasuryUser.Username);
			LoginPage.FillPassword(TomData.TreasuryUser.Password);
			LoginPage.ClickLoginButton();

			// Quote the rate
			TreasuryPage.OpenRequestDetails(orderNumber);
			TreasuryPage.TypeDealerRate(TomData.TreasuryUser.DealerRate);
			TreasuryPage.TypeExpiryTime(TomData.TreasuryUser.ExpiryTime);
			TreasuryPage.QuoteRate();

			// Logout
			LoginPage.ClickLogoutButton();
        }

        public async void GenerateQuotedOrderNew(int amount = 1000, string username = "YonderGMS", string customer = "NEW SAM CORPORATE CUSTOMER FROM GMS",
             string csold = "TST", string cbuy = "AUT")
        {
            // Make the request by calling the unit test
            string orderNumber = await RequestRatePage.GenerateRequest(amount, username, customer,
                                                                 csold, cbuy);
            scenarioContext.Add("OrderNumberNew", orderNumber);

            // Login as TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            // Quote the rate
            TreasuryPage.OpenRequestDetails(orderNumber);
            TreasuryPage.TypeDealerRate(TomData.TreasuryUser.DealerRate);
            TreasuryPage.TypeExpiryTime(TomData.TreasuryUser.ExpiryTime);
            TreasuryPage.QuoteRate();

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [Given(@"the user logs into the TOM application as a ""(.*)""")]
        public void GivenTheUserLogsIntoTheTOMApplicationAsA(string userType)
        {
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();
        }

        [Given(@"I have a happy flow request rate")]
        public void GivenIHaveAHappyFlowRequestRate()
        {
            GenerateOrder();
        }

		[Given(@"I have a CM order")]
		public void GivenIHaveACMOrder()
		{
            GenerateOrder(userType: TomData.CMUser.Type, customer: "SAM CORPORATE CUSTOMER FROM CM");
		}

		[Given(@"I have a quoted CM order")]
		public void GivenIHaveAQuotedCMOrder()
		{
            GenerateQuotedOrder(username: "YonderCM", customer: "SAM CORPORATE CUSTOMER FROM CM", csold: "USD", cbuy: "EUR");
		}

		[Given(@"I have a quoted CM order without account number")]
		public void GivenIHaveAQuotedCMOrderWithoutAccountNumber()
		{
            GenerateQuotedOrder(username: TomData.CMUser.Username);
		}

        [Given(@"I have a quoted ""(.*)"" user quote without account number")]
        public void GivenIHaveAQuotedUserQuoteWithoutAccountNumber(string userType)
        {
            switch (userType)
            {
                case "CMuser":
                    GenerateQuotedOrderNew(username: "YonderCM", customer: "SAM CORPORATE CUSTOMER FROM CM", csold: "USD", cbuy: "EUR");
                    break;
                case "TF1user":
                    GenerateQuotedOrderNew(username: "YonderTF1", customer: "SAM CORPORATE CUSTOMER FROM TF ONE", csold: "USD", cbuy: "EUR");
                    break;
                case "TF2user":
                    GenerateQuotedOrderNew(username: "YonderTF2", customer: "SAM CUSTOMER FROM TF TWO", csold: "USD", cbuy: "EUR");
                    break;
                case "TF3user":
                    GenerateQuotedOrderNew(username: "YonderTF3", customer: "SAM CORPORATE CUSTOMER FROM TF THREE", csold: "USD", cbuy: "EUR");
                    break;
            }
        }

        [Given(@"I have a IS order")]
		public void GivenIHaveAISOrder()
		{
            GenerateOrder(userType: TomData.ISUser.Type, customer: "OSSAS NAM");
		}

		[Given(@"I have a quoted IS order")]
		public void GivenIHaveAQuotedISOrder()
		{
            GenerateQuotedOrder(username: "YonderIS", customer: "OSSAS NAM");
		}

		[Given(@"I have a TF1 order")]
		public void GivenIHaveATF1Order()
		{
            GenerateOrder(userType: TomData.TF1User.Type, customer: "SAM CORPORATE CUSTOMER FROM TF ONE");
		}

		[Given(@"I have a quoted TF1 order")]
		public void GivenIHaveAQuotedTF1Order()
		{
            GenerateQuotedOrder(username: "YonderTF1", customer: "SAM CORPORATE CUSTOMER FROM TF ONE", csold: "USD", cbuy: "EUR");
		}

		[Given(@"I have a quoted TF1 order without account number")]
		public void GivenIHaveAQuotedTF1OrderWithoutAccountNumber()
		{
            GenerateQuotedOrder(username: "YonderTF1", customer: "SAM CORPORATE CUSTOMER FROM TF ONE");
		}

		[Given(@"I have a TF2 order")]
		public void GivenIHaveATF2Order()
		{
            GenerateOrder(userType: TomData.TF2User.Type, customer: "SAM CUSTOMER FROM TF TWO");
		}

		[Given(@"I have a quoted TF2 order")]
		public void GivenIHaveAQuotedTF2Order()
		{
            GenerateQuotedOrder(username: "YonderTF2", customer: "SAM CUSTOMER FROM TF TWO", csold: "USD", cbuy: "EUR");
		}

		[Given(@"I have a quoted TF2 order without account number")]
		public void GivenIHaveAQuotedTF2OrderWithoutAccountNumber()
		{
            GenerateQuotedOrder(username: "YonderTF2", customer: "SAM CUSTOMER FROM TF TWO");
		}

		[Given(@"I have a TF3 order")]
		public void GivenIHaveATF3Order()
		{
            GenerateOrder(userType: TomData.TF3User.Type, customer: "SAM CORPORATE CUSTOMER FROM TF THREE");
		}

		[Given(@"I have a quoted TF3 order")]
		public void GivenIHaveAQuotedTF3Order()
		{
            GenerateQuotedOrder(username: "YonderTF3", customer: "SAM CORPORATE CUSTOMER FROM TF THREE", csold: "USD", cbuy: "EUR");
		}

		[Given(@"I have a quoted TF3 order without account number")]
		public void GivenIHaveAQuotedTF3OrderWithoutAccountNumber()
		{
            GenerateQuotedOrder(username: "YonderTF3", customer: "SAM CORPORATE CUSTOMER FROM TF THREE");
		}

		[Then(@"the user can see CM account numbers")]
		public void ThenTheUserCanSeeCMAccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
            RequestRatePage.Validate().ValidateBuyAccounts("0709907508");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccounts("8263295963");
		}

		[Then(@"the user can see TF1 account numbers")]
		public void ThenTheUserCanSeeTF1AccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccounts("0771573553");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccounts("8263231671");
		}

		[Then(@"the user can see TF2 account numbers")]
		public void ThenTheUserCanSeeTF2AccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccounts("0709906102");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccounts("8263275490");
		}

		[Then(@"the user can see TF3 account numbers")]
		public void ThenTheUserCanSeeTF3AccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccounts("0771567782");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccounts("8263233542");
		}

		[Then(@"the user cannot see GMS account numbers")]
		public void ThenTheUserCannotSeeGMSAccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccountsNotVisible("0709907435");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccountsNotVisible("8263295823");
		}

		[Then(@"the user cannot see IS account numbers")]
		public void ThenTheUserCannotSeeISAccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccountsNotVisible("8263327342");
            RequestRatePage.Validate().ValidateBuyAccountsNotVisible("0709916183");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccountsNotVisible("8263274850");
		}

		[Then(@"the user cannot see TF1 account numbers")]
		public void ThenTheUserCannotSeeTF1AccountNumbers()
		{
			RequestRatePage.OpenBuyAccounts();
			RequestRatePage.Validate().ValidateBuyAccountsNotVisible("8380000510");
			RequestRatePage.OpenSellAccounts();
			RequestRatePage.Validate().ValidateSellAccountsNotVisible("8380000511");
		}

		[Then(@"the account number ""(.*)"" is selected default for ""(.*)"" currency")]
		public void ThenTheAccountNumberIsSelectedDefaultForCurrency(string account, string action)
		{
            if (action == "Buy")
            {
                RequestRatePage.OpenBuyAccounts();
                RequestRatePage.Validate().ValidateDefaultBuyAccount(account);
            }
            else
            {
                RequestRatePage.OpenSellAccounts();
                RequestRatePage.Validate().ValidateDefaultSellAccount(account);
            }
        }

		[Then(@"an empty account number is selected default for ""(.*)"" currency")]
		public void ThenAnEmptyAccountNumberIsSelectedDefaultForCurrency(string action)
		{
            if (action == "Buy")
                RequestRatePage.Validate().ValidateBuyAccountsEmpty();
            else
                RequestRatePage.Validate().ValidateSellAccountsEmpty();

        }

		[When(@"the user selects account number ""(.*)"" for ""(.*)"" currency")]
		public void WhenTheUserSelectsAccountNumberForCurrency(string account, string action)
		{

            if (action == "Buy")
            {
                RequestRatePage.OpenBuyAccounts();
                RequestRatePage.SelectBuyAccount(account);
            }
            else
            {
                RequestRatePage.OpenSellAccounts();
                RequestRatePage.SelectSellAccount(account);
            }
		}

		[When(@"the user fills in the ""(.*)"" customer rate")]
		public void WhenTheUserFillsInTheCustomerRate(Decimal rate)
		{
			this.RequestRatePage.TypeCustomerRate(rate.ToString());
		}

		[Then(@"I can book the order")]
		public void ThenICanBookTheOrder()
		{
			this.RequestRatePage.BookRate();
		}

        [When(@"I select a customer named ""(.*)""")]
        public void WhenISelectACustomerNamed(string customerName)
        {
            RequestRatePage.TypeCustomerName(customerName);
            RequestRatePage.SelectCustomerName();
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(customerName);
        }

		[When(@"I search for ""(.*)"" mnemonic")]
		public void WhenISearchForMnemonic(string customerName)
		{
			RequestRatePage.TypeCustomerName(customerName);
		}

		[When(@"I search for ""(.*)"" customer")]
		public void WhenISearchForCustomer(string customerName)
		{
			RequestRatePage.TypeCustomerName(customerName);
		}

		[Then(@"""(.*)"" customer is available")]
		public void ThenCustomerIsAvailable(string customerName)
		{
            RequestRatePage.Validate().ValidateCustomer(customerName);
		}

		[Then(@"""(.*)"" customer is not available")]
		public void ThenCustomerIsNotAvailable(string customerName)
		{
			RequestRatePage.Validate().ValidateCustomerNotAvailable(customerName);
		}

        [When(@"I fill in the order details with")]
        public void WhenIFillInTheOrderDetailsWith(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["action"]);
                RequestRatePage.FillInAmount(row["amount"]);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.Validate().ValidateRequestSummary(row["currency"], row["action"], row["amount"], row["type"]);
            }
        }

        [When(@"I fill in the order details with \(for FX SW\)")]
        public void WhenIFillInTheOrderDetailsWithForFXSW(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["action"]);
                RequestRatePage.FillInAmount(row["amount"]);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.Validate().ValidateRequestSummarySW(row["currency"], row["action"], row["amount"], row["type"]);
            }
        }

        [When(@"I fill in the the currency pair ""(.*)""")]
		public void WhenIFillInTheTheCurrencyPair(string currency)
		{
			RequestRatePage.SelectCurrencyPair(currency);
		}

		[Then(@"the default value date is ""(.*)""")]
		public void ThenTheDefaultValueDateIs(string period)
		{
            RequestRatePage.Validate().ValidateDefaultDate(period);
		}

        [Then(@"I fill in the order details with amount abbreviation")]
        public void ThenIFillInTheOrderDetailsWithAmountAbbreviation(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["action"]);
                RequestRatePage.FillInAmountAbbreviation(row["amount"]);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.Validate().ValidateRequestSummary(row["currency"], row["action"], row["displayed amount"], row["type"]);
            }
        }

        [Then(@"the request summary is filled in with the copied data")]
		public void ThenTheRequestSummaryIsFilledInWithTheCopiedData()
		{
			string customer = null;
			scenarioContext.TryGetValue("Customer", out customer);
			switch (customer)
			{
				case "OSSAS NAM":
                    RequestRatePage.Validate().ValidateRequestSummaryCustomer("OSSAS NAM");
					break;
				case "SAM CORPORATE CUSTOMER FROM TF ONE":
					RequestRatePage.Validate().ValidateRequestSummaryCustomer("SAM CORPORATE CUSTOMER FROM TF ONE");
					break;
				case "SAM CUSTOMER FROM TF TWO":
					RequestRatePage.Validate().ValidateRequestSummaryCustomer("SAM CUSTOMER FROM TF TWO");
					break;
				case "BDULAT NAM":
					RequestRatePage.Validate().ValidateRequestSummaryCustomer("BDULAT NAM");
					break;
                case "SAM CORPORATE CUSTOMER FROM TF THREE":
                    RequestRatePage.Validate().ValidateRequestSummaryCustomer("SAM CORPORATE CUSTOMER FROM TF THREE");
                    break;
                case "SAM CORPORATE CUSTOMER FROM CM":
                    RequestRatePage.Validate().ValidateRequestSummaryCustomer("SAM CORPORATE CUSTOMER FROM CM");
                    break;
                default:
                    RequestRatePage.Validate().ValidateRequestSummaryCustomer("NEW SAM CORPORATE CUSTOMER FROM GMS");
					break;
			}
			RequestRatePage.Validate().ValidateRequestSummary("AUTTST", "Buy", "1000", "AUT");
		}

        [When(@"I modify the Currency Pair in the order details")]
        public void WhenIModifyTheCurrencyPairInTheOrderDetails(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
            }
        }

        [When(@"I modifiy the amount in the order details")]
        public void WhenIModifiyTheAmountInTheOrderDetails(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.FillInAmount(row["amount"]);
            }
        }

        [When(@"I modifiy the Buy/Sell option in the order details")]
        public void WhenIModifiyTheBuySellOptionInTheOrderDetails(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectButton(row["action"]);
            }
        }

        [Then(@"the ""(.*)"" receives the new request")]
        public void ThenTheReceivesTheNewRequest(string trUser)
        {
            if (LoginPage.IsUserLoggedIn())
            {
                LoginPage.ClickLogoutButton();
            }

            // Login as TR user
            LoginPage.FillUsername("YonderTR");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Check that the new request rate is displayed in the Requests tab
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            TreasuryPage.Validate().ValidateRequestPending(newOrderNumber.ToString());

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [When(@"I select the ""(.*)"" ""(.*)"" as Value Date")]
        public void WhenISelectTheAsValueDate(string date, string plus)
        {
            RequestRatePage.SelectButton(plus);
            RequestRatePage.Validate().ValidateRequestSummaryDate(date, plus);
        }

        [When(@"I select ""(.*)"" for Ancillary Service")]
        public void WhenISelectForAncillaryService(string ancillaryService)
        {
            RequestRatePage.SelectAncillaryService(ancillaryService);
        }

        [When(@"I Request the rate")]
        public void WhenIRequestTheRate()
        {
            RequestRatePage.RequestRate();
        }

        [Then(@"the ""(.*)"" Rate Request should appear in the Today’s Request correctly")]
        public void ThenTheRateRequestShouldAppearInTheTodaySRequestCorrectly(string customerName)
        {
            RequestRatePage.Validate().ValidateRequestStatus(customerName, "PENDING");
        }
                
        [When(@"I cancel the request")]
        public void WhenICancelTheRequest()
        {
            RequestRatePage.CancelRate();
        }

		[When(@"I copy the order")]
		public void WhenICopyTheOrder()
		{
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
			RequestRatePage.CopyRate();
		}

		[When(@"I requote the order")]
		public void WhenIRequoteTheOrder()
		{
			RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
			RequestRatePage.RequoteRate();
		}
               
        [Then(@"the Request summary fields will be empty")]
        public void ThenTheRequestSummaryFieldsWillBeEmpty()
        {
            RequestRatePage.Validate().ValidateRequestSummaryIsEmpty();
        }

        [When(@"I open the ""(.*)"" Rate Request from the Today's Request list")]
        public void WhenIOpenTheRateRequestFromTheTodaySRequestList(string clientName)
        {
            RequestRatePage.OpenRequestDetails(clientName);
        }
       
        [Then(@"the ""(.*)"" Rate Request should appear CANCELLED in the Today’s Request")]
        public void ThenTheRateRequestShouldAppearCancelledInTheTodaySRequest(string customerName)
        {
            RequestRatePage.Validate().ValidateRequestStatus(customerName, "CANCELLED");
            string orderNumber = RequestRatePage.GetOrderId(customerName);
            if (! scenarioContext.ContainsKey("OrderNumber"))
            {
                scenarioContext.Add("OrderNumber", orderNumber);
            }            
        }

		[Then(@"the requoted Rate Request should appear CANCELLED in the Today’s Request")]
		public void ThenTheRequotedRateRequestShouldAppearCANCELLEDInTheTodaySRequest()
		{
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "CANCELLED");
		}

		[Then(@"the ""(.*)"" order does not appear in the Today’s Request")]
		public void ThenTheGMSOrderDoesNotAppearInTheTodaySRequest(string orderType)
		{
			RequestRatePage.Validate().ValidateRequestNotVisible(scenarioContext["OrderNumber"].ToString()?? string.Empty);
		}

        [When(@"I quote a dealer rate of ""(.*)"" with an expiration time of ""(.*)"" seconds for my happy flow rate")]
        public void WhenIQuoteADealerRateOfWithAnExpirationTimeOfSecondsForMyHappyFlowRate(string rate, string time)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            TreasuryPage.TypeDealerRate(rate);
            TreasuryPage.TypeExpiryTime(time);
            TreasuryPage.QuoteRate();
        }

        [Then(@"the Quoted Rate should appear in the quoted tab correctly")]
        public void ThenTheQuotedRateShouldAppearInTheQuotedTabCorrectly()
        {
            string orderNumber = scenarioContext["OrderNumber"].ToString()?? string.Empty;

            TreasuryPage.Validate().ValidateRequestRequested(orderNumber);
            TreasuryPage.SelectQuotedTab();
            TreasuryPage.Validate().ValidateRequestQuoted(orderNumber);
        }

        [Then(@"the Cancelled Rate should appear in the processed tab correctly")]
        public void ThenTheCancelledRateShouldAppearInTheProcessedTabCorrectly()
        {
            // Check the Login state and if necessary Logout
            if (LoginPage.IsUserLoggedIn())
            {
                LoginPage.ClickLogoutButton();
            }

            // Login as TR user
            LoginPage.FillUsername("YonderTR");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Check that the cancelled request rate is displayed in the Processed tab
            TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString()?? string.Empty);

            // Logout
            LoginPage.ClickLogoutButton();
        }


        [Then(@"the correct dealer rate should appear in the today’s request")]
        public void ThenTheCorrectDealerRateShouldAppearInTheTodaySRequest()
        {
            LoginPage.ClickLogoutButton();

            string userType = scenarioContext["UserType"].ToString()?? string.Empty;

			LoginPage.FillUsername(TomData.Users[userType].Username);
			LoginPage.FillPassword(TomData.Users[userType].Password);
			LoginPage.ClickLoginButton();
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "QUOTED");
        }

		[Then(@"the user can see the order in the Treasury Inbox")]
		public void ThenTheUserCanSeeTheOrderInTheTreasuryInbox()
		{
			TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString()?? string.Empty);
		}

		[Then(@"the ""(.*)"" order does not appear in History")]
		public void ThenTheGMSOrderDoesNotAppearInHistory(string orderType)
		{
            HistoryPage.SelectHistoryMenuItem();
			HistoryPage.Validate().ValidateRequestNotVisible(scenarioContext["OrderNumber"].ToString()?? string.Empty);
		}

        [Given(@"I have a happy flow quoted rate")]
        public void GivenIHaveAHappyFlowQuotedRate()
        {
            GenerateQuotedOrder();
        }

        [Given(@"I have a quoted ""(.*)"" user quote")]
        public void GivenIHaveAQuotedUserQuote(string userType)
        {
            switch (userType)
            {
                case "CMuser":
                    GenerateQuotedOrder(username: "YonderCM", customer: "SAM CORPORATE CUSTOMER FROM CM", csold: "USD", cbuy: "EUR");
                    break;
                case "TF1user":
                    GenerateQuotedOrder(username: "YonderTF1", customer: "SAM CORPORATE CUSTOMER FROM TF ONE", csold: "USD", cbuy: "EUR");
                    break;
                case "TF2user":
                    GenerateQuotedOrder(username: "YonderTF2", customer: "SAM CUSTOMER FROM TF TWO", csold: "USD", cbuy: "EUR");
                    break;
                case "TF3user":
                    GenerateQuotedOrder(username: "YonderTF3", customer: "SAM CORPORATE CUSTOMER FROM TF THREE", csold: "USD", cbuy: "EUR");
                    break;
            }
        }

        [When(@"I change the channel field to ""(.*)""")]
        public void WhenIChangeTheChannelFieldTo(string channel)
        {
            RequestRatePage.SelectChannel(channel);
            RequestRatePage.Validate().ValidateRequestSummaryChannel(channel);
        }

        [When(@"I accept the quoted rate")]
        public void WhenIAcceptTheQuotedRate()
        {
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            RequestRatePage.AcceptRate();
        }

        [When(@"I accept the quoted rate for order without account number")]
        public void WhenIAcceptTheQuotedRateForOrderWithoutAccountNumber()
        {
            Thread.Sleep(2000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            RequestRatePage.AcceptRate();
        }

        [When(@"I accept the new quoted rate")]
        public void WhenIAcceptTheNewQuotedRate()
        {
            Thread.Sleep(5000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumberNew"].ToString()?? string.Empty);
            RequestRatePage.AcceptRate();
        }

        [When(@"I open the first order from Today's Requests")]
        public void WhenIOpenTheFirstOrderFromTodaySRequests()
        {

            Thread.Sleep(5000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }

        [When(@"I open the second order from Today's Requests")]
        public void WhenIOpenTheSecondOrderFromTodaySRequests()
        {
            Thread.Sleep(5000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumberNew"].ToString()?? string.Empty);
        }

        [When(@"I modify the expiry time to ""(.*)"" seconds")]
		public void WhenIModifyTheExpiryTimeToSeconds(string time)
		{
			TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            TreasuryPage.TypeExpiryTime(time);
            TreasuryPage.Modify();
		}

		[Then(@"the TR displayed time is less than ""(.*)"" seconds and more than ""(.*)"" seconds")]
		public void ThenTheTRDisplayedTimeIsLessThanSecondsAndMoreThanSeconds(int time1, int time2)
		{
            string orderNumber = scenarioContext["OrderNumber"].ToString()?? string.Empty;
            TreasuryPage.Validate().ValidateRequestRequested(orderNumber);
			TreasuryPage.SelectQuotedTab();
            TreasuryPage.Validate().ValidateRequestQuoted(orderNumber);
            TreasuryPage.Validate().ValidateTimeInterval(time1, time2);
		}

		[Then(@"the new TR displayed time is less than ""(.*)"" seconds and more than ""(.*)"" seconds")]
		public void ThenTheNewTRDisplayedTimeIsLessThanSecondsAndMoreThanSeconds(int time1, int time2)
		{
            string orderNumber = scenarioContext["OrderNumber"].ToString()?? string.Empty;
            TreasuryPage.Validate().ValidateRequestRequested(orderNumber);
            TreasuryPage.SelectQuotedTab();

            TreasuryPage.Validate().ValidateRequestQuoted(orderNumber);
			TreasuryPage.Validate().ValidateTimeInterval(time1, time2);
		}

		[Then(@"the GMS displayed time is less than ""(.*)"" seconds and more than ""(.*)"" seconds")]
		public void ThenTheGMSDisplayedTimeIsLessThanSecondsAndMoreThanSeconds(int time1, int time2)
		{
			// Logout
			LoginPage.ClickLogoutButton();

			// Login as GMS user
			LoginPage.FillUsername("YonderGMS");
			LoginPage.FillPassword("Ab12345678!");
			LoginPage.ClickLoginButton();
            Thread.Sleep(2000);

            TreasuryPage.Validate().ValidateTimeInterval(time1, time2);
		}

        [Then(@"the quoted rate should appear executed in the today’s request")]
        public void ThenTheQuotedRateShouldAppearExecutedInTheTodaySRequest()
        {
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "EXECUTED");
        }

        [Given(@"I have a happy flow accepted rate")]
        public async void GivenIHaveAHappyFlowAcceptedRate()
        {
            // Make the request by calling the unit test
            string orderNumber = await RequestRatePage.GenerateRequest(500, csold:"USD", cbuy:"EUR");
            scenarioContext.Add("OrderNumber", orderNumber);

            // Login as TR user
            LoginPage.FillUsername("YonderTR");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Quote the rate
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            TreasuryPage.TypeDealerRate("1.211");
            TreasuryPage.TypeExpiryTime("360");
            TreasuryPage.QuoteRate();

            // Logout
            LoginPage.ClickLogoutButton();

            // Login as GMS user
            LoginPage.FillUsername("YonderGMS");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Accept the rate
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            RequestRatePage.AcceptRate();

            // Check if the order's status is EXECUTED
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "EXECUTED");

            // Logout
            LoginPage.ClickLogoutButton();

            // Login as TR user
            LoginPage.FillUsername("YonderTR");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Check that the accepted request rate is displayed in the Processed tab
            TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString()?? string.Empty);

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [Given(@"I fill in booking details")]
        public void GivenIFillInBookingDetails(Table bookDetails)
        {
            foreach (var row in bookDetails.Rows)
            {
                RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                RequestRatePage.SelectPortofolio(row["portofolio"]);
                RequestRatePage.TypeCustomerRate(row["rate"]);
            }
        }

        [When(@"I fill in booking details")]
        public void WhenIFillInBookingDetails(Table bookDetails)
        {
            foreach (var row in bookDetails.Rows)
            {
                RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                RequestRatePage.SelectPortofolio(row["portofolio"]);
                RequestRatePage.TypeCustomerRate(row["rate"]);
            }
        }

        [When(@"I fill in booking details for the change request")]
        public void WhenIFillInBookingDetailsForTheChangeRequest(Table bookDetails)
        {
            foreach (var row in bookDetails.Rows)
            {
                RequestRatePage.SelectPortofolio(row["portofolio"]);
                RequestRatePage.TypeCustomerRate(row["rate"]);
            }
        }

        [When(@"I book the quoted rate")]
        public void WhenIBookTheQuotedRate()
        {
            RequestRatePage.BookRate();
            RequestRatePage.WaitForLoadingMessage();
        }

        [When(@"I cancel the warning message ""(.*)""")]
        public void WhenICancelTheWarningMessage(string message)
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateCustomerRateExcessMessage(message);
            RequestRatePage.CancelCustomerRateExcessPopup();
            RequestRatePage.SwitchToMainFrame();
            RequestRatePage.ClearCustomerRate();
        }

        [When(@"I accept the warning message ""(.*)""")]
        public void WhenIAcceptTheWarningMessage(string message)
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateCustomerRateExcessMessage(message);
            RequestRatePage.AcceptCustomerRateExcessPopup();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"the order should appear with ""(.*)"" status in Today's Requests")]
        public void ThenTheOrderShouldAppearWithStatusInTodaysRequests(string status)
        {
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
        }

        [Then(@"the new order should appear with ""(.*)"" status in Today's Requests")]
        public void ThenTheNewOrderShouldAppearWithStatusInTodaySRequests(string status)
        {
            Thread.Sleep(5000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumberNew"].ToString()?? string.Empty, status);
        }

        [Then(@"the order should appear with status ""(.*)"" or ""(.*)"" in Today's Requests")]
        public void ThenTheOrderShouldAppearWithStatusOrInTodaySRequests(string status1, string status2)
        {
            Thread.Sleep(5000); // Temporary workaround - TO DO: investigate how to avoid this!!!
            RequestRatePage.Validate().ValidateBookingStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status1, status2);
        }

        [When(@"I modify the quoted rate")]
        public void WhenIModifyTheQuotedRate()
        {
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            RequestRatePage.ModifyRate();
        }

        [Given(@"I have a ""(.*)"" override flow")]
        public async Task GivenIHaveAOverrideFlow(string overrideType)
        {
			// Create the request by calling the unit test with the mockID depending on the override type
			int amount = TomData.OverrideAmounts[overrideType];
			string orderNumber = await RequestRatePage.GenerateRequest(amount);
			scenarioContext.Add("OrderNumber", orderNumber);

            // Login as TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            // Quote the rate
            TreasuryPage.OpenRequestDetails(orderNumber);
            TreasuryPage.TypeDealerRate(TomData.TreasuryUser.DealerRate);
            TreasuryPage.TypeExpiryTime(TomData.TreasuryUser.ExpiryTime);
            TreasuryPage.QuoteRate();

            // Logout
            LoginPage.ClickLogoutButton();

            // Login as GMS user
            LoginPage.FillUsername("YonderGMS");
            LoginPage.FillPassword("Ab12345678!");
            LoginPage.ClickLoginButton();

            // Accept the rate
            RequestRatePage.OpenRequestDetailsById(orderNumber);
            RequestRatePage.AcceptRate();

            // Book the order
            RequestRatePage.SelectPortofolio("2");
            RequestRatePage.TypeCustomerRate("1.211");
            RequestRatePage.BookRate();
            
            // Logout
            LoginPage.ClickLogoutButton();
        }

		[Given(@"I have a GMS ""(.*)"" override flow")]
		public async void GivenIHaveAGMSOverrideFlow(string overrideType)
		{
			string orderNumber = string.Empty;

			// Create the request by calling the unit test with the mockID depending on the override type
			switch (overrideType)
			{
				case "GMS CCD MO":
					orderNumber = await RequestRatePage.GenerateRequest(55, TomData.GMSUser.Username, "ALARI NAM");
					scenarioContext.Add("OrderNumber", orderNumber);
					break;
				case "GMS CCD CCD_EXCEPTION":
					orderNumber = await RequestRatePage.GenerateRequest(56, TomData.GMSUser.Username, "ALARI NAM");
					scenarioContext.Add("OrderNumber", orderNumber);
					break;
				case "GMS CCD_EXCEPTION":
					orderNumber = await RequestRatePage.GenerateRequest(57, TomData.GMSUser.Username, "ALARI NAM");
					scenarioContext.Add("OrderNumber", orderNumber);
					break;
				case "GMS Error":
					orderNumber = await RequestRatePage.GenerateRequest(58, TomData.GMSUser.Username, "ALARI NAM");
					scenarioContext.Add("OrderNumber", orderNumber);
					break;
				case "GMS CCD":
					orderNumber = await RequestRatePage.GenerateRequest(59, TomData.GMSUser.Username, "ALARI NAM");
					scenarioContext.Add("OrderNumber", orderNumber);
					break;
			}

			// Login as TR user
			LoginPage.FillUsername(TomData.TreasuryUser.Username);
			LoginPage.FillPassword(TomData.TreasuryUser.Password);
			LoginPage.ClickLoginButton();

			// Quote the rate
			TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
			TreasuryPage.TypeDealerRate("1.211");
			TreasuryPage.TypeExpiryTime("360");
			TreasuryPage.QuoteRate();

			// Logout
			LoginPage.ClickLogoutButton();

			// Login as GMS user
			LoginPage.FillUsername(TomData.GMSUser.Username);
			LoginPage.FillPassword(TomData.GMSUser.Password);
			LoginPage.ClickLoginButton();

			// Accept the rate
			RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
			RequestRatePage.AcceptRate();

			// Book the order
			RequestRatePage.SelectPortofolio("2");
			RequestRatePage.TypeCustomerRate("1.211");
			RequestRatePage.BookRate();

			// Logout
			LoginPage.ClickLogoutButton();
		}

		[When(@"I open the order with status ""(.*)"" from the History tab")]
		public void WhenIOpenTheOrderWithStatusFromTheHistoryTab(string status)
		{
			HistoryPage.SelectHistoryMenuItem();
            HistoryPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
            HistoryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
		}

		[When(@"I expire the rate immediately")]
		public void WhenIExpireTheRateImmediately()
		{
			string orderNumber = scenarioContext["OrderNumber"].ToString()?? string.Empty;

			TreasuryPage.Validate().ValidateRequestRequested(orderNumber);
			TreasuryPage.SelectQuotedTab();
			TreasuryPage.Validate().ValidateRequestQuoted(orderNumber);
			TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            TreasuryPage.ExpireImmediately();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }

		[When(@"I do no quote the request")]
		public void WhenIDoNoQuoteTheRequest()
		{
			string orderNumber = scenarioContext["OrderNumber"].ToString()?? string.Empty;

            TreasuryPage.OpenRequestDetails(orderNumber);
            TreasuryPage.NoQuote();
            TreasuryPage.Validate().ValidateRequestRequested(orderNumber);
		}

        [Given(@"I activate the mock")]
        public void GivenIActivateTheMock()
        {
            ServiceCenterPage.NavigateToServiceCenter();
            ServiceCenterPage.Login();
            ServiceCenterPage.ActivateMock();
            ServiceCenterPage.NavigateToTom();
        }

        [When(@"I open the order with status ""(.*)"" from the Requests tab")]
        public void WhenIOpenTheOrderWithStatusFromTheRequestsTab(string status)
        {
            InboxPage.SelectInboxMenuItem();

            switch (status)
            {
                case "OVERRIDES":
                    // Check that the order is displayed in the Requests tab with the status OVERRIDES           
                    InboxPage.SelectRequestsTab();
                    InboxPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                    InboxPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "OVERRIDES");
                    InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                    break;
                case "ERROR":
                    // Check that the order is displayed in the Requests tab with the status ERROR           
                    InboxPage.SelectRequestsTab();
                    InboxPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                    InboxPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "ERROR");
                    InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                    break;
            }
        }


        [When(@"I approve the override with comment")]
        public void WhenIApproveTheOverrideWithComment(Table overrideTable)
        {
            foreach (var row in overrideTable.Rows)
            {
                OverridesDetailPage.FillInRemark(row["override"], row["comment"]);
            }

            OverridesDetailPage.ApproveOverride();
        }

        [When(@"I approve the override without comment")]
        public void WhenIApproveTheOverrideWithoutComment()
        {
            OverridesDetailPage.ApproveOverride();
        }

        [Then(@"the order is moved in All tab")]
        public void ThenTheOrderIsMovedInAllTab()
        {
            InboxPage.SelectInboxMenuItem();
            InboxPage.SelectAllTab();
            InboxPage.Validate().ValidateRequestAll(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }

        [Then(@"the order is moved in Pending tab")]
        public void ThenTheOrderIsMovedInPendingTab()
        {
            InboxPage.SelectInboxMenuItem();
            InboxPage.SelectPendingTab();
            InboxPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }


        [Then(@"the order's status is ""(.*)""")]
        public void ThenTheOrderSStatusIs(string status)
        {
            InboxPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
        }

		[Then(@"the order's status is ""(.*)"" in the processed tab")]
		public void ThenTheOrderSStatusIsInTheProcessedTab(string status)
		{
			TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            TreasuryPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);

			// Logout
			LoginPage.ClickLogoutButton();

			// Login as GMS user
			LoginPage.FillUsername("YonderGMS");
			LoginPage.FillPassword("Ab12345678!");
			LoginPage.ClickLoginButton();
		}

		[Then(@"the order's status is ""(.*)"" in the today’s request")]
		public void ThenTheOrderSStatusIsInTheTodaySRequest(string status)
		{
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
		}

        [When(@"the override status for ""(.*)"" is ""(.*)""")]
        public void WhenTheOverrideStatusForIs(string overrideText, string overrideStatus)
        {
            InboxPage.SelectInboxMenuItem();
            InboxPage.SelectAllTab();
            InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
            OverridesDetailPage.Validate().ValidateOverrideStatusInMyDepartmentTable(overrideText, overrideStatus);
            OverridesDetailPage.Validate().ValidateOverrideStatusInAllTable(overrideText, overrideStatus);
        }

		[Then(@"the ""(.*)"" override ""(.*)"" is displayed with status ""(.*)""")]
		public void ThenTheOverrideIsDisplayedWithStatus(string department, string overrideText, string overrideStatus)
		{
            HistoryPage.SwitchToNewTab();
			OverridesDetailPage.Validate().ValidateOverrideStatusInAllTable(overrideText, overrideStatus);
            OverridesDetailPage.Validate().ValidateOverrideDepartmentInAllTable(overrideText, department);
            OverridesDetailPage.Validate().ValidateOverrideNumber(1);
		}

		[Then(@"the order should appear with ""(.*)"" status in History")]
		public void ThenTheOrderShouldAppearWithStatusInHistory(string status)
		{
			HistoryPage.SelectHistoryMenuItem();
            HistoryPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
		}

		[Then(@"the ""(.*)"" correct overides are displayed")]
		public void ThenTheCorrectOveridesAreDisplayed(int numberOverrides, Table overridesTable)
		{
            HistoryPage.SwitchToNewTab();

			foreach (var row in overridesTable.Rows)
			{
				OverridesDetailPage.Validate().ValidateOverrideStatusInAllTable(row["override"], row["status"]);
                OverridesDetailPage.Validate().ValidateOverrideList(row["department"], row["override"]);
				OverridesDetailPage.Validate().ValidateOverrideNumber(numberOverrides);
			}
		}

        [Then(@"the override status for ""(.*)"" remains ""(.*)""")]
        public void ThenTheOverrideStatusForRemains(string overrideText, string overrideStatus)
        {
            OverridesDetailPage.Validate().ValidateOverrideStatusInMyDepartmentTable(overrideText, overrideStatus);
            OverridesDetailPage.Validate().ValidateOverrideStatusInAllTable(overrideText, overrideStatus);
        }

        [Then(@"a mandatory field validation message is displayed")]
        public void ThenAMandatoryFieldValidationMessageIsDisplayed()
        {
            OverridesDetailPage.Validate().ValidateMandatoryFieldMessageIsDisplayed("Mandatory must be fulfilled");
        }

        [Then(@"The Book button is disabled")]
        public void ThenTheBookButtonIsDisabled()
        {
            RequestRatePage.Validate().ValidateBookButtonIsDisabled();
        }

        [When(@"the user logs into the TOM application as a ""(.*)""")]
        public void WhenTheUserLogsIntoTheTOMApplicationAsA(string userType)
        {
            // WORKAROUND for Inbox page overlay
            Thread.Sleep(3000);

            // Check the Login state and if necessary Logout
            if (LoginPage.IsUserLoggedIn())
            {
                LoginPage.ClickLogoutButton();
            }

			LoginPage.FillUsername(TomData.Users[userType].Username);
			LoginPage.FillPassword(TomData.Users[userType].Password);
			LoginPage.ClickLoginButton();             
        }

        [Then(@"the user logs out from the TOM application")]
        public void ThenTheUserLogsOutFromTheTOMApplication()
        {
            LoginPage.ClickLogoutButton();
        }

        [Given(@"I open the Processed tab")]
        public void GivenIOpenTheProcessedTab()
        {
            TreasuryPage.SelectProcessedTab();
        }

        [When(@"I download the Excel file")]
        public void WhenIDownloadTheExcelFile()
        {
            TreasuryPage.DownloadExcelFile();
            DateTime currentDateTime = DateTime.Now;
            DateTime currentDateTimeAlt = currentDateTime.AddSeconds(1);
            scenarioContext.Add("CurrentDateTime", currentDateTime.ToString("dd-MM-yyyy HHmmss"));
            scenarioContext.Add("CurrentDateTimeAlt", currentDateTimeAlt.ToString("dd-MM-yyyy HHmmss"));
        }

        [Then(@"the file is saved in the downloads folder")]
        public void ThenTheFileIsSavedInTheDownloadsFolder()
        {
            string fileName = "TodayProcessedOrders " + scenarioContext["CurrentDateTime"].ToString() 
                            + ".xlsx";
            string fileNameAlt = "TodayProcessedOrders " + scenarioContext["CurrentDateTimeAlt"].ToString()
                            + ".xlsx";
            TreasuryPage.Validate().ValidateDownloadedFile(fileName, fileNameAlt);
        }
    }
}