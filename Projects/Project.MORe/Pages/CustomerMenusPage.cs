using Automation.Common;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using NUnit.Framework;
using System;
using System.Threading;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class CustomerMenusPage : Page<CustomerMenusSelectors, CustomerMenusValidators>
    {
        public void NavigatetoDashboardScreen()
        {
            PagesInit.GenericSelectors.DashboardScreen.Wait.IsClickable();
            PagesInit.GenericSelectors.DashboardScreen.Click();
        }

        public void NavigatetoRegistrationScreen()
        {
            PagesInit.GenericSelectors.RegistrationScreen.Wait.IsClickable();
            PagesInit.GenericSelectors.RegistrationScreen.Click();
        }

        public void NavigatetoCustomerScreen()
        {
            PagesInit.GenericSelectors.CustomerScreen.Wait.IsClickable();
            PagesInit.GenericSelectors.CustomerScreen.Click();
        }

        public void NavigatetoHistoryScreen()
        {
            PagesInit.GenericSelectors.HistoryScreen.Wait.IsClickable();
            PagesInit.GenericSelectors.HistoryScreen.Click();
        }

        public void NavigatetoAppScreens(string screen)
        {
            PagesInit.GenericSelectors.BannerName.Wait.IsClickable();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerName);            
            if (!PagesInit.GenericSelectors.AppMenus.Equals(screen))
            {
                PagesInit.GenericSelectors.AppMenus.Click(element => element.Text == screen);
            }            
        }

        public void ClickBannerButton(string button)
        {
            PagesInit.GenericSelectors.BannerName.Wait.IsVisible();
            CommonPageActions.ScrollToElement(PagesInit.GenericSelectors.BannerName);
            PagesInit.GenericSelectors.BannerButtons.Wait.IsVisible();
            PagesInit.GenericSelectors.BannerButtons.Wait.IsClickable();            
            PagesInit.GenericSelectors.BannerButtons.Click(element => element.Text == button);
            if (PagesInit.GenericSelectors.BannerButtonLoadingWdget.Assert.IsVisible())
            {
                PagesInit.GenericSelectors.BannerButtonLoadingWdget.Wait.IsVisible();
                PagesInit.GenericSelectors.BannerButtonLoadingWdget.Wait.IsNotVisible();
            }            
        }        
        public void SendChangesAlert()
        {
            PagesInit.GenericSelectors.AlertMessage.Equals(Constants.AlertChanges);
            PagesInit.GenericSelectors.AlertMessagePopUpButtons.Click(element => element.Text == Constants.YESBUTTON);
        }

        public void AcceptTaxIdDuplicate()
        {
            PagesInit.GenericSelectors.TaxIdDuplicateMessagePopUp.Equals(Constants.TaxIdDuplicate);
            PagesInit.GenericSelectors.PopUpButtons.Click(element => element.Text == Constants.OKBUTTON);
        }

        public void UseDuplicateCustomer()
        {
            PagesInit.GenericSelectors.DuplicateUseButton.Click();
        }

        public void FillSourceTextArea(string source)
        {
            CommonPageActions.SelectAll(this.Map.SourceField);
            this.Map.SourceField.Clear();
            this.Map.SourceField.SendKeys(source);            
        }

        public void SelectFormPrintedby(string printedBy)
        {
            this.Map.FormPrintedField.Click();
            this.Map.FormPrintedDropdown.Wait.IsClickable();
            this.Map.FormPrintedDropdown.Click(element => element.Text == printedBy);
        }

        public void SaveOnboardingInformation()
        {
            this.Map.OnboardingSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsVisible();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void CompleteTerminationReason(string reason)
        {
            CommonPageActions.MoveToElement(this.Map.TerminationReasonDropdown);
            this.Map.TerminationReasonDropdown.Click();
            CommonPageActions.SelectDropDownOption(this.Map.TerminationReasonDropdownOptions, reason);
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerName);
            string userName = PagesInit.GenericSelectors.BannerName.GetAttribute("textContent");
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerAppID);
            string appID = PagesInit.GenericSelectors.BannerAppID.GetAttribute("textContent");
            this.Map.TerminationNote.SendKeys(NotesTerminationReason + Environment.NewLine + "Customer: " + userName + Environment.NewLine + "App Number: " + appID);
            this.Map.TerminationButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsVisible();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void ApproveTerminationReason()
        {
            this.Map.ApproveTerminationButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsVisible();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }
    }
}