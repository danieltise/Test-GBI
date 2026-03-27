using Project.Tom.Pages;
using System;
using System.Globalization;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    public class OptionExercise
    {
        private readonly ScenarioContext scenarioContext;

        public OptionExercise(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();
        private HistoryPage HistoryPage = new HistoryPage();

        [Given(@"I have a ""(.*)"" FX SP Option Exercise order")]
        public void GivenIHaveAFXSPOptionExerciseOrder(string userType)
        {
            //Login
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();

            //Select customer
            RequestRatePage.TypeCustomerName(TomData.FXSPOptionExerciseOrder.Customer);
            RequestRatePage.SelectCustomerName();

            //Select decision maker
            RequestRatePage.SelectDecisionMaker(TomData.FXSPOptionExerciseOrder.DecisionMaker);

            //Select order details
            RequestRatePage.SelectCurrencyPair(TomData.FXSPOptionExerciseOrder.Currency);
            RequestRatePage.SelectButton(TomData.FXSPOptionExerciseOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FXSPOptionExerciseOrder.Amount);
            RequestRatePage.SelectOptionExercise();
            RequestRatePage.TypeFXOptionRate(TomData.FXSPOptionExerciseOrder.FXOptionRate);
            RequestRatePage.TypeOptionID(TomData.FXSPOptionExerciseOrder.OptionID);
            RequestRatePage.SelectAncillaryService(TomData.FXSPOptionExerciseOrder.AncillaryService);

            //Request the price
            RequestRatePage.RequestApproval();

            //Identify order number
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.DecisionMakerCustomer));
        }

        [Given(@"I have a ""(.*)"" FX FW Option Exercise order")]
        public void GivenIHaveAFXFWOptionExerciseOrder(string userType)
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

            //Select decision maker
            //RequestRatePage.SelectDecisionMaker(TomData.FXSPOptionExerciseOrder.DecisionMaker);

            //Select order details
            RequestRatePage.SelectCurrencyPair(TomData.FXSPOptionExerciseOrder.Currency);
            RequestRatePage.SelectButton(TomData.FXSPOptionExerciseOrder.Direction);
            RequestRatePage.FillInAmount(TomData.FXSPOptionExerciseOrder.Amount);
            RequestRatePage.SelectOptionExercise();
            RequestRatePage.TypeFXOptionRate(TomData.FXSPOptionExerciseOrder.FXOptionRate);
            RequestRatePage.TypeOptionID(TomData.FXSPOptionExerciseOrder.OptionID);

            //Request the price
            RequestRatePage.RequestApproval();

            //Identify order number
            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.FWCustomerGMS));
        }

        [Then(@"the FX SP Option Exercise request summary is filled in with the copied data")]
        public void ThenTheFXSPOptionExerciseRequestSummaryIsFilledInWithTheCopiedData()
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.DecisionMakerCustomer);
            RequestRatePage.Validate().ValidateRequestSummaryBuy(TomData.FXSPOptionExerciseOrder.RequestSummaryBuy);
            RequestRatePage.Validate().ValidateRequestSummarySell(TomData.FXSPOptionExerciseOrder.RequestSummarySell);
            RequestRatePage.Validate().ValidateRequestSummaryDate();
            RequestRatePage.Validate().ValidateRequestSummaryChannel(TomData.FXSPOptionExerciseOrder.RequestSummaryChannel);
            RequestRatePage.Validate().ValidateRequestSummaryFXOptionRate(TomData.FXSPOptionExerciseOrder.RequestSummaryFXOptionRate);
            RequestRatePage.Validate().ValidateRequestSummaryOptionID(TomData.FXSPOptionExerciseOrder.OptionID);
        }

        [When(@"I approve the option exercise order with the following details")]
        public void WhenIApproveTheOptionExerciseOrderWithTheFollowingDetails(Table quoteDetails)
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString() ??string.Empty);

            // Approve the order 
            foreach (var row in quoteDetails.Rows)
            {
                var executionDateYesterday = DateTime.Now.AddDays(-1);
                var valueDateToday = DateTime.Now;

                TreasuryPage.ClearExecutionDateOptionExercise();
                TreasuryPage.TypeExecutionDateOptionExercise(executionDateYesterday.ToString("dd-MM-yyyy"));

                TreasuryPage.ClearValueDateOptionExercise();
                TreasuryPage.TypeValueDateOptionExercise(valueDateToday.ToString("dd-MM-yyyy"));

                TreasuryPage.SelectCounterPartyCheckbox(row["Counterparty Booking"]);
                TreasuryPage.TypeCounterparty(row["Counterparty ID"]);

                TreasuryPage.Approve();
                TreasuryPage.SelectProcessedTab();
                TreasuryPage.Validate().ValidateRequestProcessed(scenarioContext["OrderNumber"].ToString() ??string.Empty);
            }
        }

        [When(@"the option exercise orders appears in the Processed tab with the status ""(.*)"" and correct departments")]
        public void WhenTheOptionExerciseOrdersAppearsInTheProcessedTabWithTheStatusAndCorrectDepartments(string status)
        {
            TreasuryPage.SelectProcessedTab();

            //Validate first order for department GMS
            TreasuryPage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString() ??string.Empty, status);
            TreasuryPage.Validate().ValidateRequestDepartmentById(scenarioContext["OrderNumber"].ToString() ??string.Empty, TomData.FXSPOptionExerciseOrder.GMSDepartment);

            //Validate second order for department TR
            double newOrderNumber = Convert.ToDouble(scenarioContext["OrderNumber"]) + 1;
            scenarioContext.Add("NewOrderNumber", newOrderNumber);
            TreasuryPage.Validate().ValidateRequestStatusById(scenarioContext["NewOrderNumber"].ToString() ??string.Empty, status);
            TreasuryPage.Validate().ValidateRequestDepartmentById(scenarioContext["NewOrderNumber"].ToString() ??string.Empty, TomData.FXSPOptionExerciseOrder.TRDepartment);
        }
    }
}
