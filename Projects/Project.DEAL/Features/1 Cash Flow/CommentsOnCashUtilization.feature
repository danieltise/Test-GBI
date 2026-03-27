Feature: CommentsOnCashUtilization

@GC_360 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Add new comment before Submit
	Given I have a '<department>' 'cash' utilization request with status 'PREPARATION'
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And I open the Comments tab
	When I add a comment with the following details
		| department1      | department2 | department3     | text                                           |
		| corporate credit | credit fi   | credit services | this is a test comment for all the departments |
	Then the comment is correctly displayed in the comments list for '<department>' and '<FO user>'

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_513 @GC_848 @Automated @RecommendedForAutomation
Scenario Outline: Frontoffice user adds a comment to a request in PROGRESS status
	Given I have a '<Department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And I open the Comments tab
	When I send a comment with the following details
		| department1      | department2 | department3     | text                                           |
		| corporate credit | credit fi   | credit services | this is a test comment for all the departments |
	Then the comment is correctly displayed in the comments list for '<Department>' and '<FO user>'

	Examples:
		| FO user | Department | Status   |
		| DealCL  | CL         | PROGRESS |
		| DealTF1 | TF1        | PROGRESS |

@GC_514 @GC_848 @Automated @RecommendedForAutomation
Scenario Outline: Backoffice user adds a comment to a request in APPROVED status
	Given I have a '<FO department>' 'cash' utilization request with status '<Status>' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | APPROVED   | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I select the department for '<BO user>'
	And I select the request from the BO Dashboard
	And I edit the request from the BO Dashboard
	And I open the Comments tab
	When I send a comment with the following details
		| department1      | department2 | department3     | text                                           |
		| corporate credit | credit fi   | credit services | this is a test comment for all the departments |
	Then the comment is correctly displayed in the comments list for '<BO department>' and '<BO user>'

	Examples:
		| BO user | BO department | FO department | Status   |
		| DealCCD | CCD           | CL            | APPROVED |
		| DealCFI | CFI           | TF1           | APPROVED |
		| DealCS  | CS            | CM            | APPROVED |

@GC_364 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Front Office user checks Comments tab in Dashboard
	Given I have a '<FO Department>' 'cash' utilization request with status 'PENDING' and the following comments
		| department1 | department2 | department3 | comment                     |
		| CCD         | CFI         | CS          | test comment for CCD,CFI,CS |
	And I am logged into DEAL application as '<FO user>'
	When I select the request from the FO Dashboard
	Then the request comments are correctly displayed in the Comments tab for '<FO Department>' and '<FO user>'

	Examples:
		| FO user | FO Department |
		| DealCL  | CL            |
		| DealTF1 | TF1           |

@GC_510 @GC_354 @Automated @RecommendedForAutomation
Scenario Outline: Back Office user checks Comments tab in Dashboard
	Given I have a '<FO Department>' 'cash' utilization request with status 'PENDING' and the following comments
		| department1 | department2 | department3 | comment                     |
		| CCD         | CFI         | CS          | test comment for CCD,CFI,CS |
	And I am logged into DEAL application as '<BO user>'
	When I select the request from the BO Dashboard
	Then the request comments are correctly displayed in the Comments tab for '<FO Department>' and '<FO user>'

	Examples:
		| BO user | FO Department | FO user |
		| DealCCD | CL            | DealCL  |
		| DealCS  | TF1           | DealTF1 |

@GC_361 @GC_848 @Automated @RecommendedForAutomation
Scenario Outline: Front Office user updates comment for a transaction in PENDING status
	Given I have a '<FO Department>' 'cash' utilization request with status 'PENDING' and the following comments
		| department1 | department2 | department3 | comment                     |
		| CCD         | CFI         | CS          | test comment for CCD,CFI,CS |
	And I am logged into DEAL application as '<FO user>'
	And I select the request from the FO Dashboard
	And I edit the request from the FO Dashboard
	And I open the Comments tab
	When I update the comment with the following details
		| comment                     |
		| this is the updated comment |
	Then the comment is correctly displayed in the comments list for '<FO Department>' and '<FO user>'

	Examples:
		| FO user | FO Department |
		| DealTF1 | TF1           |
		| DealCL  | CL            |