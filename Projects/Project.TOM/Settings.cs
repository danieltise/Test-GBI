using Automation.Common;

namespace Project.Tom
{
    /// <summary>
    /// Configuration that is serialized to XML.
    /// </summary>
    public class Config : Automation.Common.Config
    {
        public Config()
        {
            this.BaseUrl = "https://gin-tst.outsystemsenterprise.com";
            this.UnitTestUrl = "/UTF_TOM/rest/TestCase/";
        }
    }

    /// <summary>
    /// Settings reader/writer singleton.
    /// </summary>
    class Settings : Settings<Config> { }
}
