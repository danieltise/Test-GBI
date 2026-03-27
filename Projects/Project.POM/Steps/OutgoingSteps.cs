using Project.POM.Data;
using Project.POM.Enums;
using Project.POM.Models;
using Project.POM.Pages;
using System;
using System.Collections.Generic;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.POM.Steps
{
    [Binding]
    public class OutgoingSteps
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;

        public OutgoingSteps (FeatureContext featureContext, ScenarioContext scenarioContext)
        {
        this.featureContext = featureContext ?? throw new ArgumentNullException(nameof(featureContext));
        this.scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        private CommonDashboardPage DashboardPage = new CommonDashboardPage();
        private OutgoingDashboardPage OutgoingDashboardPage = new OutgoingDashboardPage();
        private OutgoingPaymentDetailsPage OutgoingPaymentDetailsPage = new OutgoingPaymentDetailsPage();

        public List<OutgoingPaymentDataInDashboard> GetOutgoingPaymentsList()
        {
            List<OutgoingPaymentDataInDashboard> outgoingPaymentsList = (List<OutgoingPaymentDataInDashboard>)scenarioContext["OutgoingPaymentsList"];
            return outgoingPaymentsList;
        }

        public OutgoingPaymentDataInDashboard GetOutgoingPayment()
        {
            OutgoingPaymentDataInDashboard outgoingPayment = (OutgoingPaymentDataInDashboard)scenarioContext["OutgoingPayment"];
            return outgoingPayment;
        }

        public AFASPaymentDataInDashboard GetAFASPayment()
        {
            AFASPaymentDataInDashboard AFASPayment = (AFASPaymentDataInDashboard)scenarioContext["OutgoingPayment"];
            return AFASPayment;
        }

        public void ValidateStatusByTab(TabName tabName)
        {
            List<OutgoingPaymentDataInDashboard> outgoingPaymentsList = GetOutgoingPaymentsList();
            var statuses = new HashSet<string>(Constants.TabsStatuses[tabName]);
            foreach (var outgoingPayment in outgoingPaymentsList)
            {
                if (statuses.Contains(outgoingPayment.Status))
                {
                    OutgoingDashboardPage.Validate().ValidatePaymentStatusByPomId(outgoingPayment.PomID, outgoingPayment.Status);
                }
            }
        }

        [Then(@"I open the Outgoing dashboard")]
        [Given(@"I open the Outgoing dashboard")]
        [When(@"I open the Outgoing dashboard")]
        public void GivenIOpenTheOutgoingDashboard()
        {
            OutgoingDashboardPage.OpenOutgoingTab();
            OutgoingDashboardPage.WaitForOutgoingDashboard();
        }

        [Given(@"I create a new outgoing payment request with the following data")]
        public void GivenICreateANewOutgoingPaymentRequestWithTheFollowingData(Table table)
        {
            OutgoingDashboardPage.ClickCreateButton();

            foreach (var row in table.Rows)
            {
                OutgoingDashboardPage.FillAccountNumber(row["Account number"]);
                OutgoingDashboardPage.FillAdditionalInformation(row["Additional information"]);
                OutgoingDashboardPage.FillNumberOfPayments(row["Number of payments"]);
                scenarioContext.Add("NumberOfPayments", row["Number of payments"]);
            }
        }

        [When(@"I send the payment to PS")]
        public void WhenISendThePaymentToPS()
        {
            OutgoingDashboardPage.ClickSendToPSButton();
            OutgoingDashboardPage.ConfirmSendToPS();
        }

        [When(@"I send the payment to CS")]
        public void WhenISendThePaymentToCS()
        {
            OutgoingDashboardPage.ClickSendToCSButton();
        }

        [When(@"I send the payment to TCF-MO")]
        public void WhenISendThePaymentToTCFMO()
        {
            OutgoingDashboardPage.ClickSendToTCFMOButton();
        }

        [Then(@"I logout from POM application")]
        [When(@"I logout from POM application")]
        public void WhenILogoutFromPOMApplication()
        {
            OutgoingDashboardPage.Logout();
        }

        [When(@"I open the All Pending tab")]
        [Given(@"I open the All Pending tab")]
        public void WhenIOpenTheAllPendingTabInDashboard()
        {
            OutgoingDashboardPage.OpenAllPendingTab();
            Thread.Sleep(1000);
        }

        [Given(@"I open the Input Queue tab")]
        [When(@"I open the Input Queue tab")]
        public void WhenIOpenTheInputQueueTab()
        {
            OutgoingDashboardPage.OpenInputQueueTab();
        }

        [Given(@"I open the All Outgoings tab")]
        public void GivenIOpenTheAllOutgoingsTab()
        {
            OutgoingDashboardPage.OpenAllOutgoingsTab();
        }

        [Then(@"The payment has '(.*)' status in outgoing dashboard")]
        public void ThenThePaymentHasStatusInOutgoingDashboard(string status)
        {
            string? multiplePayment = scenarioContext["NumberOfPayments"].ToString();
            int numberOfPayments = int.Parse(multiplePayment ?? string.Empty);
            OutgoingDashboardPage.Validate().ValidateMultiplePaymentStatus(status, numberOfPayments);
        }
        // public void ThenThePaymentHasStatusInOutgoingDashboard(string status)
        // {
        //     if (!scenarioContext.TryGetValue("NumberOfPayments", out var raw) || raw is null)
        //         Assert.Fail("ScenarioContext key 'NumberOfPayments' is missing or null.");
        
        //     var multiplePayment = raw?.ToString();
        //     if (string.IsNullOrWhiteSpace(multiplePayment))
        //         Assert.Fail("ScenarioContext 'NumberOfPayments' is empty.");
        
        //     if (!int.TryParse(multiplePayment, out var numberOfPayments))
        //         Assert.Fail($"ScenarioContext 'NumberOfPayments' is not a valid int. Value: '{multiplePayment}'.");
        
        //     OutgoingDashboardPage.Validate().ValidateMultiplePaymentStatus(status, numberOfPayments);
        // }

        [When(@"I upload a document")]
        public void WhenIUploadADocument()
        {
            OutgoingDashboardPage.SelectFileToUpload();
        }

        [Given(@"I have the following outgoing payment with no alerts")]
        public void GivenIHaveTheFollowingOutgoingPaymentWithNoAlerts()
        {
            var newOutgoingPaymentDataNoAlert = new OutgoingPaymentEmptyData();
            newOutgoingPaymentDataNoAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            //newOutgoingPaymentDataNoAlert.PaymentStatus = Constants.PENDING_PS_STATUS;
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newOutgoingPaymentDataNoAlert);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newOutgoingPaymentDataNoAlert.POMID, newOutgoingPaymentDataNoAlert.PaymentStatus ?? string.Empty);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        // {
        //     var data = new OutgoingPaymentEmptyData();
        //     data.POMID += DateTime.Now.ToString("ddMMyyHHmmss");

        //     PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(data);

        //     var status = data.PaymentStatus ?? string.Empty;
        
        //     var outgoingPayment = new OutgoingPaymentDataInDashboard(data.POMID, status);
        //     scenarioContext.Add("OutgoingPayment", outgoingPayment);
        // }

        [Given(@"I have the following outgoing payments with no alerts")]
        public void GivenIHaveTheFollowingOutgoingPaymentsWithNoAlerts(Table table)
        {
            List<OutgoingPaymentDataInDashboard> outgoingPaymentsList = new List<OutgoingPaymentDataInDashboard>();
            foreach (var row in table.Rows)
            {
                var newOutgoingPaymentDataNoAlert = OutgoingPaymentModelBuilder.BuildOutgoingPaymentData();
                newOutgoingPaymentDataNoAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
                newOutgoingPaymentDataNoAlert.PaymentStatus = row["Status"];
                var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newOutgoingPaymentDataNoAlert);
                outgoingPaymentsList.Add(new OutgoingPaymentDataInDashboard(newOutgoingPaymentDataNoAlert.POMID, newOutgoingPaymentDataNoAlert.PaymentStatus));
                Thread.Sleep(1000);
            }
            scenarioContext.Add("OutgoingPaymentsList", outgoingPaymentsList);
        }

        [Given(@"I have the following outgoing payment with no alerts and status '(.*)'")]
        public void GivenIHaveTheFollowingOutgoingPaymentsWithNoAlertsAndStatus(string status)
        {
            var newOutgoingPaymentDataNoAlert = OutgoingPaymentModelBuilder.BuildOutgoingPaymentData();
            newOutgoingPaymentDataNoAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            newOutgoingPaymentDataNoAlert.PaymentStatus = status;
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newOutgoingPaymentDataNoAlert);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newOutgoingPaymentDataNoAlert.POMID, newOutgoingPaymentDataNoAlert.PaymentStatus);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Given(@"I have the following outgoing payment with '(.*)' alert")]
        public void GivenIHaveTheFollowingOutgoingPaymentWithAlert(string alertType)
        {
             OutgoingPaymentModel newOutgoingPaymentDataAlert = null;

            switch (alertType)
            {
                case Constants.TR_ALERT:
                    newOutgoingPaymentDataAlert = new OutgoingPaymentDataTRAlert();
                    break;
                case Constants.TDD_ALERT:
                    newOutgoingPaymentDataAlert = new OutgoingPaymentDataTDDAlert();
                    break;
                default:
                    throw new Exception("This alert type is not implemented yet.");
            }

            if (newOutgoingPaymentDataAlert == null) return;

            newOutgoingPaymentDataAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newOutgoingPaymentDataAlert);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newOutgoingPaymentDataAlert.POMID, newOutgoingPaymentDataAlert.PaymentStatus ?? string.Empty);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);

            // var data = new OutgoingPaymentModel();
            // data.POMID += DateTime.Now.ToString("ddMMyyHHmmss");

            // PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(data);

            // var status = data.PaymentStatus ?? string.Empty;
        
            // var outgoingPayment = new OutgoingPaymentDataInDashboard(data.POMID, status);
            // scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Given(@"I have the following AFAS outgoing payment with '(.*)' amount")]
        public void GivenIHaveTheFollowingAFASOutgoingPayment(string amount)
        {
            List<AFASPaymentModel> newAFASPaymentDataAlert = AFASPaymentModelBuilder.BuildAFASPaymentDataTDDAlert();
            newAFASPaymentDataAlert[0].Payment_Batch += DashboardPage.GenerateRandomNo();
            newAFASPaymentDataAlert[0].Amount_EUR += amount;
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newAFASPaymentDataAlert);
            AFASPaymentDataInDashboard outgoingPayment = new AFASPaymentDataInDashboard(newAFASPaymentDataAlert[0].Payment_Batch ?? string.Empty);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Given(@"I have the following GBI Direct '(.*)' outgoing payment")]
        public void GivenIHaveTheFollowingGBIDirectOutgoingPayment(string paymentType)
        {
            GBIDirectPaymentModel newGBIDirectPaymentDataAlert = null;
            string testCase = "";

            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectOTPaymentDataTDDAlert();
                    testCase = Constants.OT_URL;
                    break;
                case Constants.INTERNAL:
                    newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectACPaymentDataTDDAlert();
                    testCase = Constants.AC_URL;
                    break;
                case Constants.SEPA:
                    newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectSEPAPaymentDataTDDAlert();
                    testCase = Constants.SEPA_URL;
                    break;
                default:
                    break;
            }

            if (newGBIDirectPaymentDataAlert == null) return;

            newGBIDirectPaymentDataAlert.Reference += DateTime.Now.ToString("ddMMyyHHmmss");
            newGBIDirectPaymentDataAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newGBIDirectPaymentDataAlert, testCase);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newGBIDirectPaymentDataAlert.POMID);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Given(@"I have the following GBI Direct '(.*)' outgoing payment with '(.*)' alert")]
        public void GivenIHaveTheFollowingGBIDirectOutgoingPaymentWithAlert(string paymentType, string alertType)
        {
            GBIDirectPaymentModel newGBIDirectPaymentDataAlert = null;
            string testCase = "";

            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    
                    if (alertType == Constants.TDD_ALERT)
                    {
                        newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectOTPaymentDataTDDAlert();
                    }
                    else if (alertType == Constants.IB_ALERT)
                    {
                        newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectOTPaymentDataIBAlert();
                    }
                    else if (alertType == Constants.RESTRICTED_BANK_ALERT)
                    {
                        newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectOTPaymentDataRestrictedBankAlert();
                    }

                    testCase = Constants.OT_URL;
                    break;

                case Constants.INTERNAL:
                    newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectACPaymentDataTDDAlert();
                    testCase = Constants.AC_URL;
                    break;
                case Constants.SEPA:
                    newGBIDirectPaymentDataAlert = GBIDirectPaymentModelBuilder.BuildGBIDirectSEPAPaymentDataTDDAlert();
                    testCase = Constants.SEPA_URL;
                    break;
                default:
                    break;
            }

            if (newGBIDirectPaymentDataAlert == null) return;

            newGBIDirectPaymentDataAlert.Reference += DateTime.Now.ToString("ddMMyyHHmmss");
            newGBIDirectPaymentDataAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newGBIDirectPaymentDataAlert, testCase);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newGBIDirectPaymentDataAlert.POMID);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }


        [Given(@"I have the following MT101 '(.*)' outgoing payment")]
        public void GivenIHaveTheFollowingMT101OutgoingPayment(string paymentType)
        {
            MT101PaymentModel newMT101PaymentDataAlert = null;
            string testCase = "";

            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    newMT101PaymentDataAlert = MT101PaymentModelBuilder.BuildMT101OTPaymentDataTDDAlert();
                    testCase = Constants.OT_URL;
                    break;
                case Constants.INTERNAL:
                    newMT101PaymentDataAlert = MT101PaymentModelBuilder.BuildMT101ACPaymentDataTDDAlert();
                    testCase = Constants.AC_URL;
                    break;
                case Constants.SEPA:
                    newMT101PaymentDataAlert = MT101PaymentModelBuilder.BuildMT101SEPAPaymentDataTDDAlert();
                    testCase = Constants.SEPA_URL;
                    break;
                default:
                    break;
            }

            if (newMT101PaymentDataAlert == null) return;

            newMT101PaymentDataAlert.SenderReference += DateTime.Now.ToString("ddMMyyHHmmss");
            newMT101PaymentDataAlert.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newMT101PaymentDataAlert, testCase);

            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newMT101PaymentDataAlert.POMID);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Given(@"I have the following generic outgoing payment")]
        public void GivenIHaveTheFollowingGenericOutgoingPayment()
        {
            var newGenericOutgoingPaymentData = OutgoingPaymentModelBuilder.BuildOutgoingPaymentEmptyData();
            newGenericOutgoingPaymentData.POMID += DateTime.Now.ToString("ddMMyyHHmmss");
            var newOutgoingPayment = PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).CreateOutgoingPayment(newGenericOutgoingPaymentData);
            OutgoingPaymentDataInDashboard outgoingPayment = new OutgoingPaymentDataInDashboard(newGenericOutgoingPaymentData.POMID, newGenericOutgoingPaymentData.PaymentStatus ?? string.Empty);
            scenarioContext.Add("OutgoingPayment", outgoingPayment);
        }

        [Then(@"the payments are correctly displayed in the Input Queue tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInTheInputQueueTab()
        {
            //validate the following statuses are displayed: open for input, in progress
            ValidateStatusByTab(TabName.InputQueue);
        }

        [Then(@"I open the Authorized Queue tab")]
        [When(@"I open the Authorized Queue tab")]
        public void WhenIOpenTheAuthorizedQueueTab()
        {
            OutgoingDashboardPage.OpenAuthorizeQueueTab();
        }

        [Then(@"the payments are correctly displayed in the Authorized Queue tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInTheAuthorizedQueueTab()
        {
            //validate the following statuses are displayed: hold by ps, inputted, to be reversed
            ValidateStatusByTab(TabName.AuthorizeQueue);
        }

        [Then(@"the payments are correctly displayed in the Pending tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInThePendingTab()
        {
            //validate the following statuses are displayed: open for input, hold by ps, in progress, inputted, to be reversed
            ValidateStatusByTab(TabName.AllPending);
        }

        [Then(@"I open the All Outgoings tab")]
        [When(@"I open the All Outgoings tab")]
        public void WhenIOpenTheAllOutgoingsTab()
        {
            OutgoingDashboardPage.OpenAllOutgoingsTab();
        }

        [Then(@"the payments are correctly displayed in the All Outgoings tab")]
        public void ThenThePaymentsAreCorrectlyDisplayedInTheAllOutgoingsTab()
        {
            //validate the following statuses are displayed: open for input, hold by ps, in progress, inputted, to be reversed, pending ps, authorized, finalized
            ValidateStatusByTab(TabName.AllOutgoings);
        }

        [Then(@"I open the payment from the Outgoing dashboard")]
        [Given(@"I open the payment from the Outgoing dashboard")]
        [When(@"I open the payment from the Outgoing dashboard")]
        public void GivenIOpenThePaymentFromTheOutgoingDashboard()
        {
            OutgoingPaymentDataInDashboard outgoingPayment = GetOutgoingPayment();
            OutgoingDashboardPage.OpenPaymentDetails(outgoingPayment.PomID);
        }

        [Given(@"I open the AFAS payment from the Outgoing dashboard")]
        [Then(@"I open the AFAS payment from the Outgoing dashboard")]
        public void GivenIOpenTheAFASPaymentFromTheOutgoingDashboard()
        {
            AFASPaymentDataInDashboard AFASPayment = GetAFASPayment();
            OutgoingDashboardPage.OpenAFASPaymentDetails(AFASPayment.PaymentBATCH);
        }

        [Given(@"I select the (.*) payment")]
        public void GivenISelectThePayment(string outgoingPaymentType)
        {
            string paymentType = outgoingPaymentType.Substring(1, outgoingPaymentType.Length - 2);

            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    break;
                case Constants.SEPA:
                    // SEPA payment is named ACCT in the payment details 
                    OutgoingPaymentDetailsPage.SelectACCTPaymentType();
                    break;
                case Constants.INTERNAL:
                    OutgoingPaymentDetailsPage.SelectACPaymentType();
                    break;
                default:
                    throw new Exception("This payment type is not implemented yet.");

            }

            scenarioContext.Add("OutgoingPaymentType", paymentType);
        }

        [Given(@"I select the Internal payment type")]
        public void GivenISelectTheInternalPaymentType()
        {
            OutgoingPaymentDetailsPage.SelectACPaymentType();
        }

        [Given(@"I fill in the mandatory fields")]
        public void GivenIFillInTheMandatoryFields()
        {
            scenarioContext.TryGetValue("OutgoingPaymentType", out string paymentType);

            OutgoingPaymentDetailsPage.SetDebitAmount(Constants.DEBIT_AMOUNT);
            OutgoingPaymentDetailsPage.FillBeneficiaryName(Constants.BENEFICIARY_NAME, paymentType);

            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    OutgoingPaymentDetailsPage.SelectCreditAccountNo(Constants.CREDIT_ACCOUNT_NO);
                    OutgoingPaymentDetailsPage.FillBeneficiaryAccountNo(Constants.OT_BENEFICIARY_ACCOUNT_NO);
                    OutgoingPaymentDetailsPage.FillBeneficiaryBank(Constants.BENEFICIARY_BANK);
                    OutgoingPaymentDetailsPage.SelectChargeCode(Constants.CHARGE_CODE);
                    break;
                case Constants.SEPA:
                    OutgoingPaymentDetailsPage.FillBeneficiaryAccountNo(Constants.ACCT_BENEFICIARY_ACCOUNT_NO);
                    break;
                case Constants.INTERNAL:
                    OutgoingPaymentDetailsPage.FillCreditAccountNo(Constants.AC_CREDIT_ACCOUNT_NO);
                    OutgoingPaymentDetailsPage.SelectCurrency(Constants.AC_CURRENCY);
                    break;
                default:
                    throw new Exception("This payment type is not implemented yet.");

            }

            OutgoingPaymentDetailsPage.FillPaymentDetail(Constants.PAYMENT_DETAIL);
        }

        [Given(@"I fill in the mandatory fields with the following data")]
        public void GivenIFillInTheMandatoryFieldsWithTheFollowingData(Table table)
        {
           
            foreach (var row in table.Rows)
            {
                scenarioContext.TryGetValue("OutgoingPaymentType", out string paymentType);
                switch (paymentType)
                {
                    case Constants.INTERNATIONAL:
                        OutgoingPaymentDetailsPage.FillDebitAccountNo(row["Debit Account No"]);
                        OutgoingPaymentDetailsPage.SetDebitAmount(row["Debit Amount"]);
                        OutgoingPaymentDetailsPage.SelectCreditAccountNo(row["Credit Account No"]);
                        OutgoingPaymentDetailsPage.FillBeneficiaryName(row["Beneficiary Name"], Constants.INTERNATIONAL);
                        OutgoingPaymentDetailsPage.FillBeneficiaryAccountNo(row["Beneficiary Account No"]);
                        OutgoingPaymentDetailsPage.FillBeneficiaryBank(row["Beneficiary Bank"]);
                        OutgoingPaymentDetailsPage.FillPaymentDetail(row["Payment Detail"]);
                        OutgoingPaymentDetailsPage.SelectChargeCode(row["Charge Code"]);
                        break;
                    case Constants.INTERNAL:
                        OutgoingPaymentDetailsPage.FillDebitAccountNo(row["Debit Account No"]);
                        OutgoingPaymentDetailsPage.SetDebitAmount(row["Debit Amount"]);
                        OutgoingPaymentDetailsPage.FillCreditAccountNo(row["Credit Account No"]);
                        OutgoingPaymentDetailsPage.SelectCurrency(row["CreditCurrency"]);
                        OutgoingPaymentDetailsPage.FillPaymentDetail(row["Payment Detail"]);   
                        break;
                    default:
                        throw new Exception("This payment type is not implemented yet.");
                }

                string amount = row["Debit Amount"];
                scenarioContext.Add("Amount", amount);
            }
        }

        [Given(@"I approve the Outgoing payment")]
        [When(@"I approve the Outgoing payment")]
        [Then(@"I approve the Outgoing payment")]
        public void WhenIApproveTheOutgoingPayment()
        {
            OutgoingPaymentDetailsPage.Approve();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I approve the overrides")]
        [Then(@"I approve the overrides")]
        public void WhenIApproveTheOverrides()
        {
            OutgoingPaymentDetailsPage.Approve();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I approve the TDD Alert")]
        public void WhenIApproveTheTDDAlert()
        {
            OutgoingPaymentDetailsPage.ApproveTDD();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I reject the TDD Alert")]
        public void WhenIRejectTheTDDAlert()
        {
            OutgoingPaymentDetailsPage.RejectTDD();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I approve the IB Alert")]
        public void WhenIApproveTheIBAlert()
        {
            OutgoingPaymentDetailsPage.ApproveIB();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [When(@"I reject the IB Alert")]
        public void WhenIRejectTheIBAlert()
        {
            OutgoingPaymentDetailsPage.RejectIB();
            OutgoingPaymentDetailsPage.ConfirmApproval();
        }

        [Then(@"the payment has '(.*)' status in Dashboard")]
        public void ThenThePaymentHasStatusInDashboard(string status)
        {
            OutgoingPaymentDataInDashboard outgoingPayment = GetOutgoingPayment();
            OutgoingDashboardPage.Validate().ValidatePaymentStatusByPomId(outgoingPayment.PomID, status);
        }

        [Then(@"the AFAS payment has '(.*)' status in Dashboard")]
        public void ThenTheAFASPaymentHasStatusInDashboard(string status)
        {
            AFASPaymentDataInDashboard AFASPayment = GetAFASPayment();
            OutgoingDashboardPage.Validate().ValidatePaymentStatusByGroupId(AFASPayment.PaymentBATCH, status);
        }

        [Then(@"I fill in the amount")]
        public void GivenIFillInTheAmount()
        {
            if (scenarioContext.ContainsKey("Amount"))
            {
                OutgoingPaymentDetailsPage.SetAuthorizerAmount(scenarioContext["Amount"].ToString() ?? string.Empty);
            }
            else
            {
                OutgoingPaymentDetailsPage.SetAuthorizerAmount(Constants.DEBIT_AMOUNT);
            }
        }

        [Then(@"I fill in the AFAS amount")]
        public void ThenIFillInTheAFASAmount()
        {
            OutgoingPaymentDetailsPage.SetAuthorizerAmount(Constants.DEBIT_AMOUNT);
        }

        [When(@"I open the Requests tab in dashboard")]
        public void WhenIOpenTheRequestsTabInDashboard()
        {
            OutgoingDashboardPage.OpenRequestsTab();
        }

        [When(@"I manually reject the payment with comment '(.*)'")]
        public void WhenIManuallyRejectThePaymentWithComment(string comment)
        {
            OutgoingPaymentDetailsPage.ManuallyReject(comment);
        }

        [When(@"I manually approve the payment with comment '(.*)'")]
        public void WhenIManuallyApproveThePaymentWithComment(string comment)
        {
            OutgoingPaymentDetailsPage.ManuallyApprove(comment);
        }

        [When(@"I return the payment with comment '(.*)'")]
        public void WhenIReturnThePaymentWithComment(string comment)
        {
            OutgoingPaymentDetailsPage.Return(comment);
        }

        [Then(@"The outgoing file is saved in the downloads folder")]
        public void ThenTheOutgoingFileIsSavedInTheDownloadsFolder()
        {
            string fileName = "OutgoingPayments_" + scenarioContext["CurrentDateTime"].ToString()
                                        + ".xlsx";
            string fileNameAlt = "OutgoingPayments_" + scenarioContext["CurrentDateTimeAlt"].ToString()
                            + ".xlsx";
            DashboardPage.Validate().ValidateDownloadedFile(fileName, fileNameAlt);
        }

        [Given(@"I open the attachements tab")]
        [When(@"I open the attachements tab")]
        public void GivenIOpenTheAttachementsTab()
        {
            OutgoingPaymentDetailsPage.OpenAttachementsTab();
        }

        [Given(@"I click on upload button")]
        public void GivenIClickOnUploadButton()
        {
            OutgoingPaymentDetailsPage.ClickOnUploadButton();
        }

        [Given(@"I select document type '(.*)' in upload attachements popup")]
        public void GivenISelectDocumentTypeInUploadAttachementsPopup(string docType)
        {
            OutgoingPaymentDetailsPage.SelectDocumentType(docType);
        }

        [When(@"I upload a document in popup")]
        public void WhenIUploadADocumentInPopup()
        {
            OutgoingPaymentDetailsPage.SelectFileToUploadInPopup();
        }

        [When(@"I click on upload button in attachements popup")]
        public void WhenIClickOnUploadButtonInAttachementsPopup()
        {
            OutgoingPaymentDetailsPage.ClickOnUploadDocumentButton();
        }
    }
}