Feature: DeleteCashUtilization

@GC_870 @GC_847 @Automated @RecommendedForAutomation
Scenario Outline: Frontoffice user Deletes a utilization request in PENDING status
	Given I have a '<Department>' 'cash' utilization request with status '<Status>' and the following tasks without assignee
		| Department | TaskStatus |
		| BSS        | PENDING    |
		| CCD        | PENDING    |
		| CFI        | PENDING    |
		| CS         | PENDING    |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I open the actions menu
	When I press Delete
	And I fill in a deletion comment
	And I confirm the deletion
	Then the Utilization Request is not displayed anymore on the FO Dashboard
	And I logout from DEAL application
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And the Utilization Request is not displayed anymore on the BO Dashboard

	Examples:
		| FO user | Department | Status  | BO user |
		| DealCL  | CL         | PENDING | DealCFI |
		| DealCM  | CM         | PENDING | DealCS  |

@GC_871 @GC_847 @Automated @RecommendedForAutomation
Scenario Outline: Frontoffice user cannot Delete a utilization request in APPROVED status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | APPROVED   | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	When I open the actions menu
	Then Delete option is disabled

	Examples:
		| FO user | FO department | Status   |
		| DealCL  | CL            | APPROVED |
		| DealCM  | CM            | APPROVED |