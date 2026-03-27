Feature: Testing the request rate

@TOM_1464 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Send request for selling with weak currency
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Sell   |10000   | TST  |
	And I select the "current date" "T+1" as Value Date
	And I select "NO" for Ancillary Service
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly

@TOM_1462 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Send request for selling with strong currency
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Sell   | 100    | AUT  |
	And I select the "current date" "T+1" as Value Date
	And I select "NO" for Ancillary Service
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly

@TOM_1465 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Send request for buying with weak currency
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Buy   | 100    | TST  |
	And I select the "current date" "T+1" as Value Date
	And I select "NO" for Ancillary Service
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly

@TOM_1463 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Send request for buying with strong currency
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Buy   | 100    | AUT  |
	And I select the "current date" "T+1" as Value Date
	And I change the channel field to "Skype"
	And I select "NO" for Ancillary Service
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly

@TOM_1206 @TOM_1197 @Automated @RecommendedForAutomation
Scenario: GMS user can view customer from his department
    Given the user logs into the TOM application as a "GMSuser"
    When I search for "AM CORP" mnemonic
    Then "NEW SAM CORPORATE CUSTOMER FROM GMS" customer is available

@TOM_1477 @TOM_1439 @Automated @RecommendedForAutomation
Scenario Outline: Customer name search
    Given the user logs into the TOM application as a "<user>"
    When I search for "<customer>" customer
    Then "<customer>" customer is available

    Examples: 
	| user    | customer                             |
	| GMSuser | NEW SAM CORPORATE CUSTOMER FROM GMS  |
	| CMuser  | SAM CORPORATE CUSTOMER FROM CM       |
	| TF1user | SAM CORPORATE CUSTOMER FROM TF ONE   |
	| TF2user | SAM CUSTOMER FROM TF TWO             |
	| TF3user | SAM CORPORATE CUSTOMER FROM TF THREE |

@TOM_1448 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Cancel request before submitting
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Sell   | 100    | TST |
	And I select the "current date" "T+1" as Value Date
	And I cancel the request
	Then the Request summary fields will be empty

@TOM_1449 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest     
Scenario: Cancel request after submitting
	Given the user logs into the TOM application as a "GMSuser"
	When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
	And I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Sell   | 100    | TST |
	And I select the "current date" "T+1" as Value Date
	And I select "NO" for Ancillary Service
	And I Request the rate
	And I open the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request from the Today's Request list
	And I cancel the request
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request
	And the Cancelled Rate should appear in the processed tab correctly

@TOM_1441 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Setting the rate as a TR user
	Given I have a happy flow request rate
	And the user logs into the TOM application as a "TRuser"
	When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
	Then the Quoted Rate should appear in the quoted tab correctly
	And the correct dealer rate should appear in the today’s request

@TOM_1440 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Accepting the rate as a GMS user
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
	When I accept the quoted rate
	Then the quoted rate should appear executed in the today’s request

@TOM_2682 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Booking an order as a GMS user with invalid portfolio
	Given I have a happy flow accepted rate
	And the user logs into the TOM application as a "GMSuser"
	And I fill in booking details
		| portofolio | rate |
		| 3          | 1.211|
	When I book the quoted rate
	Then the order should appear with "ERROR" status in Today's Requests

@TOM_1452 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Successfully booking an order as a GMS user
	Given I have a happy flow accepted rate
	And the user logs into the TOM application as a "GMSuser"
	And I fill in booking details
		| portofolio | rate |
		| 1          | 1.211|
	When I book the quoted rate
	Then the order should appear with status "OVERRIDES" or "ERROR" in Today's Requests

@TOM_1472 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Negative rate should disable the Book button
    Given I have a happy flow accepted rate
    And the user logs into the TOM application as a "GMSuser"
    And I fill in booking details
        | portofolio | rate  |
        | 1          | -1.311|
    Then The Book button is disabled

@TOM_1471 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Booking an order when Customer Rate exceeds tolerance level
    Given I have a happy flow accepted rate
    And the user logs into the TOM application as a "GMSuser"
    And I fill in booking details
        | portofolio | rate  |
        | 1          | 1.4   |
    When I book the quoted rate
    And I cancel the warning message "SP Customer Rate exceeds 10% Tolerance Level. Do you want to continue?"
    And I fill in booking details
        | portofolio | rate  |
        | 1          | 1.4   |
    And I book the quoted rate
    And I accept the warning message "SP Customer Rate exceeds 10% Tolerance Level. Do you want to continue?"
    Then the order should appear with "ERROR" status in Today's Requests

@TOM_1466 @TOM_1439 @Automated @RecommendedForAutomation
Scenario Outline: Amount abbreviation
	Given the user logs into the TOM application as a "<user>"
	When I select a customer named "<customer name>"
	Then I fill in the order details with amount abbreviation
		| currency | action | amount | type | displayed amount |
		| AUTTST   | Buy    | 123k   | TST  | 123000           |
		| AUTTST   | Sell   | 123m   | TST  | 123000000        |
	
	Examples: 
	| user    | customer name                       |
	| GMSuser | NEW SAM CORPORATE CUSTOMER FROM GMS |
	| CMuser  | SAM CORPORATE CUSTOMER FROM CM      |
	| TF1user | SAM CORPORATE CUSTOMER FROM TF ONE  |
	| TF2user | SAM CUSTOMER FROM TF TWO            |
	| TF3user | SAM CORPORATE CUSTOMER FROM TF THREE|

@TOM_2683 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Modify all the details of an order in quoted status with a GMS user before expiry time ends
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
	When I modify the quoted rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request 
	When I fill in the order details with
		| currency | action | amount | type |
		| AUTTST   | Sell   | 100    | TST  |
	And I select the "current date" "T+1" as Value Date
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly
	And the "TRuser" receives the new request

@TOM_1445 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Modify the Currency Pair and Value Date of an order in quoted status with a GMS user before expiry time ends
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
	When I modify the quoted rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request 
	When I modify the Currency Pair in the order details
		| currency |
		| AUTTST   |
	And I select the "current date" "T+1" as Value Date
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly
	And the "TRuser" receives the new request

@TOM_1447 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Modify the amount of an order in quoted status with a GMS user before expiry time ends
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
	When I modify the quoted rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request 
	When I modifiy the amount in the order details
		| amount |
		| 100    | 
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly
	And the "TRuser" receives the new request
	
@TOM_1446 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Modify the Buy/Sell option of an order in quoted status with a GMS user before expiry time ends
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
	When I modify the quoted rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request 
	When I modifiy the Buy/Sell option in the order details
		| action |
		| Sell   | 
	And I Request the rate
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear in the Today’s Request correctly
	And the "TRuser" receives the new request

#T24 mock app is outdated
@ignore
@TOM_1443 @TOM_1439 @RecommendedForAutomation
Scenario: Approve an override with GMS user
	Given I activate the mock
	And I have a "GMS" override flow
	And the user logs into the TOM application as a "GMSuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override                         | comment |
		| PORTFOLIO % IS CLOSED. CONTINUE? | OK GMS   |
    And the override status for "PORTFOLIO % IS CLOSED. CONTINUE?" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"

#T24 mock app is outdated
@ignore
@TOM_1444 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve an override with CS user
	Given I activate the mock
	And I have a "CS" override flow
	And the user logs into the TOM application as a "CSuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override         | comment |
		| %POST NO DEBITS% | OK CS   |
    And the override status for "%POST NO DEBITS%" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"

#T24 mock app is outdated
@ignore
@TOM_2683 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve multiple overrides with GMS user
	Given I activate the mock
	And I have a "multipleGMS" override flow
	And the user logs into the TOM application as a "GMSuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override                         | comment |
		| PORTFOLIO % IS CLOSED. CONTINUE? | OK GMS   |
		| %OVERDRAFT ON AVAILABLE BALANCE% | OK GMS   |
	And the override status for "PORTFOLIO % IS CLOSED. CONTINUE?" is "APPROVED"
	And the override status for "%OVERDRAFT ON AVAILABLE BALANCE%" is "APPROVED"
	And the user logs into the TOM application as a "CCDuser"
	And I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override                         | comment |
		| %OVERDRAFT ON AVAILABLE BALANCE% | OK CCD   |
		| LIMIT % EXPIRED                  | OK CCD   |
    And the override status for "%OVERDRAFT ON AVAILABLE BALANCE%" is "APPROVED"
	And the override status for "LIMIT % EXPIRED" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"

#T24 mock app is outdated
@ignore
@TOM_1460 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve an override with MO user
	Given I activate the mock
	And I have a "MO" override flow
	And the user logs into the TOM application as a "MOuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override                        | comment |
		| SPOT RATE EXCEEDS TOLERANCE BY% | OK MO   |
    And the override status for "SPOT RATE EXCEEDS TOLERANCE BY%" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"

#T24 mock app is outdated
@ignore
@TOM_1459 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve an override with TBO user
	Given I activate the mock
	And I have a "TBO" override flow
	And the user logs into the TOM application as a "TBOuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
		| override | comment |
		| UNKNOWN  | OK TBO  |
    And the override status for "UNKNOWN" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"

#T24 mock app is outdated
@ignore
@TOM_2685 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve override without mandatory remark
	Given I activate the mock
	And I have a "MO" override flow
	And the user logs into the TOM application as a "MOuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override without comment
	Then a mandatory field validation message is displayed
	And the override status for "SPOT RATE EXCEEDS TOLERANCE BY%" remains "NEW"

#T24 mock app is outdated
@ignore
@TOM_2686 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Approve overrides from all departments
	Given I activate the mock
	And I have a "All" override flow
	And the user logs into the TOM application as a "GMSuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
         | override                         | comment |
         | PORTFOLIO % IS CLOSED. CONTINUE? | OK GMS   |
		 | %OVERDRAFT ON AVAILABLE BALANCE% | OK GMS   |
	And the override status for "PORTFOLIO % IS CLOSED. CONTINUE?" is "APPROVED"
	Then the order is moved in Pending tab
	And the order's status is "OVERRIDES"
	And the user logs out from the TOM application
	Given the user logs into the TOM application as a "CCDuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
         | override                         | comment |
         | %OVERDRAFT ON AVAILABLE BALANCE% | OK CCD  |
		 | LIMIT % EXPIRED                  | OK CCD  |
	And the override status for "%OVERDRAFT ON AVAILABLE BALANCE%" is "APPROVED"
	And the override status for "LIMIT % EXPIRED" is "APPROVED"
	Then the order is moved in Pending tab
	And the order's status is "OVERRIDES"
	And the user logs out from the TOM application
	Given the user logs into the TOM application as a "CSuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
         | override          | comment |
         | %POST NO DEBITS%  | OK CS   |
	And the override status for "%POST NO DEBITS%" is "APPROVED"
	Then the order is moved in Pending tab
	And the order's status is "OVERRIDES"
	And the user logs out from the TOM application
	Given the user logs into the TOM application as a "MOuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
         | override                        | comment |
         | SPOT RATE EXCEEDS TOLERANCE BY% | OK MO   |
	And the override status for "SPOT RATE EXCEEDS TOLERANCE BY%" is "APPROVED"
	Then the order is moved in Pending tab
	And the order's status is "OVERRIDES"
	And the user logs out from the TOM application
	Given the user logs into the TOM application as a "TBOuser"
	When I open the order with status "OVERRIDES" from the Requests tab
	And I approve the override with comment
         | override | comment |
		 | UNKNOWN  | OK TBO  |
	And the override status for "UNKNOWN" is "APPROVED"
	Then the order is moved in All tab
	And the order's status is "FINALIZED"
	And the user logs out from the TOM application

@TOM_1482 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Displaying time left in sec
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
    Then the TR displayed time is less than "360" seconds and more than "350" seconds
    And the GMS displayed time is less than "360" seconds and more than "345" seconds

@TOM_1461 @TOM_1439 @Automated @RecommendedForAutomation
 Scenario: Setting the rate with amended expiration time as a TR user
	Given I have a happy flow request rate
	And the user logs into the TOM application as a "TRuser"
	When I quote a dealer rate of "1.211" with an expiration time of "60" seconds for my happy flow rate
	Then the Quoted Rate should appear in the quoted tab correctly
	And the correct dealer rate should appear in the today’s request

@TOM_1479 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Expire Immediately
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "360" seconds for my happy flow rate
    And I expire the rate immediately
    Then the order's status is "RATE EXPIRED" in the processed tab
    And the order's status is "RATE EXPIRED" in the today’s request

@TOM_1467 @TOM_1439 @Automated @RecommendedForAutomation
Scenario Outline: Value Date
    Given the user logs into the TOM application as a "GMSuser"
    When I select a customer named "NEW SAM CORPORATE CUSTOMER FROM GMS"
    And I fill in the the currency pair "<currency>"
    Then the default value date is "<date>"

    Examples: 
	| currency| date    |
	| TSTAUT  | T+0     |
    | EURTRY  | T+1     |
    | EURAUD  | T+2     |
		 
@TOM_1480 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: No Quote
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TRuser"
    When I do no quote the request
    Then the order's status is "NO QUOTE" in the processed tab
    And the order's status is "NO QUOTE" in the today’s request

@TOM_1481 @TOM_1439 @Automated @RecommendedForAutomation
Scenario: Quote and modify expire time
    Given I have a happy flow request rate
    And the user logs into the TOM application as a "TRuser"
    When I quote a dealer rate of "1.211" with an expiration time of "60" seconds for my happy flow rate
    Then the TR displayed time is less than "60" seconds and more than "50" seconds
    When I modify the expiry time to "360" seconds
    Then the new TR displayed time is less than "360" seconds and more than "350" seconds
    And the GMS displayed time is less than "360" seconds and more than "350" seconds

#Ignored until T24 customer data is updated for successful Booking
@ignore @TOM_2083 @TOM_1197 @TOM_1142 @TOM_1100 @TOM_1099 @Automated @RecommendedForAutomation
Scenario Outline: CM/TF order without account number is not booked in T24
    Given I have a quoted "<user>" user quote
	And I have a quoted "<user>" user quote without account number
    And the user logs into the TOM application as a "<user>"
    When I accept the quoted rate for order without account number
	And I accept the new quoted rate
	And I open the first order from Today's Requests
    And the user fills in the "1.212" customer rate
	And I book the quoted rate
    Then the order should appear with status "OVERRIDES" or "FINALIZED" in Today's Requests	
	When I open the second order from Today's Requests
	And the user fills in the "1.212" customer rate 
	And I book the quoted rate
	Then the new order should appear with "ERROR" status in Today's Requests

	Examples:
		| user    |
		| CMuser  |
		| TF1user |
		| TF2user |
		| TF3user |

@TOM_1507 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: GMS user can copy an order
	Given I have a happy flow request rate
	And the user logs into the TOM application as a "GMSuser"
	When I copy the order
    Then the request summary is filled in with the copied data

@TOM_1505 @TOM_1439 @Automated @RecommendedForAutomation @SmokeTest
Scenario: GMS user can requote an order
	Given I have a happy flow quoted rate
	And the user logs into the TOM application as a "GMSuser"
    When I requote the order
	Then the "NEW SAM CORPORATE CUSTOMER FROM GMS" Rate Request should appear CANCELLED in the Today’s Request
	And the new order is displayed with the status "PENDING"
    And the user logs into the TOM application as a "TRuser"
	And the new order is displayed with the status PENDING

@ignore
@TOM_1247 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will receive an GMS override combined with CCD and MO override
    Given I activate the mock
    And I have a GMS "GMS CCD MO" override flow
    And the user logs into the TOM application as a "GMSuser"
    When I open the order with status "OVERRIDES" from the History tab
    Then the "MO" override "SPOT RATE EXCEEDS TOLERANCE BY%" is displayed with status "NEW"

@ignore
@TOM_1248 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will receive an GMS override combined with CCD override and a CCD exception
    Given I activate the mock
    And I have a GMS "GMS CCD CCD_EXCEPTION" override flow
    And the user logs into the TOM application as a "GMSuser"
    When I open the order with status "OVERRIDES" from the History tab
    Then the "4" correct overides are displayed
        | department| override                                  | status    |
        | GMS       | PORTFOLIO % IS CLOSED. CONTINUE?          | NEW       |
        | GMS CCD   | Unauthorised overdraft of % on account%   | NEW       |
        | CCD       | LIMIT % EXPIRED                           | NEW       |

@ignore
@TOM_1249 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will receive an GMS override combined with a CCD exception
    Given I activate the mock
    And I have a GMS "GMS CCD_EXCEPTION" override flow
    And the user logs into the TOM application as a "GMSuser"
    When I open the order with status "OVERRIDES" from the History tab
    Then the "3" correct overides are displayed
        | department| override                           | status    |
        | GMS CCD   | %OVERDRAFT ON AVAILABLE BALANCE%   | NEW       |
        | CCD       | LIMIT % EXPIRED                    | NEW       |

@ignore
@TOM_1250 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will receive an GMS error
    Given I activate the mock
    And I have a GMS "GMS Error" override flow
    And the user logs into the TOM application as a "GMSuser"
    Then the order should appear with "ERROR" status in History

@ignore
@TOM_1246 @TOM_1228 @Automated @RecommendedForAutomation
Scenario: GMS user will receive an GMS override combined with CCD override
    Given I activate the mock
    And I have a GMS "GMS CCD" override flow
    And the user logs into the TOM application as a "GMSuser"
    Then the order should appear with "FINALIZED" status in History

@TOM_3537 @Automated @RecommendedForAutomation
Scenario: TR Processed orders can be exported into Excel file
	Given I have a happy flow accepted rate
	And the user logs into the TOM application as a "TRuser"
	And I open the Processed tab
	When I download the Excel file
	Then the file is saved in the downloads folder