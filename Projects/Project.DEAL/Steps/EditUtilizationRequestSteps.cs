using TechTalk.SpecFlow;
using Project.Deal.Pages;

namespace Project.Deal.Steps
{
    [Binding]
    public class EditUtilizationRequestSteps
    {
        private readonly ScenarioContext scenarioContext;

        public EditUtilizationRequestSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();

        [Then(@"the departments data is not editable")]
        public void ThenTheDepartmentsDataIsNotEditable()
        {
            FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.CCD_DEP_IN_POPUP);
            FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.CFI_DEP_IN_POPUP);
            FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.CS_DEP_IN_POPUP);
            FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.BSS_DEP_IN_POPUP);
            if (scenarioContext["utilizationType"].ToString() == Constants.NONCASH_UTILIZATION)
                FODashboardPage.Validate().ValidateDepartmentCheckboxNotEditable(Constants.TFS_DEP_IN_POPUP);
        }

        [Then(@"the department status is correctly displayed as '(.*)'")]
        public void ThenTheDepartmentStatusIsCorrectlyDisplayedAs(string status)
        {
            FODashboardPage.Validate().ValidateDepartmentStatusInPopup(Constants.CCD_DEP_IN_POPUP, status);
            FODashboardPage.Validate().ValidateDepartmentStatusInPopup(Constants.CFI_DEP_IN_POPUP, status);
            FODashboardPage.Validate().ValidateDepartmentStatusInPopup(Constants.CS_DEP_IN_POPUP, status);
            FODashboardPage.Validate().ValidateDepartmentStatusInPopup(Constants.BSS_DEP_IN_POPUP, status);
            if (scenarioContext["utilizationType"].ToString() == Constants.NONCASH_UTILIZATION)
                FODashboardPage.Validate().ValidateDepartmentStatusInPopup(Constants.TFS_DEP_IN_POPUP, status);
        }

        [Then(@"the assignee is correctly displayed")]
        public void ThenTheAssigneeIsCorrectlyDisplayed()
        {
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CCD_DEP_IN_POPUP, Constants.CCD_USER);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CFI_DEP_IN_POPUP, Constants.CFI_USER);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CS_DEP_IN_POPUP, Constants.CS_USER);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.BSS_DEP_IN_POPUP, Constants.BSS_USER);
            if (scenarioContext["utilizationType"].ToString() == Constants.NONCASH_UTILIZATION)
                FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.TFS_DEP_IN_POPUP, Constants.TFS_USER);
        }

        [Then(@"the assignee is correctly displayed as '(.*)'")]
        public void ThenTheAssigneeIsCorrectlyDisplayedAs(string assignee)
        {
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CCD_DEP_IN_POPUP, assignee);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CFI_DEP_IN_POPUP, assignee);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.CS_DEP_IN_POPUP, assignee);
            FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.BSS_DEP_IN_POPUP, assignee);
            if (scenarioContext["utilizationType"].ToString() == Constants.NONCASH_UTILIZATION)
                FODashboardPage.Validate().ValidateAssigneeInPopup(Constants.TFS_DEP_IN_POPUP, assignee);
        }
    }
}