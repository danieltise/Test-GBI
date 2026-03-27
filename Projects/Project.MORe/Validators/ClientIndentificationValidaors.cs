using System;
using Project.MORe.Selectors;
using static Project.MORe.Constants;
using NUnit.Framework;
using Project.MORe.Models;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.MORe.Validators
{
    public class ClientIndentificationValidaors : Validator<ClientIdentificationSelectors>
    {
        public void ValidatePersonalDataTab()
        {
            CommonPageActions.WaitUntilVisible(this.Map.PersonalDataTitle);
            CommonPageActions.WaitUntilTextEquals(this.Map.PersonalDataTitle, PersonalDataTab);
        }

        public void ValidatePersonalDataMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.FirstNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.LastNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.InitialsMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.GenderMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.DateofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.TaxIDMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PlaceofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PrimaryCitizenshipMandatory.Assert.IsVisible());
        }

        public void ValidateEmpoweredPersonalDataMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.FirstNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.LastNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.InitialsMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.GenderMandatory.Assert.IsVisible());
            //ClassicAssert.IsTrue(this.Map.MaritalStatusMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.DateofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.TaxIDMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PlaceofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PrimaryCitizenshipMandatory.Assert.IsVisible());
        }

        public void ValidatePOAPersonalDataMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.FirstNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.LastNameMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.InitialsMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.GenderMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.DateofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.TaxIDMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PlaceofBirthMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PrimaryCitizenshipMandatory.Assert.IsVisible());
        }

        public void ReadSingleCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(FirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(LastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(FirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(DateOfBirth));
        }

        public void ReadMainConjointCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(MainConjointFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(MainConjointLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(MainConjointFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(DateOfBirth));
        }

        public void ReadChildCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(ChildFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(ChildLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(ChildFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(ChildDateOfBirth));
        }
        public void ReadChildIICustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(ChildFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(ChildLastName + " II"));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(ChildFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(ChildDateOfBirth));
        }
        public void ReadConjointCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(ConjointFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(ConjointLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(ConjointFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(ConjointDateOfBirth));
        }

        public void ReadEmpoweredOneCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(EmpoweredOneFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(EmpoweredOneLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(EmpoweredOneFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(EmpoweredOneDateOfBirth));
        }

        public void ReadEmpoweredOneIICustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(EmpoweredOneFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(EmpoweredOneLastName + " II"));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(EmpoweredOneFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(EmpoweredOneDateOfBirth));
        }

        public void ReadEmpoweredTwoCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(EmpoweredTwoFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(EmpoweredTwoLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(EmpoweredTwoFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(EmpoweredTwoDateOfBirth));
        }

        public void ReadEmpoweredCustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(EmpoweredFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(EmpoweredLastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(EmpoweredFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(EmpoweredDateOfBirth));
        }

        public void ReadPOACustomerInformation()
        {
            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(POAFirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(POALastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(POAFirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(POADateOfBirth));
        }

        public void ReadCustomerInformationfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(customerData.FirstName));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(customerData.LastName));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(customerData.FirstName)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth)));
        }

        public void ReadConjointCustomerInformationfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(customerData.FirstName2));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(customerData.LastName2));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(customerData.FirstName2)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth2)));
        }

        public void ReadEmpoweredOneCustomerInformationfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(customerData.FirstName2));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(customerData.LastName2));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(customerData.FirstName2)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth2)));
        }

        public void ReadEmpoweredTwoCustomerInformationfromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);

            ClassicAssert.IsTrue(this.Map.FirstName.Assert.HasValue(customerData.FirstName3));
            ClassicAssert.IsTrue(this.Map.LastName.Assert.HasValue(customerData.LastName3));
            ClassicAssert.IsTrue(this.Map.Initials.Assert.HasValue(Initials(customerData.FirstName3)));
            ClassicAssert.IsTrue(this.Map.DateofBirth.Assert.HasValue(CommonPageActions.ConvertToFormattedDate(customerData.DateOfBirth3)));
        }

        public void ValidateClientIdentificaitonFeedbackMessage(string feedbackMessage)
        {
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsVisible();
            CommonPageActions.MoveToElement(PagesInit.GenericSelectors.FeedbackMessages);
            string actualFeedbackMessage = PagesInit.GenericSelectors.FeedbackMessages.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{feedbackMessage}\" \nActual feedback message: \"{actualFeedbackMessage}\"");
            ClassicAssert.IsTrue(PagesInit.GenericSelectors.FeedbackMessages.Assert.HasText(feedbackMessage));
            PagesInit.GenericSelectors.FeedbackMessages.Wait.IsNotVisible();
        }

        public void ValidateAddressTab()
        {
            CommonPageActions.WaitUntilVisible(this.Map.AddressTitle);
            CommonPageActions.WaitUntilTextEquals(this.Map.AddressTitle, AddressTabTitle);
        }

        public void ValidateCorrespondenceDataMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.ResidenceCountryMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.PostalCodeMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.CityMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.StreetMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.HouseNumberMandatory.Assert.IsVisible());
        }

        public void ValidateIdentificationVerificationTab()
        {
            this.Map.IdentificationVerificationTitle.Wait.IsVisible();
            ClassicAssert.IsTrue(this.Map.IdentificationVerificationTitle.Text.Equals(IdentificationVerificationTitle));
        }

        public void ValidateIdentificationVerificationMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.IdentificationMethodMandatory.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.IdentificationDateMandatory.Assert.IsVisible());
        }

        public void ValidateChildIdentificationVerificationMandatoryFields()
        {
            ClassicAssert.IsTrue(this.Map.IdentificationMethodMandatory.Assert.IsNotVisible());
            ClassicAssert.IsTrue(this.Map.IdentificationDateMandatory.Assert.IsNotVisible());
        }

        public void ValidateTaxInformationTab()
        {
            ClassicAssert.IsTrue(this.Map.TaxInformationTitle.Assert.IsVisible());
            ClassicAssert.IsTrue(this.Map.TaxInformationTitle.Text.Equals(TaxInformationTitle));
        }
    }
}