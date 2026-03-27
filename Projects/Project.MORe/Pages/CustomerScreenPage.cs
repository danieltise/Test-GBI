using Automation.Common;
using Project.MORe.Models;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using System;
using System.Threading;
using static Project.MORe.Constants;

namespace Project.MORe.Pages
{
    public class CustomerScreenPage : Page<CustomerScreenSelectors, CustomerScreenValidators>
    {
        public void CustomerListExport()
        {
            this.Map.ExcelExportButton.Click();
        }

        public void SelectApplication(string customer, string status)
        {
            this.Map.Table.Wait.IsVisible();
            CommonPageActions.SwitchToMainFrame();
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

        public void SelectJsonApplication(string jsonName, string status)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.ApplicationStatus.Wait.IsClickable();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var idRow = this.Map.ApplicationId.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(customerData.FirstName + " " + customerData.LastName) && statusRow[i].Text.Equals(status))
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

        public string GetTaxID(string customer)
        {
            this.Map.Table.Wait.IsVisible();
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationStatus.Wait.IsClickable();

            var nameRow = this.Map.ApplicationName.ElementsList;
            var taxIdRow = this.Map.TaxID.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(customer))
                {
                    var taxID = taxIdRow[i].GetAttribute("textContent")
                    ?? throw new InvalidOperationException($"Tax ID not found for '{customer}'.");
                    Console.WriteLine($"{customer} Tax ID: \"{taxID}\"");

                    if (customer.Equals(Constants.FullName))
                        ApplicationListDetails.ExistingSingleTaxId = taxID;
                    else if (customer.Equals(Constants.MainConjointFullName))
                        ApplicationListDetails.ExistingMainConjointTaxId = taxID;
                    else if (customer.Equals(Constants.ConjointFullName))
                        ApplicationListDetails.ExistingSecondConjointTaxId = taxID;
                    else if (customer.Equals(Constants.ChildFullName))
                        ApplicationListDetails.ExistingChildTaxId = taxID;
                    else if (customer.Equals(Constants.EmpoweredOneFullName))
                        ApplicationListDetails.ExistingEmpoweredOneTaxId = taxID;
                    else if (customer.Equals(Constants.EmpoweredTwoFullName))
                        ApplicationListDetails.ExistingEmpoweredTwoTaxId = taxID;
                    else if (customer.Equals(Constants.EmpoweredFullName))
                        ApplicationListDetails.ExistingEmpoweredTaxId = taxID;
                    else if (customer.Equals(Constants.POAFullName))
                        ApplicationListDetails.ExistingPOATaxId = taxID;

                    return taxID;
                }
            }

            throw new InvalidOperationException($"'{customer}' not found.");
        }


    }
}