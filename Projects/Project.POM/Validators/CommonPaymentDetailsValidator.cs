using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Automation.Common;
using Project.POM.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Project.POM.Validators
{
    public class CommonPaymentDetailsValidator : Validator<CommonPaymentDetailsSelectors>
    {
        public void ValidateTrAlertsDisplayed()
        {
            ClassicAssert.IsTrue(
                this.Map.TRAlertDetails.Wait.IsClickable(),
                "TR alerts not displayed!");
        }

        public void ValidateTddAlertsDisplayed()
        {
            Thread.Sleep(4000);
            CommonPageActions.ScrollToElement2(this.Map.TDDAlertSection);
            this.Map.TDDAlertSection.Wait.IsVisible();
            ClassicAssert.IsTrue(
                this.Map.TDDAlertDetails.Wait.IsClickable(),
                "TDD alerts not displayed!");
        }

        public void ValidateIBAlertsDisplayed()
        {
            Thread.Sleep(3000);
            CommonPageActions.MoveToElement(this.Map.IBAlertDetails);
            ClassicAssert.IsTrue(
                this.Map.IBAlertDetails.Wait.IsClickable(),
                "IB alerts not displayed!");
        }

        public void ValidateComment(string? comment)
        {
            ClassicAssert.IsTrue(
                this.Map.CommentContainer.Wait.HasText(comment),
               "Comment not correct! Expected {0} Actual {1}", comment, this.Map.CommentContainer.Text);
        }

        public void ValidateAttachement(string? documentType)
        {
            ClassicAssert.IsTrue(
                this.Map.AttachementContainer.Wait.HasText(documentType),
               "Attachment was not uploaded! Expected {0} Actual {1}", documentType, this.Map.AttachementContainer.Text);
        }

        public void ValidateDocument()
        {
            ClassicAssert.IsTrue(
                this.Map.Document.Wait.IsVisible(),
                "Document is not displayed!");
        }

        private static string NormalizeText(string text)
        {
            return string.Join(" ",
                text.Replace("\r", "")
                    .Replace("\n", " ")
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            ).Trim();
        }

        public void ValidateCommentWarningMessageBeforeApprove(string message)
        { 
            {
                this.Map.ErrorNotification.Wait.IsVisible();
                CommonPageActions.MoveToElement(this.Map.ErrorNotification);
                string rawText = this.Map.ErrorNotification.GetAttribute("textContent");
                string actualFeedbackMessage = NormalizeText(rawText);
                string expectedFeedbackMessage = NormalizeText(message);
                if (actualFeedbackMessage == expectedFeedbackMessage)
                {
                    ClassicAssert.IsTrue(true);
                }
                else
                {
                    Assert.Fail("Feedback message does not match.");
                }
            }
        }

        public void ValidateTDDAlert(string tddAlert)
        {
            Thread.Sleep(3000);
            CommonPageActions.ScrollToElement2(Map.TDDAlertSection);

            for (int i = 0; i < Map.TDDAlertsList.ElementsList.Count; i++)
            {
                if (Map.TDDAlertsList.ElementsList[i].Text == tddAlert)
                {
                ClassicAssert.IsTrue(
                this.Map.TDDAlert.Wait.HasText(tddAlert),
                "The TDD alert is not displayed", tddAlert, this.Map.TDDAlert.Text);
                }
            }
        }

        public void ValidateTRAlert(string trAlert)
        {
            Map.TRAlertSection.Wait.IsVisible();
            CommonPageActions.ScrollToElement(Map.TRAlertSection);

            for (int i = 0; i < Map.TRAlertsList.ElementsList.Count; i++)
            {
                if (Map.TRAlertsList.ElementsList[i].Text == trAlert)
                {
                    ClassicAssert.IsTrue(
                    this.Map.TRAlert.Wait.HasText(trAlert),
                    "The TR alert is not displayed", trAlert, this.Map.TRAlert.Text);
                }
            }
        }

        public void ValidateIBAlert(string ibAlert)
        {
            Thread.Sleep(3000);
            CommonPageActions.ScrollToElement2(Map.IBAlertSection);
            ClassicAssert.IsTrue(
                this.Map.IBAlert.Wait.HasText(ibAlert),
                "The IB alert is not displayed", ibAlert, this.Map.IBAlert.Text);
        }
    }
}
