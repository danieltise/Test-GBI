Feature: Testing the request rate for FX Swap

@TOM_1912 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users cannot create FX Swap requests for US residence customers
    Given the user logs into the TOM application as a "<user>"
    And I open the FX Swap page from the products menu
    When I select a customer with United States residence from the customers list
    Then a popup is displayed ‘Due to Volcker Rule, you are not allowed to trade this product for selected customer’
    And the residence country is displayed in red color
    And I am not able to fill in the order details

    Examples:
    | user      |
    | GMSuser   |

@TOM_1913 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates FX Swap request
    Given the user logs into the TOM application as a "<user>"
    And I open the FX Swap page from the products menu
    When I select a customer
    And I fill in the order details with (for FX SW)
        | currency   |  action   |  amount   |  type |
        | AUTTST     |  Buy      |  150      |  AUT  |
    Then default SP Value Date will appear as "T+0"
    And default FW Value Date will appear as "O/N"
    When I select "current date" "<FW period>" as FW Value Date
    And I select "current date" "<SP period>" as SP Value Date
    And I Request the rate
    Then the customer Rate Request should appear in the Today’s Request correctly

    Examples:
    | user      | SP period     |    FW period     |
    | GMSuser   | T+0           |    O/N           |
    | GMSuser   | T+1           |    1W            |          
    | GMSuser   | T+2           |    2W            |         
    | GMSuser   | T+0           |    1M            |

@TOM_2533 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can copy an FX SW order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	When I copy the order
	Then the SW request summary is filled in with the copied data

	Examples:
	| user      | 
	| GMSuser   | 
 

@TOM_1914 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: FO user creates FX Swap request with custom Value Dates from calendar
    Given the user logs into the TOM application as a "<user>"
    And I open the FX Swap page from the products menu
    When I select a customer
    And I fill in the order details with (for FX SW)
    | currency  | action     |  amount | type |                   
    | AUTTST    | Buy        |  150    | AUT  |
    When I select calendar date as FW Value Date
    And I select calendar date as SP Value Date
    And I Request the rate
    Then the customer Rate Request should appear in the Today’s Request correctly

    Examples:
    | user      |
    | GMSuser   |

@TOM_1917 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: FO user creates FX Swap request with SP Value Date greater or equal to FW Value Date
    Given the user logs into the TOM application as a "<user>"
    And I open the FX Swap page from the products menu
    When I select a customer
    And I fill in the order details with (for FX SW)
    | currency  | action    | amount | type  |                    
    | AUTTST    | Buy       | 150    | AUT   |
    And I select SP Value Date after FW Value Date
    Then a popup is displayed “Forward value date should be greater than spot value date.”
    And I cannot request the rate

    Examples:
    | user      |
    | GMSuser   |

@TOM_1918 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting the FW Rate/SW Point as a TR user for FX SW request
    Given I have a FX SW <user> pending order
    | currency | action | amount | type |
    | AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
    And the user logs into the TOM application as a "TRuser"
    When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
    And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |
	| GMSuser | SWPoint  | 1.123456 | 1,111.1100   | 1.234567 | 30         | 

@TOM_3266 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting negative SW Point as a TR user for FX SW request
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | -1,000.123456 | 1.023444 | 30        |
	| GMSuser | FWRate   | 1.123456 | -1,111.1100   | 1.012345 | 30        |

@TOM_3269 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting 0 value SW Point as a TR user for FX SW request
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 0.0000  | 1.123456 | 30         |
	| GMSuser | SWPoint  | 1.123456 | 0.0000  | 1.123456 | 30         |

@TOM_1920 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: Setting the FW Rate/SW Point as a TR user for FX SW request with JPY currency
    Given I have a FX SW <user> pending order
    | currency | action | amount | type |
    | AUDJPY   | Buy    | 150    | JPY  |
	And the FO user logs out of the application
    And the user logs into the TOM application as a "TRuser"
    When I open the FX SW order from the Requests tab 
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
    And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate    | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 11.124691 | 30         |
	| GMSuser | SWPoint  | 1.123456 | 11.1111      | 1.234567  | 30         |

@TOM_1922 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting the FW Rate/SW Point as a TR user for FX SW request with amended expiry time
    Given I have a FX SW <user> pending order
    | currency | action | amount | type |
    | AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
    And the user logs into the TOM application as a "TRuser"
    When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
    And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1923 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user responds with No Quote for FX SW request
    Given I have a FX SW <user> pending order
    | currency | action | amount | type |
    | AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
    And the user logs into the TOM application as a "TRuser"
    When I open the FX SW order from the Requests tab
    And I respond with No Quote
    And the order appears in the Processed tab with the status "NO QUOTE"
    And the SW order is displayed in Today’s Requests with the status "NO QUOTE" for "<user>" user type

    Examples:
    | user    |
    | GMSuser |

@TOM_1924 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Expire Immediately the quotation for FX SW request
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab 
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the Quoted Rate should appear in the quoted tab correctly
	And I Expire Immediately the quotation
	And the order appears in the Processed tab with the status "RATE EXPIRED"
    And the SW order is displayed in Today’s Requests with the status "RATE EXPIRED" for "<user>" user type

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1925 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user accepts quotation for FX Swap order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	Then the order should appear with "EXECUTED" status in Today's Requests
	When the Customer SP Rate has the same value as the Dealer SP rate

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1926 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user cancels quotation for FX Swap order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I cancel the quoted rate
	Then the order should appear with "CANCELLED" status in Today's Requests

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1928 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can requote a FX Swap order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I requote the order
	Then the order should appear with "CANCELLED" status in Today's Requests
	When the new order is displayed with the status "PENDING"
	And the user logs into the TOM application as a "TRuser"
	And the new order is displayed with the status PENDING

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1927 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can modify a FX Swap order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I modify the quoted rate
	Then the order should appear with "CANCELLED" status in Today's Requests
    When I fill in the order details with (for FX SW)
	| currency | action | amount | type |
	| AUTTST   | Sell   | 100    | AUT  |
    When I select "current date" "1M" as FW Value Date
    And I select "current date" "T+2" as SP Value Date
	And I Request the rate
	When the new order is displayed with the status "PENDING"
	And the user logs into the TOM application as a "TRuser"
	And the new order is displayed with the status PENDING

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 360        |

@TOM_1929 @TOM_1911 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can book a FX Swap order
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| EURUSD   | Buy    | 150    | USD  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab 
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.123456         | 1.12351          | 0.5400              |
	When I book the quoted rate
	Then the order should appear with "ERROR" status in Today's Requests

    Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1.123456     | 1.123568 | 360        |

@TOM_1930 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: FO user can book a FX Swap order with JPY currency
	Given I have a FX SW <user> pending order
	| currency | action | amount | type |
	| AUDJPY   | Buy    | 150    | JPY  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint   |
	| 1         | 1.123456         | 1.134688         | 1.1232            |
	When I book the quoted rate
	Then the order should appear with "<status>" status in Today's Requests
	
	Examples:
	| user    | status | Validate | SPRate   | SWPoint      | FWRate    | ExpiryTime |
	| GMSuser | ERROR  | FWRate   | 1.123456 | 1.123456     | 1.134691  | 30         |
	| GMSuser | ERROR  | SWPoint  | 1.123456 | 1.1235       | 1.134691  | 30         |

@TOM_1931 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Swap when selected Currency of amount is Base Currency and the Currency sold in 2nd leg is Base Currency
	Given I have a FX SW <user> pending order
	| currency   | action   | amount    | type   |
	| EURUSD 	 |  Buy     | 	100     |  	EUR  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.2000           | 1.2500           | 500.000000          |
	Then the FW P/L is calculated as "SW P/L5.00 USD"
	
    Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.2    | 1,000   | 1.3000 | 30         |

@TOM_1932 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Swap when selected Currency of amount is Base Currency and the Currency sold in 2nd leg is not Base Currency
	Given I have a FX SW <user> pending order
	| currency   | action   | amount    | type   |
	| EURUSD 	 |  Sell    | 	100     |  	EUR  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.2000           | 1.3500           | 1,500.000000        |
	Then the FW P/L is calculated as "SW P/L5.00 USD"

    Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.2    | 1,000   | 1.3000 | 30         |

@TOM_1933 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Swap when selected Currency of amount is not Base Currency and the Currency sold in 2nd leg is Base Currency
	Given I have a FX SW <user> pending order
	| currency   | action   | amount    | type   |
	| EURUSD 	 |  Buy     | 	100     |  	USD  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.2000           | 1.2500           | 500.000000          |
	Then the FW P/L is calculated as "SW P/L3.08 EUR"
	
    Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.2    | 1,000   | 1.3000 | 30         |

@TOM_1934 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Swap when selected Currency of amount is NOT Base Currency and the Currency sold in 2nd leg is NOT Base Currency
	Given I have a FX SW <user> pending order
	| currency   | action   | amount    | type   |
	| EURUSD 	 |  Sell    | 	100     |  	USD  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX SW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the SW order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details validate Customer FW Rate for FX SW
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.2000           | 1.3500           | 1,500.000000        |
	Then the FW P/L is calculated as "SW P/L2.85 EUR"
	
    Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.2    | 1,000   | 1.3000 | 30         |
