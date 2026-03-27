Feature: CancelCashUtilization

@GC_761 @GC_760 @Automated @RecommendedForAutomation
Scenario Outline: Frontoffice user cancels a utilization request
	Given I have a '<department>' 'cash' utilization request with status 'PENDING' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
	And I am logged into DEAL application as '<FO user>'
	And I open the actions menu
	When I press Cancel
	And I fill in a cancellation comment
	And I confirm the cancellation
	Then the Utilization Request is correctly displayed on the FO Dashboard with status 'CANCELLED'
	And I logout from DEAL application
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And the Utilization Request is not displayed anymore on the BO Dashboard

	Examples:
		| FO user | department | BO user |
		| DealCCB | CCB        | DealCFI |
		| DealCL  | CL         | DealCS  |
		| DealTF1 | TF1        | DealCCD |

@GC_762 @GC_760 @Automated @RecommendedForAutomation
Scenario Outline: Frontoffice user cannot cancel a utilization request in APPROVED status
	Given I have a '<Department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | APPROVED   | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	When I open the actions menu
	Then Cancel option is disabled

	Examples:
		| FO user | Department | Status   |
		| DealCM  | CM         | APPROVED |
		| DealCL  | CL         | APPROVED |