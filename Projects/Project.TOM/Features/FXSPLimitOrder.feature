Feature: Testing the FX SP Limit Order

@TOM_3156 @TOM_3155 @Automated @RecommendedForAutomation
Scenario Outline: FO user creates an FX SP Limit order with a decision maker
    Given the user logs into the TOM application as a "<user>"
    When I select a customer with a decision maker
    And I select a "<decision maker>" decision maker
	And I fill in the order details with
	| currency | action | amount | type |
	| AUTTST   | Buy    | 150    | TST  |
    And I select type of FX SP order as "Limit"
	And I fill the FX SP order details with "<limit rate>"
	And I select the Order Type as "GGTV"
	And I select "NO" for Ancillary Service
	And I place the order
    Then the FX SP Request should appear in the Today’s Request correctly
	Given the user logs into the TOM application as a "TRuser"
	Then the FX SP order is displayed in Requests tab as "Limit"

    Examples:
    | user    | decision maker                  | limit rate |
    | GMSuser | DECISION MAKER CREATED FOR MERT | 87.56      |

@TOM_4033 @TOM_4031 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: Check FX SP Limit order details in TR screen
    Given I have a "<user>" FX SP Limit order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	Then the Customer Order Details FX SP Limit Order contains the correct details

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4035 @TOM_4031 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR User rejects an FX SP Limit order 
    Given I have a "<user>" FX SP Limit order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FI order from the Requests tab 
	And I Reject the quotation
	And the order appears in the Processed tab with the status "REJECTED"
	And the FX SP order is displayed in Today’s Requests with the status "REJECTED" for "<user>" user type

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4037 @TOM_4031 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR User accepts an FX SP Limit order  
    Given I have a "<user>" FX SP Limit order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FI order from the Requests tab 
	And I respond with Accept
	And the FX SP order appears in the Limit Orders tab
	And the FX SP Limit order is displayed in Limit Orders for "<user>" user type	
    Then the order should appear with "ORDER IN PLACE" status in History

    Examples:
    | user    | 
    | GMSuser |

@TOM_4034 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validate the counterparty field for FX SP Limit orders   
    Given I have a "<user>" FX SP Limit order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I open the FI order from the Requests tab
	And I validate the max length of the Counterparty field to "4" characters

    Examples:
    | user    |
    | GMSuser |

@TOM_4061 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validate execution time for FX SP  Limit orders  
	Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 150    | TST         | TP   | 87.56      | GGTV       |
	When I fill in the execution time after one hour
	Then I execute the FI request
	And a warning message is displayed "The execution date and time should be between or equal to Order Date and Today. Please input a valid date and time."	

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4054 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validation for Execution Rate field (max 4 integers and 8 decimals) 
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 150    | TST         | TP   | 87.56      | GGTV       |
	Then I validate the max length of the Execution Rate field to "14" characters

    Examples:
    | user    |
    | GMSuser |

@TOM_4057 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validate calculation of the Remaining amount for an FX SP Limit order  
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	|Execution Rate |Executed Amount |Counterparty |
	|1.19           |100             |1234         |
	Then I validate the Remaining Amount to "<Remaining Amount>"

    Examples:
    | user    | Remaining Amount |
    | GMSuser | 900.00           |

@TOM_4055 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Executed amount will be defaulted to the remaining amount for an FX SP Limit order   
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 900    | TST         | TP   | 1.19       | GTC        |
	Then I validate the Executed Amount to "<Executed Amount>"

    Examples:
    | user    | Executed Amount |
    | GMSuser | 900.00          |

@TOM_4044 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validate the Execution rate for T/P limit orders and BUY direction   
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	|Execution Rate |Executed Amount |Counterparty |
	|1.20           |500             |1234         |
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Execution Rate higher than Limit Rate. Please input a valid rate."	

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4046 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: TR User can’t enter a lower execution rate for T/P orders and SELL direction    
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Sell      | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	|Execution Rate |Executed Amount |Counterparty |
	|1.18           |500             |1234         |
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Execution Rate lower than Limit Rate. Please input a valid rate."	

    Examples:
    | user    | 
    | GMSuser |

@TOM_4056 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: Validate TR Execution amount versus Remaining amount for an FX SP Limit order    
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Sell      | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	| Execution Rate | Executed Amount | Counterparty |
	| 1.19           | 1,001.000000    | 1234         |
	Then I execute the FI request
	And a warning message is displayed "You are not allowed to input the Executed Amount higher than Initial and/or Remaining Amount. Please input a valid Amount."	

    Examples:
    | user    | 
    | GMSuser |

@TOM_4060 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: TR user cancels an FX SP Limit order   
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Sell      | 1000   | TST         | TP   | 1.19       | GTC        |
	When I cancel the FI request
	And the order appears in the Processed tab with the status "CANCELLED"
	And the FX SP order is displayed in Today’s Requests with the status "CANCELLED" for "<user>" user type
    Then the order should appear with "COMPLETED" status in History

    Examples:
    | user    | 
    | GMSuser |

@TOM_4058 @TOM_4031 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR User fully executes an FX SP Limit order   
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Sell      | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	| Execution Rate | Executed Amount | Counterparty |
	| 1.19           | 1,000.000000    | 1234         |
	Then I execute the FX SP request
	When the order appears in the Processed tab with the status "EXECUTED"
	And the FX SP order is displayed in Today’s Requests with the status "EXECUTED" for "<user>" user type
    Then the order should appear with "COMPLETED" status in History

	Examples:
    | user    | 
    | GMSuser |

@TOM_4059 @TOM_4031 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR User partially executes an FX SP Limit order    
    Given I have an accepted "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Sell      | 1000   | TST         | TP   | 1.19       | GTC        |
	And I fill the execution details with the following values
	| Execution Rate | Executed Amount | Counterparty |
	| 1.19           | 200.000000      | 1234         |
	Then I execute the FX SP request
	When the order with sequence "1" appears in the Processed tab with the status "PARTIAL EXECUTED" 
	And the order with sequence "1" is displayed in Today’s Requests with the status "PARTIAL EXECUTED" for GMSuser user type
	Then the order should appear with "ORDER IN PLACE" status in History

	Examples:
    | user    | Remaining Amount |
    | GMSuser | 800.00           |

@TOM_4038 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: TR user approves a cancellation request  
	Given I have a pending cancellation "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 1000   | TST         | TP   | 1.19       | GTC        |
	When I approve the cancellation request
	And the order with sequence "1" appears in the Processed tab with the status "CANCELLED" 
	And the order with sequence "1" is displayed in Today’s Requests with the status "CANCELLED" for GMSuser user type
	Then the order should appear with "COMPLETED" status in History

	Examples:
    | user    | 
    | GMSuser |

@TOM_4040 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: TR user rejects a cancellation request  for an FX SP Limit Order  
	Given I have a pending cancellation "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 1000   | TST         | TP   | 1.19       | GTC        |
	When I Reject the quotation
	Then the limit order is still displayed in TR Limit Orders Tab
	And the FX SP limit order is still displayed in FO Limit Orders tab

	Examples:
    | user    | 
    | GMSuser |

@TOM_4039 @TOM_4031 @Automated @RecommendedForAutomation
Scenario Outline: GMS user cancels the cancellation request for FX SP Limit Order  
	Given I have a pending cancellation "<user>" FX SP Limit order with the following details
	| currency | direction | amount | type amount | type | limit rate | order type |
	| AUTTST   | Buy       | 1000   | TST         | TP   | 1.19       | GTC        |
	When I Cancel the cancellation request
	Then the FX SP limit order is still displayed in FO Limit Orders tab
	And the user logs into the TOM application as a "TRuser"
	And the limit order is still displayed in TR Limit Orders Tab

	Examples:
    | user    | 
    | GMSuser |