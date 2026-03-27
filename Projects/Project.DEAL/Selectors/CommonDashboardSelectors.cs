using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class CommonDashboardSelectors
    {
        public SingleElementSelector DetailScreenCUFNo
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='CUF No'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailScreenCustomerName
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Customer/Applicant'] /following-sibling::*")); }
        }

        public SingleElementSelector DetailScreenNationality
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='MIS Risk Nationality'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailScreenResidence
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Residence'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailScreenIndustry
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Industry'] /following-sibling::*")); }
        }

        public SingleElementSelector DetailsScreenLiabilityCustomer
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Liability Customer'] /following-sibling::*")); }
        }

        public SingleElementSelector DetailsScreenLoanAmount
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Amount'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailsScreenLoanCurrency
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Currency'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailsScreenTenor
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Tenor'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailsScreenLineCode
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Line Code'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenTypeOfProduct
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Type of Product'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailsScreenReceiver
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Receiver'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenFormOfDocumentaryCredit
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Form of Documentary Credit'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenSupplier
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Supplier/Beneficiary'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenSpecialCollateral
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='PLEDGE ON GOODS']")); }
        }

        public SingleElementSelector DetailsScreenTransactionCompletes
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='WithOrWithoutPaymentInstruction']")); }
        }

        public SingleElementSelector DetailsScreenAgreementAvailable
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Agreement available'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailsScreenRegistryCode
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='RegistryCode'] > span.MarginLeft10")); }
        }

        public SingleElementSelector DetailsScreenAgreementExplanation
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Explanation'] /following-sibling::* /*[1]")); }
        }

        public SingleElementSelector DetailScreenBeneficiaryName
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContent_wtCustomerName']")); }
        }

        public SingleElementSelector DetailsScreenAvailableWith
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Available With'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenPlaceOfExpiry
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Place of Expiry text'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenProfitCustomer
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Profit Customer'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenApplicant
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Applicant'] /following-sibling::* ")); }
        }

        public SingleElementSelector DetailsScreenIssuingBank
        {
            get { return new SingleElementSelector(By.XPath("//div[text()='Issuing Bank'] /following-sibling::* ")); }
        }
    }
}
