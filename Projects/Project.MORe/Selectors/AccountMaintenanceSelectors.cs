using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class AccountMaintenanceSelectors
    {
        public SingleElementSelector AccMaintenanceTable
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*='AccountMaintenance_WB'] table")); }
        }
        public SingleElementSelector AccountT24IDRow
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=AccountT24IdRow]")); }
        }

        public SingleElementSelector AccountT24ID
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=AccountT24IdRow] span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NamesColumn
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[data-header='Name(s)'] > div > div a")); }
        }

        public SingleElementSelector Name
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Name(s)'] :nth-child(2) span")); }
        }

        public SingleElementSelector SecondName
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Name(s)'] :nth-child(3) span")); }
        }

        public SingleElementSelector ThirdName
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Name(s)'] :nth-child(4) span")); }
        }

        public SingleElementSelector AccountType
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Account Type'] span")); }
        }

        public SingleElementSelector AccountCurrency
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Account Currency'] span")); }
        }

        public SingleElementSelector NominatedAccount
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Nominated Account'] i")); }
        }

        public SingleElementSelector AccountStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Account Status'] span")); }
        }

        public SingleElementSelector SaveAccountButton
        {
            get { return new SingleElementSelector(By.CssSelector("div>a[id*='SaveButton']")); }
        }

        public SingleElementSelector ViewActionButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Actions'] [class*=eye]")); }
        }

        public SingleElementSelector EditActionButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-header='Actions'] [class*=pencil]")); }
        }

        public SingleElementSelector AccUpdatePopUpTitle
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-content div > div > div.flex-wrap")); }
        }

        public SingleElementSelector MainNominatedAccountField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=Input_NominatedAccount]")); }
        }

        public SingleElementSelector MainNominatedAccountNameField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=NominatedAccountName]")); }
        }

        public SingleElementSelector SecondNominatedAccountField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=Input_NominatedAccount]")); }
        }

        public SingleElementSelector SecondNominatedAccountNameField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=Input_NominatedAccountName]")); }
        }

        public SingleElementSelector CategoryCodeField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=CategoryCodeDropdown3] > div")); }
        }

        public DropDownSelectors CategoryCodeFieldDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id$=CategoryCodeDropdown3] .dropdown-popup-row")); }

        }

        public SingleElementSelector AccountStatusField
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=AccountStatus] span")); }
        }

        public SingleElementSelector NLNominatedAccountValue
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=IBANExpression]")); }
        }

        public SingleElementSelector AccountOverviewSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=SaveButton]")); }
        }

        public SingleElementSelector ReturntoAccListButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=LinkContainer] > a")); }
        }

        public MultipleElementSelector<SingleElementSelector> AccountOverviewButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id$=ButtonsContainer] > div > div > div")); }
        }

        public SingleElementSelector PostingRestrictionDropdown
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-content [id*=PostingRestrictionsDropdown] > div")); }
        }

        public DropDownSelectors PostingRestrictionDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector(".popup-content [id*=PostingRestrictionsDropdown] > div.dropdown-list > div > div.dropdown-popup-row > span")); }
        }

        public DropDownSelectors PostingRestrictionNLDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=PostingRestrictionsDropdown] > div.dropdown-list > div > div > span")); }
        }

        public SingleElementSelector SettlementAccountDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SettlementAccount]")); }
        }

        public DropDownSelectors SettlementAccountDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=SettlementAccount] > div.dropdown-list > div > div.dropdown-popup-row > span")); }
        }

        public SingleElementSelector SettlementAccountNLDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SettlementNominatedAccount] > div")); }
        }
        public DropDownSelectors SettlementAccountNLDropdownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=SettlementNominatedAccount] > div.dropdown-list > div > div.dropdown-popup-row > span")); }
        }

        public SingleElementSelector SettlementAccountNumber
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SettlementAccountNumber]")); }
        }
        public MultipleElementSelector<SingleElementSelector> AccountPopupButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".popup-content [id*=ButtonsContainer] button")); }
        }

    }
}