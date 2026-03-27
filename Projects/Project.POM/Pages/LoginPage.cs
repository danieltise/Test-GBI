using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;
namespace Project.POM.Pages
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

        public void SelectAppOnDashboard()
        {
            this.Map.POMApp.Wait.IsClickable();
            this.Map.POMApp.Click(element => element.Text == Constants.POM_APPLICATION);
            this.Map.LogoutButton.Wait.IsClickable();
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
    }
}
