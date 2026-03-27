using Automation.Common;
using Project.Tom.Pages;
using TechTalk.SpecFlow;

namespace Project.Tom
{
    [Binding]
    public class TestBase
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;
        private static int livingDocGenerated = 0;

        public TestBase(FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            this.featureContext = featureContext ?? throw new ArgumentNullException(nameof(featureContext));
            this.scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            var asm = typeof(TestBase).Assembly;

            LivingDocHelper.EnsureResultsDir(asm);

            AppDomain.CurrentDomain.ProcessExit += (_, _) =>
            {
                LivingDocHelper.TryGenerateLivingDoc(asm);
            };
        }

        [BeforeScenario()]
        public async Task Initialize()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory,"config.xml");
            Settings.Load(configPath);
            Automation.Common.Settings.Load(Settings.Config);

            var featureTitle = featureContext.FeatureInfo?.Title;
            if (string.IsNullOrWhiteSpace(featureTitle))
            throw new InvalidOperationException("FeatureContext.FeatureInfo.Title is null/empty. Initialize() may not be running under SpecFlow.");

            // Always ignore the environment and leave it for TST
            Driver.StartBrowser("https://gin-tst.outsystemsenterprise.com/CentralDashboard/Login");
            var requestRatePage = new RequestRatePage();
            await requestRatePage.DeleteOrder("");
        }

        [AfterScenario()]
        public async Task AfterTest()
        {
            try
            {
                try
                {
                    if (scenarioContext.TestError != null)
                    {
                        Report.CreateErrorReport(Driver.Browser, featureContext, scenarioContext);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Screenshot failed: {ex}");
                }

                var requestRatePage = new RequestRatePage();
                await requestRatePage.DeleteOrder("");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cleanup failed: {ex}");
            }
            finally
            {
                Driver.StopBrowser();
                Console.WriteLine("Closing browser for scenario: " + scenarioContext.ScenarioInfo.Title);

                if (Interlocked.Exchange(ref livingDocGenerated, 1) == 0)
                {
                    LivingDocHelper.TryGenerateLivingDoc(typeof(TestBase).Assembly);
                }
            }
        }
    }
}
