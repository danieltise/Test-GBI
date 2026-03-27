using Automation.Common;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using NUnit.Framework;
using System.Threading;
using TechTalk.SpecFlow;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class ExitPage : Page<ExitSelectors, ExitValidators>
    {
        public void CompletetheExitScreen(string reason, string GDPRremark)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.TerminationReasonDropdown.Click();
            CommonPageActions.SelectDropDownOption(this.Map.TerminationReasonDropdownOptions, reason); 
            this.Map.TerminationNote.Clear();
            this.Map.TerminationNote.SendKeys(RandomText(50));
            this.Map.GDPRremarks.Click(element => element.Text == GDPRremark);
            this.Map.ExitSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsVisible();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }
    }
}