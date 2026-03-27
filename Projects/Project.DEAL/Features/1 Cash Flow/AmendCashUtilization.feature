Feature: AmendCashUtilization

@GC_2332 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Both Customer and CUF number are mandatory for Amendments search
	Given I am logged into DEAL application as '<user>'
	And I open the Amendments page
	When I fill in the Customer
	Then the Search is not possible
	And I delete the Customer No
	And I fill in the CUF number as '1234'
	And the Search is not possible

	Examples:
		| user    |
		| DealCL  |
		| DealCCD |
		| DealCS  |
		| DealTFS |

@GC_2330 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Frontoffice user searches for an invalid Customer/CUF combination in Amendments
	Given I am logged into DEAL application as '<FO user>'
	And I open the Amendments page
	When I fill in the Customer
	And I fill in the CUF number as '1234'
	And I press Search
	Then a feedback message is displayed 'No results found for the Customer and CUF combination.'

	Examples:
		| FO user |
		| DealCM  |
		| DealTF1 |

@GC_2331 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Backoffice user searches for an invalid Customer/CUF combination in Amendments
	Given I am logged into DEAL application as '<BO user>'
	And I open the Amendments page
	When I fill in the Customer
	And I fill in the CUF number as '1234'
	And I press Search
	Then a feedback message is displayed 'No results found for the Customer and CUF combination.'

	Examples:
		| BO user |
		| DealCS  |
		| DealCCD |
		| DealTFS |

@GC_2333 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Backoffice user cannot Amend a utilization request
	Given I have a '<FO department>' 'cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | BOOKED     | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<BO user>'
	And I open the Amendments page
	When I fill in the Customer
	And I fill in the CUF number as '999999'
	And I press Search
	Then the utilization request is displayed in the results grid with status 'BOOKED'
	And the Amend button is not displayed

	Examples:
		| BO user | FO department |
		| DealCCD | CM            |
		| DealCS  | TF1           |

@GC_2329 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Frontoffice user searches for a valid Customer/CUF combination in Amendments
	Given I have a '<FO department>' 'cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | BOOKED     | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<FO user>'
	And I open the Amendments page
	When I fill in the Customer
	And I fill in the CUF number as '999999'
	And I press Search
	Then the utilization request is correctly displayed in the results grid

	Examples:
		| FO user | FO department |
		| DealCM  | CM            |
		| DealTF1 | TF1           |

@GC-2660 @GC_2328 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user Amends a utilization request
	Given I have a '<FO department>' 'cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee | InputtedBy   |
		| BSS        | APPROVED   | DealBSS  |              |
		| CCD        | APPROVED   | DealCCD  |              |
		| CFI        | APPROVED   | DealCFI  |              |
		| CS         | BOOKED     | DealCS   | DealCS_Input |
	And I am logged into DEAL application as '<FO user>'
	And I open the Amendments page
	When I fill in the Customer
	And I fill in the CUF number as '999999'
	And I press Search
	And I press Amend
	And I fill in the amendment type '<Amendment Type>'
	When I confirm the amendment
	Then a feedback message is displayed 'Amendment Request 405857/999999.1 has been successfully created.'
	And the Amended utilization request is displayed in FO Dashboard with status 'PREPARATION'

	Examples:
		| FO user | FO department | Amendment Type |
		| DealCM  | CM            | FCR Release    |
		| DealTF1 | TF1           | Loan Increase  |