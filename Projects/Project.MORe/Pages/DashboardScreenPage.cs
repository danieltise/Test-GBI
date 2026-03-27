using Automation.Common;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using System.Threading;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class DashboardScreenPage : Page<DashboardScreenSelectors, DashboardScreenValidators>
    {
        public void CreateNewApplicationPopUp()
        {
            this.Map.CreateNewApplicationButton.Click();
        }

        public void SelectAccountType(string accountType)
        {
            this.Map.DisplayAccountTypeDropdown.Wait.IsClickable();
            this.Map.DisplayAccountTypeDropdown.Click();
            this.Map.AccountType.Wait.IsClickable();
            this.Map.AccountType.Click(element => element.Text == accountType);
        }

        public void SelectProductType(string productType)
        {
            this.Map.DisplayProductTypeDropdown.Wait.IsVisible();
            this.Map.DisplayProductTypeDropdown.Click();
            this.Map.ProductType.Wait.IsClickable();
            this.Map.ProductType.Click(element => element.Text == productType);
        }
        public void SelectEmpoweredPersons(string empoweredPerson)
        {
            this.Map.EmpoweredPersonButton.Wait.IsVisible();
            this.Map.EmpoweredPersonButton.Click(element => element.Text == empoweredPerson);
        }

        public void FillNewSingleApplicationPopUp(string button)
        {
            this.Map.SingleFirstName.SendKeys(FirstName);
            this.Map.SingleLastName.SendKeys(LastName);
            this.Map.SingleTaxId.SendKeys(TAXID);
            this.Map.SingleDateofBirth.SendKeys(DateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewConjointApplicationPopUp(string button1, string button2)
        {
            this.Map.MainFirstName.SendKeys(FirstName);
            this.Map.MainLastName.SendKeys(LastName);
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(ConjointFirstName);
            this.Map.SecondLastName.SendKeys(ConjointLastName);
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(ConjointDateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewEmpoweredOneApplicationPopUp(string button1, string button2)
        {
            this.Map.MainFirstName.SendKeys(FirstName);
            this.Map.MainLastName.SendKeys(LastName);
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName);
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewEmpoweredTwoApplicationPopUp(string button1, string button2, string button3)
        {
            this.Map.MainFirstName.SendKeys(FirstName);
            this.Map.MainLastName.SendKeys(LastName);
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName);
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            this.Map.EmpoweredFirstName.SendKeys(EmpoweredTwoFirstName);
            this.Map.EmpoweredLastName.SendKeys(EmpoweredTwoLastName);
            this.Map.EmpoweredTaxId.SendKeys(TAXID);
            this.Map.EmpoweredDateofBirth.SendKeys(EmpoweredTwoDateOfBirth);
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button3);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void SelectApplication(string customer, string status)
        {
            this.Map.ApplicationStatus.Wait.IsClickable();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var idRow = this.Map.ApplicationId.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(customer) && statusRow[i].Text.Equals(status))
                {
                    idRow[i].Click();
                    return;
                }
            }
        }

        public void SelectFirstApplication()
        {
            this.Map.FirstApplicationId.Click();
        }

        public void LogOut()
        {
            this.Map.LogOutButton.Click();
            PagesInit.LoginPage.IsLoginButtonDisplayed();
        }

        public void FilterApplicationByName()
        {
            this.Map.CustomerNameFilter.SendKeys(Constants.FullName);
            this.Map.SearchButton.Click();
        }
    }
}