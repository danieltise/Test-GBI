using Automation.Common;

namespace Project.Deal
{
    /// <summary>
    /// Configuration that is serialized to XML.
    /// </summary>
    public class Config : Automation.Common.Config
    {
        public Config()
        {
            this.BaseUrl = "https://gin-tst.outsystemsenterprise.com";
        }
    }

    /// <summary>
    /// Settings reader/writer singleton.
    /// </summary>
    class Settings : Settings<Config> { }
}
