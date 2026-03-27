using Automation.Common;
using Project.Tom.Elements;
using Project.Tom.Validators;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using NUnit.Framework.Legacy;
using System.Net.Http.Headers;

namespace Project.Tom.Pages
{
    public class RequestRatePage : Page<RequestRateSelectors, RequestRateValidator>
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

        public void WaitForNotification()
        {
            bool isNotificationEnabled = false;
            int attempts = 0;
            while (isNotificationEnabled == false && attempts <= 50)
            {
                Thread.Sleep(100);
                attempts++;
                this.Map.Notification.Wait.AttributeHasValue("style", "block");
                if (this.Map.Notification.GetAttribute("style").Contains("block"))
                {
                    isNotificationEnabled = true;
                }
            }
        }

        public void TypeCustomerName(string customerName)
        {
            this.Map.CustomerName.SendKeys(customerName);
        }

        public void TypeSecurity(string security)
        {
            this.Map.Security.SendKeys(security);
        }

        public void ClearSecurity()
        {
            this.Map.Security.Clear();
        }

        public void SelectSecurity(string security)
        {
            this.Map.SecurityFromTheList(security).Click();
        }

        public void SelectSecurityISIN(string securityISIN)
        {
            this.Map.SecurityISINFromTheList(securityISIN).Click();
        }

        public void SelectNewSecurity()
        {
            this.Map.NewSecurity.Click();
        }

        public void TypeNewSecurity(string security)
        {
            this.Map.NewTextSecurity.SendKeys(security);
        }

        public void ClearCustomerName()
        {
            this.Map.FilledCustomerName.Clear();
        }

        public void FillInAmount(string amount)
        {
            int amountInt = Int32.Parse(amount);
            string formattedAmount = string.Format("{0:0,0}", amountInt);

            string textInsideAmountField = this.Map.AmountField.GetAttribute("value");
            if (textInsideAmountField.Length != 0)
            {
                this.Map.AmountField.Clear();
            }
            this.Map.AmountField.SendKeys(formattedAmount);
        }

        public void ClearAmount()
        {
            this.Map.AmountField.Clear();
        }

        public void FillInAmountAbbreviation(string amount)
        {
            string textInsideAmountField = this.Map.AmountField.GetAttribute("value");
            if (textInsideAmountField.Length != 0)
            {
                this.Map.AmountField.Clear();
            }

            // Wait disabled because of particular case with amount abbreviation.
            // TODO: Fix this in the framework.
            System.Threading.Thread.Sleep(1000);
            this.Map.AmountField.SendKeys(amount, null, false);
        }

        public void SelectCustomerName()
        {
            this.Map.CustomerNameFromTheList.Click();
            // Waiting for the Order Details fields to be enabled
            Thread.Sleep(1500);
        }

        public void TypeLimitPrice(string limitPrice)
        {
            this.Map.LimitPrice.SendKeys(limitPrice);
        }

        public void TypeLimitRate(string limitRate)
        {
            this.Map.LimitRate.SendKeys(limitRate);
        }

        public void SelectOrderType(string orderType)
        {
            this.Map.OrderTypeDropDown.Assert.IsEnabled();
            this.Map.OrderTypeDropDown.Click();
            this.Map.OrderTypeSearchBox.Assert.IsVisible();
            this.Map.OrderTypeSearchBox.SendKeys(orderType);
            this.Map.OrderTypeList.Click((element) =>
            {
                return element.GetAttribute("textContent") == orderType;
            });
        }

        public void SelectFWCalendarDate(double days)
        {
            this.Map.ValueDate.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.ValueDate.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            var defaultDateTomorrow = defaultDate.AddDays(days);
            string day = defaultDateTomorrow.Day.ToString();

            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectFWCalendarDateSW(double days)
        {
            this.Map.FWDatePicker.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.FWDatePicker.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            var defaultDateTomorrow = defaultDate.AddDays(days);
            string day = defaultDateTomorrow.Day.ToString();

            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectSPCalendarDate(double days)
        {
            this.Map.SPDatePicker.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.SPDatePicker.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            var defaultDateTomorrow = defaultDate.AddDays(days);
            string day = defaultDateTomorrow.Day.ToString();

            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectFICurrentCalendarDate()
        {
            this.Map.FIDatePicker.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.FIDatePicker.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            string day = defaultDate.Day.ToString();

            //select current day from the calendar
            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectFICurrentCalendarLimitExpiryDate()
        {
            this.Map.LimitExpiryDate.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.LimitExpiryDate.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            string day = defaultDate.Day.ToString();

            //select current day from the calendar
            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectSPDateAfterFWDate()
        {
            this.Map.SPDatePicker.Click();
            var defaultDate = (DateTime.ParseExact(this.Map.SPDatePicker.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            var defaultDateTomorrow = defaultDate.AddDays(2);
            string day = defaultDateTomorrow.Day.ToString();

            this.Map.DatePickerDates.Click((element) =>
            {
                return element.Text == day;
            });
        }

        public void SelectOptionExercise()
        {
            this.Map.OptionExercise.Click();
        }

        public void TypeFXOptionRate(string optionRate)
        {
            this.Map.FXOptionRate.SendKeys(optionRate);
        }

        public void TypeOptionID(string optionID)
        {
            this.Map.OptionID.SendKeys(optionID);
        }

        public void RequestRate()
        {
            this.Map.RequestRateButton.Click();
            ClassicAssert.IsTrue(this.Map.NotificationMessage.Assert.IsVisible(), "Request not sent.");
        }

        public void RequestPrice()
        {
            this.Map.RequestPriceButton.Click();
            ClassicAssert.IsTrue(this.Map.NotificationMessage.Assert.IsVisible(), "Request not sent.");
        }

        public void PlaceOrder()
        {
            Thread.Sleep(500);
            this.Map.PlaceOrderButton.Click();
            ClassicAssert.IsTrue(this.Map.NotificationMessage.Assert.IsVisible(), "Request not sent.");
        }

        public void RequestApproval()
        {
            this.Map.RequestApprovalButton.Wait.IsClickable();
            this.Map.RequestApprovalButton.Click();
            this.Map.NotificationMessage.Wait.IsVisible();
            ClassicAssert.IsTrue(this.Map.NotificationMessage.Assert.IsVisible(), "Request not sent.");
        }

        public void SelectCurrencyPair(string currency)
        {
            this.Map.CurrencyPairDropDown.Wait.IsEnabled();
            Thread.Sleep(1500);
            this.Map.CurrencyPairDropDown.Click();
            this.Map.CurrencyPairSearchBox.Wait.IsClickable();
            this.Map.CurrencyPairSearchBox.SendKeys(currency);
            this.Map.CurrencyPairList.Click((element) =>
            {
                return element.GetAttribute("textContent") == currency;
            });
        }

        public void SelectDecisionMaker(string decisionMaker)
        {
            this.Map.DecisionMakerDropDown.Wait.IsEnabled();
            Thread.Sleep(1000);
            this.Map.DecisionMakerDropDown.Click();
            this.Map.DecisionMakerSearchBox.Wait.IsClickable();
            this.Map.DecisionMakerSearchBox.SendKeys(decisionMaker);
            this.Map.DecisionMakerList.Click((element) =>
            {
                return element.GetAttribute("textContent").Contains(decisionMaker);
            });
        }

        public void SelectAncillaryService(string ancillaryService)
        {
            this.Map.AncillaryServiceDropDown.Wait.IsClickable();
            Thread.Sleep(1000);
            this.Map.AncillaryServiceDropDown.Click();
            this.Map.AncillaryServiceSearchBox.Wait.IsClickable();
            this.Map.AncillaryServiceSearchBox.SendKeys(ancillaryService);
            this.Map.AncillaryServiceList.Click((element) =>
            {
                return element.GetAttribute("textContent").Contains(ancillaryService);
            });
        }

        public void RequestPriceButtonEnabled()
        {
            this.Map.RequestPriceButton.Wait.IsEnabled();
        }

        public void PlaceOrderButtonEnabled()
        {
            this.Map.PlaceOrderButton.Wait.IsEnabled();
        }

        public void SelectButton(string button)
        {
            this.Map.ButtonList.Click((element) =>
            {
                return element.Text == button;
            });
        }

        public void CancelRate()
        {
            this.Map.CancelButton.Click();
        }

        public void ModifyRate()
        {
            this.Map.ModifyButton.Click();
        }

        public void AcceptRate()
        {
            this.Map.AcceptButton.Click();
        }

        public void BookRate()
        {
            this.Map.BookButton.Click();
        }

        public void ReverseOrder()
        {
            this.Map.ReverseButton.Click();
        }

        public void RebookOrder()
        {
            this.Map.RebookButton.Click();
        }

        public void CopyRate()
        {
            this.Map.CopyButton.Click();
        }

        public void RequoteRate()
        {
            this.Map.RequoteButton.Click();
            this.Map.RequoteButton.Wait.IsNotVisible();
            Thread.Sleep(1000);
        }

        public void OpenRequestDetails(string clientName)
        {
            int indexOfClient = this.Map.ClientsList.IndexOf((element) =>
            {
                return element.Text == clientName;
            });

            this.Map.RequestId.Format(++indexOfClient).Click();
        }

        public void OpenRequestDetailsById(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            this.Map.RequestId.Format(++indexOfClient).Click();
        }

        public void OpenRequestDetailsByIdAndSequence(string id, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;
            int sequenceIndexOfClient = newIndexOfClient + sequence - 1;

            this.Map.RequestId.Format(sequenceIndexOfClient).Click();
        }

        // public string GenerateRequest(int Amount, string user = "YonderGMS", string customer = "NEW SAM CORPORATE CUSTOMER FROM GMS", string csold = "TST", string cbuy = "AUT", string isAncillary = "false")
        // {
        //     var request = TomUnitTest.Init(user).CreateSPOrder(
        //         new Dictionary<string, string>() {
        //             {"CustomerName", customer},
        //             {"CurrencySold", csold},
        //             {"CurrencyBought", cbuy},
        //             {"Amount", Amount.ToString()},
        //             {"FrontOfficer", user},
        //             {"isAncillaryService", isAncillary}
        //         }
        //     );

        //     string orderNumber = request["OrderSequenceNumber"];
        //     return orderNumber?? string.Empty;
        // }

        public async Task<string> GenerateRequest(
            int amount,
            string user = "YonderGMS",
            string customer = "NEW SAM CORPORATE CUSTOMER FROM GMS",
            string csold = "TST",
            string cbuy = "AUT",
            string isAncillary = "false")
        {
            HttpResponseHeaders headers = await TomUnitTest.Init(user).CreateSPOrder(
                new Dictionary<string, string>
                {
                    { "CustomerName", customer },
                    { "CurrencySold", csold },
                    { "CurrencyBought", cbuy },
                    { "Amount", amount.ToString() },
                    { "FrontOfficer", user },
                    { "isAncillaryService", isAncillary }
                });
        
            if (headers.TryGetValues("OrderSequenceNumber", out var values))
                return values.FirstOrDefault() ?? string.Empty;
        
            return string.Empty;
        }

        public async Task DeleteOrder(string sequenceNumber, string user = "YonderGMS")
        {
            await TomUnitTest.Init(user).DeleteAllOrders(new Dictionary<string, string>() {
                    {"SequenceNumber", sequenceNumber},
                    {"FrontOfficer", user}
                }
            );
        }

        public void SelectPortofolio(string portofolio)
        {
            if (this.Map.PortofolioDropdown.Assert.IsVisible())
            {
                this.Map.PortofolioDropdown.Click();

                this.Map.PortofolioList.Click((element) =>
                {
                    return element.Text == portofolio;
                });
            }
        }

        public void TypeCustomerRate(string rate)
        {
            this.Map.CustomerRate.Wait.IsClickable();
            this.Map.CustomerRate.SendKeys(rate);
        }

        public void ClearCustomerRate()
        {
            this.Map.CustomerRate.Clear();
        }

        public void TypeCustomerPrice(string price)
        {
            this.Map.FIRequestSummaryCustomerPrice.SendKeys(price);
        }

        public void ClearCustomerPrice()
        {
            this.Map.FIRequestSummaryCustomerPrice.Clear();
        }

        public void TypeSecurityID(string security)
        {
            this.Map.FIRequestSummaryID.SendKeys(security);
        }

        public void TypeSecurityISIN(string security)
        {
            this.Map.FIRequestSummaryISIN.SendKeysDefault(security);
        }

        public void TypeCustomerSPRate(string rate)
        {
            Thread.Sleep(2000);
            string textInsideCustomerSPRate = this.Map.CustomerSPRate.GetAttribute("value");
            if (textInsideCustomerSPRate.Length != 0)
            {
                this.Map.CustomerSPRate.Clear();
            }
            this.Map.CustomerSPRate.SendKeys(rate);
        }

        public void TypeCustomerFWRate(string rate)
        {
            this.Map.CustomerFWRate.Wait.IsClickable();
            this.Map.CustomerFWRate.Click();
            Thread.Sleep(2000);
            this.Map.CustomerFWRate.SendKeys(rate);
        }

        public void TypeCustomerSWPoint(string rate)
        {
            this.Map.CustomerSWPoint.Wait.IsClickable();
            this.Map.CustomerSWPoint.Click();
            Thread.Sleep(2000);
            this.Map.CustomerSWPoint.SendKeys(rate);
        }

        public string GetOrderId(string clientName)
        {
            int indexOfClient = this.Map.ClientsList.IndexOf((element) =>
            {
                return element.Text == clientName;
            });

            return this.Map.RequestId.Format(++indexOfClient).Text;
        }

        public string GetFIOrderId(string clientName)
        {
            int indexOfClient = this.Map.FIClientsList.IndexOf((element) =>
            {
                return element.Text == clientName;
            });

            return this.Map.RequestId.Format(++indexOfClient).Text;
        }

        public void OpenBuyAccounts()
        {
            this.Map.BuyAccountsDropdown.Click();
        }

        public void SelectBuyAccount(string account)
        {
            this.Map.BuyAccounts.Click((element) =>
            {
                return element.Text == account;
            });
        }

        public void OpenSellAccounts()
        {
            this.Map.SellAccountsDropdown.Click();
        }

        public void SelectSellAccount(string account)
        {
            this.Map.SellAccounts.Click((element) =>
            {
                return element.Text == account;
            });
        }

        public void SelectFWProduct()
        {
            this.Map.FWMenuItem.Click();
        }

        public void SelectSWProduct()
        {
            this.Map.SWMenuItem.Click();
        }

        public void SelectFIProduct()
        {
            this.Map.FIMenuItem.Click();
        }

        public void SelectLimitOrdersTab()
        {
            this.Map.LimitOrdersTab.Click();
        }

        public void SelectTodaysRequestsTab()
        {
            this.Map.TodaysRequestsTab.Click();
        }

        public void SwitchToPopup()
        {
            this.Map.IFrame.Wait.IsVisible();
            Driver.Browser.SwitchTo().Frame(0);
        }

        public void CloseVolkerRule()
        {
            this.Map.AcceptVolkerRule.Click();
        }

        public void CancelVolkerRule()
        {
            this.Map.CancelVolkerRule.Click();
        }

        public void SwitchToMainFrame()
        {
            Driver.Browser.SwitchTo().DefaultContent();
        }

        public void AcceptCustomerRateExcessPopup()
        {
            this.Map.CustomerRateExcessOkButton.Click();
        }

        public void CancelCustomerRateExcessPopup()
        {
            this.Map.CustomerRateExcessCancelButton.Click();
        }

        public void FillReverseRemark(string remark)
        {
            this.Map.ReverseRemark.SendKeys(remark);
        }

        public void AcceptReversePopup()
        {
            this.Map.ReverseOkButton.Click();
        }

        public void RejectReversePopup()
        {
            this.Map.ReverseCancelButton.Click();
        }

        public void SelectChannel(string channel)
        {
            this.Map.ChannelDropDown.Assert.IsEnabled();
            this.Map.ChannelDropDown.Click();
            this.Map.ChannelSearchBox.Assert.IsVisible();
            this.Map.ChannelSearchBox.SendKeys(channel);
            this.Map.ChannelList.Click((element) =>
            {
                return element.GetAttribute("textContent") == channel;
            });
        }

        public void SelectFIValueDate(int days)
        {
            var valueDate = DateTime.ParseExact(this.Map.FIDatePicker.GetAttribute("value"), "dd-MM-yyyy", CultureInfo.InvariantCulture);
            var selectedtValueDate = valueDate.AddDays(days);

            this.Map.FIDatePicker.Clear();
            Thread.Sleep(100);
            this.Map.FIDatePicker.SendKeys(selectedtValueDate.ToString("dd-MM-yyyy"));
        }

        public void CancelFILimitOrder()
        {
            this.Map.CancelButton.Click();
        }
    }
}