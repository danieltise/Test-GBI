using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using static Project.MORe.Constants;

namespace Project.MORe.Validators
{
    public class ReviewDetailsValidators : Validator<ReviewDetailsSelectors>
    {
        public void ValidateReviewFeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.FeedbackMessages);
            string actualFeedbackMessage = PagesInit.GenericSelectors.FeedbackMessages.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{feedbackMessage}\" \nActual feedback message: \"{actualFeedbackMessage}\"");
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage));
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
        }

        public void ValidateReviewDetailsTab()
        {
            ClassicAssert.IsTrue(this.Map.ReviewDetailsTitle.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.ReviewDetailsTitle.Text.Equals(ReviewDetailsTitle));
        }
    }
}