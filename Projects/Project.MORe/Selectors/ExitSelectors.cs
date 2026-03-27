using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class ExitSelectors
    {
        public SingleElementSelector ExitSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='SaveButton']")); }
        }

        public SingleElementSelector TerminationReasonDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TerminationReason] > div")); }
        }

        public DropDownSelectors TerminationReasonDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=TerminationReason] > div.dropdown-list > div > div.dropdown-popup-row > span")); }
        }

        public SingleElementSelector TerminationNote
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_TerminationExplanation]")); }
        }

        public SingleElementSelector ExitControls
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ExitControlsCheck]")); }
        }

        public MultipleElementSelector<SingleElementSelector> GDPRremarks
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=RadioButton] div label")); }
        }

        public SingleElementSelector GDPRRightToBeForgottenButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RadioButton1-input]")); }
        }

        public SingleElementSelector GDPRNotApplicable
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RadioButton2-input]")); }
        }

        public SingleElementSelector LoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b12-b2-LoadingIcon]")); }
        }
    }
}