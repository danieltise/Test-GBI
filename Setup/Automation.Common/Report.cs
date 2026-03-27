using OpenQA.Selenium;
using System;
using System.IO;
using System.Text;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Tracing;

namespace Automation.Common
{
    public class Report
    {
        public Screenshot Screenshot;

        private Report(Screenshot screenshot, FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            this.Screenshot = screenshot;
        }

        public static Report CreateErrorReport(IWebDriver driver, FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            string fileNameBase = string.Format("error_{0}_{1}",
                                                scenarioContext.ScenarioInfo.Title.ToIdentifier(),
                                                DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            string resultsDirectory = Environment.GetEnvironmentVariable("RESULTS_DIR");
            if (resultsDirectory == null) {
                resultsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "results/");
            }

            string testName = NUnit.Framework.TestContext.CurrentContext.Test.FullName;
            var stream = new StreamWriter(Path.Combine(resultsDirectory, "failures.txt"), true);
            stream.WriteLine(testName);
            stream.Close();

            var artifactDirectory = Path.Combine(resultsDirectory, featureContext.FeatureInfo.Title);
            Directory.CreateDirectory(artifactDirectory);

            string screenshotFilePath = Path.Combine(artifactDirectory, fileNameBase + "_screenshot.png");
            string sourceFilePath = Path.Combine(artifactDirectory, fileNameBase + "_source.html");

            SaveSourceFile(driver, sourceFilePath);

            var screenshot = Screenshot.Take(driver, screenshotFilePath);
            return new Report(screenshot, featureContext, scenarioContext);
        }

        private static void SaveSourceFile(IWebDriver driver, string path)
        {
            File.WriteAllText(path, driver.PageSource, Encoding.UTF8);
        }
    }
}
