using Automation.Common;
using OpenQA.Selenium;

namespace Project.POM.Selectors
{
    public class OutgoingPaymentDetailsSelectors
    {
        public SingleElementSelector T24ID
        {
            get { return new SingleElementSelector(By.CssSelector("span[id=T24ID_Expression]")); }
        }

        public SingleElementSelector PaymentStatusLabel
        {
            get { return new SingleElementSelector(By.CssSelector("span[id=StatusExpression]")); }
        }
        public SingleElementSelector ApproveButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[id=ApproveButton] button")); }
        }

        public SingleElementSelector ApproveTDDIBButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[id=ApproveTDDFraudGBIDirectButton] button")); }
        }

        public SingleElementSelector RejectButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[class*=reject]")); }
        }

        public SingleElementSelector RejectTDDIBButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[id=RejectTDDGBIDirectButton] button")); }
        }

        public SingleElementSelector ApproveConfirmationYesButton
        {
            get { return new SingleElementSelector(By.CssSelector("button > div[id*=AcceptButton]")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector SuccessNotification
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*='feedback-message feedback-message-success feedback-message-autoclose']")); }
        }

        public SingleElementSelector NoTRalertsSpan
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TRAlerts'] > div :nth-child(2) > span")); }
        }

        public SingleElementSelector NoTDDalertsSpan
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TDDAlerts'] > div :nth-child(2) > span")); }
        }

        public SingleElementSelector TRAlertDetails
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TRAlerts'] div[class='alert-details']")); }
        }

        public SingleElementSelector TDDAlertDetails
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TDDAlerts'] div[class='alert-details']")); }
        }

        public SingleElementSelector AddCommentContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='AddCommentContainer']")); }
        }

        public SingleElementSelector AddCommentTextArea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='TextArea_CommentText']")); }
        }

        public SingleElementSelector SaveCommentButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[data-block='PaymentsFlow.NewCommentWB'] button[id*='SaveButton']")); }
        }

        public SingleElementSelector CommentContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='RegularCommentContainer']")); }
        }

        public SingleElementSelector DebitAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=Input_DebitAmount]")); }
        }

        public SingleElementSelector CreditAccountNoDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=CreditAccountSearchContainer]")); }
        }

        public SingleElementSelector CreditAccountNoSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*=vscomp-dropbox-wrapper].focused input")); }
        }

        public SingleElementSelector CreditAccountNoField
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=CreditAccountNumber]")); }
        }

        public SingleElementSelector DebitAccountNoField
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=DebitAccountNumber]")); }
        }

        public SingleElementSelector OTBeneficiaryName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Input_BeneficiaryName2] textarea")); }
        }

        public SingleElementSelector ACCTBeneficiaryName
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=Input_BeneficiaryName]")); }
        }

        public SingleElementSelector BeneficiaryAccountNo
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=BenAccountNo]")); }
        }

        public SingleElementSelector BeneficiaryBank
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=_BeneficiaryBank] textarea")); }
        }

        public SingleElementSelector PaymentDetail
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*=TextArea_PaymentDetails]")); }
        }

        public SingleElementSelector ChargeCodeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=ChargeCodeDropdown]")); }
        }

        public SingleElementSelector ChargeCodeSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*=vscomp-dropbox-wrapper].focused input")); }
        }

        public SingleElementSelector CurrencyDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=CreditCurrencyDropdown]")); }
        }

        public SingleElementSelector CurrencySearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*=vscomp-dropbox-wrapper].focused input")); }
        }

        public SingleElementSelector AuthorizerAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=Input_AuthorizerAmount]")); }
        }
        
        public SingleElementSelector ACCTPaymentTypeButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=SEPAButtonGroupItem]")); }
        }

        public SingleElementSelector ACPaymentTypeButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=AccountToAccountButtonGroupItem]")); }
        }

        public SingleElementSelector ManuallyRejectButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[class*=manually-reject-outgoing]")); }
        }

        public SingleElementSelector ManuallyApproveButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[class*=manually-approve-outgoing]")); }
        }

        public SingleElementSelector ManuallyRejectPopup
        {
            get { return new SingleElementSelector(By.CssSelector("div[class=popup-content]")); }
        }
        
        public SingleElementSelector ManuallyRejectTextarea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*=TextArea_MandatoryComment]")); }
        }
        
        public SingleElementSelector ManuallyRejectYesButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=AcceptButtonText]")); }
        }

        public SingleElementSelector AttachementsTab
        {
            get { return new SingleElementSelector(By.CssSelector("[id=AttachmentsTab] button")); }
        }

        public SingleElementSelector LoadingIcon
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=b36-b4-b1-Content]")); }
        }

        public SingleElementSelector UploadButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=UploadButton]")); }
        }

        public SingleElementSelector UploadDocumentButton
        {
            get { return new SingleElementSelector(By.CssSelector("button[id*=UploadDocumentButton]")); }
        }

        public SingleElementSelector DocumentTypeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("select[id*=DocumentTypeDropdown]")); }
        }

        public SingleElementSelector FileBrowser
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=filepond--browser]")); }
        }
        public SingleElementSelector FileStatusArea
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=filepond--assistant]")); }
        }
    }
}