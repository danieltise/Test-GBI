using Project.Tom.Pages;
using System;
using System.Globalization;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    public class FXSPLimitOrderSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FXSPLimitOrderSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();
        private HistoryPage HistoryPage = new HistoryPage();

        [When(@"I select a customer with a decision maker")]
        public void WhenISelectACustomerWithADecisionMaker()
        {
            RequestRatePage.TypeCustomerName(TomData.CustomerName.DecisionMakerCustomerMnemonic);
            RequestRatePage.SelectCustomerName();
        }

        [When(@"I select type of FX SP order as ""(.*)""")]
        public void WhenISelectTypeOfFXSPOrderAs(string limit)
        {
            RequestRatePage.SelectButton(limit);
        }

        [When(@"I fill the FX SP order details with ""(.*)""")]
        public void WhenIFillTheFXSPOrderDetailsWith(string limitRate)
        {
            RequestRatePage.TypeLimitRate(limitRate);
        }

        [Then(@"the FX SP order is displayed in Requests tab as ""(.*)""")]
        public void ThenTheFXSPOrderIsDisplayedInRequestsTabAs(string requestType)
        {
            TreasuryPage.Validate().ValidateRequestTypeById(scenarioContext["OrderNumber"].ToString() ??string.Empty, requestType);
        }

        [Then(@"the FX SP Request should appear in the Today’s Request correctly")]
        public void ThenTheFXSPRequestShouldAppearInTheTodaySRequestCorrectly()
        {
            RequestRatePage.Validate().ValidateRequestStatus(TomData.CustomerName.DecisionMakerCustomer, "PENDING");

            //Identify order number for specific user
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.DecisionMakerCustomer));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            // Logout
            LoginPage.ClickLogoutButton();
        }

        [When(@"I select a ""(.*)"" decision maker")]
        public void WhenISelectADecisionMaker(string decisionMaker)
        {
            RequestRatePage.SelectDecisionMaker(decisionMaker);
        }

        [Given(@"I have a ""(.*)"" FX SP Limit order")]
        public void GivenIHaveAFXSPLimitOrder(string userType)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.DecisionMakerCustomerMnemonic);
            RequestRatePage.SelectCustomerName();

            //Select decision maker
            RequestRatePage.SelectDecisionMaker(TomData.FXSPLImitOrder.DecisionMaker);

            //Select order details
            RequestRatePage.SelectCurrencyPair(TomData.FXSPLImitOrder.Currency);
            RequestRatePage.SelectButton(TomData.FXSPLImitOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FXSPLImitOrder.Amount);
            Thread.Sleep(500);
            RequestRatePage.SelectButton(TomData.FXSPLImitOrder.Limit);
            RequestRatePage.TypeLimitRate(TomData.FXSPLImitOrder.LimitRate);
            RequestRatePage.SelectAncillaryService(TomData.FXSPLImitOrder.AncillaryService);

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.DecisionMakerCustomer));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");
        }

        [Then(@"the Customer Order Details FX SP Limit Order contains the correct details")]
        public void ThenTheCustomerOrderDetailsFXSPLimitOrderContainsTheCorrectDetails()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            TreasuryPage.Validate().ValidateCurrencyPair(TomData.FXSPLImitOrder.Currency);
            TreasuryPage.Validate().ValidateFXSPRequestSummaryBuy(TomData.FXSPLImitOrder.RequestSummaryPartialBuy);
            TreasuryPage.Validate().ValidateFXSPRequestSummarySell(TomData.FXSPLImitOrder.RequestSummaryPartialSell);
            TreasuryPage.Validate().ValidateFXSPRequestSummaryLimitRate(TomData.FXSPLImitOrder.RequestSummaryLimitRate);
            TreasuryPage.Validate().ValidateFXSPRequestSummaryLimitType(TomData.FXSPLImitOrder.RequestSummaryLimitType);
            TreasuryPage.Validate().ValidateFXSPRequestSummaryOrderType(TomData.FXSPLImitOrder.RequestSummaryOrderType);
            TreasuryPage.Validate().ValidateFXSPRequestSummaryPartialExecution(TomData.FXSPLImitOrder.RequestSummaryPartialExecution);
        }

        [When(@"the FX SP order is displayed in Today’s Requests with the status ""(.*)"" for ""(.*)"" user type")]
        public void WhenTheFXSPOrderIsDisplayedInTodaySRequestsWithTheStatusForUserType(string status, string userType)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Validate thaat the order has the correct status
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
        }

        [When(@"the FX SP order appears in the Limit Orders tab")]
        public void WhenTheFXSPOrderAppearsInTheLimitOrdersTab()
        {
            TreasuryPage.SelectLimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the FX SP Limit order is displayed in Limit Orders for ""(.*)"" user type")]
        public void WhenTheFXSPLimitOrderIsDisplayedInLimitOrdersForUserType(string userType)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select Limit Orders grid
            RequestRatePage.SelectLimitOrdersTab();

            //Validate that the order has the correct status
            RequestRatePage.Validate().ValidateFIRequestLimit(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I validate the max length of the Counterparty field to ""(.*)"" characters")]
        public void WhenIValidateTheMaxLengthOfTheCounterpartyFieldToCharacters(string maxLength)
        {
            TreasuryPage.Validate().ValidateCounterpartyMaxLength(maxLength);
        }

        [Given(@"I have an accepted ""(.*)"" FX SP Limit order with the following details")]
        public void GivenIHaveAnAcceptedFXSPLimitOrderWithTheFollowingDetails(string userType, Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.DecisionMakerCustomerMnemonic);
            RequestRatePage.SelectCustomerName();

            //Select decision maker
            RequestRatePage.SelectDecisionMaker(TomData.FXSPLImitOrder.DecisionMaker);

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["amount"]);
                Thread.Sleep(500);
                RequestRatePage.SelectButton(row["type amount"]);
                RequestRatePage.SelectButton(TomData.FXSPLImitOrder.Limit);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.TypeLimitRate(row["limit rate"]);
                RequestRatePage.SelectAncillaryService(TomData.FXSPLImitOrder.AncillaryService);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.DecisionMakerCustomer));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Open the accepted limit order
            TreasuryPage.SelectLimitOrdersTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestPending(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I fill in the execution time after one hour")]
        public void WhenIFillInTheExecutionTimeAfterOneHour()
        {
            var orderTimeDate = DateTime.ParseExact(DateTime.Now.ToString("HH:mm:ss"), "HH:mm:ss", CultureInfo.InvariantCulture);
            var executionTime = orderTimeDate.AddHours(1);

            TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
        }

        [Then(@"I validate the max length of the Execution Rate field to ""(.*)"" characters")]
        public void ThenIValidateTheMaxLengthOfTheExecutionRateFieldToCharacters(string maxLength)
        {
            TreasuryPage.Validate().ValidateExecutionRateMaxLength(maxLength);
        }

        [Given(@"I fill the execution details with the following values")]
        public void GivenIFillTheExecutionDetailsWithTheFollowingValues(Table quoteDetails)
        {
            foreach (var row in quoteDetails.Rows)
            {
                TreasuryPage.ClearExecutionRate();
                TreasuryPage.TypeExecutionRate(row["Execution Rate"]);
                TreasuryPage.ClearExecutedAmount();
                TreasuryPage.TypeExecutedAmount(row["Executed Amount"]);
                string orderTime = TreasuryPage.GetFXOrderTime(scenarioContext["OrderNumber"].ToString() ??string.Empty);
                var orderTimeDate = DateTime.ParseExact(orderTime, "dd-MM-yy HH:mm:ss", CultureInfo.InvariantCulture);
                var executionTime = orderTimeDate.AddSeconds(2);
                TreasuryPage.TypeExecutionTime(executionTime.ToString("HH:mm:ss"));
                TreasuryPage.TypeCounterparty(row["Counterparty"]);
            }
        }

        [Then(@"I validate the Remaining Amount to ""(.*)""")]
        public void ThenIValidateTheRemainingAmountTo(string remainingAmount)
        {
            TreasuryPage.Validate().ValidateRemainingAmount(remainingAmount);
        }

        [Then(@"I validate the Executed Amount to ""(.*)""")]
        public void ThenIValidateTheExecutedAmountTo(string executedAmount)
        {
            TreasuryPage.Validate().ValidateExecutedAmount(executedAmount);
        }

        [Then(@"I execute the FX SP request")]
        public void ThenIExecuteTheFXSPRequest()
        {
            TreasuryPage.Execute();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"the order with sequence ""(.*)"" appears in the Processed tab with the status ""(.*)""")]
        public void WhenTheOrderWithSequenceAppearsInTheProcessedTabWithTheStatus(int sequence, string status)
        {
            Thread.Sleep(1000);
            TreasuryPage.SelectProcessedTab();
            TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            TreasuryPage.Validate().ValidateRequestStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status, sequence);
        }

        [When(@"the order with sequence ""(.*)"" is displayed in Today’s Requests with the status ""(.*)"" for GMSuser user type")]
        public void WhenTheOrderWithSequenceIsDisplayedInTodaySRequestsWithTheStatusForGMSuserUserType(int sequence, string status)
        {
            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Validate thaat the order has the correct status
            RequestRatePage.Validate().ValidateRequestStatusByIdAndSequence(scenarioContext["OrderNumber"].ToString() ??string.Empty, status, sequence);
        }

        [Given(@"I have a pending cancellation ""(.*)"" FX SP Limit order with the following details")]
        public void GivenIHaveAPendingCancellationFXSPLimitOrderWithTheFollowingDetails(string userType, Table quoteDetails)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.SelectCustomerName();

            //Select order details
            foreach (var row in quoteDetails.Rows)
            {
                RequestRatePage.SelectCurrencyPair(row["currency"]);
                RequestRatePage.SelectButton(row["direction"]);
                RequestRatePage.FillInAmount(row["amount"]);
                Thread.Sleep(500);
                RequestRatePage.SelectButton(row["type amount"]);
                RequestRatePage.SelectButton(TomData.FXSPLImitOrder.Limit);
                RequestRatePage.SelectButton(row["type"]);
                RequestRatePage.TypeLimitRate(row["limit rate"]);
                RequestRatePage.SelectAncillaryService(TomData.FXSPLImitOrder.AncillaryService);
            }

            //Request the price
            RequestRatePage.PlaceOrder();

            //Identify order number 
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, "PENDING");

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Accept the order
            TreasuryPage.Accept();
            TreasuryPage.Validate().ValidateRequestRequested(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Open the order from the Limit Orders tab
            RequestRatePage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            //Cancel the order
            RequestRatePage.CancelFILimitOrder();

            //Logout
            LoginPage.ClickLogoutButton();

            //Login as a TR user
            LoginPage.FillUsername(TomData.TreasuryUser.Username);
            LoginPage.FillPassword(TomData.TreasuryUser.Password);
            LoginPage.ClickLoginButton();

            //Open the pending cancellation
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I approve the cancellation request")]
        public void WhenIApproveTheCancellationRequest()
        {
            TreasuryPage.Approve();
        }

        [Then(@"the FX SP limit order is still displayed in FO Limit Orders tab")]
        public void ThenTheFXSPLimitOrderIsStillDisplayedInFOLimitOrdersTab()
        {
            //Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Validate order
            RequestRatePage.SelectLimitOrdersTab();
            Thread.Sleep(1000);
            RequestRatePage.Validate().ValidateFILimitOrderInTheList(scenarioContext["OrderNumber"].ToString() ??string.Empty);
        }

        [When(@"I Cancel the cancellation request")]
        public void WhenICancelTheCancellationRequest()
        {
            //Logout
            LoginPage.ClickLogoutButton();

            //Login
            LoginPage.FillUsername(TomData.GMSUser.Username);
            LoginPage.FillPassword(TomData.GMSUser.Password);
            LoginPage.ClickLoginButton();

            //Cancel the order
            RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            RequestRatePage.CancelRate();
        }

    }
}
