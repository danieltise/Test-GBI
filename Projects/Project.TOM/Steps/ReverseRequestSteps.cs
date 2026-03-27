using Project.Tom.Pages;
using TechTalk.SpecFlow;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Project.Tom.Selectors;

namespace Project.Tom.Steps
{
	[Binding]
	public class ReverseRequestSteps 
    {
        private readonly ScenarioContext scenarioContext;

        public ReverseRequestSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
		private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();
        private ServiceCenterPage ServiceCenterPage = new ServiceCenterPage();
        private InboxPage InboxPage = new InboxPage();
        private OverridesDetailPage OverridesDetailPage = new OverridesDetailPage();
		private HistoryPage HistoryPage = new HistoryPage();

		[Given(@"I have an executed ""(.*)"" order with ""(.*)"" status, in Today's Requests")]
		public async Task GivenIHaveAnExecutedOrderWithStatusInTodaySRequests(string user, string status)
		{
            var orderDetails = TomData.departments[user];
            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");
            string currency = orderDetails.Currency[status];
                if (string.IsNullOrWhiteSpace(currency) || currency.Length < 6)
                    throw new ArgumentException($"Invalid currency value for status '{status}': '{currency}'");
            
                string csold = currency.Substring(0, 3);
                string cbuy  = currency.Substring(3, 3);
            
                string orderNumber;
            
                if (user.Equals("GMSuser", StringComparison.OrdinalIgnoreCase))
                {
                    orderNumber = await RequestRatePage.GenerateRequest(
                        orderDetails.Amount,
                        orderDetails.User.Username,
                        TomData.CustomerName.ReverseCustomerGMS,
                        csold,
                        cbuy);
                }
                else
                {
                    orderNumber = await RequestRatePage.GenerateRequest(
                        orderDetails.Amount,
                        orderDetails.User.Username,
                        orderDetails.Customer,
                        csold,
                        cbuy);
                }
            
			scenarioContext.Add("OrderNumber", orderNumber);
            scenarioContext.Add("Status", status);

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
			LoginPage.FillUsername(orderDetails.User.Username);
			LoginPage.FillPassword(orderDetails.User.Password);
			LoginPage.ClickLoginButton();

			// Accept the rate
            RequestRatePage.OpenRequestDetailsById(orderNumber);
			RequestRatePage.AcceptRate();

            if (!(user.Equals("GMSuser")))
            {
                RequestRatePage.Validate().ValidateBookButtonIsDisabled();
            }

            switch (status)
            {
                case TomData.Status.Finalized:
                    RequestRatePage.TypeCustomerRate(orderDetails.ReverseOverrideRate);
                    RequestRatePage.BookRate();
                    break;
                case TomData.Status.Error:
					// Book the order
                    RequestRatePage.TypeCustomerRate(orderDetails.CustomerRate);
					RequestRatePage.BookRate();
                    break;
				case TomData.Status.Overrides:
					// Book the order
					RequestRatePage.TypeCustomerRate(orderDetails.OverrideRate);
					RequestRatePage.BookRate();
					break;
				case TomData.Status.Executed:
					break;

                case TomData.Status.OnHold:
					// Book the order
					RequestRatePage.TypeCustomerRate(orderDetails.OverrideRate);
					RequestRatePage.BookRate();

                    // Put order on hold
					LoginPage.ClickLogoutButton();

					// Login as CS user
					LoginPage.FillUsername(TomData.CSUser.Username);
					LoginPage.FillPassword(TomData.CSUser.Password);
					LoginPage.ClickLoginButton();

                    InboxPage.SelectInboxMenuItem();
                    InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                    OverridesDetailPage.OrderOnHold();

                    LoginPage.ClickLogoutButton();

					// Login as GMS user
					LoginPage.FillUsername(orderDetails.User.Username);
					LoginPage.FillPassword(orderDetails.User.Password);
					LoginPage.ClickLoginButton();
                    break;
            }

            RequestRatePage.Validate().ValidateRequestStatusById(
                scenarioContext["OrderNumber"].ToString() ??string.Empty, status.ToUpper());
			// Logout
			LoginPage.ClickLogoutButton();
		}

		[Given(@"I have a reversed ""(.*)"" order")]
		public async Task GivenIHaveAReversedOrder(string user)
		{
			var orderDetails = TomData.departments[user];
            scenarioContext.Add("Status", TomData.Status.Executed);
            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");
			string currency = orderDetails.Currency[scenarioContext["Status"].ToString() ??string.Empty];

			string orderNumber = await RequestRatePage.GenerateRequest(
				orderDetails.Amount, orderDetails.User.Username, orderDetails.Customer,
				currency.Substring(0, 3),
				currency.Substring(3, 3));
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
			LoginPage.FillUsername(orderDetails.User.Username);
			LoginPage.FillPassword(orderDetails.User.Password);
			LoginPage.ClickLoginButton();

			// Accept the rate
			RequestRatePage.OpenRequestDetailsById(orderNumber);
			RequestRatePage.AcceptRate();

            //Reverse the order
            RequestRatePage.ReverseOrder();
            RequestRatePage.FillReverseRemark("test");
			RequestRatePage.ReverseOrder();
			RequestRatePage.SwitchToPopup();
			RequestRatePage.AcceptReversePopup();
			RequestRatePage.SwitchToMainFrame();

            // Logout
            Thread.Sleep(1000);
            LoginPage.ClickLogoutButton();
		}

		[Given(@"I have a reversed ""(.*)"" order with ""(.*)"" status")]
		public async Task GivenIHaveAReversedOrderWithStatus(string user, string status)
		{
			var orderDetails = TomData.departments[user];
            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");
            string currency = orderDetails.Currency[status];
            if (string.IsNullOrWhiteSpace(currency) || currency.Length < 6)
                throw new ArgumentException($"Invalid currency value for status '{status}': '{currency}'");
        
            string csold = currency.Substring(0, 3);
            string cbuy  = currency.Substring(3, 3);
        
            string orderNumber;
        
            if (user.Equals("GMSuser", StringComparison.OrdinalIgnoreCase))
            {
                orderNumber = await RequestRatePage.GenerateRequest(
                    orderDetails.Amount,
                    orderDetails.User.Username,
                    TomData.CustomerName.ReverseCustomerGMS,
                    csold,
                    cbuy);
            }
            else
            {
                orderNumber = await RequestRatePage.GenerateRequest(
                    orderDetails.Amount,
                    orderDetails.User.Username,
                    orderDetails.Customer,
                    csold,
                    cbuy);
            }

			scenarioContext.Add("OrderNumber", orderNumber);
			scenarioContext.Add("Status", status);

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
			LoginPage.FillUsername(orderDetails.User.Username);
			LoginPage.FillPassword(orderDetails.User.Password);
			LoginPage.ClickLoginButton();

			// Accept the rate
			RequestRatePage.OpenRequestDetailsById(orderNumber);
			RequestRatePage.AcceptRate();

			switch (status)
			{
				case TomData.Status.Finalized:
                    RequestRatePage.TypeCustomerRate(orderDetails.ReverseOverrideRate);
                    RequestRatePage.BookRate();
                    RequestRatePage.OpenRequestDetailsById(orderNumber);
                    break;
                case TomData.Status.Error:
					// Book the order
					RequestRatePage.TypeCustomerRate(orderDetails.CustomerRate);
					RequestRatePage.BookRate();
					break;
				case TomData.Status.Overrides:
					// Book the order
					RequestRatePage.TypeCustomerRate(orderDetails.OverrideRate);
					RequestRatePage.BookRate();
					break;
				case TomData.Status.Executed:
					break;
				case TomData.Status.OnHold:
					// Book the order
					RequestRatePage.TypeCustomerRate(orderDetails.OverrideRate);
					RequestRatePage.BookRate();

					// Put order on hold
					LoginPage.ClickLogoutButton();

					// Login as CS user
					LoginPage.FillUsername(TomData.CSUser.Username);
					LoginPage.FillPassword(TomData.CSUser.Password);
					LoginPage.ClickLoginButton();

					InboxPage.SelectInboxMenuItem();
					InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
					OverridesDetailPage.OrderOnHold();

					LoginPage.ClickLogoutButton();

					// Login as GMS user
					LoginPage.FillUsername(orderDetails.User.Username);
					LoginPage.FillPassword(orderDetails.User.Password);
					LoginPage.ClickLoginButton();
					break;
			}

			RequestRatePage.Validate().ValidateRequestStatusById(
				scenarioContext["OrderNumber"].ToString() ??string.Empty, status.ToUpper());

            //Reverse the order
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
			RequestRatePage.ReverseOrder();
			RequestRatePage.FillReverseRemark("test");
			RequestRatePage.ReverseOrder();
			RequestRatePage.SwitchToPopup();
			RequestRatePage.AcceptReversePopup();
			RequestRatePage.SwitchToMainFrame();

            // Logout
            Thread.Sleep(1000);
            LoginPage.ClickLogoutButton();
		}

		[When(@"I open the order from the Today's Requests")]
		public void WhenIOpenTheOrderFromTheTodaySRequests()
		{
			RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
		}

		[When(@"I open the ""(.*)"" Reversal order from the Requests tab")]
		public void WhenIOpenTheReversalOrderFromTheRequestsTab(string user)
		{
            TreasuryPage.Validate().ValidateRequestTypeById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "Reversal");
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
		}

		[When(@"the ""(.*)"" order's details are displayed")]
		public void WhenTheOrderSDetailsAreDisplayed(string user)
		{
            var orderDetails = TomData.departments[user];
            var status  = scenarioContext["Status"].ToString() ??string.Empty;
            if (user.Equals("GMSuser"))
            {
                RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.ReverseCustomerGMS);
            }
            else
            {
                RequestRatePage.Validate().ValidateRequestSummaryCustomer(orderDetails.Customer);
            }

            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");

            RequestRatePage.Validate().ValidateRequestSummary(
                orderDetails.Currency[status], orderDetails.Action, 
                orderDetails.Amount.ToString(), orderDetails.Currency[status].Substring(3, 3));
            RequestRatePage.Validate().ValidateRequestSummaryDate(
                orderDetails.OrderDate, orderDetails.OrderT);
		}

		[Then(@"the order details, dealer rate, ""(.*)"" remark, TRuser remark and deal date are displayed")]
		public void ThenTheOrderDetailsDealerRateRemarkTRuserRemarkAndDealDateAreDisplayed(string user)
		{
            var orderDetails = TomData.departments[user];

            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");
            
            string currencyPair = orderDetails.Currency[scenarioContext["Status"].ToString() ??string.Empty];
            TreasuryPage.Validate().ValidateCurrencyPair(currencyPair.Substring(3, 3) + currencyPair.Substring(0, 3));
            TreasuryPage.Validate().ValidateRequestSummary(
                currencyPair, orderDetails.Action,
                orderDetails.Amount.ToString(), currencyPair.Substring(3, 3));
            TreasuryPage.Validate().ValidateRequestSummaryDate(
                orderDetails.OrderDate, orderDetails.OrderT);
            TreasuryPage.Validate().ValidateQuote(TomData.TreasuryUser.DealerRate);
            TreasuryPage.Validate().ValidateFORemark("test");
		}

		[When(@"I REVERSE the order")]
		public void WhenIREVERSETheOrder()
		{
			RequestRatePage.ReverseOrder();
		}

        [When(@"I press the Reverse button")]
        public void WhenIPressReverseButton()
        {
            RequestRatePage.ReverseOrder();
        }

        [Then(@"I press the Reverse button")]
        public void ThenIPressReverseButton()
        {
            RequestRatePage.ReverseOrder();
        }

        [Then(@"I cancel the popup with warning message '(.*)'")]
        public void ThenICancelThePopupWithWarningMessage(string warningMessage)
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateReverseWarningMessage(warningMessage);
            RequestRatePage.RejectReversePopup();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"a mandatory remark field will be opened")]
		public void ThenAMandatoryRemarkFieldWillBeOpened()
		{
            RequestRatePage.Validate().ValidateMandatoryReverseRemark();
		}

		[Then(@"I fill the remark field")]
		public void ThenIFillTheRemarkField()
		{
			RequestRatePage.FillReverseRemark("test");
		}

		[Then(@"I do not fill the remark field")]
		public void ThenIDoNotFillTheRemarkField()
		{
            //Remark field is left empty.
		}

		[Then(@"I REVERSE the order")]
		public void ThenIREVERSEButton()
		{
			RequestRatePage.ReverseOrder();
			RequestRatePage.SwitchToPopup();
			RequestRatePage.AcceptReversePopup();
			RequestRatePage.SwitchToMainFrame();
		}

		[Then(@"the ""(.*)"" order is displayed in the Today's Requests correctly with the status ""(.*)""")]
		public void ThenTheOrderIsDisplayedInTheTodaySRequestsCorrectlyWithTheStatus(string user, string status)
		{
			RequestRatePage.Validate().ValidateRequestStatusById(
                scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
		}

		[Then(@"I am not able to request the reverse")]
		public void ThenIAmNotAbleToRequestTheReverse()
		{
            RequestRatePage.Validate().ValidateReverseDisabled();
		}

		[Then(@"an optional remark field will be opened")]
		public void ThenAnOptionalRemarkFieldWillBeOpened()
		{
            TreasuryPage.Validate().ValidateTRRemarkDisplayed();
		}

		[Then(@"""(.*)"" the remark field")]
		public void ThenTheRemarkField(string action)
		{
			switch (action)
            {
                case "fill":
                    TreasuryPage.EnterRemark("TR remark");
                    break;
                case "do not fill":
                    break;
            }
		}

		[Then(@"I accept the reverse request")]
		public void ThenIAcceptTheReverseRequest()
		{
			TreasuryPage.ApproveReversal();
            string reversalDateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            scenarioContext.Add("reversalDateTime", reversalDateTime);
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
		}

        [Then(@"I reject the reverse request")]
        public void ThenIRejectTheReverseRequest()
        {
            TreasuryPage.RejectReversal();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

		[Then(@"the ""(.*)"" order’s status is updated as ""(.*)""")]
		public void ThenTheOrderSStatusIsUpdatedAs(string user, string status)
		{
            var department = TomData.departments[user];
			TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestStatusById(
                scenarioContext["OrderNumber"].ToString() ??string.Empty, status);

            //Logout and login with order's user
            LoginPage.ClickLogoutButton();
			LoginPage.FillUsername(department.User.Username);
            LoginPage.FillPassword(department.User.Password);
			LoginPage.ClickLoginButton();
		}

		[Then(@"the ""(.*)"" order’s status remains ""(.*)""")]
		public void ThenTheOrderSStatusRemains(string user, string status)
		{
			TreasuryPage.SelectProcessedTab();
			TreasuryPage.Validate().ValidateRequestStatusById(
				scenarioContext["OrderNumber"].ToString() ??string.Empty, status.ToUpper());
		}

        [Then(@"the order's ID is removed from History for ""(.*)"" status")]
        public void ThenTheOrderSIDIsRemovedFromHistoryForStatus(string status)
        {
            if ((status.Equals(TomData.Status.Overrides)) || (status.Equals(TomData.Status.OnHold)))
            {
                HistoryPage.SelectHistoryMenuItem();
                HistoryPage.Validate().ValidateRequestT24IdDeleted(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            }
        }

        [Then(@"I open the order's details from the History page")]
        public void ThenIOpenTheOrderSDetailsFromTheHistoryPage()
        {
            HistoryPage.SelectHistoryMenuItem();
            HistoryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the order’s details contain the ""(.*)"" and TR users’ remarks, the reverse date and time and the user name for reversal")]
        public void ThenTheOrderSDetailsContainTheFOAndTRUsersRemarksTheReverseDateAndTimeAndTheUserNameForReversal(string user)
        {
            HistoryPage.SwitchToNewTab();

            switch (user)
            {
                case "GMSuser":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.GMSUser.Username, "test");
                    break;
                case "ISuser":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.ISUser.Username, "test");
                    break;
                case "CMuser":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.CMUser.Username, "test");
                    break;
                case "TF1user":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.TF1User.Username, "test");
                    break;
                case "TF2user":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.TF2User.Username, "test");
                    break;
                case "TF3user":
                    OverridesDetailPage.Validate().ValidateReversalDetails(TomData.TF3User.Username, "test");
                    break;
                default:
                    break;
            }

            OverridesDetailPage.Validate().ValidateReversalDetails
                (TomData.TRUser.Username, "TR remark", "Approved", scenarioContext["reversalDateTime"].ToString() ??string.Empty);
        }

        [Then(@"I open the order from the Inbox page")]
        public void ThenIOpenTheOrderFromTheInboxPage()
        {
            InboxPage.SelectInboxMenuItem();
            InboxPage.SelectPendingTab();

            string firstDepForOverrideApproval = 
                InboxPage.Validate().GetOverrideDepartmentsById(scenarioContext["OrderNumber"].ToString() ??string.Empty).Split(',')[0];
            NUnit.Framework.TestContext.Out.WriteLine("First Department for override approval is: {0}", firstDepForOverrideApproval);

            LoginPage.ClickLogoutButton();

            switch (firstDepForOverrideApproval)
            {
                case "GMS":
                    LoginPage.FillUsername(TomData.GMSUser.Username);
                    LoginPage.FillPassword(TomData.GMSUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "IS":
                    LoginPage.FillUsername(TomData.ISUser.Username);
                    LoginPage.FillPassword(TomData.ISUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "CM":
                    LoginPage.FillUsername(TomData.CMUser.Username);
                    LoginPage.FillPassword(TomData.CMUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "TF1":
                    LoginPage.FillUsername(TomData.TF1User.Username);
                    LoginPage.FillPassword(TomData.TF1User.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "TF3":
                    LoginPage.FillUsername(TomData.TF3User.Username);
                    LoginPage.FillPassword(TomData.TF3User.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "MO":
                    LoginPage.FillUsername(TomData.MOUser.Username);
                    LoginPage.FillPassword(TomData.MOUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "CS":
                    LoginPage.FillUsername(TomData.CSUser.Username);
                    LoginPage.FillPassword(TomData.CSUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "CCD":
                    LoginPage.FillUsername(TomData.CCDUser.Username);
                    LoginPage.FillPassword(TomData.CCDUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                case "TBO":
                    LoginPage.FillUsername(TomData.TBOUser.Username);
                    LoginPage.FillPassword(TomData.TBOUser.Password);
                    LoginPage.ClickLoginButton();
                    break;
                default:
                    break;
            }
            InboxPage.SelectInboxMenuItem();
            InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"I approve the override")]
        public void ThenIApproveTheOverride()
        {
            OverridesDetailPage.FillInRemark();
            OverridesDetailPage.ApproveOverride();
        }

        [Then(@"I receive a warning message ""(.*)""")]
        public void ThenIReceiveAWarningMessage(string warningMessage)
        {
            OverridesDetailPage.Validate().ValidateWarningMessage(warningMessage);
        }

        [Then(@"The order remains in ""(.*)"" status")]
        public void ThenTheOrderRemainsInPENDINGStatus(string status)
        {
            OverridesDetailPage.BackToInbox();
            InboxPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }
    }
}
