using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project.MORe
{
    public class Constants
    {
        public static Random random = new Random();
        public static string RandomNumbers(int length)
        {
            const string numbers = "0123456789";
            return new string(Enumerable.Repeat(numbers, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string RandomLetters(int length)
        {
            const string chars = "ABCDEF GHIJKL MNOPQR STUVWXYZ";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string RandomText(int numWords)
        {
            const string words = "We hebben een nieuwe woning gekregen in een rustige straat. Ons huis heeft vier kamers en ook nog een ruime zolder. De woonkamer is helemaal beneden en er ligt een mooie parketvloer in. Ook hebben we een keuken, een badkamer en een wc. Onze keuken is klein maar voor ons groot genoeg. Op de eerste verdieping heeft ons nieuwe huis drie slaapkamers met moderne ramen./n" +
                "Op zolder slaapt mijn oudste dochter Katja.Ze heeft de zolderkamer mooi ingericht. Er staat een bed en een kast met kleren.Ook heeft Katja een bureau met een draaistoel om huiswerk te maken. Aan de muur hangen vrolijke schilderijen van katten en foto's van familie. Op het bed liggen kussens en een rode deken van wol. In de grote slaapkamer op de eerste verdieping slapen mijn man en ik./n" +
                "In de twee kleine slaapkamers onze zoons Tom en Pim. Alle kinderen hebben een eigen kamer.We hebben ook een kleine tuin. In de zomer bloeien er bloemen en er staat een boom.De boom geeft schaduw als het warm is.Onze kat zit graag in de boom. We zijn blij met ons nieuwe huis.";
            string[] wordArray = words.Split(' ');

            StringBuilder result = new StringBuilder();
            for (int i = 0; i < numWords; i++)
            {
                if (i > 0)
                    result.Append(' ');

                result.Append(wordArray[random.Next(wordArray.Length)]);
            }

            return result.ToString();
        }

        public static string RandomString(int length)
        {
            const string chars = "ABCDEF GHIJKLM NOPQRSTU VWXYZ 0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public const string DEV_ENVIRONMENT = "https://gin-dev.outsystemsenterprise.com/Login";
        public const string TST_ENVIRONMENT = "https://gin-tst.outsystemsenterprise.com/CentralDashboard/Login";
        public const string MORe_APPLICATION = "Middle Office Retail (MORe)";

        //Users
        public const string AUTH_USER = "MOReAuthorizer";
        public const string AUTH_NAME = "MOReAuthorizer";
        public const string TST_AUTH_USER = "MOReTstAuthorizer";
        public const string TST_AUTH_NAME = "MOReTstAuthorizer";
        public const string VIEWER_USER = "MOReViewer";
        public const string VIEWER_NAME = "MOReViewer";
        public const string TST_VIEWER_USER = "MOReTstViewer";
        public const string TST_VIEWER_NAME = "MOReTstViewer";
        public const string INPUTTER_USER = "MOReInputter";
        public const string INPUTTER_NAME = "MOReInputter";
        public const string TST_INPUTTER_USER = "MOReTstInputter";
        public const string TST_INPUTTER_NAME = "MOReTstInputter";
        public const string ADMIN_USER = "MOReAdmin";
        public const string ADMIN_NAME = "MOReAdmin";
        public const string TSTADMIN_USER = "MOReTstAdmin";
        public const string TSTADMIN_NAME = "MOReTstAdmin";

        //Pass
        public const string USER_PASSWORD = "Automation123!";

        //Tenants
        public const string DE_TENANT = "Germany";
        public const string NL_TENANT = "Netherlands";
        public const string TenantMessage = "The current tenant is Users, if you wish to change your password, click now on the top right icon of the user info, before proceeding to select a country.";

        //Welcome Message
        public const string WELCOMEMSG = "Welcome, ";

        //Customer types
        public const string SINGLE_ACCOUNT_TYPE = "Single";
        public const string CONJOINT_ACCOUNT_TYPE = "Conjoint";
        public const string EMPOWERED_ACCOUNT_TYPE = "Empowered-Child";
        public const string EMPOWEREDII_ACCOUNT_TYPE = "Empowered-Child II";
        public const string SINGLE_EMPOWERED_ACCOUNT_TYPE = "Empowered";
        public const string POA_ACCOUNT_TYPE = "Power of Attorney";
        public const string SINGLE_POA = "Single with POA";


        //Empowered types
        public const string EMPOWERED_CHILD_1 = "Empowered-Child_One";
        public const string EMPOWERED_CHILD_2 = "Empowered-Child_Two";


        //Product type
        public const string IB_PRODUCT_TYPE = "Internetbanking";
        public const string OFFLINE_PRODUCT_TYPE = "Offline";
        public const string INTERNET_REKENING_PRODUCT_TYPE = "Gouden Internet Rekening";
        public const string KLAVER_REKENING_PRODUCT_TYPE = "Gouden Klaver Rekening";
        public const string TERMIJN_PRODUCT_TYPE = "Gouden Termijn Deposito";
        public const string FLEX_PRODUCT_TYPE = "Fix Flex Deposito";

        //TaxID
        public static string DUPLICATETAXID = "95741323603";
        public static string TAXID => TaxIDGenerator.GetNewTAXID();
        public static string BSNID => TaxIDGenerator.GetNewNLTAXID();

        //IBAN
        public static string IBAN => IBANGenerator.GetNewIBAN();
        public static string NLIBAN => IBANGenerator.GetNewNLIBAN();
        //public static string IBAN = "DE25500210007410236899/ DE22500105178234661345";
        //public static string IBAN = "DE86500105177651728217";

        //PopUpButtons
        public const string EMPOWEREDPERSON1 = "1";
        public const string EMPOWEREDPERSON2 = "2";
        public const string BACKPOPUPBUTTON = "Back";
        public const string NEXTPOPUPBUTTON = "Next";
        public const string CANCELPOPUPBUTTON = "Cancel";
        public const string FINALIZEPOPUPBUTTON = "Finalize";
        public const string SAVEPOPUPBUTTON = "Save";
        public const string OKBUTTON = "Ok";
        public const string YESBUTTON = "Yes";
        public const string NOBUTTON = "No";
        public const string ACCEPTBUTTON = "Accept";

        //Statuses
        public const string AUTHORIZED_STATUS = "AUTHORIZED";
        public const string DUPLICATE_STATUS = "DUPLICATE HIT";
        public const string INITIAL_STATUS = "INITIAL SCREENING";
        public const string OPEN_STATUS = "OPEN";
        public const string ONBOARDING_EXPIRED_STATUS = "ONBOARDING EXPIRED";
        public const string ONBOARDING_FINALIZED_STATUS = "ONBOARDING FINALIZED";
        public const string PENDING_IDENTIFICATION_STATUS = "PENDING IDENTIFICATION";
        public const string REJECTED_STATUS = "REJECTED";
        public const string TERMINATED_STATUS = "TERMINATED";
        public const string OFFBOARDED_STATUS = "OFFBOARDED";
        public const string TERMINATION_REJECTED_STATUS = "TERMINATION REJECTED";
        public const string TO_BE_AUTHORIZED_STATUS = "TO BE AUTHORIZED";
        public const string EXIT_TO_BE_AUTHORIZED_STATUS = "EXIT TO BE AUTHORIZED";
        public const string TO_BE_TERMINATED_STATUS = "TO BE TERMINATED";
        public const string TO_BE_OFFBOARDED_STATUS = "TO BE OFFBOARDED";
        public const string T24_PENDING_STATUS = "INTEGRATION PENDING";

        //Review
        public const string ADMIN_REVIEW_STATUS = "REVIEW / ADMIN UPDATE";
        public const string EVENT_REVIEW_STATUS = "REVIEW / EDR";
        public const string PERIODIC_REVIEW_STATUS = "REVIEW / PR";
        //Acount
        public const string UPDATE_ACCOUNT_STATUS = "TO BE UPDATED";
        public const string CLOSE_ACCOUNT_STATUS = "TO BE CLOSED";
        public const string UPDATE_TO_BE_AUTHORIZED_STATUS = "UPDATE TO BE AUTHORIZED";
        public const string CLOSURE_TO_BE_AUTHORIZED_STATUS = "CLOSURE TO BE AUTHORIZED";
        public const string CLOSED = "CLOSED";


        //BannerButtons
        public const string ONHOLD = "On Hold";
        public const string SEND_TO_AUTHORIZATION = "Send to Authorization";
        public const string TERMINATE = "Terminate";
        public const string AUTHORIZED = "Authorize";
        public const string REVIEW = "Review";
        public const string REJECT = "Reject";
        public const string CASE_EXIT = "Cease Exit";
        public const string APPROVE = "Approve";
        public const string CONTINUE_ONBOARDING = "Continue onboarding";
        public const string REACTIVATE = "Reactivate";

        //CustomerData
        public const string Name = "Serban";
        public static string RomanNumber => RomanGenerator.GetCurrentRoman();
        public static string FirstName => Name;
        public const string LastName = "Single";
        public const string PreviousName = "Test";
        public static string FullName => FirstName + " " + LastName;
        public const string DateOfBirth = "20-05-1993";
        public static string MainConjointFirstName => Name;
        public const string MainConjointLastName = "Main Conjoint";
        public static string MainConjointFullName => MainConjointFirstName + " " + MainConjointLastName;
        public static string ConjointFirstName => Name;
        public const string ConjointLastName = "Second Conjoint";
        public static string ConjointFullName => ConjointFirstName + " " + ConjointLastName;
        public const string ConjointDateOfBirth = "30-07-1993";
        public static string ChildFirstName => Name;
        public const string ChildLastName = "Main Child";
        public static string ChildFullName => ChildFirstName + " " + ChildLastName;
        public const string ChildDateOfBirth = "04-02-2010";
        public static string EmpoweredOneFirstName => Name;
        public const string EmpoweredOneLastName = "Empowered One";
        public static string EmpoweredOneFullName => EmpoweredOneFirstName + " " + EmpoweredOneLastName;
        public const string EmpoweredOneDateOfBirth = "04-02-1993";
        public static string EmpoweredTwoFirstName => Name;
        public const string EmpoweredTwoLastName = "Empowered Two II";
        public static string EmpoweredTwoFullName => EmpoweredTwoFirstName + " " + EmpoweredTwoLastName;
        public const string EmpoweredTwoDateOfBirth = "04-06-2004";
        public static string EmpoweredFirstName => Name;
        public const string EmpoweredLastName = "Empowered";
        public static string EmpoweredFullName => EmpoweredFirstName + " " + EmpoweredLastName;
        public const string EmpoweredDateOfBirth = "20-05-1993";
        public static string POAFirstName => Name;
        public const string POALastName = "POA";
        public static string POAFullName => POAFirstName + " " + POALastName;
        public const string POADateOfBirth = "20-05-1993";

        public static string Initials(string firstName)
        {
            string[] nameParts = firstName.Split(' ', '-'); ;

            string Initials = "";
            foreach (string part in nameParts)
            {
                if (!string.IsNullOrEmpty(part))
                {
                    Initials += part.Substring(0, 1);
                }
            }

            return Initials;
        }

        public static string MobilePhoneNr => "01" + RandomNumbers(13);
        public static string PrivatePhoneNr => "49-" + RandomNumbers(14);
        public static string BusinessPhoneNr => "0049-" + RandomNumbers(12);
        public static string FaxNr => "0049-" + RandomNumbers(12);

        public const string PrimaryCitizenship = "GERMANY";
        public const string NLPrimaryCitizenship = "NETHERLANDS";
        public const string SecondaryCitizenship = "TURKEY";
        public const string CountryOfResidence = "GERMANY";
        public const string NLCountryOfResidence = "NETHERLANDS";
        public static string EmailAddress => "serban.perseca@tss-yonder.com";
        public static string OtherEmailAddress => "testing" + RandomNumbers(4) + "@yahoo.com";
        public const string T24CustomerId = "";
        public const string CountryOfBirth = "ROMANIA";
        public const string City = "Bistritz";
        public const string Street = "Oneway";
        public static string IssueDate = "20-06-2015";
        public static string Marketing_Both = "Receive both";
        public static string Marketing_NoBoth = "Receive no mails & no phone calls";
        public static string Marketing_NoMails = "Receive no mails";
        public static string Marketing_NoPhones = "Receive no phone calls";

        //CustomerMenusandTabs
        public const string OnboardingInfoScreen = "On Boarding";
        public const string OnboardingInfoTitle = "Onboarding Information";
        public const string ClientIdentificationoScreen = "Client Identification";
        public const string PersonalDataTab = "Personal Data";
        public const string AddressTab = "Address / Contact Data";
        public const string AddressTabTitle = "Registered Address";
        public const string IdentificationVerificationTab = "Identification & Verification";
        public const string IdentificationVerificationTitle = "Legal Documents";
        public const string TaxInformationTab = "Tax Information";
        public const string TaxInformationTitle = "Tax Information Types";

        public const string CRPScreen = "Client Risk Profiling";
        public const string CRPRiskProfilingTab = "Risk Profiling";
        public const string CRPRiskProfilingTitle = "Customer Risk";
        public const string CRPTotalRiskScoreTab = "Total Risk Score";
        public const string CRPTotalRiskTitle = "Risk Profiling Information";
        public const string ReviewDetailsScreen = "Review Details";
        public const string ReviewDetailsTitle = "Review Types";

        public const string DocumentsScreen = "Documents";
        public const string DueDiligenceDocTab = "Due Diligence Documents";
        public const string TransactionalDocTab = "Transactional Documents";

        public const string TasksScreen = "Tasks";
        public const string ProfileScreen = "Profile";
        public const string AccMaintenanceScreen = "Account Maintenance";
        public const string AccOverviewScreen = "General Account Information";
        public const string ExitScreen = "Exit";
        public const string GDPRScreen = "GDPR";

        //FeedbackMessages
        public const string OnboardingInformationFeedback = "Onboarding Information saved successfully!";
        public const string PersonalDataFeedback = "Personal Data saved successfully!";
        public const string CorrespondenceDataFeedback = "Address / Contact Data saved successfully!";
        public const string IdentificationVerificationFeedback = "Identification & Verification saved successfully!";
        public const string TaxInfoFeedback = "Tax Information saved successfully!";
        public const string CRPRiskProfilingFeedback = "Risk Profiling saved successfully!";
        public const string CRPTotalRiskScoreFeedback = "Total Risk Score saved successfully!";
        public const string AccountMaintenanceFeedback = "Account Maintenance saved successfully!";
        public const string SentToAuthorizationFeedback = "Application successfully sent to authorization.";
        public const string ActionProcessing = "Your action is processing. Please wait !";
        public const string ContactGBIFeedback = "Something went wrong. Please contact GBI for support.";
        public const string SharePointFeedback = "SharePoint link saved successfully!";
        public const string LegalDocFeedback = "Legal Document saved successfully!";
        public const string MnemonicFeedback = "MNEMONIC:1:1=ALREADY STORED IN F. MNEMONIC.CUSTOMER, MNEMONIC:1:1=INPUT MISSING";
        public const string TerminationFeedback = "Termination reason saved successfully!";
        public const string ReviewFeedback = "Review type saved successfully!";

        //PopUpMessage
        public const string TaxIdDuplicate = "Tax ID from Personal Data is marked as duplicate, do you wish to continue?";
        public const string AlertChanges = "Send an alert informing the client about the changes?";
        public const string DuplicateTaxInfochange = "Please be reminded to update Customer Data, included Tax Information screen if necessary.";

        //Legal Documents Types
        public const string LegalBirthCertificate = "Birth Certificate";
        public const string DrivingLicense = "Driving License";
        public const string Passport = "Passport";
        public const string IDCard = "ID Card";

        //Identification Method Dropdown Options
        public const string BranchMethod = "Branch";
        public const string PostMethod = "Deutsche Post";
        public const string VideoMethod = "Video Identification";
        public const string OtherMethod = "Other";

        //NL Identification Method Dropdown Options
        public const string BirthCertificate = "Birth Certificate";
        public const string IDNow = "ID Now";

        //UploadDocuments
        public const string PDF_DOC = "PDF Test Sample.pdf";
        public const string EXCEL_DOC = "Excel Test Sample.xlsx";
        public const string WORD_DOC = "Word Test Sample.docx";
        public const string JPEG_DOC = "JPEG Test Sample.jpeg";
        public const string PNG_DOC = "PNG Test Sample.png";

        //DocumentsExtension
        public const string DOCUMENT_PDF_EXTENSION = ".pdf";
        public const string DOCUMENT_EXCEL_EXTENSION = ".xlsx";
        public const string DOCUMENT_WORD_EXTENSION = ".docx";
        public const string DOCUMENT_JPEG_EXTENSION = ".jpeg";
        public const string DOCUMENT_PNG_EXTENSION = ".png";
        public const string DOCUMENT_PENDING_DOWNLOAD_EXTENSION = "crdownload";

        //RobotJSON
        public const string ROBOT_JSON = "Single.json";
        public const string ROBOT_DOCMSG = "Other address exists.";

        //Account Update/Close Buttons
        public const string AccountUpdate = "Update";
        public const string AccountClose = "Close";
        public const string AccountCeaseClose = "Cease Closure";


        //ClosePostingRestriction
        public const string Posting90 = "90 - AUTOMATIC CLOSING(REQUES...";
        public const string Posting91 = "91 - DORMANT ACCOUNT CLOSING";
        public const string Posting92 = "92 - DECEASED ACCOUNT CLOSING";
        public const string Posting93 = "93 - COMPLIANCE ISSUES";
        public const string Posting94 = "94 - ONLINE-IB CLOSING";
        public const string Posting95 = "95 - COMMERCIAL REASON";
        public const string Posting96 = "96 - LEGAL PLEDGES/ SEIZURES";
        public const string Posting97 = "97 - TAX RESIDENCE NON-DE";
        public const string Posting98 = "98 - SUSPICIOUS ACTIVITY";
        public const string Posting99 = "99 - KYC-CDD DEFICIENCIES";

        //TerminationReason
        public const string COMMERCIAL = "Commercial Reasons";
        public const string COMPLIANCE = "Compliance / KYC issues";
        public const string CUSTOMER_EXIST = "Customer Already Exists";
        public const string DEATH = "Death Case";
        public const string SEIZURES = "Legal Pledges / Seizures";
        public const string MISSING_DOC = "Missing Documentation";
        public const string ACCOUNT_NAME_NOT_MATCH = "Nominated Account Name Does not Match";
        public const string ACCOUNT_NUMBER_NOT_MATCH = "Nominated Account Number Does not Match";
        public const string ONBOARDING_EXPIRED = "Onboarding expired / Dormant Closing";
        public const string IB_CLOSING = "Requested by the Customer / Online IB-Closing";
        public const string SANCTIONS = "Sanctions";
        public const string SUSPICIOUS = "Suspicious Activity";
        public const string TAX_NON_DE = "Tax Residence Non-DE";
        public const string OTHER = "Other / Explanation";
        public const string NotesTerminationReason = "This is a Termination Reason for: ";
    }
}