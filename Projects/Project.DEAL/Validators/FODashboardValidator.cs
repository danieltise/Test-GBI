using Automation.Common;
using Project.Deal.Data;
using Project.Deal.Selectors;
using NUnit.Framework.Legacy;

namespace Project.Deal.Validators
{
    public class FODashboardValidator : Validator<FODashboardSelectors>
    {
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

        public int GetIndexOfDepartmentInPopup(string department)
        {
            int indexOfDepartment = this.Map.DepartmentListInPopup.IndexOf((element) =>
            {
                return element.Text == department;
            });

            return ++indexOfDepartment;
        }

        public void ValidateRequestStatusByCufNumber(string cufNumber, string status)
        {
            int indexOfRequestInGrid = this.GetIndexOfRequestAfterGridRefresh(cufNumber, this.Map.RequestStatusInGrid, status);

            ClassicAssert.IsTrue(
                this.Map.RequestStatusInGrid.Format(indexOfRequestInGrid).Assert.HasText(status),
                "Status is not correct for utilization request with CUF number {0}. Expected: {1}, Actual: {2}",
                cufNumber, status, this.Map.RequestStatusInGrid.Format(indexOfRequestInGrid).Text
            );
        }

        public void ValidateTotalRequestsCounter(string numberOfRequests)
        {
            int nrOfRequests;
            int.TryParse(numberOfRequests, out nrOfRequests);
            int expectedNumberOfRequests = ++nrOfRequests;

            ClassicAssert.IsTrue(
                this.Map.TotalRequestsCounter.Assert.HasText(expectedNumberOfRequests.ToString()),
                "Total number of requests is not correct. Expected {0}, Actual {1}",
                numberOfRequests, this.Map.TotalRequestsCounter.Text);
        }

        public void ValidateAttachmentsTabIsEnabled()
        {
            ClassicAssert.IsTrue(
                this.Map.AttachmentsTabEnabledOnPopup.Assert.IsEnabled(),
                "The Attachments tab is disabled.");
        }

        public void ValidateAttachmentsTabIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.AttachmentsTabDisabledOnPopup.Assert.IsVisible(),
                "The Attachments tab is enabled.");
        }

        public void ValidateCommentsTabIsEnabled()
        {
            ClassicAssert.IsTrue(
                this.Map.CommentsTabEnabledOnPopup.Assert.IsEnabled(),
                "The Comments tab is disabled.");
        }

        public void ValidateCommentsTabIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.CommentsTabDisabledOnPopup.Assert.IsVisible(),
                "The Comments tab is enabled.");
        }

        public void ValidateDepartmentsTabIsEnabled()
        {
            ClassicAssert.IsTrue(
                this.Map.DepartmentsTabEnabledOnPopup.Assert.IsEnabled(),
                "The Departments tab is disabled.");
        }

        public void ValidateDepartmentsTabIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.DepartmentsTabDisabledOnPopup.Assert.IsVisible(),
                "The Departments tab is enabled.");
        }

        public void ValidateNotificationErrorOnPopup(string message)
        {
            ClassicAssert.IsTrue(
                this.Map.NotificationErrorOnPopup.Assert.HasText(message),
                "Wrong Validation message. Expected: {0}, Actual: {1}",
                message, this.Map.NotificationErrorOnPopup.Text);
        }

        public void ValidateAssignToMeButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.AssignToMeButton.Assert.IsNotVisible(),
                "Assign to me button is displayed.");
        }

        public void ValidateAssignToMeButtonIsDisabled()
        {
            Map.AssignToMeButton.Wait.HasAttribute("disabled");
            ClassicAssert.IsTrue(
                this.Map.AssignToMeButton.GetAttribute("class").Contains("disabled"),
                "Assign to me button is enabled.");
        }

        public void ValidateRejectButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.RejectButton.GetAttribute("class").Contains("disabled"),
                "Reject button is enabled.");
        }

        public void ValidateRejectButtonIsEnabled()
        {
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

        public void ValidateInputDoneButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.InputDoneButton.GetAttribute("class").Contains("disabled"),
                "Reinput button is enabled.");
        }

        public void ValidateTCFMidOfficeButtonIsHidden()
        {
            ClassicAssert.IsTrue(
                this.Map.SendToTCFMidOfficeButton.Assert.IsNotVisible(),
                "Send to TCF MidOffice button is displayed.");
        }

        public void ValidateTCFMidOfficeButtonIsDisplayed()
        {
            ClassicAssert.IsTrue(
                this.Map.SendToTCFMidOfficeButton.Assert.IsVisible(),
                "Send to TCF MidOffice button is displayed.");
        }

        public void ValidateCommentDetailsOnPopup(string senderDepartment, string senderUser, string commentText)
        {
            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CommentSenderDepartment.Assert.HasText(senderDepartment),
                    "Wrong sender department. Expected: {0}, Actual: {1}",
                    senderDepartment, this.Map.CommentSenderDepartment.Text);

                ClassicAssert.IsTrue(
                    this.Map.CommentSenderUser.Assert.HasText(senderUser),
                    "Wrong sender user. Expected: {0}, Actual: {1}",
                    senderUser, this.Map.CommentSenderUser.Text);

                ClassicAssert.IsTrue(
                    this.Map.CommentTextOutput.Assert.HasText(commentText),
                    "Wrong text in comment. Expected: {0}, Actual: {1}",
                    commentText, this.Map.CommentTextOutput.Text);

                ClassicAssert.IsTrue(
                    this.Map.FirstCommentRecepient.Assert.HasText(Constants.CCD_DEP_IN_GRID),
                    "Wrong 1st recepient department. Expected: {0}, Actual: {1}",
                    Constants.CCD_DEP_IN_GRID, this.Map.FirstCommentRecepient.Text);

                ClassicAssert.IsTrue(
                    this.Map.SecondCommentRecepient.Assert.HasText(Constants.CFI_DEP_IN_GRID),
                    "Wrong 2nd recepient department. Expected: {0}, Actual: {1}",
                    Constants.CFI_DEP_IN_GRID, this.Map.SecondCommentRecepient.Text);
            });
        }

        public void ValidateCashCommentDetailsOnPopup(string senderDepartment, string senderUser, string commentText)
        {
            ClassicAssert.IsTrue(
                this.Map.ThirdCommentRecepient.Assert.HasText(Constants.CS_DEP_IN_GRID),
                "Wrong 3rd recepient department. Expected: {0}, Actual: {1}",
                Constants.CS_DEP_IN_GRID, this.Map.ThirdCommentRecepient.Text);
        }
        public void ValidateNonCashCommentDetailsOnPopup(string senderDepartment, string senderUser, string commentText)
        {
            ClassicAssert.IsTrue(
                this.Map.ThirdCommentRecepient.Assert.HasText(Constants.TFS_DEP_IN_GRID),
                "Wrong 3rd recepient department. Expected: {0}, Actual: {1}",
                Constants.TFS_DEP_IN_GRID, this.Map.ThirdCommentRecepient.Text);
        }

        public int ValidateRequestDataInFOGrid(ExistingUtilizationRequestData existingRequestData, string status)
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
                    this.Map.CustomerInGrid.Format(newIndexOfCustomer).Assert.HasText(existingRequestData.Customer),
                    "Wrong Customer. Expected: {0}, Actual: {1}",
                    existingRequestData.Customer, this.Map.CustomerInGrid.Format(newIndexOfCustomer).Text);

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
                    this.Map.CCDDepartmentInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CCD_DEP_IN_GRID),
                    "CCD department not correctly displayed. Expected: {0}, Actual: {1}",
                    Constants.CCD_DEP_IN_GRID, this.Map.CCDDepartmentInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.CFIDepartmentInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CFI_DEP_IN_GRID),
                    "CFI department not correctly displayed. Expected: {0}, Actual: {1}",
                    Constants.CFI_DEP_IN_GRID, this.Map.CFIDepartmentInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.BSSDepartmentInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.BSS_DEP_IN_GRID),
                    "BSS department not correctly displayed. Expected: {0}, Actual: {1}",
                    Constants.BSS_DEP_IN_GRID, this.Map.BSSDepartmentInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Assert.HasText(status),
                    "Wrong Status. Expected: {0}, Actual: {1}",
                    status, this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Text);
            });

            return newIndexOfCustomer;
        }

        public void ValidateCashRequestDataInFOGrid(ExistingUtilizationRequestData existingRequestData, string status)
        {
            int newIndexOfCustomer = ValidateRequestDataInFOGrid(existingRequestData, status);

            ClassicAssert.IsTrue(
                this.Map.CSDepartmentInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CS_DEP_IN_GRID),
                "CS department not correctly displayed. Expected: {0}, Actual: {1}",
                Constants.CS_DEP_IN_GRID, this.Map.CSDepartmentInGrid.Format(newIndexOfCustomer).Text);
        }

        public void ValidateNonCashAndTradeFinanceRequestDataInFOGrid(ExistingUtilizationRequestData existingRequestData, string status)
        {
            int newIndexOfCustomer = ValidateRequestDataInFOGrid(existingRequestData, status);

            ClassicAssert.IsTrue(
                this.Map.TFSDepartmentInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.TFS_DEP_IN_GRID),
                "TFS department not correctly displayed. Expected: {0}, Actual: {1}",
                Constants.TFS_DEP_IN_GRID, this.Map.TFSDepartmentInGrid.Format(newIndexOfCustomer).Text);
        }

        public void ValidateClonedRequestDataInFOGrid(string status)
        {
            int indexOfCustomer = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == Constants.CLONED_CUF_NUMBER;
            });
            int newIndexOfCustomer = ++indexOfCustomer;

            string currentDate = DateTime.Now.Date.ToString("dd-MM-yy");

            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CustomerInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CUSTOMER_NAME_IN_FO_GRID),
                    "Wrong Customer. Expected: {0}, Actual: {1}",
                    Constants.CUSTOMER_NAME_IN_FO_GRID, this.Map.CustomerInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.CufNumberInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CLONED_CUF_NUMBER),
                    "Wrong CUF number. Expected: {0}, Actual: {1}",
                    Constants.CLONED_CUF_NUMBER, this.Map.CufNumberInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.AmountInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CLONED_AMOUNT_IN_FO_GRID),
                    "Wrong Amount. Expected: {0}, Actual: {1}",
                    Constants.CLONED_AMOUNT_IN_FO_GRID, this.Map.AmountInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.CurrencyInGrid.Format(newIndexOfCustomer).Assert.HasText(Constants.CLONED_CURRENCY),
                    "Wrong Currency. Expected: {0}, Actual: {1}",
                    Constants.CLONED_CURRENCY, this.Map.CurrencyInGrid.Format(newIndexOfCustomer).Text);

                ClassicAssert.IsTrue(
                    this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Assert.HasText(status),
                    "Wrong Status. Expected: {0}, Actual: {1}",
                    status, this.Map.RequestStatusInGrid.Format(newIndexOfCustomer).Text);
            });
        }

        public void ValidateSubmitButtonIsDisabled()
        {
            ClassicAssert.IsTrue(
                this.Map.SubmitButton.Assert.IsDisabled(),
                "Submit button is enabled.");
        }

        public void ValidateCUFexcelWarningMessageBeforeSubmit(string message)
        {
            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CufExcelWarningMessageBeforeSubmit.Assert.IsVisible(),
                    "Warning message is not visible.");

                ClassicAssert.IsTrue(
                    this.Map.CufExcelWarningMessageBeforeSubmit.Assert.HasText(message),
                    "Wrong warning message. Expected: {0}, Actual: {1}",
                    message, this.Map.CufExcelWarningMessageBeforeSubmit.Text);
            });
        }

        public void ValidateLoanAddendumWarningMessageBeforeSubmit(string message)
        {
            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.LoanAddendumWarningMessageBeforeSubmit.Assert.IsVisible(),
                    "Warning message is not visible.");

                ClassicAssert.IsTrue(
                    this.Map.LoanAddendumWarningMessageBeforeSubmit.Assert.HasText(message),
                    "Wrong warning message. Expected: {0}, Actual: {1}",
                    message, this.Map.LoanAddendumWarningMessageBeforeSubmit.Text);
            });
        }

        public void ValidateCancelOptionInMenuDisabled()
        {
            this.Map.CancelLinkInMenu.Wait.IsVisible();

            ClassicAssert.IsTrue(
                this.Map.CancelLinkInMenu.Assert.HasAttribute("disabled"),
                "Cancel option in menu is not disabled."
            );
        }

        public void ValidateDeleteOptionInMenuDisabled()
        {
            this.Map.DeleteLinkInMenu.Wait.IsVisible();

            ClassicAssert.IsTrue(
                this.Map.DeleteLinkInMenu.Assert.HasAttribute("disabled"),
                "Delete option in menu is not disabled."
            );
        }

        public void ValidateRequestNotInFODashboard(string id)
        {
            this.Map.CufNumberList.Wait.IsNotVisible();
            ClassicAssert.IsTrue(
                this.Map.CufNumberList.Assert.IsNotVisible(), 
                "The Utilization Request with CUF number {0} is still displayed in the grid.", id);
        }

        public void ValidateDepartmentStatusInPopup(string department, string status)
        {
            int indexOfDepartmentInGrid = GetIndexOfDepartmentInPopup(department);
            int newIndexOfDepartmentInGrid = indexOfDepartmentInGrid++;

            ClassicAssert.IsTrue(
                this.Map.DepartmentStatusInPopup.Format(newIndexOfDepartmentInGrid).Assert.HasText(status),
                "Wrong department status. Expected: {0}, Actual: {1}",
                status, this.Map.DepartmentStatusInPopup.Format(newIndexOfDepartmentInGrid).Text);
        }

        public void ValidateAssigneeInPopup(string department, string assignee)
        {
            int indexOfDepartmentInGrid = GetIndexOfDepartmentInPopup(department);
            int newIndexOfDepartmentInGrid = indexOfDepartmentInGrid++;

            ClassicAssert.IsTrue(
                this.Map.DepartmentAssigneeInPopup.Format(newIndexOfDepartmentInGrid).Assert.HasText(assignee),
                "Wrong assignee. Expected: {0}, Actual: {1}",
                assignee, this.Map.DepartmentAssigneeInPopup.Format(newIndexOfDepartmentInGrid).Text);
        }

        public void ValidateDepartmentCheckboxNotEditable(string department)
        {
            int indexOfDepartmentInGrid = GetIndexOfDepartmentInPopup(department);
            int newIndexOfDepartmentInGrid = indexOfDepartmentInGrid++;

            ClassicAssert.IsTrue(
                this.Map.DepartmentCheckboxInPopup.Format(newIndexOfDepartmentInGrid).Assert.IsDisabled(),
                "Department checkbox is enabled.");
        }

        public void ValidateDepartmentCheckboxIsChecked(string department)
        {
            int indexOfDepartmentInGrid = GetIndexOfDepartmentInPopup(department);
            int newIndexOfDepartmentInGrid = indexOfDepartmentInGrid++;

            ClassicAssert.IsTrue(
                this.Map.DepartmentCheckboxInPopup.Format(newIndexOfDepartmentInGrid).Assert.HasAttribute("checked"),
                "Department checkbox is not checked.");
        }

        public void ValidateCommentsInDashboard(string senderDepartment, string senderUser, string commentText)
        {
            Assert.Multiple(() =>
            {
                ClassicAssert.IsTrue(
                    this.Map.CommentSenderDepartment.Assert.HasText(senderDepartment),
                    "Wrong sender department. Expected: {0}, Actual: {1}",
                    senderDepartment, this.Map.CommentSenderDepartment.Text);

                ClassicAssert.IsTrue(
                    this.Map.CommentSenderUser.Assert.HasText(senderUser),
                    "Wrong sender user. Expected: {0}, Actual: {1}",
                    senderUser, this.Map.CommentSenderUser.Text);

                ClassicAssert.IsTrue(
                    this.Map.CommentTextOutput.Assert.HasText(commentText),
                    "Wrong text in comment. Expected: {0}, Actual: {1}",
                    commentText, this.Map.CommentTextOutput.Text);

                ClassicAssert.IsTrue(
                    this.Map.FirstCommentRecepient.Assert.HasText(Constants.CCD_DEP_IN_GRID),
                    "Wrong 1st recepient department. Expected: {0}, Actual: {1}",
                    Constants.CCD_DEP_IN_GRID, this.Map.FirstCommentRecepient.Text);

                ClassicAssert.IsTrue(
                    this.Map.SecondCommentRecepient.Assert.HasText(Constants.CFI_DEP_IN_GRID),
                    "Wrong 2nd recepient department. Expected: {0}, Actual: {1}",
                    Constants.CFI_DEP_IN_GRID, this.Map.SecondCommentRecepient.Text);
            });
        }

        public void ValidateCashCommentsInDashboard(string senderDepartment, string senderUser, string commentText)
        {
            ClassicAssert.IsTrue(
                this.Map.ThirdCommentRecepient.Assert.HasText(Constants.CS_DEP_IN_GRID),
                "Wrong 3rd recepient department. Expected: {0}, Actual: {1}",
                Constants.CS_DEP_IN_GRID, this.Map.ThirdCommentRecepient.Text);
        }

        public void ValidateNonCashCommentsInDashboard(string senderDepartment, string senderUser, string commentText)
        {
            ClassicAssert.IsTrue(
                this.Map.ThirdCommentRecepient.Assert.HasText(Constants.TFS_DEP_IN_GRID),
                "Wrong 3rd recepient department. Expected: {0}, Actual: {1}",
                Constants.TFS_DEP_IN_GRID, this.Map.ThirdCommentRecepient.Text);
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
    }
}