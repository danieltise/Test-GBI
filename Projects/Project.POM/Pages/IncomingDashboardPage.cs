using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;
namespace Project.POM.Pages
{
    public class IncomingDashboardPage : Page<IncomingDashboardSelectors, IncomingDashboardValidator>
    {
        public void OpenPaymentDetailsByT24Id(string T24id)
        {
            int indexOfPomID = this.Map.T24IdList.IndexOf((element) =>
            {
                return element.Text == T24id;
            });

            this.Map.PomIdinGrid.Format(++indexOfPomID).Click();
        }

        public void OpenAllAlertsTab()
        {
            this.Map.AllAlertsTabInDashboard.Wait.IsClickable();
            this.Map.AllAlertsTabInDashboard.Click();
        }

        public void OpenAllIncomingsTab()
        {
            this.Map.AllIncomingsTabInDashboard.Wait.IsClickable();
            this.Map.AllIncomingsTabInDashboard.Click();
        }

        public void ClickSearchButton()
        {
            this.Map.SearchButton.Wait.IsClickable();
            this.Map.SearchButton.Click();
        }

        public void GotoDashboard()
        {
            this.Map.DashboardLinkInMainMenu.Wait.IsClickable();
            this.Map.DashboardLinkInMainMenu.Click();
            this.Map.AlertsTabInDashboard.Wait.IsClickable();
        }
    }
}
