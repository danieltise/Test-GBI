using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace Automation.Common
{
    public static class CommonPageActions
    {
        public static void MoveToElement(SingleElementSelector element)
        {
            Actions action = new Actions(GetBrowser());
            action.MoveToElement(element.Element).Build().Perform();
        }

        public static void SwitchToMainFrame()
        {
            GetBrowser().SwitchTo().DefaultContent();
        }

        public static void ScrollToElement(SingleElementSelector element)
        {
            IJavaScriptExecutor executor = GetScriptExecutor();
            executor.ExecuteScript("arguments[0].scrollIntoView();", element.Element);
        }

        public static void ScrollToElement2(SingleElementSelector element)
        {
            IJavaScriptExecutor executor = GetScriptExecutor();
            executor.ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto', block: 'center', inline: 'center'});", element.Element);
        }
        public static void ScrollUp()
        {
            var executor = GetScriptExecutor();
            executor.ExecuteScript("window.scrollTo(0, -document.body.scrollHeight);");
        }

        private static IWebDriver GetBrowser()
        {
            return Driver.Browser ?? throw new InvalidOperationException("The browser has not been started yet.");
        }

        private static IJavaScriptExecutor GetScriptExecutor()
        {
            if (GetBrowser() is IJavaScriptExecutor executor)
            {
                return executor;
            }

            throw new InvalidOperationException("The current driver does not support JavaScript execution.");
        }
    }
}
