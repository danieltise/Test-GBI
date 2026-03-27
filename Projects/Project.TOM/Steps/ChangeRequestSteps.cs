using Project.Tom.Pages;
using TechTalk.SpecFlow;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Project.Tom.Steps
{
    [Binding]
    public class ChangeRequestSteps
    {
        private readonly ScenarioContext scenarioContext;

        public ChangeRequestSteps(ScenarioContext scenarioContext)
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


        [Then(@"I change the ""(.*)"", ""(.*)"" and ""(.*)""")]
        public void ThenIChangeTheAnd(string customerName, string portofolio, string customerRate)
        {
            RequestRatePage.ClearCustomerName();
            RequestRatePage.TypeCustomerName(customerName);
            RequestRatePage.SelectCustomerName();
            RequestRatePage.SelectPortofolio(portofolio);
            RequestRatePage.ClearCustomerRate();
            RequestRatePage.TypeCustomerRate(customerRate);
        }

        [Then(@"I press the Rebook button")]
        public void ThenIPressTheRebookButton()
        {
            RequestRatePage.RebookOrder();
        }

        [Then(@"I am not able to press the Rebook button")]
        public void ThenIAmNotAbleToPressTheRebookButton()
        {
            RequestRatePage.Validate().ValidateRebookDisabled();
        }

        [Then(@"I Rebook the order")]
        public void ThenIRebookTheOrder()
        {
            RequestRatePage.RebookOrder();
            RequestRatePage.SwitchToPopup();
            RequestRatePage.AcceptReversePopup();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"the new ""(.*)"" order is displayed in the Today's Requests correctly with the status ""(.*)""")]
        public void ThenTheNewOrderIsDisplayedInTheTodaySRequestsCorrectlyWithTheStatus(string user, string status)
        {
            if (status != "NO QUOTE")
            {
                RequestRatePage.WaitForNotification();
            }
            
            double newOrderNumber = 0;
            if (scenarioContext.TryGetValue("NewOrderNumber", out newOrderNumber))
            {
                RequestRatePage.Validate().ValidateRequestStatusById(
                    newOrderNumber.ToString(), status.ToUpper());
            }
            else
            {
                newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
                RequestRatePage.Validate().ValidateRequestStatusById(
                    newOrderNumber.ToString(), status.ToUpper());
            }
        }

        [Then(@"I change in the order details with")]
        public void ThenIChangeInTheOrderDetailsWith(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["action"]);
                RequestRatePage.FillInAmount(row["amount"]);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.SelectButton(row["date"]);
                RequestRatePage.Validate().ValidateRequestSummary(row["currency"], row["action"], row["amount"], row["type"]);
            }
        }

        [Given(@"I have a changed ""(.*)"" order with ""(.*)"" status")]
        public async Task GivenIHaveAChangedOrderWithStatus(string user, string status)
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

            // Login as FO user
            LoginPage.FillUsername(orderDetails.User.Username);
            LoginPage.FillPassword(orderDetails.User.Password);
            LoginPage.ClickLoginButton();

            // Accept the rate
            RequestRatePage.OpenRequestDetailsById(orderNumber);
            RequestRatePage.AcceptRate();
            RequestRatePage.WaitForNotification();

            switch (status)
            {
                case TomData.Status.Finalized:
                    // Book the order
                    RequestRatePage.TypeCustomerRate(orderDetails.ReverseOverrideRate);
                    RequestRatePage.BookRate();
                    RequestRatePage.OpenRequestDetailsById(orderNumber);
                    break;
                case TomData.Status.Error:
                    // Book the order
                    RequestRatePage.TypeCustomerRate(orderDetails.CustomerRate);
                    RequestRatePage.BookRate();
                    RequestRatePage.OpenRequestDetailsById(orderNumber);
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
                    InboxPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                    OverridesDetailPage.OrderOnHold();

                    LoginPage.ClickLogoutButton();

                    // Login as FO user
                    LoginPage.FillUsername(orderDetails.User.Username);
                    LoginPage.FillPassword(orderDetails.User.Password);
                    LoginPage.ClickLoginButton();
                    break;
            }

            RequestRatePage.Validate().ValidateRequestStatusById(
                scenarioContext["OrderNumber"].ToString()?? string.Empty, status.ToUpper()?? string.Empty);

            //Change order details
            RequestRatePage.ReverseOrder();
            RequestRatePage.SelectCurrencyPair(TomData.ChangedOrder.currencyPairChanged);
            RequestRatePage.SelectButton(TomData.ChangedOrder.buySellChanged);
            RequestRatePage.ClearAmount();
            RequestRatePage.FillInAmount(TomData.ChangedOrder.amountChanged);
            RequestRatePage.SelectButton(TomData.ChangedOrder.typeChanged);
            RequestRatePage.SelectButton(TomData.ChangedOrder.valueDateChanged);

            //Rebook the order
            RequestRatePage.FillReverseRemark("test");
            RequestRatePage.RebookOrder();
            RequestRatePage.SwitchToPopup();
            RequestRatePage.AcceptReversePopup();
            RequestRatePage.SwitchToMainFrame();

            // Logout
            Thread.Sleep(1000);
            LoginPage.ClickLogoutButton();
        }

        [When(@"I open the ""(.*)"" Changed order from the Requests tab")]
        public void WhenIOpenTheChangedOrderFromTheRequestsTab(string user)
        {
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            scenarioContext.Add("NewOrderNumber", newOrderNumber);
            TreasuryPage.Validate().ValidateRequestTypeById(scenarioContext["NewOrderNumber"].ToString()?? string.Empty, "Change");
            TreasuryPage.OpenRequestDetails(scenarioContext["NewOrderNumber"].ToString()?? string.Empty);
        }

        [Then(@"I press the No Quote button for ""(.*)""")]
        public void ThenIPressTheNoQuoteButtonFor(string user)
        {
            var orderDetails = TomData.departments[user];

            //No Quote
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            TreasuryPage.NoQuote();
            TreasuryPage.Validate().ValidateRequestRequested(newOrderNumber.ToString());

            // Logout
            LoginPage.ClickLogoutButton();

            // Login as FO user
            LoginPage.FillUsername(orderDetails.User.Username);
            LoginPage.FillPassword(orderDetails.User.Password);
            LoginPage.ClickLoginButton();
        }

        [Then(@"I accept the quoted changed order for ""(.*)""")]
        public void ThenIAcceptTheQuotedChangedOrderFor(string user)
        {
            var orderDetails = TomData.departments[user];

            //Log out as a TR user
            LoginPage.ClickLogoutButton();

            //Log in with a FO user
            LoginPage.FillUsername(orderDetails.User.Username);
            LoginPage.FillPassword(orderDetails.User.Password);
            LoginPage.ClickLoginButton();

            RequestRatePage.OpenRequestDetailsById(scenarioContext["NewOrderNumber"].ToString()?? string.Empty);
            RequestRatePage.AcceptRate();
        }

        [When(@"I will quote the change request")]
        public void WhenIWillQuoteTheChangeRequest()
        {
            TreasuryPage.TypeDealerRate(TomData.TreasuryUser.DealerRate);
            TreasuryPage.TypeExpiryTime(TomData.TreasuryUser.ExpiryTime);
            TreasuryPage.QuoteRate();

            string reversalDateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            scenarioContext.Add("reversalDateTime", reversalDateTime);

            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["NewOrderNumber"].ToString()?? string.Empty);
        }


        [Then(@"the order’s details contain the ""(.*)"" and TR users’ remarks, the reverse date and time and the user name for changed")]
        public void ThenTheOrderSDetailsContainTheAndTRUsersRemarksTheReverseDateAndTimeAndTheUserNameForChanged(string user)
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
                (TomData.TRUser.Username, "", "Approved", scenarioContext["reversalDateTime"].ToString()?? string.Empty);
        }

        [When(@"I open the initial order from Today's Request")]
        public void WhenIOpenTheInitialOrderFromTodaySRequest()
        {
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }

        [Then(@"I cannot Rebook the order")]
        public void ThenICannotRebookTheOrder()
        {
            RequestRatePage.Validate().ValidateRebookNotVisible();
        }

        [When(@"I open the changed order from Today's Request")]
        public void WhenIOpenTheChangedOrderFromTodaySRequest()
        {
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            RequestRatePage.OpenRequestDetailsById(newOrderNumber.ToString());
        }

        [Then(@"the order details, dealer rate, ""(.*)"" remark, TRuser remark and deal date are displayed for both orders")]
        public void ThenTheOrderDetailsDealerRateRemarkTRuserRemarkAndDealDateAreDisplayedForBothOrders(string user)
        {
            //Validate data for the changed order
            TreasuryPage.Validate().ValidateCurrencyPairChanged(TomData.ChangedOrder.currencyPairChanged);
            TreasuryPage.Validate().ValidateRequestSummaryChanged(
               TomData.ChangedOrder.currencyPairChanged, TomData.ChangedOrder.buySellChanged,
                TomData.ChangedOrder.amountChanged, TomData.ChangedOrder.typeChanged);

            //Validate data for the initial order
            TreasuryPage.Validate().ValidateFORemarkChanged("test");
            TreasuryPage.Validate().ValidateDealerRateChanged(TomData.TreasuryUser.DealerRate + "00");

            var orderDetails = TomData.departments[user];
            if (orderDetails.Currency == null)
            throw new InvalidOperationException("Currency dictionary is not initialized.");
            string currencyPair = orderDetails.Currency[scenarioContext["Status"].ToString()?? string.Empty];
            TreasuryPage.Validate().ValidateCurrencyPairInitial(currencyPair.Substring(3, 3) + currencyPair.Substring(0, 3));
            TreasuryPage.Validate().ValidateRequestSummaryInitial(
                currencyPair, orderDetails.Action,
                orderDetails.Amount.ToString(), currencyPair.Substring(3, 3));
        }

    }
}
