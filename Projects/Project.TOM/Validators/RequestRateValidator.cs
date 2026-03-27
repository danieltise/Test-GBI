using Project.Tom.Elements;
using NUnit.Framework;
using System;
using System.Threading;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Validators
{
    public class RequestRateValidator : Validator<RequestRateSelectors>
    {
        public void ValidateRequestStatus(string clientName, string status)
        {
            int indexOfClient = this.Map.ClientsList.IndexOf((element) =>
            {
                return element.Text == clientName;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(newIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.RequestStatus.Format(newIndexOfClient).Text 
            );
        }

        public void ValidateFIRequestStatus(string clientName, string status)
        {
            int indexOfClient = this.Map.FIClientsList.IndexOf((element) =>
            {
                return element.Text == clientName;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(newIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.FIRequestStatus.Format(newIndexOfClient).Text
            );
        }

        public void ValidateRequestStatusById(string id, string status)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(newIndexOfClient).Assert.HasText(status),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status, this.Map.RequestStatus.Format(newIndexOfClient).Text
            );
        }

        public void ValidateFIRequestStatusById(string id, string status)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(newIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.FIRequestStatus.Format(newIndexOfClient).Text
            );
        }

        public void ValidateRequestStatusByIdAndSequence(string id, string status, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;
            int sequenceIndexOfClient = newIndexOfClient + sequence - 1;

            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.RequestStatus.Format(sequenceIndexOfClient).Text
            );
        }


        public void ValidateFIRequestStatusByIdAndSequence(string id, string status, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;
            int sequenceIndexOfClient = newIndexOfClient + sequence - 1;

            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Text
            );
        }

        public void ValidateFIRequestSequenceById(string id, string sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.FIRequestSequence.Format(newIndexOfClient).Assert.HasText(sequence),
                "Sequence is not correct. Expected: {0}, Actual: {1}",
                sequence, this.Map.FIRequestSequence.Format(newIndexOfClient).Text
            );
        }

        public void ValidateFIRequestLimit(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.RequestId.Format(newIndexOfClient).Assert.IsVisible(),
                "Request was not found."
            );
        }

        public void ValidateRequestNotVisible(string id)
		{
            ClassicAssert.IsTrue(!this.Map.IdList.ContainsText(id), "Request is visible.");
		}

		public void ValidateBuyAccounts(string account)
		{          
			ClassicAssert.IsTrue(this.Map.BuyAccounts.ContainsText(account), "Account does not exist.");
		}

		public void ValidateBuyAccountsEmpty()
		{
			ClassicAssert.IsTrue(this.Map.BuyAccountsEmpty.Assert.IsVisible(), "Account is not empty.");
		}

		public void ValidateSellAccountsEmpty()
		{
			ClassicAssert.IsTrue(this.Map.SellAccountsEmpty.Assert.IsVisible(), "Account is not empty.");
		}

		public void ValidateSellAccounts(string account)
		{
            ClassicAssert.IsTrue(this.Map.SellAccounts.ContainsText(account), "Account does not exist.");
		}

		public void ValidateBuyAccountsNotVisible(string account)
		{
            ClassicAssert.IsTrue(!this.Map.BuyAccounts.ContainsText(account), "Account does not exist.");
		}

		public void ValidateSellAccountsNotVisible(string account)
		{
            ClassicAssert.IsTrue(!this.Map.SellAccounts.ContainsText(account), "Account does not exist.");
		}

        public void ValidateDefaultBuyAccount(string account)
        {
			var selected = this.Map.BuyAccounts.GetAttribute((element) => element.Text == account, "selected");
            Assert.That(selected, Is.EqualTo("true"),"Default account not correct.");
        }

		public void ValidateDefaultSellAccount(string account)
		{
            var selected = this.Map.SellAccounts.GetAttribute((element) => element.Text == account, "selected");
			Assert.That(selected, Is.EqualTo("true"),"Default account not correct.");
		}

        public void ValidateRequestSummaryCustomer(string customer)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummaryCustomer.Assert.HasText(customer),
                "Customer information is not correct."
            );
        }


        public void ValidateRequestSummaryDecisionMaker(string decisionMaker)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummaryDecisionMaker.Assert.HasText(decisionMaker),
                "Decision Maker information is not correct."
            );
        }

        public void ValidateRequestSummaryBuy(string buy)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummaryBuy.Assert.HasText(buy),
                "Buy information is not correct."
            );
        }

        public void ValidateRequestSummarySell(string sell)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummarySell.Assert.HasText(sell),
                "Sell information is not correct."
            );
        }
        public void ValidateCustomer(string customer)
		{
			ClassicAssert.IsTrue(
				this.Map.CustomerNameFromTheList.Assert.HasText(customer),
				"Customer information is not correct."
			);
		}

		public void ValidateCustomerNotAvailable(string customer)
		{
			ClassicAssert.IsTrue(
                !this.Map.CustomerNameFromTheList.Assert.HasText(customer),
				"Customer is available."
			);
		}

        public void ValidateSecurityNotAvailable(string security)
        {
            ClassicAssert.IsTrue(
                !this.Map.SecurityFromTheList(security).Assert.HasText(security),
                "Security is available."
            );
        }

        public void ValidateRequestSummary(string currency, string action, string amount, string type)
        {
            int amountInt = Int32.Parse(amount);
            string formattedAmount = string.Format("{0:0,0.00}", amountInt);

            if (action == "Sell" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuy.Assert.HasText("Buy " + formattedAmount + " " + type),
                    "Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySell.Assert.HasText("Sell " + currency.Replace(type, "")),
                    "Sell information is not correct."
                );
            }
            else if (action == "Sell" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuy.Assert.HasText("Buy " + currency.Replace(type, "")),
                    "Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySell.Assert.HasText("Sell " + formattedAmount + " " + type),
                    "Sell information is not correct."
                );
            }

            else if (action == "Buy" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuy.Assert.HasText("Buy " + currency.Replace(type, "")),
                   "Buy information is not correct."
               );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySell.Assert.HasText("Sell " + formattedAmount + " " + type),
                    "Sell information is not correct."
                );
            }
            else if (action == "Buy" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                  this.Map.RequestSummaryBuy.Assert.HasText("Buy " + formattedAmount + " " + type),
                  "Buy information is not correct."
              );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySell.Assert.HasText("Sell " + currency.Replace(type, "")),
                    "Sell information is not correct."
                );
            }
        }

        public void ValidateRequestSummarySW(string currency, string action, string amount, string type)
        {
            int amountInt = Int32.Parse(amount);
            string formattedAmount = string.Format("{0:0,0.00}", amountInt);

            if (action == "Sell" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuySW1.Assert.HasText(formattedAmount),
                    "Buy amount information is not correct."
                );

                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuySW2.Assert.HasText(type),
                   "Buy currency information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellSW2.Assert.HasText(currency.Replace(type, "")),
                    "Sell information is not correct."
                );
            }
            else if (action == "Sell" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuySW2.Assert.HasText(currency.Replace(type, "")),
                    "Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellSW1.Assert.HasText(formattedAmount),
                    "Sell amount information is not correct."
                );

                ClassicAssert.IsTrue(
                   this.Map.RequestSummarySellSW2.Assert.HasText(type),
                   "Sell currency information is not correct."
               );
            }

            else if (action == "Buy" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuySW2.Assert.HasText(currency.Replace(type, "")),
                   "Buy information is not correct."
               );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellSW1.Assert.HasText(formattedAmount),
                    "Sell amount information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellSW2.Assert.HasText(type),
                    "Sell currency information is not correct."
               );
            }
            else if (action == "Buy" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuySW1.Assert.HasText(formattedAmount),
                    "Buy amount information is not correct."
                );

                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuySW2.Assert.HasText(type),
                   "Buy currency information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellSW2.Assert.HasText(currency.Replace(type, "")),
                    "Sell information is not correct."
                );
            }
        }

        public void ValidateRequestSummaryDate(string date, string plus)
        {
            if (date == "current date")
            {
                switch (plus)
                {
                    case "T+1":
                        DateTime currentDate = TimeZoneInfo.ConvertTime(DateTime.Now.AddDays(1), TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var currentDateText = currentDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.RequestSummaryDate.Assert.HasText(currentDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            currentDateText, this.Map.RequestSummaryDate.Text);
                        break;
					case "T+0":
                        DateTime expectedDate = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var expectedDateText = expectedDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.RequestSummaryDate.Assert.HasText(expectedDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            expectedDateText, this.Map.RequestSummaryDate.Text);
						break;
                }
            }
        }

        public void ValidateCustomerSPRate()
        {
            string customerSPRate = this.Map.CustomerSPRate.GetAttribute("value");
            ClassicAssert.IsTrue(customerSPRate.Equals(this.Map.DealerSPRate.Text.Trim()), "Customer SP Rate not correct. Expected: {0}, Actual: {1}", this.Map.DealerSPRate.Text, customerSPRate);
        }

        public void ValidateCustomerSWPoint(string CustomerSWPoint)
        {
            ClassicAssert.IsTrue(this.Map.CustomerSWPoint.Assert.HasValue(CustomerSWPoint), "Customer SW Point not correct.");
        }

        public void ValidateCustomerFWRate(string CustomerFWRate)
        {
            ClassicAssert.IsTrue(this.Map.CustomerFWRate.Assert.HasValue(CustomerFWRate), "Customer FW Rate not correct.");
        }

        public void ValidateProfitLoss(string ProfitLoss)
        {
            ClassicAssert.IsTrue(this.Map.ProfitLoss.Assert.HasText(ProfitLoss),
                "Profit Loss not correct. Expected: {0}, Actual: {1}", ProfitLoss, this.Map.ProfitLoss.Text);
        }

        public void ValidateRequestSummaryValueDate()
        {
            string expectedDate = this.Map.ValueDate.GetAttribute("value");
            ClassicAssert.IsTrue(this.Map.RequestSummaryDate.Assert.HasText(expectedDate));
        }

        public void ValidateRequestSummaryDate()
        {
            string expectedDate = this.Map.ValueDate.GetAttribute("value");
            ClassicAssert.IsTrue(this.Map.RequestSummaryDate.Assert.HasText(expectedDate));
        }

        public void ValidateRequestSummaryChannel(string channel)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummaryChannel.Assert.HasText(channel), "Channel not correct. Expected: {0}, Actual: {1}",
                            channel, this.Map.RequestSummaryChannel.Text);
        }

        public void ValidateRequestSummaryFWDate()
        {
            string expectedDate = this.Map.FWDatePicker.GetAttribute("value");
            ClassicAssert.IsTrue(this.Map.FWSummaryDate.Assert.HasText(expectedDate));
        }

		public void ValidateRequestSummarySPDate()
		{
			string expectedDate = this.Map.SPDatePicker.GetAttribute("value");
            string actualSPdate = this.Map.SPSummaryDate.Text;

            ClassicAssert.IsTrue(actualSPdate.Contains(expectedDate), "Expected: {0}, Actual: {1}", expectedDate, actualSPdate);
		}

        public void ValidateRequestSummaryIsEmpty()
        {
            const string emptyField = "-";
            ClassicAssert.IsTrue(this.Map.RequestSummaryCustomer.Assert.HasText(emptyField), "Customer field is not empty");
            ClassicAssert.IsTrue(this.Map.RequestSummaryBuy.Assert.HasText(emptyField), "Buy field is not empty");
            ClassicAssert.IsTrue(this.Map.RequestSummarySell.Assert.HasText(emptyField), "Sell field is not empty");
            ClassicAssert.IsTrue(this.Map.RequestSummaryDate.Assert.HasText(emptyField), "Date field is not empty");             
        }

        public void ValidateFIRequestSummaryIsEmpty()
        {
            const string emptyField = "-";
            ClassicAssert.IsTrue(this.Map.RequestSummaryCustomer.Assert.HasText(emptyField), "Customer field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityID.Assert.HasText(emptyField), "Security ID field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityISIN.Assert.HasText(emptyField), "Security ISIN field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityName.Assert.HasText(emptyField), "Security Name field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryMaturity.Assert.HasText(emptyField), "Maturity field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryCouponRate.Assert.HasText(emptyField), "Coupon Rate field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryNominal.Assert.HasText(emptyField), "Nominal field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryDate.Assert.HasText(emptyField), "Date field is not empty");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryChannel.Assert.HasText(emptyField), "Channel field is not empty");
        }

        public void ValidateFIRequestSummarySecurityIDIsEmpty()
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryID.Assert.HasValue(string.Empty), "ID is not empty.");
        }

        public void ValidateFIRequestSummarySecurityISINIsEmpty()
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryISIN.Assert.HasValue(string.Empty), "ISIN is not empty.");
        }

        public void ValidateFIRequestSummarySecurityID(string securityID)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummarySecurityID.Assert.HasText(securityID),
                "Security ID information is not correct."
            );
        }

        public void ValidateFIRequestSummarySecurityName(string securityName)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummarySecurityName.Assert.HasText(securityName),
                "Security Name information is not correct."
            );
        }

        public void ValidateFIRequestSummarySecurityISIN(string securityISIN)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummarySecurityISIN.Assert.HasText(securityISIN),
                "Security ISIN information is not correct."
            );
        }

        public void ValidateFIRequestSummaryMaturity(string maturity)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryMaturity.Assert.HasText(maturity),
                "Maturity information is not correct."
            );
        }

        public void ValidateFIRequestSummaryCouponRate(string couponRate)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryCouponRate.Assert.HasText(couponRate),
                "Coupon Rate information is not correct. Expected: {0} Actual: {1}",
                couponRate, this.Map.FIRequestSummaryCouponRate.Text
            );
        }

        public void ValidateFIRequestSummaryNominal(string nominal)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryNominal.Assert.HasText(nominal),
                "Nominal information is not correct."
            );
        }

        public void ValidateFIRequestSummaryLimitPrice(string limitPrice)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryLimitPrice.Assert.HasText(limitPrice),
                "Limit Price information is not correct."
            );
        }

        public void ValidateFIRequestSummaryLimitExpiryTime(string limitExpiryTime)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryLimitExpiryTime.Assert.HasText(limitExpiryTime),
                "Limit Expiry Time information is not correct."
            );
        }

        public void ValidateFIRequestSummaryLimitExpiryDate()
        {
            string expectedDate = this.Map.LimitExpiryDate.GetAttribute("value");
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryLimitExpiryDate.Assert.HasText(expectedDate));
        }

        public void ValidateFIRequestSummaryChannel(string channel)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryChannel.Assert.HasText(channel),
                "Channel information is not correct."
            );
        }

        public void ValidateFIRequestSummaryIndicativePrice(string price)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryIndicativePrice.Assert.HasText(price), 
                "Indicative Price not correct."
            );
        }

        public void ValidateFIRequestSummaryExecutionPrice(string price)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryExecutionPrice.Assert.HasText(price),
                "Execution Price not correct."
            );
        }

        public void ValidateFIRequestSummaryCustomerPrice(string price)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryCustomerPrice.Assert.HasValue(price),
                "Customer Price not correct."
            );
        }

        public void ValidateFIRequestSummaryDateColor()
        {
            this.Map.ModifyButton.Assert.IsVisible();
            var style = this.Map.FIRequestSummaryDateColor.GetAttribute("style");
            Assert.That(style, Is.EqualTo("color: red;"), "FI request summary date color is not correct.");
        }

        public void ValidateFIRequestSummaryID(string security)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryID.Assert.HasValue(security),
                "ID is not correct."
            );
        }

        public void ValidateFIRequestSummaryISIN(string security)
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryISIN.Assert.HasValue(security),
                "ISIN is not correct."
            );
        }

        public void ValidateFIRequestSummaryDate(string date, string plus)
        {
            if (date == "current date")
            {
                switch (plus)
                {
                    case "T+1":
                        DateTime currentDate = TimeZoneInfo.ConvertTime(DateTime.Now.AddDays(1), TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var currentDateText = currentDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.FIRequestSummaryDate.Assert.HasText(currentDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            currentDateText, this.Map.FIRequestSummaryDate.Text);
                        break;
                    case "T+0":
                        DateTime expectedDate = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var expectedDateText = expectedDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.FIRequestSummaryDate.Assert.HasText(expectedDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            expectedDateText, this.Map.FIRequestSummaryDate.Text);
                        break;
                }
            }
        }

        public void ValidateRequestSummaryFXOptionRate(string optionRate)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummaryFXOptionRate.Assert.HasText(optionRate),
                "FX Option Rate information is not correct."
            );
        }


        public void ValidateRequestSummaryOptionID(string optionID)
        {
            ClassicAssert.IsTrue(
                this.Map.RequestSummaryOptionID.Assert.HasText(optionID),
                "Option ID information is not correct."
            );
        }

        public void ValidateCorrectProductSelected(string product)
		{
			ClassicAssert.IsTrue(this.Map.OrderDetailsTitle.Assert.HasText("Order Details FX " + product), "Wrong product selected.");
		}

        public void ValidateCorrectProductSelectedFI(string product)
        {
            ClassicAssert.IsTrue(this.Map.OrderDetailsTitle.Assert.HasText("Order Details " + product), "Wrong product selected.");
        }

        public void ValidateVolkerRule(string message)
		{
			ClassicAssert.IsTrue(this.Map.VolkerRule.Assert.HasText(message), "Wrong Volker Rule message.");
		}

        public void ValidateCustomerRateExcessMessage(string message)
        {
            ClassicAssert.IsTrue(this.Map.CustomerRateExcess.Assert.HasText(message), "Wrong Customer Rate excess message.");
        }

		public void ValidateResidenceColor()
		{
            //ClassicAssert.AreEqual(this.Map.Residence.GetAttribute("style"), "color: red;");
            var style = this.Map.Residence.GetAttribute("style");
            Assert.That(style, Is.EqualTo("color: red;"), "Residence Color is not corect.");
		}

        public void ValidatedOrderDetailsDisabled()
        {
            ClassicAssert.IsTrue(this.Map.CurrencyPairDropDownDisabled.Assert.IsVisible(), "Currency Pair is not disabled.");
            ClassicAssert.IsTrue(this.Map.DisabledButtonList.Assert.IsVisible(), "Buttons are not disabled.");
            // ClassicAssert.AreEqual(this.Map.AmountField.GetAttribute("readonly"), "true", "Amount field is not disabled.");
            Assert.That(Map.AmountField.GetAttribute("readonly"), Is.EqualTo("true"), "Amount field is not disabled." );
            ClassicAssert.IsTrue(this.Map.RequestRateButton.Assert.IsDisabled(), "Request rate button is not disabled.");
            ClassicAssert.IsTrue(this.Map.CancelButton.Assert.IsDisabled(), "Cancel button is not disabled.");
        }

        public void ValidatedFIOrderDetailsDisabled()
        {
            ClassicAssert.IsTrue(this.Map.DisabledButtonList.Assert.IsVisible(), "Buttons are not disabled.");
           // ClassicAssert.AreEqual(this.Map.Security.GetAttribute("readonly"), "true", "Security field is not disabled.");
            Assert.That(Map.Security.GetAttribute("readonly"), Is.EqualTo("true"), "Security field is not disabled." );
            ClassicAssert.IsTrue(this.Map.NewSecurity.Assert.IsDisabled(), "New Security checkbox is not disabled");
           // ClassicAssert.AreEqual(this.Map.AmountField.GetAttribute("readonly"), "true", "Amount field is not disabled.");
            Assert.That(Map.AmountField.GetAttribute("readonly"), Is.EqualTo("true"), "Amount field is not disabled." );
            ClassicAssert.IsTrue(this.Map.ChannelDisabled.Assert.IsVisible(), "Channel is not disabled.");
            ClassicAssert.IsTrue(this.Map.OtherChannel.Assert.IsDisabled(), "Other channel checkbox is not disabled");
            ClassicAssert.IsTrue(this.Map.PlaceOrderButton.Assert.IsDisabled(), "Place Order button is not disabled.");
            ClassicAssert.IsTrue(this.Map.CancelButton.Assert.IsDisabled(), "Cancel button is not disabled.");
        }

        public void ValidateCurrencyPairEnabled()
        {
            ClassicAssert.IsTrue(this.Map.CurrencyPairDropDownDisabled.Assert.IsNotVisible(), "Currency Pair is still disabled.");
        }

        public void ValidateDefaultDate(string period)
        {
            foreach (var element in this.Map.ButtonList)
            {
                if (element.Text == period)
                    //StringAssert.Contains("active", element.GetAttribute("class"));
                    Assert.That(element.GetAttribute("class"), Does.Contain("active"));
            }
        }

        public void ValidateLimitExpiryDateIsDisabled()
        {
            //ClassicAssert.AreEqual(this.Map.LimitExpiryDate.GetAttribute("readonly"), "true", "Limit Expiry Date field is not disabled.");
            Assert.That(Map.LimitExpiryDate.GetAttribute("readonly"), Is.EqualTo("true"), "Limit Expiry Date field is not disabled.");
        }

        public void ValidateLimitExpiryDateIsEnabled()
        {
            ClassicAssert.IsTrue(
                this.Map.LimitExpiryDate.Element.Enabled,
                "Limit Expiry Date field is not enabled."
            );
        }

        public void ValidateLimitExpiryTimeIsDisabled()
        {
           // ClassicAssert.AreEqual(this.Map.LimitExpiryTime.GetAttribute("readonly"), "true", "Limit Expiry Time field is not disabled.");
           Assert.That(Map.LimitExpiryTime.GetAttribute("readonly"), Is.EqualTo("true"), "Limit Expiry Time field is not disabled.");
        }

        public void ValidateLimitExpiryTimeIsEnabled()
        {
            ClassicAssert.IsTrue(
                this.Map.LimitExpiryTime.Element.Enabled,
                "Limit Expiry Date field is not enabled."
            );
        }

        public void ValidateBookButtonIsDisabled()
        {
            ClassicAssert.IsTrue(this.Map.BookButton.Assert.IsDisabled(), "Book button is enabled");
        }

        public void ValidateMandatoryReverseRemark()
        {
            ClassicAssert.IsTrue(this.Map.ReverseRemark.Assert.IsVisible(), "Mandatory remark field not displayed.");
        }

		public void ValidateReverseDisabled()
		{
			ClassicAssert.IsTrue(this.Map.ReverseButton.Assert.IsDisabled(), "Reverse button not disabled.");
		}

        public void ValidateRebookDisabled()
        {
            ClassicAssert.IsTrue(this.Map.RebookButton.Assert.IsDisabled(), "Rebook button not disabled.");
        }

        public void ValidateRebookNotVisible()
        {
            ClassicAssert.IsTrue(this.Map.RebookButton.Assert.IsNotVisible(), "Rebook button is displayed.");
        }

        public void ValidateReverseWarningMessage(string message)
        {
            ClassicAssert.IsTrue(this.Map.ReversePopup.Assert.HasText(message), "Wrong Reverse warning message.");
        }

        public void ValidateRequestDisabled()
		{
			ClassicAssert.IsTrue(this.Map.RequestRateButton.Assert.IsDisabled(), "Request button not disabled.");
		}

        public void ValidateBookingStatusById(string id, string status1, string status2)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            // Check for one of the expected booking statuses: OVERRIDES or FINALIZED
            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(newIndexOfClient).Assert.HasText(status1) || 
                this.Map.RequestStatus.Format(newIndexOfClient).Assert.HasText(status2),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status1 + " or " + status2, this.Map.RequestStatus.Format(newIndexOfClient).Text
            );
        }

        public void ValidateFIBookingStatusById(string id, string status1, string status2)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            // Check for one of the expected booking statuses: OVERRIDES or FINALIZED
            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(newIndexOfClient).Assert.HasText(status1) ||
                this.Map.FIRequestStatus.Format(newIndexOfClient).Assert.HasText(status2),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status1 + " or " + status2, this.Map.FIRequestStatus.Format(newIndexOfClient).Text
            );
        }

        public void ValidateFIBookingStatusByIdAndSequence(string id, string status1, string status2, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;
            int sequenceIndexOfClient = newIndexOfClient + sequence - 1;

            // Check for one of the expected booking statuses: OVERRIDES or FINALIZED
            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status1) ||
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status2),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status1 + " or " + status2, this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Text
            );
        }

        public void ValidateFITodaysRequestDateColor(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;
            var style = this.Map.FITodaysRequestDateColor.Format(newIndexOfClient).GetAttribute("style");
            //ClassicAssert.AreEqual(this.Map.FITodaysRequestDateColor.Format(newIndexOfClient).GetAttribute("style"), "color: red;");
            Assert.That(style, Is.EqualTo("color: red;"), "FI Today`s request date color is not correct");
        }

        public void ValidateOrderType(string orderType)
        {
            //ClassicAssert.AreEqual(orderType, this.Map.OrderTypeSelectedItem.Text, "Order type is not correct!");
            Assert.That(orderType, Is.EqualTo(Map.OrderTypeSelectedItem.Text), "Order type is not correct!");
        }

        public void ValidateLimitExpiryDate(string expiryDate)
        {
            ClassicAssert.IsTrue(
                this.Map.LimitExpiryDate.Assert.HasValue(expiryDate),
                "Limit Expiry Date information is not correct."
            );
        }

        public void ValidateLimitExpiryTime(string expiryTime)
        {
            ClassicAssert.IsTrue(
                this.Map.LimitExpiryTime.Assert.HasValue(expiryTime),
                "Limit Expiry Time information is not correct."
            );
        }

        public void ValidateFILimitOrderNotInTheList(string id)
        {
            bool exists = false;
            foreach (var element in this.Map.IdList.GetSelectors())
            {
                if (element.Text == id)
                {
                    exists = true;
                }
            }

            ClassicAssert.IsFalse(exists, "The FI Limit Order is still displayed in the Limit Orders tab.");
        }

        public void ValidateFILimitOrderInTheList(string id)
        {
            bool exists = false;
            foreach (var element in this.Map.IdList.GetSelectors())
            {
                if (element.Text == id)
                {
                    exists = false;
                }
            }

            ClassicAssert.IsFalse(exists, "The FI Limit Order is no longer displayed in the Limit Orders tab.");
        }

        public void ValidateFIBookingNominalExecuted(string nominalExecuted)
        {
            ClassicAssert.IsTrue(
                this.Map.NominalExecuted.Assert.HasText(nominalExecuted),
                "Nominal executed is not correct. Expected: {0}, Actual: {1}",
                nominalExecuted, this.Map.NominalExecuted.Text
            );
        }

        public void ValidateFIBookingNominalRemaining(string nominalRemaining)
        {
            ClassicAssert.IsTrue(
                this.Map.NominalRemaining.Assert.HasText(nominalRemaining),
                "Nominal remaining is not correct. Expected: {0}, Actual: {1}",
                nominalRemaining, this.Map.NominalRemaining.Text
            );
        }

        public void ValidateFIBookingCustomerPrice()
        {
            ClassicAssert.IsTrue(
                this.Map.FIRequestSummaryCustomerPrice.Assert.HasValue(this.Map.FIRequestSummaryExecutionPrice.Text),
                "Customer price is not correct. It should be equal to Execution price."
            );
        }

        public void ValidateNotificationMessage(string message)
        {
            ClassicAssert.IsTrue(this.Map.ValidationMessage.Assert.HasText(message), "Wrong Validation message.");
        }
    }
}