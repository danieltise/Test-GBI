using OpenQA.Selenium;

namespace Automation.Common
{
    public class Screenshot
    {
        public IWebDriver Driver { get; private set; }
        public string Path { get; private set; }

        private Screenshot(IWebDriver driver, string path)
        {
            this.Driver = driver;
            this.Path = path;
        }

        public static Screenshot Take(IWebDriver driver, string path)
        {
            ITakesScreenshot takesScreenshot = driver as ITakesScreenshot;

            if (takesScreenshot != null)
            {
                var screenshot = takesScreenshot.GetScreenshot();
                screenshot.SaveAsFile(path);
            }

            return new Screenshot(driver, path);
        }
    }
}
