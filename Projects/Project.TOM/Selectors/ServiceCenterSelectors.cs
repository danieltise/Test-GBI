using OpenQA.Selenium;
using Automation.Common;

namespace Project.Tom.Selectors
{
    public class ServiceCenterSelectors
    {
        public SingleElementSelector Username
        {
            get { return new SingleElementSelector(By.CssSelector("#wtInput1")); }
        }

        public SingleElementSelector Password
        {
            get { return new SingleElementSelector(By.CssSelector("#wtInputPass1")); }
        }

        public SingleElementSelector Login
        {
            get { return new SingleElementSelector(By.CssSelector("#wtButton1")); }
        }

        public SingleElementSelector EffectiveUrl
        {
            get { return new SingleElementSelector(By.CssSelector("#wtInput1")); }
        }

        public SingleElementSelector Apply
        {
            get { return new SingleElementSelector(By.CssSelector("#wtButton1")); }
        }
    }
}
