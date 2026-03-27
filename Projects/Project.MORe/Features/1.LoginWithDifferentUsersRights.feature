Feature: 1.LoginWithDifferentUsersRights

@More_01 @Automated @RecommendedForAutomation
Scenario Outline: User has rights only to view application
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is disabled.
	Examples:
		| user          | application | username          | tenant      |
		#| ViewerUser    | MORe        | ViewerUsername    | Germany     |
		#| ViewerUser    | MORe        | ViewerUsername    | Netherlands |
		| TstViewerUser | MORe        | TstViewerUsername | Germany     |
		| TstViewerUser | MORe        | TstViewerUsername | Netherlands |

@More_02 @Automated @RecommendedForAutomation
Scenario Outline: User has only Inputter rights
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Examples:
		| user            | application | username            | tenant      |
		#| InputterUser    | MORe        | InputterUsername    | Germany     |
		#| InputterUser    | MORe        | InputterUsername    | Netherlands |
		| TstInputterUser | MORe        | TstInputterUsername | Germany     |
		| TstInputterUser | MORe        | TstInputterUsername | Netherlands |

@More_03 @Automated @RecommendedForAutomation
Scenario Outline: User has Authorizer rights
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Examples:
		| user              | application | username              | tenant      |
		#| AuthorizerUser    | MORe        | AuthorizerUsername    | Germany     |
		#| AuthorizerUser    | MORe        | AuthorizerUsername    | Netherlands |
		| TstAuthorizerUser | MORe        | TstAuthorizerUsername | Germany     |
		| TstAuthorizerUser | MORe        | TstAuthorizerUsername | Netherlands |
		
