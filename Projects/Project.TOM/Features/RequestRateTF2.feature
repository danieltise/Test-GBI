Feature: Testing the Request Rate for Trade Finance 2 user
    
@TOM_1101 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can send a request rate
    Given the user logs into the TOM application as a "TF2user"
    When I select a customer named "SAM CUSTOMER FROM TF TWO"
    And I fill in the order details with
        |currency   |action |amount |type   |
        |AUTTST     |Sell   |10000  |TST    |
    And I select the "current date" "T+0" as Value Date
    And I Request the rate
    Then the "SAM CUSTOMER FROM TF TWO" Rate Request should appear in the Today’s Request correctly

@TOM_1108 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user can view customer from his department
    Given the user logs into the TOM application as a "TF2user" 
    When I search for "SAM CUSTOMER FROM TF TWO" mnemonic 
    Then "SAM CUSTOMER FROM TF TWO" customer is available

@TOM_1113 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: GMS user cannot view TF2 customers
    Given the user logs into the TOM application as a "GMSuser"
    When I search for "SAM CUSTOMER FROM TF TWO" mnemonic
    Then "SAM CUSTOMER FROM TF TWO" customer is not available

@TOM_1111 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot view TF1 customers
    Given the user logs into the TOM application as a "TF2user"
    When I search for "SAM CORPORATE CUSTOMER FROM TF ONE" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM TF ONE" customer is not available

@TOM_1112 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot view TF3 customers
    Given the user logs into the TOM application as a "TF2user"
    When I search for "SAM CORPORATE CUSTOMER FROM TF THREE" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM TF THREE" customer is not available

@TOM_1110 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot view GMS customers
    Given the user logs into the TOM application as a "TF2user"
    When I search for "NEW SAM CORPORATE CUSTOMER FROM GMS" mnemonic
    Then "NEW SAM CORPORATE CUSTOMER FROM GMS" customer is not available

@TOM_1114 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario Outline: Both TF2 and TF1 users can see common customers
    Given the user logs into the TOM application as a "<user>"
    When I search for "SAM CUSTOMER FROM TF TWO" mnemonic
    Then "SAM CUSTOMER FROM TF TWO" customer is available
        
	Examples:
    |user   |
    |TF2user|
    |TF1user|

@TOM_1119 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can receive orders from TF2
    Given I have a TF2 order
    And the user logs into the TOM application as a "TRuser" 
    Then the user can see the order in the Treasury Inbox

@TOM_1106 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can give a quotation for TF2
    Given I have a TF2 order
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
    Then the Quoted Rate should appear in the quoted tab correctly
    And the correct dealer rate should appear in the today’s request

@TOM_1104 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can cancel an order
    Given I have a TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I open the "SAM CUSTOMER FROM TF TWO" Rate Request from the Today's Request list
    And I cancel the request
    Then the "SAM CUSTOMER FROM TF TWO" Rate Request should appear CANCELLED in the Today’s Request
    And the Cancelled Rate should appear in the processed tab correctly

# Deprecated due to GBM-224
@ignore @TOM_1131 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot see TF1 account numbers
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I accept the quoted rate
    Then the user cannot see TF1 account numbers

@TOM_1132 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 default account numbers
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I accept the quoted rate
    Then the account number "5000134427 (TF2)" is selected default for "Buy" currency
    And the account number "8263372887 (TF1)" is selected default for "Sell" currency

@TOM_1129 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user can select account numbers
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I accept the quoted rate
    And the user selects account number "5000134427 (TF2)" for "Buy" currency
    And the user selects account number "8263372887 (TF1)" for "Sell" currency
    And the user fills in the "1.212" customer rate
    Then I can book the order
	And the order should appear with "ERROR" status in Today's Requests

# Deprecated due to GBM-224
@ignore @TOM_1130 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user can only see TF2 account numbers
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I accept the quoted rate
    Then the user can see TF2 account numbers

@TOM_1133 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can book an order without account number
    Given I have a quoted TF2 order without account number
    And the user logs into the TOM application as a "TF2user"
    When I accept the quoted rate
	Then The Book button is disabled
    And an empty account number is selected default for "Buy" currency
    And an empty account number is selected default for "Sell" currency
    When the user fills in the "1.212" customer rate
    Then I can book the order
    And the order should appear with "ERROR" status in Today's Requests

@TOM_1102 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can modify an order
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I modify the quoted rate
    Then the "SAM CUSTOMER FROM TF TWO" Rate Request should appear CANCELLED in the Today’s Request 
    When I fill in the order details with
        | currency | action | amount | type |
        | AUTTST   | Sell   | 100    | TST |
    And I select the "current date" "T+1" as Value Date
    And I Request the rate
    Then the "SAM CUSTOMER FROM TF TWO" Rate Request should appear in the Today’s Request correctly
    And the "TRuser" receives the new request

@TOM_1105 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can copy an order
    Given I have a TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I copy the order
    Then the request summary is filled in with the copied data

@TOM_1103 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF2 user can requote an order
    Given I have a quoted TF2 order
    And the user logs into the TOM application as a "TF2user"
    When I requote the order
    Then the requoted Rate Request should appear CANCELLED in the Today’s Request
    And the new order is displayed with the status "PENDING"
    And the "TRuser" receives the new request

@TOM_1117 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot see TF1 orders
    Given I have a TF1 order
    And the user logs into the TOM application as a "TF2user"
    Then the "TF1" order does not appear in the Today’s Request
    And the "TF1" order does not appear in History

@TOM_1118 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot see TF3 orders
    Given I have a TF3 order
    And the user logs into the TOM application as a "TF2user"
    Then the "TF3" order does not appear in the Today’s Request
    And the "TF3" order does not appear in History

@TOM_1116 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF2 user cannot see GMS orders
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TF2user"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@TOM_1115 @TOM_1100 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: GMS user cannot see TF2 orders
    Given I have a TF2 order
    And the user logs into the TOM application as a "GMSuser"
    Then the "TF2" order does not appear in the Today’s Request
    And the "TF2" order does not appear in History