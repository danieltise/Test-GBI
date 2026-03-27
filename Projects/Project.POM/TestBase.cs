using Automation.Common;
using Project.POM.Data;
using Project.POM.Pages;
using TechTalk.SpecFlow;

namespace Project.POM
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
        private IncomingDashboardPage IncomingDashboardPage = new IncomingDashboardPage();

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
            var configPath = Path.Combine(AppContext.BaseDirectory, "config.xml");
            Settings.Load(configPath);
            Automation.Common.Settings.Load(Settings.Config);

            var featureTitle = featureContext.FeatureInfo?.Title;
            if (string.IsNullOrWhiteSpace(featureTitle))
                throw new InvalidOperationException("FeatureContext.FeatureInfo.Title is null/empty. Initialize() may not be running under SpecFlow.");

            // Always ignore the environment and leave it for TST
            Driver.StartBrowser(Constants.TST_ENVIRONMENT);

            if (featureTitle.Contains("Outgoing"))
            {
                await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD)
                    .DeletePayment(new DeletePaymentData("", true, "", true));
            }
            else
            {
                await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD)
                    .DeletePayment(new DeletePaymentData("", true));
            }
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

                if (scenarioContext.ContainsKey("IncomingPaymentsList"))
                {
                    List<IncomingPaymentDataInDashboard> incomingPaymentsList = (List<IncomingPaymentDataInDashboard>)scenarioContext["IncomingPaymentsList"];
                    for (int i = 0; i < incomingPaymentsList.Count; i++)
                    {
                        await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).DeletePayment(new DeletePaymentData(incomingPaymentsList[i].T24ID));
                    }
                }

                if (scenarioContext.ContainsKey("IncomingPayment"))
                {
                    IncomingPaymentDataInDashboard incomingPayment = (IncomingPaymentDataInDashboard)scenarioContext["IncomingPayment"];
                    await PomUnitTest.Init(Constants.USER_NAME_AUTH, Constants.USER_PASSWORD).DeletePayment(new DeletePaymentData(incomingPayment.T24ID));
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

