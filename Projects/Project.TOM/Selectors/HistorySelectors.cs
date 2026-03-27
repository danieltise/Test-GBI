using OpenQA.Selenium;
using Automation.Common;

namespace Project.Tom.Elements
{
    public class HistorySelectors
    {
        public SingleElementSelector HistoryMenuItem
        {
            get { return new SingleElementSelector(By.XPath("//div//a[contains(text(), 'History')]")); }
        }

        public SingleElementSelector HistoryProductTypeDropDown
        {
            get { return new SingleElementSelector(By.XPath("//div//span[contains(@id, 'select2-chosen-4')]")); }
        }
        public SingleElementSelector HistoryProductTypeDropDownForCSUser
        {
            get { return new SingleElementSelector(By.XPath("//div//span[contains(@id, 'select2-chosen-1')]")); }
        }

        public SingleElementSelector HistoryProductTypeSearchBox
        {
            get { return new SingleElementSelector(By.XPath("(//div[contains(@style, 'display: block;')]/div/input[contains(@class, 'select2-input')])")); }
        }

        public MultipleElementSelector<SingleElementSelector> HistoryProductTypeList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public SingleElementSelector HistorySearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Search\']")); }
        }

        public MultipleElementSelector<SingleElementSelector> IdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(1)")); }
        }

        public MultipleElementSelector<SingleElementSelector> ProductTypeList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(3)")); }
        }

        public SingleElementSelector RequestId
		{
			get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1) a")); }
        }

        public SingleElementSelector FIRequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1)>div:nth-child(2)>a")); }
        }

		public SingleElementSelector RequestStatus
		{
			get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(27)")); }
		}

        public SingleElementSelector FIRequestStatus
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(26)")); }
        }

        public MultipleElementSelector<SingleElementSelector> FISeqList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[class*='wtPartialExecutionTable'] tr>td:nth-child(1)>div")); }
        }

        public SingleElementSelector T24Id
		{
			get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(2)")); }
		}

        public SingleElementSelector TableEmptyLine
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'No orders to show\']")); }
        }

        public SingleElementSelector FIMenuItem
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='FI']")); }
        }
    }
}