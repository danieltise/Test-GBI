using Project.Tom.Pages;
using System;
using System.Globalization;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    public class FIMarketOrderSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FIMarketOrderSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();

        [Given(@"I open the Fixed Income page from the products menu")]
        public void GivenIOpenTheFixedIncomePageFromTheProductsMenu()
        {
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");
        }

        [Then(@"I am not able to fill in the FI order details")]
        public void ThenIAmNotAbleToFillInTheFIOrderDetails()
        {
            RequestRatePage.Validate().ValidatedFIOrderDetailsDisabled();
        }

        [When(@"I search for a security with price type ""(.*)"" in the Security list")]
        public void WhenISearchForASecurityWithPriceTypeInTheSecurityList(string security)
        {
            RequestRatePage.TypeSecurity(security);
        }

        [Then(@"the security ""(.*)"" is not found")]
        public void ThenTheSecurityIsNotFound(string security)
        {
            RequestRatePage.Validate().ValidateSecurityNotAvailable(security);
        }

        [When(@"I select the security ""(.*)"" in the Security list")]
        public void WhenISelectTheSecurityInTheSecurityList(string security)
        {
            RequestRatePage.TypeSecurity(security);
            RequestRatePage.SelectSecurity(security);
        }

        [Then(@"I validate the ""(.*)"" ""(.*)"" as Value Date")]
        public void ThenIValidateTheAsValueDate(string date, string period)
        {
            RequestRatePage.Validate().ValidateRequestSummaryDate(date, period);
        }

        [When(@"I select the security ""(.*)"" \(""(.*)""\) in the Security list")]
        public void WhenISelectTheSecurityInTheSecurityList(string security, string securityName)
        {
            Thread.Sleep(1000); // wait for the block to be refreshed after customer is selected
            RequestRatePage.TypeSecurity(security);
            Thread.Sleep(1000); // wait for the buttons to be enabled
            if (security.Equals(TomData.FIMarketOrder.SecurityISIN))
            {
                RequestRatePage.SelectSecurityISIN(securityName);
            }
            else
                RequestRatePage.SelectSecurity(security);
        }

        [When(@"I fill in the FI order details with ""(.*)"" and ""(.*)""")]
        public void WhenIFillInTheFIOrderDetailsWithAnd(string nominal, string direction)
        {
            RequestRatePage.SelectButton(direction);
            RequestRatePage.FillInAmount(nominal);
        }

        [When(@"I select the ""(.*)"" as FI Value Date")]
        public void WhenISelectTheAsFIValueDate(string plus)
        {
            Thread.Sleep(1000);
            RequestRatePage.SelectButton(plus);
        }

        [When(@"I request the price")]
        public void WhenIRequestThePrice()
        {
            RequestRatePage.RequestPrice();
        }

        [Then(@"the FI Request should appear in the Today’s Request correctly")]
        public void ThenTheFIRequestShouldAppearInTheTodaySRequestCorrectly()
        {
            RequestRatePage.Validate().ValidateFIRequestStatus(TomData.CustomerName.FWCustomerGMS, "PENDING");

            //Identify order number for specific user
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [Then(@"I open the FI page from the ""(.*)"" menu")]
        public void ThenIOpenTheFIPageFromTheMenu(string userType)
        {
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            RequestRatePage.SelectFIProduct();
        }

        [When(@"I select a New Security ""(.*)""")]
        public void WhenISelectANewSecurity(string newSecurity)
        {
            RequestRatePage.SelectNewSecurity();
            RequestRatePage.TypeNewSecurity(newSecurity);
        }

        [Given(@"I have a ""(.*)"" FI Market order")]
        public void GivenIHaveAFIMarketOrder(string userType)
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
            RequestRatePage.TypeSecurity(TomData.FIMarketOrder.SecurityID);
            RequestRatePage.SelectSecurity(TomData.FIMarketOrder.SecurityID);

            //Select order details
            RequestRatePage.SelectButton(TomData.FIMarketOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FIMarketOrder.Nominal);
            RequestRatePage.SelectButton(TomData.FIMarketOrder.ValueDate);

            //Request the price
            RequestRatePage.RequestPrice();

            //Identify order number for specific user
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [Given(@"I have a ""(.*)"" FI Market order with new security ""(.*)""")]
        public void GivenIHaveAFIMarketOrderWithNewSecurity(string userType, string newSecurity)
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
            RequestRatePage.SelectButton(TomData.FIMarketOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FIMarketOrder.Nominal);
            RequestRatePage.SelectButton(TomData.FIMarketOrder.ValueDate);
            RequestRatePage.SelectFICurrentCalendarDate();

            //Request the price
            RequestRatePage.RequestPrice();

            //Identify order number for specific user
            scenarioContext.Add("OrderNumber", RequestRatePage.GetFIOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [When(@"I open the FI order from the Requests tab")]
        public void WhenIOpenTheFIOrderFromTheRequestsTab()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the FI order appears in the Processed tab with the status ""(.*)""")]
        public void WhenTheFIOrderAppearsInTheProcessedTabWithTheStatus(string status)
        {
            TreasuryPage.SelectFIProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [When(@"the FI order appears  with the status ""(.*)"" or ""(.*)"" in the Processed tab")]
        public void WhenTheFIOrderAppearsWithTheStatusOrInTheProcessedTab(string status1, string status2)
        {
            TreasuryPage.SelectFIProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIBookingStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status1, status2);
        }

        [When(@"the FI order is displayed in Today’s Requests with the status ""(.*)"" for ""(.*)"" user type")]
        [Then(@"the FI order is displayed in Today’s Requests with the status ""(.*)"" for ""(.*)"" user type")]
        public void WhenTheFIOrderIsDisplayedInTodaySRequestsWithTheStatusForUserType(string status, string userType)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select FX FI product
            RequestRatePage.SelectFIProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelectedFI("Fixed Income");

            //Validate thaat the order has the correct status
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [Then(@"I quote the FI order with ""(.*)"" and ""(.*)"" and ""(.*)""")]
        public void ThenIQuoteTheFIOrderWithAndAnd(string customValueDate, string indicativePrice, string expiryTime)
        {
            switch (customValueDate)
            {
                case "No":
                    TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                    TreasuryPage.TypeIndicativePrice(indicativePrice);
                    TreasuryPage.TypeExpiryTime(expiryTime);

                    //Select custom value date
                    TreasuryPage.SelectFICurrentCalendarDate();
                    //Quote Rate
                    TreasuryPage.QuoteRate();
                    //Validate that the order was quoted
                    TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                    break;

                case "Yes":
                    TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                    TreasuryPage.TypeIndicativePrice(indicativePrice);
                    TreasuryPage.TypeExpiryTime(expiryTime);
                    
                    //Select custom value date
                    TreasuryPage.SelectFICurrentCalendarDate();
                    //Quote Rate
                    TreasuryPage.QuoteRate();
                    //Validate that the order was quoted
                    TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                    break;
            }
        }

        [Then(@"I quote the FI order")]
        public void ThenIQuoteTheFIOrder(Table quoteDetails)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.TypeIndicativePrice(row["indicativePrice"]);
                TreasuryPage.TypeExpiryTime(row["expiryTime"]);
                //Select custom value date
                TreasuryPage.SelectFICurrentCalendarDate();

                //Quote Rate
                TreasuryPage.QuoteRate();
                //Validate that the order was quoted
                TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            }
        }

        [Then(@"the FI order is displayed in Requests tab as ""(.*)""")]
        public void ThenTheFIOrderIsDisplayedInRequestsTabAs(string requestType)
        {
            TreasuryPage.Validate().ValidateFIRequestTypeById(scenarioContext["OrderNumber"].ToString() ??string.Empty, requestType);
        }

        [Then(@"a popup is displayed ""(.*)""")]
        public void ThenAPopupIsDisplayed(string message)
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateVolkerRule(message);
            RequestRatePage.CloseVolkerRule();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"a popup is cancelled ""(.*)""")]
        public void ThenAPopupIsCancelled(string message)
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateVolkerRule(message);
            RequestRatePage.CancelVolkerRule();
            RequestRatePage.SwitchToMainFrame();
        }

        [When(@"I select current calendar day as FI Value Date")]
        public void WhenISelectCurrentCalendarDayAsFIValueDate()
        {
            RequestRatePage.SelectFICurrentCalendarDate();
        }

        [Then(@"the modified value date is displayed in Request Summary with Red color")]
        public void ThenTheModifiedValueDateIsDisplayedInRequestSummaryWithRedColor()
        {
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            RequestRatePage.Validate().ValidateFIRequestSummaryDateColor();
        }

        [Then(@"the modified value date for the order is displayed with Red color in Today’s Requests")]
        public void ThenTheModifiedValueDateForTheOrderIsDisplayedWithRedColorInTodaySRequests()
        {
            RequestRatePage.Validate().ValidateFITodaysRequestDateColor(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [Then(@"the modified value date for the order is displayed with Red color in Today’s Requests for ""(.*)""")]
        public void ThenTheModifiedValueDateForTheOrderIsDisplayedWithRedColorInTodaySRequestsFor(string changeValueDate)
        {
            if (changeValueDate.Equals("Yes"))
                RequestRatePage.Validate().ValidateFITodaysRequestDateColor(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }


        [Then(@"the Request Summary contains the correct details")]
        public void ThenTheRequestSummaryContainsTheCorrectDetails(Table quoteDetails)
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
                RequestRatePage.Validate().ValidateFIRequestSummaryDate("current date", row["Value date"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryChannel(row["Channel"]);
            }
        }

        [Then(@"the FI request summary is filled in with the copied data")]
        public void ThenTheFIRequestSummaryIsFilledInWithTheCopiedData()
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityID(TomData.FIMarketOrder.SecurityID);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityName(TomData.FIMarketOrder.SecurityName);
            RequestRatePage.Validate().ValidateFIRequestSummarySecurityISIN(TomData.FIMarketOrder.SecurityISIN);
            RequestRatePage.Validate().ValidateFIRequestSummaryMaturity(TomData.FIMarketOrder.RequestSummaryMaturity);
            RequestRatePage.Validate().ValidateFIRequestSummaryCouponRate(TomData.FIMarketOrder.RequestSummaryCouponRate);
            RequestRatePage.Validate().ValidateFIRequestSummaryNominal(TomData.FIMarketOrder.RequestSummaryNominal);
            RequestRatePage.Validate().ValidateFIRequestSummaryDate("current date", TomData.FIMarketOrder.ValueDate);
            RequestRatePage.Validate().ValidateFIRequestSummaryChannel(TomData.FIMarketOrder.RequestSummaryChannel);
        }

        [Then(@"the Customer Order Details FI contains the correct details")]
        public void ThenTheCustomerOrderDetailsFIContainsTheCorrectDetails()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityID(TomData.FIMarketOrder.SecurityID);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityName(TomData.FIMarketOrder.SecurityName);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityISIN(TomData.FIMarketOrder.SecurityISIN);
            TreasuryPage.Validate().ValidateFIRequestSummaryMaturity(TomData.FIMarketOrder.RequestSummaryMaturity);
            TreasuryPage.Validate().ValidateFIRequestSummaryCouponRate(TomData.FIMarketOrder.RequestSummaryCouponRate);
            TreasuryPage.Validate().ValidateFIRequestSummaryNominal(TomData.FIMarketOrder.RequestSummaryNominal);
            TreasuryPage.Validate().ValidateFIRequestSummaryDate(TomData.FIMarketOrder.RequestSummaryDate);
        }

        [Then(@"the Customer Order Details FI contains the correct details for new security")]
        public void ThenTheCustomerOrderDetailsFIContainsTheCorrectDetailsForNewSecurity()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityID(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityName(TomData.FIMarketOrder.SecurityNameNew);
            TreasuryPage.Validate().ValidateFIRequestSummarySecurityISIN(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryMaturity(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryCouponRate(string.Empty);
            TreasuryPage.Validate().ValidateFIRequestSummaryNominal(TomData.FIMarketOrder.RequestSummaryNominalNewSecurity);
            TreasuryPage.Validate().ValidateFIRequestSummaryDate(TomData.FIMarketOrder.RequestSummaryDate);
        }

        [When(@"the FI quoted order is displayed in Today’s Requests with the status ""(.*)""")]
        public void WhenTheFIQuotedOrderIsDisplayedInTodaySRequestsWithTheStatus(string status)
        {
            RequestRatePage.Validate().ValidateFIRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [Then(@"the FI Request summary fields will be empty")]
        public void ThenTheFIRequestSummaryFieldsWillBeEmpty()
        {
            RequestRatePage.Validate().ValidateFIRequestSummaryIsEmpty();
        }

        [When(@"the new FI order is displayed with the status ""(.*)""")]
        public void WhenTheNewFIOrderIsDisplayedWithTheStatus(string status)
        {
            double newOrderNumberGMS = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            RequestRatePage.Validate().ValidateFIRequestStatusById(newOrderNumberGMS.ToString(), status);
        }

        [Then(@"the new FI order is displayed in Requests tab as ""(.*)""")]
        public void ThenTheNewFIOrderIsDisplayedInRequestsTabAs(string requestType)
        {
            double newOrderNumberGMS = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            TreasuryPage.Validate().ValidateFIRequestTypeById(newOrderNumberGMS.ToString(), requestType);
        }

        [When(@"I cancel the FI request")]
        public void WhenICancelTheFIRequest()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Cancel();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I clear the security field")]
        public void WhenIClearTheSecurityField()
        {
            RequestRatePage.ClearSecurity();
        }

        [Then(@"I ""(.*)"" the Value Date")]
        public void ThenITheValueDate(string changeValueDate)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            if (changeValueDate.Equals("Yes"))
                TreasuryPage.SelectFICurrentCalendarDate();
        }

        [Then(@"I fill in FI accepted order details")]
        public void ThenIFillInFIAcceptedOrderDetails(Table orderDetails)
        {
            string orderTime = TreasuryPage.GetOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            NUnit.Framework.TestContext.Out.WriteLine("Order time is: {0}", orderTime);
            var orderTimeDate = DateTime.ParseExact(orderTime, "HH:mm:ss", CultureInfo.InvariantCulture);
            var executionTime = orderTimeDate.AddSeconds(2);
            NUnit.Framework.TestContext.Out.WriteLine("Execution time is: {0}", executionTime);

            foreach (var row in orderDetails.Rows)
            {
                TreasuryPage.TypeExecutionPrice(row["executionPrice"]);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.SelectTradingVenue(row["tradingVenue"]);
                TreasuryPage.TypeExternalID(row["externalID"]);
            }
        }

        [Then(@"I execute the FI request")]
        public void ThenIExecuteTheFIRequest()
        {
            NUnit.Framework.TestContext.Out.WriteLine("Current time is: {0}", DateTime.Now.ToString());
            TreasuryPage.Execute();
        }

        [When(@"the Indicative Price and Execution Price are correctly displayed")]
        public void WhenTheIndicativePriceAndExecutionPriceAreCorrectlyDisplayed(Table orderDetails)
        {

            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                RequestRatePage.Validate().ValidateFIRequestSummaryIndicativePrice(row["indicativePrice"]);
                RequestRatePage.Validate().ValidateFIRequestSummaryExecutionPrice(row["executionPrice"]);
            }
        }

        [When(@"the Customer Price is the same as Execution Price")]
        public void WhenTheCustomerPriceIsTheSameAsExecutionPrice(Table orderDetails)
        {
            foreach (var row in orderDetails.Rows)
            {
                RequestRatePage.Validate().ValidateFIRequestSummaryCustomerPrice(row["customerPrice"]);
            }
        }

        [When(@"I fill in the booking details for FI Market")]
        public void WhenIFillInTheBookingDetailsForFIMarket(Table bookDetails)
        {
            // temporary disabled: possible issue TBD with GBI Team
            //foreach (var row in bookDetails.Rows)
            //{
            //    RequestRatePage.ClearCustomerPrice();
            //    RequestRatePage.TypeCustomerPrice(row["customerPrice"]);
            //}
        }

        [When(@"I accept the exceeds tolerance pop-up for FI")]
        public void WhenIAcceptTheExceedsTolerancePop_UpForFI()
        {
            RequestRatePage.SwitchToPopup();
            RequestRatePage.Validate().ValidateCustomerRateExcessMessage("FI Customer Rate exceeds 10% Tolerance Level. Do you want to continue?");
            RequestRatePage.AcceptCustomerRateExcessPopup();
            RequestRatePage.SwitchToMainFrame();
        }

        [Then(@"the FI order should appear with status ""(.*)"" or ""(.*)"" in Today's Requests")]
        public void ThenTheFIOrderShouldAppearWithStatusOrInTodaySRequests(string status1, string status2)
        {
            RequestRatePage.Validate().ValidateFIBookingStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status1, status2);
        }

        [When(@"I fill in the ISIN as ""(.*)""")]
        public void WhenIFillInTheISINAs(string security)
        {
            RequestRatePage.TypeSecurityISIN(security);
        }

        [When(@"I fill in the Security ID as ""(.*)""")]
        public void WhenIFillInTheSecurityIDAs(string security)
        {
            RequestRatePage.TypeSecurityID(security);
        }

        [When(@"Security ID is empty")]
        public void WhenSecurityIDIsEmpty()
        {
            RequestRatePage.Validate().ValidateFIRequestSummaryID(string.Empty);
        }

        [When(@"Security ISIN is empty")]
        public void WhenSecurityISINIsEmpty()
        {
            RequestRatePage.Validate().ValidateFIRequestSummaryISIN(string.Empty);
        }

        [When(@"I select date T \+ ""(.*)"" as FI Value Date")]
        public void WhenISelectDateTAsFIValueDate(int days)
        {
            RequestRatePage.SelectFIValueDate(days);
        }

    }
}
