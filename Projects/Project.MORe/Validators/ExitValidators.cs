using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;

namespace Project.MORe.Validators
{
    public class ExitValidators: Validator<ExitSelectors>
    {
        public void ValidateExitFeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.FeedbackMessages);
            string actualFeedbackMessage = PagesInit.GenericSelectors.FeedbackMessages.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{feedbackMessage}\" \nActual feedback message: \"{actualFeedbackMessage}\"");
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage));
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
        }
    }
}