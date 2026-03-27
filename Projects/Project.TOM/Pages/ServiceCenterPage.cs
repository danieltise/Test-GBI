using Project.Tom.Selectors;
using OpenQA.Selenium;
using Automation.Common;

namespace Project.Tom.Pages
{
    public class ServiceCenterPage : Page <ServiceCenterSelectors>
    {

        public bool IsMockActivated { get; set; }

        public void NavigateToServiceCenter()
        {
            Driver.Browser.Navigate().GoToUrl("https://gin-tst.outsystemsenterprise.com/ServiceCenter/eSpace_WebReference_Edit.aspx?WebreferenceId=7&TenantIdx=0&VersionIdx=0");
        }

        public void NavigateToTom()
        {
            Driver.Browser.Navigate().GoToUrl("https://gin-tst.outsystemsenterprise.com/GB_TH/Login.aspx");
        }

        public void Login()
        {
            this.Map.Username.SendKeys("Bogdan");
            this.Map.Password.SendKeys("Bogdan");
            this.Map.Login.Click();
        }

        public void ActivateMock()
        {
            this.Map.EffectiveUrl.Clear();
            this.Map.EffectiveUrl.SendKeys("https://taaaqsnr.alfalfa.garantibank.nl:8543/TOMMOCK/services");
            // Workaround for accepting the alert message
            IJavaScriptExecutor executor = Driver.Browser as IJavaScriptExecutor;

                if (executor == null)
                throw new InvalidOperationException("Driver.Browser does not implement IJavaScriptExecutor.");

            executor.ExecuteScript("window.confirm = function(){return true;}");
            this.Map.Apply.Click();
            IsMockActivated = true;
            // For headless session, make sure the below step is commented
            //Driver.Browser.SwitchTo().Alert().Accept();
        }

        public void DeactivateMock()
        {
            this.Map.EffectiveUrl.Clear();
            this.Map.EffectiveUrl.SendKeys("https://taaaqsnr.alfalfa.garantibank.nl:8543/TOM/services");
            // Workaround for accepting the alert message
            IJavaScriptExecutor executor = Driver.Browser as IJavaScriptExecutor;

            if (executor == null)
            throw new InvalidOperationException("Driver.Browser does not implement IJavaScriptExecutor.");

            executor.ExecuteScript("window.confirm = function(){return true;}");
            this.Map.Apply.Click();
            IsMockActivated = false;
            // For headless session, make sure the below step is commented
            //Driver.Browser.SwitchTo().Alert().Accept();
        }
    }
}
