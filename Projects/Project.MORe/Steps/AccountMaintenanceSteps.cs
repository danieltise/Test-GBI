using Project.MORe.Models;
using System;
using TechTalk.SpecFlow;
using NUnit.Framework;

namespace Project.MORe.Steps
{
    [Binding]
    public class AccountMaintenanceSteps
    {

        [When(@"I complete and save the (.*) Account Details.")]
        [Then(@"I complete and save the (.*) Account Details.")]
        public void FillAccountMaintenanceData(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenAccountDetails();
                PagesInit.AccountMaintenancePage.EditAccountDetails("7700");
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenAccountDetails();
                PagesInit.AccountMaintenancePage.EditNLAccountDetails();
            }

        }

        [When(@"I complete and save the New Created Account Details on (.*).")]
        [Then(@"I complete and save the New Created Account Details on (.*).")]
        public void FillNewAccountMaintenanceData(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenNewAccountDetails();
                PagesInit.AccountMaintenancePage.EditAccountDetails("7700");
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenNewAccountDetails();
                PagesInit.AccountMaintenancePage.EditNLAccountDetails();
            }

        }

        [When(@"I complete from Json and save the Account Details.")]
        [Then(@"I complete from Json and save the Account Details.")]
        public void FillAccountMaintenanceDatafromJson()
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(Constants.ROBOT_JSON);
            //string MainFullName = customerData.FirstName + " " + customerData.LastName;
            string Joint_EmpOneFullName = customerData.FirstName2 + " " + customerData.LastName2;
            string EmpTwoFullName = customerData.FirstName3 + " " + customerData.LastName3;

            PagesInit.AccountMaintenancePage.OpenAccountDetails();
            PagesInit.AccountMaintenancePage.EditAccountDetailsfromJson(Constants.ROBOT_JSON, "7700");
            PagesInit.CustomerMenusPage.ClickBannerButton(Constants.ONHOLD);

            if (Constants.CONJOINT_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()))
            {
                PagesInit.AccountMaintenancePage.NavigateToJsonCustomer(Joint_EmpOneFullName);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                PagesInit.ClientIdentificationPage.Validate().ReadConjointCustomerInformationfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditConjointPersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditConjointPersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                PagesInit.ClientIdentificationPage.EditConjointCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditConjointCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                PagesInit.CustomerMenusPage.ClickBannerButton(Constants.ONHOLD);

            }

            else if (Constants.EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && string.IsNullOrEmpty(customerData.FirstName3))
            {
                PagesInit.AccountMaintenancePage.NavigateToJsonCustomer(Joint_EmpOneFullName);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredOneCustomerInformationfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                PagesInit.CustomerMenusPage.ClickBannerButton(Constants.ONHOLD);

            }

            else if (Constants.EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && !string.IsNullOrEmpty(customerData.FirstName3))
            {
                PagesInit.AccountMaintenancePage.NavigateToJsonCustomer(Joint_EmpOneFullName);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredOneCustomerInformationfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                PagesInit.CustomerMenusPage.ClickBannerButton(Constants.ONHOLD);

                PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.AccMaintenanceScreen);
                PagesInit.AccountMaintenancePage.Validate().ValidateAccMaintenanceScreen();
                PagesInit.AccountMaintenancePage.NavigateToJsonCustomer(EmpTwoFullName);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredTwoCustomerInformationfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredTwoPersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredTwoPersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                PagesInit.ClientIdentificationPage.EditEmpoweredTwoCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.EditEmpoweredTwoCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                PagesInit.CustomerMenusPage.ClickBannerButton(Constants.ONHOLD);

            }
        }

        [When(@"I Close the Account on (.*) with the (.*) Posting Restriction.")]
        [Then(@"I Close the Account on (.*) with the (.*) Posting Restriction.")]
        public void ICloseTheAccount(string tenant, string posting)
        {
            if (tenant == Constants.DE_TENANT)
            {
                {
                    PagesInit.AccountMaintenancePage.ReadAccountStatus(Constants.AUTHORIZED_STATUS);
                    PagesInit.AccountMaintenancePage.OpenAccountDetails();
                    PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.AccountClose);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccMaintenancePopUp("Close Account");
                    PagesInit.AccountMaintenancePage.EditCloseAccount(posting);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSE_ACCOUNT_STATUS);
                    PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.SEND_TO_AUTHORIZATION);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSURE_TO_BE_AUTHORIZED_STATUS);
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                {
                    PagesInit.AccountMaintenancePage.ReadAccountStatus(Constants.AUTHORIZED_STATUS);
                    PagesInit.AccountMaintenancePage.OpenAccountDetails();
                    PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.AccountClose);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccMaintenancePopUp("Close Account");
                    PagesInit.AccountMaintenancePage.EditNLCloseAccount(posting);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSE_ACCOUNT_STATUS);
                    PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.SEND_TO_AUTHORIZATION);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSURE_TO_BE_AUTHORIZED_STATUS);
                }
            }
        }

        [When(@"I Authorize the Account Closure on (.*).")]
        [Then(@"I Authorize the Account Closure on (.*).")]
        public void IAuthTheAccountClosure(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenAccountDetails();
                PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.AUTHORIZED);
                PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSED);
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.AccountMaintenancePage.OpenAccountDetails();
                PagesInit.AccountMaintenancePage.ClickAccountOverviewButtons(Constants.AUTHORIZED);
                PagesInit.AccountMaintenancePage.OpenAccountDetails();
                PagesInit.AccountMaintenancePage.Validate().ValidateAccountStatus(Constants.CLOSED);
            }

        }


        [When(@"I send the application to Authorization and the Application Status changed to (.*).")]
        [Then(@"I send the application to Authorization and the Application Status changed to (.*).")]
        public void WhenISendTheApplicationtoAuthorization(string status)
        {
            PagesInit.GenericSelectors.BannerStatus.Wait.IsVisible();
            PagesInit.CustomerMenusPage.ClickBannerButton(Constants.SEND_TO_AUTHORIZATION);
            PagesInit.AccountMaintenancePage.Validate().ValidateAccountMaintenanceFeedbackMessage(Constants.SentToAuthorizationFeedback);
            switch (status)
            {
                case Constants.TO_BE_AUTHORIZED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case Constants.EXIT_TO_BE_AUTHORIZED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
            }
            //if (PagesInit.GenericSelectors.TaxIdDuplicateMessagePopUp.Assert.IsVisible())
            //{
            //    PagesInit.CustomerMenusPage.AcceptTaxIdDuplicate();
            //    PagesInit.AccountMaintenancePage.Validate().ValidateAccountMaintenanceFeedbackMessage(Constants.SentToAuthorizationFeedback);
            //    switch (status)
            //    {
            //        case Constants.TO_BE_AUTHORIZED_STATUS:
            //            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.TO_BE_AUTHORIZED_STATUS);
            //            break;
            //        case Constants.EXIT_TO_BE_AUTHORIZED_STATUS:
            //            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
            //            break;
            //    }
            //}
        }


        [When(@"I Navigate To (.*) Account.")]
        [Then(@"I Navigate To (.*) Account.")]
        public void NavigatetoAccount(string account)
        {
            switch (account)
            {
                case "Main Single":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.FullName);
                    break;
                case "POA":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.POAFullName);
                    break;
                case "Main Conjoint":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.MainConjointFullName);
                    break;
                case "Conjoint":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.ConjointFullName);
                    break;
                case "Empowered-Child":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.ChildFullName);
                    break;
                case "Empowered-Child II":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.ChildFullName+" II");
                    break;
                case "Empowered-Child One":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.EmpoweredOneFullName);
                    break;
                case "Empowered-Child One II":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.EmpoweredOneFullName + " II");
                    break;
                case "Empowered-Child Two":
                    PagesInit.AccountMaintenancePage.NavigateToCustomer(Constants.EmpoweredTwoFullName);
                    break;
            }
        }
    }
}