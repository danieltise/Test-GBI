Feature: 3.Edit New Application

@More_17 @Automated @RecommendedForAutomation
Scenario Outline: Edit a new Single account application with OPEN Status and send it to Authorization.
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Single Application on <tenant>.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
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
Examples:
	| user            | tenant      | username            | accountType | productType              |
	#| InputterUser    | Germany     | InputterUsername    | Single      | Internetbanking          |
	#| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Internet Rekening |
	#| InputterUser    | Germany     | InputterUsername    | Single      | Offline                  |
	#| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Klaver Rekening   |
	| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          |
	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening |
	| TstInputterUser | Germany     | TstInputterUsername | Single      | Offline                  |
	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Klaver Rekening   |

@More_18 @Automated @RecommendedForAutomation
Scenario Outline: Edit a new Conjoint account application with OPEN Status and send it to Authorization.
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
	When I open the Main Conjoint Application on <tenant>.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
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
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
	When I select the Questions Response and save the Risk Profiling tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
Examples:
	| user            | tenant      | username            | accountType | productType              |
	#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Internetbanking          |
	#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Internet Rekening |
	#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Offline                  |
	#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Klaver Rekening   |
	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Internetbanking          |
	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Internet Rekening |
	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Offline                  |
	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Klaver Rekening   |

@More_19 @Automated @RecommendedForAutomation
Scenario Outline: Edit a new Empowered One account application with OPEN Status and send it to Authorization.
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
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
	When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered One Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
	When I select the Questions Response and save the Risk Profiling tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
Examples:
	| user            | tenant      | username            | accountType         | productType              |
	#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Internetbanking          |
	#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Internet Rekening |
	#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Offline                  |
	#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Klaver Rekening   |
	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Internetbanking          |
	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Internet Rekening |
	| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Offline                  |
	| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Klaver Rekening   |

@More_20 @Automated @RecommendedForAutomation
Scenario Outline: Edit a new Empowered Two account application with OPEN Status and send it to Authorization.
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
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
	When I open the Personal Data tab and read the Empowered One II Customer information on <tenant>.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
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
	When I open the Personal Data tab and read the Empowered Two Customer information.
	When I edit the mandatory fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Empowered Two Customer information.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Empowered Two Customer information.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I navigate to the <tenant>, Client Risk Profiling Screen.
	When I open the Risk Profiling tab and read the Client Risk Profiling Questions on <tenant>.
	When I select the Questions Response and save the Risk Profiling tab on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
Examples:
	| user            | tenant  | username            | accountType         | productType     |
	#| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Internetbanking |
	#| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Offline         |
	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Internetbanking |
	| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Offline         |