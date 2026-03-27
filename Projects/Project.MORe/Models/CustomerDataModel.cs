using Newtonsoft.Json;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using MongoDB.Bson;
using System.Drawing.Printing;
using iText;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
// using iTextSharp.text;
// using iTextSharp.text.pdf;

namespace Project.MORe.Models
{
    public class CustomerDataModel
    {

        //Main Account
        [JsonProperty("RelType")]
        public string AccountType { get; set; } = null!;

        [JsonProperty("Channel")]
        public string Product { get; set; } = null!;

        [JsonProperty("First_Name_1")]
        public string FirstName { get; set; } = null!;

        [JsonProperty("Last_Name_1")]
        public string LastName { get; set; } = null!;

        [JsonProperty("Date_Of_Birth_1")]
        public string DateOfBirth { get; set; } = null!;

        [JsonProperty("TIN_1")]
        public string TAXID { get; set; } = null!;

        [JsonProperty("Marital_Status_1")]
        public string MaritalStatus { get; set; } = null!;

        [JsonProperty("Gender_1")]
        public string Gender { get; set; } = null!;

        [JsonProperty("Academic_Degree_1")]
        public string AcademicDegree { get; set; } = null!;

        [JsonProperty("Profession_1")]
        public string Profession { get; set; } = null!;

        [JsonProperty("Nationality_1")]
        public string PrimaryCitizenship { get; set; } = null!;

        [JsonProperty("Country_of_Birth_1")]
        public string CountryOfBirth { get; set; } = null!;

        [JsonProperty("City_of_Birth_1")]
        public string PlaceofBirth { get; set; } = null!;

        [JsonProperty("Other_TIN_Country_1")]
        public string SecondaryTaxResidence { get; set; } = null!;

        [JsonProperty("Other_TIN_1")]
        public string SecondaryTaxID { get; set; } = null!;

        [JsonProperty("US_Birth_1")]
        public string FatcaStatus { get; set; } = null!;

        [JsonProperty("TIN_US_1")]
        public string USTaxID { get; set; } = null!;

        [JsonProperty("Street_1")]
        public string Street { get; set; } = null!;

        [JsonProperty("House_Number_1")]
        public string HouseNumber { get; set; } = null!;

        [JsonProperty("PostCode_1")]
        public string PostalCode { get; set; } = null!;

        [JsonProperty("City_1")]
        public string City { get; set; } = null!;

        [JsonProperty("Country_1")]
        public string ResidenceCountry { get; set; } = null!;

        [JsonProperty("Private_Phone_1")]
        public string PrivatePhoneNr { get; set; } = null!;

        [JsonProperty("Office_Phone_1")]
        public string BusinessPhoneNr { get; set; } = null!;

        [JsonProperty("Mobile_Phone_1")]
        public string MobilePhoneNr { get; set; } = null!;

        [JsonProperty("Email_1")]
        public string EmailAddress { get; set; } = null!;

        [JsonProperty("Other_Street_1")]
        public string SecondaryStreet { get; set; } = null!;

        [JsonProperty("Other_House_Number_1")]
        public string SecondaryHouseNumber { get; set; } = null!;

        [JsonProperty("Other_PostCode_1")]
        public string SecondaryPostalCode { get; set; } = null!;

        [JsonProperty("Other_City_1")]
        public string SecondaryCity { get; set; } = null!;

        [JsonProperty("Other_Country_1")]
        public string SecondaryResidenceCountry { get; set; } = null!;

        [JsonProperty("Nominated_Account")]
        public string NominatedAccount { get; set; } = null!;

        [JsonProperty("Accountholder_Name")]
        public string NominatedAccountName { get; set; } = null!;


        //Conjoint//EmpoweredOne
        [JsonProperty("First_Name_2")]
        public string FirstName2 { get; set; } = null!;

        [JsonProperty("Last_Name_2")]
        public string LastName2 { get; set; } = null!;

        [JsonProperty("Date_Of_Birth_2")]
        public string DateOfBirth2 { get; set; } = null!;

        [JsonProperty("TIN_2")]
        public string TAXID2 { get; set; } = null!;

        [JsonProperty("Marital_Status_2")]
        public string MaritalStatus2 { get; set; } = null!;

        [JsonProperty("Gender_2")]
        public string Gender2 { get; set; } = null!;

        [JsonProperty("Academic_Degree_2")]
        public string AcademicDegree2 { get; set; } = null!;

        [JsonProperty("Profession_2")]
        public string Profession2 { get; set; } = null!;

        [JsonProperty("Nationality_2")]
        public string PrimaryCitizenship2 { get; set; } = null!;

        [JsonProperty("Country_of_Birth_2")]
        public string CountryOfBirth2 { get; set; } = null!;

        [JsonProperty("City_of_Birth_2")]
        public string PlaceofBirth2 { get; set; } = null!;

        [JsonProperty("Other_TIN_Country_2")]
        public string SecondaryTaxResidence2 { get; set; } = null!;

        [JsonProperty("Other_TIN_2")]
        public string SecondaryTaxID2 { get; set; } = null!;

        [JsonProperty("US_Birth_2")]
        public string FatcaStatus2 { get; set; } = null!;

        [JsonProperty("TIN_US_2")]
        public string USTaxID2 { get; set; } = null!;

        [JsonProperty("Street_2")]
        public string Street2 { get; set; } = null!;

        [JsonProperty("House_Number_2")]
        public string HouseNumber2 { get; set; } = null!;

        [JsonProperty("PostCode_2")]
        public string PostalCode2 { get; set; } = null!;

        [JsonProperty("City_2")]
        public string City2 { get; set; } = null!;

        [JsonProperty("Country_2")]
        public string ResidenceCountry2 { get; set; } = null!;

        [JsonProperty("Private_Phone_2")]
        public string PrivatePhoneNr2 { get; set; } = null!;

        [JsonProperty("Office_Phone_2")]
        public string BusinessPhoneNr2 { get; set; } = null!;

        [JsonProperty("Mobile_Phone_2")]
        public string MobilePhoneNr2 { get; set; } = null!;

        [JsonProperty("Email_2")]
        public string EmailAddress2 { get; set; } = null!;

        [JsonProperty("Other_Street_2")]
        public string SecondaryStreet2 { get; set; } = null!;

        [JsonProperty("Other_House_Number_2")]
        public string SecondaryHouseNumber2 { get; set; } = null!;

        [JsonProperty("Other_PostCode_2")]
        public string SecondaryPostalCode2 { get; set; } = null!;

        [JsonProperty("Other_City_2")]
        public string SecondaryCity2 { get; set; } = null!;

        [JsonProperty("Other_Country_2")]
        public string SecondaryResidenceCountry2 { get; set; } = null!;


        //EmpoweredTwo
        [JsonProperty("First_Name_3")]
        public string FirstName3 { get; set; } = null!;

        [JsonProperty("Last_Name_3")]
        public string LastName3 { get; set; } = null!;

        [JsonProperty("Date_Of_Birth_3")]
        public string DateOfBirth3 { get; set; } = null!;

        [JsonProperty("TIN_3")]
        public string TAXID3 { get; set; } = null!;

        [JsonProperty("Marital_Status_3")]
        public string MaritalStatus3 { get; set; } = null!;

        [JsonProperty("Gender_3")]
        public string Gender3 { get; set; } = null!;

        [JsonProperty("Academic_Degree_3")]
        public string AcademicDegree3 { get; set; } = null!;

        [JsonProperty("Profession_3")]
        public string Profession3 { get; set; } = null!;

        [JsonProperty("Nationality_3")]
        public string PrimaryCitizenship3 { get; set; } = null!;

        [JsonProperty("Country_of_Birth_3")]
        public string CountryOfBirth3 { get; set; } = null!;

        [JsonProperty("City_of_Birth_3")]
        public string PlaceofBirth3 { get; set; } = null!;

        [JsonProperty("Other_TIN_Country_3")]
        public string SecondaryTaxResidence3 { get; set; } = null!;

        [JsonProperty("Other_TIN_3")]
        public string SecondaryTaxID3 { get; set; } = null!;

        [JsonProperty("US_Birth_3")]
        public string FatcaStatus3 { get; set; } = null!;

        [JsonProperty("TIN_US_3")]
        public string USTaxID3 { get; set; } = null!;

        [JsonProperty("Street_3")]
        public string Street3 { get; set; } = null!;

        [JsonProperty("House_Number_3")]
        public string HouseNumber3 { get; set; } = null!;

        [JsonProperty("PostCode_3")]
        public string PostalCode3 { get; set; } = null!;

        [JsonProperty("City_3")]
        public string City3 { get; set; } = null!;

        [JsonProperty("Country_3")]
        public string ResidenceCountry3 { get; set; } = null!;

        [JsonProperty("Private_Phone_3")]
        public string PrivatePhoneNr3 { get; set; } = null!;

        [JsonProperty("Office_Phone_3")]
        public string BusinessPhoneNr3 { get; set; } = null!;

        [JsonProperty("Mobile_Phone_3")]
        public string MobilePhoneNr3 { get; set; } = null!;

        [JsonProperty("Email_3")]
        public string EmailAddress3 { get; set; } = null!;

        [JsonProperty("Other_Street_3")]
        public string SecondaryStreet3 { get; set; } = null!;

        [JsonProperty("Other_House_Number_3")]
        public string SecondaryHouseNumber3 { get; set; } = null!;

        [JsonProperty("Other_PostCode_3")]
        public string SecondaryPostalCode3 { get; set; } = null!;

        [JsonProperty("Other_City_3")]
        public string SecondaryCity3 { get; set; } = null!;

        [JsonProperty("Other_Country_3")]
        public string SecondaryResidenceCountry3 { get; set; } = null!;
    }
}