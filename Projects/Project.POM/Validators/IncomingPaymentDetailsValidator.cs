using Project.POM.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Automation.Common;

namespace Project.POM.Validators
{
    public class IncomingPaymentDetailsValidator : Validator<IncomingPaymentDetailsSelectors>
    {
        public void ValidatePaymentStatus(string status)
        {
            ClassicAssert.IsTrue(
                this.Map.PaymentStatusLabel.Wait.HasText(status),
                "Status is not correct! Expected {0} Actual {1}", status, this.Map.PaymentStatusLabel.Text.ToUpperInvariant());
        }

        public void ValidateNoAlerts()
        {
            ClassicAssert.IsTrue(
                this.Map.NoTRalertsSpan.Wait.HasText(Constants.NO_TR_ALERTS),
                "TR alerts not correct! Expected {0} Actual {1}", Constants.NO_TR_ALERTS, this.Map.NoTRalertsSpan.Text);

            ClassicAssert.IsTrue(
               this.Map.NoTDDalertsSpan.Wait.HasText(Constants.NO_TDD_ALERTS),
               "TDD alerts not correct! Expected {0} Actual {1}", Constants.NO_TDD_ALERTS, this.Map.NoTDDalertsSpan.Text);
        }
    }
}
