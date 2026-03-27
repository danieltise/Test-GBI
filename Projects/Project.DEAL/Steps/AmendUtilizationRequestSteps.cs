using TechTalk.SpecFlow;
using Project.Deal.Pages;

namespace Project.Deal.Steps
{
    [Binding]
    public class AmendUtilizationRequestSteps
    {
        private readonly ScenarioContext scenarioContext;

        public AmendUtilizationRequestSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();
        private AmendmentsPage AmendmentsPage = new AmendmentsPage();

        [Given(@"I open the Amendments page")]
        public void GivenIOpenTheAmendmentsPage()
        {
            AmendmentsPage.OpenAmendmentsMenuItem();
        }
        [When(@"I fill in the Customer")]
        public void WhenIFillInTheCustomer()
        {
            AmendmentsPage.FillCustomer(Constants.CUSTOMER_NAME);
        }

        [Then(@"the Search is not possible")]
        public void ThenTheSearchIsNotPossible()
        {
            AmendmentsPage.Validate().ValidateSearchButtonIsDisabled();
        }

        [Then(@"I delete the Customer No")]
        public void ThenIDeleteTheCustomerNo()
        {
            AmendmentsPage.ClearCustomerNo();
        }

        [When(@"I fill in the CUF number as '(.*)'")]
        [Then(@"I fill in the CUF number as '(.*)'")]
        public void ThenIFillInTheCUFNumberAs(string CUFNo)
        {
            AmendmentsPage.FillCUFNo(CUFNo);
        }

        [When(@"I press Search")]
        public void WhenIPressSearch()
        {
            AmendmentsPage.ClickSearchButton();
        }

        [Then(@"a feedback message is displayed '(.*)'")]
        public void ThenAFeedbackMessageIsDisplayed(string message)
        {
            AmendmentsPage.Validate().ValidateFeedbackMessage(message);
        }

        [Then(@"the utilization request is displayed in the results grid with status '(.*)'")]
        public void ThenTheUtilizationRequestIsDisplayedInTheResultsGridWithStatus(string status)
        {
            AmendmentsPage.Validate().ValidateStatusByCUFNo(Constants.CUF_NUMBER, status);
        }

        [Then(@"the Amend button is not displayed")]
        public void ThenTheAmendButtonIsNotDisplayed()
        {
            AmendmentsPage.Validate().ValidateAmendButtonNotVisibleForCUF(Constants.CUF_NUMBER);
        }

        [Then(@"the utilization request is correctly displayed in the results grid")]
        public void ThenTheUtilizationRequestIsCorrectlyDisplayedInTheResultsGrid()
        {
            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");

            if (!scenarioContext.TryGetValue("utilizationType", out var utilValue) || utilValue is not string utilizationType)
                throw new Exception("ScenarioContext is missing 'utilizationType' or it is not a string.");

            switch (utilizationType)
            {
                case Constants.CASH_UTILIZATION:
                    AmendmentsPage.Validate().ValidateCashRequestDataInResultsGrid(status);
                    break;
                case Constants.NONCASH_UTILIZATION:
                    AmendmentsPage.Validate().ValidateNonCashRequestDataInResultsGrid(status);
                    break;
                default:
                    throw new Exception("This utilization type is not implemented yet: {utilizationType}.");
            }
        }

        [When(@"I press Amend")]
        public void WhenIPressAmend()
        {
            AmendmentsPage.ClickAmendButton();
            AmendmentsPage.SwitchToPopup();
        }

        [When(@"I confirm the amendment")]
        public void WhenIConfirmTheAmendment()
        {
            AmendmentsPage.ClickConfirmAmendmnet();
            AmendmentsPage.SwitchToMainFrame();
            AmendmentsPage.WaitForLoadingMessage();
        }

        [Then(@"the Amended utilization request is displayed in FO Dashboard with status '(.*)'")]
        public void ThenTheAmendedUtilizationRequestIsDisplayedInFODashboardWithStatus(string status)
        {
            AmendmentsPage.OpenDashboard();
            FODashboardPage.Validate().ValidateRequestStatusByCufNumber(Constants.AMENDED_CUF_NUMBER, status);
        }

        [When(@"I fill in the amendment type '(.*)'")]
        public void WhenIFillInTheAmendmentType(string amendment)
        {
            string typeOfAmendment = amendment;
            if (!scenarioContext.ContainsKey("AmendmentType"))
            {
                scenarioContext.Add("AmendmentType", typeOfAmendment);
            }
            else
            {
                scenarioContext["AmendmentType"] = typeOfAmendment;
            }

            var amendmentName = amendment.Split(' ');
            string amendmentType = string.Join("", amendmentName);
            AmendmentsPage.SelectAmendmendType(amendmentType);
        }

        [When(@"I go to the Dashboard")]
        [Then(@"I go to the Dashboard")]
        public void WhenIGoToTheDashboard()
        {
            AmendmentsPage.OpenDashboard();
        }

        [When(@"I edit the request from the FO Dashboard")]
        public void GivenIEditTheRequestFromFODashboard()
        {
            FODashboardPage.EditRequest();
            FODashboardPage.SwitchToPopup();
        }

        [When(@"I press Continue button")]
        public void WhenIPressContinueButton()
        {
            // Handling the case for popup "Product limit line code not found."
            if (scenarioContext.ContainsKey("User"))
            {
                if ((scenarioContext["User"].ToString() == "DealCLS") || (scenarioContext["User"].ToString() == "DealTCFMO_Input") || (scenarioContext["User"].ToString() == "DealTCFMO_Auth"))
                {
                    if (scenarioContext["User"].ToString() != "DealTCFMO_Input")
                    {
                        FODashboardPage.SwitchToPopup();
                    }
                    FODashboardPage.ClickContinueButton();
                    FODashboardPage.SwitchToMainFrame();
                    FODashboardPage.WaitForLoadingMessage();
                }
            }
        }

        [When(@"I press the Submit button")]
        public void WhenIPressTheSubmitButton()
        {
            AmendmentsPage.ClickSubmitButton();
            FODashboardPage.WaitForLoadingMessage();
            AmendmentsPage.SwitchToMainFrame();
            FODashboardPage.WaitForLoadingMessage();
        }

        [When(@"I check all departments")]
        public void WhenICheckAllDepartments()
        {
            FODashboardPage.FillInDepartmentsInPopup();
        }
    }
}