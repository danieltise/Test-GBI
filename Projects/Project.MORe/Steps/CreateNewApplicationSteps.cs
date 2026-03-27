using Project.MORe.Models;
using System;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.MORe.Steps
{
    [Binding]
    public class CreateNewApplicationSteps
    {

        [Given(@"I create a new application on (.*) for a (.*) Account Type as an (.*) Product.")]
        [When(@"I create a new application on (.*) for a (.*) Account Type as an (.*) Product.")]
        public void WhenICreateANewApplicationForAAccountTypeAsWithProduct(string tenant, string accountType, string productType)
        {
            PagesInit.DashboardScreenPage.CreateNewApplicationPopUp();
            PagesInit.RegistrationScreenPage.Validate().ValidateCreateNewAppPopUpTitle();

            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_ACCOUNT_TYPE);
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.CONJOINT_ACCOUNT_TYPE);
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.POA_ACCOUNT_TYPE);
                    break;
                case Constants.SINGLE_POA:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_POA);
                    break;
                default:
                    throw new Exception("This account type is not implemented yet.");
            }

            switch (productType)
            {
                case Constants.IB_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.IB_PRODUCT_TYPE);
                    break;
                case Constants.OFFLINE_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.OFFLINE_PRODUCT_TYPE);
                    break;
                case Constants.INTERNET_REKENING_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.INTERNET_REKENING_PRODUCT_TYPE);
                    break;
                case Constants.KLAVER_REKENING_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.KLAVER_REKENING_PRODUCT_TYPE);
                    break;
                case Constants.TERMIJN_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.TERMIJN_PRODUCT_TYPE);
                    break;
                case Constants.FLEX_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.FLEX_PRODUCT_TYPE);
                    break;
            }

            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewSingleApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLSingleApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewConjointApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLConjointApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectEmpoweredPersons(Constants.EMPOWEREDPERSON1);
                        PagesInit.RegistrationScreenPage.FillNewEmpoweredOneApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLEmpoweredOneApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    PagesInit.RegistrationScreenPage.SelectEmpoweredPersons(Constants.EMPOWEREDPERSON2);
                    PagesInit.RegistrationScreenPage.FillNewEmpoweredTwoApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewEmpoweredApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLEmpoweredApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewPOAApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLPOAApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.SINGLE_POA:
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillNewNLSinglePOAApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
            }
        }


        [Given(@"I create a Duplicate application on (.*) for a (.*) Account Type as an (.*) Product.")]
        [When(@"I create a Duplicate application on (.*) for a (.*) Account Type as an (.*) Product.")]
        public void WhenICreateADuplicateApplicationForAAccountTypeAsWithProduct(string tenant, string accountType, string productType)
        {
            PagesInit.RegistrationScreenPage.CreateNewApplicationPopUp();
            PagesInit.RegistrationScreenPage.Validate().ValidateCreateNewAppPopUpTitle();

            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_ACCOUNT_TYPE);
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.CONJOINT_ACCOUNT_TYPE);
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE);
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.POA_ACCOUNT_TYPE);
                    break;
                case Constants.SINGLE_POA:
                    PagesInit.RegistrationScreenPage.SelectAccountType(Constants.SINGLE_POA);
                    break;
                default:
                    throw new Exception("This account type is not implemented yet.");
            }

            switch (productType)
            {
                case Constants.IB_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.IB_PRODUCT_TYPE);
                    break;
                case Constants.OFFLINE_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.OFFLINE_PRODUCT_TYPE);
                    break;
                case Constants.INTERNET_REKENING_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.INTERNET_REKENING_PRODUCT_TYPE);
                    break;
                case Constants.KLAVER_REKENING_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.KLAVER_REKENING_PRODUCT_TYPE);
                    break;
                case Constants.TERMIJN_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.TERMIJN_PRODUCT_TYPE);
                    break;
                case Constants.FLEX_PRODUCT_TYPE:
                    PagesInit.RegistrationScreenPage.SelectProductType(Constants.FLEX_PRODUCT_TYPE);
                    break;
            }

            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateSingleApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateSingleApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateConjointApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateConjointApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectEmpoweredPersons(Constants.EMPOWEREDPERSON1);
                        PagesInit.RegistrationScreenPage.FillDuplicateEmpoweredOneApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateEmpoweredOneApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    PagesInit.RegistrationScreenPage.SelectEmpoweredPersons(Constants.EMPOWEREDPERSON2);
                    PagesInit.RegistrationScreenPage.FillDuplicateEmpoweredTwoApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateEmpoweredApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateEmpoweredApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicatePOAApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicatePOAApplicationPopUp(Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
                case Constants.SINGLE_POA:
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.FillDuplicateSinglePOAApplicationPopUp(Constants.NEXTPOPUPBUTTON, Constants.FINALIZEPOPUPBUTTON);
                    }
                    break;
            }
        }

        [Given(@"I create a new application from Json.")]
        [When(@"I create a new application from Json.")]
        public void WhenICreateANewApplicationfromJsonForAAccountTypeAsWithProduct()
        {
            PagesInit.DashboardScreenPage.CreateNewApplicationPopUp();
            PagesInit.RegistrationScreenPage.Validate().ValidateCreateNewAppPopUpTitle();
            PagesInit.RegistrationScreenPage.SelectAccountTypefromJson(Constants.ROBOT_JSON);
            PagesInit.RegistrationScreenPage.SelectProductTypefromJson(Constants.ROBOT_JSON);
            PagesInit.RegistrationScreenPage.FillNewSingleApplicationPopUpfromJson(Constants.ROBOT_JSON);
        }

        [When(@"The (.*) Application is Created and is displayed at the top (.*) Application List with 'INITIAL SCREENING' status.")]
        public void ApplicationIsCreatedandDisplayedontheAppList(string accountType, string tenant)
        {
            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:                    
                    PagesInit.RegistrationScreenPage.Validate().AppList();
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationName(Constants.FullName);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.FullName);
                    }
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    PagesInit.RegistrationScreenPage.Validate().AppList();
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateConjointApplicationName(Constants.MainConjointFullName, Constants.ConjointFullName);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.MainConjointFullName);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().AppList();
                        PagesInit.RegistrationScreenPage.Validate().ValidateEmpoweredOneApplicationName(Constants.ChildFullName, Constants.EmpoweredOneFullName);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.ChildFullName);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().AppList();
                        PagesInit.RegistrationScreenPage.Validate().ValidateEmpoweredTwoApplicationName(Constants.ChildFullName + " II", Constants.EmpoweredOneFullName + " II", Constants.EmpoweredTwoFullName);
                    }
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().AppList();
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationName(Constants.EmpoweredFullName);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.EmpoweredFullName);
                    }
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().AppList();
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationName(Constants.POAFullName);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.POAFullName);
                    }
                    break;
                case Constants.SINGLE_POA:
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationName(Constants.FullName);
                    }
                    break;
            }
            Thread.Sleep(2000);
        }

        [When(@"The Application from Json is Created and is displayed at the top Application List with 'INITIAL SCREENING' status.")]
        [Then(@"The Application from Json is Created and is displayed at the top Application List with 'INITIAL SCREENING' status.")]
        public void ApplicationFromJsonIsCreatedAndDisplayedOnTheAppList()
        {
            PagesInit.RegistrationScreenPage.Validate().AppList();
            PagesInit.RegistrationScreenPage.Validate().ValidateApplicationNamefromJson(Constants.ROBOT_JSON);
        }

        [When(@"The (.*) Application Status change to 'OPEN' on (.*).")]
        [Then(@"The (.*) Application Status change to 'OPEN' on (.*).")]
        public void ApplicationStatusisChanging(string accountType, string tenant)
        {
            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.FullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.FullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.SINGLE_POA:
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.FullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.MainConjointFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.MainConjointFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.ChildFullName+" II", Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.EmpoweredFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.EmpoweredFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.POAFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.POAFullName, Constants.OPEN_STATUS);
                    }
                    break;
            }
        }
        [When(@"The (.*) Application Status change to 'DUPLICATE HIT' on (.*).")]
        [Then(@"The (.*) Application Status change to 'DUPLICATE HIT' on (.*).")]
        public void DuplicateStatusisChanging(string accountType, string tenant)
        {
            Thread.Sleep(1000);
            switch (accountType)
            {
                case Constants.SINGLE_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.FullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.FullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.SINGLE_POA:
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.FullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.CONJOINT_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.MainConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.MainConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_1:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.EMPOWERED_CHILD_2:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.ChildFullName + " II", Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.EmpoweredFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.EmpoweredFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case Constants.POA_ACCOUNT_TYPE:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateApplicationStatus(Constants.POAFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.Validate().ValidateNLApplicationStatus(Constants.POAFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
            }
        }

        [When(@"The Application Status from Json change to 'OPEN'.")]
        [Then(@"The Application Status from Json change to 'OPEN'.")]
        public void JsonApplicationStatusisChanging()
        {
            PagesInit.RegistrationScreenPage.Validate().ValidateJsonApplicationStatus(Constants.ROBOT_JSON, Constants.OPEN_STATUS);
        }
    }
}
