using Automation.Common;
using Project.Deal.Selectors;
using NUnit.Framework.Legacy;

namespace Project.Deal.Validators
{
    public class CommonDashboardValidator : Validator<CommonDashboardSelectors>
    {
        public void ValidateSelectedRequestHasCorrectCommonDetails()
        {
            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.DetailScreenCUFNo.Assert.HasText(Constants.CUF_NUMBER),
                    "Wrong CUF Number. Expected: {0}, Actual: {1}",
                    Constants.CUF_NUMBER, this.Map.DetailScreenCUFNo.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailScreenResidence.Assert.HasText(Constants.DETAILS_RESIDENCE),
                    "Wrong Residance. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_RESIDENCE, this.Map.DetailScreenResidence.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailScreenNationality.Assert.HasText(Constants.DETAILS_NATIONALITY),
                    "Wrong Nationality. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_NATIONALITY, this.Map.DetailScreenNationality.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailScreenIndustry.Assert.HasText(Constants.DETAILS_INDUSTRY),
                    "Wrong Industry. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_INDUSTRY, this.Map.DetailScreenIndustry.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenLiabilityCustomer.Assert.HasText(Constants.DETAILS_LIABILITY_CUSTOMER),
                    "Wrong Liability Customer. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_LIABILITY_CUSTOMER, this.Map.DetailsScreenLiabilityCustomer.Text);

                CommonPageActions.ScrollToElement(Map.DetailsScreenLoanAmount);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenLoanAmount.Assert.HasText(Constants.DETAILS_AMOUNT),
                    "Wrong Amount. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_AMOUNT, this.Map.DetailsScreenLoanAmount.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenLoanCurrency.Assert.HasText(Constants.CURRENCY),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.CURRENCY, this.Map.DetailsScreenLoanCurrency.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenSpecialCollateral.Assert.HasText(Constants.DETAILS_SPECIAL_COLLATERAL),
                    "Wrong Special Collateral. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_SPECIAL_COLLATERAL, this.Map.DetailsScreenSpecialCollateral.Text);
            });
        }

        public void ValidateSelectedRequestHasCorrectCommonCashNonCashDetails()
        {
            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.DetailScreenCustomerName.Assert.HasText(Constants.CUSTOMER_REFERENCE + " - " + Constants.CUSTOMER_NAME),
                    "Wrong Customer referance and name. Expected: {0}, Actual: {1}",
                    Constants.CUSTOMER_REFERENCE + " - " + Constants.CUSTOMER_NAME, this.Map.DetailScreenCustomerName.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenAgreementAvailable.Assert.HasText(Constants.DETAILS_AGREEMENT_AVAILABLE),
                    "Wrong Agreement Available. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_AGREEMENT_AVAILABLE, this.Map.DetailsScreenAgreementAvailable.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenRegistryCode.Assert.HasText(Constants.DETAILS_REGISTRY_CODE),
                    "Wrong Registry Code. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_REGISTRY_CODE, this.Map.DetailsScreenRegistryCode.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenAgreementExplanation.Assert.HasText(Constants.DETAILS_AGREEMENT_EXPLANATION),
                    "Wrong Agreement Explanation. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_AGREEMENT_EXPLANATION, this.Map.DetailsScreenAgreementExplanation.Text);
            });
        }

        public void ValidateSelectedRequestHasCorrectCashDetails()
        {
            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenTypeOfProduct.Assert.HasText(Constants.DETAILS_CASH_TYPE_OF_LOAN),
                    "Wrong Type of Loan. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_CASH_TYPE_OF_LOAN, this.Map.DetailsScreenTypeOfProduct.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenLineCode.Assert.HasText(Constants.DETAILS_CASH_LINE_CODE),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_CASH_LINE_CODE, this.Map.DetailsScreenLineCode.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenTenor.Assert.HasText(Constants.DETAILS_TENOR),
                    "Wrong Tenor. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_TENOR, this.Map.DetailsScreenTenor.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenTransactionCompletes.Assert.HasText(Constants.DETAILS_TRANSACTION_COMPLETES),
                    "Wrong Transaction Completes. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_TRANSACTION_COMPLETES, this.Map.DetailsScreenTransactionCompletes.Text);
            });
        }

        public void ValidateSelectedRequestHasCorrectNonCashDetails()
        {
            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenTypeOfProduct.Assert.HasText(Constants.DETAILS_NONCASH_TYPE_OF_LOAN),
                    "Wrong Type of Loan. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_NONCASH_TYPE_OF_LOAN, this.Map.DetailsScreenTypeOfProduct.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenLineCode.Assert.HasText(Constants.DETAILS_NONCASH_LINE_CODE),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_NONCASH_LINE_CODE, this.Map.DetailsScreenLineCode.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenReceiver.Assert.HasText(Constants.DETAILS_RECEIVER),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_RECEIVER, this.Map.DetailsScreenReceiver.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenFormOfDocumentaryCredit.Assert.HasText(Constants.DETAILS_FORM_OF_DOCUMENTARY_CREDIT),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_FORM_OF_DOCUMENTARY_CREDIT, this.Map.DetailsScreenFormOfDocumentaryCredit.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenSupplier.Assert.HasText(Constants.DETAILS_SUPPLIER),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_SUPPLIER, this.Map.DetailsScreenSupplier.Text);
            });
        }

        public void ValidateSelectedRequestHasCorrectTradeFinanceDetails()
        {
            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.DetailScreenBeneficiaryName.Assert.HasText(Constants.CUSTOMER_REFERENCE + " - " + Constants.CUSTOMER_NAME),
                    "Wrong Customer referance and name. Expected: {0}, Actual: {1}",
                    Constants.CUSTOMER_REFERENCE + " - " + Constants.CUSTOMER_NAME, this.Map.DetailScreenBeneficiaryName.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenProfitCustomer.Assert.HasText(Constants.DETAILS_PROFIT_CUSTOMER),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_PROFIT_CUSTOMER, this.Map.DetailsScreenProfitCustomer.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenTypeOfProduct.Assert.HasText(Constants.DETAILS_TRADEFINANCE_TYPE_OF_LOAN),
                    "Wrong Type of Loan. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_TRADEFINANCE_TYPE_OF_LOAN, this.Map.DetailsScreenTypeOfProduct.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenPlaceOfExpiry.Assert.HasText(Constants.DETAILS_PLACE_OF_EXPIRY),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_PLACE_OF_EXPIRY, this.Map.DetailsScreenPlaceOfExpiry.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenIssuingBank.Assert.HasText(Constants.DETAILS_ISSUING_BANK),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_ISSUING_BANK, this.Map.DetailsScreenIssuingBank.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenApplicant.Assert.HasText(Constants.DETAILS_APPLICANT),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_APPLICANT, this.Map.DetailsScreenApplicant.Text);

                ClassicAssert.IsTrue(
                    this.Map.DetailsScreenAvailableWith.Assert.HasText(Constants.DETAILS_AVAILABLE_WITH),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_AVAILABLE_WITH, this.Map.DetailsScreenAvailableWith.Text);
            });
        }
    }
}