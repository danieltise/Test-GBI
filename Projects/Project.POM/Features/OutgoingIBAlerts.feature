Feature: Outgoing IB Alerts

Scenario: Create Outgoing payment with IB 1 Alert
    Given I have the following GBI Direct 'INTERNATIONAL' outgoing payment with 'IB' alert
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	Then The payment has '1. GBIDirect Threshold Excess' IB alert

	Examples:
		| user              |
		| POM_Automation_CM |
