Feature: Testing the FI Limit Order

@TOM_2504 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates a FI Limit order by searching for security by security name, SM ID or ISIN
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select type of order as "Limit"
	And I fill the FI order details with "<limit price>"
	And I select the Order Type as "GGTV"
	And the limit expiry date is disabled
	And I place the order
    Then the FI Request should appear in the Today’s Request correctly
	And I open the FI page from the "TRuser" menu
	And the FI order is displayed in Requests tab as "Limit"

    Examples:
    | user    | security            | security name        | nominal | direction | limit price |
    | GMSuser | 28092099            | Short.name 28092099  | 100     | Buy       | 87.56       |
    | GMSuser | ............        | Short.name 28092099  | 100     | Sell      | 87.56       |
    | GMSuser | 28092099            | 28092099             | 100     | Buy       | 87.56       |
		 
@TOM_2505 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates a FI Limit order with security details in free text format (max 150 characters)
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select a New Security "testSecurity"
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select type of order as "Limit"
	And I fill the FI order details with "<limit price>"
	And I select the Order Type as "GTDV"
	And the limit expiry time is disabled
	And I place the order
    Then the FI Request should appear in the Today’s Request correctly
	And I open the FI page from the "TRuser" menu
	And the FI order is displayed in Requests tab as "Limit"

    Examples:
    | user    | nominal | direction | limit price |
    | GMSuser | 100     | Sell      | 87.56       |
    | GMSuser | 100     | Buy       | 87.56       |

@TOM_2507 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Checking the Request Summary fields for a FI Limit order request
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select type of order as "Limit"
	And I fill the FI order details with "<limit price>"
	And I select the Order Type as "GTDV"
    And I select current calendar day as FI Limit Expiry Date
	Then the limit Request Summary contains the correct details
	| SM ID    | Security name       | ISIN         | Maturity          | Coupon rate% | Nominal     | Limit Price | Limit Expiry Time | Channel   |
	| 28092099 | Short.name 28092099 | ............ | 28 September 2099 | -            | Buy 100 USD | 87.560 USD  | 18:00:00          | Telephone |

    Examples:
    | user    | security   | security name       | nominal | direction | limit price |
    | GMSuser | 28092099   | Short.name 28092099 | 100     | Buy       | 87.56       |

@TOM_2510 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline: FO user Cancels a FI Limit request before submitting  
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select type of order as "Limit"
	And I fill the FI order details with "<limit price>"
	And I select the Order Type as "GGTV"
	And I cancel the request
	Then the FI Request summary fields will be empty

    Examples:
    | user    | security          | security name     | nominal | direction | limit price |
    | GMSuser | 00000725          | 00000725          | 100     | Buy       | 87.56       |

@TOM_2508 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can copy a FI Limit order
	Given I have a "<user>" FI Limit order
	When I copy the order
	Then the FI limit request summary is filled in with the copied data 

	Examples:
	| user    |
	| GMSuser |

@TOM_2509 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user Cancels a FI Limit request after submitting 
    Given I have a "<user>" FI Limit order
    When I open the order from the Today's Requests
	And I cancel the request
	And the FI quoted order is displayed in Today’s Requests with the status "CANCELLED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears in the Processed tab with the status "CANCELLED" 

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2514 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user rejects a FI Limit Order request 
    Given I have a "<user>" FI Limit order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When I open the FI order from the Requests tab 
	And I Reject the quotation
	And the FI order appears in the Processed tab with the status "REJECTED"
	And the FI order is displayed in Today’s Requests with the status "REJECTED" for "<user>" user type	

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2515 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Check customer order details in TR Inbox page for new security in Limit Order
    Given I have a "<user>" FI Limit order with new security "testSecurity"
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And the Customer Order Details FI Limit Order contains the correct details for New Security

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2513 @TOM_2494 @Automated @RecommendedForAutomation 
Scenario Outline: TR user accepts a FI Limit Order request 
    Given I have a "<user>" FI Limit order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And the Customer Order Details FI Limit Order contains the correct details
	When I respond with Accept
	And the FI order appears in the Limit Orders tab
	And the FI Limit order is displayed in Limit Orders for "<user>" user type	

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2648 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Validate TR execution price for FI Limit Order when order direction is BUY 
    Given I have an accepted "<user>" FI Limit order with the following details
	|  nominal | direction | limit price   | order type |
	|  10000   | Buy       | 87.56         | GGTV       |
	When I fill in the Execution Price as "<execution price>"
	And I fill in the execution time
	And I fill in the mandatory external ID as "<external ID>"
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Execution Price higher than Limit Price. Please input a valid price."	

    Examples:
    | user    | execution price | external ID |
    | GMSuser | 88              | test1234    |

@TOM_2649 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Validate TR execution price for FI Limit Order when order direction is SELL 
    Given I have an accepted "<user>" FI Limit order with the following details
	|  nominal | direction | limit price   | order type |
	|  10000   | Sell      | 87.56         | GTDV       |
	When I fill in the Execution Price as "<execution price>"
	And I fill in the execution time
	And I fill in the mandatory external ID as "<external ID>"
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Execution Price lower than Limit Price. Please input a valid price."	

    Examples:
    | user    | execution price | external ID |
    | GMSuser | 80              | test1234    |

@TOM_2653 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline: TR user cancels the entire nominal amount of an accepted FI Limit Order
    Given I have an accepted "<user>" FI Limit order with the following details
	|  nominal | direction | limit price   | order type |
	|  10000   | Sell      | 87.56         | GTDV       |
	When I cancel the FI request
	And the FI order appears in the Processed tab with the status "CANCELLED"
	And the FI order is displayed in Today’s Requests with the status "CANCELLED" for "<user>" user type

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2842 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline: FO user cancels the entire nominal amount of an accepted FI Limit Order
    Given I have an accepted "<user>" FI Limit order with the following details
	|  nominal | direction | limit price   | order type |
	|  1000    | Sell      | 87.56         | GTDV       |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "<user>"
	And I open the Fixed Income page from the products menu
	When I open the Limit order from the FO Limit orders tab
	And I cancel the order
	Then the FI order is displayed in Today’s Requests with the status "PENDING" for "<user>" user type
	And the TR user approves the cancellation
	And the user logs into the TOM application as a "<user>"
	And the FI order with sequence "1" is displayed in Today’s Requests with the status "CANCELLED" for GMSuser user type
	And the limit order is not displayed anymore in FO Limit Orders tab
	And the user logs into the TOM application as a "TRuser"
	And the order with sequence "1" is displayed in the Processed tab with status "CANCELLED"
	And the limit order is not displayed anymore in TR Limit Orders tab
	And the user logs into the TOM application as a "GMSuser"
	And the limit order is displayed in History page with status "COMPLETED"

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2646 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user executes the entire nominal amount for a FI Limit Order
    Given I have an accepted "<user>" FI Limit order with the following details
	|  nominal | direction | limit price   | order type |
	|  10000   | Sell      | 87.56         | GTSV       |
	When the Customer Order Editable Details FI Limit Order contains the correct details
	| execution price | nominal executed | nominal remaining | trading venue | value date |
	| 87.560          | 10,000           | 0                 | BTFE          | T+2        |
	And I fill in the mandatory external ID as "<external ID>"
	And I fill in the execution time 
	Then I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type

    Examples:
    | user    | external ID |
    | GMSuser | test1234    |

@TOM_2725 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline: Check customer order details in TR Inbox page for existing security in Limit Order
    Given I have a "<user>" FI Limit order 
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And the Customer Order Details FI Limit Order contains the correct details

        Examples:
        | user    | 
        | GMSuser | 

@TOM_2652 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user executes the entire nominal amount for a FI Limit Order with order type DPO 
    Given I have an accepted "<user>" FI Limit order with the following details
	| nominal | direction | limit price | order type |
	| 10000   | Buy       | 0           | DPO        |
	When I fill in the Execution Price as "<execution price>"
	And I fill in the execution time 
	And I fill in the mandatory external ID as "<external ID>"
	Then I execute the FI request
	And a warning message is displayed "The DPO reference number should be minimum 6 and maximum 50 alphanumeric characters including dot (.) and dash (-). Please input a valid reference number."	
	When I fill in the DPO as "<DPO>"
	Then I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type

    Examples:
    | user    | execution price | external ID | DPO         |
    | GMSuser | 78.56           | test1234    | DPO-123.456 |

@TOM_2651 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline:  Validate Trading Venue and External ID for FI Limit Order 
    Given I have an accepted "<user>" FI Limit order with the following details
	| nominal | direction | limit price | order type |
	| 15000   | Buy       | 87.56       | GTSV       |
	When I fill in the Execution Price as "<execution price>"
	And I fill in the trading venue as "<trading venue>"
	And I fill in the execution time 
	Then I execute the FI request
	And a warning message is displayed "Please enter a valid External ID."
	When I fill in the trading venue as "<trading venue changed>"
	And I fill in the mandatory external ID as "<external ID>"
	Then I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type

    Examples:
    | user    | execution price | external ID | trading venue | trading venue changed |
    | GMSuser | 78.56           | test1234    | BBG-XOFF      | BMTF                  |

@TOM_2511 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline: Check default Limit Expiry date and time by Order Type 
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select type of order as "Limit"
	And I fill the FI order details with "<limit price>"
	And the default selected Order Type is "GTSV" with today’s date and time "18:00:00"
	And I select the Order Type as "<order type>"
	Then the Limit Expiry date is "<ExpiryDateIsEditable>" and has default value "<ExpiryDateDefaultValue>"
    And the Limit Expiry Time is "<ExpiryTimeIsEditable>" and has default value "<ExpiryTimeDefaultValue>"

    Examples:
	| user    |	order type | ExpiryDateIsEditable | ExpiryDateDefaultValue | ExpiryTimeIsEditable |	ExpiryTimeDefaultValue | security          | security name     | nominal  | direction | limit price |
    | GMSuser |  GGTV 	   | No                   | Current date 	       | Yes     	          | 18:00:00               | 00000725          | 00000725          | 1000     | Buy       | 87.56       | 
    | GMSuser |  GTDV 	   | Yes 	              | Current date 	       | No         	      | 18:00:00               | 00000725          | 00000725          | 1000     | Sell      | 87.56       |
    | GMSuser |  GTSV 	   | Yes 	              | Current date 	       | Yes    	          | 18:00:00               | 00000725          | 00000725          | 1000     | Buy       | 87.56       |		 

@TOM_2650 @TOM_2494 @Automated @RecommendedForAutomation
Scenario Outline:  Validate TR Execution Date for FI Limit Order 
	Given I have an accepted "<user>" FI Limit order with the following details
		| nominal | direction | limit price | order type |
		| 15000   | Buy       | 87.56       | GTSV       |
	When I fill in the Execution Price as "<execution price>"
	And I fill in the Execution Date as "yesterday"
	And I fill in the execution time 
	And I fill in the mandatory external ID as "<external ID>"
	Then I execute the FI request
	And a warning message is displayed "The execution date and time should be between or equal to Order Date and Today. Please input a valid date and time."
	When I fill in the Execution Date as "tommorrow"
	Then I execute the FI request
	And a warning message is displayed "The execution date and time should be between or equal to Order Date and Today. Please input a valid date and time."

    Examples:
    | user    | execution price | external ID | 
    | GMSuser | 78.56           | test1234    | 

@TOM_2846 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: Validation for Executed/Remaining nominal amount on a FI Limit Order
	Given I have a GMSuser accepted FI Limit order with the following nominal values
	| Initial nominal | Executed nominal | Remaining nominal | 
	| 10000           | 3,000            | 7,000             | 
	And I open the FI Limit order from the Limit Orders tab
	When I fill in the Nominal Executed with the following value
	| New Executed nominal | Remaining nominal |
	| 8,000                | -1,000            |
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Nominal Amount higher than Initial and/or Remaining Nominal Amount. Please input a valid Amount"

@Ignore @TOM_2840 @TOM_2494 @Automated @RecommendedForAutomation
Scenario: TR user cancels the remaining nominal amount of a partially executed FI Limit Order
	Given I have a GMSuser accepted FI Limit order with the following nominal values
	| Initial nominal | Executed nominal | Remaining nominal | 
	| 10000           | 3,000            | 7,000             | 
	And I open the FI Limit order from the Limit Orders tab
	When I cancel the FI request
	And the FI order with sequence "1" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	And the FI order with sequence "2" appears in the Processed tab with the status "CANCELLED" 
	Then the limit order is not displayed anymore in TR Limit Orders tab
	When the FI order with sequence "1" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	And the FI order with sequence "2" is displayed in Today’s Requests with the status "CANCELLED" for GMSuser user type
	Then the limit order is not displayed anymore in FO Limit Orders tab
	And the limit order is displayed in History page with status "COMPLETED"

@Ignore @TOM_2841 @TOM_2494 @Automated @RecommendedForAutomation
Scenario: FO user cancels the remaining nominal amount of a partially executed FI Limit Order
	Given I have a GMSuser accepted FI Limit order with the following nominal values
	| Initial nominal | Executed nominal | Remaining nominal | 
	| 10000           | 3,000            | 7,000             | 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "GMSuser"
	And I open the Fixed Income page from the products menu
	When I open the Limit order from the FO Limit orders tab
	And I cancel the order
	And the FI order with sequence "1" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	And the FI order with sequence "2" is displayed in Today’s Requests with the status "CANCELLED" for GMSuser user type
	Then the limit order is not displayed anymore in FO Limit Orders tab
	And the user logs into the TOM application as a "TRuser"
	When the FI order with sequence "1" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	And the FI order with sequence "2" appears in the Processed tab with the status "CANCELLED"
	Then the limit order is not displayed anymore in TR Limit Orders tab
	And the user logs into the TOM application as a "GMSuser"
	And the limit order is displayed in History page with status "COMPLETED"

@TOM_2843 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user executes the remaining nominal amount of a partially executed FI Limit Order
	Given I have a GMSuser accepted FI Limit order with the following nominal values
	| Initial nominal | Executed nominal | Remaining nominal | 
	| 10000           | 3,000            | 7,000             | 
	And I open the FI Limit order from the Limit Orders tab
	When I validate in the Nominal Executed and Nominal Remaining with the following values
	| Executed nominal | Remaining nominal |
	| 7,000            | 0                 |
	And I fill in the execution time 
	And I fill in the mandatory external ID as "test1234"
	Then I execute the FI request
	When the FI order with sequence "1" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	And the FI order with sequence "2" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	Then the limit order is not displayed anymore in TR Limit Orders tab
	When the FI order with sequence "1" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	And the FI order with sequence "2" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	Then the limit order is not displayed anymore in FO Limit Orders tab
	And the limit order is displayed in History page with status "COMPLETED"

@TOM_2844 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: TR user executes a 2nd partial nominal amount for a FI Limit Order
	Given I have a GMSuser accepted FI Limit order with the following nominal values
	| Initial nominal | Executed nominal | Remaining nominal | 
	| 10000           | 3,000            | 7,000             | 
	And I open the FI Limit order from the Limit Orders tab
	When I fill in the Nominal Executed with the following value
	| New Executed nominal | Remaining nominal |
	| 5,000                | 2,000             |
	And I fill in the execution time 
	And I fill in the mandatory external ID as "test1234"
	Then I execute the FI request
	When the FI order with sequence "1" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	And the FI order with sequence "2" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	Then the limit order is still displayed in TR Limit Orders Tab
	When the FI order with sequence "1" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	And the FI order with sequence "2" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	Then the limit order is still displayed in FO Limit Orders tab
	And the limit order is displayed in History page with status "ORDER IN PLACE"

@TOM_2847 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: FO user can book a fully executed FI Limit Order
	Given I have a GMSuser fully Executed FI Limit order with the following details
	| Initial nominal | Executed nominal | Remaining nominal | direction | limit price | order type | Execution Price | External ID |
	| 1000            | 1000             | 0                 | Buy       | 78.563      | GTSV       | 78.563          | test1234    |
	And the user logs into the TOM application as a "GMSuser"
	And I open the Fixed Income page from the products menu
	And I open the fully executed order with sequence "1" from Today’s Requests
	And the limit Request Summary contains the correct details
	| SM ID    | Security name       | ISIN         | Maturity            | Coupon rate% | Nominal       | Limit Price | Limit Expiry Time | Channel   | Execution Price | Nominal Executed | Nominal Remaining |
	| 28092099 | Short.name 28092099 | ............ | 28 September 2099   | -            | Buy 1,000 USD | 78.563 USD  | 18:00:00          | Telephone | 78.563          | 1,000            | 0                 | 
	And the Customer Price is the same as Execution Price
	And I fill in the booking details
	| portfolio | 	price  	   |
	| 1         |	78.692     |
	When I book the order
	Then the order with sequence 1 is displayed in Today’s Requests with status "ERROR" or "OVERRIDES"
	And the user logs into the TOM application as a "TRuser"
	When the FI order with sequence "1" appears in the Processed tab with status "ERROR" or "OVERRIDES"

@TOM_2849 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: FO user can book a fully executed FI Limit Order request for New Security by specifying Security ID
	Given I have a GMSuser fully Executed FI Limit order with New Security the following details
	| Initial nominal | Executed nominal | Remaining nominal | direction | limit price | order type | Execution Price | External ID |
	| 10000           | 10000            | 0                 | Buy       | 78.563      | GTSV       | 68.333          | test1234    |
	And the user logs into the TOM application as a "GMSuser"
	And I open the Fixed Income page from the products menu
	And I open the fully executed order with sequence "1" from Today’s Requests
	And the limit Request Summary contains the correct details
	| SM ID | Security name | ISIN | Maturity | Coupon rate% | Nominal    | Limit Price | Limit Expiry Time | Channel   | Execution Price | Nominal Executed | Nominal Remaining |
	|       | testSecurity  |      | -        | -            | Buy 10,000 | 78.563      | 18:00:00          | Telephone | 68.333          | 10,000           | 0                 |
	And the Customer Price is the same as Execution Price
	Then the Security ID field is empty
	And the Security ISIN field is empty
	Given I fill in the booking details
	| portfolio | 	price  	   |
	| 1         |	68.567     |
	When I book the order
	Then a notification message is displayed "Please input a valid ISIN code or Security ID."	
	When I fill in the Security ID as "12345678" 
	Then the Security ISIN field is empty
	When I book the order
	And the FI order with sequence "1" is displayed in Today’s Requests with the status "ERROR" for GMSuser user type
	And the user logs into the TOM application as a "TRuser"
	And the FI order with sequence "1" appears in the Processed tab with the status "ERROR" 

@TOM_2848 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: FO user can book a partial executed FI Limit Order
	Given I have a GMSuser partial Executed FI Limit order with the following details
	| Initial nominal | Executed nominal | Remaining nominal | direction | limit price | order type | Execution Price | External ID |
	| 10000           | 3,000            | 7,000             | Buy       | 78.563      | GTSV       | 67.123          | test1234    |
	And the user logs into the TOM application as a "GMSuser"
	And I open the Fixed Income page from the products menu
	And I open the fully executed order with sequence "1" from Today’s Requests
	And the limit Request Summary contains the correct details
	| SM ID    | Security name       | ISIN         | Maturity            | Coupon rate% | Nominal        | Limit Price | Limit Expiry Time | Channel   | Execution Price | Nominal Executed | Nominal Remaining |
	| 28092099 | Short.name 28092099 | ............ | 28 September 2099   | -            | Buy 10,000 USD | 78.563 USD  | 18:00:00          | Telephone | 67.123          | 3,000            | 7,000             |
	And the Customer Price is the same as Execution Price
	When I book the order
	Then the order with sequence 1 is displayed in Today’s Requests with status "ERROR" or "OVERRIDES"
	And the user logs into the TOM application as a "TRuser"
	When the FI order with sequence "1" appears in the Processed tab with status "ERROR" or "OVERRIDES"

@TOM_2850 @TOM_2494 @Automated @RecommendedForAutomation @SmokeTest
Scenario: FO user can book a partial executed FI Limit Order request for New Security by specifying ISIN
	Given I have a GMSuser fully Executed FI Limit order with New Security the following details
	| Initial nominal | Executed nominal | Remaining nominal | direction | limit price | order type | Execution Price | External ID |
	| 10000           | 10000            | 0                 | Buy       | 78.563      | GTSV       | 68.333          | test1234    |
	And the user logs into the TOM application as a "GMSuser"
	And I open the Fixed Income page from the products menu
	And I open the fully executed order with sequence "1" from Today’s Requests
	And the limit Request Summary contains the correct details
	| SM ID | Security name | ISIN | Maturity | Coupon rate% | Nominal    | Limit Price | Limit Expiry Time | Channel   | Execution Price | Nominal Executed | Nominal Remaining |
	|       | testSecurity  |      | -        | -            | Buy 10,000 | 78.563      | 18:00:00          | Telephone | 68.333          | 10,000           | 0                 |
	And the Customer Price is the same as Execution Price
	Then the Security ID field is empty
	And the Security ISIN field is empty
	Given I fill in the booking details
	| portfolio | 	price  	   |
	| 1         |	68.567     |
	When I book the order
	Then a notification message is displayed "Please input a valid ISIN code or Security ID."	
	When I fill in the ISIN as "TST0123456789" 
	Then the Security ID field is empty
	When I book the order
	And the FI order with sequence "1" is displayed in Today’s Requests with the status "ERROR" for GMSuser user type
	And the user logs into the TOM application as a "TRuser"
	And the FI order with sequence "1" appears in the Processed tab with the status "ERROR" 
