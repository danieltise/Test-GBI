using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class AmendmentsSelectors
    {
        public SingleElementSelector UtilizationsMenuItem
        {
            get { return new SingleElementSelector(By.LinkText("Utilizations")); }
        }

        public SingleElementSelector AmendmentsMenuItem
        {
            get { return new SingleElementSelector(By.LinkText("Amendments")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector LoadingMessageOnDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_AjaxWait']")); }
        }

        public SingleElementSelector CustomerInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='CustomerInput']")); }
        }

        public SingleElementSelector SearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='SearchButton']")); }
        }

        public SingleElementSelector CUFInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='CUFInput']")); }
        }

        public SingleElementSelector FeedbackMessage
        {
            get { return new SingleElementSelector(By.CssSelector("span[class$='Feedback_Message_Text']")); }
        }

        public MultipleElementSelector<SingleElementSelector> CufNumberList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(3)")); }
        }

        public SingleElementSelector CustomerNoInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(2) > div")); }
        }

        public SingleElementSelector LoanTypeInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(5) > div")); }
        }

        public SingleElementSelector AmountInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(6) > div")); }
        }

        public SingleElementSelector CCYInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(7) > div")); }
        }

        public SingleElementSelector StatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(9) > div > div")); }
        }

        public SingleElementSelector AmendmentReasonInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(10) > span")); }
        }

        public SingleElementSelector AmendButton
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0}) > td:nth-child(12) > div > input[value='Amend']")); }
        }

        public SingleElementSelector AmendmentTypeField
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='{0}']")); }
        }

        public SingleElementSelector ConfirmAmendButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ConfirmAmendButton']")); }
        }

        public SingleElementSelector DashboardMenuItem
        {
            get { return new SingleElementSelector(By.LinkText("Dashboard")); }
        }

        public SingleElementSelector SubmitButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Submit']")); }
        }
    }
}
