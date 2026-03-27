using OpenQA.Selenium;
using Automation.Common;

namespace Project.Tom.Elements
{
    public class InboxSelectors
    {
        public SingleElementSelector InboxMenuItem
        {
            get { return new SingleElementSelector(By.XPath("//div//a[contains(text(), 'Inbox')]")); }
        }

        public MultipleElementSelector<SingleElementSelector> IdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(1)")); }
        }

        public SingleElementSelector RequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1) a")); }
        }

        public SingleElementSelector RequestStatus
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(21)")); }
        }

        public SingleElementSelector ProcessedRequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1)")); }
        }

        public SingleElementSelector RequestsTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(1)")); }
        }

        public SingleElementSelector PendingTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(2)")); }
        }

        public SingleElementSelector AllTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(3)")); }
        }

        public SingleElementSelector Wrapper
        {
            get { return new SingleElementSelector(By.CssSelector(".ui-effects-wrapper")); }
        }

        public SingleElementSelector RequestOverride
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(20)")); }
        }
    }
}