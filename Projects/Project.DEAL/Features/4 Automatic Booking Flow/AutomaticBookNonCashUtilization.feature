Feature: AutomaticBookNonCashUtilization

@TestRun
Scenario Outline: Automatically book an utilization with TDD checks
	Given I am logged into DEAL application as '<User>'
	And I open the New Utilization popup
	And I select the non-cash transaction type
	And I fill in the Customer as "CLM432063"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product		 | TRM Category  |
		| 100000      | EUR      | Import L/C Acceptance | 13.Murabaha E |
	And I fill in the Line Code for automatic booking
	And I fill in a Supplier
	And I fill in Sold Amount and CCY
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I fill in the Registry Code for automatic booking
	When I Save the Utilization Request details
	And I press on TDD checks button
	And I open the Departments tab
	And I submit the request
	And I press Continue button
	And I logout from DEAL application
	And I am logged into DEAL application as '<CCD User>'
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	And I press on Approve
	And I logout from DEAL application
	And I am logged into DEAL application as '<TFS_Input User>'
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I fill in the mandatory non-cash information
	And I press on TDD checks button
	And I press on Input done
	And I continue with the CATS missing information
	And I logout from DEAL application
	And I am logged into DEAL application as '<BSS User>'
	And I select the TDD tab in dashboard
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I open the TDD Checks tab
	And I press on Approve
	And I logout from DEAL application
	And I am logged into DEAL application as '<TFS_Auth User>'
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I press on Approve
	And I continue with the CATS missing information
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I check the overrides for non-cash
	And I press on Approve
	Then the autom book task is displayed in BO dashboard with department status 'BOOKED', general status 'BOOKED' and 'DealTFS_Auth' as assignee

	Examples:
		| User   | Department Code | CCD User | TFS_Input User | BSS User | TFS_Auth User |
		| DealCLS| 123             | DealCCD  | DealTFS_Input  | DealBSS  | DealTFS_Auth  |