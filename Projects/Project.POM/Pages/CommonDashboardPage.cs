using Automation.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Selectors;
using Project.POM.Validators;

namespace Project.POM.Pages
{
    public class CommonDashboardPage : Page<CommonDashboardSelectors, CommonDashboardValidator>
    {
        public void ClickDownloadExcelButton()
        {
            this.Map.ExportToExcelButton.Wait.IsClickable();
            this.Map.ExportToExcelButton.Click();
        }

        public void OpenAlertsTab()
        {
            this.Map.AlertsTabInDashboard.Wait.IsClickable();
            this.Map.AlertsTabInDashboard.Click();
        }

        public string GenerateRandomNo()
        {
            return new Random().Next(9000, 9999).ToString();
        }
    }
}
