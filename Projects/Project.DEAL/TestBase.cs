using Automation.Common;
using Project.Deal.Pages;
using TechTalk.SpecFlow;

namespace Project.Deal
{
    [Binding]
    public class TestBase
    {
        private readonly ScenarioContext scenarioContext;
        private readonly FeatureContext featureContext;
        private FODashboardPage FODashboardPage = new FODashboardPage();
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

        [BeforeScenario]
        public async Task Initialize()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory,"config.xml");
            Settings.Load(configPath);
            Automation.Common.Settings.Load(Settings.Config);
            
            // Always ignore the environment and leave it for TST
            Driver.StartBrowser(Constants.TST_ENVIRONMENT, isDEAL: true);

            await FODashboardPage.DeleteUtilizationRequest();
            await FODashboardPage.DeleteUtilizationRequest(Constants.CLONED_CUF_NUMBER);
            await FODashboardPage.DeleteUtilizationRequest(customerRef: Constants.AUTOMATIC_BOOK_CUSTOMER_REFERENCE);
        }

        [AfterScenario]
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

                await FODashboardPage.DeleteUtilizationRequest();
                await FODashboardPage.DeleteUtilizationRequest(customerRef: Constants.AUTOMATIC_BOOK_CUSTOMER_REFERENCE);

                if (scenarioContext.TryGetValue("cufNumber", out var cufNumberValue) && cufNumberValue is string cufNumber)
                {
                    await FODashboardPage.DeleteUtilizationRequest(cufNumber);
                    await FODashboardPage.DeleteUtilizationRequest(cufNumber, Constants.AUTOMATIC_BOOK_CUSTOMER_REFERENCE);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cleanup failed: {ex}");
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

