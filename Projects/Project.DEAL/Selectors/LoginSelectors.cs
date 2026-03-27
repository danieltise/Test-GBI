using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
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

        public SingleElementSelector SecondLoginButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[href='/CentralDashboard/Login']")); }
        }

        public MultipleElementSelector<SingleElementSelector> DEALApp
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=Content] > a > div > div > span")); }
        }

        public SingleElementSelector LogoutButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[title='Logout'")); }
        }
    }
}
