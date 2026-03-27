Feature: BookNonCashUtilization

Scenario Outline: TFS Authorizer books an approved utilization request
	Given I have a '<FO department>' 'trade finance' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee     | InputtedBy    |
		| BSS        | APPROVED   | DealBSS      |               |
		| CCD        | APPROVED   | DealCCD      |               |
		| CFI        | APPROVED   | DealCFI      |               |
		| TFS        | APPROVED   | DealTFS_Auth | DealTFS_Input |
	And I am logged into DEAL application as 'DealTFS_Auth'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press Mark as booked
	When I Confirm Booking
	Then the task is displayed in BO dashboard with department status 'BOOKED', general status 'BOOKED' and 'DealTFS' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'BOOKED'

	Examples:
		| FO user | FO department |
		| DealCL  | CL            |
		| DealCM  | CM            |

Scenario Outline: TFS Authorizer cannot manually book a request without T24 ID
	Given I have a '<FO department>' 'trade finance' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee     | InputtedBy    |
		| BSS        | APPROVED   | DealBSS      |               |
		| CCD        | APPROVED   | DealCCD      |               |
		| CFI        | APPROVED   | DealCFI      |               |
		| TFS        | APPROVED   | DealTFS_Auth | DealTFS_Input |
	And I am logged into DEAL application as 'DealTFS_Auth'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press Mark as booked
	And I leave the T24 ID empty
	Then Confirm Booking is not active

	Examples:
		| FO user | FO department |
		| DealCM  | CM            |
		| DealCL  | CL            |

Scenario Outline: Only TFS Authorizer can book a utilization request
	Given I have a '<FO department>' 'trade finance' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee     | InputtedBy    |
		| BSS        | APPROVED   | DealBSS      |               |
		| CCD        | APPROVED   | DealCCD      |               |
		| CFI        | APPROVED   | DealCFI      |               |
		| TFS        | APPROVED   | DealTFS_Auth | DealTFS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	When I edit the request from the BO Dashboard
	Then Mark as booked is not available

	Examples:
		| FO department | BO user       |
		| TF1           | DealCCD       |
		| CL            | DealCFI       |
		| CM            | DealCCD       |
		| CLS           | DealBSS       |
		| TF2           | DealTFS_Input |