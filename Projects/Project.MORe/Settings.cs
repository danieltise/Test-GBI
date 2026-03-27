using Automation.Common;

namespace Project.MORe
{
    /// <summary>
    /// Configuration that is serialized to XML.
    /// </summary>
    public class Config : Automation.Common.Config
    {
        public Config()
        {
            this.BaseUrl = "https://gin-tst.outsystemsenterprise.com/GarantiBank_TH/Login";
            this.UnitTestUrl = "/MORe_Automation_Webservices/rest/MORe/";
            this.Password = "Ab12345678!";
        }
    }

    /// <summary>
    /// Settings reader/writer singleton.
    /// </summary>
    class Settings : Settings<Config> { }
}