using Automation.Common;
using Project.POM.Pages;
using Project.POM.Data;
using NUnit.Framework;
using System;
using System.Threading;
using TechTalk.SpecFlow;
using System.Collections.Generic;

namespace Project.POM.Steps
{
    [Binding]
    public class IncomingSteps
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;

        public IncomingSteps (FeatureContext featureContext, ScenarioContext scenarioContext)
        {
        this.featureContext = featureContext ?? throw new ArgumentNullException(nameof(featureContext));
        this.scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        private LoginPage LoginPage = new LoginPage();
        private CommonDashboardPage DashboardPage = new CommonDashboardPage();
        private IncomingDashboardPage IncomingDashboardPage = new IncomingDashboardPage();
        private IncomingPaymentDetailsPage IncomingPaymentDetailsPage = new IncomingPaymentDetailsPage();

        public List<IncomingPaymentDataInDashboard> GetIncomingPaymentsList()
        {
            List<IncomingPaymentDataInDashboard> incomingPaymentsList = (List<IncomingPaymentDataInDashboard>)scenarioContext["IncomingPaymentsList"];
            return incomingPaymentsList;
        }

        public IncomingPaymentDataInDashboard GetIncomingPayment()
        {
            IncomingPaymentDataInDashboard incomingPayment = (IncomingPaymentDataInDashboard)scenarioContext["IncomingPayment"];
            return incomingPayment;
        }

        public void ValidateStatusByT24ID(int numberOfAlerts)
        {
            List<IncomingPaymentDataInDashboard> incomingPaymentsList = GetIncomingPaymentsList();
            Thread.Sleep(2000);
            for (int i = 0; i < numberOfAlerts; i++)
            {
                IncomingDashboardPage.Validate().ValidatePaymentStatusByT24Id(incomingPaymentsList[i].T24ID, incomingPaymentsList[i].Status);
            }
        }

        [Given(@"I open the payment from the Incoming Dashboard")]
        [When(@"I open the payment from the Incoming Dashboard")]
        public void GivenIOpenThePaymentFromTheIncomingDashboard()
        {
            IncomingPaymentDataInDashboard incomingPayment = GetIncomingPayment();
            IncomingDashboardPage.OpenPaymentDetailsByT24Id(incomingPayment.T24ID);
        }

        [Then(@"the payment has '(.*)' status")]
        public void ThenThePaymentHasStatus(string status)
        {
            IncomingPaymentDetailsPage.WaitForPaymentDetails();
            IncomingPaymentDetailsPage.Validate().ValidatePaymentStatus(status);
        }

        [Then(@"the payments are correctly displayed in the Alerts tab")]
        public void ThePaymentsAreCorrectlyDisplayedInTheAlertsTab()
        {
            // 2 payments in Pending status are generated for the PS user
            ValidateStatusByT24ID(2);
        }

        [Then(@"the payments are correctly displayed in the All Alerts tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInTheAllAlertsTab()
        {
            IncomingDashboardPage.OpenAllAlertsTab();
            // 3 payments with Pending status should be displayed in the All alerts tab for the PS User
            ValidateStatusByT24ID(3);
        }

        [Then(@"the payments are correctly displayed in the All Incomings tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInTheAllIncomingsTab()
        {
            IncomingDashboardPage.OpenAllIncomingsTab();
            IncomingDashboardPage.ClickSearchButton();
            // 5 payments are generated and should be displayed in the All Incomings tab
            ValidateStatusByT24ID(5);
        }

        [When(@"I open the All Alerts tab")]
        [Then(@"I open the All Alerts tab")]
        public void WhenIOpenTheAllAlertsTab()
        {
            IncomingDashboardPage.OpenAllAlertsTab();
        }

        [Given(@"I open the All Incomings tab")]
        [When(@"I open the All Incomings tab")]
        [Then(@"I open the All Incomings tab")]
        public void WhenIOpenTheAllIncomingsTab()
        {
            IncomingDashboardPage.OpenAllIncomingsTab();
        }

        [Given(@"I have the following incoming payments with no alerts")]
        public void GivenIHaveTheFollowingIncomingPaymentsWithNoAlerts(Table paymentsTable)
        {
            List<IncomingPaymentDataInDashboard> incomingPaymentsList = new List<IncomingPaymentDataInDashboard>();
            foreach (var row in paymentsTable.Rows)
            {
                var newIncomingPaymentDataNoAlert = new IncomingPaymentDataNoAlert();
                newIncomingPaymentDataNoAlert.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");
                newIncomingPaymentDataNoAlert.PaymentStatus = row["Status"];
                var newIncomingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(newIncomingPaymentDataNoAlert);
                incomingPaymentsList.Add(new IncomingPaymentDataInDashboard(newIncomingPaymentDataNoAlert.T24FTID, newIncomingPaymentDataNoAlert.PaymentStatus));
                Thread.Sleep(1000);
            }
            scenarioContext.Add("IncomingPaymentsList", incomingPaymentsList);
        }

        [Given(@"I have the following incoming payment with no alerts")]
        public void GivenIHaveTheFollowingIncomingPaymentWithNoAlerts()
        {
            var newIncomingPaymentDataNoAlert = new IncomingPaymentDataNoAlert();
            newIncomingPaymentDataNoAlert.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");
            newIncomingPaymentDataNoAlert.PaymentStatus = Constants.PENDING_PS_STATUS;
            var newIncomingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(newIncomingPaymentDataNoAlert);
            IncomingPaymentDataInDashboard incomingPayment = new IncomingPaymentDataInDashboard(newIncomingPaymentDataNoAlert.T24FTID, newIncomingPaymentDataNoAlert.PaymentStatus);
            scenarioContext.Add("IncomingPayment", incomingPayment);
        }

        [Given(@"I have the following incoming payment with TR alerts")]
        // public void GivenIHaveTheFollowingIncomingPaymentWithTRAlerts()
        // {
        //     var newIncomingPaymentDataTrAlert = new IncomingPaymentDataTRAlert();
        //     newIncomingPaymentDataTrAlert.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");
        //     // to receive alerts, we should not set any status for the payment (default PENDING PS)
        //     var newIncomingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(newIncomingPaymentDataTrAlert);
        //     IncomingPaymentDataInDashboard incomingPayment = new IncomingPaymentDataInDashboard(newIncomingPaymentDataTrAlert.T24FTID, newIncomingPaymentDataTrAlert.PaymentStatus);
        //     scenarioContext.Add("IncomingPayment", incomingPayment);
        // }
        public async Task GivenIHaveTheFollowingIncomingPaymentWithTRAlerts()
        {
            var data = new IncomingPaymentDataTRAlert();
            data.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");
        
           await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(data);
        
            var status = data.PaymentStatus ?? string.Empty;
        
            var incomingPayment = new IncomingPaymentDataInDashboard(data.T24FTID, status);
            scenarioContext.Add("IncomingPayment", incomingPayment);
        }

        [Given(@"I have the following incoming payment with TDD alerts")]
        public async Task GivenIHaveTheFollowingIncomingPaymentWithTddAlerts()
        // {
        //     var newIncomingPaymentDataTDDAlert = new IncomingPaymentDataTDDAlert();
        //     newIncomingPaymentDataTDDAlert.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");
        //     // to receive alerts, we should not set any status for the payment (default PENDING TDD)
        //     var newIncomingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(newIncomingPaymentDataTDDAlert);
        //     IncomingPaymentDataInDashboard incomingPayment = new IncomingPaymentDataInDashboard(newIncomingPaymentDataTDDAlert.T24FTID, newIncomingPaymentDataTDDAlert.PaymentStatus);
        //     scenarioContext.Add("IncomingPayment", incomingPayment);
        // }
        {
            var data = new IncomingPaymentDataTDDAlert();
            data.T24FTID += DateTime.Now.ToString("ddMMyyHHmmss");

            await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateIncomingPayment(data);

            var status = data.PaymentStatus ?? string.Empty;
        
            var incomingPayment = new IncomingPaymentDataInDashboard(data.T24FTID, status);
            scenarioContext.Add("IncomingPayment", incomingPayment);
        }

        [When(@"I approve the payment")]
        public void WhenIApproveThePayment()
        {
            IncomingPaymentDetailsPage.Approve();
            IncomingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I reject the payment")]
        public void WhenIRejectThePayment()
        {
            IncomingPaymentDetailsPage.Reject();
            IncomingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I hold the payment")]
        public void WhenIHoldThePayment()
        {
            IncomingPaymentDetailsPage.Hold();
            IncomingPaymentDetailsPage.ConfirmApproval();
        }

        [Then(@"The payment status is '(.*)'")]
        public void ThenThePaymentStatusIs(string status)
        {
            IncomingPaymentDetailsPage.WaitForErrorNotification();
            IncomingPaymentDetailsPage.Validate().ValidatePaymentStatus(status);
        }

        [Given(@"There are no alerts displayed")]
        public void GivenThereAreNoAlertsDisplayed()
        {
            IncomingPaymentDetailsPage.Validate().ValidateNoAlerts();
        }

        [Then(@"I open the Dashboard page")]
        [When(@"I open the Dashboard page")]
        public void ThenIOpenTheDashboardPage()
        {
            IncomingDashboardPage.GotoDashboard();
        }

        [Then(@"The payment has '(.*)' status in dashboard")]
        public void ThenThePaymentHasStatusInDashboard(string status)
        {
            IncomingPaymentDataInDashboard incomingPayment = GetIncomingPayment();
            IncomingDashboardPage.Validate().ValidatePaymentStatusByT24Id(incomingPayment.T24ID, status);
        }

        [Then(@"The incoming file is saved in the downloads folder")]
        public void ThenTheIncomingFileIsSavedInTheDownloadsFolder()
        {
            string fileName = "IncomingPayments_" + scenarioContext["CurrentDateTime"].ToString()
                                        + ".xlsx";
            string fileNameAlt = "IncomingPayments_" + scenarioContext["CurrentDateTimeAlt"].ToString()
                            + ".xlsx";
            DashboardPage.Validate().ValidateDownloadedFile(fileName, fileNameAlt);
        }
    }
}