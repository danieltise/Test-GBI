Feature: 2.Create New Application

@More_04 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Single application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType              |
		#| InputterUser    | Germany     | InputterUsername    | Single      | Internetbanking          |
		#| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Internet Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          |
		| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening |

@More_05 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Single application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType            |
		#| InputterUser    | Germany     | InputterUsername    | Single      | Offline                |
		#| InputterUser    | Netherlands | InputterUsername    | Single      | Gouden Klaver Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Single      | Offline                |
		| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Klaver Rekening |

@More_06 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Conjoint application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType              |
		#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Internetbanking          |
		#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Internet Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Internetbanking          |
		| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Internet Rekening |


@More_07 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Conjoint application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType | productType            |
		#| InputterUser    | Germany     | InputterUsername    | Conjoint    | Offline                |
		#| InputterUser    | Netherlands | InputterUsername    | Conjoint    | Gouden Klaver Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Offline                |
		| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Klaver Rekening |

@More_08 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered One application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType         | productType              |
		#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Internetbanking          |
		#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Internet Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Internetbanking          |
		| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Internet Rekening |

@More_09 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered One application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant      | username            | accountType         | productType            |
		#| InputterUser    | Germany     | InputterUsername    | Empowered-Child_One | Offline                |
		#| InputterUser    | Netherlands | InputterUsername    | Empowered-Child_One | Gouden Klaver Rekening |
		| TstInputterUser | Germany     | TstInputterUsername | Empowered-Child_One | Offline                |
		| TstInputterUser | Netherlands | TstInputterUsername | Empowered-Child_One | Gouden Klaver Rekening |

@More_10 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered Two application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType         | productType     |
		#| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Internetbanking |
		| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Internetbanking |

@More_11 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered Two application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType         | productType |
		#| InputterUser    | Germany | InputterUsername    | Empowered-Child_Two | Offline     |
		| TstInputterUser | Germany | TstInputterUsername | Empowered-Child_Two | Offline     |

@More_12 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType | productType     |
		#| InputterUser    | Germany | InputterUsername    | Empowered   | Internetbanking |
		| TstInputterUser | Germany | TstInputterUsername | Empowered   | Internetbanking |

@More_13 @Automated @RecommendedForAutomation
Scenario Outline: Create a new Empowered application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType | productType |
		#| InputterUser    | Germany | InputterUsername    | Empowered   | Offline     |
		| TstInputterUser | Germany | TstInputterUsername | Empowered   | Offline     |

@More_14 @Automated @RecommendedForAutomation
Scenario Outline: Create a new POA application with IB Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType       | productType     |
		#| InputterUser    | Germany | InputterUsername    | Power of Attorney | Internetbanking |
		| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Internetbanking |
 
@More_15 @Automated @RecommendedForAutomation
Scenario Outline: Create a new POA application with Offline Account Type(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'OPEN' on <tenant>.
Examples:
		| user            | tenant  | username            | accountType       | productType |
		#| InputterUser    | Germany | InputterUsername    | Power of Attorney | Offline     |
		| TstInputterUser | Germany | TstInputterUsername | Power of Attorney | Offline     |


@More_16 @Automated @RecommendedForAutomation
Scenario Outline: Create a new application from Json(happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.	
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I create a new application from Json.
	When The Application from Json is Created and is displayed at the top Application List with 'INITIAL SCREENING' status.
	Then The Application Status from Json change to 'OPEN'.
Examples:
		| user            | username            | tenant  |
		#| InputterUser    | InputterUsername    | Germany |
		| TstInputterUser | TstInputterUsername | Germany |