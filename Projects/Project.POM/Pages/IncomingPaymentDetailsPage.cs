using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;
namespace Project.POM.Pages
{
    public class IncomingPaymentDetailsPage : Page<IncomingPaymentDetailsSelectors, IncomingPaymentDetailsValidator>
    {
        public void WaitForPaymentDetails()
        {
            this.Map.PaymentStatusLabel.Wait.IsVisible();
        }

        public void Approve()
        {
            this.Map.ApproveButton.Wait.IsClickable();
            this.Map.ApproveButton.Click();
        }

        public void Reject()
        {
            this.Map.RejectButton.Wait.IsClickable();
            this.Map.RejectButton.Click();
        }

        public void Hold()
        {
            this.Map.HoldButton.Wait.IsClickable();
            this.Map.HoldButton.Click();
        }

        public void ConfirmApproval()
        {
            this.Map.ApproveConfirmationYesButton.Wait.IsClickable();
            this.Map.ApproveConfirmationYesButton.Click();
        }

        public void WaitForErrorNotification()
        {
            this.Map.ErrorNotification.Wait.IsVisible();
        }
    }
}
