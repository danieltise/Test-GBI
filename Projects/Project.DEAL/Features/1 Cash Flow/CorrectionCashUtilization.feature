Feature: CorrectionCashUtilization

@GC_869 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: Backoffice user cannot request Correction without filling in a remark
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	When I press on Correction
	Then I cannot Confirm Correction without filling in a remark

	Examples:
		| FO department | BO user |
		| CL            | DealCFI |
		| CM            | DealCS  |

@GC_865 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: CCD user asks for Correction on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I fill in the Primary Collateral Code
	And I fill in the mandatory Conditions fields
	And I Save the CCD conditions
	And I press on Correction
	And I fill in a Correction comment
	When I confirm the Correction
	Then the task is displayed in BO dashboard with department status 'CORRECTION', general status 'CORRECTION' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'CORRECTION'

	Examples:
		| FO user | FO department | BO user |
		| DealCLS | CLS           | DealCCD |
		| DealCL  | CL            | DealCCD |

@GC_866 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: CFI user asks for Correction on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press on Correction
	And I fill in a Correction comment
	When I confirm the Correction
	Then the task is displayed in BO dashboard with department status 'CORRECTION', general status 'CORRECTION' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'CORRECTION'

	Examples:
		| FO user | FO department | BO user |
		| DealCL  | CL            | DealCFI |
		| DealCM  | CM            | DealCFI |

@GC_867 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: CS Inputter asks for Correction on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee     |
		| BSS        | PROGRESS   | DealBSS      |
		| CCD        | PROGRESS   | DealCCD      |
		| CFI        | PROGRESS   | DealCFI      |
		| CS         | PROGRESS   | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press on Correction
	And I select back to Front Office
	And I fill in a Correction comment
	When I confirm the Correction
	Then the task is displayed in BO dashboard with department status 'CORRECTION', general status 'CORRECTION' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'CORRECTION'

	Examples:
		| FO user | FO department | BO user      |
		| DealCLS | CLS           | DealCS_Input |
		| DealCL  | CL            | DealCS_Input |

@GC_4476 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer asks for correction on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | PROGRESS   | DealBSS     |              |
		| CCD        | PROGRESS   | DealCCD     |              |
		| CFI        | PROGRESS   | DealCFI     |              |
		| CS         | PROGRESS   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press on Correction
	And I select back to Front Office
	And I fill in a Correction comment
	When I confirm the Correction
	Then the task is displayed in BO dashboard with department status 'CORRECTION', general status 'CORRECTION' and '<BO user>' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'CORRECTION'

	Examples:
		| FO user | FO department | BO user     |
		| DealCLS | CLS           | DealCS_Auth |
		| DealCM  | CM            | DealCS_Auth |

@GC_4477 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: CS Authorizer asks for Reinput on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee    | InputtedBy   |
		| BSS        | PROGRESS   | DealBSS     |              |
		| CCD        | PROGRESS   | DealCCD     |              |
		| CFI        | PROGRESS   | DealCFI     |              |
		| CS         | PROGRESS   | DealCS_Auth | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I press on Reinput
	And I fill in a Correction comment
	When I confirm the Reinput
	Then the task is displayed in BO dashboard with department status 'PENDING', general status 'PROGRESS' and '-' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the Utilization Request is correctly displayed on the FO Dashboard with status 'PROGRESS'

	Examples:
		| FO user | FO department | BO user     |
		| DealCLS | CLS           | DealCS_Auth |
		| DealCM  | CM            | DealCS_Auth |

@GC_5256 @GC_846 @Automated @RecommendedForAutomation
Scenario Outline: TCF-MO Authorizer asks for Reinput on a Utilization Request
	Given I have a '<FO department>' 'cash' utilization request with status 'PREPARATION' and the following tasks
		| Department | TaskStatus | Assignee       | InputtedBy      |
		| TCF-MO     | PROGRESS   | DealTCFMO_Auth | DealTCFMO_Input |
	And I am logged into DEAL application as '<TCF-MO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And I press on Reinput
	And I fill in a Correction comment
	When I confirm the Reinput
	Then the task is displayed in FO dashboard with department status 'PENDING', general status 'PREPARATION' and '-' as assignee
	And I logout from DEAL application
	And I am logged into DEAL application as '<FO user>'
	And the task is displayed in FO dashboard with department status 'PENDING', general status 'PREPARATION' and '-' as assignee

	Examples:
		| FO user | FO department | TCF-MO user    |
		| DealTF1 | TF1           | DealTCFMO_Auth |