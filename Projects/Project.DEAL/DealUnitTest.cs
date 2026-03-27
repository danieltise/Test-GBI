using System.Net.Http.Headers;
using Automation.Common;
using Project.Deal.Data;
using Project.Deal.Models;

namespace Project.Deal
{
    public class DealUnitTest
    {
        private UnitTest unitTest;
        private DealUnitTest(string username, string password)
        {
            this.unitTest = new UnitTest(username, password);
        }

        public static DealUnitTest Init(string username, string password)
        {
            return new DealUnitTest(username, password);
        }

        public async Task<HttpResponseHeaders> DeleteUtilizationRequest(DeleteUtilizationRequestData data)
        {
            return await this.unitTest.RunWithDataAsync("DeleteUtilizationRequest", data);
        }

        public async Task<HttpResponseHeaders> CreateUtilizationRequest(NewUtilizationRequestModel data)
        {
            return await this.unitTest.RunWithDataAsync("CreateUtilizationRequest", data);
        }

        public async Task<HttpResponseHeaders> CreateTradeFinanceUtilizationRequest(NewUtilizationRequestModel data)
        {
            return await this.unitTest.RunWithDataAsync("CreateLC", data);
        }

        public static string GetUsernameByDepartment(string department)
        {
            return department switch
            {
                "TF1" => Constants.TF1_USER,
                "TF2" => Constants.TF2_USER,
                "TF3" => Constants.TF3_USER,
                "CLS" => Constants.CLS_USER,
                "CL"  => Constants.CL_USER,
                "ISF" => Constants.ISF_USER,
                "SHF" => Constants.SHF_USER,
                "CM"  => Constants.CM_USER,
                "CCB" => Constants.CCB_USER,
                "GMS" => Constants.GMS_USER,
                _     => throw new ArgumentException($"Unknown department: {department}", nameof(department))
            };
        }
    }
}
