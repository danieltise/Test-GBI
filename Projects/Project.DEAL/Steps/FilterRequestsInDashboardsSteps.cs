using TechTalk.SpecFlow;
using Project.Deal.Pages;

namespace Project.Deal.Steps
{
    [Binding]
    class FilterRequestsInDashboardsSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FilterRequestsInDashboardsSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();

        [Given(@"I expand the filters section")]
        public void GivenIExpandTheFilterSection()
        {
            FODashboardPage.ExpandFiltersSection();
        }

        [Given(@"I fill in the customer")]
        public void GivenIFillInTheCustomer()
        {
            FODashboardPage.FilterFillInCustomer();
        }

        [Then(@"only filtered requests are displayed in the grid")]
        public void ThenOnlyFilteredRequestsAreDisplayedInTheGrid()
        {
            var existingUtilizationRequestData = new Data.ExistingUtilizationRequestData();
            
            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");

            FODashboardPage.Validate().ValidateCashRequestDataInFOGrid(existingUtilizationRequestData, status);

        }

        [Given(@"I fill in the CUF")]
        public void GivenIFillInTheCUF()
        {
            FODashboardPage.FilterFillInCUF();
        }

        [When(@"I press Apply")]
        public void WhenIPressApply()
        {
            FODashboardPage.FilterApplyButtonClick();
        }

        [Given(@"I fill in the Amount From")]
        public void GivenIFillInTheAmountFrom()
        {
            FODashboardPage.FilterFillInAmountFrom();
        }

        [Given(@"I fill in the Amount To")]
        public void GivenIFillInTheAmountTo()
        {
            FODashboardPage.FilterFillInAmountTo();
        }

        [Given(@"I fill in the Currency")]
        public void GivenIFillInTheCurrency()
        {
            FODashboardPage.FilterFillInCurrency();
        }

        [Given(@"I fill in the Status")]
        public void GivenIFillInTheStatus()
        {
            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");

            FODashboardPage.FilterFillInStatus(status);
        }

        [Given(@"I fill in the Back Office Department")]
        public void GivenIFillInTheBackOfficeDepartment()
        {
            FODashboardPage.FilterFillInBO();
        }

        [Then(@"only filtered requests are displayed in the BO grid")]
        public void ThenOnlyFilteredRequestsAreDisplayedInTheBOGrid()
        {
            var existingUtilizationRequestData = new Data.ExistingUtilizationRequestData();

            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");

            BODashboardPage.Validate().ValidateRequestDataInBOGrid(existingUtilizationRequestData, status);
        }

        [Given(@"I fill in the Currency in BO dashboard")]
        public void GivenIFillInTheCurrencyInBODashboard()
        {
            BODashboardPage.FilterBOFillInCurrency();
        }

        [Given(@"I fill in the General Status in BO dashboard")]
        public void GivenIFillInTheGeneralStatusInBODashboard()
        {
            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");
            
            BODashboardPage.FilterBOFillInGeneralStatus(status);
        }

        [Given(@"I fill in the FO Department")]
        public void GivenIFillInTheFODepartment()
        {
            BODashboardPage.FilterBOFillInFODepartment();
        }

        [Given(@"I fill in the Department status in BO dashboard")]
        public void GivenIFillInTheDepartmentStatusInBODashboard()
        {
            if (!scenarioContext.TryGetValue("status", out var statusValue) || statusValue is not string status)
                throw new Exception("ScenarioContext is missing 'status' or it is not a string.");
            
            BODashboardPage.FilterBOFillInDepartmentStatus(status);
        }

        [Given(@"I fill in the Assignee in BO dashboard as '(.*)'")]
        public void GivenIFillInTheAssigneeInBODashboardAs(string assignee)
        {
            BODashboardPage.FilterBOFillInAssignee(assignee);
        }
    }
}