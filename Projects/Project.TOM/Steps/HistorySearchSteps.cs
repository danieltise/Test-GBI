using Project.Tom.Pages;
using TechTalk.SpecFlow;

namespace Project.Tom.Steps
{
    [Binding]
    class HistorySearchSteps
    {
        private LoginPage LoginPage = new LoginPage();
        private HistoryPage HistoryPage = new HistoryPage();

        [Given(@"I am logged into TOM as a ""(.*)""")]
        public void GivenIAmLoggedIntoTOMAsA(string userType)
        {
            LoginPage.FillUsername(TomData.Users[userType].Username);
            LoginPage.FillPassword(TomData.Users[userType].Password);
            LoginPage.ClickLoginButton();
        }

        [Given(@"I open the History page from the menu")]
        public void GivenIOpenTheHistoryPageFromTheMenu()
        {
            //select the History menu item
            HistoryPage.SelectHistoryMenuItem();
        }

        [Given(@"I search for orders with ""(.*)"" Product type and ""(.*)"" User Type")]
        public void GivenISearchForOrdersWithProductType(string productType, string userType)
        {
            //search using the Product Type filter
            HistoryPage.SelectHistoryProductType(productType, userType);
            HistoryPage.HistorySearch();

        }

        [Then(@"the search results display only ""(.*)"" orders")]
        public void ThenTheSearchResultsDisplayOnlyOrders(string productType)
        {
            HistoryPage.Validate().ValidateSearchResultsByProductType(productType);
        }


    }
}
