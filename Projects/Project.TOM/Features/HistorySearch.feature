Feature: Testing the history search filters

@TOM_1744 @TOM_1715 @TOM_1911 @Automated @RecommendedForAutomation
Scenario Outline: Users can search orders from History page by using Product type
	Given I am logged into TOM as a "<user>"
	And I open the History page from the menu
	And I search for orders with "<product type>" Product type and "<user>" User Type
	Then the search results display only "<product type>" orders

	Examples:
	| user      | product type |
	| GMSuser   | FX SP        |
	| CMuser    | FX SW        |
	| TF1user   | FX SP        |	                     
	| TF2user   | FX FW        |          
	| TF3user   | FX SW        |          
	| MOuser    | FX SP        |          
	| CSuser    | FX FW        |             
	| CCDuser   | FX SW        |         
	| TBOuser   | FX SP        |        
	| Audituser | FX SP        |  