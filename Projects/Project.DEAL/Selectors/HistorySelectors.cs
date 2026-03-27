using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class HistorySelectors
    {
        public SingleElementSelector UtilizationsMenuItem
        {
            get { return new SingleElementSelector(By.LinkText("Utilizations")); }
        }

        public SingleElementSelector HistoryMenuItem
        {
            get { return new SingleElementSelector(By.LinkText("History")); }
        }

        public MultipleElementSelector<SingleElementSelector> CufNumberList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(2)")); }
        }

        public SingleElementSelector CustomerInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(1) > div")); }
        }
    }
}