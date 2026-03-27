Feature: Testing the request rate for Institutional Sales user

@ignore
#Ignored due to GMS and IS merge
@TOM_1229 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can send a request rate
	Given the user logs into the TOM application as a "ISuser" 
	When I select a customer named "OSSAS NAM" 
	And I fill in the order details with
	|currency   |action |amount |type   |
	|AUTTST     |Sell   |10000  |TST    | 
	And I select the "current date" "T+1" as Value Date 
	And I select "NO" for Ancillary Service
	And I Request the rate 
	Then the "OSSAS NAM" Rate Request should appear in the Today’s Request correctly

@ignore
#Ignored due to GMS and IS merge
@TOM_1234 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can view customer from his department
	Given the user logs into the TOM application as a "ISuser" 
	When I search for "OSSA" mnemonic 
	Then "OSSAS NAM" customer is available

@ignore
#Ignored due to GMS and IS merge
@TOM_1238 @TOM_1228 @Automated @RecommendedForAutomation
Scenario Outline: Both IS and GMS users can see common customers
	Given the user logs into the TOM application as a "<user>"
	When I search for "NMTE" mnemonic
	Then "NMTEK NAM" customer is available
		
	Examples:
	|user    |
	|ISuser  |
	|GMSuser |

@ignore
#Ignored due to GMS and IS merge
@TOM_1236 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user cannot view GMS customers
	Given the user logs into the TOM application as a "ISuser" 
	When I search for "AZAR" mnemonic
	Then "AZARM NAM" customer is not available

@ignore
#Ignored due to GMS and IS merge
@TOM_1237 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user cannot view IS customers
    Given the user logs into the TOM application as a "GMSuser"
    When I search for "OSSA" mnemonic
    Then "OSSAS NAM" customer is not available

@ignore
#Ignored due to GMS and IS merge
@TOM_1241 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: TR user can receive orders from IS
	Given I have a IS order
	And the user logs into the TOM application as a "TRuser" 
	Then the user can see the order in the Treasury Inbox

@ignore
#Ignored due to GMS and IS merge
@TOM_1230 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: TR user can give a quotation for IS
    Given I have a IS order
	And the user logs into the TOM application as a "TRuser" 
	When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate 
	Then the Quoted Rate should appear in the quoted tab correctly
    And the correct dealer rate should appear in the today’s request

@ignore
#Ignored due to GMS and IS merge
@TOM_1233 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can handle an order
	Given I have a quoted IS order 
	And the user logs into the TOM application as a "ISuser" 
    When I accept the quoted rate
	Then the quoted rate should appear executed in the today’s request
  
@ignore
#Ignored due to GMS and IS merge    
@TOM_1506 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can cancel an order
	Given I have a IS order
	And the user logs into the TOM application as a "ISuser"
    When I open the "OSSAS NAM" Rate Request from the Today's Request list
    And I cancel the request
    Then the "OSSAS NAM" Rate Request should appear CANCELLED in the Today’s Request
    And the Cancelled Rate should appear in the processed tab correctly

@ignore
#Ignored due to GMS and IS merge
@TOM_1231 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can book the deal with quoted happy flow request rate
    Given I have a quoted IS order
	And the user logs into the TOM application as a "ISuser" 
    When I accept the quoted rate
    Given I fill in booking details
        | portofolio | rate |
        | 2          | 1.211|
    When I change the channel field to "Bloomberg"
	And I book the quoted rate
	Then the order should appear with "ERROR" status in Today's Requests

@ignore
#Ignored due to GMS and IS merge
@TOM_1504 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user can modify an order
	Given I have a quoted IS order
	And the user logs into the TOM application as a "ISuser"
    When I modify the quoted rate
    Then the "OSSAS NAM" Rate Request should appear CANCELLED in the Today’s Request 
    When I fill in the order details with
        | currency | action | amount | type |
        | AUTTST   | Sell   | 100    | TST |
    And I select the "current date" "T+1" as Value Date
    And I Request the rate
    Then the "OSSAS NAM" Rate Request should appear in the Today’s Request correctly
    And the "TRuser" receives the new request

@ignore
#Ignored due to GMS and IS merge
@TOM_1240 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user cannot see GMS orders
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "ISuser"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1232 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user should not see IS department transactions
    Given I have a IS order
    And the user logs into the TOM application as a "GMSuser"
    Then the "IS" order does not appear in the Today’s Request
    And the "IS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1251 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user will not receive GMS overrides
    Given I activate the mock
    And I have a "GMS" override flow
    And the user logs into the TOM application as a "ISuser"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1252 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user will not receive GMS errors
    Given I activate the mock
    And I have a "GMS error" override flow
    And the user logs into the TOM application as a "ISuser"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1253 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: IS user will not receive GMS finalized orders
    Given I activate the mock
    And I have a "GMS finalized" override flow
    And the user logs into the TOM application as a "ISuser"
    Then the "GMS" order does not appear in the Today’s Request
    And the "GMS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1254 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will not receive IS overrides
    Given I activate the mock
    And I have a IS "IS CCD_EXCEPTION" override flow
    And the user logs into the TOM application as a "GMSuser"
    Then the "IS" order does not appear in the Today’s Request
    And the "IS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1255 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will not receive IS errors
    Given I activate the mock
    And I have a IS "IS Error" override flow
    And the user logs into the TOM application as a "GMSuser"
    Then the "IS" order does not appear in the Today’s Request
    And the "IS" order does not appear in History

@ignore
#Ignored due to GMS and IS merge
@TOM_1256 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will not receive IS finalized orders
    Given I activate the mock
    And I have a IS "IS CCD" override flow
    And the user logs into the TOM application as a "GMSuser"
    Then the "IS" order does not appear in the Today’s Request
    And the "IS" order does not appear in History
