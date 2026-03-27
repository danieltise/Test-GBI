using Automation.Common;
using Project.MORe.Models;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using OpenQA.Selenium;
using System.Threading;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class AccountMaintenancePage : Page<AccountMaintenanceSelectors, AccountMaintenanceValidators>
    {

        public bool ReadAccountStatus(string status)
        {
            this.Map.AccountStatus.Wait.IsVisible();
            return this.Map.AccountStatus.Text.Equals(status);
        }

        public void OpenAccountDetails()
        {
            this.Map.EditActionButton.Click();
        }

        public void OpenNewAccountDetails()
        {
            var accountIDRow = this.Map.AccountT24IDRow.ElementsList;
            var editButtons = this.Map.EditActionButton.ElementsList;
            var accountID = this.Map.AccountT24ID;

            for (int i = 0; i < accountIDRow.Count; i++)
            {
                bool hasId = accountIDRow[i].FindElements(By.CssSelector("span")).Count > 0;
                if (!hasId)
                {
                    editButtons[i].Click();
                    return;
                }
            }
        }

        public void EditAccountDetails(string categoryCode)
        {
            this.Map.MainNominatedAccountField.Click();
            this.Map.MainNominatedAccountField.Clear();
            this.Map.MainNominatedAccountField.SendKeys(IBAN);
            this.Map.MainNominatedAccountNameField.Click();
            this.Map.MainNominatedAccountNameField.Clear();
            this.Map.MainNominatedAccountNameField.SendKeys(FullName);
            this.Map.CategoryCodeField.Click();
            this.Map.CategoryCodeFieldDropdown.Wait.IsVisible();
            this.Map.CategoryCodeFieldDropdown.Click(element => element.Text == categoryCode);
            this.Map.AccountOverviewSaveButton.Wait.IsClickable();
            this.Map.AccountOverviewSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
            PagesInit.AccountMaintenancePage.Validate().ValidateAccountMaintenanceFeedbackMessage(AccountMaintenanceFeedback);
            this.Map.ReturntoAccListButton.Click();
        }

        public void EditNLAccountDetails()
        {
            this.Map.MainNominatedAccountField.Click();
            this.Map.MainNominatedAccountField.Clear();
            this.Map.MainNominatedAccountField.SendKeys(NLIBAN);
            this.Map.MainNominatedAccountNameField.Click();
            this.Map.MainNominatedAccountNameField.Clear();
            this.Map.MainNominatedAccountNameField.SendKeys(FullName);
            this.Map.AccountOverviewSaveButton.Wait.IsClickable();
            this.Map.AccountOverviewSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
            PagesInit.AccountMaintenancePage.Validate().ValidateAccountMaintenanceFeedbackMessage(AccountMaintenanceFeedback);
            this.Map.ReturntoAccListButton.Click();
        }

        public void ClickAccountOverviewButtons(string button)
        {
            this.Map.AccountOverviewButtons.Wait.IsVisible();
            this.Map.AccountOverviewButtons.Click(element => element.Text == button);
        }

        public void EditCloseAccount(string posting)
        {
            CommonPageActions.MoveToElement(this.Map.PostingRestrictionDropdown);
            this.Map.PostingRestrictionDropdown.Click();
            this.Map.PostingRestrictionDropdownOptions.Wait.IsVisible();
            CommonPageActions.SelectDropDownOption(this.Map.PostingRestrictionDropdownOptions, posting);
            this.Map.AccountPopupButtons.Wait.IsClickable();
            this.Map.AccountPopupButtons.Click(element => element.Text == Constants.SAVEPOPUPBUTTON);
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
            PagesInit.GenericSelectors.FieldsSpinner.Wait.IsNotVisible();
        }

        public void EditNLCloseAccount(string posting)
        {
            CommonPageActions.MoveToElement(this.Map.NLNominatedAccountValue);
            string IBAN = this.Map.NLNominatedAccountValue.GetAttribute("textContent");
            CommonPageActions.MoveToElement(this.Map.PostingRestrictionDropdown);
            this.Map.PostingRestrictionDropdown.Click();
            this.Map.PostingRestrictionNLDropdownOptions.Wait.IsVisible();
            this.Map.PostingRestrictionNLDropdownOptions.Click(element => element.Text == posting);
            this.Map.SettlementAccountNLDropdown.Click();
            this.Map.SettlementAccountNLDropdownOptions.Wait.IsVisible();
            CommonPageActions.SelectDropDownOption(this.Map.SettlementAccountNLDropdownOptions, Constants.FullName + " (" + IBAN + ")");
            this.Map.AccountPopupButtons.Wait.IsClickable();
            this.Map.AccountPopupButtons.Click(element => element.Text == Constants.SAVEPOPUPBUTTON);
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
            PagesInit.GenericSelectors.FieldsSpinner.Wait.IsNotVisible();
        }

        public void EditAccountDetailsfromJson(string jsonName, string categoryCode)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.MainNominatedAccountField.Click();
            this.Map.MainNominatedAccountField.Clear();
            Thread.Sleep(500);
            this.Map.MainNominatedAccountField.SendKeys(customerData.NominatedAccount);
            Thread.Sleep(500);
            this.Map.MainNominatedAccountNameField.Click();
            this.Map.MainNominatedAccountNameField.Clear();
            Thread.Sleep(500);
            this.Map.MainNominatedAccountNameField.SendKeys(customerData.NominatedAccountName);
            this.Map.CategoryCodeField.Click();
            this.Map.CategoryCodeFieldDropdown.Wait.IsVisible();
            this.Map.CategoryCodeFieldDropdown.Click(element => element.Text == categoryCode);
            this.Map.AccountOverviewSaveButton.Wait.IsClickable();
            this.Map.AccountOverviewSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
            PagesInit.AccountMaintenancePage.Validate().ValidateAccountMaintenanceFeedbackMessage(AccountMaintenanceFeedback);
            this.Map.ReturntoAccListButton.Click();
        }

        public void NavigateToCustomer(string customer)
        {
            Thread.Sleep(1000);
            this.Map.NamesColumn.Wait.IsClickable();

            if (this.Map.NamesColumn.Count > 0)
            {
                foreach (var name in this.Map.NamesColumn.ElementsList)
                {
                    if (name.Text.Contains(customer))
                    {
                        name.Click();
                        Thread.Sleep(500);
                        break;
                    }
                }
            }
            Driver.Refresh();
            Thread.Sleep(500);
        }

        public void NavigateToJsonCustomer(string customer)
        {
            Thread.Sleep(1000);
            this.Map.NamesColumn.Wait.IsClickable();

            if (this.Map.NamesColumn.Count > 0)
            {
                foreach (var name in this.Map.NamesColumn.ElementsList)
                {
                    if (name.Text.Contains(customer))
                    {
                        name.Click();
                        Thread.Sleep(1000);
                        break;
                    }
                }
            }
        }
    }
}