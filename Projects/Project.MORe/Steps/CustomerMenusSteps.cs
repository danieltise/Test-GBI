using NUnit.Framework;
using System.Threading;
using System;
using TechTalk.SpecFlow;
using NUnit.Framework.Legacy;

namespace Project.MORe.Steps
{
    [Binding]
    public class CustomerMenusSteps
    {

        [Given(@"I Filter List by Main Account Name.")]
        [When(@"I Filter List by Main Account Name.")]
        public void FilterListbyMainAppName()
        {
            PagesInit.RegistrationScreenPage.FilterApplicationByName();
        }

        [Given(@"I Navigate to Dashboard Screen.")]
        [When(@"I Navigate to Dashboard Screen.")]
        public void NavigatetoDashboardScreen()
        {
            PagesInit.CustomerMenusPage.NavigatetoDashboardScreen();
        }

        [Given(@"I Navigate to Registration Screen.")]
        [When(@"I Navigate to Registration Screen.")]
        public void NavigatetoRegistrationScreen()
        {
            PagesInit.CustomerMenusPage.NavigatetoRegistrationScreen();
        }

        [Given(@"I Navigate to Customer Screen.")]
        [When(@"I Navigate to Customer Screen.")]
        public void NavigatetoCustomerScreen()
        {
            PagesInit.CustomerMenusPage.NavigatetoCustomerScreen();
            PagesInit.CustomerScreenPage.Validate().AppList();
        }

        [Given(@"I Navigate to Customers on (.*).")]
        [When(@"I Navigate to Customers on (.*).")]
        public void NavigatetoCustomers(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.CustomerMenusPage.NavigatetoCustomerScreen();
                PagesInit.CustomerScreenPage.Validate().AppList();
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.CustomerMenusPage.NavigatetoRegistrationScreen();
            }
        }

        [Given(@"I Navigate to Customer Screen and take the Existing T24 ID for (.*) on (.*) tenant.")]
        [When(@"I Navigate to Customer Screen and take the Existing T24 ID for (.*) on (.*) tenant.")]
        public void ExtractT24ID(string application, string tenant)
        {
            PagesInit.CustomerMenusPage.NavigatetoCustomerScreen();
            PagesInit.CustomerScreenPage.Validate().AppList();
            switch (application)
            {
                case "Single":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.FullName);
                    break;
                case "Main Conjoint":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.MainConjointFullName);
                    break;
                case "Second Conjoint":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.ConjointFullName);
                    break;
                case "Empowered-Child":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.ChildFullName);
                    break;
                case "Empowered-Child One":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.EmpoweredOneFullName);
                    break;
                case "Empowered-Child Two":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.EmpoweredTwoFullName);
                    break;
                case "Empowered":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.EmpoweredFullName);
                    break;
                case "POA":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.POAFullName);
                    break;
                case "Json":
                    PagesInit.CustomerScreenPage.GetTaxID(Constants.ROBOT_JSON);
                    break;
            }
        }

        [Given(@"I Navigate to History Screen.")]
        [When(@"I Navigate to History Screen.")]
        public void NavigatetoHistoryScreen()
        {
            PagesInit.CustomerMenusPage.NavigatetoHistoryScreen();
        }

        [Given(@"I open the (.*) Application on (.*).")]
        [When(@"I open the (.*) Application on (.*).")]
        public void OpenApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.FullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Main Single":
                    PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.OPEN_STATUS);
                    break;
                case "Main Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.MainConjointFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Second Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ConjointFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ConjointFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered-Child":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered-Child II":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName + " II", Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered-Child One":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered-Child One II":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName + " II", Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered-Child Two":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredTwoFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Empowered":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "POA":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.POAFullName, Constants.OPEN_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.POAFullName, Constants.OPEN_STATUS);
                    }
                    break;
                case "Json":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.OPEN_STATUS);
                    }
                    break;
            }
        }


        [Given(@"I open the (.*) Application with Duplicate Hit Status on (.*).")]
        [When(@"I open the (.*) Application with Duplicate Hit Status on (.*).")]
        public void DuplicateHitApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.FullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Main Single":
                    PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.DUPLICATE_STATUS);
                    break;
                case "Main Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.MainConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Second Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ConjointFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered-Child":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered-Child II":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName + " II", Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered-Child One":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered-Child One II":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName + " II", Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered-Child Two":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredTwoFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Empowered":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "POA":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.POAFullName, Constants.DUPLICATE_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.POAFullName, Constants.DUPLICATE_STATUS);
                    }
                    break;
                case "Json":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.DUPLICATE_STATUS);
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) Application with To Be Terminated Status on (.*).")]
        [When(@"I open the (.*) Application with To Be Terminated Status on (.*).")]
        public void OpenToBeTerminatedApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.FullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Main Conjoint Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.MainConjointFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Second Conjoint Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ConjointFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ConjointFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Empowered-Child Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Empowered-Child One Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Empowered-Child Two Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredTwoFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "Empowered Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
                case "POA Prospect":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.POAFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.POAFullName, Constants.TO_BE_TERMINATED_STATUS);
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) Application sent to Authorization on (.*).")]
        [When(@"I open the (.*) Application sent to Authorization on (.*).")]
        public void OpenToBeAuthorizedApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.FullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.FullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Main Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.MainConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Second Conjoint":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Empowered-Child":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.ChildFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.ChildFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Empowered-Child One":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredOneFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Empowered-Child Two":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredTwoFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Empowered":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.EmpoweredFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "POA":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectApplication(Constants.POAFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectNLApplication(Constants.POAFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
                case "Json":
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.RegistrationScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.TO_BE_AUTHORIZED_STATUS);
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) Application with AUTHORIZED Status on (.*).")]
        [When(@"I open the (.*) Application with AUTHORIZED Status on (.*).")]
        public void OpenAuthorizedApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.FullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Main Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Second Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ConjointFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ChildFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child One":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child Two":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Empowered":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "POA":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.POAFullName, Constants.AUTHORIZED_STATUS);
                    break;
                case "Json":
                    PagesInit.CustomerScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.AUTHORIZED_STATUS);
                    break;
            }
        }

        [When(@"I open the (.*) Customer To Be Authorized Application on (.*).")]
        [Then(@"I open the (.*) Customer To Be Authorized Application on (.*).")]
        public void OpenCustomerApplication(string customerApplication, string tenant)
        {
            switch (customerApplication)
            {
                case "Single":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.FullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Main Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Second Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ConjointFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ChildFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child One":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child Two":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "POA":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.POAFullName, Constants.TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Json":
                    PagesInit.CustomerScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.AUTHORIZED_STATUS);
                    break;
            }
        }

        [Given(@"I open the (.*) Application with Exit Status on (.*).")]
        [When(@"I open the (.*) Application with Exit Status on (.*).")]
        public void OpenExitApplication(string application, string tenant)
        {
            switch (application)
            {
                case "Single":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.FullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Main Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.MainConjointFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Second Conjoint":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ConjointFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.ChildFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child One":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredOneFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered-Child Two":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredTwoFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Empowered":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.EmpoweredFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "POA":
                    PagesInit.CustomerScreenPage.SelectApplication(Constants.POAFullName, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
                case "Json":
                    PagesInit.CustomerScreenPage.SelectJsonApplication(Constants.ROBOT_JSON, Constants.EXIT_TO_BE_AUTHORIZED_STATUS);
                    break;
            }
        }

        [Given(@"I navigate to the (.*), (.*) Screen.")]
        [When(@"I navigate to the (.*), (.*) Screen.")]
        public void NavigatetoScreen(string tenant, string screen)
        {
            switch (screen)
            {
                case Constants.OnboardingInfoScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.OnboardingInfoScreen);
                    PagesInit.CustomerMenusPage.Validate().OnboardingInformationScreen();
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.CustomerMenusPage.FillSourceTextArea(Constants.RandomText(50));
                        PagesInit.CustomerMenusPage.SelectFormPrintedby("Prospect");
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.CustomerMenusPage.FillSourceTextArea(Constants.RandomText(50));
                    }
                    PagesInit.CustomerMenusPage.SaveOnboardingInformation();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.OnboardingInformationFeedback);
                    break;
                case Constants.ClientIdentificationoScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    break;
                case Constants.CRPScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.CRPScreen);
                    PagesInit.CRPPage.Validate().ValidateCRPRiskProfilingTab();
                    break;
                case Constants.DocumentsScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.DocumentsScreen);
                    PagesInit.DocumentsPage.Validate().ValidateDueDiligenceTab();
                    break;
                case Constants.TasksScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.TasksScreen);
                    break;
                case Constants.ProfileScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ProfileScreen);
                    break;
                case Constants.AccMaintenanceScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.AccMaintenanceScreen);
                    PagesInit.AccountMaintenancePage.Validate().ValidateAccMaintenanceScreen();
                    break;
                case Constants.ExitScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ExitScreen);
                    break;
                case Constants.GDPRScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.GDPRScreen);
                    break;
            }
        }

        [Given(@"I navigate to the (.*), (.*) Screen and use the Existing Customer.")]
        [When(@"I navigate to the (.*), (.*) Screen and use the Existing Customer.")]
        public void UseExisting(string tenant, string screen)
        {
            switch (screen)
            {
                case Constants.OnboardingInfoScreen:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.OnboardingInfoScreen);
                    PagesInit.CustomerMenusPage.Validate().OnboardingInformationScreen();
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.CustomerMenusPage.UseDuplicateCustomer();
                        if (PagesInit.GenericSelectors.DuplicateUpdateTaxInfoMessage.Wait.IsVisible())
                        {
                            PagesInit.GenericSelectors.DuplicateUpdateTaxInfoMessage.Text.Equals(Constants.DuplicateTaxInfochange);
                            PagesInit.GenericSelectors.PopUpButtons.Click(element => element.Text == Constants.ACCEPTBUTTON);
                            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.ADMIN_REVIEW_STATUS);
                        }
                    }
                    if (tenant == Constants.NL_TENANT)
                    {
                        PagesInit.CustomerMenusPage.UseDuplicateCustomer();
                        if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.AUTHORIZED_STATUS))
                        {
                            break;
                        }
                        else if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.AUTHORIZED_STATUS))
                        {
                            break;
                        }
                    }
                    break;
            }
        }

        [When(@"I Authorize the application and the Application Status changed to 'AUTHORIZED' on (.*).")]
        [Then(@"I Authorize the application and the Application Status changed to 'AUTHORIZED' on (.*).")]
        public void IAuthorizeTheApplication(string tenant)
        {
            switch (tenant)
            {
                case Constants.DE_TENANT:
                    PagesInit.GenericSelectors.BannerName.Wait.IsVisible();
                    PagesInit.CustomerMenusPage.ClickBannerButton(Constants.AUTHORIZED);
                    PagesInit.CustomerMenusPage.Validate().DEVisualization();
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.AUTHORIZED_STATUS);
                    break;
                case Constants.NL_TENANT:
                    PagesInit.GenericSelectors.BannerName.Wait.IsVisible();
                    if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.TO_BE_AUTHORIZED_STATUS))
                    {
                        PagesInit.CustomerMenusPage.ClickBannerButton(Constants.AUTHORIZED);
                        PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.T24_PENDING_STATUS);
                        PagesInit.CustomerMenusPage.Validate().Visualization();
                        PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.AUTHORIZED_STATUS);
                    }
                    else if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.AUTHORIZED_STATUS))
                    {
                        PagesInit.CustomerMenusPage.Validate().Visualization();
                        string actualStatus = PagesInit.GenericSelectors.BannerStatus.GetAttribute("textContent");
                        Console.WriteLine($"Expected Status: \"{Constants.AUTHORIZED_STATUS}\" \nActual Status: \"{actualStatus}\"");
                    }
                    break;
            }
        }
        [When(@"I Authorize the Review and the Application Status changed to 'AUTHORIZED' on (.*).")]
        [Then(@"I Authorize the Review and the Application Status changed to 'AUTHORIZED' on (.*).")]
        public void IAuthorizeTheReview(string tenant)
        {
            switch (tenant)
            {
                case Constants.DE_TENANT:
                    PagesInit.GenericSelectors.BannerName.Wait.IsVisible();
                    PagesInit.CustomerMenusPage.ClickBannerButton(Constants.AUTHORIZED);
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.AUTHORIZED_STATUS);
                    break;
                case Constants.NL_TENANT:
                    PagesInit.GenericSelectors.BannerName.Wait.IsVisible();
                    if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.TO_BE_AUTHORIZED_STATUS))
                    {
                        PagesInit.CustomerMenusPage.ClickBannerButton(Constants.AUTHORIZED);
                        if (PagesInit.GenericSelectors.AlertMessage.Assert.IsNotVisible())
                        {
                            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.T24_PENDING_STATUS);
                            PagesInit.CustomerMenusPage.Validate().Visualization();
                            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.AUTHORIZED_STATUS);
                        }
                        else if (PagesInit.GenericSelectors.AlertMessage.Assert.IsVisible())
                        {
                            PagesInit.CustomerMenusPage.SendChangesAlert();
                            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.T24_PENDING_STATUS);
                            PagesInit.CustomerMenusPage.Validate().Visualization();
                            PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.AUTHORIZED_STATUS);
                        }
                    }
                    else if (PagesInit.GenericSelectors.BannerStatus.Text.Equals(Constants.AUTHORIZED_STATUS))
                    {
                        string actualStatus = PagesInit.GenericSelectors.BannerStatus.GetAttribute("textContent");
                        Console.WriteLine($"Expected Status: \"{Constants.AUTHORIZED_STATUS}\" \nActual Status: \"{actualStatus}\"");
                    }
                    break;
            }
        }

        [When(@"I Terminate the application with the (.*) Termination/Offboarding Reason.")]
        [Then(@"I Terminate the application with the (.*) Termination/Offboarding Reason.")]
        public void ITerminateTheApplication(string reason)
        {
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.BannerButtons.Wait.IsVisible());
            PagesInit.CustomerMenusPage.ClickBannerButton(Constants.TERMINATE);
            PagesInit.CustomerMenusPage.CompleteTerminationReason(reason);
        }

        [When(@"The Application Status changed to (.*).")]
        [Then(@"The Application Status changed to (.*).")]
        public void ValidateTermination(string status)
        {
            switch (status)
            {
                case Constants.TO_BE_TERMINATED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.TO_BE_TERMINATED_STATUS);
                    break;
                case Constants.TO_BE_OFFBOARDED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.TO_BE_OFFBOARDED_STATUS);
                    break;
            }
        }

        [When(@"I (.*) the Termination and the Application Status changed to (.*).")]
        [Then(@"I (.*) the Termination and the Application Status changed to (.*).")]
        public void IApproveTheTermination(string button, string status)
        {
            switch (button)
            {
                case Constants.APPROVE:
                    PagesInit.CustomerMenusPage.ClickBannerButton(Constants.APPROVE);
                    PagesInit.CustomerMenusPage.ApproveTerminationReason();
                    break;
                case Constants.AUTHORIZED:
                    PagesInit.CustomerMenusPage.ClickBannerButton(Constants.AUTHORIZED);
                    break;
            }

            switch (status)
            {
                case Constants.TERMINATED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.TERMINATED_STATUS);
                    break;
                case Constants.OFFBOARDED_STATUS:
                    PagesInit.CustomerMenusPage.Validate().BannerStatus(Constants.OFFBOARDED_STATUS);
                    break;
            }
        }
    }
}