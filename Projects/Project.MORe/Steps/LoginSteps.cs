using TechTalk.SpecFlow;

namespace Project.MORe.Steps
{
    [Binding]
    public class LoginSteps
    {

        [Given(@"the user is on the Login page.")]
        [When(@"the user is on the Login page.")]
        public void GivenTheUserIsOnTheLoginPage()
        {
            PagesInit.LoginPage.Validate().ValidateLoginForm();
        }

        [When(@"the user logs in as (.*).")]
        public void WhenTheUserLogsInAsUser(string user)
        {
            switch (user)
            {
                case "AdminUser":
                    PagesInit.LoginPage.FillUsername(Constants.ADMIN_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "ViewerUser":
                    PagesInit.LoginPage.FillUsername(Constants.VIEWER_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "AuthorizerUser":
                    PagesInit.LoginPage.FillUsername(Constants.AUTH_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "InputterUser":
                    PagesInit.LoginPage.FillUsername(Constants.INPUTTER_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "TstViewerUser":
                    PagesInit.LoginPage.FillUsername(Constants.TST_VIEWER_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "TstInputterUser":
                    PagesInit.LoginPage.FillUsername(Constants.TST_INPUTTER_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "TstAuthorizerUser":
                    PagesInit.LoginPage.FillUsername(Constants.TST_AUTH_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                case "TstAdminUser":
                    PagesInit.LoginPage.FillUsername(Constants.TSTADMIN_USER);
                    PagesInit.LoginPage.FillPassword(Constants.USER_PASSWORD);
                    PagesInit.LoginPage.ClickLoginButton();
                    break;
                default:
                    throw new System.Exception("User not defined yet.");
            }
            PagesInit.LoginPage.SelectAppOnDashboard();
        }

        [When(@"the user has access only to view (.*).")]
        public void ThenTheUserHasAccessOnlyToView(string application)
        {
            PagesInit.LoginMenuPage.Validate().ValidateSelectedApplication(application);
        }

        [Then(@"the Create New Application Button is disabled.")]

        public void ValidateDisabledCreateNewAppButton()
        {
            PagesInit.DashboardScreenPage.Validate().CreateNewAppButtonDisabled();
        }

        [Then(@"the Create New Application Button is enabled.")]

        public void ValidateCreateNewAppButton()
        {
            PagesInit.DashboardScreenPage.Validate().CreateNewAppButton();
        }

        [When(@"the user selects and continues with the (.*) Tenant.")]
        [Then(@"the user selects and continues with the (.*) Tenant.")]
        public void SelectTenant(string tenant)
        {            
            switch (tenant)
            {
                case Constants.DE_TENANT:
                    PagesInit.LoginMenuPage.SelectTenant(Constants.DE_TENANT);
                    break;
                case Constants.NL_TENANT:
                    PagesInit.LoginMenuPage.SelectTenant(Constants.NL_TENANT);
                    break;
            }
        }


        [Then(@"the user is on Dashboard Screen and Welcome Message is displayed for (.*).")]
        [When(@"the user is on Dashboard Screen and Welcome Message is displayed for (.*).")]
        public void ValidateScreenandWelcomeMessage(string username)
        {
            switch (username)
            {
                case "ViewerUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.VIEWER_NAME);
                    break;
                case "InputterUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.INPUTTER_NAME);                    
                    break;
                case "AuthorizerUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.AUTH_NAME);
                    break;
                case "AdminUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.ADMIN_NAME);
                    break;
                case "TstViewerUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.TST_VIEWER_NAME);
                    break;
                case "TstInputterUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.TST_INPUTTER_NAME);
                    break;
                case "TstAuthorizerUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.TST_AUTH_NAME);
                    break;
                case "TstAdminUsername":
                    PagesInit.DashboardScreenPage.Validate().ValidateWelcomeMessage(Constants.WELCOMEMSG + Constants.TSTADMIN_NAME);
                    break;
            }
        }

        [When(@"the user has Authorizer rights on (.*).")]
        [Then(@"the user has Authorizer rights on (.*).")]
        public void ThenTheUserHasOnlyAuthorizerRightsOn(string application)
        {
            PagesInit.LoginMenuPage.Validate().ValidateSelectedApplication(application);
        }

        [When(@"I logout from MORe application.")]
        [Then(@"I logout from MORe application.")]
        public void Logout()
        {
            PagesInit.RegistrationScreenPage.LogOut();
        }
    }
}
