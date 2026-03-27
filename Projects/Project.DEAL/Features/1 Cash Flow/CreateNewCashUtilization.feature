Feature: CreateNewCashUtilization

@GC_355 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Save New Utilization Request
	Given I am logged into DEAL application as '<User>'
	And I open the New Utilization popup
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product        | TRM Category  |
		| 100000      | EUR      | Warehouse Receipt Loan | 13.Murabaha E |
	And I fill in the Line Code
	And I fill in Sold Amount and CCY
	And I fill in the Pricing Information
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

@GC-5257 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: TF user sends Utilization Request to TCF-MO Inputter
	Given I am logged into DEAL application as '<FO User>'
	And I open the New Utilization popup
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product        | TRM Category  |
		| 100000      | EUR      | Warehouse Receipt Loan | 13.Murabaha E |
	And I fill in the Line Code
	And I fill in Sold Amount and CCY
	And I fill in the Pricing Information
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

@GC_850 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Check data in Frontoffice Dashboard's grid for an existing Utilization Request
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the data is correctly displayed in all the columns

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_523 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Backoffice user assigns to himself a utilization task in PENDING status
	Given I have a '<department>' 'cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
		| BSS        | PENDING    |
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
		| FO user | department | BO user      |
		| DealTF1 | TF1        | DealCFI      |
		| DealCLS | CLS        | DealCS_Input |

@GC-5258 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Inputter assigns to himself a utilization request task in PENDING status
	Given I have a '<department>' 'cash' utilization request with status 'PREPARATION' and the following tasks without assignee
		| Department | TaskStatus |
		| TCF-MO     | PENDING    |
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

@GC_362 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Front Office user checks Details tab in request details
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| FO user | department |
		| DealTF1 | TF1        |

@GC_508 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Back Office user checks Details tab in Dashboard
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	When I select the request from the BO Dashboard
	Then the request details are correctly displayed in the Details tab

	Examples:
		| BO user | department |
		| DealCS  | TF1        |

@GC_1122 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Operations department is by default checked in Departments tab
	Given I have a '<Department>' 'caash' utilization request with status 'PREPARATION'
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the operations department is checked and not editable

	Examples:
		| FO user | Department |
		| DealTF1 | TF1        |
		| DealCL  | CL         |

@GC_6116 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: CCD department is by default checked if Limit Line not available in CATS
	Given I have a '<Department>' 'cash' utilization request with status 'PREPARATION'
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I open the Departments tab
	Then the CCD department is checked and not editable

	Examples:
		| FO user | Department |
		| DealTF1 | TF1        |
		| DealCL  | CL         |

@GC_2862 @GC_354 @RecommendedForAutomation @Automated
Scenario Outline: Save New Utilization Request with all CUF fields
	Given I am logged into DEAL application as '<FO user>'
	And I open the New Utilization popup
	And I fill in the Customer as "CLM405857"
	And I fill in the Transaction Information
		| Loan Amount | Currency | Type of Product        | TRM Category  |
		| 100000      | EUR      | Warehouse Receipt Loan | 13.Murabaha E |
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
	And I fill in the Pricing Information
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

@GC_3146 @GC_354 @RecommendedForAutomation @Automated
Scenario Outline: Frontoffice user Clones an existing utilization request from Dashboard
	Given I have a '<FO department>' 'cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | APPROVED   | DealCS   | DealCS_Input |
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

@GC_3147 @GC_354 @RecommendedForAutomation @Automated
Scenario Outline: Frontoffice user Clones an existing utilization request from History
	Given I have a '<FO department>' 'cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | BOOKED     | DealCS   | DealCS_Input |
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

@GC-5260 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Authorizer cannot assign to himself a utilization request task that's in progress for the inputter
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee        |
		| TCF-MO     | PROGRESS   | DealTCFMO_Input |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	When I edit the request from the FO Dashboard
	Then the action buttons are not displayed

	Examples:
		| FO user | department | TCF-MO user    |
		| DealTF1 | TF1        | DealTCFMO_Auth |

@GC-5261 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Authorizer assigns to himself a utilization request task
	Given I have a '<FO department>' 'cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy      |
		| TCF-MO     | INPUTTED   |          | DealTCFMO_Input |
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

@GC-4475 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer assigns to himself a utilization request task
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | INPUTTED   |          | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	When I edit the request from the BO Dashboard
	And the approval buttons are disabled for the '<BO user>'
	Then I assign to me the request
	And the Assign to me button is disabled
	And the approval buttons are enabled for the '<BO user>'
	And I Close the Utilization Request popup
	And the task is displayed in BO dashboard with department status 'PROGRESS', general status 'PROGRESS' and '<BO user>' as assignee

	Examples:
		| FO user | department | BO user     |
		| DealCLS | CLS        | DealCS_Auth |