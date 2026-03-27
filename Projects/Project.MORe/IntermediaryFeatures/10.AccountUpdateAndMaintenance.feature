Feature: 10.Account Update And Maintenance

@More_94 @Automated @RecommendedForAutomation
Scenario Outline: View account details for authorized Single application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	Then the account details page displays correctly on <tenant>.
	#[NEW STEP]
	Then the general information section is populated on <tenant>.
	#[NEW STEP]
	Then the transactions section is populated on <tenant>.
	#[NEW STEP]
	Then the connected term deposits section is populated on <tenant>.
Examples:
	| user            | tenant      | username            |
	| TstInputterUser | Germany     | TstInputterUsername |
	| TstInputterUser | Netherlands | TstInputterUsername |


@More_95 @Automated @RecommendedForAutomation
Scenario Outline: Update account basic information with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account information is updated in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_96 @Automated @RecommendedForAutomation
Scenario Outline: Update account information rejected by authorizer reverts changes
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I reject the account changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account information is reverted to original values on <tenant>.
	#[NEW STEP]
	Then no changes are sent to T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_97 @Automated @RecommendedForAutomation
Scenario Outline: Cancel account update before authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	#[NEW STEP]
	When I click Cancel button to cancel the pending account changes on <tenant>.
	#[NEW STEP]
	Then the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account information is reverted to original values on <tenant>.
Examples:
	| user            | tenant      | username            |
	| TstInputterUser | Germany     | TstInputterUsername |
	| TstInputterUser | Netherlands | TstInputterUsername |


@More_98 @Automated @RecommendedForAutomation
Scenario Outline: Save account update as draft without sending for authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	Then the account changes are saved as draft on <tenant>.
	#[NEW STEP]
	Then the account edit form remains open for further editing on <tenant>.
Examples:
	| user            | tenant      | username            |
	| TstInputterUser | Germany     | TstInputterUsername |
	| TstInputterUser | Netherlands | TstInputterUsername |


@More_99 @Automated @RecommendedForAutomation
Scenario Outline: Block account with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Block Account button on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account block and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account is blocked in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_100 @Automated @RecommendedForAutomation
Scenario Outline: Unblock account with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select a blocked account from the account list on <tenant>.
	#[NEW STEP]
	When I click Unblock Account button on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account unblock and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account blocking is removed in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_101 @Automated @RecommendedForAutomation
Scenario Outline: Rejected account block authorization cancels blocking
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Block Account button on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I reject the account block and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account remains unblocked on <tenant>.
	#[NEW STEP]
	Then no block is sent to T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_102 @Automated @RecommendedForAutomation
Scenario Outline: Update nominated account with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update nominated account on <tenant>.
	#[NEW STEP]
	When I enter new nominated account details on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the nominated account changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the nominated account is updated in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_103 @Automated @RecommendedForAutomation
Scenario Outline: Remove nominated account with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update nominated account on <tenant>.
	#[NEW STEP]
	When I remove the nominated account on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the nominated account removal and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the nominated account is removed in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_104 @Automated @RecommendedForAutomation
Scenario Outline: Add posting restriction with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update posting restrictions on <tenant>.
	#[NEW STEP]
	When I add a posting restriction on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the posting restriction changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the posting restriction is applied in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_105 @Automated @RecommendedForAutomation
Scenario Outline: Remove posting restriction with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account with posting restriction from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update posting restrictions on <tenant>.
	#[NEW STEP]
	When I remove the posting restriction on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the posting restriction removal and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the posting restriction is removed in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_106 @Automated @RecommendedForAutomation
Scenario Outline: Rejected posting restriction change reverts to original
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update posting restrictions on <tenant>.
	#[NEW STEP]
	When I add a posting restriction on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I reject the posting restriction changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the original posting restriction is restored on <tenant>.
	#[NEW STEP]
	Then no changes are sent to T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_107 @Automated @RecommendedForAutomation
Scenario Outline: Change account type with dual authorization
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account type on <tenant>.
	#[NEW STEP]
	When I select new account type on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account type change and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account type is updated in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_108 @Automated @RecommendedForAutomation
Scenario Outline: Rejected account type change reverts to original type
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account type on <tenant>.
	#[NEW STEP]
	When I select new account type on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I reject the account type change and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the account type is reverted to original type on <tenant>.
	#[NEW STEP]
	Then no changes are sent to T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_109 @Automated @RecommendedForAutomation
Scenario Outline: Update account relations by adding Power of Attorney
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account relations on <tenant>.
	#[NEW STEP]
	When I add a Power of Attorney to account relations on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account relations changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the Power of Attorney is added to account in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_110 @Automated @RecommendedForAutomation
Scenario Outline: Update account relations by removing Power of Attorney
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account with Power of Attorney from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account relations on <tenant>.
	#[NEW STEP]
	When I remove the Power of Attorney from account relations on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account relations removal and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	Then the Power of Attorney is removed from account in T24 on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_111 @Automated @RecommendedForAutomation
Scenario Outline: Verify audit trail records all account changes
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	When I authorize the account changes and the Account Status changed to 'AUTHORIZED' on <tenant>.
	#[NEW STEP]
	When I navigate to the audit trail screen on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the change type on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the original values on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the new values on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the initiator user ID on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the authorizer user ID on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the change date and time on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the status transitions on <tenant>.
	#[NEW STEP]
	Then the audit trail displays the T24 integration status on <tenant>.
Examples:
	| user            | tenant      | username            | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |


@More_112 @Automated @RecommendedForAutomation
Scenario Outline: Verify unauthorized user cannot authorize account changes
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I select an account from the account list on <tenant>.
	#[NEW STEP]
	When I click Edit button to update account information on <tenant>.
	#[NEW STEP]
	When I edit the account basic information fields on <tenant>.
	#[NEW STEP]
	When I click Save button and the Account Status changed to 'TO BE UPDATED' on <tenant>.
	#[NEW STEP]
	When I send the account changes to Authorization and the Account Status changed to 'TO BE AUTHORIZED' on <tenant>.
	When I logout from MORe application.
	When the user logs in as <vieweruser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <viewerusername>.
	When I Navigate to Customer Screen.
	When I open the Single Application with AUTHORIZED Status on <tenant>.
	#[NEW STEP]
	When I navigate to the <tenant>, Accounts Screen.
	#[NEW STEP]
	When I open the account authorization task on <tenant>.
	#[NEW STEP]
	Then the authorization button is disabled on <tenant>.
	#[NEW STEP]
	Then access denied error is displayed when attempting to authorize on <tenant>.
	#[NEW STEP]
	Then the Account Status remains 'TO BE AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | vieweruser     | viewerusername     |
	| TstInputterUser | Germany     | TstInputterUsername | TstViewerUser  | TstViewerUsername  |
	| TstInputterUser | Netherlands | TstInputterUsername | TstViewerUser  | TstViewerUsername  |
