Feature: AmendNonCashUtilization

Scenario Outline: Backoffice user cannot Amend a utilization request
	Given I have a '<FO department>' 'non-cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| TFS        | BOOKED     | DealTFS  |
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
		| DealTFS | TF1           |

Scenario Outline: Frontoffice user searches for a valid Customer/CUF combination in Amendments
	Given I have a '<FO department>' 'non-cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| TFS        | BOOKED     | DealTFS  |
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

Scenario Outline: Frontoffice user Amends a utilization request
	Given I have a '<FO department>' 'non-cash' utilization request with status 'BOOKED' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | APPROVED   | DealBSS  |
		| CCD        | APPROVED   | DealCCD  |
		| CFI        | APPROVED   | DealCFI  |
		| TFS        | BOOKED     | DealTFS  |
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