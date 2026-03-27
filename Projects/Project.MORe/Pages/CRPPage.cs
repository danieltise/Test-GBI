using Automation.Common;
using Project.MORe.Models;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using iText.Layout.Element;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Threading;

namespace Project.MORe.Pages
{
    public class CRPPage : Page<CRPSelectors, CRPValidators>
    {
        public void NavigatetoTabs(string tabs)
        {
            switch (tabs)
            {
                case Constants.CRPRiskProfilingTab:
                    CommonPageActions.MoveToElement(this.Map.CRPRiskProfileTab);
                    this.Map.CRPRiskProfileTab.Wait.IsClickable();
                    this.Map.CRPRiskProfileTab.Click();
                    break;
                case Constants.CRPTotalRiskScoreTab:
                    CommonPageActions.MoveToElement(this.Map.CRPTotalRiskScoreTab);
                    this.Map.CRPTotalRiskScoreTab.Wait.IsClickable();
                    this.Map.CRPTotalRiskScoreTab.Click();
                    break;
            }
        }

        public void SelectMandatoryResonse()
        {
            ClassicAssert.IsTrue(this.Map.CRPQuestion6.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.CRPQuestion6);
            Console.WriteLine("Expected:" + Constants.PrimaryCitizenship + "\nActual:" + this.Map.CRPQuestion6.Value());

            if (this.Map.CRPQuestion6.Value().Contains(Constants.PrimaryCitizenship) && !this.Map.CRPQuestion7FirstResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7FirstResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7FirstResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(Constants.PrimaryCitizenship) && !this.Map.CRPQuestion7SecondResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7SecondResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7SecondResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }
        }

        public void SelectNLMandatoryResonse()
        {
            ClassicAssert.IsTrue(this.Map.NLCRPQuestion5.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.NLCRPQuestion5);
            Console.WriteLine("Expected:" + Constants.NLPrimaryCitizenship + "\nActual:" + this.Map.NLCRPQuestion5.Value());

            if (this.Map.NLCRPQuestion5.Value().Contains(Constants.NLPrimaryCitizenship) && !this.Map.NLCRPQuestion6FirstResponse.Assert.IsSelected())
            {
                if (this.Map.NLCRPQuestion6FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.NLCRPQuestion6FirstResponse);
                    ClassicAssert.IsTrue(this.Map.NLCRPQuestion6FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.NLCRPQuestion6FirstResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(Constants.NLPrimaryCitizenship) && !this.Map.NLCRPQuestion6SecondResponse.Assert.IsSelected())
            {
                if (this.Map.NLCRPQuestion6SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.NLCRPQuestion6SecondResponse);
                    ClassicAssert.IsTrue(this.Map.NLCRPQuestion6SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.NLCRPQuestion6SecondResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }
        }

        public void SelectMandatoryResonsefromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            ClassicAssert.IsTrue(this.Map.CRPQuestion6.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.CRPQuestion6);
            Console.WriteLine("Expected:" + customerData.PrimaryCitizenship + "\nActual:" + this.Map.CRPQuestion6.Value());

            if (this.Map.CRPQuestion6.Value().Contains(customerData.PrimaryCitizenship) && !this.Map.CRPQuestion7FirstResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7FirstResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7FirstResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(customerData.PrimaryCitizenship) && !this.Map.CRPQuestion7SecondResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7SecondResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7SecondResponse.Click();
                    Thread.Sleep(500);
                    PagesInit.CRPPage.SaveRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
                }
            }
        }

        public void CompleteRiskProfilingScreen()
        {
            ClassicAssert.IsTrue(this.Map.CRPQuestion6.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.CRPQuestion6);
            Console.WriteLine("Expected:" + Constants.PrimaryCitizenship + "\nActual:" + this.Map.CRPQuestion6.Value());

            if (this.Map.CRPQuestion6.Value().Contains(Constants.PrimaryCitizenship) && !this.Map.CRPQuestion7FirstResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7FirstResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7FirstResponse.Click();
                    Thread.Sleep(500);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(Constants.PrimaryCitizenship) && !this.Map.CRPQuestion7SecondResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7SecondResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7SecondResponse.Click();
                    Thread.Sleep(500);
                }
            }

            this.Map.CRPQuestion1Notes.Clear();
            this.Map.CRPQuestion1Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion2Notes.Clear();
            this.Map.CRPQuestion2Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion3Notes.Clear();
            this.Map.CRPQuestion3Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion4Notes.Clear();
            this.Map.CRPQuestion4Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPProductNotes.Clear();
            this.Map.CRPProductNotes.SendKeys(Constants.RandomText(50));
            PagesInit.CRPPage.SaveRiskProfilingTab();
            PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
        }

        public void CompleteNLRiskProfilingScreen()
        {
            ClassicAssert.IsTrue(this.Map.NLCRPQuestion5.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.CRPQuestion6);
            Console.WriteLine("Expected:" + Constants.NLPrimaryCitizenship + "\nActual:" + this.Map.NLCRPQuestion5.Value());

            if (this.Map.NLCRPQuestion5.Value().Contains(Constants.NLPrimaryCitizenship) && !this.Map.NLCRPQuestion6FirstResponse.Assert.IsSelected())
            {
                if (this.Map.NLCRPQuestion6FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.NLCRPQuestion6FirstResponse);
                    ClassicAssert.IsTrue(this.Map.NLCRPQuestion6FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.NLCRPQuestion6FirstResponse.Click();
                    Thread.Sleep(500);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(Constants.NLPrimaryCitizenship) && !this.Map.NLCRPQuestion6SecondResponse.Assert.IsSelected())
            {
                if (this.Map.NLCRPQuestion6SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.NLCRPQuestion6SecondResponse);
                    ClassicAssert.IsTrue(this.Map.NLCRPQuestion6SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.NLCRPQuestion6SecondResponse.Click();
                    Thread.Sleep(500);
                }
            }

            this.Map.CRPQuestion1Notes.Clear();
            this.Map.CRPQuestion1Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion2Notes.Clear();
            this.Map.CRPQuestion2Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion3Notes.Clear();
            this.Map.CRPQuestion3Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion4Notes.Clear();
            this.Map.CRPQuestion4Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPProductNotes.Clear();
            this.Map.CRPProductNotes.SendKeys(Constants.RandomText(50));
            PagesInit.CRPPage.SaveRiskProfilingTab();
            PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
        }

        public void CompleteRiskProfilingScreenfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            ClassicAssert.IsTrue(this.Map.CRPQuestion6.Wait.IsVisible());
            CommonPageActions.MoveToElement(this.Map.CRPQuestion6);
            Console.WriteLine("Expected:" + customerData.PrimaryCitizenship + "\nActual:" + this.Map.CRPQuestion6.Value());

            if (this.Map.CRPQuestion6.Value().Contains(customerData.PrimaryCitizenship) && !this.Map.CRPQuestion7FirstResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7FirstResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7FirstResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7FirstResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7FirstResponse.Click();
                    Thread.Sleep(500);
                }
            }

            if (!this.Map.CRPQuestion6.Value().Contains(customerData.PrimaryCitizenship) && !this.Map.CRPQuestion7SecondResponse.Assert.IsSelected())
            {
                if (this.Map.CRPQuestion7SecondResponse.Assert.IsClickable())
                {
                    CommonPageActions.MoveToElement(this.Map.CRPQuestion7SecondResponse);
                    ClassicAssert.IsTrue(this.Map.CRPQuestion7SecondResponse.Wait.IsVisible());
                    Thread.Sleep(500);
                    this.Map.CRPQuestion7SecondResponse.Click();
                    Thread.Sleep(500);
                }
            }

            this.Map.CRPQuestion1Notes.Clear();
            this.Map.CRPQuestion1Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion2Notes.Clear();
            this.Map.CRPQuestion2Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion3Notes.Clear();
            this.Map.CRPQuestion3Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPQuestion4Notes.Clear();
            this.Map.CRPQuestion4Notes.SendKeys(Constants.RandomText(50));
            this.Map.CRPProductNotes.Clear();
            this.Map.CRPProductNotes.SendKeys(Constants.RandomText(50));
            PagesInit.CRPPage.SaveRiskProfilingTab();
            PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPRiskProfilingFeedback);
        }

        public void SaveRiskProfilingTab()
        {
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            CommonPageActions.MoveToElement(this.Map.CRPRiskProfilingSaveButton);
            this.Map.CRPRiskProfilingSaveButton.Wait.IsClickable();
            this.Map.CRPRiskProfilingSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void CompleteTotalRiskScoreTab()
        {
            this.Map.CRPTotalRiskNotes.Clear();
            this.Map.CRPTotalRiskNotes.SendKeys(Constants.RandomText(50));
            this.Map.CRPExceptionYesButton.Click();
            this.Map.CRPExceptionRiskExpiryDate.Click();
            this.Map.CRPExceptionRiskExpiryDate.Clear();
            this.Map.CRPExceptionRiskExpiryDate.SendKeys(DateTime.Today.ToString("dd-MM-YYYY"));
            this.Map.CRPExceptionReasonNotes.Clear();
            this.Map.CRPExceptionReasonNotes.SendKeys(Constants.RandomText(50));
        }

        public void SaveTotalRiskScoreTab()
        {
            CommonPageActions.MoveToElement(this.Map.CRPTotalRiskScoreSaveButton);
            this.Map.CRPTotalRiskScoreSaveButton.Wait.IsClickable();
            this.Map.CRPTotalRiskScoreSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }
    }
}