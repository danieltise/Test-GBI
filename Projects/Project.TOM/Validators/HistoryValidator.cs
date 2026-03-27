using System.Threading;
using Project.Tom.Elements;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Validators
{
    public class HistoryValidator : Validator<HistorySelectors>
    {
		public void ValidateRequestNotVisible(string id)
		{
			ClassicAssert.IsTrue(!this.Map.IdList.ContainsText(id), "Request is visible.");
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

        public void ValidateSearchResultsByProductType(string productType)
        {
            Thread.Sleep(1000);
            if (this.Map.TableEmptyLine.Wait.IsNotVisible())
            {
                foreach (var type in this.Map.ProductTypeList)
                {
                    ClassicAssert.IsTrue(type.Assert.HasText(productType), "History search results are not correct");
                }
            }
        }

        public void ValidateRequestT24IdDeleted(string id)
		{
			int indexOfClient = this.Map.IdList.IndexOf((element) =>
			{
				return element.Text == id;
			});

			ClassicAssert.IsTrue(
				this.Map.T24Id.Format(++indexOfClient).Assert.HasText("-"),
				"T24 Id still exists."
			);
		}
    }
}