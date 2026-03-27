using Project.Tom.Elements;
using System;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Validators
{
    public class InboxValidator : Validator<InboxSelectors>
    {        
        public void ValidateRequestPending(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.RequestId.Format(++indexOfClient).Assert.IsVisible(),
                "Request was not found."
            );
        }

        public void ValidateRequestAll(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            ClassicAssert.IsTrue(
                this.Map.ProcessedRequestId.Format(++indexOfClient).Assert.IsVisible(),
                "Request was not found."
            );
        }

        public void ValidateRequestStatus(string clientName, string status)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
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

        public void ValidateRequestStatusById(string id, string status)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            int newIndexOfClient = ++indexOfClient;

            ClassicAssert.IsTrue(
                this.Map.RequestStatus.Format(newIndexOfClient).Assert.HasText(status),
                "Status is not correct. Expected: {0}, Actual: {1}",
                status, this.Map.RequestStatus.Format(newIndexOfClient).Text
            );
        }

        public string GetOverrideDepartmentsById(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            // The override departments list for the current order
            return this.Map.RequestOverride.Format(++indexOfClient).Text;
        }
    }
}