using Automation.Common;
using Project.Deal.Models;
using Project.Deal.Pages;
using TechTalk.SpecFlow;

namespace Project.Deal.Steps
{
    [Binding]
    public class NewUtilizationRequestSteps
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;

        public NewUtilizationRequestSteps(FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
            this.featureContext = featureContext;
        }

        private LoginPage LoginPage = new LoginPage();
        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();
        private CommonDashboardPage CommonDashboardPage = new CommonDashboardPage();
        private HistoryPage HistoryPage = new HistoryPage();

        [Given(@"I am logged into DEAL application as '(.*)'")]
        [When(@"I am logged into DEAL application as '(.*)'")]
        [Then(@"I am logged into DEAL application as '(.*)'")]
        public void GivenIAmLoggedIntoDEALApplicationAs(string username)
        {
            string user = username;
            if (!scenarioContext.ContainsKey("User"))
            {
                scenarioContext.Add("User", user);
            }
            else
            {
                scenarioContext["User"] = user;
            }

            LoginPage.FillUsername(username);
            LoginPage.FillPassword(Constants.USER_PASSWORD);
            LoginPage.ClickLoginButton();
            LoginPage.SelectAppOnDashboard();
        }

        [Given(@"I open the New Utilization popup")]
        public void WhenIOpenTheNewUtilizationPopup()
        {
            string totalRequestsNumber = FODashboardPage.GetTotalRequestsNumber();
            scenarioContext.Add("TotalRequestsNumber", totalRequestsNumber);

            FODashboardPage.OpenNewUtilizationRequestForm();
            FODashboardPage.SwitchToPopup();
        }

        [Given(@"I select the non-cash transaction type")]
        public void WhenISelectTheNonCashTransactionType()
        {
            FODashboardPage.SelectNonCashTransactionType();
        }

        [Given(@"I fill in the Customer as ""(.*)""")]
        public void WhenIFillInTheCustomerAs(string customerName)
        {
            FODashboardPage.TypeCustomerNoMnemonic(customerName);
            FODashboardPage.SelectCustomerName();
        }

        [Given(@"I fill in the Transaction Information")]
        public void WhenIFillInTheTransactionInformation(Table transactionInformationTable)
        {
            FODashboardPage.ClickTransactionLink();
            foreach (var row in transactionInformationTable.Rows)
            {
                FODashboardPage.SelectKomgo();
                FODashboardPage.SelectKomgoOriginated();
                FODashboardPage.TypeLoanAmount(row["Loan Amount"]);
                FODashboardPage.SelectTransactionCurrency(row["Currency"]);
                FODashboardPage.SelectTypeOfProduct(row["Type of Product"]);
                FODashboardPage.SelectTrmCategory(row["TRM Category"]);
            }
        }

        [Given(@"I fill in the Line Code for automatic booking")]
        public void GivenIFillInTheLineCodeForAutomaticBookingAs()
        {
            FODashboardPage.FillLineCode(Constants.AUTOMATIC_BOOK_LINE_CODE);
        }

        [Given(@"I fill in the Line Code")]
        public void GivenIFillInTheLineCodeAs()
        {
            FODashboardPage.FillLineCode(Constants.LINE_CODE);
        }

        [Given(@"I fill in Sold Amount and CCY")]
        public void GivenIFillInSoldAmountAndCCY()
        {
            FODashboardPage.FillSoldAmout(Constants.SOLD_AMOUNT);
            FODashboardPage.SelectSoldCurrency(Constants.CURRENCY);
        }

        [Given(@"I Save the Utilization Request details")]
        [When(@"I Save the Utilization Request details")]
        public void WhenISaveTheUtilizationRequestDetails()
        {
            BODashboardPage.SaveUtilizationRequestDetails();

            string cufNumber = FODashboardPage.GetCufNumber();
            // CUF number is stored for further validations
            scenarioContext.Add("cufNumber", cufNumber);
        }

        [Given(@"I press on TDD checks button")]
        [When(@"I press on TDD checks button")]
        public void WhenIPressOnTDDChecksButton()
        {
            BODashboardPage.IPressOnTDDChecksButton();
        }

        [Given(@"I Save the CCD conditions")]
        [When(@"I Save the CCD conditions")]
        [Then(@"I Save the CCD conditions")]
        public void GivenISaveTheCCDConditions()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_INPUTTER)
            {
                FODashboardPage.SaveUtilizationRequestDetails();
            }
            BODashboardPage.SaveUtilizationRequestDetails();
        }

        [When(@"I Close the Utilization Request popup")]
        [Then(@"I Close the Utilization Request popup")]
        public void WhenICloseTheUtilizationRequestPopup()
        {
            FODashboardPage.CloseUtilizationRequestPopup();
        }

        [Then(@"the Utilization Request is correctly displayed on the FO Dashboard with status '(.*)'")]
        public void ThenTheUtilizationRequestIsCorrectlyDisplayedOnTheDashboardWithStatus(string status)
        {
            CommonPageActions.SwitchToMainFrame();
            FODashboardPage.Validate().ValidateRequestStatusByCufNumber(Constants.CUF_NUMBER, status);
        }

        [Then(@"the saved Utilization Request is correctly displayed on the FO Dashboard with status '(.*)'")]
        public void ThenTheSavedUtilizationRequestIsCorrectlyDisplayedOnTheFODashboardWithStatus(string status)
        {
            CommonPageActions.SwitchToMainFrame();

            if (!scenarioContext.TryGetValue("cufNumber", out var cufNumberValue) || cufNumberValue is not string cufNumber)
                throw new Exception("ScenarioContext is missing 'cufNumber' or it is not a string.");

            FODashboardPage.Validate().ValidateRequestStatusByCufNumber(cufNumber, status);
        }

        [Then(@"the cloned Utilization Request is correctly displayed on the FO Dashboard with status '(.*)'")]
        public async System.Threading.Tasks.Task ThenTheClonedUtilizationRequestIsCorrectlyDisplayedOnTheFODashboardWithStatusAsync(string status)
        {
            CommonPageActions.SwitchToMainFrame();
            FODashboardPage.Validate().ValidateClonedRequestDataInFOGrid(status);
            await FODashboardPage.DeleteUtilizationRequest(Constants.CLONED_CUF_NUMBER);
        }

        [Given(@"I have a '(.*)' '(.*)' utilization request with status '(.*)' and the following tasks")]
        public void GivenIHaveAUtilizationRequestWithStatusAndTheFollowingTasks(string department, string utilizationType, string status, Table tasksTable)
        {
            NewUtilizationRequestModel newUtilizationRequestData = null;
            List<Models.Task> taskList = new List<Models.Task>();

            foreach (var row in tasksTable.Rows)
            {
                Models.Task task = new Models.Task(
                    row["Department"],
                    row["TaskStatus"],
                    row["Assignee"],
                    row.ContainsKey("InputtedBy") ? row["InputtedBy"] : null
                );
                taskList.Add(task);
            }

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewCashUtilizationRequestData(department, status, taskList);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewNonCashUtilizationRequestData(department, status, taskList);
                    break;
                case Constants.TRADEFINANCE_UTILIZATION:
                    newUtilizationRequestData = new Data.NewTradeFinanceUtilizationRequestData(department, status, taskList);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }

            if (newUtilizationRequestData == null) return;

            if (utilizationType == Constants.CASH_UTILIZATION || utilizationType == Constants.NONCASH_UTILIZATION)
            {
                var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                    Constants.USER_PASSWORD).CreateUtilizationRequest(newUtilizationRequestData);
            }
            else if (utilizationType == Constants.TRADEFINANCE_UTILIZATION)
            {
                var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                    Constants.USER_PASSWORD).CreateTradeFinanceUtilizationRequest(newUtilizationRequestData);
            }
            
            scenarioContext.Add("status", status);
            scenarioContext.Add("utilizationType", utilizationType);
        }

        [Given(@"I have a '(.*)' '(.*)' utilization request with status '(.*)' and the following tasks for automatic booking")]
        public void GivenIHaveAUtilizationRequestWithStatusAndTheFollowingTasksForAutomaticBooking(string department, string utilizationType, string status, Table tasksTable)
        {
            NewUtilizationRequestModel newUtilizationRequestData = null;
            List<Models.Task> taskList = new List<Models.Task>();

            foreach (var row in tasksTable.Rows)
            {
                Models.Task task = new Models.Task(
                    row["Department"],
                    row["TaskStatus"],
                    row["Assignee"],
                    row.ContainsKey("InputtedBy") ? row["InputtedBy"] : null
                );
                taskList.Add(task);
            }

            newUtilizationRequestData = new Data.NewCashUtilizationRequestDataForAutomaticBooking(department, status, taskList);

            if (newUtilizationRequestData == null) return;
            var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                Constants.USER_PASSWORD).CreateUtilizationRequest(newUtilizationRequestData);

            scenarioContext.Add("status", status);
            scenarioContext.Add("utilizationType", utilizationType);
        }

        [Given(@"I have a '(.*)' '(.*)' utilization request with status '(.*)' and the following tasks without assignee")]
        public void GivenIHaveAUtilizationRequestWithStatusAndTheFollowingTasksWithoutAssignee(string department, string utilizationType, string status, Table tasksTable)
        {
            NewUtilizationRequestModel newUtilizationRequestData = null;
            List<Models.Task> taskList = new List<Models.Task>();

            foreach (var row in tasksTable.Rows)
            {
                Models.Task task = new Models.Task(row["Department"], row["TaskStatus"]);
                taskList.Add(task);
            }

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewCashUtilizationRequestData(department, status, taskList);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewNonCashUtilizationRequestData(department, status, taskList);
                    break;
                case Constants.TRADEFINANCE_UTILIZATION:
                    newUtilizationRequestData = new Data.NewTradeFinanceUtilizationRequestData(department, status, taskList);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }

            if (newUtilizationRequestData == null) return;

            if(utilizationType == Constants.CASH_UTILIZATION || utilizationType == Constants.NONCASH_UTILIZATION)
            {
                var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                    Constants.USER_PASSWORD).CreateUtilizationRequest(newUtilizationRequestData);
            }
            else if (utilizationType == Constants.TRADEFINANCE_UTILIZATION)
            {
                var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                    Constants.USER_PASSWORD).CreateTradeFinanceUtilizationRequest(newUtilizationRequestData);
            }

            scenarioContext.Add("utilizationType", utilizationType);
        }

        [Then(@"the Total Requests counter is correctly updated")]
        public void ThenTheTotalRequestsCounterIsCorrectlyUpdated()
        {
            string totalRequestsNumber = null;
            scenarioContext.TryGetValue("TotalRequestsNumber", out totalRequestsNumber);
            FODashboardPage.Validate().ValidateTotalRequestsCounter(totalRequestsNumber);
        }

        [When(@"the other tabs are enabled")]
        [Then(@"the other tabs are enabled")]
        public void ThenTheOtherTabsAreEnabled()
        {
            FODashboardPage.Validate().ValidateAttachmentsTabIsEnabled();
            FODashboardPage.Validate().ValidateCommentsTabIsEnabled();
            FODashboardPage.Validate().ValidateDepartmentsTabIsEnabled();
        }

        [Then(@"a validation message is displayed ""(.*)""")]
        public void ThenAValidationMessageIsDisplayed(string message)
        {
            FODashboardPage.Validate().ValidateNotificationErrorOnPopup(message);
        }

        [Then(@"the other tabs are disabled")]
        public void ThenTheOtherTabsAreDisabled()
        {
            FODashboardPage.Validate().ValidateAttachmentsTabIsDisabled();
            FODashboardPage.Validate().ValidateCommentsTabIsDisabled();
            FODashboardPage.Validate().ValidateDepartmentsTabIsDisabled();
        }

        [Given(@"I have a '(.*)' '(.*)' utilization request with status '(.*)'")]
        public void GivenIHaveAUtilizationRequestWithStatus(string department, string utilizationType, string status)
        {
            var newUtilizationRequestData = new Data.NewCashUtilizationRequestData(department, status);
            var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department), 
                Constants.USER_PASSWORD).CreateUtilizationRequest(newUtilizationRequestData);

            scenarioContext.Add("utilizationType", utilizationType);
        }

        [Given(@"I select the request from the FO Dashboard")]
        [When(@"I select the request from the FO Dashboard")]
        public void GivenISelectTheRequestFromTheFODashboard()
        {
            FODashboardPage.OpenRequestDetailsByCufNumber(Constants.CUF_NUMBER);
        }

        [Given(@"I select the request from the BO Dashboard")]
        [When(@"I select the request from the BO Dashboard")]
        [Then(@"I select the request from the BO Dashboard")]
        public void GivenISelectTheRequestFromTheBODashboard()
        {
            BODashboardPage.OpenRequestDetailsByCufNumber(Constants.CUF_NUMBER);
        }

        [When(@"I select the request for automatic booking from the BO Dashboard")]
        public void GivenISelectTheRequestForAutomaticBookingFromTheBODashboard()
        {
            BODashboardPage.OpenRequestDetailsByCufNumber(Constants.AUTOMATIC_BOOK_CUF_NUMBER);
        }

        [Given(@"I select the department for '(.*)'")]
        [When(@"I select the department for '(.*)'")]
        [Then(@"I select the department for '(.*)'")]
        public void GivenISelectTheDepartmentFor(string user)
        {
            switch (user)
            {
                case Constants.CFI_USER:
                    BODashboardPage.SelectCFIDepartment();
                    break;
                default:
                    break;
            }
        }

        [Given(@"I edit the request from the FO Dashboard")]
        public void GivenIEditTheRequestFromFODashboard()
        {
            FODashboardPage.EditRequest();
            FODashboardPage.SwitchToPopup();
        }

        [Given(@"I edit the request from the BO Dashboard")]
        [When(@"I edit the request from the BO Dashboard")]
        public void GivenIEditTheRequestFromBODashboard()
        {
            BODashboardPage.EditRequest();
            BODashboardPage.SwitchToPopup();
        }

        [Given(@"I edit the request for automatic booking from the BO Dashboard")]
        [When(@"I edit the request for automatic booking from the BO Dashboard")]
        public void GivenIEditTheRequestForAutomaticBookingFromBODashboard()
        {
            BODashboardPage.EditAutomaticBookingRequest();
            BODashboardPage.SwitchToPopup();
        }

        [When(@"I check the overrides '(.*)'")]
        public void ThenICheckTheOverrides(string overridesOption)
        {
            BODashboardPage.CheckOverrides("This is a remark for override", overridesOption);
        }

        [When(@"I check the overrides for non-cash")]
        public void ThenICheckTheOverridesForNonCash()
        {
            BODashboardPage.CheckOverridesForNonCash();
        }

        [Given(@"I open the Comments tab")]
        public void GivenIOpenTheCommentsTab()
        {
            FODashboardPage.OpenCommentsTabOnPopup();
        }

        [When(@"I open the Departments tab")]
        public void WhenIOpenTheDepartmentsTab()
        {
            FODashboardPage.OpenDepartmentsTabOnPopup();
        }

        [When(@"I open the TDD Checks tab")]
        public void WhenIOpenTheTDDChecksTab()
        {
            FODashboardPage.OpenTDDChecksTabOnPopup();
        }

        [When(@"I add a comment with the following details")]
        public void GivenIAddACommentWithTheFollowingDetails(Table commentDetailsTable)
        {
            foreach (var row in commentDetailsTable.Rows)
            {
                FODashboardPage.ClickAddCommentButton();

                List<string> departments = new List<string> { row["department1"],
                                                            row["department2"],
                                                            row["department3"]
                                                            };
                FODashboardPage.AddCommentRecepients(departments);

                FODashboardPage.FillComment(row["text"]);
                // This will be used for validating the comment's details
                scenarioContext.Add("commentText", row["text"]);

                FODashboardPage.ClickAddCommentLink();
            }
        }

        [When(@"I send a comment with the following details")]
        public void WhenISendACommentWithTheFollowingDetails(Table commentDetailsTable)
        {
            foreach (var row in commentDetailsTable.Rows)
            {
                FODashboardPage.ClickAddCommentButton();

                List<string> departments = new List<string> { row["department1"],
                                                            row["department2"],
                                                            row["department3"] };
                FODashboardPage.AddCommentRecepients(departments);

                FODashboardPage.FillComment(row["text"]);
                // This will be used for validating the comment's details
                scenarioContext.Add("commentText", row["text"]);

                FODashboardPage.ClickSendCommentLink();
            }
        }

        [Then(@"the comment is correctly displayed in the comments list for '(.*)' and '(.*)'")]
        public void ThenTheCommentIsCorrectlyDisplayedInTheCommentsListForAnd(string department, string user)
        {
            if (!scenarioContext.TryGetValue("utilizationType", out var utilizationTypeValue) || utilizationTypeValue is not string utilizationType)
                throw new Exception("ScenarioContext is missing 'utilizationType' or it is not a string.");

            if (!scenarioContext.TryGetValue("commentText", out var commentTextValue) || commentTextValue is not string commentText)
                throw new Exception("ScenarioContext is missing 'commentText' or it is not a string.");

            FODashboardPage.Validate().ValidateCommentDetailsOnPopup(department, user, commentText);

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateCashCommentDetailsOnPopup(department, user, commentText);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateNonCashCommentDetailsOnPopup(department, user, commentText);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }            
        }

        [Then(@"the data is correctly displayed in all the columns")]
        public void ThenTheDataIsCorrectlyDisplayedInAllTheColumns()
        {
            var existingUtilizationRequestData = new Data.ExistingUtilizationRequestData();

            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");
            
            if (!scenarioContext.TryGetValue("utilizationType", out var utilValue) || utilValue is not string utilizationType)
                throw new Exception("ScenarioContext is missing 'utilizationType' or it is not a string.");

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateCashRequestDataInFOGrid(existingUtilizationRequestData, status);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateNonCashAndTradeFinanceRequestDataInFOGrid(existingUtilizationRequestData, status);
                    break;
                case Constants.TRADEFINANCE_UTILIZATION:
                    FODashboardPage.Validate().ValidateNonCashAndTradeFinanceRequestDataInFOGrid(existingUtilizationRequestData, status);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }
        }

        [Then(@"a CUF excel warning message is displayed '(.*)'")]
        public void ThenACufExcelWarningMessageIsDisplayed(string message)
        {
            FODashboardPage.Validate().ValidateCUFexcelWarningMessageBeforeSubmit(message);
        }

        [Given(@"I assign to me the request")]
        [When(@"I assign to me the request")]
        [Then(@"I assign to me the request")]
        public void GivenIAssignToMeTheRequest()
        {
            BODashboardPage.AssignToMe();
        }

        [When(@"I press on Reject")]
        public void WhenIPressOnReject()
        {
            BODashboardPage.Reject();
        }

        [Given(@"I press on Approve")]
        [When(@"I press on Approve")]
        [Then(@"I press on Approve")]
        public void WhenIPressOnApprove()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TFS_USER)
            {
                CommonPageActions.SwitchToMainFrame();
                BODashboardPage.SwitchToPopup();
            }

            if (user == Constants.TCFMO_AUTHORIZER) BODashboardPage.Approve();
            else if (user == Constants.CS_AUTHORIZER) BODashboardPage.Approve();
            else if (user == Constants.TFS_AUTHORIZER) BODashboardPage.Approve();
            else
            {
                BODashboardPage.Approve();
                CommonPageActions.SwitchToMainFrame();
                FODashboardPage.WaitForLoadingMessage();
            }
        }

        [Then(@"I cannot Confirm Rejection without filling in a comment")]
        public void ThenICannotConfirmRejectionWithoutFillingInAComment()
        {
            BODashboardPage.Validate().ValidateConfirmRejectionButtonIsDisabled();
        }

        [Given(@"the approval buttons are disabled for the '(.*)'")]
        [When(@"the approval buttons are disabled for the '(.*)'")]
        public void WhenTheApprovalButtonsAreDisabledForThe(string user)
        {
            if (user == Constants.TCFMO_INPUTTER)
            {
                FODashboardPage.Validate().ValidateInputDoneButtonIsDisabled();
                return;
            }
            else if (user == Constants.TCFMO_AUTHORIZER)
            {
                FODashboardPage.Validate().ValidateReinputButtonIsDisabled();
                FODashboardPage.Validate().ValidateRejectButtonIsDisabled();
                return;
            }

            BODashboardPage.Validate().ValidateCorrectionButtonIsDisabled();
            BODashboardPage.Validate().ValidateRejectButtonIsDisabled();

            if (user == Constants.CS_INPUTTER)
            {
                BODashboardPage.Validate().ValidateInputDoneButtonIsDisabled();
                return;
            }
            else if (user == Constants.CS_AUTHORIZER)
            {
                BODashboardPage.Validate().ValidateReinputButtonIsDisabled();
                BODashboardPage.Validate().ValidateApproveButtonIsDisabled();
            }
            else if (user == Constants.TFS_INPUTTER)
            {
                BODashboardPage.Validate().ValidateInputDoneButtonIsDisabled();
                return;
            }
            else if (user == Constants.TFS_AUTHORIZER)
            {
                BODashboardPage.Validate().ValidateReinputButtonIsDisabled();
            }
        }

        [Then(@"the approval buttons are enabled for the '(.*)'")]
        public void ThenTheApprovalButtonsAreEnabledForThe(string user)
        {
            if (user == Constants.TCFMO_INPUTTER)
            {
                BODashboardPage.Validate().ValidateInputDoneButtonIsEnabled();
                return;
            }
            else if (user == Constants.TCFMO_AUTHORIZER)
            {
                FODashboardPage.Validate().ValidateReinputButtonIsEnabled();
                FODashboardPage.Validate().ValidateRejectButtonIsEnabled();
                return;
            }

            BODashboardPage.Validate().ValidateCorrectionButtonIsEnabled();
            BODashboardPage.Validate().ValidateRejectButtonIsEnabled();

            if (user == Constants.CS_INPUTTER)
            {
                BODashboardPage.Validate().ValidateInputDoneButtonIsEnabled();
                return;
            }
            else if (user == Constants.CS_AUTHORIZER)
            {
                BODashboardPage.Validate().ValidateReinputButtonIsEnabled();
                BODashboardPage.Validate().ValidateApproveButtonIsEnabled();
            }
            else if (user == Constants.TFS_INPUTTER)
            {
                BODashboardPage.Validate().ValidateInputDoneButtonIsEnabled();
                return;
            }
            else if (user == Constants.TFS_AUTHORIZER)
            {
                BODashboardPage.Validate().ValidateReinputButtonIsEnabled();
            }
        }

        [Then(@"the Assign to me button is disabled")]
        public void ThenTheAssignToMeButtonIsDisabled()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_INPUTTER || user == Constants.TCFMO_AUTHORIZER)
            {
                FODashboardPage.Validate().ValidateAssignToMeButtonIsDisabled();
            }

            BODashboardPage.Validate().ValidateAssignToMeButtonIsDisabled();
        }
        
        [When(@"the task is displayed in BO dashboard with department status '(.*)', general status '(.*)' and '(.*)' as assignee")]
        [Then(@"the task is displayed in BO dashboard with department status '(.*)', general status '(.*)' and '(.*)' as assignee")]
        public void ThenTheTaskIsDisplayedInBODashboardWithDepartmentStatusGeneralStatusAndAsAssignee(
                                        string departmentStatus, string generalStatus, string assignee)
        {
            CommonPageActions.SwitchToMainFrame();
            BODashboardPage.Validate().ValidateDepartmentStatusByCufNumber(Constants.CUF_NUMBER, departmentStatus);
            BODashboardPage.Validate().ValidateGeneralStatusByCufNumber(Constants.CUF_NUMBER, generalStatus);
            BODashboardPage.Validate().ValidateAssigneeByCufNumber(Constants.CUF_NUMBER, assignee);
        }

        [Then(@"the autom book task is displayed in BO dashboard with department status '(.*)', general status '(.*)' and '(.*)' as assignee")]
        public void ThenTheAutomBookTaskIsDisplayedInBODashboardWithDepartmentStatusGeneralStatusAndAsAssignee(
                                        string departmentStatus, string generalStatus, string assignee)
        {
            CommonPageActions.SwitchToMainFrame();
            BODashboardPage.Validate().ValidateDepartmentStatusByCufNumber(Constants.AUTOMATIC_BOOK_CUF_NUMBER, departmentStatus);
            BODashboardPage.Validate().ValidateGeneralStatusByCufNumber(Constants.AUTOMATIC_BOOK_CUF_NUMBER, generalStatus);
            BODashboardPage.Validate().ValidateAssigneeByCufNumber(Constants.AUTOMATIC_BOOK_CUF_NUMBER, assignee);
        }


        [Then(@"the task is displayed in FO dashboard with department status '(.*)', general status '(.*)' and '(.*)' as assignee")]
        public void ThenTheTaskIsDisplayedInFODashboardWithDepartmentStatusGeneralStatusAndAsAssignee(string departmentStatus, string generalStatus, string assignee)
        {
            CommonPageActions.SwitchToMainFrame();
            FODashboardPage.Validate().ValidateDepartmentStatusByCufNumber(Constants.CUF_NUMBER, departmentStatus);
            FODashboardPage.Validate().ValidateGeneralStatusByCufNumber(Constants.CUF_NUMBER, generalStatus);
            FODashboardPage.Validate().ValidateAssigneeByCufNumber(Constants.CUF_NUMBER, assignee);
        }


        [When(@"I fill in a comment")]
        public void WhenIFillInAComment()
        {
            BODashboardPage.FillComment("Testing the Reject action");
        }

        [When(@"I confirm the rejection")]
        public void WhenIConfirmTheRejection()
        {
            BODashboardPage.ConfirmRejection();
        }

        [When(@"I logout from DEAL application")]
        [Then(@"I logout from DEAL application")]
        public void ThenILogoutFromDEALApplication()
        {
            FODashboardPage.WaitForLoadingMessage();
            LoginPage.ClickLogoutButton();
            LoginPage.ClickSecondLoginButton();
        }

        [Given(@"I open the actions menu")]
        [When(@"I open the actions menu")]
        public void GivenIOpenTheActionsMenu()
        {
            FODashboardPage.OpenActionsMenu();
        }

        [When(@"I press Cancel")]
        public void WhenIPressCancel()
        {
            FODashboardPage.ClickCancelInMenu();
            FODashboardPage.SwitchToPopup();
        }

        [When(@"I confirm the cancellation")]
        public void WhenIConfirmTheCancellation()
        {
            FODashboardPage.ConfirmCancellation();
        }

        [When(@"I fill in a cancellation comment")]
        public void WhenIFillInACancellationComment()
        {
            FODashboardPage.FillCancellationComment("Testing the Cancel action");
        }

        [Then(@"the Utilization Request is not displayed anymore on the BO Dashboard")]
        public void ThenTheUtilizationRequestIsNotDisplayedAnymoreOnTheBODashboard()
        {
            BODashboardPage.Validate().ValidateRequestNotInBODashboard(Constants.CUF_NUMBER);
        }

        [Then(@"Cancel option is disabled")]
        public void ThenCancelOptionIsDisabled()
        {
            FODashboardPage.Validate().ValidateCancelOptionInMenuDisabled();
        }

        [Then(@"Delete option is disabled")]
        public void ThenDeleteOptionIsDisabled()
        {
            FODashboardPage.Validate().ValidateDeleteOptionInMenuDisabled();
        }

        [When(@"I press Delete")]
        public void WhenIPressDelete()
        {
            FODashboardPage.ClickDeleteInMenu();
            FODashboardPage.SwitchToPopup();
        }

        [When(@"I fill in a deletion comment")]
        public void WhenIFillInADeletionComment()
        {
            FODashboardPage.FillDeletionComment("Testing the Delete action");
        }

        [When(@"I confirm the deletion")]
        public void WhenIConfirmTheDeletion()
        {
            FODashboardPage.ConfirmDeletion();
        }

        [Then(@"the Utilization Request is not displayed anymore on the FO Dashboard")]
        public void ThenTheUtilizationRequestIsNotDisplayedAnymoreOnTheFODashboard()
        {
            CommonPageActions.SwitchToMainFrame();
            FODashboardPage.Validate().ValidateRequestNotInFODashboard(Constants.CUF_NUMBER);
        }

        [Given(@"I fill in the mandatory Conditions fields")]
        [When(@"I fill in the mandatory Conditions fields")]
        [Then(@"I fill in the mandatory Conditions fields")]
        public void GivenIFillInTheMandatoryConditionsFields()
        {
            BODashboardPage.FillCAFCondition("This is a test remark for caf condition");
        }

        [Given(@"I fill in the CCD approval information")]
        [When(@"I fill in the CCD approval information")]
        public void GivenIFillInTheCCDApprovalInformation()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_AUTHORIZER)
            {
                FODashboardPage.FillSecondaryCollateralCode("102");
                FODashboardPage.FillCaseNumber("1");
                return;
            }

            BODashboardPage.FillSecondaryCollateralCode("102");
            BODashboardPage.FillCaseNumber("1");
        }

        [When(@"I confirm the approval")]
        public void WhenIConfirmTheApproval()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_AUTHORIZER)
            {
                FODashboardPage.ConfirmApproval();
                return;
            }
            BODashboardPage.ConfirmApproval();

            FODashboardPage.SwitchToMainFrame();
            FODashboardPage.WaitForLoadingMessage();
        }

        [When(@"I submit the request")]
        public void WhenISubmitTheRequest()
        {
            FODashboardPage.SubmitRequest();
        }

        [Then(@"the request details are correctly displayed in the Details tab")]
        public void ThenTheRequestDetailsAreCorrectlyDisplayedInTheDetailsTab()
        {
            string utilizationType = null;
            scenarioContext.TryGetValue("utilizationType", out utilizationType);

            CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectCommonDetails();

            if (utilizationType == Constants.CASH_UTILIZATION)
            {
                CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectCommonCashNonCashDetails();
                CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectCashDetails();
            }
            else if (utilizationType == Constants.NONCASH_UTILIZATION)
            {
                CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectCommonCashNonCashDetails();
                CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectNonCashDetails();
            }
            else if (utilizationType == Constants.TRADEFINANCE_UTILIZATION)
            {
                CommonDashboardPage.Validate().ValidateSelectedRequestHasCorrectTradeFinanceDetails();
            }
        }

        [Then(@"the request comments are correctly displayed in the Comments tab for '(.*)' and '(.*)'")]
        public void ThenTheRequestCommentsAreCorrectlyDisplayedInTheCommentsTabForAnd(string department, string user)
        {
            if (!scenarioContext.TryGetValue("utilizationType", out var utilizationTypeValue) || utilizationTypeValue is not string utilizationType)
                throw new Exception("ScenarioContext is missing 'utilizationType' or it is not a string.");
            
            FODashboardPage.OpenCommentsTabOnDashboard();
            
            if (!scenarioContext.TryGetValue("commentText", out var commentTextValue) || commentTextValue is not string commentText)
                throw new Exception("ScenarioContext is missing 'commentText' or it is not a string.");

            FODashboardPage.Validate().ValidateCommentsInDashboard(department, user, commentText);

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateCashCommentsInDashboard(department, user, commentText);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    FODashboardPage.Validate().ValidateNonCashCommentsInDashboard(department, user, commentText);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }    
        }

        [Given(@"I have a '(.*)' '(.*)' utilization request with status '(.*)' and the following comments")]
        public void GivenIHaveAUtilizationRequestWithStatusAndTheFollowingComments(string department, string utilizationType, string status, Table commentsTable)
        {
            NewUtilizationRequestModel newUtilizationRequestData = null;

            List<Models.Task> taskListCash = new List<Models.Task> { new Models.Task("CCD", "PENDING"),
                                                                    new Models.Task("CFI", "PENDING"),
                                                                    new Models.Task("CS", "PENDING") };
            List<Models.Task> taskListNonCash = new List<Models.Task> { new Models.Task("CCD", "PENDING"),
                                                                        new Models.Task("CFI", "PENDING"),
                                                                        new Models.Task("TFS", "PENDING") };

            List<Comment> commentList = new List<Comment>();
            foreach (var row in commentsTable.Rows)
            {
                List<string> departments = new List<string> { row["department1"],
                                                            row["department2"],
                                                            row["department3"] };

                Comment comment = new Comment(row["comment"], departments);
                scenarioContext.Add("commentText", comment.CommentText);
                commentList.Add(comment);
            }

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewCashUtilizationRequestData(department, status, taskListCash, commentList);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    newUtilizationRequestData = new Data.NewNonCashUtilizationRequestData(department, status, taskListNonCash, commentList);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }

            if (newUtilizationRequestData == null) return;
            var newUtilizationRequest = DealUnitTest.Init(DealUnitTest.GetUsernameByDepartment(department),
                Constants.USER_PASSWORD).CreateUtilizationRequest(newUtilizationRequestData);

            scenarioContext.Add("utilizationType", utilizationType);
        }

        [When(@"I update the comment with the following details")]
        public void WhenIUpdateTheCommentWithTheFollowingDetails(Table commentDetailsTable)
        {
            foreach (var row in commentDetailsTable.Rows)
            {
                FODashboardPage.ClickEditCommentLink();
                FODashboardPage.ClearComment();
                FODashboardPage.FillComment(row["comment"]);
                // This will be used for validating the comment's details
                scenarioContext["commentText"] = row["comment"];
                FODashboardPage.ClickUpdateCommentLink();
            }
        }

        [Then(@"the operations department is checked and not editable")]
        public void ThenTheOperationsDepartmentIsCheckedAndNotEditable()
        {
            string utilizationType = null;
            scenarioContext.TryGetValue("utilizationType", out utilizationType);

            if (utilizationType == Constants.CASH_UTILIZATION)
            {
                FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.CS_DEP_IN_POPUP);
                FODashboardPage.Validate().ValidateDepartmentCheckboxIsChecked(Constants.CS_DEP_IN_POPUP);
            }
            else if (utilizationType == Constants.NONCASH_UTILIZATION)
            {
                FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.TFS_DEP_IN_POPUP);
                FODashboardPage.Validate().ValidateDepartmentCheckboxIsChecked(Constants.TFS_DEP_IN_POPUP);
            }
        }

        [Then(@"the CCD department is checked and not editable")]
        public void ThenTheCCDDepartmentIsCheckedAndNotEditable()
        {
            FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.CCD_DEP_IN_POPUP);
            FODashboardPage.Validate().ValidateDepartmentCheckboxIsChecked(Constants.CCD_DEP_IN_POPUP);
        }

        [Given(@"I fill in Credit Insurance")]
        public void GivenIFillInCreditInsurance(Table creditInsuranceInfo)
        {
            FODashboardPage.ClickTransactionLink();
            FODashboardPage.SetCreditInsuranceYes();
            foreach (var row in creditInsuranceInfo.Rows)
            {
                FODashboardPage.FillInCreditInsurance(row["Company"], row["Type"], row["Explanation"]);
            }
        }

        [Given(@"I fill in the Pricing Information")]
        public void GivenIFillInThePricingInformation()
        {
            FODashboardPage.SelectInterestResetFrequency(Constants.INTEREST_RESET_FREQUENCY[1]);
            FODashboardPage.FillInterestRate(Constants.INTEREST_RATE);
        }

        [Given(@"I fill in the '(.*)'")]
        [When(@"I fill in the '(.*)'")]
        public void GivenIFillInThe(string departmentCode)
        {
            FODashboardPage.SelectDepartmentCode(departmentCode);
        }
        
        [Given(@"I fill in the Primary Collateral Code")]
        [When(@"I fill in the Primary Collateral Code")]
        public void GivenIFillInThePrimaryCollateralCode()
        {
            FODashboardPage.FillInPrimaryCollateralCode();
        }

        [Given(@"I fill in the Drawdown Account No")]
        public void GivenIFillInTheDrawdownAccountNo()
        {
            FODashboardPage.FillInDrawdownAccountNo();
        }

        [Given(@"I fill in a Supplier")]
        public void GivenIFillInASupplier()
        {
            FODashboardPage.ClickRelationLink();
            FODashboardPage.PressAddSupplierButton();
            FODashboardPage.FillInSupplier();
        }

        [Given(@"I fill in a Buyer")]
        public void GivenIFillInABuyer()
        {
            FODashboardPage.AddBuyerButton();
            FODashboardPage.FillInBuyer();
        }

        [Given(@"I fill in Forwarder/Agent/Warehouse/Broker")]
        public void GivenIFillInAgentWarehouseBroker()
        {
            FODashboardPage.ClickAddForwarderButton();
            FODashboardPage.FillInForwarder();
            FODashboardPage.ClickAddWarehouseButton();
            FODashboardPage.FillInWarehouse();

            string utilizationType = null;
            scenarioContext.TryGetValue("utilizationType", out utilizationType);

            if (utilizationType == Constants.CASH_UTILIZATION)
            {
                FODashboardPage.FillInAgent();
            }

            FODashboardPage.FillInInsurance();
        }

        [Given(@"I fill in Issuance/Negotiation/Discounting/Deferred")]
        public void GivenIFillInIssuanceNegotiationDiscountingDeferred()
        {
            FODashboardPage.FillInIssuance();
            FODashboardPage.FillInNegotiation();
            FODashboardPage.FillInDiscounting();
            FODashboardPage.FillInDeferred();
        }

        [Given(@"I fill in the Charge Code")]
        public void GivenIFillInTheChargeCode()
        {
            FODashboardPage.FillInChargeCode();
            FODashboardPage.FillInChargeAmount();
            FODashboardPage.FillInChargeDate();
        }

        [Given(@"I fill in Commission")]
        public void GivenIFillInCommission()
        {
            FODashboardPage.SetCommissionYes();
            FODashboardPage.FillInCommissionType();
            FODashboardPage.FillInCommissionRate();
            FODashboardPage.FillInCommissionFrequency();
            FODashboardPage.FillInCommissionMinnimum();
            FODashboardPage.FillInPricingInstructions();
        }

        [Given(@"I fill in the Registry Code")]
        public void GivenIFillInTheRegistryCode()
        {
            FODashboardPage.ClickAgreementLink();
            FODashboardPage.FillInRegistryCode();
        }

        [Given(@"I fill in the Registry Code for automatic booking")]
        public void GivenIFillInTheRegistryCodeForAutomaticBooking()
        {
            FODashboardPage.ClickAgreementLink();
            FODashboardPage.FillInRegistryCodeForAutomaticBooking();
        }

        [When(@"I press Clone")]
        public void WhenIPressClone()
        {
            FODashboardPage.ClickCloneInMenu();
            FODashboardPage.SwitchToPopup();
        }

        [When(@"I fill in the required fields")]
        public void WhenIFillInTheRequiredFields(Table table)
        {
            foreach (var row in table.Rows)
            {
                FODashboardPage.ClickTransactionLink();
                FODashboardPage.TypeLoanAmount(row["Loan Amount"]);
                FODashboardPage.SelectTransactionCurrency(row["Currency"]);
                FODashboardPage.SelectKomgo();
                FODashboardPage.SelectKomgoOriginated();
            }
        }

        [Given(@"I open the History page")]
        public void GivenIOpenTheHistoryPage()
        {
            HistoryPage.OpenHistoryMenuItem();
        }

        [Given(@"I select the request from the History table")]
        public void GivenISelectTheRequestFromTheHistoryTable()
        {
            HistoryPage.OpenRequestDetailsByCufNumber(Constants.CUF_NUMBER);
        }

        [Given(@"the TCF MidOffice button is hidden")]
        public void GivenTheTCFMidOfficeButtonIsHidden()
        {
            FODashboardPage.Validate().ValidateTCFMidOfficeButtonIsHidden();
        }

        [Then(@"the TCF MidOffice button is displayed")]
        public void ThenTheTCFMidOfficeButtonIsDisplayed()
        {
            FODashboardPage.Validate().ValidateTCFMidOfficeButtonIsDisplayed();
        }

        [Then(@"I send the Utilization Request to TCF MidOffice")]
        public void ThenISendTheUtilizationRequestToTCFMidOffice()
        {
            FODashboardPage.ClickSendToTCFMidOffice();
        }

        [Then(@"the action buttons are not displayed")]
        public void ThenTheActionButtonsAreNotDisplayed()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_INPUTTER)
            {
                FODashboardPage.Validate().ValidateAssignToMeButtonIsHidden();
                FODashboardPage.Validate().ValidateRejectButtonIsHidden();
                FODashboardPage.Validate().ValidateReinputButtonIsHidden();
                return;
            }

            BODashboardPage.Validate().ValidateAssignToMeButtonIsHidden();
            BODashboardPage.Validate().ValidateCorrectionButtonIsHidden();
            BODashboardPage.Validate().ValidateRejectButtonIsHidden();
            BODashboardPage.Validate().ValidateReinputButtonIsHidden();
        }

        [When(@"I press on Input done")]
        public void WhenIPressOnInputDone()
        {
            string user = null;
            scenarioContext.TryGetValue("User", out user);
            if (user == Constants.TCFMO_INPUTTER)
            {
                FODashboardPage.InputDone();
                return;
            }

            BODashboardPage.InputDone();
        }

        [When(@"I continue with the CATS missing information")]
        public void WhenIContinueWithTheCATSMissingInformation()
        {
            BODashboardPage.ContinueWithoutGuarantor();
    
            FODashboardPage.SwitchToMainFrame();
            FODashboardPage.WaitForLoadingMessage();
        }

        [When(@"I select the TDD tab in dashboard")]
        public void WhenISelectTheTDDTabInDashboard()
        {
            BODashboardPage.SelectTheTDDTabInDashboard();
        }
        
        [When(@"I fill in the mandatory non-cash information")]
        public void WhenIFillInTheMandatoryNoncashInformation()
        {
            BODashboardPage.FillInReceiver();
            BODashboardPage.FillInDateOfIssue();
            BODashboardPage.FillInPlaceOfExpiry();
            BODashboardPage.FillInSupplierAddress();
            BODashboardPage.FillInAvailableWith();
            BODashboardPage.FillInAvailableBy();
            BODashboardPage.SaveUtilizationRequestDetails();
        }        
    }
}