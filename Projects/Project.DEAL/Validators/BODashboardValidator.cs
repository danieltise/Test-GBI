using Automation.Common;
using Project.Deal.Data;
using Project.Deal.Selectors;
using NUnit.Framework.Legacy;

namespace Project.Deal.Validators
{
    public class BODashboardValidator : Validator<BODashboardSelectors>
    {
        public void ValidateConfirmRejectionButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.ConfirmRejectionButton.Assert.IsDisabled(),
                "Confirm Rejection button is enabled.");
        }

        public void ValidateRejectButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.RejectButton.GetAttribute("class").Contains("disabled"),
                "Reject button is enabled.");
        }

        public void ValidateRejectButtonIsEnabled()
        {
            this.Map.RejectButton.Wait.IsClickable();

            ClassicAssert.IsFalse(
                this.Map.RejectButton.GetAttribute("class").Contains("disabled"),
                "Reject button is disabled.");
        }

        public void ValidateRejectButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.RejectButton.Assert.IsNotVisible(),
                "Reject button is displayed.");
        }

        public void ValidateCorrectionButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.CorrectionButton.GetAttribute("class").Contains("disabled"),
                "Correction button is enabled.");
        }

        public void ValidateCorrectionButtonIsEnabled()
        {
            this.Map.CorrectionButton.Wait.IsClickable();

            ClassicAssert.IsFalse(
                this.Map.CorrectionButton.GetAttribute("class").Contains("disabled"),
                "Correction button is disabled.");
        }

        public void ValidateCorrectionButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.CorrectionButton.Assert.IsNotVisible(),
                "Correction button is displayed.");
        }

        public void ValidateReinputButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.ReinputButton.Assert.IsNotVisible(),
                "Reinput button is displayed.");
        }

        public void ValidateReinputButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.ReinputButton.GetAttribute("class").Contains("disabled"),
                "Reinput button is enabled.");
        }

        public void ValidateReinputButtonIsEnabled()
        {
            ClassicAssert.IsFalse(
                this.Map.ReinputButton.GetAttribute("class").Contains("disabled"),
                "Reinput button is disabled.");
        }

        public void ValidateApproveButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.ApproveButton.GetAttribute("class").Contains("disabled"),
                "Approve button is enabled.");
        }

        public void ValidateApproveButtonIsEnabled()
        {
            this.Map.ApproveButton.Wait.IsClickable();

            ClassicAssert.IsFalse(
                this.Map.ApproveButton.GetAttribute("class").Contains("disabled"),
                "Approve button is disabled.");
        }

        public void ValidateApproveButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.ApproveButton.Assert.IsNotVisible(),
                "Approve button is displayed.");
        }

        public void ValidateInputDoneButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.InputDoneButton.GetAttribute("class").Contains("disabled"),
                "Reinput button is disabled.");
        }

        public void ValidateInputDoneButtonIsEnabled()
        {
            ClassicAssert.IsFalse(
                this.Map.InputDoneButton.GetAttribute("class").Contains("enabled"),
                "Reinput button is enabled.");
        }

        public void ValidateAssignToMeButtonIsDisabled()
        {
            Map.AssignToMeButton.Wait.HasAttribute("disabled");
            ClassicAssert.IsTrue(
                this.Map.AssignToMeButton.GetAttribute("class").Contains("disabled"),
                "Assign to me button is enabled.");
        }

        public void ValidateAssignToMeButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.AssignToMeButton.Assert.IsNotVisible(),
                "Assign to me button is displayed.");
        }

        public void ValidateDepartmentStatusByCufNumber(string cufNumber, string departmentStatus)
        {
            int indexOfRequestInGrid = this.GetIndexOfRequestAfterGridRefresh(cufNumber, this.Map.DepartmentStatusInGrid, departmentStatus);

            ClassicAssert.IsTrue(
                this.Map.DepartmentStatusInGrid.Format(indexOfRequestInGrid).Assert.HasText(departmentStatus),
                "Department Status is not correct for utilization request with CUF number {0}. Expected: {1}, Actual: {2}",
                cufNumber, departmentStatus, this.Map.DepartmentStatusInGrid.Format(indexOfRequestInGrid).Text
            );
        }

        public void ValidateGeneralStatusByCufNumber(string cufNumber, string generalStatus)
        {
            int indexOfRequestInGrid = this.GetIndexOfRequestAfterGridRefresh(cufNumber, this.Map.GeneralStatusInGrid, generalStatus);

            ClassicAssert.IsTrue(
                this.Map.GeneralStatusInGrid.Format(indexOfRequestInGrid).Assert.HasText(generalStatus),
                "General Status is not correct for utilization request with CUF number {0}. Expected: {1}, Actual: {2}",
                cufNumber, generalStatus, this.Map.GeneralStatusInGrid.Format(indexOfRequestInGrid).Text
            );
        }

        public void ValidateAssigneeByCufNumber(string cufNumber, string assignee)
        {
            int indexOfRequestInGrid = this.GetIndexOfRequestAfterGridRefresh(cufNumber, this.Map.AssigneeInGrid, assignee);

            ClassicAssert.IsTrue(
                this.Map.AssigneeInGrid.Format(indexOfRequestInGrid).Assert.HasText(assignee),
                "Assignee is not correct for utilization request with CUF number {0}. Expected: {1}, Actual: {2}",
                cufNumber, assignee, this.Map.AssigneeInGrid.Format(indexOfRequestInGrid).Text
            );
        }

        public int GetIndexOfRequestAfterGridRefresh(string cufNumber, SingleElementSelector gridElement, string elementValue)
        {
            int indexOfRequestInGrid = 0;

            bool isRefreshed = false;
            int attempts = 0;
            while (isRefreshed == false && attempts <= 50)
            {
                Thread.Sleep(100);
                attempts++;
                indexOfRequestInGrid = GetIndexOfRequest(cufNumber);

                if (gridElement.Format(indexOfRequestInGrid).Text == elementValue)
                {
                    isRefreshed = true;
                }
            }

            return indexOfRequestInGrid;
        }

        public int GetIndexOfRequest(string cufNumber)
        {
            int indexOfRequest = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == cufNumber;
            });

            return ++indexOfRequest;
        }

        public void ValidateRequestNotInBODashboard(string id)
        {
            bool exists = false;
            foreach (var element in this.Map.CufNumberList.GetSelectors())
            {
                if (element.Text == id)
                {
                    exists = true;
                }
            }

            ClassicAssert.IsFalse(
                exists, 
                "The Utilization Request with CUF number {0} is still displayed in the grid.", id);
        }

        public void ValidateConfirmBookingButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.ConfirmBookingButton.Assert.IsDisabled(),
                "Confirm Booking button is enabled.");
        }

        public void ValidateMarkAsBookedButtonIsNotVisible()
        {
            ClassicAssert.IsTrue(
                this.Map.MarkAsBookedButton.Assert.IsNotVisible(),
                "Confirm Mark as Booked is visible.");
        }

        public void ValidateConfirmCorrectionButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.ConfirmCorrectionButton.Assert.IsDisabled(),
                "Confirm Correction button is enabled.");
        }

        public void ValidateRequestDataInBOGrid(ExistingUtilizationRequestData existingRequestData, string status)
        {
            int indexOfCustomer = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == existingRequestData.CUFnumber;
            });
            int newIndexOfCustomer = ++indexOfCustomer;

            string currentDate = DateTime.Now.Date.ToString("dd-MM-yy");

            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CustomerInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CUSTOMER_NAME_IN_BO_GRID),
                    "Wrong Customer. Expected: {0}, Actual: {1}",
                    Constants.CUSTOMER_NAME_IN_BO_GRID, this.Map.CustomerInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.CufNumberInGrid.Format(newIndexOfCustomer).Assert.HasText(existingRequestData.CUFnumber),
                    "Wrong CUF number. Expected: {0}, Actual: {1}",
                    existingRequestData.CUFnumber, this.Map.CufNumberInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.InputDateTime.Format(newIndexOfCustomer).Text.Contains(currentDate),
                    "Wrong Input Date. Expected: {0}, Actual: {1}",
                    currentDate, this.Map.InputDateTime.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.UpdateDateTime.Format(newIndexOfCustomer).Text.Contains(currentDate),
                    "Wrong Update Date. Expected: {0}, Actual: {1}",
                    currentDate, this.Map.UpdateDateTime.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.AmountInGrid.Format(newIndexOfCustomer).Assert.HasText(existingRequestData.LoanAmount),
                    "Wrong Amount. Expected: {0}, Actual: {1}",
                    existingRequestData.LoanAmount, this.Map.AmountInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.CurrencyInGrid.Format(newIndexOfCustomer).Assert.HasText(existingRequestData.Currency),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    existingRequestData.Currency, this.Map.CurrencyInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Assert.HasText(status),
                    "Wrong Status. Expected: {0}, Actual: {1}",
                    status, this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Text);
            });
        }
    }
}