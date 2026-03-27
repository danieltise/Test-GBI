using System.Net.Http.Headers;
using Automation.Common;

namespace Project.Tom
{
    public class TomUnitTest
    {
        private UnitTest unitTest;

        private TomUnitTest(string username, string password)
        {
            this.unitTest = new UnitTest(username, password);
        }

        public static TomUnitTest Init(string username)
        {
            return new TomUnitTest(username, Settings.Config.Password);
        }

        public async Task<HttpResponseHeaders> CreateSPOrder(Dictionary<string, string> parameters)
        {
            return await this.unitTest.RunWithDataAsync("CreateSPOrder", parameters);
        }

        public async Task<HttpResponseHeaders> DeleteAllOrders(Dictionary<string, string> parameters)
        {
            return await this.unitTest.RunWithDataAsync("DeleteOrder", parameters);
        }
    }
}