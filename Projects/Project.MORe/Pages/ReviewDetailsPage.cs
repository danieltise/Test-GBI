using Automation.Common;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using NUnit.Framework;
using System.Threading;
using TechTalk.SpecFlow;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class ReviewDetailsPage : Page<ReviewDetailsSelectors, ReviewDetailsValidators>
    {
        public void SelectReviewTypes(string reviewTypes)
        {
            switch(reviewTypes)
            {
                case "Administrative Update":
                    if (!this.Map.AdministrativeUpdateBtn.Element.Selected)
                    {
                        Map.AdministrativeUpdateBtn.Click();                        
                    }
                    break;
                case "Event Driven Review":
                    this.Map.EventDrivenBtn.Click();
                    break;
                case "Periodic Review":
                    this.Map.PeriodicBtn.Click();
                    break;
            }
        }
        public void SaveReviewDetailsTab()
        {
            this.Map.ReviewDetailsSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void ApproveReviewDetailsWarningMessage()
        {
            this.Map.ReviewNotificationMessage.Wait.IsVisible();
            this.Map.OKWarningButtons.Click();
        }

    }
}