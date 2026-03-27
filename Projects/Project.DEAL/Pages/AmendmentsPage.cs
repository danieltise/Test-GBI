using Automation.Common;
using Project.Deal.Selectors;
using Project.Deal.Validators;

namespace Project.Deal.Pages
{
    public class AmendmentsPage : Page<AmendmentsSelectors, AmendmentsValidator>
    {
        public int GetIndexOfRequest(string cufNumber)
        {
            int indexOfRequest = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == cufNumber;
            });

            return ++indexOfRequest;
        }

        public void WaitForLoadingMessage()
        {
            bool isLoadingMessageEnabled = false;
            int attempts = 0;
            while (isLoadingMessageEnabled == false && attempts <= 20)
            {
                Thread.Sleep(100);
                attempts++;
                if (this.Map.LoadingMessageOnDashboard.GetAttribute("style").Contains("block"))
                {
                    isLoadingMessageEnabled = true;
                    this.Map.LoadingMessageOnDashboard.Wait.AttributeHasValue("style", "none");
                }
            }
        }

        public void OpenAmendmentsMenuItem()
        {
            this.Map.UtilizationsMenuItem.Click();
            this.Map.AmendmentsMenuItem.Click();
        }

        public void SwitchToPopup()
        {
            this.Map.IFrame.Wait.IsVisible();
            Driver.Browser.SwitchTo().Frame(this.Map.IFrame.Element);
        }

        public void SwitchToMainFrame()
        {
            Driver.Browser.SwitchTo().DefaultContent();
        }

        public void FillCustomer(string customerName)
        {
            this.Map.CustomerInput.SendKeysDefault(customerName);
            Thread.Sleep(2000);
            this.Map.CustomerInput.SendKeysDefault("\n");
        }

        public void ClearCustomerNo()
        {
            this.Map.CustomerInput.Clear();
            WaitForLoadingMessage();
        }

        public void FillCUFNo(string CUFno)
        {
            this.Map.CUFInput.Wait.IsClickable();
            this.Map.CUFInput.Click();
            WaitForLoadingMessage();
            this.Map.CUFInput.SendKeys(CUFno);
        }

        public void ClickSearchButton()
        {
            this.Map.SearchButton.Wait.IsClickable();
            this.Map.SearchButton.Click();
        }

        public void ClickAmendButton()
        {
            int indexOfRequest = GetIndexOfRequest(Constants.CUF_NUMBER);
            this.Map.AmendButton.Format(indexOfRequest).Wait.IsClickable();
            this.Map.AmendButton.Format(indexOfRequest).Click();
        }

        public void ClickConfirmAmendmnet()
        {
            this.Map.ConfirmAmendButton.Wait.IsClickable();
            this.Map.ConfirmAmendButton.Click();
        }

        public void OpenDashboard()
        {
            this.Map.UtilizationsMenuItem.Wait.IsClickable();
            this.Map.UtilizationsMenuItem.Click();
            this.Map.DashboardMenuItem.Wait.IsClickable();
            this.Map.DashboardMenuItem.Click();
        }

        public void SelectAmendmendType(string amendmentType)
        {
            this.Map.AmendmentTypeField.Format(amendmentType).Wait.IsClickable();
            this.Map.AmendmentTypeField.Format(amendmentType).Click();
            Thread.Sleep(200);
        }

        public void ClickSubmitButton()
        {
            this.Map.SubmitButton.Wait.IsClickable();
            this.Map.SubmitButton.Click();
        }
    }
}
