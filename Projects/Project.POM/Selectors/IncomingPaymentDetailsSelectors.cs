using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class IncomingPaymentDetailsSelectors
    {
        public SingleElementSelector T24ID
        {
            get { return new SingleElementSelector(By.CssSelector("span[id=T24ID_Expression]")); }
        }

        public SingleElementSelector PaymentStatusLabel
        {
            get { return new SingleElementSelector(By.CssSelector("span[id=StatusExpression]")); }
        }

        public SingleElementSelector ApproveButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id=ApproveButton]")); }
        }

        public SingleElementSelector HoldButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id=HoldButton]")); }
        }

        public SingleElementSelector RejectButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id=RejectButton]")); }
        }

        public SingleElementSelector ManuallyRejectButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id=ManuallyRejectButton]")); }
        }

        public SingleElementSelector ApproveConfirmationYesButton
        {
            get { return new SingleElementSelector(By.CssSelector("button > div[id*=AcceptButton]")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector ErrorNotification
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*='feedback-message feedback-message-error']")); }
        }

        public SingleElementSelector NoTRalertsSpan
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TRAlerts'] > div :nth-child(2) > span")); }
        }

        public SingleElementSelector NoTDDalertsSpan
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TDDAlerts'] > div :nth-child(2) > span")); }
        }
    }
}