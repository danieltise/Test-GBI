using NUnit.Framework;
using System;
using System.Threading;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using static Project.MORe.Constants;
using Automation.Common;

namespace Project.MORe.Pages
{
    public class LoginMenuPage : Page<LoginMenuSelectors, LoginMenuValidators>
    {
        public void Application(string application)
        {
            var currentSingleApplication = this.Map.ApplicationName.Text;
        }

        public string ApplicationScreen()
        {
            return this.Map.ScreenTitle.Text;
        }

        public string LoggedInUsername()
        {
            return this.Map.Username.Text;
        }

        public void SelectTenant(string tenant)
        {
            CommonPageActions.MoveToElement(this.Map.TenantSelectionField);
            this.Map.TenantSelectionField.Wait.IsClickable();
            this.Map.TenantSelection.Click(element => element.Text.Contains(tenant));
        }
    }
}