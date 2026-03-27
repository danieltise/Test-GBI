using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;
using OpenQA.Selenium;
using System.IO;
using System.Threading;
using System.Windows.Input;

namespace Project.POM.Pages
{
    public class OutgoingDashboardPage : Page<OutgoingDashboardSelectors, OutgoingDashboardValidator>
    {
        public void OpenOutgoingTab()
        {
            Map.OutgoingTab.Wait.IsClickable();
            Map.OutgoingTab.Click();
        }

        public void OpenInputQueueTab()
        {
            Map.InputQueueTabInDashboard.Wait.IsClickable();
            Map.InputQueueTabInDashboard.Click();
        }

        public void OpenAuthorizeQueueTab()
        {
            Map.AuthorizeQueueTabInDashboard.Wait.IsClickable();
            Map.AuthorizeQueueTabInDashboard.Click();
        }

        public void OpenAllOutgoingsTab()
        {
            Map.AllOutgoingsTabInDashboard.Wait.IsVisible();
            Map.AllOutgoingsTabInDashboard.Wait.IsClickable();
            Map.AllOutgoingsTabInDashboard.Click();
        }

        public void OpenRequestsTab()
        {
            Map.RequestsTabInDashboard.Wait.IsClickable();
            Map.RequestsTabInDashboard.Click();
        }

        public void ClickCreateButton()
        {
            Map.CreateButton.Wait.IsClickable();
            Map.CreateButton.Click();
        }

        public void FillAccountNumber(string accountNumber)
        {
            Map.AccountNumberInput.Wait.IsClickable();
            Map.AccountNumberInput.SendKeys(accountNumber);
        }

        public void FillAdditionalInformation(string additionalInfo)
        {
            Map.AdditionalInformationInput.Wait.IsEnabled();
            Map.AdditionalInformationInput.SendKeys(additionalInfo);
        }

        public void FillNumberOfPayments(string numberOfPayments)
        {
            Map.NumberOfTransactionsInput.Wait.IsEnabled();
            Map.NumberOfTransactionsInput.Clear();
            Map.NumberOfTransactionsInput.Wait.IsClickable();
            Map.NumberOfTransactionsInput.Click();
            Map.NumberOfTransactionsInput.SendKeys(numberOfPayments);
        }

        public void ClickSendToPSButton()
        {
            Map.SendToPSButton.Wait.IsClickable();
            Map.SendToPSButton.Click();
        }

        public void ClickSendToCSButton()
        {
            Map.SendToCSButton.Wait.IsClickable();
            Map.SendToCSButton.Click();
        }

        public void ClickSendToTCFMOButton()
        {
            Map.SendToTCFMOButton.Wait.IsClickable();
            Map.SendToTCFMOButton.Click();
        }

        public void ConfirmSendToPS()
        {
            Map.ConfirmationButtonYes.Wait.IsClickable();
            Map.ConfirmationButtonYes.Click();
        }

        public void Logout()
        {
            Driver.Refresh();
            Map.LogoutButton.Wait.IsVisible();
            Map.LogoutButton.Wait.IsClickable();
            Map.LogoutButton.Click();
            Map.LogoutScreeenLogin.Click();
        }

        public void OpenAllPendingTab()
        {
            Map.AllPendingTabInDashboard.Wait.IsClickable();
            Map.AllPendingTabInDashboard.Click();
        }

        public void WaitForPaymentDetails()
        {
            Map.PaymentStatusLabel.Wait.IsVisible();
        }

        public void SelectFileToUpload()
        {
            var dllDir = Path.GetDirectoryName(typeof(OutgoingDashboardPage).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");            
            string initialPath = Path.Combine(dllDir, "../../../Data/TestDocument.pdf");

            string fileToUpload = Path.GetFullPath(initialPath);
       
            Map.FileBrowser.SendKeysDefault(fileToUpload);
            ClickInvisibleUploadButton();
            Map.FileStatusArea.Wait.IsClickable();
            Map.FileStatusArea.Wait.HasText("TestDocument.pdf Upload complete");
        }

        public void ClickInvisibleUploadButton()
        {
            var driver = Driver.Browser ?? throw new InvalidOperationException("Driver.Browser is null.");
                if (driver is not IJavaScriptExecutor executor)
                throw new NotSupportedException("Current WebDriver does not support IJavaScriptExecutor.");
 
            executor.ExecuteScript("document.getElementById('b3-HiddenUpload')?.click();");
        }

        public void ClickSearchButton()
        {
            this.Map.SearchButton.Wait.IsClickable();
            this.Map.SearchButton.Click();
        }

        public void OpenPaymentDetails(string pomID) {

            int indexOfPomID = this.Map.PomIdList.IndexOf((element) =>
            {
                return element.Text == pomID;
            });

            this.Map.PomIdinGrid.Format(++indexOfPomID).Click();
            Thread.Sleep(2000);
        }

        public void OpenAFASPaymentDetails(string groupID)
        {
            Thread.Sleep(500);
            int indexOfGroupID = this.Map.GroupIdList.IndexOf((element) =>
            {
                return element.Text.Contains(groupID);
            });

            this.Map.PomIdinGrid.Format(++indexOfGroupID).Click();
        }

        public void WaitForOutgoingDashboard()
        {
            this.Map.OutgoingPaymentsGrid.Wait.IsVisible();
        }
    }
}
