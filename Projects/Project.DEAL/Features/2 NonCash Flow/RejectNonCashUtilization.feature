Feature: RejectNonCashUtilization

Scenario Outline: Backoffice user cannot reject request without mentioning a reason
	Given I have a '<department>' 'non-cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I assign to me the request
	When I press on Reject
	Then I cannot Confirm Rejection without filling in a comment

	Examples:
		| FO user | department | BO user |
		| DealCL  | CL         | DealCCD |
		| DealCM  | CM         | DealCFI |
		| DealTF1 | TF1        | DealTFS |

Scenario Outline: Backoffice user rejects a utilization request
	Given I have a '<department>' 'non-cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I assign to me the request
	And I press on Reject
	And I fill in a comment
	And I confirm the rejection
	Then the task is displayed in BO dashboard with department status 'REJECTED', general status 'REJECTED' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'REJECTED'

	Examples:
		| FO user | department | BO user |
		| DealCM  | CM         | DealCFI |
		| DealCL  | CL         | DealTFS |
		| DealTF1 | TF1        | DealCCD |

Scenario Outline: TCF-MO Authorizer asks for Rejection on a Utilization Request
	Given I have a '<FO department>' 'non-cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee       | InputtedBy      |
		| TCF-MO     | PROGRESS   | DealTCFMO_Auth | DealTCFMO_Input |
		| TFS        | PENDING    |                |                 |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I press on Reject
	And I fill in a comment
	And I confirm the rejection
	Then the task is displayed in FO dashboard with department status 'REJECTED', general status 'REJECTED' and '<TCF-MO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the task is displayed in FO dashboard with department status 'REJECTED', general status 'REJECTED' and '<TCF-MO user>' as assignee

	Examples:
		| FO user | FO department | TCF-MO user    |
		| DealTF1 | TF1           | DealTCFMO_Auth |
		| DealTF2 | TF2           | DealTCFMO_Auth |