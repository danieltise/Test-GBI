using OpenQA.Selenium;
using Automation.Common;

namespace Project.Tom.Elements
{
    public class LoginSelectors
    {
        public SingleElementSelector Username
        {
            get { return new SingleElementSelector(By.CssSelector("input[id='Input_UsernameVal']")); }
        }

        public SingleElementSelector Password
        {
            get { return new SingleElementSelector(By.CssSelector("input[id='Input_PasswordVal']")); }
        }

        public SingleElementSelector LoginButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id='LogInButton']")); }
        }

        public MultipleElementSelector<SingleElementSelector> TOMApp
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=Content] > a > div > div > span")); }
        }

        public SingleElementSelector LogoutButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[title='Logout'")); }
        }

        public SingleElementSelector LogoutScreenLogin
        {
            get { return new SingleElementSelector(By.CssSelector("[id=Column1] > div > div > div:nth-child(4) > a > span")); }
        }
    }
}

