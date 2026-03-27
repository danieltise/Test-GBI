using TechTalk.SpecFlow;
using Project.Deal.Pages;

namespace Project.Deal.Steps
{
    [Binding]
    public class BookUtilizationRequestSteps
    {
        private FODashboardPage FODashboardPage = new FODashboardPage();
        private BODashboardPage BODashboardPage = new BODashboardPage();

        [Given(@"I press Mark as booked")]
        [When(@"I press Mark as booked")]
        public void GivenIPressMarkAsBooked()
        {
            BODashboardPage.MarkAsBooked();
        }

        [Given(@"I fill in the T24 ID as '(.*)'")]
        public void GivenIFillInTheT24IDAs(string t24id)
        {
            BODashboardPage.FillT24Id(t24id);
        }

        [When(@"I leave the T24 ID empty")]
        public void WhenILeaveTheT24IDEmpty()
        {
            BODashboardPage.EmptyT24Id();
        }

        [When(@"I Confirm Booking")]
        public void WhenIConfirmBooking()
        {
            BODashboardPage.ConfirmBooking();
        }

        [Then(@"Confirm Booking is not active")]
        public void ThenConfirmBookingIsNotActive()
        {
            BODashboardPage.Validate().ValidateConfirmBookingButtonIsDisabled();
        }

        [Then(@"Mark as booked is not available")]
        public void ThenMarkAsBookedIsNotAvailable()
        {
            BODashboardPage.Validate().ValidateMarkAsBookedButtonIsNotVisible();
        }
    }
}