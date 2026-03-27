Feature: Testing the reverse request

@TOM_1518 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users can request a reverse for an order executed today
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
	When I open the order from the Today's Requests
	And the "<user>" order's details are displayed
	And I REVERSE the order
	Then a mandatory remark field will be opened
	And I fill the remark field
	And I REVERSE the order
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING"
	 
	Examples:
	| user      | status    |
	| GMSuser   | Executed  |
	| CMuser    | Executed  |
	| TF1user   | Executed  |
	| TF2user   | Executed  |
	| TF3user   | Executed  |

@TOM_1519 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users cannot request a reverse for an order without filling in a remark
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
    When I open the order from the Today's Requests
    And the "<user>" order's details are displayed
    And I REVERSE the order
    Then a mandatory remark field will be opened
	And I do not fill the remark field
	Then I am not able to request the reverse
	 
    Examples:
	| user      | status    |
    | GMSuser   | Executed  |
    | CMuser    | Executed  |
    | TF1user   | Executed  |
    | TF2user   | Executed  |
    | TF3user   | Executed  |

@TOM_1523 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: TR user can open a Reversal order
    Given I have a reversed "<user>" order
	And the user logs into the TOM application as a "TRuser"
	When I open the "<user>" Reversal order from the Requests tab
	Then the order details, dealer rate, "<user>" remark, TRuser remark and deal date are displayed

	Examples:
    | user      |
    | GMSuser   |
    | CMuser    |
    | TF1user   |
    | TF2user   |
    | TF3user   |

@TOM_1524 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR accepts the reversal request for an order with status Override/On hold
    Given I have a reversed "<user>" order with "<status>" status
	And the user logs into the TOM application as a "TRuser"
    When I open the "<user>" Reversal order from the Requests tab
	Then the order details, dealer rate, "<user>" remark, TRuser remark and deal date are displayed
	Then an optional remark field will be opened
	And "<action>" the remark field
	And I accept the reverse request
	And the "<user>" order’s status is updated as "REVERSED"
	And the order's ID is removed from History for "<status>" status

	Examples:
	| user     | status   | action      |
	| GMSuser  | Error    | fill        |
	| CMuser   | Executed | fill        |
	| TF1user  | Executed | do not fill |
	| TF2user  | Executed | fill        |
	| TF3user  | Executed | do not fill |

@TOM_1528 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user rejects the reversal request
	Given I have a reversed "<user>" order with "<status>" status
	And the user logs into the TOM application as a "TRuser"
    When I open the "<user>" Reversal order from the Requests tab
    Then the order details, dealer rate, "<user>" remark, TRuser remark and deal date are displayed
	Then an optional remark field will be opened
    And "<action>" the remark field
	And I reject the reverse request
	Then the "<user>" order’s status remains "<status>"

	Examples:
	| user     | status   | action      |
    | GMSuser  | Executed | fill        |
    | CMuser   | Executed | fill        |
    | TF1user  | Executed | do not fill |
    | TF2user  | Executed | fill        |
    | TF3user  | Executed | do not fill |   


@TOM_1522 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: FO user cancels the Reverse warning message
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
	When I open the order from the Today's Requests
	And the "<user>" order's details are displayed
	And I press the Reverse button
	Then a mandatory remark field will be opened
	And I fill the remark field
	And I press the Reverse button
	And I cancel the popup with warning message 'The transaction will be reversed and there will not be a new booking. Are you sure to reverse the transaction?'
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "<status text>"
	 
	Examples:
	| user    | status    | status text |
	| GMSuser | Executed  | EXECUTED    |
	| CMuser  | Executed  | EXECUTED    |
	| TF1user | Executed  | EXECUTED    |
	| TF2user | Executed  | EXECUTED    |
	| TF3user | Executed  | EXECUTED    |


@TOM_1529 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: Order's details contain FO and TR user's remarks for reverse
    Given I have a reversed "<user>" order with "<status>" status
	And the user logs into the TOM application as a "TRuser"
    When I open the "<user>" Reversal order from the Requests tab
	Then the order details, dealer rate, "<user>" remark, TRuser remark and deal date are displayed
	Then an optional remark field will be opened
	And "<action>" the remark field
	And I accept the reverse request
	And the "<user>" order’s status is updated as "REVERSED"
	And I open the order's details from the History page
	And the order’s details contain the "<user>" and TR users’ remarks, the reverse date and time and the user name for reversal

	Examples:
	| user    | status    | action |
	| GMSuser | Executed  | fill   |
	| CMuser  | Executed  | fill   |
	| TF1user | Executed  | fill   |
	| TF2user | Executed  | fill   |
	| TF3user | Executed  | fill   |
	    
#Ignored until T24 customer data is updated for successful Booking
@ignore @TOM_1530 @TOM_1517 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: Users cannot approve overrides for an order in PENDING status
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
	When I open the order from the Today's Requests
	And the "<user>" order's details are displayed
	And I REVERSE the order
	Then a mandatory remark field will be opened
	And I fill the remark field
	And I REVERSE the order
	And I open the order from the Inbox page
	And I approve the override
	And The order remains in "PENDING" status
		
	Examples:
	| user    | status    |
	| TF1user | Overrides |