using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class RegistrationScreenSelectors
    {
        public SingleElementSelector PageTitle
        {
            get { return new SingleElementSelector(By.CssSelector("b1-Title")); }
        }

        public SingleElementSelector FilterButton
        {
            get { return new SingleElementSelector(By.CssSelector(".section-expandable-icon")); }
        }

        public SingleElementSelector ApplicationNumberFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ApplicationInput']")); }
        }

        public SingleElementSelector CustomerNameFilter
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='CustomerNameInput']")); }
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

        public SingleElementSelector CreateNewApplicationButton
        {
            get { return new SingleElementSelector(By.CssSelector(".ThemeGrid_Width3")); }
        }

        public SingleElementSelector CreateNewApplicationTitle
        {
            get { return new SingleElementSelector(By.CssSelector(".popup-title-placement > div.font-size-h6.ThemeGrid_Width6")); }
        }

        public SingleElementSelector SingleTaxIdValidator
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SingleAccountForm] > div:nth-child(6) > span > span")); }
        }

        public SingleElementSelector MainTaxIdValidator
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=MainAccountForm] > div:nth-child(3) > span > span")); }
        }

        public SingleElementSelector SecondTaxIdValidator
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=MainOrJointccountForm] > div:nth-child(3) > span > span")); }
        }

        public SingleElementSelector EmpoweredTaxIdValidator
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=EmpoweredForm] > div:nth-child(3) > span > span")); }
        }

        public SingleElementSelector DisplayAccountTypeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=AccountTypeDropdown] .dropdown-display-content")); }
        }

        public DropDownSelectors AccountType
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=AccountTypeDropdown] .dropdown-popup-row span")); }
        }

        public SingleElementSelector ProductTypeField
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Account_Product] div div span")); }
        }

        public SingleElementSelector DisplayProductTypeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ProductContainer] [id*=Account_Product] .dropdown-display-content")); }
        }

        public DropDownSelectors ProductType
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=Account_Product] .dropdown-popup-row span")); }
        }

        public SingleElementSelector SingleFirstName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Single_FirstName]")); }
        }

        public SingleElementSelector SingleLastName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Single_LastName]")); }
        }

        public SingleElementSelector SingleTaxId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Single_TaxId]")); }
        }

        public SingleElementSelector SingleDateofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SingleDatePicker] > div > span > input.form-control.OSFillParent.input")); }
        }

        public SingleElementSelector MainFirstName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Main_FirstName]")); }
        }

        public SingleElementSelector MainLastName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Main_LastName]")); }
        }

        public SingleElementSelector MainTaxId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Main_TaxId]")); }
        }

        public SingleElementSelector EnableDoB
        {
            get { return new SingleElementSelector(By.CssSelector("input.form-control.OSFillParent.form-control.input")); }
        }

        public SingleElementSelector MainDateofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Conjoint] > div > span > input.form-control.OSFillParent.input")); }                               //("[id*=Main_DateOfBirth]")); }
        }

        public SingleElementSelector SecondFirstName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Second_FirstName]")); }
        }

        public SingleElementSelector SecondLastName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Second_LastName]")); }
        }

        public SingleElementSelector SecondTaxId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Second_TaxId]")); }
        }

        public SingleElementSelector SecondDateofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SecondConjoint] > div > span > input.form-control.OSFillParent.input")); }
        }

        public MultipleElementSelector<SingleElementSelector> EmpoweredPersonButton
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=RadioButton] > label")); }
        }

        public SingleElementSelector EmpoweredFirstName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Empowered_FirstName]")); }
        }

        public SingleElementSelector EmpoweredLastName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Empowered_LastName]")); }
        }

        public SingleElementSelector EmpoweredTaxId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Empowered_TaxId]")); }
        }

        public SingleElementSelector EmpoweredDateofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Empowered] .input.form-control.OSFillParent.input")); }
        }

        public MultipleElementSelector<SingleElementSelector> PopUpButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".popup-content .btn")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationId
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=ApplicationIdRow] a")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLApplicationId
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=ApplicationIdRow] > div > div > a")); }
        }


        public SingleElementSelector FirstApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-ApplicationIdRow] > a")); }
        }

        public SingleElementSelector SecondApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-ApplicationIdRow] > a")); }
        }

        public SingleElementSelector ThirdApplicationId
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-ApplicationIdRow] > a")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationName
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=FullNameRow] > span")); }
        }

        public SingleElementSelector FirstApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-FullNameRow] > span")); }
        }
        public SingleElementSelector SecondApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-FullNameRow] > span")); }
        }
        public SingleElementSelector ThirdApplicationName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-FullNameRow] > span")); }
        }
        public SingleElementSelector ApplicationIdColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='ApplicationId']")); }
        }

        public SingleElementSelector Table
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=RegistrationTable]")); }
        }

        public MultipleElementSelector<SingleElementSelector> Rows
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector(".table-row")); }
        }

        public SingleElementSelector FirstRow
        {
            get { return new SingleElementSelector(By.CssSelector(".table-row:nth-child(1)")); }
        }

        public SingleElementSelector TypeColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='Type']")); }
        }

        public SingleElementSelector NameColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='FullName']")); }
        }

        public SingleElementSelector OnboardingStatusColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='Status']")); }
        }

        public MultipleElementSelector<SingleElementSelector> ApplicationStatus
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=StatuRow] span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLApplicationStatus
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=StatusRow] span")); }
        }

        public SingleElementSelector FirstApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_0-StatuRow] > span")); }
        }

        public SingleElementSelector SecondApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_1-StatuRow] > span")); }
        }

        public SingleElementSelector ThirdApplicationStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=_2-StatuRow] > span")); }
        }

        public SingleElementSelector CreationDateColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='CreationDate']")); }
        }

        public MultipleElementSelector<SingleElementSelector> CustomerSinceRow
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=CreationDateRow] span")); }
        }

        public SingleElementSelector LastUpdatedColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='LastUpdated']")); }
        }

        public SingleElementSelector LastUpdatedByColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='LastUpdatedby']")); }
        }

        public SingleElementSelector LastUpdatedByUser
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='_0-LastUpdatedByRow'] > span")); }
        }

        public SingleElementSelector ActionColumn
        {
            get { return new SingleElementSelector(By.CssSelector(".table-header >[id*='Actions']")); }
        }

        public SingleElementSelector FirstPDFActionButton
        {
            get { return new SingleElementSelector(By.CssSelector("tr:nth-child(1)>td:nth-child(8)>a")); }
        }

        public SingleElementSelector LogOutButton
        {
            get { return new SingleElementSelector(By.CssSelector("[title='Logout']")); }
        }

        public SingleElementSelector ToLoginButton
        {
            get { return new SingleElementSelector(By.CssSelector("a[href='/CentralDashboard/Login']")); }
        }

        public SingleElementSelector LoadingIcon
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='LoadingIcon']")); }
        }
    }
}