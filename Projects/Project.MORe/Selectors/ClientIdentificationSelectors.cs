using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class ClientIdentificationSelectors
    {
        public MultipleElementSelector<SingleElementSelector> ClientIdentificationTabs
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=Title] > span")); }
        }

        //Personal Data
        public SingleElementSelector PersonalDataTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b7-Form1] > fieldset > legend")); }
        }
        public SingleElementSelector PersonalDataSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*=PersonalData_WB] button")); }
        }
        public SingleElementSelector FirstName
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='FirstName']")); }
        }

        public SingleElementSelector FirstNameMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='FirstName']")); }
        }

        public SingleElementSelector Initials
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='Initials']")); }
        }

        public SingleElementSelector InitialsMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='Initials']")); }
        }

        public SingleElementSelector LastName
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='LastName']")); }
        }

        public SingleElementSelector LastNameMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='LastName']")); }
        }

        public SingleElementSelector LastNamePrefix
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=b5-b7-Prefix]")); }
        }

        public SingleElementSelector PreviousName
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b7-PreviousName]")); }
        }

        public DropDownSelectors LastNamePrefixDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=Dropdown9] > div.dropdown-list > div > div")); }
        }

        public SingleElementSelector Gender
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='Gender']")); }
        }

        public DropDownSelectors GenderDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*='Gender'] .dropdown-popup-row")); }
        }

        public SingleElementSelector GenderMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='Gender']")); }
        }

        public SingleElementSelector MaritalStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=MaritalStatus] .dropdown-display")); }
        }

        public DropDownSelectors MaritalStatusDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*='MaritalStatus'] .dropdown-popup-row")); }
        }

        public SingleElementSelector MaritalStatusMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='MaritalStatus']")); }
        }

        public SingleElementSelector Profession
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Profession] .dropdown-display")); }
        }

        public SingleElementSelector AdditionalProfession
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='ProfessionAdditionalInfo']")); }
        }

        public DropDownSelectors ProfessionDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=Profession] .dropdown-popup-row")); }
        }

        public SingleElementSelector ProfessionMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='Profession']")); }
        }

        public SingleElementSelector AcademicDegree
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=AcademicDegree] .dropdown-display")); }
        }

        public DropDownSelectors AcademicDegreeDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=AcademicDegree] .dropdown-popup-row")); }
        }

        public SingleElementSelector DateofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id$=Datepicker] > span > input.form-control.OSFillParent.input")); }
        }

        public SingleElementSelector DateofBirthMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[for*='DateBirth'] [class*='required']")); }
        }

        public SingleElementSelector TaxID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TaxID]")); }
        }

        public SingleElementSelector TaxIDMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='TaxID']")); }
        }

        public SingleElementSelector PlaceofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=PlaceBirth]")); }
        }

        public SingleElementSelector PlaceofBirthMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='PlaceBirth']")); }
        }

        public SingleElementSelector CountryofBirth
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CountryOfBirth]")); }
        }

        public SingleElementSelector CountryofBirthDropdowmSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors CountryofBirthDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }

        public SingleElementSelector PrimaryCitizenship
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=PrimayCitizenshipDropdown]")); }
        }

        public SingleElementSelector PrimaryCitizenshipDropDownSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors PrimaryCitizenshipDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }

        public SingleElementSelector PrimaryCitizenshipMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b7-b2-Column1] > div > div:nth-child(8) > label")); }
        }

        public SingleElementSelector SecondaryCitizenship
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b7-b2-Column2] [id*=SecondaryCitizenship]")); }
        }

        public SingleElementSelector SecondaryCitizenshipDropDownSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors SecondaryCitizenshipDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }

        public SingleElementSelector SecondaryTaxResidence
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b7-b2-Column2] [id*=SecondaryTaxResidence]")); }
        }

        public SingleElementSelector SecondaryTaxResidenceDropDownSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors SecondaryTaxResidenceDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }

        public SingleElementSelector SecondaryTaxID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='Input_SecondaryTaxID']")); }
        }

        public SingleElementSelector FATCAStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=FATCAStatus] .dropdown-display")); }
        }

        public DropDownSelectors FATCAStatusDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=FATCAStatus] .dropdown-popup-row")); }
        }

        public SingleElementSelector USTaxID
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=USTaxID]")); }
        }

        public SingleElementSelector CRSStatus
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=CRSStatus] .dropdown-display")); }
        }

        public DropDownSelectors CRSStatusDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=CRSStatus] .dropdown-popup-row")); }
        }

        public SingleElementSelector IBUsername
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Input_IBUsername]")); }
        }

        public SingleElementSelector Note
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_Note]")); }
        }

        //Address / Contact Data Registered Adress        

        public SingleElementSelector HasCorrespondanceAddress
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=HasCorespAddress]")); }
        }

        public SingleElementSelector AddressTitle
        {
            get { return new SingleElementSelector(By.CssSelector("span[id*=CorrespondenceData]")); }
        }

        public SingleElementSelector CorrespondenceDataSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*=CorrespondenceData_WB] button")); }
        }

        public SingleElementSelector ResidenceCountry
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=b5-b9-CountryOfBirth]")); }
        }

        public DropDownSelectors ResidenceCountryDropDownSearchField
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors ResidenceCountryDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }

        }

        public SingleElementSelector ResidenceCountryMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=b5-b9-b2-Column1] > div > div.height-container > label")); }
        }

        public SingleElementSelector PostalCode
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='PostalCode']")); }
        }

        public SingleElementSelector PostalCodeMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='PostalCode']")); }
        }

        public SingleElementSelector City
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='City']")); }
        }

        public SingleElementSelector CityMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='City']")); }
        }

        public SingleElementSelector Street
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='Street']")); }
        }

        public SingleElementSelector StreetMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='Street']")); }
        }

        public SingleElementSelector HouseNumber
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='HouseNumber']")); }
        }

        public SingleElementSelector HouseNumberMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='HouseNumber']")); }
        }

        public SingleElementSelector HouseNumberAddition
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='HouseNumberAddition']")); }
        }

        public SingleElementSelector OtherAdressDetails
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='OtherAddressDetails']")); }
        }

        public SingleElementSelector MobilePhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='MobilePhoneNumber']")); }
        }

        public SingleElementSelector MobilePhoneNrMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='MobilePhoneNumber']")); }
        }

        public SingleElementSelector PrivatePhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='PrivatePhoneNumber']")); }
        }

        public SingleElementSelector BusinessPhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='BusinessPhoneNumber']")); }
        }

        public SingleElementSelector FaxNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id='b5-b9-FaxNumber']")); }
        }

        public SingleElementSelector EmailAddress
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='EmailAdress']")); }
        }

        public SingleElementSelector EmailAddressMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='EmailAdress']")); }
        }

        public SingleElementSelector OtherEmailAddress
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='OtherEmailAddress']")); }
        }

        public SingleElementSelector MarketingOptionField
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=b5-b9-MarketingOption]")); }
        }

        public DropDownSelectors MarketingOptionDropDownList
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=b5-b9-MarketingOption] > div.dropdown-list")); }

        }

        public DropDownSelectors MarketingOptionDropDownOptions
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=b5-b9-MarketingOption] .dropdown-popup-row")); }

        }

        //Address / Contact Data Correspondence Data
        public SingleElementSelector SecondaryAddressTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b9-CorrespondenceForm] .p-fieldset>legend")); }
        }

        public SingleElementSelector Recipient
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='Recipient']")); }
        }

        public SingleElementSelector SecondaryResidenceCountry
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b9-Country]")); }
        }

        public SingleElementSelector SecondaryResidenceCountryDropdowmSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors SecondaryResidenceCountryDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); }
        }

        public SingleElementSelector SecondaryPostalCode
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='PostalCode2']")); }
        }

        public SingleElementSelector SecondaryCity
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='City2']")); }
        }

        public SingleElementSelector SecondaryStreet
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='Street2']")); }
        }

        public SingleElementSelector SecondaryHouseNumber
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='HouseNumber2']")); }
        }

        public SingleElementSelector SecondaryHouseNumberAddition
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='HouseNumberAddition2']")); }
        }

        public SingleElementSelector SecondaryOtherAdressDetails
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='OtherAddressDetails2']")); }
        }

        public SingleElementSelector SecondaryMobilePhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='MobilePhoneNumber2']")); }
        }

        public SingleElementSelector SecondaryPrivatePhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='PrivatePhoneNumber2']")); }
        }

        public SingleElementSelector SecondaryBusinessPhoneNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='BusinessPhoneNumber2']")); }
        }

        public SingleElementSelector SecondaryFaxNr
        {
            get { return new SingleElementSelector(By.CssSelector("input[id='b5-b9-FaxNumber2']")); }
        }

        public SingleElementSelector SecondaryEmailAddress
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='CorrespondenceEmailAdress']")); }
        }

        public SingleElementSelector SecondaryOtherEmailAddress
        {
            get { return new SingleElementSelector(By.CssSelector("input[id*='CorrespondenceOtherEmailAddress']")); }
        }

        //Identification & Verification
        public SingleElementSelector IdentificationVerificationTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=LegalDocAdditionalForm] > div:nth-child(2) > fieldset > legend")); }
        }

        public SingleElementSelector IdentificationVerificationSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[data-block*=IdentificationVerification_WB] button")); }
        }

        public SingleElementSelector AddDocumentButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=AddDocument] span")); }
        }

        public SingleElementSelector NewLegalDocumentPopUpTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=LegalDocumentForm] > div > div.popup-title-placement > div.ThemeGrid_Width4 > span")); }
        }

        public SingleElementSelector DocumentType
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=DocsType] .dropdown-display")); }
        }

        public DropDownSelectors DocumentTypeDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=DocsType] .dropdown-popup-row")); }
        }

        public SingleElementSelector DocumentNr
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=DocumentNumber]")); }
        }

        public SingleElementSelector LegalDocName
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=DocumentName]")); }
        }

        public SingleElementSelector IssuingCountry
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=InputsContainer] [id*=IssuingCountry]")); }
        }

        public DropDownSelectors IssuingCountryDropdowmSearchField
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors IssuingCountryDropDown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=vscomp-option] span")); }
        }

        public SingleElementSelector IssuingAuthority
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=IssuingAuthority_place]")); }
        }

        public SingleElementSelector IssueDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=IssueDateDatepicker] span > [type=text]")); }
        }

        public SingleElementSelector ExpiryDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ExpiryDateDatepicker] span > [type=text]")); }
        }

        public MultipleElementSelector<SingleElementSelector> LegalDocumentFormButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=LegalDocumentForm] button")); }
        }

        public SingleElementSelector LegalDocumentsTableFirstRow
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Table] .table-row:first-child > td > span ")); }
        }

        public SingleElementSelector SharePointLink
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=SharepointLinkInput]")); }
        }

        public SingleElementSelector SharePointAddLink
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=AddIcon]")); }
        }

        public SingleElementSelector SharePointEditLink
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=EditIcon]")); }
        }

        public SingleElementSelector SharePointOpenLink
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ExternalLinkIcon]")); }
        }

        public SingleElementSelector IdentificationMethod
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=Identification] .dropdown-display")); }
        }

        public DropDownSelectors IdentificationMethodDropdown
        {
            get { return new DropDownSelectors(By.CssSelector("[id*=Identification] .dropdown-popup-row")); }
        }

        public SingleElementSelector IdentificationMethodMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("label[class*='mandatory'][for*='Identification']")); }
        }

        public SingleElementSelector IdentificationMethodAdditionalInfo
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b10-AdditionalInfo]")); }
        }

        public SingleElementSelector IdentificationMethodNonMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b11-IdentificationMeth] > label")); }
        }

        public SingleElementSelector IdentificationDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=IdentificationD] [id*=Datepicker ] > span > input:nth-child(2)")); }

        }

        public SingleElementSelector IdentificationDateMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[for*='IdentificationDate'] > [class*='required']")); }
        }

        public SingleElementSelector IdentificationDateNonMandatory
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b11-IdentificationD] > label")); }
        }

        public SingleElementSelector ProcessNumber
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ProcessNumber]")); }
        }

        public MultipleElementSelector<SingleElementSelector> WorldCheckRadioButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=WorldCheckRadioGroup]")); }
        }

        public MultipleElementSelector<SingleElementSelector> PEPRadioButtons
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id*=PEPRadioGroup]")); }
        }

        public SingleElementSelector WorldCheckScreeningDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=WorldCheckScreeningDate] [id*=Datepicker ] > span > input:nth-child(2)")); }
        }

        public SingleElementSelector GenericRemark
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TextArea_GenericRemark]")); }
        }

        //Tax Information
        public SingleElementSelector TaxInformationTitle
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TaxInfoForm] > fieldset > legend")); }
        }

        public SingleElementSelector TaxInformationSaveButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b13-SaveButton]")); }
        }

        public SingleElementSelector NotApplicableBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b13-NotApplicable_RB-input]")); }
        }

        public SingleElementSelector TFAAmountBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b5-b13-TFA_Amount_RB-input]")); }
        }

        public SingleElementSelector TFAAmountField
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TFAAmountInput]")); }
        }

        public SingleElementSelector NVCertificateBtn
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=NV_Certificate_RB-input]")); }
        }

        public SingleElementSelector ValidFromField
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=TFAAmountInput]")); }
        }

        public SingleElementSelector TaxExpiryDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ExpiryDate] .input.form-control.OSFillParent.input")); }
        }

        public SingleElementSelector TaxChangeDate
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=EffectiveChangeDate] .input")); }
        }

        public SingleElementSelector Denomination
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=DenominationInput]")); }
        }

        public SingleElementSelector ConfessionCode
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ConfessionCodeInput]")); }
        }

        public SingleElementSelector YesLiabletoTax
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=YesRB-input]")); }
        }

        public SingleElementSelector NoLiabletoTax
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=NoRB-input]")); }
        }

        public SingleElementSelector ConjointTaxationType
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=ConjointTaxationRB-input]")); }
        }

        public SingleElementSelector NoneTaxationType
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=NoneRB-input]")); }
        }
    }
}