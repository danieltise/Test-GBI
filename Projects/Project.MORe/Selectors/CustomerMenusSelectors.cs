using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class CustomerMenusSelectors
    {
        public SingleElementSelector OnboardingTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=OnboardingInfoLegend] span")); }
        }

        public SingleElementSelector OnboardingSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=OnboardingPlaceholder] button")); }
        }

        public SingleElementSelector SourceField
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b4-TextArea_Source]")); }
        }

        public SingleElementSelector FormPrintedField
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=FormPrintedByDropdown] span")); }
        }

        public MultipleElementSelector<SingleElementSelector> FormPrintedDropdown
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=FormPrintedByDropdown] .dropdown-popup-row")); }
        }

        public SingleElementSelector AppID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ApplicationIDExpression]")); }
        }

        public SingleElementSelector TerminationPopUpTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b2-b4-b10-ExpressionContainer] > span")); }
        }

        public SingleElementSelector TerminationReasonDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=TerminationReason] > div")); }
        }

        public DropDownSelectors TerminationReasonDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id$=TerminationReason] > div.dropdown-list > div > div.dropdown-popup-row > span")); }
        }

        public SingleElementSelector TerminationNote
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=TextArea_TerminationExplanation]")); }
        }

        public SingleElementSelector TerminationButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=TerminateButton]")); }
        }

        public SingleElementSelector ApproveTerminationButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=ApproveButton] > span")); }
        }
    }
}