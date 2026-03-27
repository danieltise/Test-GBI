using Automation.Common;
using Project.Deal.Selectors;
using Project.Deal.Validators;

namespace Project.Deal.Pages
{
    public class HistoryPage : Page<HistorySelectors, HistoryValidator>
    {
        public void OpenHistoryMenuItem()
        {
            this.Map.UtilizationsMenuItem.Click();
            this.Map.HistoryMenuItem.Click();
        }

        public void OpenRequestDetailsByCufNumber(string cufNumber)
        {
            int indexOfCustomer = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == cufNumber;
            });

            this.Map.CustomerInGrid.Format(++indexOfCustomer).Click();
        }
    }
}