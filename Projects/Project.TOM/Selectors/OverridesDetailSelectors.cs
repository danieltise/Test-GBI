using Automation.Common;
using OpenQA.Selenium;

namespace Project.Tom.Elements
{
    public class OverridesDetailSelectors
    {
        public MultipleElementSelector<SingleElementSelector> MyDepartmentOverridesList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*='ActiveOverride']>tbody>tr>td:nth-child(1) div")); }
        }

        public MultipleElementSelector<SingleElementSelector> AllOverridesList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*='OrderOverride']>tbody>tr>td:nth-child(1) div")); }
        }

		public MultipleElementSelector<SingleElementSelector> AllOverridesTableRows
		{
			get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*='OrderOverride']>tbody>tr")); }
		}
        
        public SingleElementSelector MyDepartmentOverrideStatus
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*='ActiveOverride']>tbody>tr:nth-child({0})>td:nth-child(3) div")); }
        }

        public SingleElementSelector AllOverrideStatus
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*='OrderOverride']>tbody>tr:nth-child({0})>td:nth-child(3) div")); }
        }

		public SingleElementSelector AllOverrideDepartment
		{
			get { return new SingleElementSelector(By.CssSelector("table[id*='OrderOverride']>tbody>tr:nth-child({0})>td:nth-child(2) div")); }
		}

        public SingleElementSelector RemarkTextBox
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*='ActiveOverride']>tbody>tr:nth-child({0})>td:nth-child(4) input")); }
        }

        public SingleElementSelector ApproveButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Approve']")); }
        }

        public SingleElementSelector MandatoryFieldValidationMessage
        {
            get { return new SingleElementSelector(By.CssSelector("span>div>.TextRed.OSInline")); }
        }

		public SingleElementSelector OnHoldButton
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='On Hold']")); }
		}

        public MultipleElementSelector<SingleElementSelector> ReversalRemarksTableRows
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*='RemarksTable']>tbody>tr")); }
        }

        public SingleElementSelector WarningMessage
        {
            get { return new SingleElementSelector(By.CssSelector("div[class='Feedback_Message_Warning']")); }
        }

        public SingleElementSelector BackButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Back']")); }
        }
    }
}