using Project.Tom.Elements;
using Project.Tom.Validators;
using Automation.Common;

namespace Project.Tom.Pages
{
    public class OverridesDetailPage : Page<OverridesDetailSelectors, OverridesDetailValidator>
    {
        public void FillInRemark(string overrideText, string remark)
        {
            int indexOfOverride = this.Map.MyDepartmentOverridesList.IndexOf((element) =>
            {
                return element.Text.Contains(overrideText);
            });

            this.Map.RemarkTextBox.Format(++indexOfOverride).SendKeys(remark);
        }

        public void FillInRemark()
        {
            this.Map.RemarkTextBox.Format(1).SendKeys("test");
        }

        public void ApproveOverride()
        {
            this.Map.ApproveButton.Click();
        }

		public void OrderOnHold()
		{
			this.Map.OnHoldButton.Click();
		}

        public void BackToInbox()
        {
            this.Map.BackButton.Click();
        }
    }
}