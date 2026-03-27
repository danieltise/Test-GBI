using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class BODashboardSelectors
    {
        public SingleElementSelector CFIDepartmentForDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='CFICont']")); }
        }

        public SingleElementSelector AssignToMeButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtAssignToMe']")); }
        }

        public SingleElementSelector CorrectionButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtCorrection']")); }
        }

        public SingleElementSelector ReinputButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtReinput']")); }
        }

        public SingleElementSelector RejectButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtReject']")); }
        }

        public SingleElementSelector ApproveButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtApprove']")); }
        }

        public SingleElementSelector InputDoneButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtInputDone']")); }
        }

        public SingleElementSelector LoadingMaskEnabled
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'LockScreen OSInline LockOn']")); }
        }

        public SingleElementSelector ConfirmRejectionButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtConfirmReject']")); }
        }

        public SingleElementSelector ConfirmApprovalButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtApprove']")); }
        }

        public MultipleElementSelector<SingleElementSelector> CufNumberList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(3)")); }
        }

        public SingleElementSelector CustomerInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(2) > div")); }
        }

        public SingleElementSelector CufNumberInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(3) > div")); }
        }

        public SingleElementSelector AmountInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(6) > div")); }
        }

        public SingleElementSelector CurrencyInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(7) > div")); }
        }

        public SingleElementSelector GeneralStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(9) > div")); }
        }

        public SingleElementSelector AssigneeInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(10) > div")); }
        }

        public SingleElementSelector DepartmentStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(11) > div")); }
        }

        public SingleElementSelector CommentTextInput
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[class*= 'CommentInput']")); }
        }

        public SingleElementSelector SendBackToFoCheckbox
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*= 'wtSendBackToFOCheckbox']")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector EditRequestLink
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtEditUtilizationRequestLink'] > div > span")); }
        }

        public SingleElementSelector CAFConditionYesOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("div[id *= 'CAFCondition'] > div:nth-child(2) > div > input:nth-child(1)")); }
        }

        public SingleElementSelector CAFConditionTextOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[name *= 'CAFRemarkInput']")); }
        }

        public SingleElementSelector SecondaryCollateralCodeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id *= 'SecondaryCodeInput']")); }
        }

        public SingleElementSelector SecondaryCollateralCodeSearchbox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector CaseNoInput
        {
            get { return new SingleElementSelector(By.CssSelector("div[id *= 'CaseContainer'] > div:nth-child(2) > input:nth-child(1)")); }
        }

        public SingleElementSelector MarkAsBookedButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtBook']")); }
        }

        public SingleElementSelector ConfirmBookingButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtConfirmBooking']")); }
        }

        public SingleElementSelector T24idInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='T24BookingId']")); }
        }

        public SingleElementSelector ConfirmCorrectionButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtConfirmCorrection']")); }
        }

        public SingleElementSelector ConfirmReinputButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtReinput']")); }
        }

        public SingleElementSelector InputDateTime
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(4) > div")); }
        }

        public SingleElementSelector UpdateDateTime
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(5) > div")); }
        }

        public SingleElementSelector RequestStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(9) > div")); }
        }

        public SingleElementSelector FilterBOCurrencyField
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='select2-chosen-3']")); }
        }

        public SingleElementSelector FilterFieldDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'select2-drop'] input")); }
        }

        public SingleElementSelector FilterBOGeneralStatusField
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div > button > span")); }
        }

        public SingleElementSelector FilterBOGeneralStatusSelectAllCheckBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div.ms-parent.OSFillParent.Mandatory > div > ul > li.ms-select-all > label > input")); }
        }

        public SingleElementSelector FilterBOGeneralStatusPendingCheckBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div.ms-parent.OSFillParent.Mandatory > div > ul > li:nth-child(3) > label > input")); }
        }

        public SingleElementSelector FilterBOFrontDepartment
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='select2-chosen-5']")); }
        }

        public SingleElementSelector FilterBOAssignee
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='select2-chosen-4']")); }
        }

        public SingleElementSelector FilterBODepartmentStatus
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='select2-chosen-6']")); }
        }

        public SingleElementSelector SaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Save']")); }
        }

        public SingleElementSelector TDDChecksButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='TDD checks']")); }
        }

        public SingleElementSelector LoadingMessageOnDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_AjaxWait']")); }
        }

        public SingleElementSelector GuarantorValidationsPopup
        {
            get { return new SingleElementSelector(By.CssSelector("#WebPatterns_wt10_block_wtMainContent")); }
        }

        public SingleElementSelector ContinueButton
        {
            get { return new SingleElementSelector(By.CssSelector(".MainPopup #WebPatterns_wt10_block_wtMainContent_wt8")); }
        }

        public SingleElementSelector OverridesTabEnabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(4)")); }
        }

        public SingleElementSelector OverridesTabEnabledOnPopupWithTDDChecks
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(5)")); }
        }

        public SingleElementSelector OverridesTextfield
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtOverridesTable']")); }
        }

        public SingleElementSelector CheckOverridesButton
        {
            get { return new SingleElementSelector(By.CssSelector("form div div div div div:nth-child(3) input[id*='wtOverridesTabWB']")); }
        }

        public SingleElementSelector TDDTabInDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtTitle_wtTDDCont']")); }
        }

        public SingleElementSelector ReceiverBankDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtReceiverBICContainer'] div:nth-child(1)")); }
        }

        public SingleElementSelector ReceiverBankSearchbox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector IssueDate
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtIssueDateCont'] input:nth-child(1)")); }
        }

        public SingleElementSelector IssueDateToday
        {
            get { return new SingleElementSelector(By.CssSelector(".ui-datepicker-current")); }
        }

        public SingleElementSelector PlaceOfExpiryDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtPlaceOfExpirySelectCont'] div:nth-child(1)")); }
        }

        public SingleElementSelector PlaceOfExpirySearchbox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierAddress
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='wtSupplierAddressInput']")); }
        }

        public SingleElementSelector AvailableWithDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtAvailableWithBicContainer'] div:nth-child(1)")); }
        }

        public SingleElementSelector AvailableWithSearchbox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector AvailableByDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtAvailableByInput']")); }
        }

        public SingleElementSelector AvailableBySearchbox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }
    }
}
