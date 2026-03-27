using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class OutgoingDashboardSelectors
    {
        public SingleElementSelector OutgoingTab
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=OutgoingTabTitle]")); }
        }

        public SingleElementSelector CreateButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=CreateRequest]")); }
        }

        public SingleElementSelector AccountNumberInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=AccountSearchInput]")); }
        }

        public SingleElementSelector CustomerInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=CustomerInput]")); }
        }

        public SingleElementSelector AdditionalInformationInput
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*=AdditionalInformation]")); }
        }

        public SingleElementSelector NumberOfTransactionsInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=NumberOfPayments]")); }
        }

        public SingleElementSelector SendToPSButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=PSButton]")); }
        }

        public SingleElementSelector SendToCSButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=CSButton]")); }
        }

        public SingleElementSelector SendToTCFMOButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=TCFMOButton]")); }
        }

        public SingleElementSelector CancelButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=CancelButton]")); }
        }

        public SingleElementSelector ConfirmationButtonYes
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=AcceptButtonText]")); }
        }

        public SingleElementSelector ConfirmationButtonNo
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=CancelButtonText]")); }
        }

        public SingleElementSelector LogoutButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[title='Logout']")); }
        }

        public SingleElementSelector LogoutScreeenLogin
        {
            get { return new SingleElementSelector(By.CssSelector("[id=Column1] > div > div > div:nth-child(4) > a > span")); }
        }

        public SingleElementSelector AllPendingTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAllPending']")); }
        }        

        public SingleElementSelector AllOutgoingsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='ButtonGroupItemAllOutgoings']")); }
        }

        public SingleElementSelector InputQueueTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='OutgoingButtonGroupItemInputQueue']")); }
        }

        public SingleElementSelector AuthorizeQueueTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='OutgoingButtonGroupItemAuthorizeQueue']")); }
        }

        public SingleElementSelector RequestsTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='OutgoingButtonGroupItemRequests']")); }
        }

        public SingleElementSelector PomIdinGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(2)")); }
        }

        public SingleElementSelector T24IdinGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(3)")); }
        }

        public SingleElementSelector PaymentStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr:nth-child({0}) > td:nth-child(10)")); }
        }

        public SingleElementSelector PaymentStatusInGridMultiple
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=OutgoingPaymentsList] > div[id*=PaymentRequestContainer]:nth-child({0}) > div > div > div > table > tbody > tr > td:nth-child(10)")); }
        }

        public SingleElementSelector PaymentStatusLabel
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=Status]")); }
        }

        public SingleElementSelector BrowseFileButton
        {
            get { return new SingleElementSelector(By.CssSelector("span[class*=filepond--label-action]")); }
        }

        public SingleElementSelector FileBrowser
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=filepond--browser]")); }
        }

        public SingleElementSelector HiddenUploadButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=HiddenUpload]")); }
        }

        public SingleElementSelector FileStatusArea
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=filepond--assistant]")); }
        }

        public SingleElementSelector SearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*='OutgoingSearchButton']")); }
        }

        public SingleElementSelector ExportToExcelButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id='ExportToExcel']")); }
        }

        public MultipleElementSelector<SingleElementSelector> PomIdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr > td:nth-child(2)")); }
        }

        public MultipleElementSelector<SingleElementSelector> GroupIdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr > td:nth-child(1)")); }
        }

        public MultipleElementSelector<SingleElementSelector> StatusList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("table[id*=OutgoingPaymentsTable] > tbody > tr > td:nth-child(10)")); }
        }

        public SingleElementSelector OutgoingPaymentsGrid
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*=OutgoingPaymentsTable]")); }
        }
    }
}