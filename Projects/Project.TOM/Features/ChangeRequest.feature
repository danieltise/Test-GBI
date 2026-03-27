Feature: Testing the change request

@TOM_1610 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users can change customer details for an order from today
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
    When I open the order from the Today's Requests
    And the "<user>" order's details are displayed
    And I REVERSE the order
	Then I change the "<customer>", "<portofolio>" and "<customer rate>"
	And I fill the remark field
	And I Rebook the order
	Then the new "<user>" order is displayed in the Today's Requests correctly with the status "<status text>"
	And the "<user>" order is displayed in the Today's Requests correctly with the status "REVERSED" 
	 
    Examples:
    | user    | status    | customer                             | portofolio | customer rate | status text |
    | GMSuser | Executed  | SAM CORPORATE CUSTOMER FROM GMS      | 1          | 1.19          | ERROR       |
    | CMuser  | Executed  | SAM CORPORATE CUSTOMER FROM CM       | 2          | 2             | ERROR       |
    | TF1user | Executed  | SAM CORPORATE CUSTOMER FROM TF ONE   | 2          | 2             | ERROR       |
    | TF2user | Executed  | SAM CUSTOMER FROM TF TWO             | 2          | 2             | ERROR       |
    | TF3user | Executed  | SAM CORPORATE CUSTOMER FROM TF THREE | 2          | 2             | ERROR       |

@TOM_1611 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users can change trade details for an order from today
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
    When I open the order from the Today's Requests
    And the "<user>" order's details are displayed
    And I REVERSE the order
	Then I change in the order details with
	| currency | action | amount | type | date |
	| AUTTST   | Sell   | 150    | TST  | T+1  |
	And I fill the remark field
	And I Rebook the order
	Then the new "<user>" order is displayed in the Today's Requests correctly with the status "PENDING"
	And the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING" 
	 
    Examples:
    | user    | status   | customer                             |
    | GMSuser | Executed | NEW SAM CORPORATE CUSTOMER FROM GMS  |
    | CMuser  | Executed | SAM CORPORATE CUSTOMER FROM CM       |
    | TF1user | Executed | SAM CORPORATE CUSTOMER FROM TF ONE   |
    | TF2user | Executed | SAM CUSTOMER FROM TF TWO             |
    | TF3user | Executed | SAM CORPORATE CUSTOMER FROM TF THREE |


@TOM_1612 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users cannot change an order without filling in a remark
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
    When I open the order from the Today's Requests
    And the "<user>" order's details are displayed
    And I REVERSE the order
	Then I change the "<customer>", "<portofolio>" and "<customer rate>"
	And a mandatory remark field will be opened
	And I do not fill the remark field
	Then I am not able to press the Rebook button
	 
    Examples:
	| user    | status   | customer                             | portofolio | customer rate |
	| GMSuser | Executed | NEW SAM CORPORATE CUSTOMER FROM GMS  | 2          | 2             |
	| CMuser  | Executed | SAM CORPORATE CUSTOMER FROM CM       | 2          | 2             |
	| TF1user | Executed | SAM CORPORATE CUSTOMER FROM TF ONE   | 2          | 2             |
	| TF2user | Executed | SAM CUSTOMER FROM TF TWO             | 2          | 2             |
	| TF3user | Executed | SAM CORPORATE CUSTOMER FROM TF THREE | 2          | 2             |
		

@TOM_1702 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: FO user cancels the Rebook warning message 
    Given I have an executed "<user>" order with "<status>" status, in Today's Requests
    And the user logs into the TOM application as a "<user>"
    When I open the order from the Today's Requests
    And the "<user>" order's details are displayed
    And I REVERSE the order
	Then I change the "<customer>", "<portofolio>" and "<customer rate>"
	And I fill the remark field
	And I press the Rebook button
	And I cancel the popup with warning message 'The transaction will be reversed and a new booking will be performed. Are you sure to rebook the transaction?'
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "<status text>"
	 
    Examples:
    | user    | status   | customer                             | portofolio | customer rate | status text |
    | GMSuser | Executed | NEW SAM CORPORATE CUSTOMER FROM GMS  | 2          | 2             | EXECUTED    |
    | CMuser  | Executed | SAM CORPORATE CUSTOMER FROM CM       | 2          | 2             | EXECUTED    |
    | TF1user | Executed | SAM CORPORATE CUSTOMER FROM TF ONE   | 2          | 2             | EXECUTED    |
    | TF2user | Executed | SAM CUSTOMER FROM TF TWO             | 2          | 2             | EXECUTED    |
    | TF3user | Executed | SAM CORPORATE CUSTOMER FROM TF THREE | 2          | 2             | EXECUTED    |


@TOM_1617 @TOM_1609 @Automated @RecommendedForAutomation
Scenario Outline: TR user can open a Changed order
    Given I have a changed "<user>" order with "Executed" status
	And the user logs into the TOM application as a "TRuser"
	When I open the "<user>" Changed order from the Requests tab
	Then the order details, dealer rate, "<user>" remark, TRuser remark and deal date are displayed for both orders

	Examples:
    | user    | 
    | GMSuser | 
    | CMuser  | 
    | TF1user | 
    | TF2user | 
    | TF3user |


@TOM_1623 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: TR user responds with No Quote for a change request
    Given I have a changed "<user>" order with "<status>" status 
	And the user logs into the TOM application as a "TRuser"
	When I open the "<user>" Changed order from the Requests tab
	Then I press the No Quote button for "<user>"
	And the "<user>" order is displayed in the Today's Requests correctly with the status "<status text>" 
	And the new "<user>" order is displayed in the Today's Requests correctly with the status "NO QUOTE"

	Examples:
	| user    | status   | status text |
	| GMSuser | Executed | EXECUTED    |
	| CMuser  | Executed | EXECUTED    |
	| TF1user | Executed | EXECUTED    |
	| TF2user | Executed | EXECUTED    |
	| TF3user | Executed | EXECUTED    |

@TOM_1624 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation
Scenario Outline: Order’s details contain FO and TR user's remarks for Change
    Given I have a changed "<user>" order with "<status>" status 
	And the user logs into the TOM application as a "TRuser"
	When I open the "<user>" Changed order from the Requests tab
	And I will quote the change request
	Then I accept the quoted changed order for "<user>"
	And I open the order's details from the History page
	And the order’s details contain the "<user>" and TR users’ remarks, the reverse date and time and the user name for changed
		
	Examples:
	| user    | status    |
    | GMSuser | Error     | 
    | CMuser  | Executed  | 
    | TF1user | Executed  | 
    | TF2user | Executed  | 
    | TF3user | Executed  | 

@TOM_1704 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users cannot rebook a transaction in PENDING status
    Given I have a changed "<user>" order with "<status>" status 
    And the user logs into the TOM application as a "<user>"
	When I open the changed order from Today's Request
	Then I cannot Rebook the order
	When I open the initial order from Today's Request
	Then I cannot Rebook the order
		
	Examples:
	| user    | status    | 
    | GMSuser | Executed  | 
    | CMuser  | Executed  | 
    | TF1user | Executed  | 
    | TF2user | Executed  | 
    | TF3user | Executed  |

@TOM_3034 @TOM_1609 @TOM_2597 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user books the accepted change request
    Given I have a changed "<user>" order with "<status>" status 
	And the user logs into the TOM application as a "TRuser"
	When I open the "<user>" Changed order from the Requests tab
	And I will quote the change request
	Then I accept the quoted changed order for "<user>"
	Then the new "<user>" order is displayed in the Today's Requests correctly with the status "EXECUTED"
	And the "<user>" order is displayed in the Today's Requests correctly with the status "REVERSED" 
	When I fill in booking details for the change request
        | portofolio | rate  |
        | 1          | 1.18  |
    And I book the quoted rate
	Then the new "<user>" order is displayed in the Today's Requests correctly with the status "<expected status>" 

		
	Examples:       
	| user    | status    | expected status |
	| GMSuser | Executed  | Error           |
	| CMuser  | Executed  | Error           |
	| TF1user | Executed  | Error           |
	| TF2user | Executed  | Error           |
	| TF3user | Executed  | Error           |