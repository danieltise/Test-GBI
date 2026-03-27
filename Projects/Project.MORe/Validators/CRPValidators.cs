using Automation.Common;
using Project.MORe.Models;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Shouldly;
using System;

namespace Project.MORe.Validators
{
    public class CRPValidators : Validator<CRPSelectors>
    {
        public void ValidateCRPRiskProfilingTab()
        {
            ClassicAssert.IsTrue(this.Map.CRPTitle.Wait.IsVisible());
            ClassicAssert.IsTrue(this.Map.CRPTitle.Text.Equals(Constants.CRPRiskProfilingTitle));
        }

        public void ValidateCRPQuestions(string tenant)
        {
            ClassicAssert.IsTrue(this.Map.CRPQuestion1.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.CRPQuestion2.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.CRPQuestion4.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.CRPQuestion6.Assert.IsVisible());
            if (tenant == Constants.NL_TENANT)
            {
                ClassicAssert.IsTrue(this.Map.NLCRPQuestion5.Assert.IsVisible());
            }
            else
            {
                ClassicAssert.IsTrue(this.Map.CRPQuestion5.Assert.IsVisible());
                ClassicAssert.IsTrue(this.Map.CRPQuestion7.Assert.IsVisible());
            }

        }

        public void ValidateCRPFeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.FeedbackMessages);
            string actualFeedbackMessage = PagesInit.GenericSelectors.FeedbackMessages.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{feedbackMessage}\" \nActual feedback message: \"{actualFeedbackMessage}\"");
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage));
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
        }

        public void ValidateCRPTotalRiskScoreTab()
        {
            ClassicAssert.IsTrue(this.Map.CRPTotalRiskTitle.Wait.IsVisible());
            ClassicAssert.IsTrue(this.Map.CRPTotalRiskTitle.Text.Equals(Constants.CRPTotalRiskTitle));
        }
    }
}