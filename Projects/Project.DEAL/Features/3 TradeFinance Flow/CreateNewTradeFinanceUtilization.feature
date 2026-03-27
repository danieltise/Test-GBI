Feature: CreateNewTradeFinanceUtilization

Scenario Outline: Check data in Frontoffice Dashboard's grid for an existing Utilization Request
	Given I have a '<department>' 'trade finance' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the data is correctly displayed in all the columns

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

Scenario Outline: Backoffice user assigns to himself a utilization task in PENDING status
	Given I have a '<department>' 'trade finance' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And the approval buttons are disabled for the '<BO user>'
	When I assign to me the request
	Then the Assign to me button is disabled
	And the approval buttons are enabled for the '<BO user>'
	And I Close the Utilization Request popup
	And the task is displayed in BO dashboard with department status 'PROGRESS', general status 'PROGRESS' and '<BO user>' as assignee

	Examples:
		| FO user | department | BO user |
		| DealTF1 | TF1        | DealCFI |
		| DealCLS | CLS        | DealTFS |

Scenario Outline: Front Office user checks Details tab in request details
	Given I have a '<department>' 'trade finance' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| FO user | department |
		| DealTF1 | TF1        |

Scenario Outline: Back Office user checks Details tab in Dashboard
	Given I have a '<department>' 'trade finance' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<BO user>'
	When I select the request from the BO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| BO user | department |
		| DealTFS | TF1        |

Scenario Outline: Operations department is by default checked in Departments tab
	Given I have a '<Department>' 'trade finance' utilization request with status 'PREPARATION' and the following tasks without assignee
		| Department | TaskStatus |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the operations department is checked and not editable

	Examples:
		| FO user | Department |
		| DealTF1 | TF1        |
		| DealCL  | CL         |
