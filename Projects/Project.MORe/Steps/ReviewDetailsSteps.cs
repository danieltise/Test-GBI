using Automation.Common;
using TechTalk.SpecFlow;

namespace Project.MORe.Steps
{
    [Binding]
    public class ReviewDetailsSteps
    {

        [When(@"I click on Review button, select and save the (.*) Review Type.")]
        [Then(@"I click on Review button, select and save the (.*) Review Type.")]
        public void CompletetheReviewScreen(string reviewType)
        {
            PagesInit.CustomerMenusPage.ClickBannerButton(Constants.REVIEW);
            Driver.Refresh();
            PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ReviewDetailsScreen);
            PagesInit.ReviewDetailsPage.Validate().ValidateReviewDetailsTab();
            switch (reviewType)
            {
                case "Administrative Update":
                    PagesInit.ReviewDetailsPage.SelectReviewTypes("Administrative Update");
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.ADMIN_REVIEW_STATUS);
                    break;
                case "Event Driven Review":
                    PagesInit.ReviewDetailsPage.SelectReviewTypes("Event Driven Review");
                    PagesInit.ReviewDetailsPage.SaveReviewDetailsTab();
                    PagesInit.ReviewDetailsPage.ApproveReviewDetailsWarningMessage();
                    PagesInit.ReviewDetailsPage.Validate().ValidateReviewFeedbackMessage(Constants.ReviewFeedback);
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.EVENT_REVIEW_STATUS);
                    break;
                case "Periodic Review":
                    PagesInit.ReviewDetailsPage.SelectReviewTypes("Periodic Review");
                    PagesInit.ReviewDetailsPage.SaveReviewDetailsTab();
                    PagesInit.ReviewDetailsPage.ApproveReviewDetailsWarningMessage();
                    PagesInit.ReviewDetailsPage.Validate().ValidateReviewFeedbackMessage(Constants.ReviewFeedback);
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.PERIODIC_REVIEW_STATUS);
                    break;
            }
        }
    }
}