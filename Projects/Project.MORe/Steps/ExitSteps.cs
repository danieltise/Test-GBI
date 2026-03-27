using TechTalk.SpecFlow;

namespace Project.MORe.Steps
{
    [Binding]
    public class ExitSteps
    {

        [When(@"I Complete and Save the Exit Screen with the (.*) Reason and (.*) GDPR Remark.")]
        [Then(@"I Complete and Save the Exit Screen with the (.*) Reason and (.*) GDPR Remark.")]
        public void CompletetheExitScreen(string reason, string GDPRremark)
        {            
            PagesInit.ExitPage.CompletetheExitScreen(reason, GDPRremark);
            PagesInit.ExitPage.Validate().ValidateExitFeedbackMessage(Constants.TerminationFeedback);
        }
    }
}