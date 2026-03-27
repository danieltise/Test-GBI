Feature: EditNonCashUtilization

Scenario Outline: FO user checks Departments tab for a utilization in PENDING status
	Given I have a '<department>' 'non-cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'PENDING'
	And the assignee is correctly displayed as '-'

	Examples:
		| FO user | department |
		| DealCM  | CM         |
		| DealCL  | CL         |

Scenario Outline: FO user checks Departments tab for a utilization in PROGRESS status
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'PROGRESS'
	And the assignee is correctly displayed

	Examples:
		| FO user | department |
		| DealTF1 | TF1        |
		| DealCL  | CL         |

Scenario Outline: FO user checks Departments tab for a utilization in APPROVED status
	Given I have a '<department>' 'non-cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| CS         | APPROVED   | DealCS   |
		| TFS        | APPROVED   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'APPROVED'
	And the assignee is correctly displayed

	Examples:
		| FO user | department |
		| DealTF2 | TF2        |
		| DealCM  | CM         |

Scenario Outline: BO user checks Departments tab for a utilization in PENDING status
	Given I have a '<department>' 'non-cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'PENDING'
	And the assignee is correctly displayed as '-'

	Examples:
		| FO user | department | BO user |
		| DealCM  | CM         | DealCCD |
		| DealCL  | CL         | DealTFS |

Scenario Outline: BO user checks Departments tab for a utilization in PROGRESS status
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'PROGRESS'
	And the assignee is correctly displayed

	Examples:
		| FO user | department | BO user |
		| DealCL  | CL         | DealCFI |
		| DealCM  | CM         | DealTFS |

Scenario Outline: BO user checks Departments tab for a utilization in APPROVED status
	Given I have a '<department>' 'non-cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| CS         | APPROVED   | DealCS   |
		| TFS        | APPROVED   | DealTFS  |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I open the Departments tab
	Then the departments data is not editable
	And the department status is correctly displayed as 'APPROVED'
	And the assignee is correctly displayed

	Examples:
		| FO user | department | BO user |
		| DealTF3 | TF3        | DealBSS |
		| DealCL  | CL         | DealTFS |