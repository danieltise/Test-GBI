using Automation.Common;

namespace Project.POM

{
    /// <summary>
    /// Configuration that is serialized to XML.
    /// </summary>
    public class Config : Automation.Common.Config
    {
        public Config()
        {
            this.BaseUrl = "https://gin-tst.outsystemsenterprise.com";
            this.UnitTestUrl = "/POM_API/rest/v1/";
            this.AFASUnitTestUrl = "/POM_API/rest/AFAS/";
        }
    }

    /// <summary>
    /// Settings reader/writer singleton.
    /// </summary>
    class Settings : Settings<Config> { }
}
