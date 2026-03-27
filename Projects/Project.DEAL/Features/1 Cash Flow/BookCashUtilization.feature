Feature: BookCashUtilization

@GC_1233 @GC_1231 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer books an approved utilization request
	Given I have a '<FO department>' 'cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | APPROVED   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | APPROVED   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as 'DealCS_Auth'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press Mark as booked
	And I fill in the T24 ID as 'LD123456'
	When I Confirm Booking
	Then the task is displayed in BO dashboard with department status 'BOOKED', general status 'BOOKED' and 'DealCS' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'BOOKED'

	Examples:
		| FO user | FO department |
		| DealCL  | CL            |
		| DealCM  | CM            |

@GC_1234 @GC_1231 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer cannot manually book a request without T24 ID
	Given I have a '<FO department>' 'cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | APPROVED   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | APPROVED   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as 'DealCS_Auth'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press Mark as booked
	Then Confirm Booking is not active

	Examples:
		| FO user | FO department |
		| DealCM  | CM            |
		| DealCL  | CL            |

@GC_1232 @GC_1231 @Automated @RecommendedForAutomation
Scenario Outline: Only CS Authorizer can book a utilization request
	Given I have a '<FO department>' 'cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | APPROVED   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | APPROVED   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	When I edit the request from the BO Dashboard
	Then Mark as booked is not available

	Examples:
		| FO department | BO user      |
		| TF1           | DealCCD      |
		| CL            | DealCFI      |
		| CM            | DealCCD      |
		| CLS           | DealBSS      |
		| TF2           | DealCS_Input |