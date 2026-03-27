using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class ReviewDetailsSelectors
    {
        public SingleElementSelector ReviewDetailsSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='Save']")); }
        }

        public SingleElementSelector ReviewDetailsTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ReviewTypesLegend] span")); }
        }

        public SingleElementSelector AdministrativeUpdateBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RadioButton1-input]")); }
        }

        public SingleElementSelector EventDrivenBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RadioButton3-input]")); }
        }

        public SingleElementSelector PeriodicBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RadioButton4-input]")); }
        }

        public SingleElementSelector ReviewNotificationMessage
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=NotificationMessageContainer]")); }
        }

        public SingleElementSelector OKWarningButtons
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ButtonsContainer] > button.btn.btn-primary")); }
        }
    }
}