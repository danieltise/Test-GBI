using Project.POM.Selectors;
using NUnit.Framework;
using System.Threading;
using NUnit.Framework.Legacy;
using Automation.Common;


namespace Project.POM.Validators
{
    public class OutgoingDashboardValidator : Validator<OutgoingDashboardSelectors>
    {
        public void ValidatePaymentStatus(string paymentStatus)
        {
            int indexOfPayment = 1;

            ClassicAssert.IsTrue(
                Map.PaymentStatusInGrid.Format(indexOfPayment).Assert.HasText(paymentStatus.ToUpper()),
                "Status is not correct for payment. Expected: {0}, Actual: {1}",
                paymentStatus, Map.PaymentStatusInGrid.Format(indexOfPayment).Text
            );
        }

        public void ValidateMultiplePaymentStatus(string paymentStatus, int numberOfPayments)
        {
            int indexOfPayment = 1;

            for (int i = 1; i <= numberOfPayments; i++)
            {
                ClassicAssert.IsTrue(
                Map.PaymentStatusInGrid.Format(indexOfPayment).Assert.HasText(paymentStatus.ToUpper()),
                "Status is not correct for payment. Expected: {0}, Actual: {1}",
                paymentStatus, Map.PaymentStatusInGrid.Format(indexOfPayment).Text
            );
                indexOfPayment++;
            }
        }

        public void ValidatePaymentStatusByPomId(string pomID, string paymentStatus)
        {
            Thread.Sleep(500);
            for (int i = 0; i < Map.PomIdList.ElementsList.Count; i++)
            {
                if (Map.PomIdList.ElementsList[i].Text == pomID)
                {
                    ClassicAssert.IsTrue(Map.StatusList.ElementsList[i].Text.Equals(paymentStatus),
                        "Status is not correct for payment {0}. Expected: {1}, Actual: {2}",
                pomID, paymentStatus, Map.StatusList.ElementsList[i].Text);
                }
            }
        }

        public void ValidatePaymentStatusByGroupId(string groupID, string paymentStatus)
        {
            Thread.Sleep(500);
            for (int i = 0; i < Map.GroupIdList.ElementsList.Count; i++)
            {
                if (Map.PomIdList.ElementsList[i].Text.Contains(groupID))
                {
                    ClassicAssert.IsTrue(Map.StatusList.ElementsList[i].Text.Equals(paymentStatus),
                        "Status is not correct for payment {0}. Expected: {1}, Actual: {2}",
                groupID, paymentStatus, Map.StatusList.ElementsList[i].Text);
                }
            }
        }
    }
}
