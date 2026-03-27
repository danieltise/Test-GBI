using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using Project.MORe;
using Project.MORe.Models;
using Project.MORe.Selectors;
using Project.MORe.Validators;
using static Project.MORe.Constants;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Linq;
using Google.Protobuf.WellKnownTypes;
using MongoDB.Bson;
using OpenQA.Selenium.Support.UI;
using Automation.Common;

namespace Project.MORe.Pages
{
    public class ClientIdentificationPage : Page<ClientIdentificationSelectors, ClientIndentificationValidaors>
    {
        public void NavigatetoTabs(string tabs)
        {
            PagesInit.GenericSelectors.BannerStatus.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            this.Map.ClientIdentificationTabs.Wait.IsClickable();
            this.Map.ClientIdentificationTabs.Click(element => element.Text == tabs);
            Thread.Sleep(500);
        }

        public void EditPersonalDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.GenderDropdown, customerData.Gender);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.MaritalStatusDropdown, customerData.MaritalStatus);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            if (customerData.Profession.ToLowerInvariant().Contains("Selbstständige/r".ToLowerInvariant()))
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, "Self employed");
            }
            else
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, customerData.Profession);
            }
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(customerData.City);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsVisible();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(customerData.PrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.PrimaryCitizenshipDropDown, customerData.PrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void EditConjointPersonalDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.GenderDropdown, customerData.Gender2);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.MaritalStatusDropdown, customerData.MaritalStatus2);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            if (customerData.Profession.ToLowerInvariant().Contains("Selbstständige/r".ToLowerInvariant()))
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, "Self employed");
            }
            else
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, customerData.Profession2);
            }
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(customerData.City);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsVisible();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(customerData.PrimaryCitizenship2);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.PrimaryCitizenshipDropDown, customerData.PrimaryCitizenship2);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void EditEmpoweredOnePersonalDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.GenderDropdown, customerData.Gender2);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.MaritalStatusDropdown, customerData.MaritalStatus2);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            if (customerData.Profession.ToLowerInvariant().Contains("Selbstständige/r".ToLowerInvariant()))
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, "Self employed");
            }
            else
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, customerData.Profession2);
            }
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(customerData.City);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsVisible();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(customerData.PrimaryCitizenship2);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.PrimaryCitizenshipDropDown, customerData.PrimaryCitizenship2);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void EditEmpoweredTwoPersonalDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.GenderDropdown, customerData.Gender3);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.MaritalStatusDropdown, customerData.MaritalStatus3);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            if (customerData.Profession.ToLowerInvariant().Contains("Selbstständige/r".ToLowerInvariant()))
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, "Self employed");
            }
            else
            {
                CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, customerData.Profession3);
            }
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(customerData.City);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsVisible();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(customerData.PrimaryCitizenship3);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.PrimaryCitizenshipDropDown, customerData.PrimaryCitizenship3);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void EditPersonalDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            if (!string.IsNullOrEmpty(customerData.AcademicDegree))
            {
                this.Map.AcademicDegree.Click();
                this.Map.AcademicDegreeDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.AcademicDegreeDropdown, customerData.AcademicDegree);
            }
            if (!string.IsNullOrEmpty(customerData.CountryOfBirth))
            {
                this.Map.CountryofBirth.Click();
                this.Map.CountryofBirthDropdowmSearchField.Wait.IsVisible();
                this.Map.CountryofBirthDropdowmSearchField.Click();
                this.Map.CountryofBirthDropdowmSearchField.Clear();
                this.Map.CountryofBirthDropdowmSearchField.SendKeys(customerData.CountryOfBirth);
                this.Map.CountryofBirthDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.CountryofBirthDropdown, customerData.CountryOfBirth);
                this.Map.CountryofBirthDropdowmSearchField.Wait.IsNotVisible();
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxResidence))
            {
                this.Map.SecondaryTaxResidence.Click();
                this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsVisible();
                this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(customerData.SecondaryTaxResidence);
                this.Map.SecondaryTaxResidenceDropDown.Wait.IsVisible();
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryTaxResidenceDropDown, customerData.SecondaryTaxResidence);
                this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsNotVisible();
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxID))
            {
                this.Map.SecondaryTaxID.Wait.IsVisible();
                this.Map.SecondaryTaxID.Clear();
                this.Map.SecondaryTaxID.SendKeys(customerData.SecondaryTaxID);
            }
            if (!string.IsNullOrEmpty(customerData.USTaxID))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, "US");
                this.Map.USTaxID.Wait.IsVisible();
                this.Map.USTaxID.Clear();
                this.Map.USTaxID.SendKeys(customerData.USTaxID);
            }
            else if (!string.IsNullOrEmpty(customerData.FatcaStatus) && string.IsNullOrEmpty(customerData.USTaxID))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, customerData.FatcaStatus);
            }
        }

        public void EditConjointPersonalDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            if (!string.IsNullOrEmpty(customerData.AcademicDegree2))
            {
                this.Map.AcademicDegree.Click();
                this.Map.AcademicDegreeDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.AcademicDegreeDropdown, customerData.AcademicDegree2);
            }
            if (!string.IsNullOrEmpty(customerData.CountryOfBirth2))
            {
                this.Map.CountryofBirth.Click();
                this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
                this.Map.CountryofBirthDropdowmSearchField.Clear();
                this.Map.CountryofBirthDropdowmSearchField.SendKeys(customerData.CountryOfBirth2);
                this.Map.CountryofBirthDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.CountryofBirthDropdown, customerData.CountryOfBirth2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxResidence2))
            {
                this.Map.SecondaryTaxResidence.Click();
                this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsClickable();
                this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(customerData.SecondaryTaxResidence2);
                this.Map.SecondaryTaxResidenceDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryTaxResidenceDropDown, customerData.SecondaryTaxResidence2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxID2))
            {
                this.Map.SecondaryTaxID.Wait.IsVisible();
                this.Map.SecondaryTaxID.Clear();
                this.Map.SecondaryTaxID.SendKeys(customerData.SecondaryTaxID2);
            }
            if (!string.IsNullOrEmpty(customerData.USTaxID2))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, "US");
                this.Map.USTaxID.Wait.IsVisible();
                this.Map.USTaxID.Clear();
                this.Map.USTaxID.SendKeys(customerData.USTaxID2);
            }
            else if (!string.IsNullOrEmpty(customerData.FatcaStatus2) && string.IsNullOrEmpty(customerData.USTaxID2))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, customerData.FatcaStatus2);
            }
        }

        public void EditEmpoweredOnePersonalDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            if (!string.IsNullOrEmpty(customerData.AcademicDegree2))
            {
                this.Map.AcademicDegree.Click();
                this.Map.AcademicDegreeDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.AcademicDegreeDropdown, customerData.AcademicDegree2);
            }
            if (!string.IsNullOrEmpty(customerData.CountryOfBirth2))
            {
                this.Map.CountryofBirth.Click();
                this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
                this.Map.CountryofBirthDropdowmSearchField.Clear();
                this.Map.CountryofBirthDropdowmSearchField.SendKeys(customerData.CountryOfBirth2);
                this.Map.CountryofBirthDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.CountryofBirthDropdown, customerData.CountryOfBirth2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxResidence2))
            {
                this.Map.SecondaryTaxResidence.Click();
                this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsVisible();
                this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(customerData.SecondaryTaxResidence2);
                this.Map.SecondaryTaxResidenceDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryTaxResidenceDropDown, customerData.SecondaryTaxResidence2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxID2))
            {
                this.Map.SecondaryTaxID.Wait.IsVisible();
                this.Map.SecondaryTaxID.Clear();
                this.Map.SecondaryTaxID.SendKeys(customerData.SecondaryTaxID2);
            }
            if (!string.IsNullOrEmpty(customerData.USTaxID2))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, "US");
                this.Map.USTaxID.Wait.IsVisible();
                this.Map.USTaxID.Clear();
                this.Map.USTaxID.SendKeys(customerData.USTaxID2);
            }
            else if (!string.IsNullOrEmpty(customerData.FatcaStatus2) && string.IsNullOrEmpty(customerData.USTaxID2))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, customerData.FatcaStatus2);
            }
        }

        public void EditEmpoweredTwoPersonalDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            if (!string.IsNullOrEmpty(customerData.AcademicDegree3))
            {
                this.Map.AcademicDegree.Click();
                this.Map.AcademicDegreeDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.AcademicDegreeDropdown, customerData.AcademicDegree3);
            }
            if (!string.IsNullOrEmpty(customerData.CountryOfBirth3))
            {
                this.Map.CountryofBirth.Click();
                this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
                this.Map.CountryofBirthDropdowmSearchField.Clear();
                this.Map.CountryofBirthDropdowmSearchField.SendKeys(customerData.CountryOfBirth3);
                this.Map.CountryofBirthDropdown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.CountryofBirthDropdown, customerData.CountryOfBirth3);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxResidence3))
            {
                this.Map.SecondaryTaxResidence.Click();
                this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsClickable();
                this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(customerData.SecondaryTaxResidence3);
                this.Map.SecondaryTaxResidenceDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryTaxResidenceDropDown, customerData.SecondaryTaxResidence3);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryTaxID3))
            {
                this.Map.SecondaryTaxID.Wait.IsVisible();
                this.Map.SecondaryTaxID.Clear();
                this.Map.SecondaryTaxID.SendKeys(customerData.SecondaryTaxID3);
            }
            if (!string.IsNullOrEmpty(customerData.USTaxID3))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, "US");
                this.Map.USTaxID.Wait.IsVisible();
                this.Map.USTaxID.Clear();
                this.Map.USTaxID.SendKeys(customerData.USTaxID3);
            }
            else if (!string.IsNullOrEmpty(customerData.FatcaStatus3) && string.IsNullOrEmpty(customerData.USTaxID3))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                CommonPageActions.SelectDropDownOption(this.Map.FATCAStatusDropDown, customerData.FatcaStatus3);
            }
        }

        public void EditPersonalDataMandatoryFields(string gender, string maritalStatus, string profession)
        {
            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            this.Map.GenderDropdown.Click(element => element.Text == gender);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            this.Map.MaritalStatusDropdown.Click(element => element.Text == maritalStatus);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, profession);
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(City);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsClickable();
            this.Map.PrimaryCitizenshipDropDownSearchField.Clear();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(PrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            this.Map.PrimaryCitizenshipDropDown.SelectDropDownOption(PrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void AdminUpdatePersonalDataFields(string gender, string maritalStatus, string profession, string academic, string fatcaStatus, string crsStatus)
        {
            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            this.Map.GenderDropdown.Click(element => element.Text == gender);
            this.Map.MaritalStatus.Click();
            this.Map.MaritalStatusDropdown.Wait.IsClickable();
            this.Map.MaritalStatusDropdown.Click(element => element.Text == maritalStatus);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, profession);
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(City);
            this.Map.PreviousName.Clear();
            this.Map.PreviousName.SendKeys(PreviousName);
            this.Map.AcademicDegree.Click();
            this.Map.AcademicDegreeDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.AcademicDegreeDropdown, academic);
            this.Map.CountryofBirth.Click();
            this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
            this.Map.CountryofBirthDropdowmSearchField.Clear();
            this.Map.CountryofBirthDropdowmSearchField.SendKeys(CountryOfBirth);
            this.Map.CountryofBirthDropdown.SelectDropDownOption(CountryOfBirth);
            this.Map.CountryofBirthDropdown.Wait.IsNotVisible();
            this.Map.FATCAStatus.Click();
            this.Map.FATCAStatusDropDown.Wait.IsClickable();
            this.Map.FATCAStatusDropDown.Click(element => element.Text == fatcaStatus);
            this.Map.USTaxID.Wait.IsVisible();
            this.Map.USTaxID.Clear();
            this.Map.USTaxID.SendKeys(RandomNumbers(9));
            this.Map.CRSStatus.Click();
            this.Map.CRSStatusDropDown.Wait.IsClickable();
            this.Map.CRSStatusDropDown.Click(element => element.Text == crsStatus);
            this.Map.Note.Clear();
            this.Map.Note.SendKeys(Constants.RandomText(20));
        }

        public void EditPersonalDataNLMandatoryFields(string gender, string profession)
        {
            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            this.Map.GenderDropdown.Click(element => element.Text == gender);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, profession);
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(City);
            CommonPageActions.ScrollToElement(this.Map.PrimaryCitizenship);
            this.Map.PrimaryCitizenship.Click();
            this.Map.PrimaryCitizenshipDropDownSearchField.Wait.IsClickable();
            this.Map.PrimaryCitizenshipDropDownSearchField.SendKeys(NLPrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsClickable();
            this.Map.PrimaryCitizenshipDropDown.SelectDropDownOption(NLPrimaryCitizenship);
            this.Map.PrimaryCitizenshipDropDown.Wait.IsNotVisible();
        }

        public void AdminUpdatePersonalDataNLFields(string gender, string profession, string fatcaStatus, string crsStatus)
        {
            this.Map.Gender.Click();
            this.Map.GenderDropdown.Wait.IsClickable();
            this.Map.GenderDropdown.Click(element => element.Text == gender);
            this.Map.Profession.Click();
            this.Map.ProfessionDropdown.Wait.IsClickable();
            CommonPageActions.SelectDropDownOption(this.Map.ProfessionDropdown, profession);
            this.Map.PlaceofBirth.Clear();
            this.Map.PlaceofBirth.SendKeys(City);
            this.Map.LastNamePrefix.Click();
            this.Map.LastNamePrefix.Clear();
            this.Map.LastNamePrefix.SendKeys(PreviousName);
            this.Map.CountryofBirth.Click();
            this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
            this.Map.CountryofBirthDropdowmSearchField.Clear();
            this.Map.CountryofBirthDropdowmSearchField.SendKeys(CountryOfBirth);
            this.Map.CountryofBirthDropdown.SelectDropDownOption(CountryOfBirth);
            this.Map.CountryofBirthDropdown.Wait.IsNotVisible();
            this.Map.FATCAStatus.Click();
            this.Map.FATCAStatusDropDown.Wait.IsClickable();
            this.Map.FATCAStatusDropDown.Click(element => element.Text == fatcaStatus);
            this.Map.USTaxID.Wait.IsVisible();
            this.Map.USTaxID.Clear();
            this.Map.USTaxID.SendKeys(RandomNumbers(9));
            this.Map.CRSStatus.Click();
            this.Map.CRSStatusDropDown.Wait.IsClickable();
            this.Map.CRSStatusDropDown.Click(element => element.Text == crsStatus);
            this.Map.Note.Clear();
            this.Map.Note.SendKeys(Constants.RandomText(20));
        }

        public void EditPersonalDataNonMandatoryFields(string academic, string fatcaStatus, string crsStatus)
        {
            this.Map.PreviousName.Clear();
            this.Map.PreviousName.SendKeys(PreviousName);
            this.Map.AcademicDegree.Click();
            this.Map.AcademicDegreeDropdown.Wait.IsClickable();
            this.Map.AcademicDegreeDropdown.Click(element => element.Text == academic);
            this.Map.CountryofBirth.Click();
            this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
            this.Map.CountryofBirthDropdowmSearchField.Clear();
            this.Map.CountryofBirthDropdowmSearchField.SendKeys(CountryOfBirth);
            this.Map.CountryofBirthDropdown.SelectDropDownOption(CountryOfBirth);
            this.Map.CountryofBirthDropdown.Wait.IsNotVisible();
            this.Map.SecondaryCitizenship.Click();
            this.Map.SecondaryCitizenshipDropDownSearchField.Wait.IsClickable();
            this.Map.SecondaryCitizenshipDropDownSearchField.SendKeys(SecondaryCitizenship);
            this.Map.SecondaryCitizenshipDropDown.SelectDropDownOption(SecondaryCitizenship);
            this.Map.SecondaryCitizenshipDropDown.Wait.IsNotVisible();
            this.Map.SecondaryTaxResidence.Click();
            this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsClickable();
            this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(SecondaryCitizenship);
            this.Map.SecondaryTaxResidenceDropDown.SelectDropDownOption(SecondaryCitizenship);
            this.Map.SecondaryTaxID.Wait.IsVisible();
            this.Map.SecondaryTaxID.Clear();
            this.Map.SecondaryTaxID.SendKeys(RandomNumbers(20));
            this.Map.FATCAStatus.Click();
            this.Map.FATCAStatusDropDown.Wait.IsClickable();
            this.Map.FATCAStatusDropDown.Click(element => element.Text == fatcaStatus);
            this.Map.USTaxID.Wait.IsVisible();
            this.Map.USTaxID.Clear();
            this.Map.USTaxID.SendKeys(RandomNumbers(9));
            this.Map.CRSStatus.Click();
            this.Map.CRSStatusDropDown.Wait.IsClickable();
            this.Map.CRSStatusDropDown.Click(element => element.Text == crsStatus);
            this.Map.Note.Clear();
            this.Map.Note.SendKeys(Constants.RandomText(20));
        }

        public void EditPersonalDataNonNLMandatoryFields(string fatcaStatus, string crsStatus)
        {
            this.Map.LastNamePrefix.Click();
            this.Map.LastNamePrefix.Clear();
            this.Map.LastNamePrefix.SendKeys(PreviousName);
            this.Map.CountryofBirth.Click();
            this.Map.CountryofBirthDropdowmSearchField.Wait.IsClickable();
            this.Map.CountryofBirthDropdowmSearchField.Clear();
            this.Map.CountryofBirthDropdowmSearchField.SendKeys(CountryOfBirth);
            this.Map.CountryofBirthDropdown.SelectDropDownOption(CountryOfBirth);
            this.Map.CountryofBirthDropdown.Wait.IsNotVisible();
            this.Map.SecondaryCitizenship.Click();
            this.Map.SecondaryCitizenshipDropDownSearchField.Wait.IsClickable();
            this.Map.SecondaryCitizenshipDropDownSearchField.SendKeys(SecondaryCitizenship);
            this.Map.SecondaryCitizenshipDropDown.SelectDropDownOption(SecondaryCitizenship);
            this.Map.SecondaryCitizenshipDropDown.Wait.IsNotVisible();
            this.Map.SecondaryTaxResidence.Click();
            this.Map.SecondaryTaxResidenceDropDownSearchField.Wait.IsClickable();
            this.Map.SecondaryTaxResidenceDropDownSearchField.SendKeys(SecondaryCitizenship);
            this.Map.SecondaryTaxResidenceDropDown.SelectDropDownOption(SecondaryCitizenship);
            if (this.Map.SecondaryTaxResidence.Text.Equals(SecondaryCitizenship) && !this.Map.SecondaryTaxResidence.Text.Equals("UNITED STATES"))
            {
                this.Map.SecondaryTaxID.Wait.IsVisible();
                this.Map.SecondaryTaxID.Clear();
                this.Map.SecondaryTaxID.SendKeys(RandomNumbers(20));
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                this.Map.FATCAStatusDropDown.Click(element => element.Text == fatcaStatus);
            }
            else if (this.Map.SecondaryTaxResidence.Text.Equals("UNITED STATES"))
            {
                this.Map.FATCAStatus.Click();
                this.Map.FATCAStatusDropDown.Wait.IsClickable();
                this.Map.FATCAStatusDropDown.Click(element => element.Text == "US");
                this.Map.USTaxID.Wait.IsVisible();
                this.Map.USTaxID.Clear();
                this.Map.USTaxID.SendKeys(RandomNumbers(9));
            }

            this.Map.CRSStatus.Click();
            this.Map.CRSStatusDropDown.Wait.IsClickable();
            this.Map.CRSStatusDropDown.Click(element => element.Text == crsStatus);
        }

        public void SavePersonalDataTab()
        {
            CommonPageActions.ScrollToElement(PagesInit.GenericSelectors.BannerName);
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            PagesInit.GenericSelectors.BannerStatus.Wait.IsVisible();
            this.Map.PersonalDataSaveButton.Wait.IsClickable();
            this.Map.PersonalDataSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void EditCorrespondenceDataMandatoryFields()
        {
            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(CountryOfResidence);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(RandomNumbers(6));
            this.Map.City.Clear();
            this.Map.City.SendKeys(City);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(Street);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(RandomNumbers(2));
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(MobilePhoneNr);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(OtherEmailAddress);
        }

        public void EditNLCorrespondenceDataMandatoryFields()
        {
            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(NLCountryOfResidence);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(RandomNumbers(6));
            this.Map.City.Clear();
            this.Map.City.SendKeys(City);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(Street);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(RandomNumbers(2));
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(MobilePhoneNr);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(OtherEmailAddress);
        }

        public void EditCorrespondenceDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(customerData.ResidenceCountry);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(customerData.PostalCode);
            this.Map.City.Clear();
            this.Map.City.SendKeys(customerData.City);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(customerData.Street);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(customerData.HouseNumber);
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(customerData.MobilePhoneNr);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(customerData.EmailAddress);
            if (!string.IsNullOrEmpty(customerData.SecondaryStreet))
            {
                if (!this.Map.HasCorrespondanceAddress.Assert.IsSelected())
                {
                    this.Map.HasCorrespondanceAddress.Click();
                }
                this.Map.SecondaryAddressTitle.Wait.IsVisible();
                CommonPageActions.MoveToElement(this.Map.SecondaryAddressTitle);
                this.Map.SecondaryStreet.Clear();
                this.Map.SecondaryStreet.SendKeys(customerData.SecondaryStreet);
            }
        }

        public void EditConjointCorrespondenceDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(customerData.ResidenceCountry2);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(customerData.PostalCode2);
            this.Map.City.Clear();
            this.Map.City.SendKeys(customerData.City2);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(customerData.Street2);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(customerData.HouseNumber2);
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(customerData.MobilePhoneNr2);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(customerData.EmailAddress2);
            if (!string.IsNullOrEmpty(customerData.SecondaryStreet2))
            {
                if (!this.Map.HasCorrespondanceAddress.Assert.IsSelected())
                {
                    this.Map.HasCorrespondanceAddress.Click();
                }
                this.Map.SecondaryAddressTitle.Wait.IsVisible();
                CommonPageActions.MoveToElement(this.Map.SecondaryAddressTitle);
                this.Map.SecondaryStreet.Clear();
                this.Map.SecondaryStreet.SendKeys(customerData.SecondaryStreet2);
            }
        }

        public void EditEmpoweredOneCorrespondenceDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(customerData.ResidenceCountry2);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(customerData.PostalCode2);
            this.Map.City.Clear();
            this.Map.City.SendKeys(customerData.City2);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(customerData.Street2);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(customerData.HouseNumber2);
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(customerData.MobilePhoneNr2);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(customerData.EmailAddress2);
            if (!string.IsNullOrEmpty(customerData.SecondaryStreet2))
            {
                if (!this.Map.HasCorrespondanceAddress.Assert.IsSelected())
                {
                    this.Map.HasCorrespondanceAddress.Click();
                }
                this.Map.SecondaryAddressTitle.Wait.IsVisible();
                CommonPageActions.MoveToElement(this.Map.SecondaryAddressTitle);
                this.Map.SecondaryStreet.Clear();
                this.Map.SecondaryStreet.SendKeys(customerData.SecondaryStreet2);
            }
        }

        public void EditEmpoweredTwoCorrespondenceDataMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            this.Map.ResidenceCountry.Text.Equals(customerData.ResidenceCountry3);
            this.Map.PostalCode.Clear();
            this.Map.PostalCode.SendKeys(customerData.PostalCode3);
            this.Map.City.Clear();
            this.Map.City.SendKeys(customerData.City3);
            this.Map.Street.Clear();
            this.Map.Street.SendKeys(customerData.Street3);
            this.Map.HouseNumber.Clear();
            this.Map.HouseNumber.SendKeys(customerData.HouseNumber3);
            this.Map.MobilePhoneNr.Clear();
            this.Map.MobilePhoneNr.SendKeys(customerData.MobilePhoneNr3);
            this.Map.EmailAddress.Clear();
            this.Map.EmailAddress.SendKeys(customerData.EmailAddress3);
            if (!string.IsNullOrEmpty(customerData.SecondaryStreet3))
            {
                if (this.Map.HasCorrespondanceAddress.Assert.IsNotSelected())
                {
                    this.Map.HasCorrespondanceAddress.Click();
                }
                this.Map.SecondaryAddressTitle.Wait.IsVisible();
                CommonPageActions.MoveToElement(this.Map.SecondaryAddressTitle);
                this.Map.SecondaryStreet.Clear();
                this.Map.SecondaryStreet.SendKeys(customerData.SecondaryStreet3);
            }
        }

        public void EditCorrespondenceDataNonMandatoryFields()
        {
            this.Map.FaxNr.Clear();
            this.Map.FaxNr.SendKeys(BusinessPhoneNr);
            this.Map.HouseNumberAddition.Clear();
            this.Map.HouseNumberAddition.SendKeys("50-60");
            this.Map.OtherAdressDetails.Clear();
            this.Map.OtherAdressDetails.SendKeys(RandomString(4));
            this.Map.PrivatePhoneNr.Clear();
            this.Map.PrivatePhoneNr.SendKeys(PrivatePhoneNr);
            this.Map.BusinessPhoneNr.Clear();
            this.Map.BusinessPhoneNr.SendKeys(BusinessPhoneNr);
            this.Map.OtherEmailAddress.Clear();
            this.Map.OtherEmailAddress.SendKeys(OtherEmailAddress);
            //Correspondence Data
            CommonPageActions.MoveToElement(this.Map.HasCorrespondanceAddress);
            if (!this.Map.HasCorrespondanceAddress.IsSelected())
            {
                this.Map.HasCorrespondanceAddress.Click();
            }
            CommonPageActions.WaitUntilVisible(this.Map.SecondaryAddressTitle);
            CommonPageActions.MoveToElement(this.Map.SecondaryAddressTitle);
            this.Map.SecondaryStreet.Clear();
            this.Map.SecondaryStreet.SendKeys(Street);
            this.Map.Recipient.Clear();
            this.Map.Recipient.SendKeys(RandomLetters(5));
            this.Map.SecondaryHouseNumber.Clear();
            this.Map.SecondaryHouseNumber.SendKeys(RandomNumbers(2));
            this.Map.SecondaryHouseNumberAddition.Clear();
            this.Map.SecondaryHouseNumberAddition.SendKeys(RandomNumbers(2));
            this.Map.SecondaryOtherAdressDetails.Clear();
            this.Map.SecondaryOtherAdressDetails.SendKeys(RandomString(4));
            this.Map.SecondaryPrivatePhoneNr.Clear();
            this.Map.SecondaryPrivatePhoneNr.SendKeys(PrivatePhoneNr);
            this.Map.SecondaryMobilePhoneNr.Clear();
            this.Map.SecondaryMobilePhoneNr.SendKeys(MobilePhoneNr);
            this.Map.SecondaryBusinessPhoneNr.Clear();
            this.Map.SecondaryBusinessPhoneNr.SendKeys(BusinessPhoneNr);
            this.Map.SecondaryFaxNr.Clear();
            this.Map.SecondaryFaxNr.SendKeys(BusinessPhoneNr);
            this.Map.SecondaryEmailAddress.Clear();
            this.Map.SecondaryEmailAddress.SendKeys(EmailAddress);
            this.Map.SecondaryOtherEmailAddress.Clear();
            this.Map.SecondaryOtherEmailAddress.SendKeys(OtherEmailAddress);
            this.Map.SecondaryPostalCode.Clear();
            this.Map.SecondaryPostalCode.SendKeys(RandomNumbers(6));
            this.Map.SecondaryCity.Clear();
            this.Map.SecondaryCity.SendKeys(City);
            this.Map.SecondaryResidenceCountry.Text.Equals(CountryOfResidence);
        }

        public void EditNLCorrespondenceDataNonMandatoryFields()
        {
            this.Map.FaxNr.Clear();
            this.Map.FaxNr.SendKeys(FaxNr);
            this.Map.HouseNumberAddition.Clear();
            this.Map.HouseNumberAddition.SendKeys(RandomNumbers(2));
            this.Map.OtherAdressDetails.Clear();
            this.Map.OtherAdressDetails.SendKeys(RandomString(4));
            this.Map.PrivatePhoneNr.Clear();
            this.Map.PrivatePhoneNr.SendKeys(MobilePhoneNr);
            this.Map.BusinessPhoneNr.Clear();
            this.Map.BusinessPhoneNr.SendKeys(MobilePhoneNr);
            this.Map.OtherEmailAddress.Clear();
            this.Map.OtherEmailAddress.SendKeys(OtherEmailAddress);
            this.Map.MarketingOptionField.Click();
            CommonPageActions.SelectDropDownOption(this.Map.MarketingOptionDropDownOptions, Marketing_NoBoth);
        }

        public void EditCorrespondenceDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            if (!string.IsNullOrEmpty(customerData.PrivatePhoneNr))
            {
                this.Map.PrivatePhoneNr.Clear();
                this.Map.PrivatePhoneNr.SendKeys(customerData.PrivatePhoneNr);
            }
            if (!string.IsNullOrEmpty(customerData.BusinessPhoneNr))
            {
                this.Map.BusinessPhoneNr.Clear();
                this.Map.BusinessPhoneNr.SendKeys(customerData.BusinessPhoneNr);
            }
            //Correspondence Data            
            if (!string.IsNullOrEmpty(customerData.SecondaryHouseNumber))
            {
                this.Map.SecondaryHouseNumber.Clear();
                this.Map.SecondaryHouseNumber.SendKeys(customerData.SecondaryHouseNumber);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryPostalCode))
            {
                this.Map.SecondaryPostalCode.Clear();
                this.Map.SecondaryPostalCode.SendKeys(customerData.SecondaryPostalCode);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryCity))
            {
                this.Map.SecondaryCity.Clear();
                this.Map.SecondaryCity.SendKeys(customerData.SecondaryCity);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryResidenceCountry))
            {
                this.Map.SecondaryResidenceCountry.Click();
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsClickable();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.Clear();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.SendKeys(customerData.SecondaryResidenceCountry);
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryResidenceCountryDropDown, customerData.SecondaryResidenceCountry);
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsNotVisible();
            }
        }

        public void EditConjointCorrespondenceDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            if (!string.IsNullOrEmpty(customerData.PrivatePhoneNr2))
            {
                this.Map.PrivatePhoneNr.Clear();
                this.Map.PrivatePhoneNr.SendKeys(customerData.PrivatePhoneNr2);
            }
            if (!string.IsNullOrEmpty(customerData.BusinessPhoneNr2))
            {
                this.Map.BusinessPhoneNr.Clear();
                this.Map.BusinessPhoneNr.SendKeys(customerData.BusinessPhoneNr2);
            }
            //Correspondence Data            
            if (!string.IsNullOrEmpty(customerData.SecondaryHouseNumber2))
            {
                this.Map.SecondaryHouseNumber.Clear();
                this.Map.SecondaryHouseNumber.SendKeys(customerData.SecondaryHouseNumber2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryPostalCode2))
            {
                this.Map.SecondaryPostalCode.Clear();
                this.Map.SecondaryPostalCode.SendKeys(customerData.SecondaryPostalCode2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryCity2))
            {
                this.Map.SecondaryCity.Clear();
                this.Map.SecondaryCity.SendKeys(customerData.SecondaryCity2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryResidenceCountry2))
            {
                this.Map.SecondaryResidenceCountry.Click();
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsClickable();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.Clear();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.SendKeys(customerData.SecondaryResidenceCountry2);
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryResidenceCountryDropDown, customerData.SecondaryResidenceCountry2);
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsNotVisible();
            }
        }

        public void EditEmpoweredOneCorrespondenceDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            if (!string.IsNullOrEmpty(customerData.PrivatePhoneNr2))
            {
                this.Map.PrivatePhoneNr.Clear();
                this.Map.PrivatePhoneNr.SendKeys(customerData.PrivatePhoneNr2);
            }
            if (!string.IsNullOrEmpty(customerData.BusinessPhoneNr2))
            {
                this.Map.BusinessPhoneNr.Clear();
                this.Map.BusinessPhoneNr.SendKeys(customerData.BusinessPhoneNr2);
            }
            //Correspondence Data            
            if (!string.IsNullOrEmpty(customerData.SecondaryHouseNumber2))
            {
                this.Map.SecondaryHouseNumber.Clear();
                this.Map.SecondaryHouseNumber.SendKeys(customerData.SecondaryHouseNumber2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryPostalCode2))
            {
                this.Map.SecondaryPostalCode.Clear();
                this.Map.SecondaryPostalCode.SendKeys(customerData.SecondaryPostalCode2);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryCity2))
            {
                this.Map.SecondaryCity.Clear();
                this.Map.SecondaryCity.SendKeys(customerData.SecondaryCity2);
            }

            if (!string.IsNullOrEmpty(customerData.SecondaryResidenceCountry2))
            {
                this.Map.SecondaryResidenceCountry.Click();
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsClickable();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.Clear();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.SendKeys(customerData.SecondaryResidenceCountry2);
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryResidenceCountryDropDown, customerData.SecondaryResidenceCountry2);
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsNotVisible();
            }
        }

        public void EditEmpoweredTwoCorrespondenceDataNonMandatoryFieldsfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            //Registered Address
            if (!string.IsNullOrEmpty(customerData.PrivatePhoneNr3))
            {
                this.Map.PrivatePhoneNr.Clear();
                this.Map.PrivatePhoneNr.SendKeys(customerData.PrivatePhoneNr3);
            }
            if (!string.IsNullOrEmpty(customerData.BusinessPhoneNr3))
            {
                this.Map.BusinessPhoneNr.Clear();
                this.Map.BusinessPhoneNr.SendKeys(customerData.BusinessPhoneNr3);
            }
            //Correspondence Data            
            if (!string.IsNullOrEmpty(customerData.SecondaryHouseNumber3))
            {
                this.Map.SecondaryHouseNumber.Clear();
                this.Map.SecondaryHouseNumber.SendKeys(customerData.SecondaryHouseNumber3);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryPostalCode3))
            {
                this.Map.SecondaryPostalCode.Clear();
                this.Map.SecondaryPostalCode.SendKeys(customerData.SecondaryPostalCode3);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryCity3))
            {
                this.Map.SecondaryCity.Clear();
                this.Map.SecondaryCity.SendKeys(customerData.SecondaryCity3);
            }
            if (!string.IsNullOrEmpty(customerData.SecondaryResidenceCountry3))
            {
                this.Map.SecondaryResidenceCountry.Click();
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsClickable();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.Clear();
                this.Map.SecondaryResidenceCountryDropdowmSearchField.SendKeys(customerData.SecondaryResidenceCountry3);
                CommonPageActions.SelectDropDownOption(this.Map.SecondaryResidenceCountryDropDown, customerData.SecondaryResidenceCountry3);
                this.Map.SecondaryResidenceCountryDropDown.Wait.IsNotVisible();
            }
        }

        public void SaveCorrespondenceDataTab()
        {
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            this.Map.CorrespondenceDataSaveButton.Wait.IsClickable();
            this.Map.CorrespondenceDataSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void AddLegalDocument(string docType, string button)
        {
            this.Map.AddDocumentButton.Click();
            this.Map.DocumentType.Click();
            this.Map.DocumentTypeDropdown.Click(element => element.Text == docType);
            this.Map.DocumentNr.SendKeys(RandomNumbers(20));
            this.Map.IssuingCountry.Click();
            this.Map.IssuingCountryDropdowmSearchField.Wait.IsClickable();
            this.Map.IssuingCountryDropdowmSearchField.SendDropDownOption(PrimaryCitizenship);
            this.Map.IssuingCountryDropDown.SelectDropDownOption(PrimaryCitizenship);
            this.Map.IssuingAuthority.SendKeys(RandomLetters(5));
            this.Map.IssueDate.SendKeys(IssueDate);
            this.Map.NewLegalDocumentPopUpTitle.Click();
            this.Map.LegalDocumentFormButtons.Wait.IsClickable();
            this.Map.LegalDocumentFormButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.LegalDocFeedback);
        }

        public void AddNLLegalDocument(string docType, string button)
        {
            this.Map.AddDocumentButton.Click();
            this.Map.DocumentType.Click();
            this.Map.DocumentTypeDropdown.Click(element => element.Text == docType);
            this.Map.DocumentNr.SendKeys(RandomNumbers(20));
            this.Map.LegalDocName.SendKeys(RandomLetters(10));
            this.Map.IssuingCountry.Click();
            this.Map.IssuingCountryDropdowmSearchField.Wait.IsClickable();
            this.Map.IssuingCountryDropdowmSearchField.SendDropDownOption(NLPrimaryCitizenship);
            this.Map.IssuingCountryDropDown.SelectDropDownOption(NLPrimaryCitizenship);
            this.Map.IssuingAuthority.SendKeys(RandomLetters(5));
            this.Map.IssueDate.SendKeys(IssueDate);
            this.Map.NewLegalDocumentPopUpTitle.Click();
            this.Map.LegalDocumentFormButtons.Wait.IsClickable();
            this.Map.LegalDocumentFormButtons.Click(element => element.Text == button);
            PagesInit.GenericSelectors.PopUpLoadingWidget.Wait.IsNotVisible();
            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.LegalDocFeedback);
        }

        public void EditIdentificationVerificationMandatoryFields(string identificationMethod)
        {
            this.Map.IdentificationMethod.Click();
            this.Map.IdentificationMethodDropdown.Wait.IsVisible();
            this.Map.IdentificationMethodDropdown.Click(element => element.Text == identificationMethod);
            this.Map.IdentificationDate.Clear();
            this.Map.IdentificationDate.SendKeys(DateTime.Now.ToString("dd-MM-yyyy"));
            CommonPageActions.MoveToElement(this.Map.WorldCheckScreeningDate);
            this.Map.WorldCheckScreeningDate.Clear();
            this.Map.WorldCheckScreeningDate.SendKeys(DateTime.Now.ToString("dd-MM-yyyy"));
            this.Map.ProcessNumber.Click();
        }

        public void EditIdentificationVerificationNonMandatoryFields()
        {
            this.Map.ProcessNumber.Clear();
            this.Map.ProcessNumber.SendKeys(RandomNumbers(12));
            if (this.Map.SharePointEditLink.Assert.IsNotVisible())
            {
                this.Map.SharePointLink.Clear();
                this.Map.SharePointLink.SendKeys("google.com");

            }
            else if (this.Map.SharePointEditLink.Assert.IsVisible())
            {
                this.Map.SharePointEditLink.Click();
                this.Map.SharePointLink.Clear();
                this.Map.SharePointLink.SendKeys("google.com");
            }
            this.Map.SharePointAddLink.Click();
            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(SharePointFeedback);
        }

        public void EditIdentificationVerificationScreeningResults(string WorldCheck, string PEP)
        {
            this.Map.WorldCheckRadioButtons.Click(element => element.Text == WorldCheck);
            this.Map.PEPRadioButtons.Click(element => element.Text == PEP);
            this.Map.GenericRemark.Clear();
            this.Map.GenericRemark.SendKeys(RandomText(50));
        }

        public void SaveIdentificationVerificationTab()
        {
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            PagesInit.GenericSelectors.BannerStatus.Click();
            this.Map.IdentificationVerificationSaveButton.Wait.IsClickable();
            this.Map.IdentificationVerificationSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }

        public void EditTaxInformationScreen(string options)
        {
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                switch (options)
                {
                    case "Not Applicable":
                        if (this.Map.NotApplicableBtn.Assert.IsNotSelected() &&
                            this.Map.NotApplicableBtn.Assert.IsClickable())
                        {
                            this.Map.NotApplicableBtn.Click();
                        }
                        break;

                    case "TFA Amount":
                        if (this.Map.TFAAmountBtn.Assert.IsNotSelected() &&
                            this.Map.TFAAmountBtn.Assert.IsClickable())
                        {
                            this.Map.TFAAmountBtn.Click();
                            this.Map.TFAAmountField.Clear();
                            this.Map.TFAAmountField.SendKeys("800");
                        }
                        break;

                    case "NV Certificate":
                        if (this.Map.NVCertificateBtn.Assert.IsNotSelected() &&
                            this.Map.NVCertificateBtn.Assert.IsClickable())
                        {
                            this.Map.NVCertificateBtn.Click();
                            this.Map.TaxChangeDate.Clear();
                            this.Map.TaxChangeDate.SendKeys(DateTime.MinValue.ToString("dd-MM-2020"));
                        }
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(options), $"Unknown Tax Information option: '{options}'");
                }

                PagesInit.ClientIdentificationPage.SaveTaxInformationTab();

                int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                if (invalidCount > 0)
                {
                    Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                    if (attempt == 1) continue;
                    Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                }

                PagesInit.ClientIdentificationPage.Validate()
                    .ValidateClientIdentificaitonFeedbackMessage(Constants.TaxInfoFeedback);

                break;
            }
        }

        public void SaveTaxInformationTab()
        {
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.BannerStatus);
            PagesInit.GenericSelectors.BannerStatus.Click();
            this.Map.TaxInformationSaveButton.Wait.IsClickable();
            this.Map.TaxInformationSaveButton.Click();
            PagesInit.GenericSelectors.SaveLoadingWidget.Wait.IsNotVisible();
        }
    }
}