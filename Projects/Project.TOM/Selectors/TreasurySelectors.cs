﻿using Automation.Common;
using OpenQA.Selenium;

namespace Project.Tom.Elements
{
    public class TreasurySelectors
    {
        public MultipleElementSelector<SingleElementSelector> IdList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("tr>td:nth-child(1)")); }
        }

        public SingleElementSelector FIRequestSequence
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(2)")); }
        }

        public SingleElementSelector RequestStatus
		{
			get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(20)")); }
		}

        public SingleElementSelector FIRequestStatus
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(23)")); }
        }

        public SingleElementSelector Department
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(5)")); }
        }

        public SingleElementSelector RequestType
        {
            get { return new SingleElementSelector(By.CssSelector("tbody > tr:nth-child({0}) > td:nth-child(2)")); }
        }

        public SingleElementSelector RequestTypeHeader
        {
            get { return new SingleElementSelector(By.CssSelector("table[id*='TR_Orders'] > thead > tr > th:nth-child(2)")); }
        }

        public SingleElementSelector OrderType
		{
			get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(5)")); }
		}

        public SingleElementSelector RequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1) a")); }
        }

        public SingleElementSelector ProcessedRequestId
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child({0})>td:nth-child(1)")); }
        }

        public SingleElementSelector DealerRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputSpotRate']")); }
        }

        public SingleElementSelector FWRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputForwardRate']")); }
        }

        public SingleElementSelector SWPoint
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputSwapRate']")); }
        }

        public SingleElementSelector ExpiryTime
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExpiryTimeInput']")); }
        }

        public SingleElementSelector IndicativePrice
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputIndicativePrice']")); }
        }

        public SingleElementSelector ExecutionPrice
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='InputExecutionPrice']")); }
        }

        public SingleElementSelector ValueDate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ValueDateInput']")); }
        }

        public SingleElementSelector NominalExecuted
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='NominalExecutedInput']")); }
        }

        public SingleElementSelector NominalRemaining
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='NominalRemainingInput']")); }
        }

        public SingleElementSelector ExecutionTime
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExecutionTimeInput']")); }
        }

        public SingleElementSelector ExecutionDate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExecutionDateInput']")); }
        }

        public SingleElementSelector ExternalID
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExternalIDInput']")); }
        }

        public SingleElementSelector DPO
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='DPOInput']")); }
        }

        public SingleElementSelector ExecutionRate
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExecutionRate']")); }
        }

        public SingleElementSelector ExecutedAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='ExecutedAmount']")); }
        }

        public SingleElementSelector RemainingAmount
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='AmountRemaining']")); }
        }

        public SingleElementSelector TradingVenueSearchBox
        {
            // requires attention in case CSS changes
            get { return new SingleElementSelector(By.XPath("(//div[contains(@style, 'display: block;')]/div/input[contains(@class, 'select2-input')])")); }
        }

        public SingleElementSelector TradingVenueDropDown
        {
            get { return new SingleElementSelector(By.XPath("//div[contains(@id, 'wtInputTradingVenue') and contains(@class, 'select2-container')]")); }
        }

        public MultipleElementSelector<SingleElementSelector> TradingVenueList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("#select2-drop .select2-results")); }
        }

        public SingleElementSelector FIDatePicker
        {
            get { return new SingleElementSelector(By.CssSelector("input[placeholder='DD-MM-YYYY'][id*='wtValueDateInput']")); }
        }

        public SingleElementSelector FIDatePickerDates
        {
            get { return new SingleElementSelector(By.CssSelector("div.pika-time-container > div")); }
        }

        public SingleElementSelector CounterParty
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='CounterpartyInput']")); }
        }

        public SingleElementSelector ValueDateOptionExercise
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='OptionExerciseValueDateInput']")); }
        }

        public SingleElementSelector ExecutionDateOptionExercise
        {
            get { return new SingleElementSelector(By.CssSelector("input[name*='OptionExerciseExecutionDateInput']")); }
        }

        public SingleElementSelector CounterPartyCheckbox
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='OptionExerciseCounterpartyCheckbox']>div:nth-child(2)>select")); }
        }

        public SingleElementSelector CounterPartyCheckboxYes
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='OptionExerciseCounterpartyCheckbox']>div:nth-child(2)>select>option:nth-child(1)")); }
        }

        public SingleElementSelector CounterPartyCheckboxNo
        {
            get { return new SingleElementSelector(By.CssSelector("div[id*='OptionExerciseCounterpartyCheckbox']>div:nth-child(2)>select>option:nth-child(2)")); }
        }

        public SingleElementSelector QuoteButton
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Quote']")); }
        }

        public SingleElementSelector QuotedTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(2)")); }
        }

        public SingleElementSelector LimitOrdersTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(3)")); }
        }

        public SingleElementSelector ProcessedTab
        {
            get { return new SingleElementSelector(By.CssSelector(".ButtonGroup_button.Button:nth-child(4)")); }
        }

        public SingleElementSelector TimeLeft
		{
			get { return new SingleElementSelector(By.CssSelector("span[id*='DisplayTimer']")); }
		}

		public SingleElementSelector ExipireImmediately
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Expire Immediately']")); }
		}

		public SingleElementSelector NoQuote
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='No Quote']")); }
		}

        public SingleElementSelector Reject
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Reject']")); }
        }

        public SingleElementSelector Accept
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Accept']")); }
        }

        public SingleElementSelector Approve
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Approve']")); }
        }

        public SingleElementSelector Cancel
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Cancel']")); }
        }

        public SingleElementSelector Modify
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Modify']")); }
		}

        public SingleElementSelector Execute
        {
            get { return new SingleElementSelector(By.CssSelector("input[value='Execute']")); }
        }

        public SingleElementSelector RequestSummaryBuy
		{
			get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(2)>div:nth-child(2)")); }
		}

        public SingleElementSelector RequestSummarySell
		{
			get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(3)>div:nth-child(2)")); }
		}

        public SingleElementSelector RequestSummaryBuyInitial
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(3) .ColFirst>div[id*='Column1']>div:nth-child(2)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummarySellInitial
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(3) .ColFirst>div[id*='Column1']>div:nth-child(3)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryBuyChanged
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(1) .ColFirst>div[id*='Column1']>div:nth-child(2)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummarySellChanged
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(1) .ColFirst>div[id*='Column1']>div:nth-child(3)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryCurrency
		{
			get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(1)>div:nth-child(2)")); }
		}

        public SingleElementSelector RequestSummaryCurrencyInitial
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(3) .ColFirst>div[id*='Column1']>div:nth-child(1)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryCurrencyChanged
        {
            get { return new SingleElementSelector(By.CssSelector(".Section_content>div:nth-child(1) .ColFirst>div[id*='Column1']>div:nth-child(1)>div:nth-child(2)")); }
        }

        public SingleElementSelector RequestSummaryDate
		{
			get { return new SingleElementSelector(By.CssSelector(".ColLast>div>div[id*='MarketOrderContainer']>div:nth-child(1)>div:nth-child(2)")); }
		}

		public SingleElementSelector RequestSummaryQuote
		{
			get { return new SingleElementSelector(By.CssSelector(".ColLast>div>div[id*='IsOrderQuoted']>div:nth-child(1)>div:nth-child(2)")); }
		}

        public SingleElementSelector FIRequestSummarySecurityID
        {
            get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(1)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummarySecurityName
        {
            get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(2)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummarySecurityISIN
        {
            get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(3)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryMaturity
        {
            get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(4)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryCouponRate
        {
            get { return new SingleElementSelector(By.CssSelector(".ColFirst>div[id*='Column1']>div:nth-child(5)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryNominal
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(1)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryDate
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(2)>div:nth-child(2)>div")); }
        }

        public SingleElementSelector FIRequestSummaryLimitPrice
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(3)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryOrderType
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(4)>div:nth-child(2)")); }
        }

        public SingleElementSelector FXSPRequestSummaryOrderType
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(3)>div:nth-child(2)")); }
        }

        public SingleElementSelector FXSPRequestSummaryLimitRate
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div[id*='LimitRate']>div:nth-child(2)")); }
        }

        public SingleElementSelector FXSPRequestSummaryLimitType
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div[id*='LimitType']>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryLimitExpiry
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(5)>div:nth-child(2)")); }
        }

        public SingleElementSelector FIRequestSummaryPartialExecution
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(6)>div:nth-child(2)")); }
        }

        public SingleElementSelector FXSPRequestSummaryPartialExecution
        {
            get { return new SingleElementSelector(By.CssSelector(".ColLast>div[id*='Column2']>div>div:nth-child(5)>div:nth-child(2)")); }
        }

        public SingleElementSelector FORemark
		{
			get { return new SingleElementSelector(By.CssSelector("input[id*='InputFORemark']")); }
		}

        public SingleElementSelector FORemarkChanged
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='InputFORemark2']")); }
        }

        public SingleElementSelector DealerRateChanged
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='InputPreviousDealerRate']")); }
        }

        public SingleElementSelector TRRemark
		{
			get { return new SingleElementSelector(By.CssSelector("input[id*='InputTRRemark']")); }
		}

		public SingleElementSelector ApproveReversal
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Approve']")); }
		}

		public SingleElementSelector RejectReversal
		{
			get { return new SingleElementSelector(By.CssSelector("input[value='Reject']")); }
		}

        public SingleElementSelector DownloadExcelButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='ExportLink']")); }
        }

        public SingleElementSelector OrderTime
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(22)")); }
        }

        public SingleElementSelector OrderTimeFX
        {
            get { return new SingleElementSelector(By.CssSelector("tbody>tr:nth-child({0})>td:nth-child(29)")); }
        }

        public SingleElementSelector ValidationMessage
        {
            get { return new SingleElementSelector(By.CssSelector(".Feedback_Message_Text")); }
        }

        public SingleElementSelector FIMenuItem
        {
            get { return new SingleElementSelector(By.CssSelector("a[id*='FI']")); }
        }

        public SingleElementSelector LoadingMessage
        {
            get { return new SingleElementSelector(By.CssSelector("div[class*= 'Feedback_AjaxWait']")); }
        }
    }
}