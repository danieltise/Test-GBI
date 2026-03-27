using Project.Tom.Elements;
using Project.Tom.Validators;
using NUnit.Framework;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Pages
{
    public class HistoryPage : Page<HistorySelectors, HistoryValidator>
    {
        public void SelectHistoryMenuItem()
        {
            this.Map.HistoryMenuItem.Click();
        }

        public void SelectHistoryProductType(string productType, string userType)
        {
            if (!userType.Equals("CSuser"))
            {
                this.Map.HistoryProductTypeDropDown.Click();
            }
            else
            {
                this.Map.HistoryProductTypeDropDownForCSUser.Click();
            }

            this.Map.HistoryProductTypeSearchBox.SendKeys(productType);
            this.Map.HistoryProductTypeList.Click((element) =>
            {
                return element.GetAttribute("textContent") == productType;
            });

        }

        public void HistorySearch()
        {
            this.Map.HistorySearchButton.Click();
        }

        public void OpenRequestDetails(string id)
		{
			int indexOfClient = this.Map.IdList.IndexOf((element) =>
			{
				return element.Text == id;
			});

			this.Map.RequestId.Format(++indexOfClient).Click();
		}

        public void SwitchToNewTab()
        {
			var historyTab = Driver.Browser.WindowHandles[1];
			ClassicAssert.IsTrue(!string.IsNullOrEmpty(historyTab));
            Driver.Browser.SwitchTo().Window(historyTab);
		}

        public void SelectFIProduct()
        {
            this.Map.FIMenuItem.Click();
        }
    }
}