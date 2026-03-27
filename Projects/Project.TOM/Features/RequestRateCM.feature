Feature: Testing the request rate for Cash Management user

@TOM_1198 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can send a request rate
    Given the user logs into the TOM application as a "CMuser"
    When I select a customer named "SAM CORPORATE CUSTOMER FROM CM"
    And I fill in the order details with
        |currency   |action |amount |type   |
        |AUTTST     |Sell   |10000  |TST    |
    And I select the "current date" "T+0" as Value Date
    And I Request the rate
    Then the "SAM CORPORATE CUSTOMER FROM CM" Rate Request should appear in the Today’s Request correctly

@TOM_1205 @TOM_1197 @Automated @RecommendedForAutomation 
Scenario: CM user can view customer for his department
    Given the user logs into the TOM application as a "CMuser"
    When I search for "SAM CORPORATE CUSTOMER FROM CM" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM CM" customer is available

@TOM_1208 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: GMS user cannot view CM customers
    Given the user logs into the TOM application as a "GMSuser"
    When I search for "SAM CUSTOMER FROM CM" mnemonic
    Then "SAM CUSTOMER FROM CM" customer is not available

@TOM_1209 @TOM_1197 @Automated @RecommendedForAutomation
Scenario Outline: Both CM and GMS users can see common customers
    Given the user logs into the TOM application as a "<user>"
    When I search for "SAM CORPORATE CUSTOMER FROM CM" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM CM" customer is available
       
	Examples:
    |user    |
    |CMuser  |
    |GMSuser |

@ignored
@TOM_1207 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM user cannot view GMS customers
    Given the user logs into the TOM application as a "CMuser"
    When I search for "NEW SAM CORPORATE CUSTOMER FROM GMS" mnemonic
    Then "NEW SAM CORPORATE CUSTOMER FROM GMS" customer is not available

@TOM_1212 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can receive orders from CM
    Given I have a CM order
    And the user logs into the TOM application as a "TRuser"
    Then the user can see the order in the Treasury Inbox

@TOM_1203 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can give a quotation for CM
    Given I have a CM order
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
    Then the Quoted Rate should appear in the quoted tab correctly
    And the correct dealer rate should appear in the today’s request

@TOM_1201 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can cancel an order
	Given I have a CM order
	And the user logs into the TOM application as a "CMuser"
    When I open the "SAM CORPORATE CUSTOMER FROM CM" Rate Request from the Today's Request list
	And I cancel the request
    Then the "SAM CORPORATE CUSTOMER FROM CM" Rate Request should appear CANCELLED in the Today’s Request
    And the Cancelled Rate should appear in the processed tab correctly

# Deprecated due to GBM-224
@ignore @TOM_1216 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM user can only see CM account numbers
    Given I have a quoted CM order
    And the user logs into the TOM application as a "CMuser"
    When I accept the quoted rate
    Then the user can see CM account numbers

# Deprecated due to GBM-224
@ignore @TOM_1217 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM user cannot see GMS account numbers
    Given I have a quoted CM order
    And the user logs into the TOM application as a "CMuser"
    When I accept the quoted rate
    Then the user cannot see GMS account numbers

@SmokeTest @TOM_1218 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM default account numbers
    Given I have a quoted CM order
    And the user logs into the TOM application as a "CMuser"
    When I accept the quoted rate
    Then the account number "5000134435 (CM)" is selected default for "Buy" currency
    And the account number "8263371503 (CM)" is selected default for "Sell" currency

@TOM_1215 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM user can select account numbers
	Given I have a quoted CM order
	And the user logs into the TOM application as a "CMuser"
    When I accept the quoted rate
	And the user selects account number "5000134435 (CM)" for "Buy" currency
	And the user selects account number "8263371503 (CM)" for "Sell" currency
    And the user fills in the "1.212" customer rate
	Then I can book the order
	And the order should appear with status "OVERRIDES" or "ERROR" in Today's Requests

@TOM_1219 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can book an order without account number
	Given I have a quoted CM order without account number
	And the user logs into the TOM application as a "CMuser"
    When I accept the quoted rate
	Then The Book button is disabled
	And an empty account number is selected default for "Buy" currency
	And an empty account number is selected default for "Sell" currency
    When the user fills in the "1.212" customer rate
	Then I can book the order
    And the order should appear with "ERROR" status in Today's Requests

@TOM_1199 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can modify an order
    Given I have a quoted CM order
	And the user logs into the TOM application as a "CMuser"
    When I modify the quoted rate
    Then the "SAM CORPORATE CUSTOMER FROM CM" Rate Request should appear CANCELLED in the Today’s Request
    When I fill in the order details with
        | currency | action | amount | type |
        | AUTTST   | Sell   | 100    | TST |
    And I select the "current date" "T+1" as Value Date
    And I Request the rate
    Then the "SAM CORPORATE CUSTOMER FROM CM" Rate Request should appear in the Today’s Request correctly
    And the "TRuser" receives the new request

@TOM_1202 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can copy an order
	Given I have a CM order
	And the user logs into the TOM application as a "CMuser"
	When I copy the order
	Then the request summary is filled in with the copied data

@TOM_1200 @TOM_1197 @Automated @RecommendedForAutomation @SmokeTest
Scenario: CM user can requote an order
	Given I have a quoted CM order
	And the user logs into the TOM application as a "CMuser"
	When I requote the order
    Then the requoted Rate Request should appear CANCELLED in the Today’s Request
    And the new order is displayed with the status "PENDING"
    And the "TRuser" receives the new request

@TOM_1211 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: CM user cannot see GMS orders
	Given I have a happy flow request rate
	And the user logs into the TOM application as a "CMuser"
	Then the "GMS" order does not appear in the Today’s Request
	And the "GMS" order does not appear in History

@TOM_1204 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: GMS user should not see CM department transactions
    Given I have a CM order
    And the user logs into the TOM application as a "GMSuser"
    Then the "CM" order does not appear in the Today’s Request
    And the "CM" order does not appear in History