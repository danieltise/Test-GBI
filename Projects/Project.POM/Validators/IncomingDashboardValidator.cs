using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Project.POM.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Automation.Common;

namespace Project.POM.Validators
{
    public class IncomingDashboardValidator : Validator<IncomingDashboardSelectors>
    {
        public void ValidatePaymentStatusByT24Id(string T24id, string paymentStatus)
        {
            int indexOfPayment = 0;

            for (int i = 0; i < this.Map.T24IdList.ElementsList.Count; i++)
            {
                if (this.Map.T24IdList.ElementsList[i].Text == T24id)
                {
                    indexOfPayment = i;
                    break;
                }
            }

            int newIndexOfPayment = ++indexOfPayment;

            ClassicAssert.IsTrue(
                this.Map.PaymentStatusInGrid.Format(newIndexOfPayment).Assert.HasText(paymentStatus.ToUpper()),
                "Status is not correct for payment {0}. Expected: {1}, Actual: {2}",
                T24id, paymentStatus, this.Map.PaymentStatusInGrid.Format(newIndexOfPayment).Text
            );
        }
    }
}
