using Automation.Common;
using Project.Deal.Selectors;
using Project.Deal.Validators;

namespace Project.Deal.Pages
{
    public class BODashboardPage : Page<BODashboardSelectors, BODashboardValidator>
    {
        public void SelectCFIDepartment()
        {
            this.Map.CFIDepartmentForDashboard.Wait.IsClickable();
            this.Map.CFIDepartmentForDashboard.Click();
            WaitForLoadingMessage();
        }

        public void AssignToMe()
        {
            this.Map.AssignToMeButton.Wait.IsVisible();
            this.Map.AssignToMeButton.Wait.IsClickable();
            this.Map.AssignToMeButton.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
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

        public void Reject()
        {
            this.Map.AssignToMeButton.Wait.HasAttribute("disabled");
            this.Map.RejectButton.Wait.IsClickable();
            this.Map.RejectButton.Click();
        }

        public void ConfirmRejection()
        {
            this.Map.ConfirmRejectionButton.Wait.IsClickable();
            this.Map.ConfirmRejectionButton.Click();
        }

        public void Approve()
        {
            this.Map.ApproveButton.Wait.IsEnabledCustom();
            this.Map.ApproveButton.Wait.IsClickable();
            this.Map.ApproveButton.Click();
        }

        public void InputDone()
        {
            this.Map.InputDoneButton.Wait.IsEnabledCustom();
            this.Map.InputDoneButton.Wait.IsClickable();
            this.Map.InputDoneButton.Click();
        }

        public void ContinueWithoutGuarantor()
        {
            SwitchToPopup();
            this.Map.GuarantorValidationsPopup.Wait.IsVisible();

            this.Map.ContinueButton.Wait.IsClickable();
            this.Map.ContinueButton.Click();
        }

        public void FillComment(string comment)
        {
            this.Map.CommentTextInput.Wait.IsClickable();
            this.Map.CommentTextInput.SendKeysDefault(comment);
        }

        public void SelectBackToFrontOffice()
        {
            this.Map.SendBackToFoCheckbox.Wait.IsClickable();
            this.Map.SendBackToFoCheckbox.Click();
        }

        public void SwitchToPopup()
        {
            this.Map.IFrame.Wait.IsVisible();
            Driver.Browser.SwitchTo().Frame(this.Map.IFrame.Element);
        }

        public void OpenRequestDetailsByCufNumber(string cufNumber)
        {
            int indexOfCustomer = this.Map.CufNumberList.IndexOf((element) =>
            {
                return element.Text == cufNumber;
            });

            this.Map.CustomerInGrid.Format(++indexOfCustomer).Click();
        }

        public void EditRequest()
        {
            WaitForLoadingMessage();
            this.Map.EditRequestLink.Wait.HasText(Constants.CUSTOMER_NAME);
            this.Map.EditRequestLink.Wait.IsClickable();
            this.Map.EditRequestLink.Click();
        }

        public void EditAutomaticBookingRequest()
        {
            WaitForLoadingMessage();
            this.Map.EditRequestLink.Wait.HasText(Constants.AUTOMATIC_BOOK_CUSTOMER_NAME);
            this.Map.EditRequestLink.Wait.IsClickable();
            this.Map.EditRequestLink.Click();
        }

        public void CheckOverrides(string remark, string overridesOption)
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            if (overridesOption== "with TDD checks")
            {
                this.Map.OverridesTabEnabledOnPopupWithTDDChecks.Wait.IsClickable();
                this.Map.OverridesTabEnabledOnPopupWithTDDChecks.Click();
            }
            else if (overridesOption == "without TDD checks")
            {
                this.Map.OverridesTabEnabledOnPopup.Wait.IsClickable();
                this.Map.OverridesTabEnabledOnPopup.Click();
            }

            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.OverridesTextfield.Wait.IsClickable();
            this.Map.OverridesTextfield.Click();
            this.Map.OverridesTextfield.SendKeys(remark);
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.CheckOverridesButton.Wait.IsClickable();
            this.Map.CheckOverridesButton.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void CheckOverridesForNonCash()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.OverridesTabEnabledOnPopupWithTDDChecks.Wait.IsClickable();
            this.Map.OverridesTabEnabledOnPopupWithTDDChecks.Click();
            
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.CheckOverridesButton.Wait.IsClickable();
            this.Map.CheckOverridesButton.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }
        
        public void FillCAFCondition(string remark)
        {
            this.Map.CAFConditionYesOnPopup.Wait.IsClickable();
            this.Map.CAFConditionYesOnPopup.Click();
            WaitForLoadingMessage();
            this.Map.CAFConditionTextOnPopup.SendKeys(remark);
        }

        public void FillSecondaryCollateralCode(string code)
        {
            this.Map.SecondaryCollateralCodeDropdown.Wait.IsClickable();
            this.Map.SecondaryCollateralCodeDropdown.Click();
            this.Map.SecondaryCollateralCodeSearchbox.Wait.IsClickable();
            this.Map.SecondaryCollateralCodeSearchbox.SendKeysDefault(code);
            this.Map.SecondaryCollateralCodeSearchbox.SendKeysDefault("\n");
        }

        public void FillCaseNumber(string caseNumber)
        {
            this.Map.CaseNoInput.Wait.IsClickable();
            this.Map.CaseNoInput.SendKeysDefault(caseNumber);
        }

        public void ConfirmApproval()
        {
            this.Map.ConfirmApprovalButton.Wait.IsClickable();
            this.Map.ConfirmApprovalButton.Click();
        }

        public void MarkAsBooked()
        {
            this.Map.MarkAsBookedButton.Wait.IsClickable();
            this.Map.MarkAsBookedButton.Click();
        }

        public void FillT24Id(string t24id)
        {
            this.Map.T24idInput.Wait.IsClickable();
            this.Map.T24idInput.Click();
            this.Map.T24idInput.SendKeysDefault(t24id);
        }

        public void EmptyT24Id()
        {
            this.Map.T24idInput.Wait.IsClickable();
            this.Map.T24idInput.Click();
            this.Map.T24idInput.Clear();
        }

        public void ConfirmBooking()
        {
            this.Map.ConfirmBookingButton.Wait.IsClickable();
            this.Map.ConfirmBookingButton.Click();
        }

        public void Correction()
        {
            this.Map.CorrectionButton.Wait.IsEnabledCustom();
            this.Map.CorrectionButton.Click();
        }

        public void Reinput()
        {
            this.Map.ReinputButton.Wait.IsEnabledCustom();
            this.Map.ReinputButton.Click();
        }

        public void ConfirmCorrection()
        {
            this.Map.ConfirmCorrectionButton.Wait.IsClickable();
            this.Map.ConfirmCorrectionButton.Click();
        }

        public void ConfirmReinput()
        {
            this.Map.ConfirmReinputButton.Wait.IsClickable();
            this.Map.ConfirmReinputButton.Click();
        }

        public void FilterBOFillInCurrency()
        {
            this.Map.FilterBOCurrencyField.Wait.IsClickable();
            this.Map.FilterBOCurrencyField.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault(Constants.CURRENCY);
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void FilterBOFillInGeneralStatus(string status)
        {
            this.Map.FilterBOGeneralStatusField.Wait.IsClickable();
            this.Map.FilterBOGeneralStatusField.Click();
            this.Map.FilterBOGeneralStatusSelectAllCheckBox.Wait.IsClickable();
            this.Map.FilterBOGeneralStatusSelectAllCheckBox.Click();
            this.Map.FilterBOGeneralStatusPendingCheckBox.Wait.IsClickable();
            this.Map.FilterBOGeneralStatusPendingCheckBox.Click();
        }

        public void FilterBOFillInFODepartment()
        {
            this.Map.FilterBOFrontDepartment.Wait.IsClickable();
            this.Map.FilterBOFrontDepartment.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("TF1");
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void FilterBOFillInDepartmentStatus(string status)
        {
            this.Map.FilterBODepartmentStatus.Wait.IsClickable();
            this.Map.FilterBODepartmentStatus.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault(status);
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void FilterBOFillInAssignee(string assignee)
        {
            this.Map.FilterBOAssignee.Wait.IsClickable();
            this.Map.FilterBOAssignee.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault(assignee);
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void SaveUtilizationRequestDetails()
        {
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.SaveButton.Wait.IsClickable();
            this.Map.SaveButton.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            WaitForLoadingMessage();
        }

        public void IPressOnTDDChecksButton()
        {
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.TDDChecksButton.Wait.IsClickable();
            this.Map.TDDChecksButton.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            WaitForLoadingMessage();
        }

        public void SelectTheTDDTabInDashboard()
        {
            this.Map.TDDTabInDashboard.Wait.IsClickable();
            this.Map.TDDTabInDashboard.Click();
        }

        public void FillInReceiver()
        {
            WaitForLoadingMessage();
            this.Map.ReceiverBankDropdown.Wait.IsClickable();
            CommonPageActions.ScrollToElement(Map.ReceiverBankDropdown);
            this.Map.ReceiverBankDropdown.Click();
            this.Map.ReceiverBankSearchbox.Wait.IsClickable();
            this.Map.ReceiverBankSearchbox.SendKeysDefault(Constants.NONCASH_BANK);
            this.Map.ReceiverBankSearchbox.SendKeysDefault("\n");
        } 

        public void FillInDateOfIssue()
        {
            WaitForLoadingMessage();
            this.Map.IssueDate.Wait.IsClickable();
            this.Map.IssueDate.Click();
            this.Map.IssueDateToday.Wait.IsClickable();
            this.Map.IssueDateToday.Click();
        }

        public void FillInPlaceOfExpiry()
        {
            WaitForLoadingMessage();
            this.Map.PlaceOfExpiryDropdown.Wait.IsClickable();
            this.Map.PlaceOfExpiryDropdown.Click();
            this.Map.PlaceOfExpirySearchbox.Wait.IsClickable();
            this.Map.PlaceOfExpirySearchbox.SendKeysDefault("ROMANIA");
            this.Map.PlaceOfExpirySearchbox.SendKeysDefault("\n");
        }

        public void FillInSupplierAddress()
        {
            WaitForLoadingMessage();
            this.Map.SupplierAddress.Wait.IsClickable();
            CommonPageActions.ScrollToElement(Map.SupplierAddress);
            this.Map.SupplierAddress.SendKeysDefault("Test Supplier Address");
            this.Map.SupplierAddress.SendKeysDefault("\n");
        }

        public void FillInAvailableWith()
        {
            WaitForLoadingMessage();
            this.Map.AvailableWithDropdown.Wait.IsClickable();
            this.Map.AvailableWithDropdown.Click();
            this.Map.AvailableWithSearchbox.Wait.IsClickable();
            this.Map.AvailableWithSearchbox.SendKeysDefault(Constants.NONCASH_BANK);
            this.Map.AvailableWithSearchbox.SendKeysDefault("\n");
        }

        public void FillInAvailableBy()
        {
            WaitForLoadingMessage();
            this.Map.AvailableByDropdown.Wait.IsClickable();
            this.Map.AvailableByDropdown.Click();
            this.Map.AvailableBySearchbox.Wait.IsClickable();
            this.Map.AvailableBySearchbox.SendKeysDefault("Acceptance");
            this.Map.AvailableBySearchbox.SendKeysDefault("\n");
        }
    }
}
