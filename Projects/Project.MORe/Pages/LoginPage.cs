using Automation.Common;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class LoginPage : Page<LoginSelectors, LoginValidators>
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

        public bool IsLoginButtonDisplayed()
        {
            return this.Map.LoginButton.Assert.IsVisible();
        }

        public bool IsLoginPageDisplayed()
        {
            var isLoginPageDisplayed = this.Map.Username.Assert.IsVisible();
            return isLoginPageDisplayed;
        }

        public void LoginIn(string user)
        {
            FillUsername(user);
            FillPassword(USER_PASSWORD);
            ClickLoginButton();
            PagesInit.LoginMenuPage.Application(MORe_APPLICATION);            
        }

        public void SelectAppOnDashboard()
        {
            this.Map.MOReApp.Wait.IsClickable();
            this.Map.MOReApp.Click(element => element.Text == Constants.MORe_APPLICATION);
        }
    }
}