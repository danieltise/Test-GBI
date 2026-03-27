using Automation.Common;
using Project.Deal.Selectors;
using Project.Deal.Validators;

namespace Project.Deal.Pages
{
    public class LoginPage : Page<LoginSelectors, LoginValidator>
    {
        public void FillUsername(string GBIusername)
        {
            this.Map.Username.Wait.IsEnabled();
            this.Map.Username.SendKeys(GBIusername);
        }

        public void FillPassword(string GBIpassword)
        {
            this.Map.Password.Wait.IsEnabled();
            this.Map.Password.SendKeys(GBIpassword);
        }

        public void ClickLoginButton()
        {
            this.Map.LoginButton.Wait.IsClickable();
            this.Map.LoginButton.Click();
        }

        public void ClickSecondLoginButton()
        {
            this.Map.SecondLoginButton.Wait.IsClickable();
            this.Map.SecondLoginButton.Click();
        }

        public void SelectAppOnDashboard()
        {
            this.Map.DEALApp.Wait.IsClickable();
            this.Map.DEALApp.Click(element => element.Text == Constants.DEAL_APPLICATION);
        }

        public void ClickLogoutButton()
        {
            this.Map.LogoutButton.Click();
        }

        public bool IsUserLoggedIn()
        {
            return this.Map.LogoutButton.Element.Enabled;
        }

        public bool IsLoginPageDisplayed()
        {
            var isLoginPageDisplayed = this.Map.Username.Assert.IsVisible();
            return isLoginPageDisplayed;
        }

        public void SwitchToMainFrame()
        {
            Driver.Browser.SwitchTo().DefaultContent();
        }
    }
}
