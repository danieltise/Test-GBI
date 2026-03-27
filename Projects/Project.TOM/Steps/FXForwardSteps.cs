using Project.Tom.Pages;
using System;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    public class FXForwardSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FXForwardSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();

        [Given(@"I open the FX Forward page from the products menu")]
        public void GivenIOpenTheFXForwardPageFromTheProductsMenu()
        {
            RequestRatePage.SelectFWProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelected("Forward");
        }

        [When(@"I select a customer with United States residence from the customers list")]
        public void WhenISelectACustomerWithUnitedStatesResidenceFromTheCustomersList()
        {
            RequestRatePage.TypeCustomerName("TOM US RESIDENCE NO RETAIL");
            RequestRatePage.SelectCustomerName();
        }

        [When(@"I select a customer")]
        public void WhenISelectACustomer()
        {
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();
        }

        [Then(@"a popup is displayed ‘Due to Volcker Rule, you are not allowed to trade this product for selected customer’")]
        public void ThenAPopupIsDisplayedDueToVolckerRuleYouAreNotAllowedToTradeThisProductForSelectedCustomer()
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateVolkerRule("Due to Volcker Rule, you are not allowed to trade this product for selected customer.");
            RequestRatePage.CloseVolkerRule();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"the residence country is displayed in red color")]
        public void ThenTheResidenceCountryIsDisplayedInRedColor()
        {
            RequestRatePage.Validate().ValidateResidenceColor();
        }

        [Then(@"I am not able to fill in the order details")]
        public void ThenIAmNotAbleToFillInTheOrderDetails()
        {
            RequestRatePage.Validate().ValidatedOrderDetailsDisabled();
        }

        [Then(@"default value date will appear as ""(.*)""")]
        public void ThenDefaultValueDateWillAppearAs(string period)
        {
            RequestRatePage.Validate().ValidateDefaultDate(period);
        }

        [Then(@"the customer Rate Request should appear in the Today’s Request correctly")]
        public void ThenTheCustomerRateRequestShouldAppearInTheTodaySRequestCorrectly()
        {
            RequestRatePage.Validate().ValidateRequestStatus(TomData.CustomerName.FWCustomerGMS, "PENDING");

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [Given(@"I have a FX FW pending order")]
        public void GivenIHaveAFXFWPendingOrder(Table table)
        {
            scenarioContext.Pending();
        }


        [Given(@"I have a FX FW (.*) pending order")]
        public void GivenIHaveAFXFWPendingOrder(string userType, Table orderDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FX FW product
            RequestRatePage.SelectFWProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelected("Forward");

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Fill in order details
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["action"]);
                RequestRatePage.FillInAmount(row["amount"]);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.Validate().ValidateRequestSummary(row["currency"], row["action"], row["amount"], row["type"]);
            }

            //Request Rate
            RequestRatePage.RequestRate();

            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [Given(@"the FO user logs out of the application")]
        public void GivenTheFOUserLogsOutOfTheApplication()
        {
            LoginPage.ClickLogoutButton();
        }

        [When(@"I open the FX FW order from the Requests tab")]
        public void WhenIOpenTheFXFWOrderFromTheRequestsTab()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I quote a SP Rate and validate ""(.*)"" with ""(.*)"", ""(.*)"", ""(.*)"", ""(.*)""")]
        public void WhenIQuoteASPRateAndValidateWith(string validate, string spRate, string swPoint, string fwRate, string expiryTime)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            if (validate.Equals("FWRate"))
            {
                TreasuryPage.TypeDealerRate(spRate);
                TreasuryPage.TypeSWPoint(swPoint);
                TreasuryPage.TypeExpiryTime(expiryTime);

                //Validate FW Rate
                TreasuryPage.Validate().ValidateFWRate(fwRate);
            }
            else
            {
                TreasuryPage.TypeDealerRate(spRate);
                TreasuryPage.TypeFWRate(fwRate);
                TreasuryPage.TypeExpiryTime(expiryTime);

                //Validate SW Point
                TreasuryPage.Validate().ValidateSWPoint(swPoint);
            }

            //Quote Rate
            TreasuryPage.QuoteRate();
            //Validate that the order was quoted
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the order is displayed in Today’s Requests with the status ""(.*)"" for ""(.*)"" user type")]
        public void WhenTheOrderIsDisplayedInTodaySRequestsWithTheStatusForUserType(string status, string userType)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FX FW product
            RequestRatePage.SelectFWProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelected("Forward");

            //Validate thaat the order has the correct status
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [When(@"I respond with No Quote")]
        public void WhenIRespondWithNoQuote()
        {
            TreasuryPage.NoQuote();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the order appears in the Processed tab with the status ""(.*)""")]
        public void WhenTheOrderAppearsInTheProcessedTabWithTheStatus(string status)
        {
            TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            // To be added >> GetOrderIndexAfterGridRefresh
            // TreasuryPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString(), status);
        }

        [When(@"the Quoted Rate should appear in the quoted tab correctly")]
        public void WhenTheQuotedRateShouldAppearInTheQuotedTabCorrectly()
        {
            TreasuryPage.SelectQuotedTab();
            TreasuryPage.Validate().ValidateRequestQuoted(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I Expire Immediately the quotation")]
        public void WhenIExpireImmediatelyTheQuotation()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.ExpireImmediately();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I cancel the quoted rate")]
        public void WhenICancelTheQuotedRate()
        {
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            RequestRatePage.CancelRate();
        }

        [When(@"the new order is displayed with the status ""(.*)""")]
        [Then(@"the new order is displayed with the status ""(.*)""")]
        public void WhenTheNewOrderIsDisplayedWithTheStatus(string status)
        {
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            RequestRatePage.Validate().ValidateRequestStatusById(newOrderNumber.ToString(), status);
        }

        [When(@"the new order is displayed with the status PENDING")]
        [Then(@"the new order is displayed with the status PENDING")]
        public void WhenTheNewOrderIsDisplayedWithTheStatusPENDING()
        {
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            TreasuryPage.Validate().ValidateRequestPending(newOrderNumber.ToString());
        }

        [When(@"the Customer SP Rate has the same value as the Dealer SP rate")]
        public void WhenTheCustomerSPRateHasTheSameValueAsTheDealerSPRate()
        {
            RequestRatePage.Validate().ValidateCustomerSPRate();
        }

        [When(@"I fill in booking details and validate Customer FW Rate")]
        public void WhenIFillInBookingDetailsAndValidateCustomerFWRate(Table bookDetails)
        {
            foreach (var row in bookDetails.Rows)
            {
                RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                RequestRatePage.TypeCustomerSPRate(row["CustomerSPRate"]);
                RequestRatePage.TypeCustomerSWPoint(row["CustomerSWPoint"]);

                //Validate FW Rate
                RequestRatePage.Validate().ValidateCustomerFWRate(row["CustomerFWRate"]);
            }
        }

        [When(@"I accept the exceeds tolerance pop-up for ""(.*)"" user type")]
        public void WhenIAcceptTheExceedsTolerancePop_UpForUserType(string userType)
        {
                RequestRatePage.SwitchToPopup();
                RequestRatePage.Validate().ValidateCustomerRateExcessMessage("FW Customer Rate exceeds 10% Tolerance Level. Do you want to continue?");
                RequestRatePage.AcceptCustomerRateExcessPopup();
                RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"the FW P/L is calculated as ""(.*)""")]
        public void ThenTheFWPLIsCalculatedAs(string profitLoss)
        {
            RequestRatePage.Validate().ValidateProfitLoss(profitLoss);
        }

        [When(@"I select calendar date as Value Date")]
        public void WhenISelectCalendarDateAsValueDate()
        {
            RequestRatePage.SelectFWCalendarDate(2);
            RequestRatePage.Validate().ValidateRequestSummaryValueDate();
        }

        [Then(@"the FW request summary is filled in with the copied data")]
        public void ThenTheFWRequestSummaryIsFilledInWithTheCopiedData()
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.Validate().ValidateRequestSummary("AUTTST", "Buy", "150", "TST");
            RequestRatePage.Validate().ValidateRequestSummaryValueDate();
        }
    }
}

