﻿using Automation.Common;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace Project.Tom.Elements
{
    public class RequestRateSelectors
    {
        public SingleElementSelector CustomerName
        {
            get { return new SingleElementSelector(By.CssSelector("input[placeholder='Search by Customer Name, Mnemonic or T24 Customer ID']")); }
        }

        public SingleElementSelector FilledCustomerName
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='wtCustomerInput']")); }
        }

        public SingleElementSelector Security
        {
            get { return new SingleElementSelector(By.CssSelector("input[placeholder='Type to search by Security Name']")); }
        }

        public SingleElementSelector NewTextSecurity
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='wtInputNewSecurityText']")); }
        }

        public SingleElementSelector NewSecurity
        {
            get { return new SingleElementSelector(By.CssSelector(".FlexContainerStart input[name*='wtInputIsNewSecurity']")); }
        }

        public SingleElementSelector SPDatePicker
		{
			get { return new SingleElementSelector(By.CssSelector("input[name*='ValueDateInputSpot']")); }
		}

		public SingleElementSelector FWDatePicker
		{
			get { return new SingleElementSelector(By.CssSelector("input[name*='ValueDateInputForward']")); }
		}

        public SingleElementSelector FIDatePicker
        {
            get { return new SingleElementSelector(By.CssSelector("input[placeholder='DD-MM-YYYY'][id*='wtValueDateInput']")); }
        }

        public SingleElementSelector ValueDate
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtValueDateInput']")); }
        }

        public SingleElementSelector DatePickerSelectedDate
		{
			get { return new SingleElementSelector(By.CssSelector(".pika-single:not(.is-hidden) td.is-selected")); }
		}

		public MultipleElementSelector<SingleElementSelector> DatePickerDates
		{
			get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".pika-single:not(.is-hidden) td:not(.is-disabled)")); }
		}

        //temporary solution until a proper css selector will be found 
        public MultipleElementSelector<SingleElementSelector> FIDatePickerDates
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".Calendar-day-selected:nth-child(1)")); }
        }

        public SingleElementSelector SPSummaryDate
		{
            get { return new SingleElementSelector(By.CssSelector("div[id*='valueDateSP'] > div:nth-child(2) > span")); }
		}

		public SingleElementSelector FWSummaryDate
		{
            get { return new SingleElementSelector(By.CssSelector("div[id*='valueDateFW'] > div:nth-child(2) > span")); }
        }

        public SingleElementSelector LimitExpiryDate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='wtLimitExpiryDateInput']")); }
        }

        public SingleElementSelector LimitExpiryTime
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='wtExpiryTimeInput']")); }
        }

        public SingleElementSelector NotificationMessage
        {
            get { return new SingleElementSelector(By.CssSelector(".Feedback_Message_Text")); }
        }

        public SingleElementSelector AmountField
        {
            get { return new SingleElementSelector(By.CssSelector(".OSInline:not(.Searchbox_Wrapper)>input[type=\'text\']")); }
        }

        public SingleElementSelector OrderTypeSearchBox
        {
            // requires attention in case CSS changes
            get { return new SingleElementSelector(By.XPath("(//div[contains(@style, 'display: block;')]/div/input[contains(@class, 'select2-input')])")); }
        }

        public SingleElementSelector OrderTypeDropDown
        {
            get { return new SingleElementSelector(By.XPath("//div[contains(@id, 'wtinputLimitOrderType') and contains(@class, 'select2-container ')]")); }
        }

        public MultipleElementSelector<SingleElementSelector> OrderTypeList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public SingleElementSelector OrderTypeSelectedItem
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtinputLimitOrderType'] a.select2-choice")); }
        }

        public SingleElementSelector LimitPrice
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='inputLimitPrice']")); }
        }

        public SingleElementSelector LimitRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='inputLimitRate']")); }
        }

        public SingleElementSelector OptionExercise
        {
            get { return new SingleElementSelector(By.CssSelector(".FlexContainerStart input[name*='InputIsOptionExercise']")); }
        }

        public SingleElementSelector FXOptionRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='FXRateInput']")); }
        }

        public SingleElementSelector OptionID
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='OptionIdInput']")); }
        }

        public SingleElementSelector RequestRateButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Request Rate\']")); }
        }

        public SingleElementSelector RequestPriceButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Request Price\']")); }
        }

        public SingleElementSelector PlaceOrderButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Place Order\']")); }
        }

        public SingleElementSelector RequestApprovalButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Request Approval\']")); }
        }

        public SingleElementSelector CancelButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Cancel\']")); }
        }

        public SingleElementSelector BackButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Back\']")); }
        }

        public SingleElementSelector ModifyButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Modify\']")); }
        }

		public SingleElementSelector CopyButton
		{
			get { return new SingleElementSelector(By.CssSelector(".fa-copy")); }
		}

        public SingleElementSelector AcceptButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Accept\']")); }
        }

        public SingleElementSelector BookButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Book\']")); }
        }

		public SingleElementSelector ReverseRemark
		{
			get { return new SingleElementSelector(By.CssSelector("input[name*='RemarkInput'].Mandatory")); }
		}

		public SingleElementSelector ReverseButton
		{
			get { return new SingleElementSelector(By.CssSelector("input[value=\'Reverse\']")); }
		}

        public SingleElementSelector RebookButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value=\'Rebook\']")); }
        }

        public SingleElementSelector RequoteButton
		{
			get { return new SingleElementSelector(By.CssSelector("input[value=\'Requote\']")); }
		}

        public SingleElementSelector CustomerNameFromTheList
        {
            get { return new SingleElementSelector(By.CssSelector(".os-internal-ui-autocomplete>li>a")); }
        }

        public SingleElementSelector SecurityFromTheList (string security)
        {
            return new SingleElementSelector(By.XPath("//strong[text()[contains(.,'" + security + "')]]"));
        }

        public SingleElementSelector SecurityISINFromTheList (string securityISIN)
        {
            return new SingleElementSelector(By.XPath("//ui-autocomplete-item[text()[contains(.,'" + securityISIN + "')]]"));
        }

        public SingleElementSelector CurrencyPairDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtCurrencyPairInput']")); }
        }

		public SingleElementSelector CurrencyPairDropDownDisabled
		{
            get { return new SingleElementSelector(By.XPath("//div[contains(@id, 'wtCurrencyPairInput') and contains(@class, 'select2-container-disabled')]")); }
        }

        public SingleElementSelector DecisionMakerDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='DecisionMakerDropDownMenu']")); }
        }

        public SingleElementSelector ChannelDisabled
        {
            get { return new SingleElementSelector(By.XPath("//div[contains(@id, 'wtChannelDropDownMenu') and contains(@class, 'select2-container-disabled')]")); }
        }

        public SingleElementSelector OtherChannel
        {
            get { return new SingleElementSelector(By.CssSelector(".FlexContainerStart input[name*='wtOtherOption']")); }
        }

        public MultipleElementSelector<SingleElementSelector> CurrencyPairList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public MultipleElementSelector<SingleElementSelector> DecisionMakerList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public ToggleButtonsSelector ButtonList
        {
            get {  return new ToggleButtonsSelector(By.CssSelector(".OSInline label")); }
        }

		public ToggleButtonsSelector DisabledButtonList
		{
			get { return new ToggleButtonsSelector(By.CssSelector(".OSInline>div>label.Button.disabled")); }
		}

        public SingleElementSelector CurrencyPairSearchBox
        {
            // requires attention in case CSS changes
            get { return new SingleElementSelector(By.XPath("(//div[contains(@style, 'display: block;')]/div/input[contains(@class, 'select2-input')])")); }
        }

        public SingleElementSelector DecisionMakerSearchBox
        {
            // requires attention in case CSS changes
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public MultipleElementSelector<SingleElementSelector> ClientsList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(3)")); }
        }

        public MultipleElementSelector<SingleElementSelector> FIClientsList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(3)")); }
        }

        public MultipleElementSelector<SingleElementSelector> IdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(1)")); }
        }

        public SingleElementSelector RequestStatus
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(18)")); }
        }

        public SingleElementSelector FIRequestStatus
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(13)")); }
        }

        public SingleElementSelector FIRequestSequence
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(2)")); }
        }

        public SingleElementSelector RequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1) a")); }
        }         

        public SingleElementSelector RequestSummaryCustomer
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(1)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryDecisionMaker
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(2)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryBuy
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SummaryBuyCurrencyAndAmount]")); }
        }

        public SingleElementSelector RequestSummaryBuySW1
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(3)>div[class*='ThemeGrid_Width']:nth-child(2)>span:nth-child(1)")); }
        }

        public SingleElementSelector RequestSummaryBuySW2
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(3)>div[class*='ThemeGrid_Width']:nth-child(2)>span:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummarySell
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SummarySellCurrencyAndAmount]")); }
        }
        public SingleElementSelector RequestSummarySellSW1
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(4)>div[class*='ThemeGrid_Width']:nth-child(2)>span:nth-child(1)")); }
        }

        public SingleElementSelector RequestSummarySellSW2
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(4)>div[class*='ThemeGrid_Width']:nth-child(2)>span:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SummaryValueDate]")); }
        }

        public SingleElementSelector RequestSummaryChannel
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(10)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummarySecurityID
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(4)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummarySecurityName
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(5)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummarySecurityISIN
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(6)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryMaturity
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(7)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryCouponRate
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(8)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryNominal
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(11)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }
        //div[id*=_wtNominalContainer] div:nth-child(2)
        public SingleElementSelector FIRequestSummaryLimitPrice
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(13)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryLimitExpiryTime
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(14)>div[class*='ThemeGrid_Width']:nth-child(2)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryLimitExpiryDate
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(14)>div[class*='ThemeGrid_Width']:nth-child(2)>div:nth-child(1)")); }
        }

        public SingleElementSelector FIRequestSummaryChannel
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(15)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryIndicativePrice
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContainerIndicativePrice'] div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryExecutionPrice
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContainerExecutionPrice'] div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryCustomerPrice
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtCustomerPriceInput']")); }
        }

        public SingleElementSelector FIRequestSummaryID
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtSecurityIdentifierInput']")); }
        }

        public SingleElementSelector FIRequestSummaryISIN
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='wtSecurityISINInput']")); }
        }

        public SingleElementSelector FIRequestSummaryDateColor
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(10)>div[class*='ThemeGrid_Width']:nth-child(2)>span")); }
        }

        public SingleElementSelector FIRequestSummaryDate
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(10)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryFXOptionRate
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(11)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryOptionID
        {
            get { return new SingleElementSelector(By.CssSelector(".RequestSummary_Wrapper>div div:nth-child(12)>div[class*='ThemeGrid_Width']:nth-child(2)")); }
        }

        public SingleElementSelector FITodaysRequestDateColor
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(9)>div>span")); }
        }

        public SingleElementSelector CustomerRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputCustomerRate']")); }
        }

        public SingleElementSelector CustomerSPRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputCustomerSpotRate']")); }
        }

        public SingleElementSelector CustomerFWRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputCustomerForwardRate']")); }
        }

        public SingleElementSelector CustomerSWPoint
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputCustomerSwapPoint']")); }
        }

        public SingleElementSelector DealerSPRate
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='DealerContainer']>div:nth-child(2)>div:nth-child(2)>span")); }
        }

        public SingleElementSelector ProfitLoss
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='CustomerContainer']>div:nth-child(6)")); }
        }

        public SingleElementSelector PortofolioDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='Portfolio'] select")); }
        }

        public MultipleElementSelector<SingleElementSelector> PortofolioList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("div[id*='Portfolio'] select option")); }
        }

		public SingleElementSelector BuyAccountsDropdown
		{
			get { return new SingleElementSelector(By.CssSelector("div[id*='BuyAccountNumber'] select")); }
		}

		public MultipleElementSelector<SingleElementSelector> BuyAccounts
		{
			get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("div[id*='BuyAccountNumber'] option")); }
		}

		public MultipleElementSelector<SingleElementSelector> BuyAccountsEmpty
		{
			get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("div[id*='BuyAccountNumber'] label")); }
		}

		public SingleElementSelector SellAccountsDropdown
		{
			get { return new SingleElementSelector(By.CssSelector("div[id*='SellAccountNumber'] select")); }
		}

		public MultipleElementSelector<SingleElementSelector> SellAccounts
		{
			get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("div[id*='SellAccountNumber'] option")); }
		}

		public SingleElementSelector SellAccountsEmpty
		{
			get { return new SingleElementSelector(By.CssSelector("div[id*='SellAccountNumber'] label")); }
		}

		public SingleElementSelector FWMenuItem
		{
			get { return new SingleElementSelector(By.CssSelector("a[id*='FW']")); }
		}

		public SingleElementSelector SWMenuItem
		{
			get { return new SingleElementSelector(By.CssSelector("a[id*='SW']")); }
		}

        public SingleElementSelector FIMenuItem
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='FI']")); }
        }

        public SingleElementSelector OrderDetailsTitle
		{
			get { return new SingleElementSelector(By.CssSelector("div[id*='OrderDetails']>div>span.Bold")); }
		}

		public SingleElementSelector VolkerRule
		{
			get { return new SingleElementSelector(By.CssSelector(".MainPopup>div>div:nth-child(1)")); }
		}

        public SingleElementSelector IFrame
		{
			get { return new SingleElementSelector(By.CssSelector("iframe")); }
		}

		public SingleElementSelector AcceptVolkerRule
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Ok']")); }
		}

        public SingleElementSelector CancelVolkerRule
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Cancel']")); }
        }

        public SingleElementSelector Residence
		{
			get { return new SingleElementSelector(By.CssSelector("span[id*='Residence']")); }
		}

        public SingleElementSelector CustomerRateExcessOkButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Ok']")); }
        }

        public SingleElementSelector CustomerRateExcessCancelButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Cancel']")); }
        }

        public SingleElementSelector CustomerRateExcess
        {
            get { return new SingleElementSelector(By.CssSelector(".MainPopup>div>div:nth-child(1)")); }
        }

        public SingleElementSelector ReversePopup
        {
            get { return new SingleElementSelector(By.CssSelector(".MainPopup>div>div:nth-child(1)")); }
        }

        public SingleElementSelector ReverseOkButton
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Ok']")); }
		}

        public SingleElementSelector ReverseCancelButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Cancel']")); }
        }

        public SingleElementSelector ChannelSearchBox
        {
            // requires attention in case CSS changes
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector ChannelDropDown
        {
            get { return new SingleElementSelector(By.XPath("//div[contains(@id, 'wtChannelDropDownMenu') and contains(@class, 'select2-container ')]")); }
        }

        public MultipleElementSelector<SingleElementSelector> ChannelList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public SingleElementSelector AncillaryServiceDropDown
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtAncillaryService']")); }
        }

        public MultipleElementSelector<SingleElementSelector> AncillaryServiceList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public SingleElementSelector AncillaryServiceSearchBox
        {
            get { return new SingleElementSelector(By.CssSelector("#select2-drop > .select2-search > input")); }
        }

        public SingleElementSelector LimitOrdersTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroupLikeTab>div>label[id*='wtRadioButtonText2']")); }
        }

        public SingleElementSelector TodaysRequestsTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroupLikeTab>div>label[id$='wtRadioButtonText']")); }
        }

        public SingleElementSelector NominalExecuted
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContainerNominalExecuted']>div:nth-child(2)")); }
        }

        public SingleElementSelector NominalRemaining
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='wtContainerRemainingNominal']>div:nth-child(2)")); }
        }

        public SingleElementSelector ValidationMessage
        {
            get { return new SingleElementSelector(By.CssSelector(".Feedback_Message_Text")); }
        }

        public SingleElementSelector LoadingMessage
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_AjaxWait']")); }
        }

        public SingleElementSelector Notification
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_Message_Wrapper']")); }
        }
    }
}