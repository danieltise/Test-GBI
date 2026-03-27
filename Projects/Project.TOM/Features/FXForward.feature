Feature: Testing the request rate and other operations for FX Forward
	
@ignore @TOM_1739 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO users cannot create FX Forward requests for US residence customers
    Given the user logs into the TOM application as a "<user>"
	And I open the FX Forward page from the products menu
	When I select a customer with United States residence from the customers list
	Then a popup is displayed ‘Due to Volcker Rule, you are not allowed to trade this product for selected customer’
	And the residence country is displayed in red color
	And I am not able to fill in the order details

	Examples:
	| user     |
	| GMSuser  |

@TOM_1740 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user creates FX Forward request
	Given the user logs into the TOM application as a "<user>"
	And I open the FX Forward page from the products menu
	When I select a customer
	And I fill in the order details with
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	Then default value date will appear as "1W"
    When I select the "current date" "<period>" as Value Date
	And I Request the rate
    Then the customer Rate Request should appear in the Today’s Request correctly

	Examples:
	| user      | period |
	| GMSuser   | 2W     |
	| GMSuser   | 1M     |

@TOM_2532 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can copy an FX FW order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	When I copy the order
	Then the FW request summary is filled in with the copied data

	Examples:
	| user      | 
	| GMSuser   | 

@TOM_1741 @TOM_1715 @RecommendedForAutomation
Scenario Outline: FO user creates FX Forward request with custom Value Date from calendar
    Given the user logs into the TOM application as a "<user>"
	And I open the FX Forward page from the products menu
    When I select a customer
	And I fill in the order details with
        | currency  | action     |  amount | type |                   
        | AUTTST    | Buy        |  150    | AUT  |
    When I select calendar date as Value Date
    And I Request the rate
    Then the customer Rate Request should appear in the Today’s Request correctly

    Examples:
    | user      |
    | GMSuser   |

@TOM_1894 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting the FW Rate/SW Point as a TR user for FX FW request
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |
	| GMSuser | SWPoint  | 1.123456 | 1,111.1100   | 1.234567 | 30         |

@TOM_3257 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting negative SW Point as a TR user for FX FW request
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint       | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | -1,000.123456 | 1.023444 | 30         |
	| GMSuser | SWPoint  | 1.123456 | -1,111.1100   | 1.012345 | 30         |

@TOM_3264 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Setting 0 value SW Point as a TR user for FX FW request
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Sell    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user      | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser   | FWRate   | 1.123456 | 0.0000       | 1.123456 | 30         |
	| GMSuser   | SWPoint  | 1.123456 | 0.0000       | 1.123456 | 30         |

@TOM_1896 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: Setting the FW Rate/SW Point as a TR user for FX FW request with JPY currency
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUDJPY   | Buy    | 150    | JPY  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate    | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 11.124691 | 30         |

@TOM_1898 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: Setting the FW Rate as a TR user for FX FW request with amended expiry time
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate    | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,111.1100   | 1.234567  | 360        |

@TOM_1899 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user responds with No Quote for FX FW request
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I respond with No Quote
	And the order appears in the Processed tab with the status "NO QUOTE"
	And the order is displayed in Today’s Requests with the status "NO QUOTE" for "<user>" user type

	Examples:
	| user    |
	| GMSuser |

@TOM_1900 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Expire Immediately the quotation for FX FW request
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the Quoted Rate should appear in the quoted tab correctly
	And I Expire Immediately the quotation
	And the order appears in the Processed tab with the status "RATE EXPIRED"
	And the order is displayed in Today’s Requests with the status "RATE EXPIRED" for "<user>" user type

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |

@TOM_1901 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user accepts quotation for FX Forward order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	Then the order should appear with "EXECUTED" status in Today's Requests
	When the Customer SP Rate has the same value as the Dealer SP rate

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |

@TOM_1902 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user cancels quotation for FX Forward order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I cancel the quoted rate
	Then the order should appear with "CANCELLED" status in Today's Requests

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |

@TOM_1904 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can requote a FX Forward order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I requote the order
	Then the order should appear with "CANCELLED" status in Today's Requests
	When the new order is displayed with the status "PENDING"
	And the user logs into the TOM application as a "TRuser"
	And the new order is displayed with the status PENDING

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |

@TOM_1903 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can modify a FX Forward order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I modify the quoted rate
	Then the order should appear with "CANCELLED" status in Today's Requests
	When I fill in the order details with
	| currency | action | amount | type |
	| EURUSD   | Sell   | 100    | USD  |
	And I select the "current date" "1M" as Value Date
	And I Request the rate
	And the new order is displayed with the status "PENDING"
	And the user logs into the TOM application as a "TRuser"
	And the new order is displayed with the status PENDING

	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1,000.123456 | 1.223468 | 30         |

@TOM_1905 @TOM_1715 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: FO user can book a FX Forward order
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| EURUSD   | Buy    | 150    | USD  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab  
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint     |
	| 1         | 1.123456         | 1.123678         | 2.2200              |
	When I book the quoted rate
	Then the order should appear with status "OVERRIDES" or "ERROR" in Today's Requests	
	
	Examples:
	| user    | Validate | SPRate   | SWPoint  | FWRate   | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1.123456 | 1.123568 | 30         |

@TOM_1906 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: FO user can book a FX Forward order with JPY currency
	Given I have a FX FW <user> pending order
	| currency | action | amount | type |
	| AUDJPY   | Buy    | 150    | JPY  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate   | CustomerFWRate   | CustomerSWPoint   |
	| 1         | 1.123456         | 1.135123         | 1.1667            |
	When I book the quoted rate
	Then the order should appear with "ERROR" status in Today's Requests
	
	Examples:
	| user    | Validate | SPRate   | SWPoint      | FWRate    | ExpiryTime |
	| GMSuser | FWRate   | 1.123456 | 1.123456     | 1.134691  | 30         |

@TOM_1907 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Forward when Currency sold is not Base Currency and the Strong amount is defined by user
	Given I have a FX FW <user> pending order
	| currency | action	   | amount     | type   |
	| EURUSD   | 	Buy    |	100     |	EUR  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate 
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate | CustomerFWRate| CustomerSWPoint    |
	| 1         | 1.1000         | 1.3000        | 2,000.000000       |
	Then the FW P/L is calculated as "FW P/L10.00 USD"
	 
	Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.1    | 1,000   | 1.2000 |  30        |

@TOM_1908 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Forward when Currency sold is not Base Currency and the Weak amount is defined by user
	Given I have a FX FW <user> pending order
	| currency | action	   | amount     | type   |
	| EURUSD   | 	Buy    | 	100     |  	USD  |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate 
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate | CustomerFWRate| CustomerSWPoint    |
	| 1         | 1.1000         | 1.3000        | 2,000.000000       |
	Then the FW P/L is calculated as "FW P/L7.69 USD"
	
	Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.1    | 1,000   | 1.2000 |  30        |

@TOM_1909 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Forward when Currency sold is Base Currency and the Strong amount is defined by user
	Given I have a FX FW <user> pending order
	| currency | action	   |  amount  |  type   |
	| EURUSD   | Sell      |  100     |  EUR    |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate | CustomerFWRate| CustomerSWPoint    |
	| 1         | 1.0000         | 1.1000        | 1,000.000000       |
	Then the FW P/L is calculated as "FW P/L10.00 USD"

	Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.1    | 1,000   | 1.2000 |  30        |

@TOM_1910 @TOM_1715 @Automated @RecommendedForAutomation
Scenario Outline: P/L calculation for FX Forward when Currency sold is Base Currency and the Weak amount is defined by user
	Given I have a FX FW <user> pending order
	| currency | action	   |  amount  |  type   |
	| EURUSD   | Sell      |  100     |  USD    |
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FX FW order from the Requests tab
	And I quote a SP Rate and validate "<Validate>" with "<SPRate>", "<SWPoint>", "<FWRate>", "<ExpiryTime>"
	And the order is displayed in Today’s Requests with the status "QUOTED" for "<user>" user type
	And I accept the quoted rate
	And I fill in booking details and validate Customer FW Rate
	| portfolio | CustomerSPRate | CustomerFWRate| CustomerSWPoint    |
	| 1         | 1.0000         | 1.1000        | 1,000.000000       |
	Then the FW P/L is calculated as "FW P/L9.09 USD"

	Examples:
	| user    | Validate | SPRate | SWPoint | FWRate | ExpiryTime |
	| GMSuser | FWRate   | 1.1    | 1,000   | 1.2000 |  30        |

