using System.Net.Http.Headers;
using Automation.Common;
using Project.POM.Data;
using Project.POM.Models;

namespace Project.POM
{
    public class PomUnitTest
    {
        private UnitTest unitTest;

        private PomUnitTest(string username, string password)
        {
            this.unitTest = new UnitTest(username, password);
        }

        public static PomUnitTest Init(string username, string password)
        {
            return new PomUnitTest(username, password);
        }

        public async Task<HttpResponseHeaders> CreateIncomingPayment(IncomingPaymentDataNoAlert data)
        {
            return await this.unitTest.RunWithDataAsync("payments", data);
        }

        public async Task<HttpResponseHeaders> CreateIncomingPayment(IncomingPaymentDataTRAlert data)
        {
            return await this.unitTest.RunWithDataAsync("payments", data);
        }

        public async Task<HttpResponseHeaders> CreateIncomingPayment(IncomingPaymentDataTDDAlert data)
        {
            return await this.unitTest.RunWithDataAsync("payments", data);
        }

        public async Task<HttpResponseHeaders> DeletePayment(DeletePaymentData data)
        {
            return await this.unitTest.RunWithDataAsync("DeletePaymentByPOMOrT24ID", data);
        }

        public async Task<HttpResponseHeaders> CreateOutgoingPayment(OutgoingPaymentModel data)
        {
            return await this.unitTest.RunWithDataAsync("outgoingPayments", data, Settings.Config.UnitTestUrl);
        }

        public async Task<HttpResponseHeaders> CreateOutgoingPayment(List<AFASPaymentModel> data)
        {
            return await this.unitTest.RunWithDataAsync("CreatePayments", data, Settings.Config.AFASUnitTestUrl);
        }

        public async Task<HttpResponseHeaders> CreateOutgoingPayment(GBIDirectPaymentModel data, string testCase)
        {
            return await this.unitTest.RunWithDataAsync(testCase, data, Settings.Config.GBIDirectUnitTestURL);
        }

        public async Task<HttpResponseHeaders> CreateOutgoingPayment(MT101PaymentModel data, string testCase)
        {
            return await this.unitTest.RunWithDataAsync(testCase, data, Settings.Config.MT101UnitTestURL);
        }
    }
}
