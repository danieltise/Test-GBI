using Automation.Common;
using Project.Deal.Selectors;
using NUnit.Framework.Legacy;

namespace Project.Deal.Validators
{
    public class AmendmentsValidator : Validator<AmendmentsSelectors>
    {
        public int GetIndexOfRequest(string cufNumber)
        {
            int indexOfRequest = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == cufNumber;
            });

            return ++indexOfRequest;
        }

        public void ValidateSearchButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.SearchButton.Assert.IsDisabled(),
                "Search button is enabled.");
        }

        public void ValidateFeedbackMessage(string message)
        {
            this.Map.FeedbackMessage.Wait.IsVisible();

            ClassicAssert.IsTrue(
                this.Map.FeedbackMessage.Text.Contains(message),
                "Wrong feedback message.{0}", this.Map.FeedbackMessage.Text);
        }

        public void ValidateAmendButtonNotVisibleForCUF(string cufNumber)
        {
            int indexOfRequest = GetIndexOfRequest(cufNumber);
            ClassicAssert.IsTrue(
                this.Map.AmendButton.Format(indexOfRequest).Assert.IsNotVisible(),
                "Amend button is visible.");
        }

        public void ValidateStatusByCUFNo(string cufNumber, string status)
        {
            int indexOfRequest = GetIndexOfRequest(cufNumber);
            ClassicAssert.IsTrue(
                this.Map.StatusInGrid.Format(indexOfRequest).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.StatusInGrid.Format(indexOfRequest).Text);
        }

        public int ValidateRequestDataInResultsGrid(string status)
        {
            int indexOfRequest = GetIndexOfRequest(Constants.CUF_NUMBER);

            ClassicAssert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CustomerNoInGrid.Format(indexOfRequest).Assert.HasText(Constants.CUSTOMER_REFERENCE),
                    "Wrong Customer No. Expected: {0}, Actual: {1}",
                    Constants.CUSTOMER_REFERENCE, this.Map.CustomerNoInGrid.Format(indexOfRequest).Text);

                ClassicAssert.IsTrue(
                    this.Map.AmountInGrid.Format(indexOfRequest).Assert.HasText(Constants.DETAILS_AMOUNT),
                    "Wrong Amount. Expected: {0}, Actual: {1}",
                    Constants.DETAILS_AMOUNT, this.Map.AmountInGrid.Format(indexOfRequest).Text);

                ClassicAssert.IsTrue(
                    this.Map.CCYInGrid.Format(indexOfRequest).Assert.HasText(Constants.CURRENCY),
                    "Wrong CCY. Expected: {0}, Actual: {1}",
                    Constants.CURRENCY, this.Map.CCYInGrid.Format(indexOfRequest).Text);

                ClassicAssert.IsTrue(
                    this.Map.StatusInGrid.Format(indexOfRequest).Assert.HasText(status),
                    "Wrong status. Expected: {0}, Actual: {1}",
                    status, this.Map.StatusInGrid.Format(indexOfRequest).Text);

                ClassicAssert.IsTrue(
                    this.Map.AmendmentReasonInGrid.Format(indexOfRequest).Assert.HasText(Constants.AMENDMENT_REASON_IN_GRID),
                    "Wrong Amendment reason. Expected: {0}, Actual: {1}",
                    Constants.AMENDMENT_REASON_IN_GRID, this.Map.AmendmentReasonInGrid.Format(indexOfRequest).Text);
            });

            return indexOfRequest;
        }

        public void ValidateCashRequestDataInResultsGrid(string status)
        {
            int indexOfRequest = ValidateRequestDataInResultsGrid(status);

            ClassicAssert.IsTrue(
                this.Map.LoanTypeInGrid.Format(indexOfRequest).Assert.HasText(Constants.CASH_LOAN_TYPE),
                "Wrong Loan Type. Expected: {0}, Actual: {1}",
                Constants.CASH_LOAN_TYPE, this.Map.LoanTypeInGrid.Format(indexOfRequest).Text);
        }

        public void ValidateNonCashRequestDataInResultsGrid(string status)
        {
            int indexOfRequest = ValidateRequestDataInResultsGrid(status);

            ClassicAssert.IsTrue(
                this.Map.LoanTypeInGrid.Format(indexOfRequest).Assert.HasText(Constants.NONCASH_LOAN_TYPE),
                "Wrong Loan Type. Expected: {0}, Actual: {1}",
                Constants.NONCASH_LOAN_TYPE, this.Map.LoanTypeInGrid.Format(indexOfRequest).Text);
        }
    }
}