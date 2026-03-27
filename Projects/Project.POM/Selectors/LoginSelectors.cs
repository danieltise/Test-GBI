using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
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

        public SingleElementSelector LogoutButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[title='Logout'")); }
        }

        public MultipleElementSelector<SingleElementSelector> POMApp
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=Content] > a > div > div > span")); }
        }
    }
}
