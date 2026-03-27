using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class GenericSelectors
    {
        public SingleElementSelector DashboardScreen
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b1-Dashboard]")); }
        }

        public SingleElementSelector RegistrationScreen
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b1-Registration]")); }
        }

        public SingleElementSelector CustomerScreen
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CustomerLink]")); }
        }

        public SingleElementSelector HistoryScreen
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=HistoryLink]")); }
        }

        public SingleElementSelector SaveLoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[class*=osui-btn-loading--is-loading]")); }
        }

        public SingleElementSelector PopUpLoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[class*=osui-btn-loading--is-loading]")); }
        }

        public SingleElementSelector BannerStatus
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=b2-OnboardingExpression]")); }
        }

        public SingleElementSelector VisualizationT24ID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=StatusContainer] > ul > div > div > div.custom-width.ThemeGrid_Width2 > span")); }
        }
        public SingleElementSelector DEVisualizationT24ID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=StatusContainer] [id *= T24Expression]")); }
        }

        public SingleElementSelector VisualizationAccountT24ID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=StatusContainer] > ul > div > div > div > div > div > div > div > span")); }
        }

        public SingleElementSelector DEVisualizationAccountT24ID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=StatusContainer] div.ThemeGrid_Width9 div div span")); }
        }

        public SingleElementSelector BannerName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Name] [id*=b2-NameExpression]")); }
        }

        public SingleElementSelector BannerAppID
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=AppNumberExpression]")); }
        }

        public SingleElementSelector BannerButtonLoadingWdget
        {
            get { return new SingleElementSelector(By.CssSelector("[class*=osui-btn-loading--is-loading]")); }
        }

        public MultipleElementSelector<SingleElementSelector> BannerButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=BannerContainer] button")); }
        }

        public MultipleElementSelector<SingleElementSelector> AppMenus
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b3-b1-Column1] .display-customer [class*=menu-style]")); }
        }

        public SingleElementSelector FeedbackMessages
        {
            get { return new SingleElementSelector(By.CssSelector("[id=feedbackMessageContainer] > div > div")); }
        }

        public SingleElementSelector TaxIdDuplicatePopUp
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-content")); }
        }

        public SingleElementSelector TaxIdDuplicateMessagePopUp
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-content > :nth-child(1)")); }
        }

        public MultipleElementSelector<SingleElementSelector> PopUpButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".popup-content .btn")); }
        }

        public SingleElementSelector IFrame
        {
            get { return new SingleElementSelector(By.CssSelector("iframe")); }
        }

        public SingleElementSelector FieldsSpinner
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Content] > i")); }

        }

        public SingleElementSelector AlertMessage
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=MainFormContainer] > div > div > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> AlertMessagePopUpButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=ButtonContainer] > button")); }
        }

        public SingleElementSelector DuplicateUseButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=ActionLink] span")); }
        }


        public SingleElementSelector DuplicateUpdateTaxInfoMessage
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-content div > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> MandatoryValidation
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".not-valid")); }
        }
    }
}