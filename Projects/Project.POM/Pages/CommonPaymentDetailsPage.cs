using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;

namespace Project.POM.Pages
{
    public class CommonPaymentDetailsPage : Page<CommonPaymentDetailsSelectors, CommonPaymentDetailsValidator>
    {
        public void AddComment(string comment)
        {
            this.Map.AddCommentContainer.Wait.IsClickable();
            this.Map.AddCommentContainer.Click();
            this.Map.AddCommentTextArea.Wait.IsClickable();
            this.Map.AddCommentTextArea.SendKeys(comment);
            this.Map.SaveCommentButton.Wait.IsClickable();
            this.Map.SaveCommentButton.Click();
            WaitForSuccessNotification();
        }

        public void WaitForSuccessNotification()
        {
            this.Map.SuccessNotification.Wait.IsVisible();
        }

        public void ClickPreviewDocument()
        {
            this.Map.PreviewDocument.Wait.IsClickable();
            this.Map.PreviewDocument.Click();
        }
    }
}
