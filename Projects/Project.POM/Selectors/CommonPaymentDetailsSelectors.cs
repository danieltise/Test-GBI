using Automation.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class CommonPaymentDetailsSelectors
    {
        public SingleElementSelector TRAlertDetails
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TRAlerts'] div[class='alert-details']")); }
        }

        public SingleElementSelector TDDAlertDetails
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TDDAlerts'] div[class='alert-details']")); }
        }

        public SingleElementSelector IBAlertDetails
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='GBIDirectAlerts'] div[class='alert-details']")); }
        }

        public SingleElementSelector TDDAlert
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='alert'] span[id*='Rule']")); }
        }

        public SingleElementSelector TRAlert
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='Rule'].alert-title-text"));}
        }

        public SingleElementSelector IBAlert
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='Rule']")); }
        }

        public SingleElementSelector IBAlertSection
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=GBIDirectAlerts]")); }
        }

        public SingleElementSelector AddCommentContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='AddCommentContainer']")); }
        }

        public SingleElementSelector AddCommentTextArea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='TextArea_CommentText']")); }
        }

        public SingleElementSelector SaveCommentButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[data-block='PaymentsFlow.NewCommentWB'] button[id*='SaveButton']")); }
        }

        public SingleElementSelector SuccessNotification
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*='feedback-message feedback-message-success feedback-message-autoclose']")); }
        }

        public SingleElementSelector CommentContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='RegularCommentContainer']")); }
        }

        public SingleElementSelector AttachementContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='DocumentCategoryExpression']")); }
        }

        public SingleElementSelector PreviewDocument
        {
            get { return new SingleElementSelector(By.CssSelector("i[id*='ViewIcon']")); }
        }

        public SingleElementSelector Document
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*=canvasWrapper]")); }
        }

        public SingleElementSelector ErrorNotification
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*='feedback-message-error']")); }
        }

        public SingleElementSelector TDDAlertSection
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TDDAlerts'] *[id*='AlertsSection']")); }
        }

        public SingleElementSelector TRAlertSection
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=TRAlerts]")); }
        }

        public SingleElementSelector TDDAlertsList
        {
            get { return new SingleElementSelector(By.CssSelector("div[class='alerts-group'] div[class*='list list-group OSFillParent']")); }
        }

        public SingleElementSelector TRAlertsList
        {
            get { return new SingleElementSelector(By.CssSelector("div[class='alerts-group'] div[class*='list list-group OSFillParent']")); }
        }
    }
}
