using Automation.Common;
using System.Xml.Serialization;

namespace Automation.Common
{
    /// <summary>
    /// Configuration that is serialized to XML.
    /// </summary>
    [XmlRoot("CommonConfig", Namespace = "common")]
    public class Config
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string UnitTestUrl { get; set; } = string.Empty;
        public string AFASUnitTestUrl { get; set; } = string.Empty;
        public string GBIDirectUnitTestURL { get; set; } = string.Empty;
        public string MT101UnitTestURL { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Settings reader/writer singleton.
    /// </summary>
    public class Settings : Automation.Common.Settings<Config> { }
}
