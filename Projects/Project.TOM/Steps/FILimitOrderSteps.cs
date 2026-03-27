using Project.Tom.Pages;
using System;
using System.Globalization;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    public class FILimitOrderSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FILimitOrderSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();
        private HistoryPage HistoryPage = new HistoryPage();

        [When(@"I select type of order as ""(.*)""")]
        public void WhenISelectTypeOfOrderAs(string limit)
        {
            RequestRatePage.RequestPriceButtonEnabled();
            RequestRatePage.SelectButton(limit);
        }

        [When(@"I place the order")]
        public void WhenIPlaceTheOrder()
        {
            RequestRatePage.PlaceOrder();
        }

        [When(@"I fill the FI order details with ""(.*)""")]
        public void WhenIFillTheFIOrderDetailsWith(string limitPrice)
        {
            RequestRatePage.TypeLimitPrice(limitPrice);
        }

        [When(@"I select the Order Type as ""(.*)""")]
        public void WhenISelectTheOrderTypeAs(string orderType)
        {
            RequestRatePage.SelectOrderType(orderType);
        }

        [When(@"the limit expiry date is disabled")]
        public void WhenTheLimitExpiryDateIsDisabled()
        {
            RequestRatePage.PlaceOrderButtonEnabled();
            RequestRatePage.Validate().ValidateLimitExpiryDateIsDisabled();
        }

        [When(@"the limit expiry time is disabled")]
        public void WhenTheLimitExpiryTimeIsDisabled()
        {
            RequestRatePage.PlaceOrderButtonEnabled();
            RequestRatePage.Validate().ValidateLimitExpiryTimeIsDisabled();
        }

        [When(@"I select current calendar day as FI Limit Expiry Date")]
        public void WhenISelectCurrentCalendarDayAsFILimitExpiryDate()
        {
            RequestRatePage.SelectFICurrentCalendarLimitExpiryDate();
        }

        [Then(@"the limit Request Summary contains the correct details")]
        public void ThenTheLimitRequestSummaryContainsTheCorrectDetails(Table quoteDetails)
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);

            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityID(row["SM ID"]);
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityName(row["Security name"]);
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityISIN(row["ISIN"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryMaturity(row["Maturity"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryCouponRate(row["Coupon rate%"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryNominal(row["Nominal"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitPrice(row["Limit Price"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryTime(row["Limit Expiry Time"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryDate();
                RequestRatePage.Validate().ValidateFIRequestSummaryChannel(row["Channel"]);
            }
        }

        [Given(@"I have a ""(.*)"" FI Limit order")]
        public void GivenIHaveAFILimitOrder(string userType)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select security
            RequestRatePage.TypeSecurity(TomData.FILImitOrder.SecurityID);
            Thread.Sleep(1000);
            RequestRatePage.SelectSecurity(TomData.FILImitOrder.SecurityID);

            //Select order details
            RequestRatePage.SelectButton(TomData.FILImitOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FILImitOrder.Nominal);
            RequestRatePage.RequestPriceButtonEnabled();
            RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
            RequestRatePage.TypeLimitPrice(TomData.FILImitOrder.LimitPrice);

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [Given(@"I have a ""(.*)"" FI Limit order with new security ""(.*)""")]
        public void GivenIHaveAFILimitOrderWithNewSecurity(string userType, string newSecurity)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select new security
            RequestRatePage.SelectNewSecurity();
            RequestRatePage.TypeNewSecurity(newSecurity);

            //Select order details
            RequestRatePage.SelectButton(TomData.FILImitOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FILImitOrder.Nominal);
            RequestRatePage.RequestPriceButtonEnabled();
            RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
            RequestRatePage.TypeLimitPrice(TomData.FILImitOrder.LimitPrice);

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [Given(@"I have an accepted ""(.*)"" FI Limit order with the following details")]
        public void GivenIHaveAnAcceptedFILimitOrderWithTheFollowingDetails(string userType, Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select security
            RequestRatePage.TypeSecurity(TomData.FILImitOrder.SecurityID);
            Thread.Sleep(1000);
            RequestRatePage.SelectSecurity(TomData.FILImitOrder.SecurityID);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["nominal"]);
                RequestRatePage.RequestPriceButtonEnabled();
                RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
                RequestRatePage.TypeLimitPrice(row["limit price"]);
                RequestRatePage.SelectOrderType(row["order type"]);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the FI limit request summary is filled in with the copied data")]
        public void ThenTheFILimitRequestSummaryIsFilledInWithTheCopiedData()
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityID(TomData.FILImitOrder.SecurityID);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityName(TomData.FILImitOrder.SecurityName);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityISIN(TomData.FILImitOrder.SecurityISIN);
            RequestRatePage.Validate().ValidateFIRequestSummaryMaturity(TomData.FILImitOrder.RequestSummaryMaturity);
            RequestRatePage.Validate().ValidateFIRequestSummaryCouponRate(TomData.FILImitOrder.RequestSummaryCouponRate);
            RequestRatePage.Validate().ValidateFIRequestSummaryNominal(TomData.FILImitOrder.RequestSummaryNominal);
            RequestRatePage.Validate().ValidateFIRequestSummaryLimitPrice(TomData.FILImitOrder.RequestSummaryLimitPrice);
            RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryTime(TomData.FILImitOrder.RequestSummaryLimitExpiryTime);
            RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryDate();
            RequestRatePage.Validate().ValidateFIRequestSummaryChannel(TomData.FILImitOrder.RequestSummaryChannel);
        }

        [When(@"I open the FI order from the Today's Requests")]
        public void WhenIOpenTheFIOrderFromTheTodaySRequests()
        {
           RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the Customer Order Details FI Limit Order contains the correct details for New Security")]
        public void ThenTheCustomerOrderDetailsFILimitOrderContainsTheCorrectDetailsForNewSecurity()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            TreasuryPage.Validate().ValidateFIRequestSummarySecurityID(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityName(TomData.FILImitOrder.SecurityNameNew);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityISIN(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryMaturity(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryCouponRate(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryNominal(TomData.FILImitOrder.RequestSummaryNominalNewSecurity);
            TreasuryPage.Validate().ValidateFIRequestSummaryLimitPrice(TomData.FILImitOrder.LimitPrice);
            TreasuryPage.Validate().ValidateFIRequestSummaryOrderType(TomData.FILImitOrder.RequestSummaryOrderType);
            TreasuryPage.Validate().ValidateFIRequestSummaryLimitExpiry(DateTime.Now.ToString("dd-MM-yyyy") + " " + TomData.FILImitOrder.RequestSummaryLimitExpiryTime);
            TreasuryPage.Validate().ValidateFIRequestSummaryPartialExecution(TomData.FILImitOrder.RequestSummaryPartialExecution);
        }

        [Then(@"the Customer Order Details FI Limit Order contains the correct details")]
        public void ThenTheCustomerOrderDetailsFILimitOrderContainsTheCorrectDetails()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            TreasuryPage.Validate().ValidateFIRequestSummarySecurityID(TomData.FILImitOrder.SecurityID);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityName(TomData.FILImitOrder.SecurityName);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityISIN(TomData.FILImitOrder.SecurityISIN);
            TreasuryPage.Validate().ValidateFIRequestSummaryMaturity(TomData.FILImitOrder.RequestSummaryMaturity);
            TreasuryPage.Validate().ValidateFIRequestSummaryCouponRate(TomData.FILImitOrder.RequestSummaryCouponRate);
            TreasuryPage.Validate().ValidateFIRequestSummaryNominal(TomData.FILImitOrder.RequestSummaryNominal);
            TreasuryPage.Validate().ValidateFIRequestSummaryLimitPrice(TomData.FILImitOrder.LimitPrice);
            TreasuryPage.Validate().ValidateFIRequestSummaryOrderType(TomData.FILImitOrder.RequestSummaryOrderType);
            TreasuryPage.Validate().ValidateFIRequestSummaryLimitExpiry(DateTime.Now.ToString("dd-MM-yyyy") + " " + TomData.FILImitOrder.RequestSummaryLimitExpiryTime);
            TreasuryPage.Validate().ValidateFIRequestSummaryPartialExecution(TomData.FILImitOrder.RequestSummaryPartialExecution);
        }

        [When(@"the Customer Order Editable Details FI Limit Order contains the correct details")]
        public void WhenTheCustomerOrderEditableDetailsFILimitOrderContainsTheCorrectDetails(Table quoteDetails)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.Validate().ValidateFIRequestSummaryExecutionPrice(row["execution price"]);
                TreasuryPage.Validate().ValidateRequestSummaryValueDate("current date", row["value date"]);
                TreasuryPage.Validate().ValidateFIRequestSummaryNominalExecuted(row["nominal executed"]);
                TreasuryPage.Validate().ValidateFIRequestSummaryNominalRemaining(row["nominal remaining"]);
                TreasuryPage.Validate().ValidateFIRequestSummaryExecutionDate(DateTime.Now.ToString("dd-MM-yyyy"));
                TreasuryPage.Validate().ValidateFIRequestSummaryTradingVenue(row["trading venue"]);
            }
        }

        [When(@"I respond with Accept")]
        public void WhenIRespondWithAccept()
        {
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the FI order appears in the Limit Orders tab")]
        public void WhenTheFIOrderAppearsInTheLimitOrdersTab()
        {
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the FI Limit order is displayed in Limit Orders for ""(.*)"" user type")]
        public void WhenTheFILimitOrderIsDisplayedInLimitOrdersForUserType(string userType)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select Limit Orders grid
            RequestRatePage.SelectLimitOrdersTab();

            //Validate that the order has the correct status
            RequestRatePage.Validate().ValidateFIRequestLimit(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I open the FX FI order from the Limit Orders tab")]
        public void WhenIOpenTheFXFIOrderFromTheLimitOrdersTab()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I fill in the Execution Price as ""(.*)""")]
        public void WhenIFillInTheExecutionPriceAs(string executionPrice)
        {
            TreasuryPage.ClearExecutionPrice();
            TreasuryPage.TypeExecutionPrice(executionPrice);
        }

        [When(@"I fill in the mandatory external ID as ""(.*)""")]
        public void WhenIFillInTheMandatoryExternalIDAs(string externalID)
        {
            TreasuryPage.TypeExternalID(externalID);
        }

        [When(@"I fill in the DPO as ""(.*)""")]
        public void WhenIFillInTheDPOAs(string dpo)
        {
            TreasuryPage.TypeDPO(dpo);
        }

        [When(@"I fill in the trading venue as ""(.*)""")]
        public void WhenIFillInTheTradingVenueAs(string tradingVenue)
        {
            TreasuryPage.SelectTradingVenue(tradingVenue);
        }

        [When(@"I fill in the execution time")]
        public void WhenIFillInTheExecutionTime()
        {
            string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
            var executionTime = orderTimeDate.AddSeconds(2);

            TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
        }

        [Then(@"a warning message is displayed ""(.*)""")]
        public void ThenAWarningMessageIsDisplayed(string validationMessage)
        {
            TreasuryPage.Validate().ValidateLimitTRExecutionConditions(validationMessage);
        }

        [When(@"the default selected Order Type is ""(.*)"" with today’s date and time ""(.*)""")]
        public void WhenTheDefaultSelectedOrderTypeIsWithTodaySDateAndTime(string orderType, string time)
        {
            RequestRatePage.Validate().ValidateOrderType(orderType);
            string currentDate = DateTime.Now.Date.ToString("dd-MM-yyyy");
            RequestRatePage.Validate().ValidateLimitExpiryDate(currentDate);
            RequestRatePage.Validate().ValidateLimitExpiryTime(time);
        }

        [Then(@"the Limit Expiry date is ""(.*)"" and has default value ""(.*)""")]
        public void ThenTheLimitExpiryDateIsAndHasDefaultValue(string expiryDateIsEditable, string defaultExpiryDate)
        {
            Thread.Sleep(1000);

            if (expiryDateIsEditable == "Yes")
            {
                RequestRatePage.Validate().ValidateLimitExpiryDateIsEnabled();
            }
            else
            {
                RequestRatePage.Validate().ValidateLimitExpiryDateIsDisabled();
            }

            if (defaultExpiryDate == "Current date")
            {
                string currentDate = DateTime.Now.Date.ToString("dd-MM-yyyy");
                RequestRatePage.Validate().ValidateLimitExpiryDate(currentDate);
            }
        }

        [Then(@"the Limit Expiry Time is ""(.*)"" and has default value ""(.*)""")]
        public void ThenTheLimitExpiryTimeIsAndHasDefaultValue(string expiryTimeIsEditable, string defaultExpiryTime)
        {
            Thread.Sleep(1000);

            if (expiryTimeIsEditable == "Yes")
            {
                RequestRatePage.Validate().ValidateLimitExpiryTimeIsEnabled();
            }
            else
            {
                RequestRatePage.Validate().ValidateLimitExpiryTimeIsDisabled();
            }

            RequestRatePage.Validate().ValidateLimitExpiryTime(defaultExpiryTime);
        }

        [When(@"I fill in the Execution Date as ""(.*)""")]
        public void WhenIFillInTheExecutionDateAs(string executionDate)
        {
            var executionDateYesterday = DateTime.Now.AddDays(-1);
            var executionDateTommorrow = DateTime.Now.AddDays(1);

            if (executionDate.Equals("yesterday"))
            {
                TreasuryPage.ClearExecutionDate();
                TreasuryPage.TypeExecutionDate(executionDateYesterday.ToString("dd-MM-yyyy"));
            }
            else if (executionDate.Equals("tommorrow"))
            {
                TreasuryPage.ClearExecutionDate();
                TreasuryPage.TypeExecutionDate(executionDateTommorrow.ToString("dd-MM-yyyy"));
            }
        }

        [When(@"I open the Limit order from the FO Limit orders tab")]
        public void WhenIOpenTheLimitOrderFromTheFOLimitOrdersTab()
        {
            RequestRatePage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I cancel the order")]
        public void WhenICancelTheOrder()
        {
            RequestRatePage.CancelFILimitOrder();
        }

        [Then(@"the order with sequence ""(.*)"" is displayed in Today's Requests with status ""(.*)""")]
        public void ThenTheOrderWithSequenceIsDisplayedInTodaySRequestsWithStatus(string sequence, string status)
        {
            RequestRatePage.SelectTodaysRequestsTab();
            RequestRatePage.Validate().ValidateFIRequestSequenceById(scenarioContext["OrderNumber"].ToString() ??string.Empty, sequence);
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [Then(@"the limit order is not displayed anymore in FO Limit Orders tab")]
        public void ThenTheLimitOrderIsNotDisplayedAnymoreInFOLimitOrdersTab()
        {
            RequestRatePage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            RequestRatePage.Validate().ValidateFILimitOrderNotInTheList(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the limit order is still displayed in FO Limit Orders tab")]
        public void ThenTheLimitOrderIsStillDisplayedInFOLimitOrdersTab()
        {
            RequestRatePage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            RequestRatePage.Validate().ValidateFILimitOrderInTheList(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the order with sequence ""(.*)"" is displayed in the Processed tab with status ""(.*)""")]
        public void ThenTheOrderWithSequenceIsDisplayedInTheProcessedTabWithStatus(string sequence, string status)
        {
            TreasuryPage.SelectFIProduct();
            TreasuryPage.SelectFIProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSequenceById(scenarioContext["OrderNumber"].ToString() ??string.Empty, sequence);
            TreasuryPage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [Then(@"the user logs into the TOM application as a ""(.*)""")]
        public void ThenTheUserLogsIntoTheTOMApplicationAsA(string userType)
        {
            if (LoginPage.IsUserLoggedIn())
            {
                LoginPage.ClickLogoutButton();
            }
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();
        }

        [Then(@"the limit order is not displayed anymore in TR Limit Orders tab")]
        public void ThenTheLimitOrderIsNotDisplayedAnymoreInTRLimitOrdersTab()
        {
            TreasuryPage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            TreasuryPage.Validate().ValidateFILimitOrderNotInTheList(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the limit order is still displayed in TR Limit Orders Tab")]
        public void ThenTheLimitOrderIsStillDisplayedInTRLimitOrdersTab()
        {
            TreasuryPage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            TreasuryPage.Validate().ValidateFILimitOrderInTheList(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the limit order is displayed in History page with status ""(.*)""")]
        public void ThenTheLimitOrderIsDisplayedInHistoryPageWithStatus(string status)
        {
            HistoryPage.SelectHistoryMenuItem();
            HistoryPage.SelectFIProduct();
            HistoryPage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [When(@"I Reject the quotation")]
        public void WhenIRejectTheQuotation()
        {
            TreasuryPage.Reject();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Given(@"I have a GMSuser accepted FI Limit order with the following nominal values")]
        public void GivenIHaveAGMSuserAcceptedFILimitOrderWithTheFollowingNominalValues(Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select security
            RequestRatePage.TypeSecurity(TomData.FILImitOrder.SecurityID);
            Thread.Sleep(1000);
            RequestRatePage.SelectSecurity(TomData.FILImitOrder.SecurityID);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectButton(TomData.FILImitOrder.Direction);
                RequestRatePage.FillInAmount(row["Initial nominal"]);
                Thread.Sleep(2000);
                RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
                RequestRatePage.TypeLimitPrice(TomData.FILImitOrder.LimitPrice);
                RequestRatePage.SelectOrderType(TomData.FILImitOrder.OrderType);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Execute the order (partial nominal)
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearExecutionPrice();
                Thread.Sleep(500);
                TreasuryPage.TypeExecutionPrice(TomData.FILImitOrder.ExecutionPrice);
                Thread.Sleep(500);
                TreasuryPage.ClearNominalExecuted();
                Thread.Sleep(500);
                TreasuryPage.TypeNominalExecuted(row["Executed nominal"]);

                //Validate Nominal Remaining
                TreasuryPage.Validate().ValidateNominalRemaining(row["Remaining nominal"]);
                string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeExternalID(TomData.FILImitOrder.ExternalID);
            }

            TreasuryPage.Execute();
        }

        [Given(@"I open the FI Limit order from the Limit Orders tab")]
        public void GivenIOpenTheFILimitOrderFromTheLimitOrdersTab()
        {
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I fill in the Nominal Executed with the following value")]
        public void WhenIFillInTheNominalExecutedWithTheFollowingValue(Table quoteDetails)
        {
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearNominalExecuted();
                TreasuryPage.TypeNominalExecuted(row["New Executed nominal"]);

                //Validate Nominal Remaining
                TreasuryPage.Validate().ValidateNominalRemaining(row["Remaining nominal"]);
                string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeExternalID(TomData.FILImitOrder.ExternalID);
            }
        }

        [Given(@"I have a GMSuser fully Executed FI Limit order with the following details")]
        public void GivenIHaveAGMSuserFullyExecutedFILimitOrderWithTheFollowingDetails(Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select security
            RequestRatePage.TypeSecurity(TomData.FILImitOrder.SecurityID);
            Thread.Sleep(1000);
            RequestRatePage.SelectSecurity(TomData.FILImitOrder.SecurityID);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["Initial nominal"]);
                RequestRatePage.RequestPriceButtonEnabled();
                RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
                RequestRatePage.TypeLimitPrice(row["limit price"]);
                RequestRatePage.SelectOrderType(row["order type"]);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Execute the order (full nominal)
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearExecutionPrice();
                TreasuryPage.TypeExecutionPrice(row["Execution Price"]);
                string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeExternalID(row["External ID"]);
            }
            TreasuryPage.Execute();

            //Logout
            LoginPage.ClickLogoutButton();
        }

        [Given(@"I have a GMSuser partial Executed FI Limit order with the following details")]
        public void GivenIHaveAGMSuserPartialExecutedFILimitOrderWithTheFollowingDetails(Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select security
            RequestRatePage.TypeSecurity(TomData.FILImitOrder.SecurityID);
            Thread.Sleep(1000);
            RequestRatePage.SelectSecurity(TomData.FILImitOrder.SecurityID);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["Initial nominal"]);
                RequestRatePage.RequestPriceButtonEnabled();
                RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
                RequestRatePage.TypeLimitPrice(row["limit price"]);
                RequestRatePage.SelectOrderType(row["order type"]);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Execute the order (partial nominal)
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearExecutionPrice();
                TreasuryPage.TypeExecutionPrice(row["Execution Price"]);
                TreasuryPage.ClearNominalExecuted();
                TreasuryPage.TypeNominalExecuted(row["Executed nominal"]);
                TreasuryPage.Validate().ValidateNominalRemaining(row["Remaining nominal"]);
                string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeExternalID(row["External ID"]);
            }
            TreasuryPage.Execute();

            //Logout
            LoginPage.ClickLogoutButton();
        }


        [Given(@"I have a GMSuser fully Executed FI Limit order with New Security the following details")]
        public void GivenIHaveAGMSuserFullyExecutedFILimitOrderWithNewSecurityTheFollowingDetails(Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select new security
            RequestRatePage.SelectNewSecurity();
            RequestRatePage.TypeNewSecurity(TomData.FILImitOrder.SecurityNameNew);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["Initial nominal"]);
                RequestRatePage.RequestPriceButtonEnabled();
                RequestRatePage.SelectButton(TomData.FILImitOrder.Limit);
                RequestRatePage.TypeLimitPrice(row["limit price"]);
                RequestRatePage.SelectOrderType(row["order type"]);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectFILimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Execute the order (full nominal)
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearExecutionPrice();
                TreasuryPage.TypeExecutionPrice(row["Execution Price"]);
                string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeExternalID(row["External ID"]);
            }
            TreasuryPage.Execute();

            //Logout
            LoginPage.ClickLogoutButton();
        }


        [Given(@"I open the fully executed order with sequence ""(.*)"" from Today’s Requests")]
        public void GivenIOpenTheFullyExecutedOrderWithSequenceFromTodaySRequests(int sequence)
        {
            RequestRatePage.OpenRequestDetailsByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, sequence);
        }

        [Given(@"the limit Request Summary contains the correct details")]
        public void GivenTheLimitRequestSummaryContainsTheCorrectDetails(Table quoteDetails)
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);

            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityID(row["SM ID"]);
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityName(row["Security name"]);
                RequestRatePage.Validate().ValidateFIRequestSummarySecurityISIN(row["ISIN"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryMaturity(row["Maturity"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryCouponRate(row["Coupon rate%"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryNominal(row["Nominal"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitPrice(row["Limit Price"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryTime(row["Limit Expiry Time"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryLimitExpiryDate();
                RequestRatePage.Validate().ValidateFIRequestSummaryChannel(row["Channel"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryExecutionPrice(row["Execution Price"]);
                RequestRatePage.Validate().ValidateFIBookingNominalExecuted(row["Nominal Executed"]);
                RequestRatePage.Validate().ValidateFIBookingNominalRemaining(row["Nominal Remaining"]);
            }
        }

        [Given(@"the Customer Price is the same as Execution Price")]
        public void GivenTheCustomerPriceIsTheSameAsExecutionPrice()
        {
            RequestRatePage.Validate().ValidateFIBookingCustomerPrice();
        }

        [Given(@"I fill in the booking details")]
        public void GivenIFillInTheBookingDetails(Table bookingDetails)
        {
            // disabled due to GBM-145
            //foreach (var row in bookingDetails.Rows)
            //{
            //    RequestRatePage.ClearCustomerPrice();
            //    RequestRatePage.TypeCustomerPrice(row["price"]);
            //}
        }

        [When(@"I book the order")]
        public void WhenIBookTheOrder()
        {
            RequestRatePage.BookRate();
        }

        [Then(@"the order with sequence (.*) is displayed in Today’s Requests with status ""(.*)"" or ""(.*)""")]
        public void ThenTheOrderWithSequenceIsDisplayedInTodaySRequestsWithStatusOr(int sequence, string status1, string status2)
        {
            RequestRatePage.Validate().ValidateFIBookingStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status1, status2, sequence);
        }

        [When(@"the FI order with sequence ""(.*)"" appears in the Processed tab with the status ""(.*)""")]
        public void WhenTheFIOrderWithSequenceAppearsInTheProcessedTabWithTheStatus(int sequence, string status)
        {
            TreasuryPage.SelectFIProduct();
            TreasuryPage.SelectFIProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIRequestStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status, sequence);
        }

        [When(@"the FI order with sequence ""(.*)"" appears in the Processed tab with status ""(.*)"" or ""(.*)""")]
        public void WhenTheFIOrderWithSequenceAppearsInTheProcessedTabWithStatusOr(int sequence, string status1, string status2)
        {
            TreasuryPage.SelectFIProduct();
            TreasuryPage.SelectFIProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIBookingStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status1, status2, sequence);
        }


        [When(@"the FI order with sequence ""(.*)"" is displayed in Today’s Requests with the status ""(.*)"" for GMSuser user type")]
        [Then(@"the FI order with sequence ""(.*)"" is displayed in Today’s Requests with the status ""(.*)"" for GMSuser user type")]
        public void WhenTheFIOrderWithSequenceIsDisplayedInTodaySRequestsWithTheStatusForGMSuserUserType(int sequence, string status)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Select FX FI product
            RequestRatePage.SelectFIProduct();

            //Validate thaat the order has the correct status
            RequestRatePage.Validate().ValidateFIRequestStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status, sequence);
        }

        [When(@"I validate in the Nominal Executed and Nominal Remaining with the following values")]
        public void WhenIValidateInTheNominalExecutedAndNominalRemainingWithTheFollowingValues(Table quoteDetails)
        {
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.Validate().ValidateNominalExecuted(row["Executed nominal"]);
                TreasuryPage.Validate().ValidateNominalRemaining(row["Remaining nominal"]);
            }
        }

        [Then(@"the Security ID field is empty")]
        public void ThenTheSecurityIDFieldIsEmpty()
        {
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityIDIsEmpty();
            Thread.Sleep(1000);
        }

        [Then(@"the Security ISIN field is empty")]
        public void ThenTheSecurityISINFieldIsEmpty()
        {
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityISINIsEmpty();
            Thread.Sleep(1000);
        }

        [Then(@"a notification message is displayed ""(.*)""")]
        public void ThenANotificationMessageIsDisplayed(string validationMessage)
        {
            RequestRatePage.Validate().ValidateNotificationMessage(validationMessage);
        }

        [Then(@"the TR user approves the cancellation")]
        public void ThenTheTRUserApprovesTheCancellation()
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Select FI section
            RequestRatePage.SelectFIProduct();
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Approve();
        }
    }
}