Feature: Testing the FI Market Order

@TOM_2135 @TOM_2494 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user cannot create Fixed Income Order requests for US residence customers
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer with United States residence from the customers list
    Then a popup is displayed ‘Due to Volcker Rule, you are not allowed to trade this product for selected customer’
    And the residence country is displayed in red color
    And I am not able to fill in the FI order details

    Examples:
    | user      |
    | GMSuser   |

@TOM_2136 @TOM_2494 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: Check that FO user cannot select a security with price type UNIT from the security list
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I search for a security with price type "ame change" in the Security list
    Then the security "ame change" is not found

    Examples:
    | user      |
    | GMSuser   |
		
@TOM_2140 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Check the default value date for securities
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" in the Security list
    Then I validate the "current date" "T+2" as Value Date

    Examples:
    | user    | security            | 
    | GMSuser | Short.name 28092099 |

@TOM_2137 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates a FI Market order by searching for security by security name, SM ID or ISIN
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select the "<period>" as FI Value Date
	And I request the price
    Then the FI Request should appear in the Today’s Request correctly
	And I open the FI page from the "TRuser" menu
	And the FI order is displayed in Requests tab as "Indicative"

    Examples:
    | user    | security          | security name       | nominal | direction | period |
    | GMSuser | 28092099          | Short.name 28092099 | 100     | Buy       | T+1    |
    | GMSuser | ............      | Short.name 28092099 | 100     | Sell      | T+2    |
    | GMSuser | 28092099          | 28092099            | 100     | Buy       | T+3    |

@TOM_2138 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates a FI Market order with security details in free text format (max 150 characters)
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select a New Security "testSecurity"
	And I fill in the FI order details with "<nominal>" and "<direction>"
    Then I validate the "current date" "T+2" as Value Date
    When I select current calendar day as FI Value Date
	And I request the price
    Then the FI Request should appear in the Today’s Request correctly
	And I open the FI page from the "TRuser" menu
	And the FI order is displayed in Requests tab as "Indicative"

    Examples:
    | user    | nominal | direction |
    | GMSuser | 100     | Buy       |
    | GMSuser | 100     | Sell      |

@TOM_2149 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user gives No Quote for a FI Market Order request
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When I open the FI order from the Requests tab
	And I respond with No Quote
	And the FI order appears in the Processed tab with the status "NO QUOTE"
	And the FI order is displayed in Today’s Requests with the status "NO QUOTE" for "<user>" user type

	Examples:
	| user    |
	| GMSuser |

@TOM_2148 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user quotes a FI Market Order request
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order with "<custom value date>" and "<indicativePrice>" and "<expiryTime>"
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | custom value date | indicativePrice | expiryTime |
	| GMSuser | Yes               | 1.440           | 360        |
	| GMSuser | No                | 1.12345678      | 180        |
		 
@TOM_2150 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user expires immediately a FI Market Order quotation
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order with "<custom value date>" and "<indicativePrice>" and "<expiryTime>"
	When the Quoted Rate should appear in the quoted tab correctly
	And I Expire Immediately the quotation
	And the FI order appears in the Processed tab with the status "RATE EXPIRED"
	And the FI order is displayed in Today’s Requests with the status "RATE EXPIRED" for "<user>" user type

	Examples:
	| user    | custom value date | indicativePrice | expiryTime |
	| GMSuser | Yes               | 1.440           | 360        |
	| GMSuser | No                | 1.12345678      | 180        |

@ignore
@TOM_2142 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user cannot create FI Market order with value date larger than T+15
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select a New Security "testSecurity"
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select date T + "15" as FI Value Date
	And I request the price
	Then a popup is cancelled "You are not allowed to select a date higher that 15 days. Please input a valid value date."
	When I select date T + "4" as FI Value Date
	And I request the price
    Then the FI Request should appear in the Today’s Request correctly
	And I open the FI page from the "TRuser" menu
	And the FI order is displayed in Requests tab as "Indicative"

    Examples:
    | user    | nominal | direction | 
    | GMSuser | 100     | Buy       | 

@TOM_2258 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: Check modified value date color for a FI Market Order quotation
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the Quoted Rate should appear in the quoted tab correctly
	And the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	Then the modified value date is displayed in Request Summary with Red color
    And the modified value date for the order is displayed with Red color in Today’s Requests

	Examples:
	| user    |
	| GMSuser |

@TOM_2143 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Checking the Request Summary fields for a FI Market order request
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select the "<period>" as FI Value Date
	Then the Request Summary contains the correct details
	| SM ID    | Security name       | ISIN         | Maturity          | Coupon rate% | Nominal     | Value date | Channel   |
	| 28092099 | Short.name 28092099 | ............ | 28 September 2099 | -            | Buy 100 USD | T+3        | Telephone |

    Examples:
    | user    | security          | security name     | nominal | direction | period |
    | GMSuser | 28092099          | 28092099          | 100     | Buy       | T+3    |

@TOM_2144 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can copy a FI Market order
	Given I have a "<user>" FI Market order
	When I copy the order
	Then the FI request summary is filled in with the copied data

	Examples:
	| user    |
	| GMSuser |

@TOM_2151 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: Check customer order details in TR Inbox page for new security
    Given I have a "<user>" FI Market order with new security "testSecurity"
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And the Customer Order Details FI contains the correct details for new security

	Examples:
	| user    |
	| GMSuser |

@TOM_3711 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: Check customer order details in TR Inbox page for existing security
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And the Customer Order Details FI contains the correct details 

	Examples:
	| user    |
	| GMSuser |

@TOM_2259 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user cancels a FI Market Order quoted price
	Given I have a "<user>" FI Market order
	And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the Quoted Rate should appear in the quoted tab correctly
	And the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I cancel the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "CANCELLED"	
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears in the Processed tab with the status "CANCELLED"

	Examples:
	| user    |
	| GMSuser |

@TOM_2147 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: FO user Cancels a FI Market request before submitting 
    Given the user logs into the TOM application as a "<user>"
    And I open the Fixed Income page from the products menu
    When I select a customer
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select the "<period>" as FI Value Date
	And I cancel the request
	Then the FI Request summary fields will be empty

    Examples:
    | user    | security          | security name     | nominal | direction | period |
    | GMSuser | 28092099          | 28092099          | 100     | Buy       | T+1    |

@TOM_2145 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user Cancels a FI Market request after submitting 
    Given I have a "<user>" FI Market order
    When I open the order from the Today's Requests
	And I cancel the request
	And the FI quoted order is displayed in Today’s Requests with the status "CANCELLED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears in the Processed tab with the status "CANCELLED"

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2257 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: FO user accepts a FI Market Order quotation 
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the FI order is displayed in Requests tab as "Accepted"

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2261 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can Requote a FI Market Order quotation 
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I requote the order
	And the FI quoted order is displayed in Today’s Requests with the status "CANCELLED"
	And the new FI order is displayed with the status "PENDING"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the new FI order is displayed in Requests tab as "Indicative" 

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2263 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user cancels an accepted FI Market Order request 
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order 
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When I cancel the FI request
	And the FI order appears in the Processed tab with the status "CANCELLED"
	And the FI order is displayed in Today’s Requests with the status "CANCELLED" for "<user>" user type

    Examples:
    | user    | 
    | GMSuser | 

@TOM_2260 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: FO user can modify a FI Market Order quotation 
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order 
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I modify the quoted rate
    And the FI quoted order is displayed in Today’s Requests with the status "CANCELLED"
	And I clear the security field
	And I select the security "<security>" ("<security name>") in the Security list
	And I fill in the FI order details with "<nominal>" and "<direction>"
    And I select the "<period>" as FI Value Date
	And I request the price
	And the new FI order is displayed with the status "PENDING"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the new FI order is displayed in Requests tab as "Indicative"

    Examples:
    | user    | security | security name       | nominal | direction | period |
    | GMSuser | 01022023 | Short.name 01022023 | 123     | Sell      | T+1    |

@TOM_2262 @TOM_2134 @Automated @RecommendedForAutomation
Scenario Outline: TR user executes an accepted FI Market Order request 
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the FI order is displayed in Requests tab as "Accepted"
	And I "<Change Value Date>" the Value Date
	And I fill in FI accepted order details 
	| executionPrice | tradingVenue | externalID |
	| 12.23516238    | BMTF         | 1          |     
	And I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type
    Then the modified value date for the order is displayed with Red color in Today’s Requests for "<Change Value Date>"

    Examples:
    | user    | Change Value Date |
    | GMSuser | Yes               |
    | GMSuser | No                |

@TOM_2351 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can book a FI Market Order request
    Given I have a "<user>" FI Market order
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 1.12345678       | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the FI order is displayed in Requests tab as "Accepted"
	And I "<Change Value Date>" the Value Date
	And I fill in FI accepted order details 
	| executionPrice | tradingVenue | externalID |
	| 12.23516238    | BMTF         | 1          |    
	And I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type
	And the Indicative Price and Execution Price are correctly displayed
	| indicativePrice  | executionPrice  | 
	| 1.12345678       | 12.23516238     |
	And the Customer Price is the same as Execution Price
	| customerPrice |
	| 12.23516238   |
	And I book the quoted rate
	Then the FI order should appear with status "ERROR" or "FINALIZED" in Today's Requests
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears  with the status "ERROR" or "FINALIZED" in the Processed tab

    Examples:
    | user    | Change Value Date |
    | GMSuser | Yes               |

@TOM_2353 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can book a FI Market Order request for New Security by specifying ISIN
    Given I have a "<user>" FI Market order with new security "testSecurity"
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 78.12345678      | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the FI order is displayed in Requests tab as "Accepted"
	And I "<Change Value Date>" the Value Date
	And I fill in FI accepted order details 
	| executionPrice | tradingVenue | externalID |
	| 78.12345678    | BMTF         | 1          |    
	And I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type
	And the Indicative Price and Execution Price are correctly displayed
	| indicativePrice | executionPrice |
	| 78.12345678     | 78.12345678    |
	And the Customer Price is the same as Execution Price
	| customerPrice |
	| 78.12345678   |
	And I fill in the booking details for FI Market
	| portfolio | customerPrice |
	| 1         | 78.12345678   |
	Then The Book button is disabled
	When I fill in the ISIN as "TS0123456789"
	And Security ID is empty 
	And I book the quoted rate
	Then the FI order should appear with status "ERROR" or "FINALIZED" in Today's Requests
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears  with the status "ERROR" or "FINALIZED" in the Processed tab

    Examples:
    | user    | Change Value Date |
    | GMSuser | Yes               |

@TOM_2352 @TOM_2134 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can book a FI Market Order request for New Security by specifying Security ID
    Given I have a "<user>" FI Market order with new security "testSecurity"
    And the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	And I quote the FI order
	| indicativePrice  | expiryTime  | 
	| 78.12345678      | 180         | 
	When the FI order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And the FI quoted order is displayed in Today’s Requests with the status "ACCEPTED"
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
    And the FI order is displayed in Requests tab as "Accepted"
	And I "<Change Value Date>" the Value Date
	And I fill in FI accepted order details 
	| executionPrice | tradingVenue | externalID |
	| 78.12345678    | BMTF         | 1          |    
	And I execute the FI request
	When the FI order appears in the Processed tab with the status "EXECUTED"
	And the FI order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type
	And the Indicative Price and Execution Price are correctly displayed
	| indicativePrice | executionPrice |
	| 78.12345678     | 78.12345678    |
	And the Customer Price is the same as Execution Price
	| customerPrice |
	| 78.12345678   |
	And I fill in the booking details for FI Market
	| portfolio | customerPrice |
	| 1         | 78.12345678   |
	Then The Book button is disabled
	When I fill in the Security ID as "12345678"
	And Security ISIN is empty 
	And I book the quoted rate
	Then the FI order should appear with status "ERROR" or "FINALIZED" in Today's Requests
	Given the FO user logs out of the application
	Then I open the FI page from the "TRuser" menu
	When the FI order appears  with the status "ERROR" or "FINALIZED" in the Processed tab

    Examples:
    | user    | Change Value Date |
    | GMSuser | Yes               |