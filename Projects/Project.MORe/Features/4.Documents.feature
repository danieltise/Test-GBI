Feature: 4.Documents

@More_21 @Automated @RecommendedForAutomation
Scenario Outline: Upload, edit and download Documents
	 Given the user is on the Login page.
	 When the user logs in as <user>.
	 When the user selects and continues with the <tenant> Tenant.	
	 When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	#When I Navigate to Registration Screen.
	When I open the Single Application on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType         | Status   | DocumentName           | NLDocumentCategory | NLStatus | NLDocumentName         |
		| Account Opening  | Account Opening Form | Received | Excel Test Sample.xlsx | Account Opening    | Valid    | Excel Test Sample.xlsx |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType              |
		| InputterUser    | Germany     | InputterUsername    | Single      | Internetbanking          |
		| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Internet Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          |
		| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening |

@More_22 @Automated @RecommendedForAutomation
Scenario Outline: Upload, edit and download Transactional Documents
	 Given the user is on the Login page.
	 When the user logs in as <user>.
	 When the user selects and continues with the <tenant> Tenant.
	 When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	#When I Navigate to Registration Screen.
	When I open the Single Application on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I navigate to the Transactional Documents tab.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory       | DocumentType   | Status   | DocumentName        |
		| Financial Transactions | Funds Transfer | Received | PDF Test Sample.pdf |	
	When The <tenant>, Transactional document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Transactional uploaded document.	
	When I edit the <tenant>, Transactional document status to Outdated.
	Then I validate the downloaded document on <tenant>.
Examples:
		| user            | tenant  | username            | accountType | productType     |
		| InputterUser    | Germany | InputterUsername    | Single      | Internetbanking |
		| TstInputterUser | Germany | TstInputterUsername | Single      | Internetbanking |

@More_23 @Automated @RecommendedForAutomation
Scenario Outline: Upload, edit and download Multiple Documents
	 Given the user is on the Login page.
	 When the user logs in as <user>.
	 When the user selects and continues with the <tenant> Tenant.
	 When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	#When I Navigate to Registration Screen.
	When I open the Single Application on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType         | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
		| Account Opening  | Account Opening Form | Received | PDF Test Sample.pdf | Account Closing    | Valid    | PDF Test Sample.pdf |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType | Status   | DocumentName           | NLDocumentCategory | NLStatus | NLDocumentName         |
		| Account Opening  | ID Copies    | Received | Excel Test Sample.xlsx | Account Opening    | Pending  | Excel Test Sample.xlsx |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType               | Status | DocumentName          | NLDocumentCategory | NLStatus | NLDocumentName        |
		| Account Opening  | Child Account Opening Form | Send   | Word Test Sample.docx | Change Requests    | Outdated | Word Test Sample.docx |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory     | NLStatus | NLDocumentName      |
		| Account Opening  | DGS Document | Outdated | PNG Test Sample.png | Financial Transactions | Valid    | PNG Test Sample.png |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType           | Status   | DocumentName          | NLDocumentCategory | NLStatus | NLDocumentName        |
		| Account Opening  | Identification Summary | Received | JPEG Test Sample.jpeg | Other Documents    | Pending  | JPEG Test Sample.jpeg |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType            | Status   | DocumentName          | NLDocumentCategory | NLStatus | NLDocumentName        |
		| Account Opening  | Initial Onboarding Data | Received | Word Test Sample.docx | Proxy Documents    | Outdated | Word Test Sample.docx |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType   | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
		| Account Opening  | Signature Card | Received | PNG Test Sample.png | Risk Review        | Pending  | PNG Test Sample.png |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
	When I upload a document with the following characteristics on <tenant> Tenant.
		| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
		| Tax Documents    | NV Form      | Received | PNG Test Sample.png | Tax Documents      | Valid    | PNG Test Sample.png |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I download the recently <tenant>, Due Diligence uploaded document.	
	When I edit the <tenant>, Due Diligence document status to Outdated.
	Then I validate the downloaded document on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType              |
		| InputterUser    | Germany     | InputterUsername    | Single      | Internetbanking          |
		| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Internet Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          |
		| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening |