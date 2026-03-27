using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

namespace Automation.Common
{
    public enum BrowserType
    {
        Chrome,
        Firefox,
        InternetExplorer
    }

    public static class Driver
    {
        public static IWebDriver Browser { get; private set; } = null!;

        public static BrowserType BrowserType { get; private set; }

        private static readonly Dictionary<string, bool> InjectedScripts = new Dictionary<string, bool>();

        public static void StartBrowser(string url, BrowserType browserType = BrowserType.Chrome, int timeout = 60, bool isDEAL = false)
        {
            try
            {
                switch (browserType)
                {
                    case BrowserType.Chrome:
                        {
                            ChromeOptions options = new ChromeOptions();
                            options.AddArgument("disable-infobars");
                            options.AddArgument("--no-sandbox");
                            options.AddArgument("--disable-gpu");

                            if (isDEAL)
                                options.AddArgument("--force-device-scale-factor=0.80");

                            Browser = new ChromeDriver(ChromeDriverService.CreateDefaultService(), options, TimeSpan.FromMinutes(2));
                            Browser.Manage().Window.Maximize();

                            if (isDEAL)
                            {
                                Browser.Manage().Window.Position = new Point(0, 0);
                                Browser.Manage().Window.Size = new Size(1920, 1080);
                            }
                        }
                        break;

                    case BrowserType.Firefox:
                        {
                            Browser = new FirefoxDriver();
                            Browser.Manage().Window.Maximize();
                        }
                        break;

                    case BrowserType.InternetExplorer:
                        {
                            Browser = new InternetExplorerDriver();
                        }
                        break;

                    default:
                        throw new Exception("This browser is not supported yet.");
                }

                _ = new WebDriverWait(Browser, TimeSpan.FromSeconds(timeout));
                Browser.Navigate().GoToUrl(url);
            }
            catch
            {
                // Ensure no orphan browser remains if startup fails
                StopBrowser();
                throw;
            }
        }

        public static void StopBrowser()
        {
            if (Browser == null)
                return;

            try
            {
                //Browser.Close();
                Browser.Quit();
                //Browser.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing browser: {ex.Message}");
            }
            finally
            {
                Browser = null!;
            }
        }

        /// <summary>
        /// Injects the specified JavaScript code into the web page, but ensures this happens only once.
        /// </summary>
        /// <param name="name">The name of the script to inject.</param>
        /// <param name="script">The script to inject.</param>
        public static void InjectScript(string name, string script)
        {
            if (InjectedScripts.ContainsKey(name) && InjectedScripts[name] == true)
                return;


            IJavaScriptExecutor executor = Driver.Browser as IJavaScriptExecutor
            ?? throw new InvalidOperationException("Current driver does not support JavaScript execution");
            executor.ExecuteScript(script);

        }

        public static void Refresh()
        {
            Driver.Browser.Navigate().Refresh();
        }
    }
}
