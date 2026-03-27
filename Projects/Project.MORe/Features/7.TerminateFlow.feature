Feature: 7.Terminate Flow

#TERMINATION
@More_60 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for a Single Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Single Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Suspicious Activity Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Single Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Single      | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | Single      | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Single | Internetbanking        | TstAuthorizerUser | TstAuthorizerUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | Single | Gouden Klaver Rekening | TstAuthorizerUser | TstAuthorizerUsername |

@More_61 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for a Main Conjoint Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Second Conjoint Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Main Conjoint Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Compliance / KYC Issues Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Main Conjoint Prospect Application with To Be Terminated Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Conjoint    | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | Conjoint    | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Conjoint | Internetbanking        | TstAuthorizerUser | TstAuthorizerUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | Conjoint | Gouden Klaver Rekening | TstAuthorizerUser | TstAuthorizerUsername |

@More_62 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for a Second Conjoint Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Main Conjoint Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Conjoint Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Sanctions Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Second Conjoint Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Conjoint    | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | Conjoint    | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Conjoint | Internetbanking        | TstAuthorizerUser | TstAuthorizerUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | Conjoint | Gouden Klaver Rekening | TstAuthorizerUser | TstAuthorizerUsername |

@More_63 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for an Empowered-Child Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Empowered-Child One Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Empowered-Child Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Sanctions Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Empowered-Child Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType         | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Empowered-Child_One | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | Empowered-Child_One | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Empowered-Child_One | Internetbanking        | TstAuthorizerUser | TstAuthorizerUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | Empowered-Child_One | Gouden Klaver Rekening | TstAuthorizerUser | TstAuthorizerUsername |

@More_64 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for an Empowered-Child One Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Empowered-Child Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Empowered-Child One Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Death Case Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Empowered-Child One Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType         | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Empowered-Child_One | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | Empowered-Child_One | Gouden Internet Rekening | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Empowered-Child_One | Internetbanking        | TstAuthorizerUser | TstAuthorizerUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | Empowered-Child_One | Gouden Klaver Rekening | TstAuthorizerUser | TstAuthorizerUsername |

@More_65 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for an Empowered-Child Two Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Empowered-Child II Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Empowered-Child Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Empowered-Child One II Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Empowered-Child Two Account.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Empowered Two Customer information.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Suspicious Activity Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Empowered-Child Two Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant  | accountType         | productType     | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany | Empowered-Child_Two | Internetbanking | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany | Empowered-Child_Two | Internetbanking | TstAuthorizerUser | TstAuthorizerUsername |

@More_66 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for a POA Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the POA Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Power of Attorney Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Missing Documentation Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the POA Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType       | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Power of Attorney | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Power of Attorney | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |

@More_67 @Automated @RecommendedForAutomation
Scenario Outline: Terminate flow for an Empowered Prospect application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Empowered Application on <tenant>.
	When I navigate to the <tenant>, Client Identification Screen.
	When I open the Address / Contact Data tab and read the Main Empowered Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I Terminate the application with the Nominated Account Name Does not Match Termination/Offboarding Reason.
	When The Application Status changed to TO BE TERMINATED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Registration Screen.
	When I open the Empowered Prospect Application with To Be Terminated Status on <tenant>.
	Then I Approve the Termination and the Application Status changed to TERMINATED.

	Examples:
		| user            | username            | tenant      | accountType | productType              | authuser          | authusername          |
		#| InputterUser    | InputterUsername    | Germany     | Empowered   | Internetbanking          | AuthorizerUser    | AuthorizerUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | Empowered   | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |

#OFFBOARDING
@More_68 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Single Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Nominated Account Number Does not Match Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_69 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Main Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Main Conjoint Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Main Conjoint Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Onboarding Expired / Dormant Closing Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Main Conjoint Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_70 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Second Conjoint Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Second Conjoint Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Second Conjoint Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Requested by the Customer / Online IB-Closing Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Second Conjoint Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_71 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Empowered Child Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Compliance / KYC Issues Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_72 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Empowered One Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Compliance / KYC Issues Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child One Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_73 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Empowered Two Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Compliance / KYC Issues Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered-Child Two Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_74 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for POA Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the POA Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Compliance / KYC Issues Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the POA Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_75 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Empowered Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Empowered Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Compliance / KYC Issues Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Empowered Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Germany     | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Germany     | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_76 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for Single in Single with POA Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Nominated Account Number Does not Match Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |

@More_77 @Automated @RecommendedForAutomation
Scenario Outline: Offboarded Flow for POA in Single with POA Authorized application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Given I Navigate to Customer Screen.
	When I open the POA Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Close the Account on <tenant> with the 90 - AUTOMATIC CLOSING (REQUES... Posting Restriction.
	When I logout from MORe application.
	When the user logs in as <adminuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <adminusername>.
	When I Navigate to Customer Screen.
	When I open the POA Application with AUTHORIZED Status on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Authorize the Account Closure on <tenant>.
	When I navigate to the <tenant>, Exit Screen.
	When I Complete and Save the Exit Screen with the Nominated Account Number Does not Match Reason and Right to be Forgotten is required GDPR Remark.
	When The Application Status changed to TO BE OFFBOARDED.
	When I send the application to Authorization and the Application Status changed to EXIT TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the POA Application with Exit Status on <tenant>.
	Then I Authorize the Termination and the Application Status changed to OFFBOARDED.

	Examples:
		| user            | username            | tenant      | authuser          | authusername          | adminuser    | adminusername    |
		#| InputterUser    | InputterUsername    | Netherlands | AuthorizerUser    | AuthorizerUsername    | AdminUser    | AdminUsername    |
		| TstInputterUser | TstInputterUsername | Netherlands | TstAuthorizerUser | TstAuthorizerUsername | TstAdminUser | TstAdminUsername |