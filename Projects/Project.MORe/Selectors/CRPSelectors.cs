using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class CRPSelectors
    {
        public SingleElementSelector CRPTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CustomerLegend] span")); }
        }
        //Risk Profiling Tab

        public SingleElementSelector CRPRiskProfileTab
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CustomerRiskTab] [id*=Title] > span")); }
        }

        public SingleElementSelector CRPQuestion1
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q1Options]")); }
        }

        public SingleElementSelector CRPQuestion1FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q1_RB1-input]")); }
        }

        public SingleElementSelector CRPQuestion1SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q1_RB2-input]")); }
        }

        public SingleElementSelector CRPQuestion1Notes
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_Explanation2]")); }
        }

        public SingleElementSelector CRPQuestion2
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q2Options]")); }
        }

        public SingleElementSelector CRPQuestion2FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q2_RB1-input]")); }
        }

        public SingleElementSelector CRPQuestion2SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q2_RB2-input]")); }
        }

        public SingleElementSelector CRPQuestion2Notes
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_Explanation4]")); }
        }

        public SingleElementSelector CRPQuestion3
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q3Options]")); }
        }

        public SingleElementSelector CRPQuestion3FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q3_RB1-input]")); }
        }

        public SingleElementSelector CRPQuestion3SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q3_RB2-input]")); }
        }

        public SingleElementSelector CRPQuestion3ThirdResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q3_RB3-input]")); }
        }

        public SingleElementSelector CRPQuestion3Notes
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_Explanation3]")); }
        }

        public SingleElementSelector CRPQuestion4
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q4Options]")); }
        }

        public SingleElementSelector CRPQuestion4FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q4_RB1-input]")); }
        }

        public SingleElementSelector CRPQuestion4SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q4_RB2-input]")); }
        }

        public SingleElementSelector CRPQuestion4Notes
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b5-TextArea_Explanation]")); }
        }

        public SingleElementSelector CRPQuestion5
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Question5RBGroup]")); }
        }

        public SingleElementSelector CRPQuestion6
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b5-CountryOfResidenceInput]")); }
        }

        public SingleElementSelector NLCRPQuestion5
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b5-CountryOfResidenceInput]")); }
        }

        public SingleElementSelector CRPQuestion7
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q7Options]")); }
        }

        public SingleElementSelector CRPQuestion7FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB1-input]")); }
        }

        public SingleElementSelector CRPQuestion7SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB2-input]")); }
        }

        public SingleElementSelector CRPQuestion7ThirdResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB3-input]")); }
        }

        public SingleElementSelector CRPQuestion7FourthResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB4-input]")); }
        }

        public SingleElementSelector CRPQuestion7FifthResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB5-input]")); }
        }

        public SingleElementSelector NLCRPQuestion6
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q7Options]")); }
        }

        public SingleElementSelector NLCRPQuestion6FirstResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB1-input]")); }
        }

        public SingleElementSelector NLCRPQuestion6SecondResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB2-input]")); }
        }

        public SingleElementSelector NLCRPQuestion6ThirdResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB3-input]")); }
        }

        public SingleElementSelector NLCRPQuestion6FourthResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB4-input]")); }
        }

        public SingleElementSelector NLCRPQuestion6FifthResponse
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Q6_RB5-input]")); }
        }

        public SingleElementSelector CRPProductNotes
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b5-TextArea_Notes]")); }
        }

        public SingleElementSelector CRPRiskProfilingSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*=CustomerRisk_WB] button")); }

        }

        //Total Risk Tab
        public SingleElementSelector CRPTotalRiskScoreTab
        {

            get { return new SingleElementSelector(By.CssSelector("[id*=TotalRiskTab] span")); }
        }

        public SingleElementSelector CRPTotalRiskTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=EXceptionRiskLegend] span")); }
        }

        public SingleElementSelector CRPTotalRiskNotes
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b7-TextArea_Notes]")); }
        }

        public SingleElementSelector CRPExceptionYesButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b7-YesRadioButton-input]")); }
        }

        public SingleElementSelector CRPExceptionNoButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b7-NoRadioButton-input]")); }
        }

        public SingleElementSelector CRPExceptionRiskCategory

        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ExceptionRiskDropdown] .dropdown-display")); }
        }

        public DropDownSelectors CRPExceptionRiskCategoryDropdown

        {
            get { return new DropDownSelectors(By.CssSelector("[id*=ExceptionRiskDropdown] .dropdown-popup-row")); }
        }

        public SingleElementSelector CRPExceptionRiskExpiryDate

        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b7-RiskAssesmentInputContainer] .input")); }
        }

        public SingleElementSelector CRPExceptionReasonNotes

        {
            get { return new SingleElementSelector(By.CssSelector("[id=b6-b7-TextArea_ReasonMitigationFactors]")); }
        }

        public SingleElementSelector CRPTotalRiskScoreSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*=TotalRisk_WB] button")); }
        }
    }
}