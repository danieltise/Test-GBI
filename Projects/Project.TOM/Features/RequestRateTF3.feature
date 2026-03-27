Feature: Testing the request rate for Trade Finance 3 user
    
@TOM_1143 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can send a request rate
    Given the user logs into the TOM application as a "TF3user"
    When I select a customer named "SAM CORPORATE CUSTOMER FROM TF THREE"
    And I fill in the order details with
        |currency   |action |amount |type   |
        |AUTTST     |Sell   |10000  |TST    |
    And I select the "current date" "T+0" as Value Date
    And I Request the rate
    Then the "SAM CORPORATE CUSTOMER FROM TF THREE" Rate Request should appear in the Today’s Request correctly

@TOM_1151 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user can view customer from his department
    Given the user logs into the TOM application as a "TF3user" 
    When I search for "SAM CORPORATE CUSTOMER FROM TF THREE" mnemonic 
    Then "SAM CORPORATE CUSTOMER FROM TF THREE" customer is available

@TOM_1156 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: GMS user cannot view TF3 customers
    Given the user logs into the TOM application as a "GMSuser"
    When I search for "SAM CORPORATE CUSTOMER FROM TF THREE" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM TF THREE" customer is not available

@TOM_1154 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot view TF1 customers
    Given the user logs into the TOM application as a "TF3user"
    When I search for "SAM CORPORATE CUSTOMER FROM TF ONE" mnemonic
    Then "SAM CORPORATE CUSTOMER FROM TF ONE" customer is not available

@TOM_1155 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot view TF2 customers
    Given the user logs into the TOM application as a "TF3user"
    When I search for "SAM CUSTOMER FROM TF TWO" mnemonic
    Then "SAM CUSTOMER FROM TF TWO" customer is not available

@TOM_1153 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot view GMS customers
    Given the user logs into the TOM application as a "TF3user"
    When I search for "NEW SAM CORPORATE CUSTOMER FROM GMS" mnemonic
    Then "NEW SAM CORPORATE CUSTOMER FROM GMS" customer is not available

@ignore
#No test data available 
@TOM_1157 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario Outline: Both TF3 and GMS users can see common customers
    Given the user logs into the TOM application as a "<user>"
    When I search for "NSOY" mnemonic
    Then "NSOY NAM" customer is available
        Examples:
            |user   |
            |TF3user|
            |GMSuser |

@TOM_1162 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can receive orders from TF3
    Given I have a TF3 order
    And the user logs into the TOM application as a "TRuser" 
    Then the user can see the order in the Treasury Inbox

@TOM_1149 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user can give a quotation for TF3
    Given I have a TF3 order
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
    Then the Quoted Rate should appear in the quoted tab correctly
    And the correct dealer rate should appear in the today’s request

@TOM_1147 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can cancel an order
    Given I have a TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I open the "SAM CORPORATE CUSTOMER FROM TF THREE" Rate Request from the Today's Request list
    And I cancel the request
    Then the "SAM CORPORATE CUSTOMER FROM TF THREE" Rate Request should appear CANCELLED in the Today’s Request
    And the Cancelled Rate should appear in the processed tab correctly

@ignore
#No test data available for GMSuser (accounts)
@TOM_1171 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot see IS account numbers
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I accept the quoted rate
    Then the user cannot see IS account numbers

@TOM_1172 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 default account numbers
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I accept the quoted rate
    Then the account number "5000134443 (CM)" is selected default for "Buy" currency
    And the account number "8263371538 (TF3)" is selected default for "Sell" currency

@TOM_1169 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user can select account numbers
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I accept the quoted rate
    And the user selects account number "5000134443 (CM)" for "Buy" currency
    And the user selects account number "8263371538 (TF3)" for "Sell" currency
    And the user fills in the "1.212" customer rate
    Then I can book the order
	And the order should appear with "ERROR" status in Today's Requests

# Deprecated due to GBM-224
@ignore @TOM_1170 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user can only see TF3 account numbers
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I accept the quoted rate
    Then the user can see TF3 account numbers

@TOM_1173 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can book an order without account number
    Given I have a quoted TF3 order without account number
    And the user logs into the TOM application as a "TF3user"
    When I accept the quoted rate
	Then The Book button is disabled
    And an empty account number is selected default for "Buy" currency
    And an empty account number is selected default for "Sell" currency
    When the user fills in the "1.212" customer rate
    Then I can book the order
    And the order should appear with "ERROR" status in Today's Requests

@TOM_1144 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can modify an order
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I modify the quoted rate
    Then the "SAM CORPORATE CUSTOMER FROM TF THREE" Rate Request should appear CANCELLED in the Today’s Request 
    When I fill in the order details with
        | currency | action | amount | type |
        | AUTTST   | Sell   | 100    | TST |
    And I select the "current date" "T+1" as Value Date
    And I Request the rate
    Then the "SAM CORPORATE CUSTOMER FROM TF THREE" Rate Request should appear in the Today’s Request correctly
    And the "TRuser" receives the new request

@TOM_1148 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can copy an order
    Given I have a TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I copy the order
    Then the request summary is filled in with the copied data

@TOM_1146 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TF3 user can requote an order
    Given I have a quoted TF3 order
    And the user logs into the TOM application as a "TF3user"
    When I requote the order
    Then the requoted Rate Request should appear CANCELLED in the Today’s Request
    And the new order is displayed with the status "PENDING"
    And the "TRuser" receives the new request

@TOM_1160 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot see TF1 orders
    Given I have a TF1 order
    And the user logs into the TOM application as a "TF3user"
    Then the "TF1" order does not appear in the Today’s Request
    And the "TF1" order does not appear in History

@TOM_1161 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot see TF2 orders
    Given I have a TF2 order
    And the user logs into the TOM application as a "TF3user"
    Then the "TF2" order does not appear in the Today’s Request
    And the "TF2" order does not appear in History

@TOM_1159 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: TF3 user cannot see GMS orders
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TF3user"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@TOM_1158 @TOM_1142 @TOM_1046 @Automated @RecommendedForAutomation
Scenario: GMS user cannot see TF3 orders
    Given I have a TF3 order
    And the user logs into the TOM application as a "GMSuser"
    Then the "TF3" order does not appear in the Today’s Request
    And the "TF3" order does not appear in History