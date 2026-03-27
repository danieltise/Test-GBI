using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class IncomingDashboardSelectors
    {
        public MultipleElementSelector<SingleElementSelector> T24IdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(2)")); }
        }

        public SingleElementSelector PomIdinGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=IncomingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(1)")); }
        }

        public SingleElementSelector T24IdinGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=IncomingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(2)")); }
        }

        public SingleElementSelector PaymentStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=IncomingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(9)")); }
        }

        public SingleElementSelector AllAlertsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAllAlerts']")); }
        }

        public SingleElementSelector AllIncomingsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAllIncoming']")); }
        }

        public SingleElementSelector SearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id='SearchButton']")); }
        }

        public SingleElementSelector DashboardLinkInMainMenu
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='DashboardLink']")); }
        }

        public SingleElementSelector AlertsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAlerts']")); }
        }
    }
}