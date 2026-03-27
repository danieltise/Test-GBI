using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class CommonDashboardSelectors
    {
        public SingleElementSelector ExportToExcelButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='ExportToExcel']")); }
        }
        public SingleElementSelector AlertsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAlerts']")); }
        }
    }
}
