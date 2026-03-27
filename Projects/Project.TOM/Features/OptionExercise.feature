Feature: Testing the Option Exercise Order

@TOM_4064 @TOM_4062 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: GMS user creates an FX SP Option Exercise order
    Given I have a "<user>" FX SP Option Exercise order 
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING" 

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4065 @TOM_4062 @Automated @RecommendedForAutomation
Scenario Outline: GMS user creates an FX FW Option Exercise order 
    Given I have a "<user>" FX FW Option Exercise order 
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING" 

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4066 @TOM_4062 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: GMS User is able to copy an option exercise order 
    Given I have a "<user>" FX SP Option Exercise order 
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING" 
	When I copy the order
	Then the FX SP Option Exercise request summary is filled in with the copied data

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4067 @TOM_4062 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: GMS User cancels an Option Exercise order  
    Given I have a "<user>" FX SP Option Exercise order 
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "PENDING" 
    When I open the order from the Today's Requests
	And I cancel the request
	Then the "<user>" order is displayed in the Today's Requests correctly with the status "CANCELLED" 
	Given the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When the order appears in the Processed tab with the status "CANCELLED" 

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4068 @TOM_4062 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user approves an order with counterparty yes
    Given I have a "<user>" FX SP Option Exercise order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I approve the option exercise order with the following details
	| Counterparty Booking | Counterparty ID         | 
	| Yes                  | 1234					 | 
	And the option exercise orders appears in the Processed tab with the status "ERROR" and correct departments
	And the FX SP order is displayed in Today’s Requests with the status "ERROR" for "<user>" user type

    Examples:
    | user    | 
    | GMSuser | 

@TOM_4069 @TOM_4062 @Automated @RecommendedForAutomation @SmokeTest
Scenario Outline: TR user approves an order with counterparty no
    Given I have a "<user>" FX SP Option Exercise order 
	And the FO user logs out of the application
	And the user logs into the TOM application as a "TRuser"
	When I approve the option exercise order with the following details
	| Counterparty Booking | Counterparty ID         | 
	| No                   | 1234					 | 
	And the option exercise orders appears in the Processed tab with the status "ERROR" and correct departments
	And the FX SP order is displayed in Today’s Requests with the status "ERROR" for "<user>" user type

    Examples:
    | user    | 
    | GMSuser | 