using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Project.MORe.Validators
{
    public class AccountMaintenanceValidators : Validator<AccountMaintenanceSelectors>
    {
        public void ValidateAccMaintenanceScreen()
        {
            ClassicAssert.IsTrue(this.Map.AccMaintenanceTable.Wait.IsVisible());
        }

        public void ValidateAccMaintenancePopUp(string PopUp)
        {
            ClassicAssert.IsTrue(this.Map.AccUpdatePopUpTitle.Wait.IsVisible());
            ClassicAssert.IsTrue(this.Map.AccUpdatePopUpTitle.Text.Equals(PopUp));
        }

        public void ValidateAccountStatus(string Status)
        {
            ClassicAssert.IsTrue(this.Map.AccountStatusField.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.AccountStatusField);
            ClassicAssert.IsTrue(this.Map.AccountStatusField.Wait.HasText(Status));
        }

        public void ValidateAccountMaintenanceFeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.FeedbackMessages);
            string actualFeedbackMessage = PagesInit.GenericSelectors.FeedbackMessages.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{feedbackMessage}\"\nActual feedback message: \"{actualFeedbackMessage}\"");
            if (PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage))
            {
                ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage));
                PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
            }
            else if (PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(Constants.ActionProcessing))
            {
                while (PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(Constants.ActionProcessing))
                {
                    ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(Constants.ActionProcessing));
                    Console.WriteLine($"Expected feedback message: \"{Constants.ActionProcessing}\"\nActual feedback message: \"{actualFeedbackMessage}\"");
                    PagesInit.GenericSelectors.BannerButtonLoadingWdget.Wait.IsNotVisible();
                    Thread.Sleep(10000);
                }
            }
        }
    }
}