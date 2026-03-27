using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class LoginMenuSelectors
    {

        public SingleElementSelector ScreenTitle
        {
            get { return new SingleElementSelector(By.Id("b1-Title")); }
        }

        public SingleElementSelector ApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ApplicationName']")); }
        }

        public SingleElementSelector Username
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='UserNameExpression']")); }
        }

        public SingleElementSelector TenantDefaultMessage
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b1-MainContent] .card span")); }
        }

        public SingleElementSelector TenantSelectionField
        {
            get { return new SingleElementSelector(By.CssSelector("body > div.portal-class > div > div > div > div")); }
        }

        public MultipleElementSelector<SingleElementSelector> TenantSelection
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".list-item > a > span")); }
        }
    }
}