using Automation.Common;
using Project.Deal.Selectors;
using Project.Deal.Validators;
using NUnit.Framework.Legacy;

namespace Project.Deal.Pages
{
    public class FODashboardPage : Page<FODashboardSelectors, FODashboardValidator>
    {
        public void OpenNewUtilizationRequestForm()
        {
            this.Map.NewUtilizationButton.Click();
        }

        public void SwitchToPopup()
        {
            this.Map.IFrame.Wait.IsVisible();
            Driver.Browser.SwitchTo().Frame(this.Map.IFrame.Element);
        }

        public void SwitchToMainFrame()
        {
            Driver.Browser.SwitchTo().DefaultContent();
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

        public void SubmitRequest()
        {
            this.Map.SubmitButton.Wait.IsEnabled();
            this.Map.SubmitButton.Click();
            SwitchToMainFrame();
        }

        public void ConfirmApproval()
        {
            this.Map.ApproveButton.Wait.IsClickable();
            this.Map.ApproveButton.Click();
        }

        public void SelectNonCashTransactionType()
        {
            this.Map.NonCashTransactionType.Wait.IsClickable();
            this.Map.NonCashTransactionType.Click();
            WaitForLoadingMessage();
        }

        public void TypeCustomerNoMnemonic(string customerNoMnemonic)
        {
            this.Map.CustomerNoMnemonic.Wait.IsEnabled();
            this.Map.CustomerNoMnemonic.SendKeys(customerNoMnemonic);
        }

        public void SelectCustomerName()
        {
            this.Map.CustomerNameFromTheList.Click();
        }

        public void SelectKomgo()
        {
            this.Map.KomgoOptionYes.Wait.IsClickable();
            this.Map.KomgoOptionYes.Click();
        }

        public void SelectKomgoOriginated()
        {
            this.Map.KomgoOriginatedYes.Wait.IsClickable();
            this.Map.KomgoOriginatedYes.Click();
        }

        public void TypeLoanAmount(string loanAmount)
        {
            this.Map.LoanAmount.Wait.IsClickable();
            this.Map.LoanAmount.Click();
            this.Map.LoanAmount.SendKeysDefault(loanAmount);
        }

        public void SelectTransactionCurrency(string currency)
        {
            this.Map.TransactionCurrencyDropDown.Wait.IsClickable();
            this.Map.TransactionCurrencyDropDown.Click();
            this.Map.CurrencySearchBox.Wait.IsClickable();
            this.Map.CurrencySearchBox.SendKeysDefault(currency);
            this.Map.CurrencySearchBox.SendKeysDefault("\n");
            // Workaround for the loading mask
            Thread.Sleep(200);
        }

        public void SelectTypeOfProduct(string productType)
        {
            this.Map.TypeOfProductDropDown.Wait.IsClickable();
            this.Map.TypeOfProductDropDown.Click();
            this.Map.TypeOfProductSearchBox.Wait.IsClickable();
            this.Map.TypeOfProductSearchBox.SendKeysDefault(productType);
            this.Map.TypeOfProductSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void FillLineCode(string lineCode)
        {
            this.Map.LineCodeDropDown.Wait.IsClickable();
            this.Map.LineCodeDropDown.Click();
            this.Map.LineCodeSearchBox.Wait.IsClickable();
            this.Map.LineCodeSearchBox.SendKeysDefault(lineCode);
            this.Map.LineCodeSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void FillSoldAmout(string soldAmount)
        {
            CommonPageActions.ScrollToElement(Map.SoldAmount);
            this.Map.SoldAmount.Wait.IsEnabled();
            this.Map.SoldAmount.Click();
            this.Map.SoldAmount.Clear();
            this.Map.SoldAmount.SendKeysDefault(soldAmount);
        }

        public void SelectSoldCurrency(string currency)
        {
            this.Map.SoldAmountCCYDropDown.Wait.IsClickable();
            this.Map.SoldAmountCCYDropDown.Click();
            this.Map.SoldCurrencySearchBox.Wait.IsClickable();
            this.Map.SoldCurrencySearchBox.SendKeysDefault(currency);
            this.Map.SoldCurrencySearchBox.SendKeysDefault("\n");
            // Workaround for the loading mask
            Thread.Sleep(200);
        }

        public void SelectTrmCategory(string trmCategory)
        {
            this.Map.TrmCategoryDropDown.Wait.IsClickable();
            this.Map.TrmCategoryDropDown.Click();
            this.Map.TrmCategorySearchBox.Wait.IsClickable();
            this.Map.TrmCategorySearchBox.SendKeysDefault(trmCategory);
            this.Map.TrmCategorySearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void SelectDepartmentCode(string departmentCode)
        {
            this.Map.AdditionalTxnInfoLink.Wait.IsClickable();
            this.Map.AdditionalTxnInfoLink.Click();
            this.Map.DepartmentCodeDropDown.Wait.IsClickable();
            this.Map.DepartmentCodeDropDown.Click();
            this.Map.DepartmentCodeSearchBox.Wait.IsClickable();
            this.Map.DepartmentCodeSearchBox.SendKeysDefault(departmentCode);
            this.Map.DepartmentCodeSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
        }

        public void FillInPrimaryCollateralCode()
        {
            this.Map.AdditionalTxnInfoLink.Wait.IsClickable();
            this.Map.AdditionalTxnInfoLink.Click();
            this.Map.PrimaryCollateralCodeDropDown.Wait.IsClickable();
            this.Map.PrimaryCollateralCodeDropDown.Click();
            this.Map.PrimaryCollateralCodeSearchBox.Wait.IsClickable();
            this.Map.PrimaryCollateralCodeSearchBox.SendKeysDefault(Constants.AUTOMATIC_BOOK_PRIMARYCOLLATERALCODE);
            this.Map.PrimaryCollateralCodeSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
        }

        public void FillInDrawdownAccountNo()
        {
            this.Map.DrawdownAccountNoInput.Wait.IsEnabled();
            this.Map.DrawdownAccountNoInput.SendKeys(Constants.AUTOMATIC_BOOK_DRAWDOWNACCOUNTNO);

            this.Map.DrawdownAccountNoFromTheList.Wait.IsClickable();
            this.Map.DrawdownAccountNoFromTheList.Click();
            WaitForLoadingMessage();
        }

        public void SelectInterestResetFrequency(string interestResetFrequency)
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.PricingLink.Click();
            this.Map.InterestResetFrequencyDropDown.Wait.IsClickable();
            this.Map.InterestResetFrequencyDropDown.Click();
            this.Map.InterestResetFrequencySearchBox.Wait.IsClickable();
            this.Map.InterestResetFrequencySearchBox.SendKeysDefault(interestResetFrequency);
            this.Map.InterestResetFrequencySearchBox.SendKeysDefault("\n");
        }

        public void FillInterestRate(string interestRate)
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.InterestRateInput.Wait.IsClickable();
            this.Map.InterestRateInput.Click();
            this.Map.InterestRateInput.SendKeysDefault(interestRate);
        }

        public void SaveUtilizationRequestDetails()
        {
            this.Map.SaveButton.Wait.IsClickable();
            this.Map.SaveButton.Click();
        }

        public void CloseUtilizationRequestPopup()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.CloseButton.Wait.IsClickable();
            this.Map.CloseButton.Click();
            SwitchToMainFrame();
        }

        public string GetCufNumber()
        {
            this.Map.CufNumber.Wait.IsClickable();
            this.Map.NotificationContainer.Wait.AttributeHasValue("style", "overflow: hidden; display: block");
            return this.Map.CufNumber.Text;
        }

        public async Task DeleteUtilizationRequest(string cufNumber = Constants.CUF_NUMBER, string customerRef = Constants.CUSTOMER_REFERENCE)
        {
            await DealUnitTest.Init(Constants.GMS_USER, Constants.USER_PASSWORD).DeleteUtilizationRequest(new Data.DeleteUtilizationRequestData(cufNumber, customerRef));
        }

        public string GetTotalRequestsNumber()
        {
            return this.Map.TotalRequestsCounter.Text;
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
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.EditRequestLink.Wait.HasText(Constants.CUSTOMER_NAME);
            this.Map.EditRequestLink.Wait.IsClickable();
            this.Map.EditRequestLink.Click();
        }

        public void OpenCommentsTabOnPopup()
        {
            this.Map.CommentsTabEnabledOnPopup.Wait.IsClickable();
            this.Map.CommentsTabEnabledOnPopup.Click();
        }

        public void ClickAddCommentButton()
        {
            this.Map.AddCommentButton.Click();
        }

        public void AddCommentRecepients(List<string> departments)
        {
            this.Map.CommentRecepientsInput.Click();

            foreach (string department in departments)
            {
                this.Map.CommentRecepientsInput.SendKeysDefault(department);
                this.Map.CommentRecepientsInput.SendKeysDefault("\n");
            }
        }

        public void FillComment(string comment)
        {
            this.Map.CommentTextInput.Wait.IsClickable();
            this.Map.CommentTextInput.SendKeysDefault(comment);
        }

        public void ClearComment()
        {
            this.Map.CommentTextInput.Wait.IsClickable();
            this.Map.CommentTextInput.Clear();
        }

        public void ClickAddCommentLink()
        {
            this.Map.AddCommentLink.Wait.IsEnabledCustom();
            this.Map.AddCommentLink.Click();
        }

        public void ClickSendCommentLink()
        {
            this.Map.SendCommentLink.Wait.IsEnabledCustom();
            this.Map.SendCommentLink.Click();
        }

        public void ClickEditCommentLink()
        {
            this.Map.EditCommentLink.Wait.IsEnabledCustom();
            this.Map.EditCommentLink.Click();
        }

        public void ClickUpdateCommentLink()
        {
            this.Map.UpdateCommentLink.Wait.IsEnabledCustom();
            this.Map.UpdateCommentLink.Click();
        }

        public void OpenDepartmentsTabOnPopup()
        {
            this.Map.DepartmentsTabEnabledOnPopup.Wait.IsClickable();
            this.Map.DepartmentsTabEnabledOnPopup.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void OpenTDDChecksTabOnPopup()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.TDDChecksTabEnabledOnPopup.Wait.IsClickable();
            this.Map.TDDChecksTabEnabledOnPopup.Click();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void OpenActionsMenu()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.HamburgerIcon.Wait.IsClickable();
            this.Map.HamburgerIcon.Click();
        }

        public void ClickCancelInMenu()
        {
            this.Map.CancelLinkInMenu.Wait.IsClickable();
            this.Map.CancelLinkInMenu.Click();
        }

        public void ClickSendToTCFMidOffice()
        {
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.SendToTCFMidOfficeButton.Wait.IsClickable();
            this.Map.SendToTCFMidOfficeButton.Click();
        }

        public void ConfirmCancellation()
        {
            this.Map.ConfirmCancellationButton.Wait.IsClickable();
            this.Map.ConfirmCancellationButton.Click();
            //WaitForLoadingMessage();
        }

        public void FillCancellationComment(string comment)
        {
            this.Map.CancellationTextInput.Wait.IsClickable();
            this.Map.CancellationTextInput.SendKeysDefault(comment);
        }

        public void ClickDeleteInMenu()
        {
            this.Map.DeleteLinkInMenu.Wait.IsClickable();
            this.Map.DeleteLinkInMenu.Click();
        }

        public void ClickCloneInMenu()
        {
            this.Map.CloneLinkInMenu.Wait.IsClickable();
            this.Map.CloneLinkInMenu.Click();
        }

        public void ConfirmDeletion()
        {
            this.Map.ConfirmDeletionButton.Wait.IsClickable();
            this.Map.ConfirmDeletionButton.Click();
        }

        public void FillDeletionComment(string comment)
        {
            this.Map.DeletionTextInput.Wait.IsClickable();
            this.Map.DeletionTextInput.SendKeysDefault(comment);
        }

        public void ExpandFiltersSection()
        {
            this.Map.FiltersButton.Wait.IsClickable();
            this.Map.FiltersButton.Click();
        }

        public void FilterFillInCustomer()
        {
            this.Map.FilterCustomerName.Wait.IsClickable();
            this.Map.FilterCustomerName.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault(Constants.CUSTOMER_NAME);
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void FilterApplyButtonClick()
        {
            this.Map.FilterApplyButton.Wait.IsClickable();
            this.Map.FilterApplyButton.Click();
        }

        public void FilterFillInCUF()
        {
            this.Map.FilterCUFNumberField.Wait.IsClickable();
            this.Map.FilterCUFNumberField.Click();
            this.Map.FilterCUFNumberField.SendKeysDefault(Constants.CUF_NUMBER);
        }

        public void FilterFillInAmountFrom()
        {
            this.Map.FilterAmountFrom.Wait.IsClickable();
            this.Map.FilterAmountFrom.SendKeysDefault(Constants.AMOUNT);
        }

        public void FilterFillInAmountTo()
        {
            this.Map.FilterAmountTo.Wait.IsClickable();
            this.Map.FilterAmountTo.SendKeysDefault(Constants.AMOUNT);
        }

        public void FilterFillInCurrency()
        {
            this.Map.FilterCurrencyField.Wait.IsClickable();
            this.Map.FilterCurrencyField.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault(Constants.CURRENCY);
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void FilterFillInStatus(string status)
        {
            this.Map.FilterStatusField.Wait.IsClickable();
            this.Map.FilterStatusField.Click();
            this.Map.FilterFOStatusSelectAllCheckBox.Wait.IsClickable();
            this.Map.FilterFOStatusSelectAllCheckBox.Click();
            this.Map.FilterFOStatusProgressCheckBox.Wait.IsClickable();
            this.Map.FilterFOStatusProgressCheckBox.Click();
        }

        public void FilterFillInBO()
        {
            this.Map.FilterBackOfficeField.Wait.IsClickable();
            this.Map.FilterBackOfficeField.Click();
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("CCD");
            this.Map.FilterFieldDropdownSearch.SendKeysDefault("\n");
        }

        public void OpenCommentsTabOnDashboard()
        {
            WaitForLoadingMessage();
            this.Map.DetailsScreenComments.Wait.IsClickable();
            this.Map.DetailsScreenComments.Click();
        }

        public void FillInDepartmentsInPopup()
        {
            // CCD is always checked for customers not available in CATS application
            // this.Map.CCDDepartmentsInPopup.Wait.IsClickable();
            // this.Map.CCDDepartmentsInPopup.Click();
            // WaitForLoadingMessage();
            this.Map.CFIDepartmentsInPopup.Wait.IsClickable();
            this.Map.CFIDepartmentsInPopup.Click();
            WaitForLoadingMessage();
        }

        public void SetCreditInsuranceYes()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.CreditInsuranceYes.Wait.IsClickable();
            this.Map.CreditInsuranceYes.Click();
        }

        public void FillInCreditInsurance(string company, string type, string explanation)
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.AddCreditInsuranceDetails.Wait.IsClickable();
            this.Map.AddCreditInsuranceDetails.Click();
            this.Map.InsuranceCompany.SendKeysDefault(company);
            this.Map.InsuranceType.Wait.IsClickable();
            this.Map.InsuranceType.Click();
            WaitForLoadingMessage();
            this.Map.InsuranceTypeSearch.Wait.IsClickable();
            this.Map.InsuranceTypeSearch.SendKeysDefault(type);
            WaitForLoadingMessage();
            this.Map.InsuranceTypeSearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.InsuranceExplanation.SendKeysDefault(explanation);
            this.Map.CreditInsuranceSave.Click();
        }

        public void ClickTransactionLink()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.TransactionLink.Wait.IsClickable();
            this.Map.TransactionLink.Click();
        }

        public void ClickRelationLink()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.RelationsLink.Wait.IsClickable();
            this.Map.RelationsLink.Click();
        }

        public void ClickAgreementLink()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.AgreementLink.Wait.IsClickable();
            this.Map.AgreementLink.Click();
        }

        public void PressAddSupplierButton()
        {
            this.Map.AddSupplierButton.Wait.IsClickable();
            this.Map.AddSupplierButton.Click();
        }

        public void FillInSupplier()
        {
            this.Map.SupplierDropdown.Wait.IsClickable();
            this.Map.SupplierDropdown.Click();
            this.Map.SupplierDropdownSearch.Wait.IsClickable();
            this.Map.SupplierDropdownSearch.SendKeys("DEAL");
            this.Map.SupplierDropdownSearch.SendKeysDefault("\n");
            this.Map.SupplierCurrency.Click();
            this.Map.SupplierCurrencySearch.Wait.IsClickable();
            this.Map.SupplierCurrencySearch.SendKeys("EUR");
            this.Map.SupplierCurrencySearch.SendKeysDefault("\n");
            this.Map.SupplierTerms.Wait.IsClickable();
            this.Map.SupplierTerms.Click();
            this.Map.SupplierTermsSearch.SendKeys("Ex");
            this.Map.SupplierTermsSearch.SendKeysDefault("\n");
            this.Map.SupplierCountry.Wait.IsClickable();
            this.Map.SupplierCountry.Click();
            this.Map.SupplierCountrySearch.SendKeys("ROMANIA");
            this.Map.SupplierCountrySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.SupplierPort.Wait.IsClickable();
            this.Map.SupplierPort.Click();
            this.Map.SupplierPortSearch.SendKeys("CONSTANTA");
            WaitForLoadingMessage();
            this.Map.SupplierPortSearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.SupplierCommodity.Wait.IsClickable();
            this.Map.SupplierCommodity.Click();
            this.Map.SupplierCommoditySearch.SendKeys("ALUMINUM");
            WaitForLoadingMessage();
            this.Map.SupplierCommoditySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.SupplierSaveButton.Wait.IsClickable();
            this.Map.SupplierSaveButton.Click();
        }

        public void AddBuyerButton()
        {
            this.Map.AddBuyerButton.Wait.IsClickable();
            this.Map.AddBuyerButton.Click();
        }

        public void FillInBuyer()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.BuyerDropdown.Wait.IsClickable();
            this.Map.BuyerDropdown.Click();
            this.Map.BuyerDropdownSearch.Wait.IsClickable();
            this.Map.BuyerDropdownSearch.SendKeys("relation");
            this.Map.BuyerDropdownSearch.SendKeysDefault("\n");
            this.Map.BuyerCurrency.Wait.IsClickable();
            this.Map.BuyerCurrency.Click();
            this.Map.BuyerCurrencySearch.SendKeys("EUR");
            this.Map.BuyerCurrencySearch.SendKeysDefault("\n");
            this.Map.BuyerInstrument.Wait.IsClickable();
            this.Map.BuyerInstrument.Click();
            this.Map.BuyerInstrumentSearch.SendKeysDefault("leasing");
            this.Map.BuyerInstrumentSearch.SendKeysDefault("\n");
            this.Map.BuyerTerms.Wait.IsClickable();
            this.Map.BuyerTerms.Click();
            this.Map.BuyerTermsSearch.SendKeysDefault("works");
            this.Map.BuyerTermsSearch.SendKeysDefault("\n");
            this.Map.BuyerQuality.Wait.IsClickable();
            this.Map.BuyerQuality.Click();
            this.Map.BuyerQualitySearch.SendKeys("credit");
            this.Map.BuyerQualitySearch.SendKeysDefault("\n");
            this.Map.BuyerCountry.Wait.IsClickable();
            this.Map.BuyerCountry.Click();
            this.Map.BuyerCountrySearch.SendKeys("antarctica");
            this.Map.BuyerCountrySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.BuyerPort.Wait.IsClickable();
            this.Map.BuyerPort.Click();
            this.Map.BuyerPortSearch.SendKeys("any");
            this.Map.BuyerPortSearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.BuyerCommodity.Wait.IsClickable();
            this.Map.BuyerCommodity.Click();
            this.Map.BuyerCommoditySearch.SendKeysDefault("aluminia");
            this.Map.BuyerCommoditySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            CommonPageActions.MoveToElement(this.Map.BuyerSaveButton);
            this.Map.BuyerSaveButton.Wait.IsClickable();
            this.Map.BuyerSaveButton.Click();
        }

        public void ClickAddForwarderButton()
        {
            this.Map.AddForwarderButton.Wait.IsClickable();
            this.Map.AddForwarderButton.Click();
        }
        public void FillInForwarder()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.ForwarderDropdown.Wait.IsClickable();
            this.Map.ForwarderDropdown.Click();
            this.Map.ForwarderDropdownSearch.SendKeys("deal");
            this.Map.ForwarderDropdownSearch.SendKeysDefault("\n");

            this.Map.ForwarderCountry.Wait.IsClickable();
            this.Map.ForwarderCountry.Click();
            this.Map.ForwarderCountrySearch.SendKeys("netherlands");
            this.Map.ForwarderCountrySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.ForwarderCity.Wait.IsClickable();
            this.Map.ForwarderCity.SendKeys("amsterdam");
            WaitForLoadingMessage();
            CommonPageActions.MoveToElement(this.Map.ForwarderSaveButton);
            this.Map.ForwarderSaveButton.Wait.IsClickable();
            this.Map.ForwarderSaveButton.Click();
        }

        public void ClickAddWarehouseButton()
        {
            this.Map.AddWarehouseButton.Wait.IsClickable();
            this.Map.AddWarehouseButton.Click();
        }

        public void FillInWarehouse()
        {
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
            this.Map.WarehouseDropdown.Wait.IsClickable();
            this.Map.WarehouseDropdown.Click();
            this.Map.WarehouseDropdownSearch.SendKeys("warehouse");
            this.Map.WarehouseDropdownSearch.SendKeysDefault("\n");

            this.Map.WarehouseCountry.Wait.IsClickable();
            this.Map.WarehouseCountry.Click();
            this.Map.WarehouseCountrySearch.SendKeys("netherlands");
            this.Map.WarehouseCountrySearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();

            this.Map.WarehouseCity.Wait.IsClickable();
            this.Map.WarehouseCity.SendKeys("amsterdam");
            WaitForLoadingMessage();
            CommonPageActions.MoveToElement(this.Map.WarehouseSaveButton);
            this.Map.WarehouseSaveButton.Wait.IsClickable();
            this.Map.WarehouseSaveButton.Click();
        }

        public void FillInAgent()
        {
            this.Map.AgentField.Wait.IsClickable();
            this.Map.AgentField.Click();
            this.Map.AgentField.SendKeysDefault("agent");
            this.Map.AgentField.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void FillInInsurance()
        {
            this.Map.InsuranceDropdown.Wait.IsClickable();
            this.Map.InsuranceDropdown.Click();
            this.Map.InsuranceSearch.SendKeysDefault("strong");
            this.Map.InsuranceSearch.SendKeysDefault("\n");
        }

        public void FillInIssuance()
        {
            this.Map.IssuanceYes.Wait.IsClickable();
            this.Map.IssuanceYes.Click();
        }

        public void FillInNegotiation()
        {
            this.Map.NegotiationTextArea.Wait.IsClickable();
            this.Map.NegotiationTextArea.Click();
            this.Map.NegotiationTextArea.SendKeys("This is just a Negotiation test");
        }

        public void FillInDiscounting()
        {
            this.Map.DiscountingTextArea.Wait.IsClickable();
            this.Map.DiscountingTextArea.Click();
            this.Map.DiscountingTextArea.SendKeys("This is just a Discounting test");
        }

        public void FillInDeferred()
        {
            this.Map.DeferredTextArea.Wait.IsClickable();
            this.Map.DeferredTextArea.Click();
            this.Map.DeferredTextArea.SendKeysDefault("This is just a Deferred test");
        }

        public void FillInChargeCode()
        {
            this.Map.ChargeCodeField.Wait.IsClickable();
            this.Map.ChargeCodeField.Click();
            this.Map.ChargeCodeSearch.SendKeys("flat");
            this.Map.ChargeCodeSearch.SendKeysDefault("\n");
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void FillInChargeAmount()
        {
            this.Map.ChargeCodeAmount.Wait.IsClickable();
            this.Map.ChargeCodeAmount.Click();
            WaitForLoadingMessage();
            this.Map.ChargeCodeAmount.SendKeysDefault("10000");
            WaitForLoadingMessage();
        }

        public void FillInChargeDate()
        {
            this.Map.ChargeCodeDate.Wait.IsClickable();
            this.Map.ChargeCodeDate.Click();
            WaitForLoadingMessage();
            this.Map.ChargeCodeDate.SendKeysDefault(DateTime.Now.Date.ToString("dd-MM-yyyy"));
            WaitForLoadingMessage();
        }

        public void SetCommissionYes()
        {
            this.Map.CommissionYes.Wait.IsClickable();
            this.Map.CommissionYes.Click();
            WaitForLoadingMessage();
            this.Map.LoadingMaskEnabled.Wait.IsNotVisible();
        }

        public void FillInCommissionType()
        {
            this.Map.CommissionTypeDropdown.Wait.IsClickable();
            this.Map.CommissionTypeDropdown.Click();
            this.Map.CommissionTypeSearch.SendKeysDefault("rate");
            this.Map.CommissionTypeSearch.SendKeysDefault("\n");
        }

        public void FillInCommissionRate()
        {
            this.Map.CommissionRate.Wait.IsClickable();
            this.Map.CommissionRate.Click();
            this.Map.CommissionRate.SendKeysDefault("10");
        }

        public void FillInCommissionFrequency()
        {
            this.Map.CommissionFrequencyDropdown.Wait.IsClickable();
            this.Map.CommissionFrequencyDropdown.Click();
            this.Map.CommissionFrequencySearch.SendKeysDefault("flat");
            this.Map.CommissionFrequencySearch.SendKeysDefault("\n");
        }

        public void FillInCommissionMinnimum()
        {
            this.Map.CommissionMinimum.Wait.IsClickable();
            this.Map.CommissionMinimum.Click();
            WaitForLoadingMessage();
            this.Map.CommissionMinimum.SendKeysDefault("10");
        }

        public void FillInPricingInstructions()
        {
            this.Map.PricingInstructions.Wait.IsClickable();
            this.Map.PricingInstructions.Click();
            this.Map.PricingInstructions.SendKeysDefault("This is just a Test!");
        }

        public void FillInRegistryCode()
        {
            this.Map.RegistryCodeDropDown.Wait.IsClickable();
            this.Map.RegistryCodeDropDown.Click();
            this.Map.RegistryCodeSearchBox.Wait.IsClickable();
            this.Map.RegistryCodeSearchBox.SendKeysDefault(Constants.DETAILS_REGISTRY_CODE);
            this.Map.RegistryCodeSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
        }

        public void FillInRegistryCodeForAutomaticBooking()
        {
            this.Map.RegistryCodeDropDown.Wait.IsClickable();
            this.Map.RegistryCodeDropDown.Click();
            this.Map.RegistryCodeSearchBox.Wait.IsClickable();
            this.Map.RegistryCodeSearchBox.SendKeysDefault(Constants.AUTOMATIC_BOOK_DETAILS_REGISTRY_CODE);
            this.Map.RegistryCodeSearchBox.SendKeysDefault("\n");
            WaitForLoadingMessage();
        }

        public void InputDone()
        {
            this.Map.InputDoneButton.Wait.IsEnabledCustom();
            this.Map.InputDoneButton.Wait.IsClickable();
            this.Map.InputDoneButton.Click();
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

        public void ClickContinueButton()
        {
            SwitchToPopup();
            this.Map.ContinueButton.Wait.IsClickable();
            this.Map.ContinueButton.Click();
        }
    }
}