﻿using Project.Tom.Pages;
using TechTalk.SpecFlow;
using Automation.Common;

namespace Project.Tom.Steps
{
    [Binding]
    public class FXSwapSteps
    {
        private readonly ScenarioContext scenarioContext;

        public FXSwapSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        private RequestRatePage RequestRatePage = new RequestRatePage();
        private LoginPage LoginPage = new LoginPage();
        private TreasuryPage TreasuryPage = new TreasuryPage();

		[Given(@"I open the FX Swap page from the products menu")]
		public void GivenIOpenTheFXSwapPageFromTheProductsMenu()
		{
			RequestRatePage.SelectSWProduct();
            RequestRatePage.Validate().ValidateCorrectProductSelected("Swap");
		}

		[Given(@"I have a FX SW (.*) pending order")]
		public void GivenIHaveAFXFWPendingOrder(string userType, Table orderDetails)
		{
			//Login
			LoginPage.FillUsername(TomData.Users[userType].Username);
			LoginPage.FillPassword(TomData.Users[userType].Password);
			LoginPage.ClickLoginButton();

			//Select FX FW product
			RequestRatePage.SelectSWProduct();
			RequestRatePage.Validate().ValidateCorrectProductSelected("Swap");

			//Select customer
			RequestRatePage.TypeCustomerName(TomData.CustomerName.FWCustomerGMS);

			RequestRatePage.SelectCustomerName();

			//Fill in order details
			foreach (var row in orderDetails.Rows)
			{
				RequestRatePage.SelectCurrencyPair(row["currency"]);
				RequestRatePage.SelectButton(row["action"]);
				RequestRatePage.FillInAmount(row["amount"]);
				RequestRatePage.SelectButton(row["type"]);
				RequestRatePage.Validate().ValidateRequestSummarySW(row["currency"], row["action"], row["amount"], row["type"]);
			}

			//Request Rate
			RequestRatePage.RequestRate();

            scenarioContext.Add("OrderNumber", RequestRatePage.GetOrderId(TomData.CustomerName.FWCustomerGMS));
            RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, "PENDING");
        }

        [When(@"I open the FX SW order from the Requests tab")]
        public void WhenIOpenTheFXSWOrderFromTheRequestsTab()
        {
            TreasuryPage.OpenRequestDetails(scenarioContext["OrderNumber"].ToString()?? string.Empty);
        }

        [When(@"I select ""(.*)"" ""(.*)"" as SP Value Date")]
		public void WhenISelectAsSPValueDate(string date, string plus)
		{
            RequestRatePage.SelectButton(plus);
			RequestRatePage.Validate().ValidateRequestSummaryDate(date, plus);
		}

		[When(@"I select ""(.*)"" ""(.*)"" as FW Value Date")]
		public void WhenISelectAsFWValueDate(string date, string plus)
		{
			RequestRatePage.SelectButton(plus);
			RequestRatePage.Validate().ValidateRequestSummaryDate(date, plus);
		}

		[When(@"I select calendar date as FW Value Date")]
		public void WhenISelectCalendarDateAsFWValueDate()
		{
            RequestRatePage.SelectFWCalendarDateSW(2);
            RequestRatePage.Validate().ValidateRequestSummaryFWDate();
		}

		[When(@"I select calendar date as SP Value Date")]
		public void WhenISelectCalendarDateAsSPValueDate()
		{
			RequestRatePage.SelectSPCalendarDate(2);
            RequestRatePage.WaitForLoadingMessage();
			RequestRatePage.Validate().ValidateRequestSummarySPDate();
		}

        [When(@"I select SP Value Date after FW Value Date")]
        public void WhenISelectSPValueDateAfterFWValueDate()
		{
            RequestRatePage.SelectFWCalendarDateSW(1);
            RequestRatePage.WaitForLoadingMessage();
            RequestRatePage.Validate().ValidateRequestSummaryFWDate();
            RequestRatePage.SelectSPCalendarDate(5);
            RequestRatePage.WaitForLoadingMessage();
            RequestRatePage.Validate().ValidateRequestSummarySPDate();
        }

		[Then(@"default SP Value Date will appear as ""(.*)""")]
		public void ThenDefaultSPValueDateWillAppearAs(string period)
		{
			RequestRatePage.Validate().ValidateDefaultDate(period);
		}

		[Then(@"default FW Value Date will appear as ""(.*)""")]
		public void ThenDefaultFWValueDateWillAppearAs(string period)
		{
			RequestRatePage.Validate().ValidateDefaultDate(period);
		}

		[Then(@"a popup is displayed “Forward value date should be greater than spot value date\.”")]
		public void ThenAPopupIsDisplayedForwardValueDateShouldBeGreaterThanSpotValueDate_()
		{
			RequestRatePage.SwitchToPopup();
			RequestRatePage.Validate().ValidateVolkerRule("Forward value date should be greater than spot value date.");
			RequestRatePage.CloseVolkerRule();
			RequestRatePage.SwitchToMainFrame();
		}

		[Then(@"I cannot request the rate")]
		public void ThenICannotRequestTheRate()
		{
            RequestRatePage.Validate().ValidateRequestDisabled();
		}

		[When(@"the SW order is displayed in Today’s Requests with the status ""(.*)"" for ""(.*)"" user type")]
		public void WhenTheSWOrderIsDisplayedInTodaySRequestsWithTheStatusForUserType(string status, string userType)
		{
			// Logout
			LoginPage.ClickLogoutButton();

			//Login
			LoginPage.FillUsername(TomData.Users[userType].Username);
			LoginPage.FillPassword(TomData.Users[userType].Password);
			LoginPage.ClickLoginButton();

			//Select FX FW product
			RequestRatePage.SelectSWProduct();
			RequestRatePage.Validate().ValidateCorrectProductSelected("Swap");

			//Validate thaat the order has the correct status
			RequestRatePage.Validate().ValidateRequestStatusById(scenarioContext["OrderNumber"].ToString()?? string.Empty, status);
		}

        [When(@"I fill in booking details validate Customer FW Rate for FX SW")]
        public void WhenIFillInBookingDetailsValidateCustomerFWRateForFXSW(Table bookDetails)
        {
            foreach (var row in bookDetails.Rows)
            {
                RequestRatePage.OpenRequestDetailsById(scenarioContext["OrderNumber"].ToString()?? string.Empty);
                RequestRatePage.TypeCustomerSWPoint(row["CustomerSWPoint"]);

                //Validate FW Rate
                RequestRatePage.Validate().ValidateCustomerFWRate(row["CustomerFWRate"]);
            }
        }

        [Then(@"the SW request summary is filled in with the copied data")]
        public void ThenTheSWRequestSummaryIsFilledInWithTheCopiedData()
        {
            RequestRatePage.Validate().ValidateRequestSummaryCustomer(TomData.CustomerName.FWCustomerGMS);
            RequestRatePage.Validate().ValidateRequestSummarySW("AUTTST", "Buy", "150", "TST");
            RequestRatePage.Validate().ValidateRequestSummaryFWDate();
            RequestRatePage.Validate().ValidateRequestSummarySPDate();
        }
    }
}
