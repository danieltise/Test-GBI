Feature: 8.Duplicate Onboarding Flow

@More_78 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Single account with existing Data
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Single on <tenant> tenant.
	Given I Navigate to Registration Screen.
	Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
	When I open the Single Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	#[NEW STEP]
	Then the Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Sinlge Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I complete and save the New Created Account Details on <tenant>.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customers on <tenant>.
	Then I open the Single Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user         | tenant      | username         | accountType | productType              | authuser       | authusername       |
	# | InputterUser | Germany     | InputterUsername | Single      | Internetbanking          | AuthorizerUser | AuthorizerUsername |
	# | InputterUser | Germany     | InputterUsername | Single      | Offline                  | AuthorizerUser | AuthorizerUsername |
	# | InputterUser | Netherlands | InputterUsername | Single      | Gouden Internet Rekening | AuthorizerUser | AuthorizerUsername |
	# | InputterUser | Netherlands | InputterUsername | Single      | Gouden Klaver Rekening   | AuthorizerUser | AuthorizerUsername |
	| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Germany     | TstInputterUsername | Single      | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_79 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Conjoint account (happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Main Conjoint on <tenant> tenant.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Second Conjoint on <tenant> tenant.
	Given I Navigate to Registration Screen.
	Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
	When I open the Main Conjoint Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	#[NEW STEP]
	Then the Main Conjoint Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I complete and save the New Created Account Details on <tenant>.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	Given I Navigate to Registration Screen.
	When I open the Second Conjoint Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	#[NEW STEP]
	Then the Second Conjoint Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with Not Applicable Type on <tenant>.
	When I navigate to the <tenant>, Documents Screen.
	When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customers on <tenant>.
	Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Main Conjoint Account.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | accountType | productType              | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Offline                  | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_26 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Empowered-Child One account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered One on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
When I open the Empowered-Child Application on <tenant>.
When I navigate to the <tenant>, On Boarding Screen.
When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I open the Tax Information tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child One Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered One Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I open the Tax Information tab and read the Empowered One Customer information on <tenant>.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered-Child One Application sent to Authorization on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType         | productType              | authuser          | authusername          |
#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Offline                  | AuthorizerUser    | AuthorizerUsername    |
#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_27 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Empowered-Child Two account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered One II on <tenant> tenant.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered Two on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
When I open the Empowered-Child II Application on <tenant>.
When I navigate to the <tenant>, On Boarding Screen.
When I open the Personal Data tab and read the Main Empowered-Child II Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I open the Tax Information tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child One II Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered One II Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered One II Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered One II Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered One II Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I open the Tax Information tab and read the Empowered One II Customer information on <tenant>.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child Two Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered Two Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered Two Customer information.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered Two Customer information.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered Two Customer information.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I open the Tax Information tab and read the Empowered Two Customer information.
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered-Child Two Application sent to Authorization on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child One II Account.
When I navigate to the <tenant>, Account Maintenance Screen. 
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child II Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType         | productType     | authuser          | authusername          |
#	| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Offline         | TstAuthorizerUser | TstAuthorizerUsername |

@More_28 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Single with POA account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Single on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Main Single Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Main Single Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To POA Account.
When I navigate to the <tenant>, On Boarding Screen.
When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the POA Application sent to Authorization on <tenant>.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Navigate To Main Single Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType     | productType              | authuser          | authusername          |
#	| InputterUser    | Netherlands | InputterUsername    | Single with POA | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Single with POA | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single with POA | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single with POA | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_29 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Empowered account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Empowered on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Empowered Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Empowered Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I complete and save the Risk Profiling tab on <tenant>.
When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
When I complete and save the Total Risk Score tab.
When I navigate to the <tenant>, Documents Screen.
When I upload a document with the following characteristics on <tenant> Tenant.
#		| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
#		| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered Application sent to Authorization on <tenant>.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType | productType     | authuser          | authusername          |
#| InputterUser    | Germany | InputterUsername    | Empowered   | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#| InputterUser    | Germany | InputterUsername    | Empowered   | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered   | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered   | Offline         | TstAuthorizerUser | TstAuthorizerUsername |

@More_30 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for POA account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Power of Attorney on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the POA Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the POA Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Documents Screen.
When I upload a document with the following characteristics on <tenant> Tenant.
#		| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
#		| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the POA Application sent to Authorization on <tenant>.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType       | productType     | authuser          | authusername          |
#| InputterUser    | Germany | InputterUsername    | Power of Attorney | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#| InputterUser    | Germany | InputterUsername    | Power of Attorney | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Offline         | TstAuthorizerUser | TstAuthorizerUsername |


MANDATORY FIELDS

@More_31 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Single account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Single on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Single Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Single Application sent to Authorization on <tenant>.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType | productType              | authuser          | authusername          |
#	| InputterUser    | Germany     | InputterUsername    | Single      | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany     | InputterUsername    | Single      | Offline                  | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany     | TstInputterUsername | Single      | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_32 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Conjoint account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Conjoint on <tenant> tenant.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Second Conjoint on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Main Conjoint Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Main Conjoint Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Conjoint Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Second Conjoint Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Second Conjoint Application sent to Authorization on <tenant>.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Navigate To Main Conjoint Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType | productType              | authuser          | authusername          |
#	| InputterUser    | Germany     | InputterUsername    | Conjoint    | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany     | InputterUsername    | Conjoint    | Offline                  | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_33 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Empowered One account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered One on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
When I open the Empowered-Child Application on <tenant>.
When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the mandatory fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child One Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered One Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered-Child Application sent to Authorization on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child One Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType         | productType              | authuser          | authusername          |
#	| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Offline                  | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Offline                  | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_34 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Empowered Two account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered One II on <tenant> tenant.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Empowered Two on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
When I open the Empowered-Child II Application on <tenant>.
When I open the Personal Data tab and read the Main Empowered-Child II Customer information on <tenant>.
When I edit the mandatory fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child One II Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered One II Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered One II Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To Empowered-Child Two Account.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered Two Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Empowered Two Customer information.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Empowered Two Customer information.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Empowered Two Customer information.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered-Child Two Application sent to Authorization on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child One Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I Navigate To Empowered-Child II Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType         | productType     | authuser          | authusername          |
#	| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Offline         | TstAuthorizerUser | TstAuthorizerUsername |

@More_35 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Single With POA account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Single on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Main Single Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Main Single Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete and save the <tenant> Account Details.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I Navigate To POA Account.
When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit the mandatory fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Power of Attorney Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the POA Application sent to Authorization on <tenant>.
When I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
When I navigate to the <tenant>, Account Maintenance Screen.
When I Navigate To Main Single Account.
When I navigate to the <tenant>, Account Maintenance Screen.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant      | username            | accountType     | productType              | authuser          | authusername          |
#	| InputterUser    | Netherlands | InputterUsername    | Single with POA | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Netherlands | InputterUsername    | Single with POA | Gouden Klaver Rekening   | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single with POA | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Netherlands | TstInputterUsername | Single with POA | Gouden Klaver Rekening   | TstAuthorizerUser | TstAuthorizerUsername |

@More_36 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for Empowered account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Empowered on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the Empowered Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the Empowered Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Empowered Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Empowered Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I select the Questions Response and save the Risk Profiling tab on <tenant>.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the Empowered Application sent to Authorization on <tenant>.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType | productType     | authuser          | authusername          |
#	| InputterUser    | Germany | InputterUsername    | Empowered   | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany | InputterUsername    | Empowered   | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered   | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Empowered   | Offline         | TstAuthorizerUser | TstAuthorizerUsername |

@More_37 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow with Mandatory Fields for POA account application with IB Account Type (happy flow)
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
#[ADDED]
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Power of Attorney on <tenant> tenant.
#[ADDED]
Given I Navigate to Registration Screen.
#[ADDED]
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
#[ADDED]
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
#[ADDED]
When I open the POA Application with Duplicate Hit Status on <tenant>.
#[ADDED]
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
#[NEW STEP]
Then the POA Duplicate Application Status changed to 'TERMINATED' with 'Customer Already Exists' reason on <tenant>.
When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
#[ADDED]
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I open the Identification & Verification tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
When I logout from MORe application.
When the user logs in as <authuser>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
When I Navigate to Registration Screen.
When I open the POA Application sent to Authorization on <tenant>.
Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
#	| user            | tenant  | username            | accountType       | productType     | authuser          | authusername          |
#	| InputterUser    | Germany | InputterUsername    | Power of Attorney | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
#	| InputterUser    | Germany | InputterUsername    | Power of Attorney | Offline         | AuthorizerUser    | AuthorizerUsername    |
#	| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |
#	| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Offline         | TstAuthorizerUser | TstAuthorizerUsername |

@More_38 @Automated @RecommendedForAutomation
Scenario Outline: Onboarding Flow from Json file (Robot Flow).
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
Given I create a new application from Json.
When The Application from Json is Created and is displayed at the top Application List with 'INITIAL SCREENING' status.
When The Application Status from Json change to 'OPEN'.
When I open the Json Application on <tenant>.
When I navigate to the <tenant>, Client Identification Screen.
When I open the Personal Data tab and read the Json Customer information.
When I edit the fields from Json and save the Personal Data tab.
When I open the Address / Contact Data tab and read the Json Customer information.
When I edit the fields from Json and save the Address / Contact Data tab.
When I navigate to the <tenant>, Documents Screen.
When I upload a document with the following characteristics on <tenant> Tenant.
#		| Document Category | Document Type        | Status   | Document Name |
#		| Account Opening   | Account Opening Form | Received | RobotPDF.pdf  |
When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
When I navigate to the <tenant>, Account Maintenance Screen.
When I complete from Json and save the Account Details.	
Examples:
#		| user            | username            | tenant  |
#| InputterUser    | InputterUsername    | Germany |
#		| TstInputterUser | TstInputterUsername | Germany |
