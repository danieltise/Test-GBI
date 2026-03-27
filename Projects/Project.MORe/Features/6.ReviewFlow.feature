Feature: 6.Review Flow

@More_39 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Single Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Sinlge Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Single Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_40 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Single Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Sinlge Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Single Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_41 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Single Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Sinlge Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Single Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_42 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Main Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Main Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Main Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_43 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Second Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Second Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with Not Applicable Type on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_44 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Main Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Main Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Main Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_45 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Second Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Second Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_46 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Main Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Main Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Main Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_47 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Second Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Second Conjoint Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with Not Applicable Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_48 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Empowered-Child Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_49 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Empowered-Child One Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child One Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_50 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for Empowered-Child Two Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered Two Customer information.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered Two Customer information.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Two Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_51 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Empowered-Child Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_52 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Empowered-Child One Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child One Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_53 @Automated @RecommendedForAutomation
Scenario Outline: Event Driven Review Flow for Empowered-Child Two Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Event Driven Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Two Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_54 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Empowered-Child Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_55 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Empowered-Child One Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child One Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_56 @Automated @RecommendedForAutomation
Scenario Outline: Periodic Review Flow for Empowered-Child Two Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Periodic Review Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered Two Customer information.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I complete and save the Risk Profiling tab on <tenant>.
	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
	When I complete and save the Total Risk Score tab.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Empowered-Child Two Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

@More_57 @Automated @RecommendedForAutomation
Scenario Outline: Administrative Update Review Flow for POA Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the POA Application with AUTHORIZED Status on <tenant>.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I navigate to the <tenant>, On Boarding Screen.
	When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Power of Attorney Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Power of Attorney Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	Then I open the Power of Attorney Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

# @More_58 @Automated @RecommendedForAutomation
# Scenario Outline: Event Driven Review Flow for POA Authorized application
# 	Given the user is on the Login page.
# 	When the user logs in as <user>.
# 	When the user selects and continues with the <tenant> Tenant.
# 	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
# 	Then the Create New Application Button is enabled.
# 	Given I Navigate to Customer Screen.
# 	When I open the POA Application with AUTHORIZED Status on <tenant>.
# 	When I click on Review button, select and save the Event Driven Review Review Type.
# 	When I navigate to the <tenant>, On Boarding Screen.
# 	When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Personal Data tab on <tenant>.
# 	When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
# 	When I open the Identification & Verification tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Identification & Verification tab on <tenant>.
# 	When I open the Tax Information tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
# 	When I navigate to the <tenant>, Client Risk Profiling Screen.
# 	When I complete and save the Risk Profiling tab on <tenant>.
# 	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
# 	When I complete and save the Total Risk Score tab.
# 	# When I navigate to the <tenant>, Documents Screen.
# 	# When I upload a document with the following characteristics on <tenant> Tenant.
# 	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
# 	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
# 	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
# 	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
# 	When I logout from MORe application.
# 	When the user logs in as <authuser>.
# 	When the user selects and continues with the <tenant> Tenant.
# 	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
# 	When I Navigate to Customer Screen.
# 	Then I open the Power of Attorney Customer To Be Authorized Application on <tenant>.
# 	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
# Examples:
# 	| user            | tenant      | username            | authuser          | authusername          |
# 	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
# 	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
# 	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
# 	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |

# @More_59 @Automated @RecommendedForAutomation
# Scenario Outline: Periodic Review Flow for POA Authorized application
# 	Given the user is on the Login page.
# 	When the user logs in as <user>.
# 	When the user selects and continues with the <tenant> Tenant.
# 	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
# 	Then the Create New Application Button is enabled.
# 	Given I Navigate to Customer Screen.
# 	When I open the POA Application with AUTHORIZED Status on <tenant>.
# 	When I click on Review button, select and save the Periodic Review Review Type.
# 	When I navigate to the <tenant>, On Boarding Screen.
# 	When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Personal Data tab on <tenant>.
# 	When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
# 	When I open the Identification & Verification tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit all the fields and save the Identification & Verification tab on <tenant>.
# 	When I open the Tax Information tab and read the Main Power of Attorney Customer information on <tenant>.
# 	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
# 	When I navigate to the <tenant>, Client Risk Profiling Screen.
# 	When I complete and save the Risk Profiling tab on <tenant>.
# 	When I open the Total Risk Score tab and read the Risk Profiling Information on <tenant>.
# 	When I complete and save the Total Risk Score tab.
# 	# When I navigate to the <tenant>, Documents Screen.
# 	# When I upload a document with the following characteristics on <tenant> Tenant.
# 	# 	| DocumentCategory | DocumentType | Status   | DocumentName        | NLDocumentCategory | NLStatus | NLDocumentName      |
# 	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf | Account Opening    | Pending  | PDF Test Sample.pdf |
# 	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
# 	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
# 	When I logout from MORe application.
# 	When the user logs in as <authuser>.
# 	When the user selects and continues with the <tenant> Tenant.
# 	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
# 	When I Navigate to Customer Screen.
# 	Then I open the Power of Attorney Customer To Be Authorized Application on <tenant>.
# 	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
# Examples:
# 	| user            | tenant      | username            | authuser          | authusername          |
# 	#| InputterUser    | Germany     | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
# 	#| InputterUser    | Netherlands | InputterUsername    | AuthorizerUser    | AuthorizerUsername    |
# 	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
# 	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |