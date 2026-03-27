using Project.MORe.Models;
using Shouldly;
using System;
using System.Threading;
using TechTalk.SpecFlow;

namespace Project.MORe.Steps
{
    [Binding]
    public class CRPSteps
    {

        [Given(@"I open the (.*) tab and read the Client Risk Profiling Questions on (.*).")]
        [When(@"I open the (.*) tab and read the Client Risk Profiling Questions on (.*).")]
        [Given(@"I open the (.*) tab and read the Risk Profiling Information on (.*).")]
        [When(@"I open the (.*) tab and read the Risk Profiling Information on (.*).")]

        public void NavigateCRPTabs(string crpTabs, string tenant)
        {
            switch (crpTabs)
            {
                case Constants.CRPRiskProfilingTab:
                    PagesInit.CRPPage.NavigatetoTabs(Constants.CRPRiskProfilingTab);
                    PagesInit.CRPPage.Validate().ValidateCRPRiskProfilingTab();
                    PagesInit.CRPPage.Validate().ValidateCRPQuestions(tenant);
                    break;
                case Constants.CRPTotalRiskScoreTab:
                    PagesInit.CRPPage.NavigatetoTabs(Constants.CRPTotalRiskScoreTab);
                    PagesInit.CRPPage.Validate().ValidateCRPTotalRiskScoreTab();
                    break;
            }
        }

        [When(@"I select the Questions Response and save the Risk Profiling tab on (.*).")]
        [Then(@"I select the Questions Response and save the Risk Profiling tab on (.*).")]

        public void SelectQuestionResponse(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.CRPPage.SelectMandatoryResonse();
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.CRPPage.SelectNLMandatoryResonse();
            }
        }

        [When(@"I select the Questions Response from Json and save the Risk Profiling tab.")]
        [Then(@"I select the Questions Response from Json and save the Risk Profiling tab.")]

        public void SelectQuestionResponsefromJson()
        {
            PagesInit.CRPPage.SelectMandatoryResonsefromJson(Constants.ROBOT_JSON);

        }

        [When(@"I complete and save the Risk Profiling tab on (.*).")]
        [Then(@"I complete and save the Risk Profiling tab on (.*).")]

        public void CompleteRiskProfilingScreen(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                PagesInit.CRPPage.CompleteRiskProfilingScreen();
            }
            else if (tenant == Constants.NL_TENANT)
            {
                PagesInit.CRPPage.CompleteNLRiskProfilingScreen();
            }
        }

        [When(@"I complete and save the Risk Profiling tab from Json.")]
        [Then(@"I complete and save the Risk Profiling tab from Json.")]

        public void CompleteRiskProfilingScreenfromJson()
        {
            PagesInit.CRPPage.CompleteRiskProfilingScreenfromJson(Constants.ROBOT_JSON);
        }

        [When(@"I complete and save the Total Risk Score tab.")]
        [Then(@"I complete and save the Total Risk Score tab.")]

        public void CompleteTotalRiskScoreScreen()
        {
            PagesInit.CRPPage.CompleteTotalRiskScoreTab();
            PagesInit.CRPPage.SaveTotalRiskScoreTab();
            PagesInit.CRPPage.Validate().ValidateCRPFeedbackMessage(Constants.CRPTotalRiskScoreFeedback);
        }
    }
}