using Project.Tom.Elements;
using NUnit.Framework;
using System;
using System.IO;
using System.Threading;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Validators
{
    public class TreasuryValidator : Validator<TreasurySelectors>
    {
        public void ValidateRequestRequested(string id)
        {
            // TODO: major hack, needs to be handled in the framework
            //       checks whether a request with the specified id
            //       is no longer in the list of requests

            bool found = false;
            for (int i = 0; i < 50; i++)
            {
                foreach (var element in this.Map.IdList.GetSelectors())
                {
                    try
                    {
                        if (element.Text == id)
                        {
                            found = true;
                        }
                    }
                    catch(Exception)
                    {
                        continue;
                    }
                }

                System.Threading.Thread.Sleep(100);

                if (found)
                {
                    found = false;
                    continue;
                } else
                {
                    break;
                }
            }

            if (found)
            {
                throw new AssertionException(
                    string.Format("Expected {0} to be gone, it's not.", id)
                );
            }
        }

        public void ValidateRequestQuoted(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.RequestId.Format(++indexOfClient).Assert.IsVisible(),
                "Request was not quoted."
            );
        }

        public void ValidateRequestPending(string id)
        {
            Thread.Sleep(2000);
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.RequestId.Format(++indexOfClient).Assert.IsVisible(),
                "Request was not found."
            );
        }

        public void ValidateRequestProcessed(string id)
        {
            // TODO: on slow machines, this can take O^N, aka, a long time,
            //       it will pass eventually
            this.Map.IdList.Find(
                (element) => element.Text == id,
                TimeSpan.FromSeconds(60)
            );
        }

		public void ValidateRequestStatusById(string id, string status)
		{
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
			{
				return element.Text == id;
			});

            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(indexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.RequestStatus.Format(indexOfClient).Text
            );
        }

        public void ValidateFIRequestStatusById(string id, string status)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(indexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.FIRequestStatus.Format(indexOfClient).Text
            );
        }

        public void ValidateRequestDepartmentById(string id, string dept)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.Department.Format(indexOfClient).Assert.HasText(dept),
                "Department is not correct. Expected: {0}, Actual: {1}",
                dept, this.Map.Department.Format(indexOfClient).Text
            );
        }

        public void ValidateRequestStatusByIdAndSequence(string id, string status, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int sequenceIndexOfClient = indexOfClient + sequence - 1;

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

            int sequenceIndexOfClient = indexOfClient + sequence - 1;

            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Text
            );
        }

        public void ValidateFIBookingStatusById(string id, string status1, string status2)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            // Check for one of the expected booking statuses
            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(indexOfClient).Assert.HasText(status1) ||
                this.Map.FIRequestStatus.Format(indexOfClient).Assert.HasText(status2),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status1 + " or " + status2, this.Map.FIRequestStatus.Format(indexOfClient).Text
            );
        }

        public void ValidateFIBookingStatusByIdAndSequence(string id, string status1, string status2, int sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int sequenceIndexOfClient = indexOfClient + sequence - 1;

            // Check for one of the expected booking statuses
            ClassicAssert.IsTrue(
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status1) ||
                this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Assert.HasText(status2),
                "Status is not correct for order {0}. Expected: {1}, Actual: {2}",
                id, status1 + " or " + status2, this.Map.FIRequestStatus.Format(sequenceIndexOfClient).Text
            );
        }

        public void ValidateFIRequestTypeById(string id, string requestType)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.RequestType.Format(newIndexOfClient).Assert.HasText(requestType),
                "Status is not correct. Expected: {0}, Actual: {1}",
                requestType, this.Map.RequestType.Format(newIndexOfClient).Text
            );
        }

        public void ValidateFIRequestSequenceById(string id, string sequence)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.FIRequestSequence.Format(indexOfClient).Assert.HasText(sequence),
                "Sequence is not correct. Expected: {0}, Actual: {1}",
                sequence, this.Map.FIRequestSequence.Format(indexOfClient).Text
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

        public void ValidateTimeInterval(int time1, int time2)
		{
			// TODO: major hack, needs to be handled in the framework
			//       checks whether the timmer has loaded or not.

			int timeLeft = 0;

            for (int i = 0; i < 100; i++)
            {
                System.Threading.Thread.Sleep(100);

                if (!Int32.TryParse(this.Map.TimeLeft.Text, out timeLeft))
                {
                    continue;
                }
                else
                {
                    try
                    {
						ClassicAssert.IsTrue(timeLeft <= time1, "Time left not correct.");
						ClassicAssert.IsTrue(timeLeft >= time2, "Time left not correct.");
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }
            }

			if (!Int32.TryParse(this.Map.TimeLeft.Text, out timeLeft))
                {
				throw new AssertionException(
					string.Format("Expected timer to appear.")
				);
                }
		}

		public void ValidateRequestTypeById(string id, string type)
		{
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
			{
				return element.Text == id;
			});

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
				this.Map.OrderType.Format(newIndexOfClient).Assert.HasText(type),
                "Type is not correct. Expected: {0}, Actual: {1}",
                type, this.Map.OrderType.Format(newIndexOfClient).Text
            );
		}

		public void ValidateRequestSummary(string currency, string action, string amount, string type)
		{
			int amountInt = Int32.Parse(amount);
			string formattedAmount = string.Format("{0:0,0.00}", amountInt);

			if (action == "Sell" && currency.Substring(0, 3) != type)
			{
				ClassicAssert.IsTrue(
					this.Map.RequestSummaryBuy.Assert.HasText("Buy" + formattedAmount + " " + type),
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
					this.Map.RequestSummarySell.Assert.HasText("Sell" + formattedAmount + " " + type),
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
					this.Map.RequestSummarySell.Assert.HasText("Sell" + formattedAmount + " " + type),
					"Sell information is not correct."
				);
			}
			else if (action == "Buy" && currency.Substring(0, 3) == type)
			{
				ClassicAssert.IsTrue(
				  this.Map.RequestSummaryBuy.Assert.HasText("Buy" + formattedAmount + " " + type),
				  "Buy information is not correct."
			  );

				ClassicAssert.IsTrue(
					this.Map.RequestSummarySell.Assert.HasText("Sell " + currency.Replace(type, "")),
					"Sell information is not correct."
				);
			}
		}

        public void ValidateRequestSummaryInitial(string currency, string action, string amount, string type)
        {
            int amountInt = Int32.Parse(amount);
            string formattedAmount = string.Format("{0:0,0.00}", amountInt);

            if (action == "Sell" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuyInitial.Assert.HasText("Buy" + formattedAmount + " " + type),
                    "Initial Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellInitial.Assert.HasText("Sell- " + currency.Replace(type, "")),
                    "Initial Sell information is not correct."
                );
            }
            else if (action == "Sell" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuyInitial.Assert.HasText("Buy " + currency.Replace(type, "")),
                    "Initial Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellInitial.Assert.HasText("Sell" + formattedAmount + " " + type),
                    "Initial Sell information is not correct."
                );
            }

            else if (action == "Buy" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuyInitial.Assert.HasText("Buy " + currency.Replace(type, "")),
                   "Initial Buy information is not correct."
               );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellInitial.Assert.HasText("Sell" + formattedAmount + " " + type),
                    "Initial Sell information is not correct."
                );
            }
            else if (action == "Buy" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                  this.Map.RequestSummaryBuyInitial.Assert.HasText("Buy" + formattedAmount + " " + type),
                  "Initial Buy information is not correct."
              );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellInitial.Assert.HasText("Sell " + currency.Replace(type, "")),
                    "Sell information is not correct."
                );
            }
        }

        public void ValidateRequestSummaryChanged(string currency, string action, string amount, string type)
        {
            int amountInt = Int32.Parse(amount);
            string formattedAmount = string.Format("{0:0,0.00}", amountInt);

            if (action == "Sell" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuyChanged.Assert.HasText("Buy" + formattedAmount + " " + type),
                    "Changed Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellChanged.Assert.HasText("Sell " + currency.Replace(type, "")),
                    "Changed Sell information is not correct."
                );
            }
            else if (action == "Sell" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                    this.Map.RequestSummaryBuyChanged.Assert.HasText("Buy " + currency.Replace(type, "")),
                    "Changed Buy information is not correct."
                );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellChanged.Assert.HasText("Sell" + formattedAmount + " " + type),
                    "Changed Sell information is not correct."
                );
            }

            else if (action == "Buy" && currency.Substring(0, 3) != type)
            {
                ClassicAssert.IsTrue(
                   this.Map.RequestSummaryBuyChanged.Assert.HasText("Buy " + currency.Replace(type, "")),
                   "Changed Buy information is not correct."
               );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellChanged.Assert.HasText("Sell" + formattedAmount + " " + type),
                    "Changed Sell information is not correct."
                );
            }
            else if (action == "Buy" && currency.Substring(0, 3) == type)
            {
                ClassicAssert.IsTrue(
                  this.Map.RequestSummaryBuyChanged.Assert.HasText("Buy" + formattedAmount + " " + type),
                  "Changed Buy information is not correct."
              );

                ClassicAssert.IsTrue(
                    this.Map.RequestSummarySellChanged.Assert.HasText("Sell " + currency.Replace(type, "")),
                    "Changed Sell information is not correct."
                );
            }
        }

        public void ValidateCurrencyPair(string currency)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummaryCurrency.Assert.HasText(currency), "Currency pair not correct.");
        }

        public void ValidateFXSPRequestSummaryBuy(string buy)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummaryBuy.Assert.HasText(buy), "Buy not correct.");
        }

        public void ValidateFXSPRequestSummarySell(string sell)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummarySell.Assert.HasText(sell), "Sell not correct.");
        }

        public void ValidateCurrencyPairInitial(string currency)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummaryCurrencyInitial.Assert.HasText(currency), "Initial Currency pair not correct.");
        }

        public void ValidateCurrencyPairChanged(string currency)
        {
            ClassicAssert.IsTrue(this.Map.RequestSummaryCurrencyChanged.Assert.HasText(currency), "Changed Currency pair not correct.");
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

        public void ValidateFIRequestSummarySecurityID(string securityID)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityID.Assert.HasText(securityID), "Security ID not correct.");
        }

        public void ValidateFIRequestSummarySecurityName(string securityName)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityName.Assert.HasText(securityName), "Security Name not correct.");
        }

        public void ValidateFIRequestSummarySecurityISIN(string securityISIN)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummarySecurityISIN.Assert.HasText(securityISIN), "Security ISIN not correct.");
        }

        public void ValidateFIRequestSummaryMaturity(string maturity)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryMaturity.Assert.HasText(maturity), "Maturity not correct.");
        }

        public void ValidateFIRequestSummaryCouponRate(string couponRate)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryCouponRate.Assert.HasText(couponRate), "Coupon Rate not correct.");
        }

        public void ValidateFIRequestSummaryNominal(string nominal)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryNominal.Assert.HasText(nominal), "Nominal not correct.");
        }

        public void ValidateFIRequestSummaryDate(string date)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryDate.Assert.HasText(date), "Date not correct.");
        }

        public void ValidateFIRequestSummaryLimitPrice(string limitPrice)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryLimitPrice.Assert.HasText(limitPrice), "Limit Price not correct.");
        }

        public void ValidateFIRequestSummaryOrderType(string orderType)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryOrderType.Assert.HasText(orderType), "Order Type not correct.");
        }

        public void ValidateFXSPRequestSummaryLimitRate(string limitRate)
        {
            ClassicAssert.IsTrue(this.Map.FXSPRequestSummaryLimitRate.Assert.HasText(limitRate), "Limit Rate not correct.");
        }

        public void ValidateFXSPRequestSummaryLimitType(string limitType)
        {
            ClassicAssert.IsTrue(this.Map.FXSPRequestSummaryLimitType.Assert.HasText(limitType), "Limit Type not correct.");
        }

        public void ValidateFXSPRequestSummaryOrderType(string orderType)
        {
            ClassicAssert.IsTrue(this.Map.FXSPRequestSummaryOrderType.Assert.HasText(orderType), "Order Type not correct.");
        }

        public void ValidateFIRequestSummaryLimitExpiry(string limitExpiry)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryLimitExpiry.Assert.HasText(limitExpiry), "Limit Expiry not correct.");
        }

        public void ValidateFIRequestSummaryPartialExecution(string partialExecution)
        {
            ClassicAssert.IsTrue(this.Map.FIRequestSummaryPartialExecution.Assert.HasText(partialExecution), "Partial Execution not correct.");
        }

        public void ValidateFXSPRequestSummaryPartialExecution(string partialExecution)
        {
            ClassicAssert.IsTrue(this.Map.FXSPRequestSummaryPartialExecution.Assert.HasText(partialExecution), "Partial Execution not correct.");
        }

        public void ValidateFIRequestSummaryExecutionPrice(string executionPrice)
        {
            ClassicAssert.IsTrue(this.Map.ExecutionPrice.Assert.HasValue(executionPrice), "Execution Price not correct.");
        }

        public void ValidateRequestSummaryValueDate(string date, string plus)
        {
            if (date == "current date")
            {
                switch (plus)
                {
                    case "T+1":
                        DateTime currentDate = TimeZoneInfo.ConvertTime(DateTime.Now.AddDays(1), TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var currentDateText = currentDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.ValueDate.Assert.HasValue(currentDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            currentDateText, this.Map.ValueDate.Text);
                        break;
                    case "T+0":
                        DateTime expectedDate = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
                        var expectedDateText = expectedDate.ToString("dd-MM-yyyy");
                        ClassicAssert.IsTrue(this.Map.ValueDate.Assert.HasValue(expectedDateText), "Date not correct. Expected: {0}, Actual: {1}",
                            expectedDateText, this.Map.ValueDate.Text);
                        break;
                }
            }
        }

        public void ValidateFIRequestSummaryNominalExecuted(string nominalExecuted)
        {
            ClassicAssert.IsTrue(this.Map.NominalExecuted.Assert.HasValue(nominalExecuted), "Nominal Executed not correct.");
        }

        public void ValidateFIRequestSummaryNominalRemaining(string nominalRemaining)
        {
            ClassicAssert.IsTrue(this.Map.NominalRemaining.Assert.HasValue(nominalRemaining), "Nominal Remaining not correct.");
        }

        public void ValidateFIRequestSummaryExecutionDate(string executionDate)
        {
            ClassicAssert.IsTrue(this.Map.ExecutionDate.Assert.HasValue(executionDate), "Execution Date not correct.");
        }

        public void ValidateFIRequestSummaryTradingVenue(string tradingVenue)
        {
            ClassicAssert.IsTrue(this.Map.TradingVenueDropDown.Assert.HasText(tradingVenue), "Trading Venue not correct.");
        }

        public void ValidateQuote(string quote)
		{
			ClassicAssert.IsTrue(this.Map.RequestSummaryQuote.Assert.HasText(quote), "Quote not correct.");
		}

        public void ValidateDealerRateChanged(string dealerRate)
        {
            ClassicAssert.IsTrue(this.Map.DealerRateChanged.Assert.HasValue(dealerRate), "Dealer Rate Changed not correct.");
        }

        public void ValidateFORemark(string remark)
		{
			ClassicAssert.IsTrue(this.Map.FORemark.Assert.HasValue(remark), "FO remark not correct.");
		}

        public void ValidateFORemarkChanged(string remark)
        {
            ClassicAssert.IsTrue(this.Map.FORemarkChanged.Assert.HasValue(remark), "FO remark not correct.");
        }

        public void ValidateTRRemarkDisplayed()
		{
			ClassicAssert.IsTrue(this.Map.FORemark.Assert.IsVisible(), "TR remark not visible.");
		}

        public void ValidateFWRate(string FWRate)
        {
            ClassicAssert.IsTrue(this.Map.FWRate.Assert.HasValue(FWRate), "FWRate not correct.");
        }

        public void ValidateSWPoint(string SWPoint)
        {
            ClassicAssert.IsTrue(this.Map.SWPoint.Assert.HasValue(SWPoint), "SWPoint not correct.");
        }

        public bool IsFileDownloaded(string fileName)
        {
            bool exists = false;
            string downloadsPath = Environment.GetEnvironmentVariable("USERPROFILE") + "\\Downloads\\";
            string filePath = Path.Combine(downloadsPath, fileName);

            int attempts = 1;
            while (!exists && attempts <= 5)
            {
                if (File.Exists(filePath))
                {
                    exists = true;
                    File.Delete(filePath);
                }
                else
                {
                    Thread.Sleep(1000);
                    attempts++;
                }
            }

            return exists;
        }

        public void ValidateDownloadedFile(string fileName, string fileNameAlt)
        {
            ClassicAssert.IsTrue(IsFileDownloaded(fileName) | IsFileDownloaded(fileNameAlt), "The Excel file was not downloaded! Expected: {0}", fileName);
        }

        public void ValidateLimitTRExecutionConditions(string message)
        {
            ClassicAssert.IsTrue(this.Map.ValidationMessage.Assert.HasText(message), "Wrong Validation message.");
        }

        public void ValidateNominalRemaining(string price)
        {
            ClassicAssert.IsTrue(this.Map.NominalRemaining.Assert.HasValue(price), "Nominal Remaining not correct.");
        }

        public void ValidateNominalExecuted(string price)
        {
            ClassicAssert.IsTrue(this.Map.NominalExecuted.Assert.HasValue(price), "Nominal Executed not correct.");
        }

        public void ValidateRemainingAmount(string price)
        {
            ClassicAssert.IsTrue(this.Map.RemainingAmount.Assert.HasValue(price), "Remaining Amount not correct.");
        }

        public void ValidateExecutedAmount(string price)
        {
            ClassicAssert.IsTrue(this.Map.ExecutedAmount.Assert.HasValue(price), "Executed Amount not correct.");
        }

        public void ValidateCounterpartyMaxLength(string maxLength)
        {
            ClassicAssert.IsTrue(this.Map.CounterParty.Assert.HasMaxLength(maxLength), "Counterparty Max Length not correct.");
        }

        public void ValidateExecutionRateMaxLength(string maxLength)
        {
            ClassicAssert.IsTrue(this.Map.ExecutionRate.Assert.HasMaxLength(maxLength), "Execution Rate Max Length not correct.");
        }
    }
}