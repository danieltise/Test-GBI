using TechTalk.SpecFlow;
using Project.Deal.Pages;

namespace Project.Deal.Steps
{
    [Binding]
    public class CorrectionUtilizationRequestSteps
    {
        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();

        [When(@"I press on Correction")]
        [Given(@"I press on Correction")]
        public void WhenIPressOnCorrection()
        {
            BODashboardPage.Correction();
        }

        [Given(@"I press on Reinput")]
        public void GivenIPressOnReinput()
        {
            BODashboardPage.Reinput();
        }

        [Then(@"I cannot Confirm Correction without filling in a remark")]
        public void ThenICannotConfirmCorrectionWithoutARemark()
        {
            BODashboardPage.Validate().ValidateConfirmCorrectionButtonIsDisabled();
        }

        [Given(@"I fill in a Correction comment")]
        public void GivenIFillInACorrectionComment()
        {
            BODashboardPage.FillComment("Testing the Correction action");
        }

        [Given(@"I select back to Front Office")]
        public void GivenISelectBackToFrontOffice()
        {
            BODashboardPage.SelectBackToFrontOffice();
        }

        [When(@"I confirm the Correction")]
        public void WhenIConfirmTheCorrection()
        {
            BODashboardPage.ConfirmCorrection();
        }

        [When(@"I confirm the Reinput")]
        public void WhenIConfirmTheReinput()
        {
            BODashboardPage.ConfirmReinput();
        }
    }
}