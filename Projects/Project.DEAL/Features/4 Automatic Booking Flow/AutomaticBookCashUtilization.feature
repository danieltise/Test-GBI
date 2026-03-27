Feature: AutomaticBookCashUtilization

Scenario Outline: 1 CS Authorizer automatically books an utilization request
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks for automatic booking
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | APPROVED   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | PROGRESS   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	When I press on Approve
	And the task is displayed in BO dashboard with department status 'PENDING', general status 'OVERRIDES' and '-' as assignee
	And I select the request from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I check the overrides 'without TDD checks'
	And I press on Approve
	Then the task is displayed in BO dashboard with department status 'BOOKED', general status 'BOOKED' and 'DealCS_Auth' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'BOOKED'

	Examples:
		| FO user | FO department | Status   | BO user     |
		| DealCL  | CL            | PROGRESS | DealCS_Auth |
		| DealTF1 | TF1           | PROGRESS | DealCS_Auth |

Scenario Outline: 2 Automatically book an utilization with TDD checks
	Given I am logged into DEAL application as '<User>'
	And I open the New Utilization popup
	And I fill in the Customer as "CLM432063"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product        | TRM Category  |
		| 100000      | EUR      | Warehouse Receipt Loan | 13.Murabaha E |
	And I fill in the Line Code for automatic booking
	And I fill in Sold Amount and CCY
	And I fill in the Pricing Information
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I fill in the Drawdown Account No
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
	And I am logged into DEAL application as '<CS_Input User>'
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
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
	And I am logged into DEAL application as '<CS_Auth User>'
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I press on Approve
	And I select the request for automatic booking from the BO Dashboard
	And I edit the request for automatic booking from the BO Dashboard
	And I assign to me the request
	And I check the overrides 'with TDD checks'
	And I press on Approve
	Then the autom book task is displayed in BO dashboard with department status 'BOOKED', general status 'BOOKED' and 'DealCS_Auth' as assignee

	Examples:
		| User   | Department Code | CCD User | CS_Input User | BSS User | CS_Auth User |
		| DealCLS| 123             | DealCCD  | DealCS_Input  | DealBSS  | DealCS_Auth  |