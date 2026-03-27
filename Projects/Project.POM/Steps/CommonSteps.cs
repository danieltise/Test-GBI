using System;
using Project.POM.Pages;
using TechTalk.SpecFlow;

namespace Project.POM.Steps
{
    [Binding]
    public class CommonSteps
    {

        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;

        public CommonSteps (FeatureContext featureContext, ScenarioContext scenarioContext)
        {
        this.featureContext = featureContext ?? throw new ArgumentNullException(nameof(featureContext));
        this.scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        private LoginPage LoginPage = new LoginPage();
        private CommonDashboardPage DashboardPage = new CommonDashboardPage();
        private CommonPaymentDetailsPage PaymentDetailsPage = new CommonPaymentDetailsPage();

        [Given(@"I am logged into POM application as '(.*)'")]
        [When(@"I am logged into POM application as '(.*)'")]
        [Then(@"I am logged into POM application as '(.*)'")]
        public void GivenIAmLoggedIntoPOMApplicationAs(string username)
        {
            string user = username;
            if (!scenarioContext.ContainsKey("User"))
            {
                scenarioContext.Add("User", user);
            }
            else
            {
                scenarioContext["User"] = user;
            }

            LoginPage.FillUsername(username);
            LoginPage.FillPassword(Constants.USER_PASSWORD);
            LoginPage.ClickLoginButton();
            LoginPage.SelectAppOnDashboard();
        }

        [When(@"I click the download excel button")]
        public void WhenIClickTheDownloadExcelButton()
        {
            DashboardPage.ClickDownloadExcelButton();
            DateTime currentDateTime = DateTime.Now;
            DateTime currentDateTimeAlt = currentDateTime.AddSeconds(1);
            scenarioContext.Add("CurrentDateTime", currentDateTime.ToString("dd-MM-yyyy HH_mm_ss"));
            scenarioContext.Add("CurrentDateTimeAlt", currentDateTimeAlt.ToString("dd-MM-yyyy HH_mm_ss"));
        }

        [Given(@"There are TR alerts displayed")]
        [Then(@"There are TR alerts displayed")]
        public void GivenThereAreTrAlertsDisplayed()
        {
            PaymentDetailsPage.Validate().ValidateTrAlertsDisplayed();
        }

        [Given(@"I open the Alerts tab")]
        [When(@"I open the Alerts tab")]
        [Then(@"I open the Alerts tab")]
        public void WhenIOpenTheAlertsTab()
        {
            DashboardPage.OpenAlertsTab();
        }

        [Given(@"There are TDD alerts displayed")]
        [Then(@"There are TDD alerts displayed")]
        public void GivenThereAreTddAlertsDisplayed()
        {
            PaymentDetailsPage.Validate().ValidateTddAlertsDisplayed();
        }

        [Given(@"There are IB alerts displayed")]
        public void GivenThereAreIBAlertsDisplayed()
        {
            PaymentDetailsPage.Validate().ValidateIBAlertsDisplayed();
        }

        [Given(@"I add a comment '(.*)'")]
        [When(@"I add a comment '(.*)'")]
        [Then(@"I add a comment '(.*)'")]
        public void GivenIFillInAComment(string comment)
        {
            PaymentDetailsPage.AddComment(comment);
            scenarioContext.Add("comment", comment);
        }

        [Then(@"In the comment section there is a comment displayed")]
        public void ThenInTheCommentSectionThereIsACommentDisplayed()
        {
            if (scenarioContext.ContainsKey("comment"))
            {
                PaymentDetailsPage.Validate().ValidateComment(scenarioContext["comment"].ToString());
            }
        }

        [Then(@"In the attachements section the document is displayed")]
        public void WhenInTheAttachementsSectionTheDocumentIsDisplayed()
        {
            if (scenarioContext.ContainsKey("Monitoring of the Relationship"))
            {
                PaymentDetailsPage.Validate().ValidateAttachement(scenarioContext["Monitoring of the Relationship"].ToString());
            }
        }

        [Then(@"The user can preview the attached document")]
        public void ThenTheUserCanPreviewTheAttachedDocument()
        {
            PaymentDetailsPage.ClickPreviewDocument();
            PaymentDetailsPage.Validate().ValidateDocument();
        }

        [Then(@"a warning message is displayed '(.*)'")]
        public void ThenAWarningMessageIsDisplayed(string comment)
        {
            PaymentDetailsPage.Validate().ValidateCommentWarningMessageBeforeApprove(comment);
        }

        [Then(@"The payment has the following TDD alerts")]
        public void ThenThePaymentHasTheFollowingTDDAlerts(Table table)
        {

            foreach (var row in table.Rows)
            {
                PaymentDetailsPage.Validate().ValidateTDDAlert(row["TDD Alerts"]);

            } 
        }

        [Then(@"The payment has the following TR alerts")]
        public void ThenThePaymentHasTheFollowingTRAlerts(Table table)
        {
            foreach (var row in table.Rows)
            {
                PaymentDetailsPage.Validate().ValidateTRAlert(row["TR Alerts"]);
            }
        }

        [Then(@"The payment has '(.*)' IB alert")]
        public void ThenThePaymentHasIBAlert(string alert)
        {
            PaymentDetailsPage.Validate().ValidateIBAlert(alert);
        }
    }
}

