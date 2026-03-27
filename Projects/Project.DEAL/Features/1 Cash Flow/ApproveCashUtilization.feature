Feature: ApproveCashUtilization

@GC_858 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: Final approval from the CS Authorizer for a utilization request in PROGRESS status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | APPROVED   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | PROGRESS   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press on Approve
	Then the task is displayed in BO dashboard with department status 'PENDING', general status 'ERROR' and '-' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'ERROR'

	Examples:
		| FO user | FO department | Status   | BO user     |
		| DealCL  | CL            | PROGRESS | DealCS_Auth |
		| DealCM  | CM            | PROGRESS | DealCS_Auth |
		| DealTF1 | TF1           | PROGRESS | DealCS_Auth |

@GC_855 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: CFI user approves a utilization request task in PROGRESS status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press on Approve
	Then the task is displayed in BO dashboard with department status 'APPROVED', general status 'PROGRESS' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'PROGRESS'

	Examples:
		| FO user | FO department | Status   | BO user |
		| DealCM  | CM            | PROGRESS | DealCFI |
		| DealCL  | CL            | PROGRESS | DealCFI |

@GC_856 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer approves a utilization request task in PROGRESS status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | APPROVED   | DealBSS     |              |
		| CCD        | PROGRESS   | DealCCD     |              |
		| CFI        | APPROVED   | DealCFI     |              |
		| CS         | PROGRESS   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press on Approve
	Then the task is displayed in BO dashboard with department status 'APPROVED', general status 'PROGRESS' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'PROGRESS'

	Examples:
		| FO user | FO department | Status   | BO user     |
		| DealCM  | CM            | PROGRESS | DealCS_Auth |
		| DealTF1 | TF1           | PROGRESS | DealCS_Auth |

@GC_609 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: CCD user approves a utilization request task in PROGRESS status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | PROGRESS   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | APPROVED   | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I fill in the Primary Collateral Code
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	When I press on Approve
	Then the task is displayed in BO dashboard with department status 'APPROVED', general status 'ERROR' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'ERROR'

	Examples:
		| FO user | FO department | Status   | BO user |
		| DealCL  | CL            | PROGRESS | DealCCD |
		| DealTF2 | TF2           | PROGRESS | DealCCD |

@GC_4472 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: CS Inputter performs Input done action
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee     |
		| BSS        | APPROVED   | DealBSS      |
		| CCD        | APPROVED   | DealCCD      |
		| CFI        | APPROVED   | DealCFI      |
		| CS         | PROGRESS   | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	When I press on Input done
	And I continue with the CATS missing information
	Then the task is displayed in BO dashboard with department status 'INPUTTED', general status 'PROGRESS' and '-' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'PROGRESS'

	Examples:
		| FO user | FO department | Status   | BO user      |
		| DealCM  | CM            | PROGRESS | DealCS_Input |
		| DealCL  | CL            | PROGRESS | DealCS_Input |

@GC_5254 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Inputter performs Input done action
	Given I have a '<FO department>' 'cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee        |
		| TCF-MO     | PROGRESS   | DealTCFMO_Input |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	When I press on Input done
	And I press Continue button
	Then the task is displayed in FO dashboard with department status 'INPUTTED', general status 'PREPARATION' and '-' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the task is displayed in FO dashboard with department status 'INPUTTED', general status 'PREPARATION' and '-' as assignee

	Examples:
		| FO user | FO department | TCF-MO user     |
		| DealTF1 | TF1           | DealTCFMO_Input |
		| DealTF2 | TF2           | DealTCFMO_Input |

@GC_5255 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Authorizer approves a Utilization Request in status Preparation
	Given I have a '<FO department>' 'cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee       | InputtedBy      |
		| TCF-MO     | PROGRESS   | DealTCFMO_Auth | DealTCFMO_Input |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	And I press on Approve
	When I submit the request
	And I press Continue button
	Then the task is displayed in FO dashboard with department status 'APPROVED', general status 'PENDING' and '<TCF-MO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the task is displayed in FO dashboard with department status 'APPROVED', general status 'PENDING' and '<TCF-MO user>' as assignee

	Examples:
		| FO user | FO department | TCF-MO user    |
		| DealTF1 | TF1           | DealTCFMO_Auth |
		| DealTF2 | TF2           | DealTCFMO_Auth |

@GC_4479 @GC_845 @Automated @RecommendedForAutomation
Scenario Outline: CS user with Inputter and Authorizer roles cannot approve a transaction inputted by himself
	Given I have a '<department>' 'cash' utilization request with status 'APPROVED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy |
		| BSS        | APPROVED   | DealBSS  |            |
		| CCD        | APPROVED   | DealCCD  |            |
		| CFI        | APPROVED   | DealCFI  |            |
		| CS         | INPUTTED   |          | DealCS     |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	When I edit the request from the BO Dashboard
	Then the action buttons are not displayed

	Examples:
		| FO user | department | BO user |
		| DealCL  | CL         | DealCS  |