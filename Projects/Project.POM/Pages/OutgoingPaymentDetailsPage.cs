using System.IO;
using System.Threading;
using Automation.Common;
using Project.POM.Selectors;
using Project.POM.Validators;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Project.POM.Pages
{
    class OutgoingPaymentDetailsPage: Page<OutgoingPaymentDetailsSelectors>
    {
        public void SetDebitAmount(string amount)
        {
            Map.DebitAmount.Wait.IsEnabled();
            Map.DebitAmount.Click();
            Map.DebitAmount.SendKeysDefault(amount);
        }

        public void SelectCreditAccountNo(string account)
        {
            Map.CreditAccountNoDropdown.Wait.IsClickable();
            Map.CreditAccountNoDropdown.Wait.IsClickable();
            Map.CreditAccountNoDropdown.Click();
            Map.CreditAccountNoSearchBox.Wait.IsClickable();
            Map.CreditAccountNoSearchBox.SendKeysDefault(account);
            Map.CreditAccountNoSearchBox.SendKeysDefault("\n");
        }

        public void FillDebitAccountNo(string accountNo)
        {
            Map.DebitAccountNoField.Wait.IsEnabled();
            Map.DebitAccountNoField.Click();
            Map.DebitAccountNoField.SendKeys(accountNo);
        }

        public void FillCreditAccountNo(string accountNo)
        {
            Map.CreditAccountNoField.Wait.IsEnabled();
            Map.CreditAccountNoField.Click();
            Map.CreditAccountNoField.SendKeys(accountNo);
        }

        public void FillBeneficiaryName(string name, string paymentType)
        {
            switch (paymentType)
            {
                case Constants.INTERNATIONAL:
                    Map.OTBeneficiaryName.Wait.IsEnabled();
                    Map.OTBeneficiaryName.Click();
                    Map.OTBeneficiaryName.SendKeys(name);
                    break;
                case Constants.SEPA:
                    Map.ACCTBeneficiaryName.Wait.IsEnabled();
                    Map.ACCTBeneficiaryName.Click();
                    Map.ACCTBeneficiaryName.SendKeys(name);
                    break;
                case Constants.INTERNAL:
                    break;
            }
        }

        public void FillBeneficiaryAccountNo(string account)
        {
            Map.BeneficiaryAccountNo.Wait.IsEnabled();
            Map.BeneficiaryAccountNo.Click();
            Map.BeneficiaryAccountNo.SendKeys(account);
        }

        public void FillBeneficiaryBank(string bank)
        {
            Map.BeneficiaryBank.Wait.IsEnabled();
            CommonPageActions.ScrollToElement2(Map.BeneficiaryBank);
            Map.BeneficiaryBank.Click();
            Map.BeneficiaryBank.SendKeysDefault(bank);
        }

        public void FillPaymentDetail(string detail)
        {
            Map.PaymentDetail.Wait.IsEnabled();
            Map.PaymentDetail.Wait.IsClickable();
            Map.PaymentDetail.SendKeysDefault(detail);
        }

        public void SelectChargeCode(string chargeCode)
        {
            CommonPageActions.ScrollToElement2(Map.ChargeCodeDropdown);
            Map.ChargeCodeDropdown.Wait.IsClickable();
            Map.ChargeCodeDropdown.Click();
            Map.ChargeCodeSearchBox.Wait.IsClickable();
            Map.ChargeCodeSearchBox.SendKeysDefault(chargeCode);
            Map.ChargeCodeSearchBox.SendKeysDefault("\n");
        }

        public void SelectCurrency(string currency)
        {
            Map.CurrencyDropdown.Wait.IsClickable();
            Map.CurrencyDropdown.Click();
            Map.CurrencySearchBox.Wait.IsClickable();
            Map.CurrencySearchBox.SendKeysDefault(currency);
            Map.CurrencySearchBox.SendKeysDefault("\n");
        }

        public void Approve()
        {
            this.Map.SuccessNotification.Wait.IsNotVisible();
            this.Map.ApproveButton.Wait.IsClickable();
            this.Map.ApproveButton.Click();
        }

        public void ApproveTDD()
        {
            CommonPageActions.MoveToElement(this.Map.ApproveTDDIBButton);
            this.Map.ApproveTDDIBButton.Wait.IsClickable();
            this.Map.ApproveTDDIBButton.Click();
        }

        public void RejectTDD()
        {
            CommonPageActions.MoveToElement(this.Map.RejectTDDIBButton);
            this.Map.RejectTDDIBButton.Wait.IsClickable();
            this.Map.RejectTDDIBButton.Click();
        }

        public void ApproveIB()
        {
            CommonPageActions.MoveToElement(this.Map.ApproveTDDIBButton);
            this.Map.ApproveTDDIBButton.Wait.IsClickable();
            this.Map.ApproveTDDIBButton.Click();
        }

        public void RejectIB()
        {
            this.Map.RejectTDDIBButton.Wait.IsClickable();
            this.Map.RejectTDDIBButton.Click();
        }

        public void ManuallyReject(string comment)
        {
            this.Map.ManuallyRejectButton.Wait.IsClickable();
            this.Map.ManuallyRejectButton.Click();
            this.Map.ManuallyRejectPopup.Wait.IsVisible();
            this.Map.ManuallyRejectTextarea.Wait.IsClickable();
            this.Map.ManuallyRejectTextarea.SendKeys(comment);
            this.Map.ManuallyRejectYesButton.Click();
        }

        public void ManuallyApprove(string comment)
        {
            this.Map.ManuallyApproveButton.Wait.IsClickable();
            this.Map.ManuallyApproveButton.Click();
            this.Map.ManuallyRejectPopup.Wait.IsVisible();
            this.Map.ManuallyRejectTextarea.Wait.IsClickable();
            this.Map.ManuallyRejectTextarea.SendKeys(comment);
            this.Map.ManuallyRejectYesButton.Click();
        }

        public void Return(string comment)
        {
            this.Map.RejectButton.Wait.IsClickable();
            this.Map.RejectButton.Click();
            this.Map.ManuallyRejectPopup.Wait.IsVisible();
            this.Map.ManuallyRejectTextarea.Wait.IsClickable();
            this.Map.ManuallyRejectTextarea.SendKeys(comment);
            this.Map.ManuallyRejectYesButton.Click();
        }

        public void ConfirmApproval()
        {
            this.Map.ApproveConfirmationYesButton.Wait.IsClickable();
            this.Map.ApproveConfirmationYesButton.Click();
            Thread.Sleep(2000);
        }

        public void SetAuthorizerAmount(string amount)
        {
            Map.AuthorizerAmount.Wait.IsEnabled();
            Map.AuthorizerAmount.Click();
            Map.AuthorizerAmount.SendKeysDefault(amount);
        }

        public void SelectACCTPaymentType()
        {
            this.Map.ACCTPaymentTypeButton.Wait.IsClickable();
            this.Map.ACCTPaymentTypeButton.Click();
        }

        public void SelectACPaymentType() {
            this.Map.ACPaymentTypeButton.Wait.IsClickable();
            this.Map.ACPaymentTypeButton.Click();
        }

        public void OpenAttachementsTab()
        {
            this.Map.AttachementsTab.Wait.IsClickable();
            this.Map.AttachementsTab.Click();
            Map.LoadingIcon.Wait.IsNotVisible();
        }

        public void ClickOnUploadButton()
        {
            Map.UploadButton.Wait.IsClickable();
            Map.UploadButton.Click();
        }

        public void ClickOnUploadDocumentButton()
        {
            Map.UploadDocumentButton.Wait.IsClickable();
            Map.UploadDocumentButton.Click();
            Map.LoadingIcon.Wait.IsNotVisible();
        }

        public void SelectDocumentType(string docType)
        {
            SelectElement dropdown = new SelectElement(Map.DocumentTypeDropdown.Element);
            dropdown.SelectByText(docType);
        }

        public void SelectFileToUploadInPopup()
        {
            var dllDir = Path.GetDirectoryName(typeof(OutgoingDashboardPage).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");            
            string initialPath = Path.Combine(dllDir, "../../../Data/TestDocument.pdf");

            string fileToUpload = Path.GetFullPath(initialPath);

            Map.FileBrowser.SendKeysDefault(fileToUpload);
            Map.FileStatusArea.Wait.IsClickable();
            Map.FileStatusArea.Wait.HasText("TestDocument.pdf Upload complete");
        }
    }
}
