using Project.Tom.Elements;
using Project.Tom.Validators;
using System;
using System.Globalization;
using System.Threading;
using Automation.Common;

namespace Project.Tom.Pages
{
    public class TreasuryPage : Page<TreasurySelectors, TreasuryValidator>
    {
        public void WaitForLoadingMessage()
        {
            bool isLoadingMessageEnabled = false;
            int attempts = 0;
            while (isLoadingMessageEnabled == false && attempts <= 20)
            {
                Thread.Sleep(100);
                attempts++;
                if (this.Map.LoadingMessage.GetAttribute("style").Contains("block"))
                {
                    isLoadingMessageEnabled = true;
                    this.Map.LoadingMessage.Wait.AttributeHasValue("style", "none");
                }
            }
        }

        public void OpenRequestDetails(string id)
        {
            Thread.Sleep(2000);
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            this.Map.RequestId.Format(++indexOfClient).Click();
        }

        public void TypeDealerRate(string rate)
        {
            Thread.Sleep(3000);
            this.Map.DealerRate.Wait.IsClickable();
            this.Map.DealerRate.Click();
            this.Map.DealerRate.SendKeys(rate);
        }

        public void TypeFWRate(string rate)
        {
            Thread.Sleep(3000);
            this.Map.FWRate.Wait.IsClickable();
            this.Map.FWRate.Click();
            this.Map.FWRate.SendKeys(rate);
        }

        public void TypeSWPoint(string rate)
        {
            Thread.Sleep(3000);
            this.Map.SWPoint.Wait.IsClickable();
            this.Map.SWPoint.Click();
            this.Map.SWPoint.SendKeys(rate);
        }

        public void TypeExpiryTime(string time)
        {
            this.Map.ExpiryTime.Clear();
            this.Map.ExpiryTime.SendKeys(time);
            WaitForLoadingMessage();
        }

        public void TypeIndicativePrice(string price)
        {
            this.Map.IndicativePrice.SendKeys(price);
        }

        public void SelectFICurrentCalendarDate()
        {
            string today = DateTime.Now.Date.ToString("dd-MM-yyyy");
            this.Map.FIDatePicker.Wait.IsClickable();
            this.Map.FIDatePicker.Clear();
            this.Map.FIDatePicker.SendKeys(today);
            this.Map.IndicativePrice.Click();
        }

        public void TypeExecutionPrice(string price)
        {
            this.Map.ExecutionPrice.SendKeys(price);
        }

        public void ClearExecutionPrice()
        {
            this.Map.ExecutionPrice.Clear();
        }

        public void TypeNominalExecuted(string price)
        {
            this.Map.NominalExecuted.SendKeys(price);
        }

        public void ClearNominalExecuted()
        {
            this.Map.NominalExecuted.Clear();
        }

        public void TypeExecutionTime(string time)
        {
            this.Map.ExecutionTime.SendKeys(time);
        }

        public void TypeExternalID(string id)
        {
            this.Map.ExternalID.SendKeys(id);
        }

        public void TypeDPO(string dpo)
        {
            this.Map.DPO.SendKeys(dpo);
        }

        public void TypeExecutionRate(string executionRate)
        {
            this.Map.ExecutionRate.SendKeys(executionRate);
        }

        public void ClearExecutionRate()
        {
            this.Map.ExecutionRate.Clear();
        }

        public void TypeExecutedAmount(string executedAmount)
        {
            Thread.Sleep(2000);
            this.Map.ExecutedAmount.SendKeys(executedAmount);
        }

        public void ClearExecutedAmount()
        {
            this.Map.ExecutedAmount.Clear();
        }

        public void TypeCounterparty(string counterParty)
        {
            this.Map.CounterParty.SendKeys(counterParty);
        }

        public void TypeValueDateOptionExercise(string date)
        {
            this.Map.ValueDateOptionExercise.SendKeys(date);
        }

        public void ClearValueDateOptionExercise()
        {
            this.Map.ValueDateOptionExercise.Clear();
        }

        public void TypeExecutionDateOptionExercise(string date)
        {
            this.Map.ExecutionDateOptionExercise.SendKeys(date);
        }

        public void ClearExecutionDateOptionExercise()
        {
            this.Map.ExecutionDateOptionExercise.Clear();
        }

        public void SelectCounterPartyCheckbox(string counterParty)
        {
            this.Map.CounterPartyCheckbox.Wait.IsEnabled();
            this.Map.CounterPartyCheckbox.Click();
            if (counterParty.Equals("NO"))
            {
                this.Map.CounterPartyCheckboxNo.Click();
            }
            else
            {
                this.Map.CounterPartyCheckboxYes.Click();
            }
        }

        public void SelectTradingVenue(string tradingVenue)
        {
            this.Map.TradingVenueDropDown.Assert.IsEnabled();
            this.Map.TradingVenueDropDown.Click();
            this.Map.TradingVenueSearchBox.Assert.IsVisible();
            this.Map.TradingVenueSearchBox.SendKeys(tradingVenue);
            this.Map.TradingVenueList.Click((element) =>
            {
                return element.GetAttribute("textContent") == tradingVenue;
            });
        }

        public void QuoteRate()
        {
            Thread.Sleep(2000);
            this.Map.QuoteButton.Click();
            Thread.Sleep(2000);
        }

        public void SelectQuotedTab()
        {
            this.Map.QuotedTab.Wait.IsClickable();
            Thread.Sleep(1500);
            this.Map.QuotedTab.Click();
            WaitForLoadingMessage();
        }

        public void SelectLimitOrdersTab()
        {
            this.Map.LimitOrdersTab.Wait.IsClickable();
            this.Map.LimitOrdersTab.Click();
        }

        public void SelectFILimitOrdersTab()
        {
            this.Map.RequestTypeHeader.Assert.IsVisible();
            this.Map.LimitOrdersTab.Wait.IsClickable();
            this.Map.LimitOrdersTab.Click();
        }

        public void SelectProcessedTab()
        {
            this.Map.ProcessedTab.Wait.IsClickable();
            this.Map.ProcessedTab.Click();
        }

        public void VerifyProcessedTabDisplayed()
        {
            this.Map.RequestStatus.Assert.IsVisible();
        }

        public void SelectFIProcessedTab()
        {
            this.Map.RequestTypeHeader.Assert.IsVisible();
            this.Map.ProcessedTab.Click();
        }

        public void SelectFIProduct()
        {
            this.Map.FIMenuItem.Click();
        }

        public void ExpireImmediately()
		{
            this.Map.ExipireImmediately.Wait.IsClickable();
            this.Map.ExipireImmediately.Click();
		}

		public void NoQuote()
		{
            //Thread.Sleep(2000);
            this.Map.NoQuote.Wait.IsClickable();
            this.Map.NoQuote.Click();
            WaitForLoadingMessage();
        }

        public void Reject()
        {
            //Thread.Sleep(2000);
            this.Map.Reject.Wait.IsClickable();
            this.Map.Reject.Click();
            WaitForLoadingMessage();
        }

        public void Accept()
        {
            //Thread.Sleep(2000);
            this.Map.Accept.Wait.IsClickable();
            this.Map.Accept.Click();
            WaitForLoadingMessage();
        }

        public void Approve()
        {
            //Thread.Sleep(2000);
            this.Map.Approve.Wait.IsClickable();
            this.Map.Approve.Click();
            WaitForLoadingMessage();
        }

        public void Modify()
		{
            //Thread.Sleep(2000);
            this.Map.Modify.Wait.IsClickable();
            this.Map.Modify.Click();
            WaitForLoadingMessage();
        }

        public void Cancel()
        {
            Thread.Sleep(2000);
            this.Map.Cancel.Click();
        }


        public void Execute()
        {
            Thread.Sleep(2000);
            this.Map.Execute.Click();
            Thread.Sleep(1000);
        }

        public void EnterRemark(string remark)
        {
            this.Map.TRRemark.Wait.IsClickable();
            this.Map.TRRemark.SendKeys(remark);
        }

        public void ApproveReversal()
        {
            this.Map.ApproveReversal.Wait.IsClickable();
            this.Map.ApproveReversal.Click();
        }

		public void RejectReversal()
		{
            this.Map.RejectReversal.Wait.IsClickable();
            this.Map.RejectReversal.Click();
		}

        public void DownloadExcelFile()
        {
            this.Map.DownloadExcelButton.Click();
        }

        public string GetOrderTime(string orderId)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == orderId;
            });

            return this.Map.OrderTime.Format(++indexOfClient).Text;
        }

        public string GetFXOrderTime(string orderId)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == orderId;
            });

           return this.Map.OrderTimeFX.Format(++indexOfClient).Text;
        }

        public void TypeExecutionDate(string date)
        {
            this.Map.ExecutionDate.Wait.IsClickable();
            this.Map.ExecutionDate.SendKeys(date);
        }

        public void ClearExecutionDate()
        {
            this.Map.ExecutionDate.Wait.IsClickable();
            this.Map.ExecutionDate.Clear();
        }
    }
}