using System;
using Project.MORe.Models;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using System.Threading;
using static Project.MORe.Constants;
using NUnit.Framework;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.MORe.Pages
{
    public class RegistrationScreenPage : Page<RegistrationScreenSelectors, RegistrationScreenValidators>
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
            this.Map.AccountType.Click(element => element.Text.Equals(accountType));
        }

        public void SelectAccountTypefromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            this.Map.DisplayAccountTypeDropdown.Wait.IsClickable();
            this.Map.DisplayAccountTypeDropdown.Click();
            this.Map.AccountType.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.AccountType, customerData.AccountType);
        }

        public void SelectProductType(string productType)
        {
            Thread.Sleep(500);
            this.Map.ProductTypeField.Wait.IsVisible();
            this.Map.DisplayProductTypeDropdown.Wait.IsEnabled();
            this.Map.DisplayProductTypeDropdown.Click();
            this.Map.ProductType.Wait.IsClickable();
            this.Map.ProductType.Click(element => element.Text == productType);
            ClassicAssert.IsTrue(this.Map.ProductTypeField.Text.Equals(productType));
        }

        public void SelectProductTypefromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            Thread.Sleep(500);
            this.Map.DisplayProductTypeDropdown.Wait.IsVisible();
            this.Map.DisplayProductTypeDropdown.Click();
            this.Map.ProductType.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.ProductType, customerData.Product);
        }

        public void SelectEmpoweredPersons(string empoweredPerson)
        {
            this.Map.EmpoweredPersonButton.Wait.IsVisible();
            this.Map.EmpoweredPersonButton.Click(element => element.Text == empoweredPerson);
        }

        public void FillNewSingleApplicationPopUp(string button)
        {
            this.Map.SingleFirstName.Click();
            this.Map.SingleFirstName.SendKeys(FirstName);
            this.Map.SingleLastName.SendKeys(LastName);
            this.Map.SingleTaxId.SendKeys(TAXID);
            this.Map.SingleDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillDuplicateSingleApplicationPopUp(string button)
        {
            this.Map.SingleFirstName.Click();
            this.Map.SingleFirstName.SendKeys(FirstName);
            this.Map.SingleLastName.SendKeys(LastName);
            var singleTaxId = ApplicationListDetails.ExistingSingleTaxId;
            this.Map.SingleTaxId.SendKeys(singleTaxId);
            this.Map.SingleDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewNLSingleApplicationPopUp(string button)
        {
            this.Map.SingleFirstName.Click();
            this.Map.SingleFirstName.SendKeys(FirstName);
            this.Map.SingleLastName.SendKeys(LastName);
            this.Map.SingleTaxId.SendKeys(BSNID);
            this.Map.SingleDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewSingleApplicationPopUpfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            if (customerData.AccountType.ToLowerInvariant().Contains(SINGLE_ACCOUNT_TYPE.ToLowerInvariant()))
            {
                this.Map.SingleFirstName.SendKeys(customerData.FirstName);
                this.Map.SingleLastName.SendKeys(customerData.LastName);
                this.Map.SingleTaxId.SendKeys(TAXID);
                //this.Map.SingleTaxId.SendKeys(customerData.TAXID);
                this.Map.SingleDateofBirth.Click();
                this.Map.SingleDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == FINALIZEPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            }
            else if (CONJOINT_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()))
            {
                this.Map.MainFirstName.SendKeys(customerData.FirstName);
                this.Map.MainLastName.SendKeys(customerData.LastName);
                this.Map.MainTaxId.SendKeys(TAXID);
                //this.Map.MainTaxId.SendKeys(customerData.TAXID);
                this.Map.MainDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == NEXTPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
                this.Map.SecondFirstName.SendKeys(customerData.FirstName2);
                this.Map.SecondLastName.SendKeys(customerData.LastName2);
                this.Map.SecondTaxId.SendKeys(TAXID);
                //this.Map.SecondTaxId.SendKeys(customerData.TAXID2);
                this.Map.SecondDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth2));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == FINALIZEPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            }
            else if (EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && string.IsNullOrEmpty(customerData.FirstName3))
            {
                SelectEmpoweredPersons(EMPOWEREDPERSON1);
                this.Map.MainFirstName.SendKeys(customerData.FirstName);
                this.Map.MainLastName.SendKeys(customerData.LastName);
                this.Map.MainTaxId.SendKeys(TAXID);
                //this.Map.MainTaxId.SendKeys(customerData.TAXID);
                this.Map.MainDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == NEXTPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
                this.Map.SecondFirstName.SendKeys(customerData.FirstName2);
                this.Map.SecondLastName.SendKeys(customerData.LastName2);
                this.Map.SecondTaxId.SendKeys(TAXID);
                //this.Map.SecondTaxId.SendKeys(customerData.TAXID2);
                this.Map.SecondDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth2));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == FINALIZEPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            }
            else if (EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && !string.IsNullOrEmpty(customerData.FirstName3))
            {
                SelectEmpoweredPersons(EMPOWEREDPERSON2);
                this.Map.MainFirstName.SendKeys(customerData.FirstName);
                this.Map.MainLastName.SendKeys(customerData.LastName);
                this.Map.MainTaxId.SendKeys(TAXID);
                //this.Map.MainTaxId.SendKeys(customerData.TAXID);
                this.Map.MainDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == NEXTPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
                this.Map.SecondFirstName.SendKeys(customerData.FirstName2);
                this.Map.SecondLastName.SendKeys(customerData.LastName2);
                this.Map.SecondTaxId.SendKeys(TAXID);
                //this.Map.SecondTaxId.SendKeys(customerData.TAXID2);
                this.Map.SecondDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth2));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == NEXTPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
                this.Map.EmpoweredFirstName.SendKeys(customerData.FirstName3);
                this.Map.EmpoweredLastName.SendKeys(customerData.LastName3);
                this.Map.EmpoweredTaxId.SendKeys(TAXID);
                //this.Map.SecondTaxId.SendKeys(customerData.TAXID3);
                this.Map.EmpoweredDateofBirth.SendKeys(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth3));
                this.Map.CreateNewApplicationTitle.Click();
                this.Map.PopUpButtons.Wait.IsClickable();
                this.Map.PopUpButtons.Click(element => element.Text == FINALIZEPOPUPBUTTON);
                PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            }
        }

        public void FillNewConjointApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(MainConjointFirstName);
            this.Map.MainLastName.SendKeys(MainConjointLastName);
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(ConjointFirstName);
            this.Map.SecondLastName.SendKeys(ConjointLastName);
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(ConjointDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillDuplicateConjointApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(MainConjointFirstName);
            this.Map.MainLastName.SendKeys(MainConjointLastName);
            var mainConjointTaxId = ApplicationListDetails.ExistingMainConjointTaxId;
            this.Map.MainTaxId.SendKeys(mainConjointTaxId);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(ConjointFirstName);
            this.Map.SecondLastName.SendKeys(ConjointLastName);
            var secondConjointTaxId = ApplicationListDetails.ExistingSecondConjointTaxId;
            this.Map.SecondTaxId.SendKeys(secondConjointTaxId);
            this.Map.SecondDateofBirth.SendKeys(ConjointDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewNLConjointApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(MainConjointFirstName);
            this.Map.MainLastName.SendKeys(MainConjointLastName);
            this.Map.MainTaxId.SendKeys(BSNID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(ConjointFirstName);
            this.Map.SecondLastName.SendKeys(ConjointLastName);
            this.Map.SecondTaxId.SendKeys(BSNID);
            this.Map.SecondDateofBirth.SendKeys(ConjointDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewNLSinglePOAApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(FirstName);
            this.Map.MainLastName.SendKeys(LastName);
            this.Map.MainTaxId.SendKeys(BSNID);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(POAFirstName);
            this.Map.SecondLastName.SendKeys(POALastName);
            this.Map.SecondTaxId.SendKeys(BSNID);
            this.Map.SecondDateofBirth.SendKeys(POADateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillDuplicateSinglePOAApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(FirstName);
            this.Map.MainLastName.SendKeys(LastName);
            var singleTaxId = ApplicationListDetails.ExistingSingleTaxId;
            this.Map.MainTaxId.SendKeys(singleTaxId);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(POAFirstName);
            this.Map.SecondLastName.SendKeys(POALastName);
            var poaTaxId = ApplicationListDetails.ExistingPOATaxId;
            this.Map.SecondTaxId.SendKeys(poaTaxId);
            this.Map.SecondDateofBirth.SendKeys(POADateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillNewEmpoweredOneApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(ChildFirstName);
            this.Map.MainLastName.SendKeys(ChildLastName);
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(ChildDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName);
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillDuplicateEmpoweredOneApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(ChildFirstName);
            this.Map.MainLastName.SendKeys(ChildLastName);
            var childTaxId = ApplicationListDetails.ExistingChildTaxId;
            this.Map.MainTaxId.SendKeys(childTaxId);
            this.Map.MainDateofBirth.SendKeys(ChildDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName);
            var empoweredOneTaxId = ApplicationListDetails.ExistingEmpoweredOneTaxId;
            this.Map.SecondTaxId.SendKeys(empoweredOneTaxId);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewNLEmpoweredOneApplicationPopUp(string button1, string button2)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(ChildFirstName);
            this.Map.MainLastName.SendKeys(ChildLastName);
            this.Map.MainTaxId.SendKeys(BSNID);
            this.Map.MainDateofBirth.SendKeys(ChildDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName);
            this.Map.SecondTaxId.SendKeys(BSNID);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewEmpoweredTwoApplicationPopUp(string button1, string button2, string button3)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(ChildFirstName);
            this.Map.MainLastName.SendKeys(ChildLastName + " II");
            this.Map.MainTaxId.SendKeys(TAXID);
            this.Map.MainDateofBirth.SendKeys(ChildDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName + " II");
            this.Map.SecondTaxId.SendKeys(TAXID);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            this.Map.EmpoweredFirstName.SendKeys(EmpoweredTwoFirstName);
            this.Map.EmpoweredLastName.SendKeys(EmpoweredTwoLastName);
            this.Map.EmpoweredTaxId.SendKeys(TAXID);
            this.Map.EmpoweredDateofBirth.SendKeys(EmpoweredTwoDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button3);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillDuplicateEmpoweredTwoApplicationPopUp(string button1, string button2, string button3)
        {
            Thread.Sleep(500);
            this.Map.MainFirstName.SendKeys(ChildFirstName);
            this.Map.MainLastName.SendKeys(ChildLastName + " II");
            var childTaxId = ApplicationListDetails.ExistingChildTaxId;
            this.Map.MainTaxId.SendKeys(childTaxId);
            this.Map.MainDateofBirth.SendKeys(DateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button1);
            this.Map.SecondFirstName.SendKeys(EmpoweredOneFirstName);
            this.Map.SecondLastName.SendKeys(EmpoweredOneLastName + " II");
            var empoweredOneTaxId = ApplicationListDetails.ExistingEmpoweredOneTaxId;
            this.Map.SecondTaxId.SendKeys(empoweredOneTaxId);
            this.Map.SecondDateofBirth.SendKeys(EmpoweredOneDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button2);
            this.Map.EmpoweredFirstName.SendKeys(EmpoweredTwoFirstName);
            this.Map.EmpoweredLastName.SendKeys(EmpoweredTwoLastName);
            var empoweredTwoTaxId = ApplicationListDetails.ExistingEmpoweredTwoTaxId;
            this.Map.EmpoweredTaxId.SendKeys(empoweredOneTaxId);
            this.Map.EmpoweredDateofBirth.SendKeys(EmpoweredTwoDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button3);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillNewEmpoweredApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(EmpoweredFirstName);
            this.Map.SingleLastName.SendKeys(EmpoweredLastName);
            this.Map.SingleTaxId.SendKeys(TAXID);
            this.Map.SingleDateofBirth.SendKeys(EmpoweredDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillDuplicateEmpoweredApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(EmpoweredFirstName);
            this.Map.SingleLastName.SendKeys(EmpoweredLastName);
            var empoweredTaxId = ApplicationListDetails.ExistingEmpoweredTaxId;
            this.Map.SingleTaxId.SendKeys(empoweredTaxId);
            this.Map.SingleDateofBirth.SendKeys(EmpoweredDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewNLEmpoweredApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(EmpoweredFirstName);
            this.Map.SingleLastName.SendKeys(EmpoweredLastName);
            this.Map.SingleTaxId.SendKeys(BSNID);
            this.Map.SingleDateofBirth.SendKeys(EmpoweredDateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void FillNewPOAApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(POAFirstName);
            this.Map.SingleLastName.SendKeys(POALastName);
            this.Map.SingleTaxId.SendKeys(TAXID);
            this.Map.SingleDateofBirth.SendKeys(POADateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillDuplicatePOAApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(POAFirstName);
            this.Map.SingleLastName.SendKeys(POALastName);
            var poaTaxId = ApplicationListDetails.ExistingPOATaxId;
            this.Map.SingleTaxId.SendKeys(poaTaxId);
            this.Map.SingleDateofBirth.SendKeys(POADateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }
        public void FillNewNLPOAApplicationPopUp(string button)
        {
            Thread.Sleep(500);
            this.Map.SingleFirstName.SendKeys(POAFirstName);
            this.Map.SingleLastName.SendKeys(POALastName);
            this.Map.SingleTaxId.SendKeys(BSNID);
            this.Map.SingleDateofBirth.SendKeys(POADateOfBirth);
            this.Map.CreateNewApplicationTitle.Click();
            this.Map.PopUpButtons.Wait.IsClickable();
            this.Map.PopUpButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
        }

        public void SelectApplication(string customer, string status)
        {
            this.Map.Table.Wait.IsVisible();
            //CommonPageActions.SwitchToMainFrame();     
            this.Map.ApplicationId.Wait.IsClickable();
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

        public void SelectNLApplication(string customer, string status)
        {

            this.Map.Table.Wait.IsVisible();
            CommonPageActions.SwitchToMainFrame();
            this.Map.NLApplicationStatus.Wait.IsClickable();
            var idRow = this.Map.ApplicationId.ElementsList;
            var statusRow = this.Map.NLApplicationStatus.ElementsList;
            for (int i = 0; i < idRow.Count; i++)
            {
                if (idRow[i].Text.Contains(customer) && statusRow[i].Text.Equals(status))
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
            this.Map.ToLoginButton.Click();
            PagesInit.LoginPage.IsLoginButtonDisplayed();
        }

        public void FilterApplicationByName()
        {
            this.Map.CustomerNameFilter.SendKeys(Constants.FullName);
            this.Map.SearchButton.Click();
        }
    }
}