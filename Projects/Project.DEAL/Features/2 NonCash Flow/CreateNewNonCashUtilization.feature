Feature: CreateNewNonCashUtilization

@TestRun
Scenario Outline: Save New Utilization Request
	Given I am logged into DEAL application as '<User>'
	And I open the New Utilization popup
	And I select the non-cash transaction type
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product | TRM Category  |
		| 100000      | EUR      | Stand-by L/Cs   | 13.Murabaha E |
	And I fill in the Line Code
	And I fill in Sold Amount and CCY
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I fill in the Registry Code
	When I Save the Utilization Request details
	Then the other tabs are enabled
	And I Close the Utilization Request popup
	And the saved Utilization Request is correctly displayed on the FO Dashboard with status 'PREPARATION'
	And the Total Requests counter is correctly updated

	Examples:
		| User            | Department Code |
		| DealTF1         | 127             |
		| DealCL          | 152             |
		| DealTCFMO_Input | 127             |

@TestRun
Scenario Outline: Save New Utilization Request with all CUF fields
	Given I am logged into DEAL application as '<FO user>'
	And I open the New Utilization popup
	And I select the non-cash transaction type
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product | TRM Category  |
		| 100000      | EUR      | Stand-by L/Cs   | 13.Murabaha E |
	And I fill in the Line Code
	And I fill in Credit Insurance
		| Company | Type | Explanation |
		| Test    | Cred | Test exp.   |
	And I fill in Sold Amount and CCY
	And I fill in a Supplier
	And I fill in a Buyer
	And I fill in Forwarder/Agent/Warehouse/Broker
	And I fill in the Charge Code
	And I fill in Commission
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I fill in the Registry Code
	When I Save the Utilization Request details
	Then the other tabs are enabled
	And I Close the Utilization Request popup
	Then the saved Utilization Request is correctly displayed on the FO Dashboard with status 'PREPARATION'
	And the Total Requests counter is correctly updated

	Examples:
		| FO user | Department Code |
		| DealTF1 | 7               |
		| DealCL  | 152             |

Scenario Outline: TF user sends Utilization Request to TCF-MO Inputter
	Given I am logged into DEAL application as '<FO User>'
	And I open the New Utilization popup
	And I select the non-cash transaction type
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product | TRM Category  |
		| 100000      | EUR      | Stand-by L/Cs   | 13.Murabaha E |
	And I fill in the Line Code
	And I fill in Sold Amount and CCY
	And I fill in the Primary Collateral Code
	And I fill in the Registry Code
	And the TCF MidOffice button is hidden
	When I Save the Utilization Request details
	Then the other tabs are enabled
	And the TCF MidOffice button is displayed
	And I send the Utilization Request to TCF MidOffice
	And the saved Utilization Request is correctly displayed on the FO Dashboard with status 'PREPARATION'
	And the Total Requests counter is correctly updated

	Examples:
		| FO User |
		| DealTF1 |

Scenario Outline: Check data in Frontoffice Dashboard's grid for an existing Utilization Request
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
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
	Given I have a '<department>' 'non-cash' utilization request with status 'PENDING' and the following tasks without assignee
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

Scenario Outline: TCF-MO Inputter assigns to himself a utilization request task in PENDING status
	Given I have a '<department>' 'non-cash' utilization request with status 'PREPARATION' and the following tasks without assignee
		| Department | TaskStatus |
		| TCF-MO     | PENDING    |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And the approval buttons are disabled for the '<TCF-MO user>'
	When I assign to me the request
	Then the Assign to me button is disabled
	And the approval buttons are enabled for the '<TCF-MO user>'
	And I Close the Utilization Request popup
	And the task is displayed in FO dashboard with department status 'PROGRESS', general status 'PREPARATION' and '<TCF-MO user>' as assignee

	Examples:
		| department | TCF-MO user     |
		| TF1        | DealTCFMO_Input |
		| TF2        | DealTCFMO_Input |

Scenario Outline: Front Office user checks Details tab in request details
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| FO user | department |
		| DealTF1 | TF1        |

Scenario Outline: Back Office user checks Details tab in Dashboard
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
		| TFS        | PROGRESS   | DealTFS  |
	And I am logged into DEAL application as '<BO user>'
	When I select the request from the BO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| BO user | department |
		| DealTFS | TF1        |

Scenario Outline: Operations department is by default checked in Departments tab
	Given I have a '<Department>' 'non-cash' utilization request with status 'PREPARATION' and the following tasks without assignee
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

Scenario Outline: CCD department is by default checked if Limit Line not available in CATS
	Given I have a '<Department>' 'non-cash' utilization request with status 'PREPARATION' and the following tasks without assignee
		| Department | TaskStatus |
		| TFS        | PENDING    |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the CCD department is checked and not editable

	Examples:
		| FO user | Department |
		| DealTF1 | TF1        |
		| DealCL  | CL         |

Scenario Outline: Frontoffice user Clones an existing utilization request from Dashboard
	Given I have a '<FO department>' 'non-cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| TFS        | APPROVED   | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I open the actions menu
	When I press Clone
	And I fill in the required fields
		| Loan Amount | Currency |
		| 5000000     | EUR      |
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I Save the Utilization Request details
	Then the other tabs are enabled
	And I Close the Utilization Request popup
	And the cloned Utilization Request is correctly displayed on the FO Dashboard with status 'PREPARATION'

	Examples:
		| FO user | FO department | Department Code |
		| DealCL  | CL            | 152             |
		| DealCM  | CM            | 129             |

Scenario Outline: Frontoffice user Clones an existing utilization request from History
	Given I have a '<FO department>' 'non-cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| TFS        | BOOKED     | DealTFS  |
	And I am logged into DEAL application as '<FO user>'
	And I open the History page
	And I select the request from the History table
	And I open the actions menu
	When I press Clone
	And I fill in the required fields
		| Loan Amount | Currency |
		| 5000000     | EUR      |
	And I fill in the '<Department Code>'
	And I fill in the Primary Collateral Code
	And I Save the Utilization Request details
	Then the other tabs are enabled
	And I Close the Utilization Request popup
	And I go to the Dashboard
	And the cloned Utilization Request is correctly displayed on the FO Dashboard with status 'PREPARATION'

	Examples:
		| FO user | FO department | Department Code |
		| DealCL  | CL            | 152             |
		| DealCM  | CM            | 129             |

Scenario Outline: TCF-MO Authorizer cannot assign to himself a utilization request task that's in progress for the inputter
	Given I have a '<department>' 'non-cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee        |
		| TCF-MO     | PROGRESS   | DealTCFMO_Input |
		| TFS        | PENDING    |                 |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	When I edit the request from the FO Dashboard
	Then the action buttons are not displayed

	Examples:
		| FO user | department | TCF-MO user    |
		| DealTF1 | TF1        | DealTCFMO_Auth |

Scenario Outline: TCF-MO Authorizer assigns to himself a utilization request task
	Given I have a '<FO department>' 'non-cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy      |
		| TCF-MO     | INPUTTED   |          | DealTCFMO_Input |
		| TFS        | PENDING    |          |                 |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	When I edit the request from the FO Dashboard
	And the approval buttons are disabled for the '<TCF-MO user>'
	Then I assign to me the request
	And the Assign to me button is disabled
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	And the approval buttons are enabled for the '<TCF-MO user>'
	And I Close the Utilization Request popup
	And the task is displayed in FO dashboard with department status 'PROGRESS', general status 'PREPARATION' and '<TCF-MO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the task is displayed in FO dashboard with department status 'PROGRESS', general status 'PREPARATION' and '<TCF-MO user>' as assignee

	Examples:
		| FO user | FO department | TCF-MO user    |
		| DealTF1 | TF1           | DealTCFMO_Auth |
		| DealTF2 | TF2           | DealTCFMO_Auth |