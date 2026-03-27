using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class CustomerScreenSelectors
    {

        public SingleElementSelector PageTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b1-Title]")); }
        }

        public SingleElementSelector FilterButton
        {
            get { return new SingleElementSelector(By.CssSelector(".section-expandable-icon")); }
        }

        public SingleElementSelector ApplicationNumberFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ApplicationInput']")); }
        }

        public SingleElementSelector T24IDFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='T24Input']")); }
        }

        public SingleElementSelector TaxIDFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ApplicationInput2']")); }
        }

        public SingleElementSelector CustomerNameFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='CustomerNameInput']")); }
        }

        public SingleElementSelector PostalCodeFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='PostalCodeInput']")); }
        }

        public SingleElementSelector AccountNumberFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='AccountNumberInput']")); }
        }

        public SingleElementSelector StatusFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='DropdownStatus']")); }
        }

        public DropDownSelectors DropdownsStatusOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*='DropdownStatus'] .dropdown-popup-row")); }
        }

        public SingleElementSelector CustomerTypeFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='DropdownType']")); }
        }

        public DropDownSelectors DropdownsCustomerOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*='DropdownType'] .dropdown-popup-row")); }
        }

        public SingleElementSelector SearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='SearchButton']")); }
        }

        public SingleElementSelector ResetButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ResetButton']")); }
        }

        public SingleElementSelector ExcelExportButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ExportToExcelLink']")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationId
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=ApplicationNumberRow] a")); }
        }

        public SingleElementSelector FirstApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-ApplicationNumberRow] > a")); }
        }

        public SingleElementSelector SecondApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-ApplicationNumberRow] > a")); }
        }

        public SingleElementSelector ThirdApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-ApplicationNumberRow] > a")); }
        }

        public MultipleElementSelector<SingleElementSelector> TaxID
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id$=TaxIDRow] > span")); }
        }

        public SingleElementSelector Table
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CustomerTable]")); }
        }

        public MultipleElementSelector<SingleElementSelector> Rows
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".table-row")); }
        }

        public MultipleElementSelector<SingleElementSelector> FirstRow
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".table-row:nth-child(1)")); }
        }

        public SingleElementSelector FirstApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-NameRow] > span")); }
        }

        public SingleElementSelector SecondApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-NameRow] > span")); }
        }

        public SingleElementSelector ThirdApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-NameRow] > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationName
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=NameRow] > span")); }
        }

        public SingleElementSelector TypeColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='Type']")); }
        }

        public SingleElementSelector NameColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='NameHeader']")); }
        }

        public SingleElementSelector OnboardingStatusColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='Status']")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationStatus
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=StatusRow] > span")); }
        }

        public SingleElementSelector FirstApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-StatusRow] > span")); }
        }

        public SingleElementSelector SecondApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-StatusRow] > span")); }
        }

        public SingleElementSelector ThirdApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-StatusRow] > span")); }
        }

        public SingleElementSelector CreationDateColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='CustomerSinceHeader']")); }
        }

        public SingleElementSelector LastUpdatedColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='LastUpdated']")); }
        }

        public SingleElementSelector LastUpdatedByColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='LastUpdatedByHeader']")); }
        }
        public SingleElementSelector LastUpdatedByUser
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='_0-LastUpdatedByRow'] > span")); }
        }

        public SingleElementSelector ActionColumn
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ActionHeader']")); }
        }

        public SingleElementSelector FirstPDFActionButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=PDFPreview]>i")); }
        }

        public SingleElementSelector LogOutButton
        {
            get { return new SingleElementSelector(By.CssSelector("[title='Logout']")); }
        }

        public SingleElementSelector LoadingIcon
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='LoadingIcon']")); }
        }
    }
}