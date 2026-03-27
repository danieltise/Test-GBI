using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Threading;

namespace Project.MORe.Validators
{
    public class CustomerMenusValidators : Validator<CustomerMenusSelectors>
    {
        public void BannerStatus(string status)
        {
            PagesInit.GenericSelectors.BannerButtonLoadingWdget.Wait.IsNotVisible();
            CommonPageActions.WaitUntilVisible(PagesInit.GenericSelectors.BannerStatus);
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            CommonPageActions.WaitUntilTextEquals(PagesInit.GenericSelectors.BannerStatus, status);
            string actualStatus = PagesInit.GenericSelectors.BannerStatus.GetAttribute("textContent");
            Assert.That(PagesInit.GenericSelectors.BannerStatus.Text, Is.EqualTo(status));
            Console.WriteLine($"Expected Status: \"{status}\" \nActual Status: \"{actualStatus}\"");
        }

        public void Visualization()
        {
            CommonPageActions.WaitUntilVisible(PagesInit.GenericSelectors.VisualizationT24ID);
            string t24ID = CommonPageActions.WaitUntilValueNotEmpty(PagesInit.GenericSelectors.VisualizationT24ID);
            Console.WriteLine($"T24 ID: \"{t24ID}\"");
            CommonPageActions.WaitUntilVisible(PagesInit.GenericSelectors.VisualizationAccountT24ID);
            string accountT24ID = CommonPageActions.WaitUntilValueNotEmpty(PagesInit.GenericSelectors.VisualizationAccountT24ID);
            Console.WriteLine($"Account T24 ID: \"{accountT24ID}\"");
        }
        public void DEVisualization()
        {
            CommonPageActions.WaitUntilVisible(PagesInit.GenericSelectors.DEVisualizationT24ID);
            string t24ID = CommonPageActions.WaitUntilValueNotEmpty(PagesInit.GenericSelectors.DEVisualizationT24ID);
            Console.WriteLine($"T24 ID: \"{t24ID}\"");
            try
            {
                CommonPageActions.WaitUntilVisible(PagesInit.GenericSelectors.DEVisualizationAccountT24ID);
                string accountT24ID = CommonPageActions.WaitUntilValueNotEmpty(PagesInit.GenericSelectors.DEVisualizationAccountT24ID);
                Console.WriteLine($"Account T24 ID: \"{accountT24ID}\"");
            }
            catch (OpenQA.Selenium.WebDriverTimeoutException)
            {
                Console.WriteLine("Account T24 ID not visible until all Customers are Authorized.");
            }
        }

        public void BannerName(string name)
        {
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.BannerName.Wait.HasText(name));
        }

        public void OnboardingInformationScreen()
        {
            ClassicAssert.IsTrue(this.Map.OnboardingTitle.Wait.IsVisible());
            ClassicAssert.IsTrue(this.Map.OnboardingTitle.Text.Equals(Constants.OnboardingInfoTitle));
        }
    }
}