using TechTalk.SpecFlow;
using Automation.Common;

namespace Project.MORe
{
    [Binding]
    public class TestBase
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;
        private static int livingDocGenerated = 0;

        public TestBase(FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
            this.featureContext = featureContext;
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

        [BeforeScenario]
        public void Initialize()
        {
            RomanGenerator.Reset();

            var configPath = Path.Combine(AppContext.BaseDirectory, "config.xml");
            Settings.Load(configPath);
            Automation.Common.Settings.Load(Settings.Config);

            // Always ignore the environment and leave it for TST
            Driver.StartBrowser(Constants.TST_ENVIRONMENT);
        }

        [AfterScenario]
        public void AfterTest()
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
            finally
            {
                Driver.StopBrowser();

                if (Interlocked.Exchange(ref livingDocGenerated, 1) == 0)
                {
                    LivingDocHelper.TryGenerateLivingDoc(typeof(TestBase).Assembly);
                }
            }
        }

    }
}