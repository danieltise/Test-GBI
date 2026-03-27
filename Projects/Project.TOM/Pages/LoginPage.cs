using Project.Tom.Elements;
using Automation.Common;

namespace Project.Tom.Pages
{
    public class LoginPage : Page<LoginSelectors>
    {
        public void FillUsername(string GBIusername)
        {
            this.Map.Username.SendKeys(GBIusername);
        }

        public void FillPassword(string GBIpassword)
        {
            this.Map.Password.SendKeys(GBIpassword);
        }

        public void ClickLoginButton()
        {
            this.Map.LoginButton.Click();
            this.Map.TOMApp.Wait.IsClickable();
            this.Map.TOMApp.Click(element => element.Text == Constants.TOM_APPLICATION);
        }

        public void ClickLogoutButton()
        {
            this.Map.LogoutButton.Click();
            this.Map.LogoutScreenLogin.Click();
        }

        public bool IsUserLoggedIn()
        {
            return this.Map.LogoutButton.Element.Enabled;
        }
    }
}


