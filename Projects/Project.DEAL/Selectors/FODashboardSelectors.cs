using Automation.Common;
using OpenQA.Selenium;

namespace Project.Deal.Selectors
{
    public class FODashboardSelectors
    {
        public SingleElementSelector NewUtilizationButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value = '+ New Utilization']")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector NonCashTransactionType
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtTransTypeOptionNonCash']")); }
        }

        public SingleElementSelector CufNumber
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='wtCUF_Sequence']")); }
        }

        public SingleElementSelector CustomerNoMnemonic
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='CustomerNoMnemonicInput']")); }
        }

        public SingleElementSelector CustomerNameFromTheList
        {
            get { return new SingleElementSelector(By.CssSelector(".os-internal-ui-autocomplete>li>a")); }
        }

        public SingleElementSelector LoanAmount
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TransactionInformation'] input[name*='Amount']")); }
        }

        public SingleElementSelector TransactionCurrencyDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='TransactionInformation'] div[id*='wtCurrencyCodeInput']")); }
        }

        public SingleElementSelector CurrencySearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SoldAmountCCYDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtSoldCurrencyCodeInput']")); }
        }

        public SingleElementSelector SoldCurrencySearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector TypeOfProductDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtSubproductInput']")); }
        }

        public SingleElementSelector TypeOfProductSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector LineCodeDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id$='wtLineCode']")); }
        }

        public SingleElementSelector LineCodeSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector TrmCategoryDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtTRMCategoryInput']")); }
        }

        public SingleElementSelector TrmCategorySearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SoldAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='SoldAmountInput']")); }
        }

        public SingleElementSelector DepartmentCodeDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=wtDepartmentCodeInput]")); }
        }

        public SingleElementSelector DepartmentCodeSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector PrimaryCollateralCodeDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("fieldset div div div div div[id*=wtPrimaryCodeInput]")); }
        }

        public SingleElementSelector PrimaryCollateralCodeSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector DrawdownAccountNoInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*=DrawdownAccountInput]")); }
        }
        public SingleElementSelector DrawdownAccountNoFromTheList
        {
            get { return new SingleElementSelector(By.CssSelector("ui-autocomplete-item :first-child")); }
        }

        public SingleElementSelector InterestResetFrequencyDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtInterestResetFrequencyInput']")); }
        }

        public SingleElementSelector SendToTCFMidOfficeButton
        {
            get { return new SingleElementSelector(By.XPath("//span[text()='Send to TCF MidOffice']")); }
        }

        public SingleElementSelector InterestResetFrequencySearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector InterestRateInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtInterestRateInput']")); }
        }

        public SingleElementSelector CloseButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Close']")); }
        }

        public SingleElementSelector SubmitButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Submit']")); }
        }
        
        public SingleElementSelector SaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Save']")); }
        }

        public MultipleElementSelector<SingleElementSelector> CufNumberList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(3)")); } //era 2
        }

        public SingleElementSelector CustomerInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(2) > div")); }
        }

        public SingleElementSelector CufNumberInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(3) > div")); }
        }

        public SingleElementSelector InputDateTime
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(4) > div")); }
        }

        public SingleElementSelector UpdateDateTime
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(5) > div")); }
        }

        public SingleElementSelector AmountInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(6) > div")); }
        }

        public SingleElementSelector CurrencyInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(7) > div")); }
        }

        public SingleElementSelector BSSDepartmentInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(8) > span > div:nth-of-type(1)")); }
        }

        public SingleElementSelector CCDDepartmentInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(8) > span > div:nth-of-type(2)")); }
        }

        public SingleElementSelector CFIDepartmentInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(8) > span > div:nth-of-type(3)")); }
        }

        public SingleElementSelector CSDepartmentInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(8) > span > div:nth-of-type(4)")); }
        }

        public SingleElementSelector TFSDepartmentInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(8) > span > div:nth-of-type(4)")); }
        }

        public SingleElementSelector RequestStatusInGrid
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(9) > div")); }
        }

        public SingleElementSelector TotalRequestsCounter
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=wtTotalRequestsCont] > div > div:nth-child(1) > span")); }
        }

        public SingleElementSelector AttachmentsTabEnabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='Attachments']")); }
        }

        public SingleElementSelector AttachmentsTabDisabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtTabs5Container'] > div > label:nth-child(2)[class='ButtonGroup_button Button disabled']")); }
        }

        public SingleElementSelector CommentsTabEnabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='Comments']")); }
        }

        public SingleElementSelector CommentsTabDisabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtTabs4Container'] > div > label:nth-child(3)[class='ButtonGroup_button Button disabled']")); }
        }

        public SingleElementSelector DepartmentsTabEnabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='Departments']")); }
        }

        public SingleElementSelector DepartmentsTabDisabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtTabsContainer'] > div > label:nth-child(4)[class='ButtonGroup_button Button disabled']")); }
        }

        public SingleElementSelector TDDChecksTabEnabledOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='TDDChecks']")); }
        }

        public SingleElementSelector NotificationErrorOnPopup
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='wtFOExprMsg']")); }
        }

        public SingleElementSelector NotificationContainer
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtNotificationContainer']")); }
        }

        public SingleElementSelector EditRequestLink
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtEditUtilizationRequestLink'] > div > span")); }
        }

        public SingleElementSelector AddCommentButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*= 'wtAddCommentButton']")); }
        }

        public SingleElementSelector CommentRecepientsInput
        {
            get { return new SingleElementSelector(By.CssSelector("input[class*= 'select2-input']")); }
        }

        public SingleElementSelector CommentTextInput
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[class*= 'CommentInput']")); }
        }

        public SingleElementSelector AddCommentLink
        {
            get { return new SingleElementSelector(By.LinkText("Add Comment")); }
        }

        public SingleElementSelector SendCommentLink
        {
            get { return new SingleElementSelector(By.LinkText("Send Comment")); }
        }

        public SingleElementSelector EditCommentLink
        {
            get { return new SingleElementSelector(By.LinkText("Edit Comment")); }
        }

        public SingleElementSelector UpdateCommentLink
        {
            get { return new SingleElementSelector(By.LinkText("Update Comment")); }
        }

        public SingleElementSelector FirstCommentRecepient
        {
            get { return new SingleElementSelector(By.CssSelector("span[class*= 'DepartmentList'] > div:nth-child(1) > li ")); }
        }

        public SingleElementSelector SecondCommentRecepient
        {
            get { return new SingleElementSelector(By.CssSelector("span[class*= 'DepartmentList'] > div:nth-child(2) > li ")); }
        }

        public SingleElementSelector ThirdCommentRecepient
        {
            get { return new SingleElementSelector(By.CssSelector("span[class*= 'DepartmentList'] > div:nth-child(3) > li")); }
        }

        public SingleElementSelector CommentTextOutput
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'wtCommentText']")); }
        }

        public SingleElementSelector CommentSenderDepartment
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*= 'SenderDepartmentCode']")); }
        }
        public SingleElementSelector CommentSenderUser
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'wtUserContainer'] > span:nth-child(3)")); }
        }

        public SingleElementSelector LoadingMaskEnabled
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'LockScreen OSInline LockOn']")); }
        }

        public SingleElementSelector CufExcelWarningMessageBeforeSubmit
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtErrors'] > div > div:nth-child(1) > div[class*='ErrorMessage']")); }
        }

        public SingleElementSelector LoanAddendumWarningMessageBeforeSubmit
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtErrors'] > div > div:nth-child(1) > div[class*='ErrorMessage']")); }
        }

        public SingleElementSelector HamburgerIcon
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtUtilizationActions_block_wtButton'] > span:nth-child(1)")); }
        }

        public SingleElementSelector CancelLinkInMenu
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtCancelLink']")); }
        }

        public SingleElementSelector DeleteLinkInMenu
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtDeleteLink']")); }
        }

        public SingleElementSelector CloneLinkInMenu
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtCloneLink']")); }
        }

        public SingleElementSelector ConfirmCancellationButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtCancellationButton']")); }
        }

        public SingleElementSelector CancellationTextInput
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[class*= 'CancellationReasonInput']")); }
        }

        public SingleElementSelector DeletionTextInput
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[class*= 'DeletionReasonInput']")); }
        }

        public SingleElementSelector ConfirmDeletionButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtDeleteButton']")); }
        }

        public SingleElementSelector LoadingMessageOnDashboard
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_AjaxWait']")); }
        }

        public SingleElementSelector FiltersButton
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtFilterContainer']")); }
        }

        public SingleElementSelector FilterCustomerName
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtinputCustomer']")); }
        }

        public SingleElementSelector FilterFieldDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*= 'select2-drop'] input")); }
        }

        public SingleElementSelector FilterCUFNumberField
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='wtCUFNoInput']")); }
        }

        public SingleElementSelector FilterAmountFrom
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtLoanAmountFrom']")); }
        }

        public SingleElementSelector FilterAmountTo
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtLoanAmountTo']")); }
        }

        public SingleElementSelector FilterApplyButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value*='Apply']")); }
        }

        public SingleElementSelector FilterCurrencyField
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*='select2-chosen-2']")); }
        }

        public SingleElementSelector FilterStatusField
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div.ms-parent.ThemeGrid_Width10.ThemeGrid_MarginGutter.Mandatory > button > span")); }
        }

        public SingleElementSelector FilterFOStatusSelectAllCheckBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div.ms-parent.ThemeGrid_Width10.ThemeGrid_MarginGutter.Mandatory > div > ul > li.ms-select-all > label > input")); }
        }

        public SingleElementSelector FilterFOStatusProgressCheckBox
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtGeneralStatusContainer'] > div.ms-parent.ThemeGrid_Width10.ThemeGrid_MarginGutter.Mandatory > div > ul > li:nth-child(4) > label > input")); }
        }

        public SingleElementSelector FilterBackOfficeField
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtinputDepartment'] span:first-child")); }
        }

        public MultipleElementSelector<SingleElementSelector> DepartmentListInPopup
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr > td:nth-child(2)")); }
        }

        public SingleElementSelector DepartmentStatusInPopup
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0}) > td:nth-child(3) > div")); }
        }

        public SingleElementSelector DepartmentAssigneeInPopup
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0}) > td:nth-child(5) > div")); }
        }

        public SingleElementSelector DepartmentCheckboxInPopup
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0}) > td:nth-child(1) > input")); }
        }

        public SingleElementSelector DetailsScreenComments
        {
            get { return new SingleElementSelector(By.CssSelector("label[id*='wtRadioButtonText3'] div")); }
        }

        public SingleElementSelector CFIDepartmentsInPopup
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ctl04_wtDepSel']")); }
        }

        public SingleElementSelector CreditInsuranceYes
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtCreditInsuranceYes']")); }
        }

        public SingleElementSelector AddCreditInsuranceDetails
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtCreditInsuranceDetailsTable_AddRow']")); }
        }

        public SingleElementSelector InsuranceCompany
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ctl00_wtInsuranceCompanyInput']")); }
        }

        public SingleElementSelector InsuranceType
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtCreditInsuranceTypeInput'] a")); }
        }

        public SingleElementSelector InsuranceTypeSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector InsuranceExplanation
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ctl00_wtCreditInsuranceExplanationInput']")); }
        }

        public SingleElementSelector TransactionLink
        {
            get { return new SingleElementSelector(By.LinkText("Transaction")); }
        }

        public SingleElementSelector AdditionalTxnInfoLink
        {
            get { return new SingleElementSelector(By.LinkText("Additional Txn Info")); }
        }

        public SingleElementSelector AgreementLink
        {
            get { return new SingleElementSelector(By.LinkText("Agreement")); }
        }

        public SingleElementSelector PricingLink
        {
            get { return new SingleElementSelector(By.LinkText("Pricing")); }
        }

        public SingleElementSelector CreditInsuranceSave
        {
            get { return new SingleElementSelector(By.CssSelector("i[class*='fa fa-check']")); }
        }

        public SingleElementSelector AddSupplierButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtSupplierTable_AddRow']")); }
        }

        public SingleElementSelector AddBuyerButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtBuyerTable_AddRow']")); }
        }

        public SingleElementSelector AddForwarderButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtForwarderTable_AddRow']")); }
        }

        public SingleElementSelector ForwarderDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtForwarderInput'] a")); }
        }

        public SingleElementSelector ForwarderDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector ForwarderCountry
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtForwarderCountryInput'] a")); }
        }

        public SingleElementSelector ForwarderCountrySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector ForwarderCity
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ctl00_wtForwarderCityTextInput']")); }
        }

        public SingleElementSelector AddWarehouseButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtWarehouseTable_AddRow']")); }
        }

        public SingleElementSelector WarehouseDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtWarehouseInput'] a")); }
        }

        public SingleElementSelector WarehouseDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector WarehouseCountry
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtWarehouseCountryInput'] a")); }
        }

        public SingleElementSelector WarehouseCountrySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector WarehouseCity
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='ctl00_wtWarehouseCityTextInput']")); }
        }

        public SingleElementSelector SupplierDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtSupplierDropdownInput'] a")); }
        }

        public SingleElementSelector BuyerDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtBuyerName'] a")); }
        }

        public SingleElementSelector SupplierDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerDropdownSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierCurrency
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtCurrencyCodeInput3'] a")); }
        }

        public SingleElementSelector BuyerCurrency
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtCurrencyCodeInput2'] a")); }
        }

        public SingleElementSelector BuyerCurrencySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerInstrument
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtRepaymentInstrumentCont'] a")); }
        }

        public SingleElementSelector BuyerInstrumentSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerTerms
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtBuyerTable_rows_ctl00_wtDeliveryTermsInput'] a")); }
        }

        public SingleElementSelector BuyerQuality
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtBuyerTable_rows_ctl00_wtQualityOfBuyerInput'] a")); }
        }

        public SingleElementSelector BuyerCommodity
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtBuyerTable_rows_ctl00_wtBuyerCommodityInput'] a")); }
        }

        public SingleElementSelector BuyerCommoditySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerQualitySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerTermsSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerCountrySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerCountry
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtBuyer_CountryInput'] a")); }
        }

        public SingleElementSelector BuyerPortSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector BuyerPort
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtBuyer_PortStationInput'] a")); }
        }

        public SingleElementSelector SupplierCurrencySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierTerms
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='ctl00_wtDeliveryTermsInput2']")); }
        }

        public SingleElementSelector SupplierTermsSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierCountry
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtSupplier_CountryInput'] a")); }
        }

        public SingleElementSelector SupplierCountrySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierCommodity
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtSupplierCommodityInput'] a")); }
        }

        public SingleElementSelector SupplierCommoditySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector SupplierPort
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtSupplier_PortStationInput'] a")); }
        }

        public SingleElementSelector SupplierPortSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector RelationsLink
        {
            get { return new SingleElementSelector(By.LinkText("Relations")); }
        }

        public SingleElementSelector SupplierSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector(".SaveRowAction")); }
        }

        public SingleElementSelector BuyerSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector(".SaveRowAction")); }
        }

        public SingleElementSelector ForwarderSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector(".SaveRowAction")); }
        }

        public SingleElementSelector WarehouseSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector(".SaveRowAction")); }
        }

        public SingleElementSelector AgentField
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtAgentListBox'] input")); }
        }

        public SingleElementSelector InsuranceDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtInsuranceAgainstDamagesInput'] a")); }
        }

        public SingleElementSelector InsuranceSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector IssuanceYes
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtIssuanceYes']")); }
        }

        public SingleElementSelector NegotiationTextArea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='wtNegotiationInput']")); }
        }

        public SingleElementSelector DiscountingTextArea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='wtDiscountingInput']")); }
        }

        public SingleElementSelector DeferredTextArea
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='wtDeferrednput']")); }
        }

        public SingleElementSelector ChargeCodeField
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtChargeCodeInput']")); }
        }

        public SingleElementSelector ChargeCodeSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector ChargeCodeAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtChargeAmountInput']")); }
        }

        public SingleElementSelector ChargeCodeDate
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtChargeClaimDateInput']")); }
        }

        public SingleElementSelector CommissionYes
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtContent_wtCommissionYes']")); }
        }

        public SingleElementSelector CommissionTypeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContent_wtCommissionRateTypeInput'] a")); }
        }

        public SingleElementSelector CommissionTypeSearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector CommissionRate
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtRateInput'] input")); }
        }

        public SingleElementSelector CommissionFrequencyDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtPaymentFreqInput'] a")); }
        }

        public SingleElementSelector CommissionFrequencySearch
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector CommissionMinimum
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='MinimumCommissionInput']")); }
        }

        public SingleElementSelector PricingInstructions
        {
            get { return new SingleElementSelector(By.CssSelector("textarea[id*='wtPricingInstructionsInput']")); }
        }

        public SingleElementSelector RegistryCodeDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*=wtRegistryCode_DocId] div")); }
        }

        public SingleElementSelector RegistryCodeSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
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

        public SingleElementSelector AssignToMeButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtAssignToMe']")); }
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
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtApprove']")); }
        }

        public SingleElementSelector InputDoneButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='wtInputDone']")); }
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
        public SingleElementSelector ContinueButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Continue']")); }
        }

        public SingleElementSelector KomgoOptionYes
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='KomgoOptionYes']")); }
        }

        public SingleElementSelector KomgoOriginatedYes
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='KomgoOriginatedOptionYes']")); }
        }
    }
}
