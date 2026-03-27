Feature: Incoming Payments

Scenario Outline: Check Alerts tabs from Incoming Dashboard
	Given I have the following incoming payments with no alerts
	| Status	  |
	| PENDING PS  |
	| PENDING PS  |
	| PENDING TDD |
	| FINALIZED   |
	| REJECTED PS |
	And I am logged into POM application as '<user>'
	When I open the Alerts tab
	Then the payments are correctly displayed in the Alerts tab
	When I open the All Alerts tab
	Then the payments are correctly displayed in the All Alerts tab
	When I open the All Incomings tab
	Then the payments are correctly displayed in the All Incomings tab

	Examples: 
	| user                     | 
	| POM_Automation_PS_Junior |

Scenario Outline: Approve Incoming payment with no alert
	Given I have the following incoming payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are no alerts displayed
	When I approve the payment
	Then The payment status is 'T24 ERROR'
	And I open the Dashboard page
	And The payment has 'T24 ERROR' status in dashboard

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |


Scenario Outline: Approve Incoming Payment with TR alert
	Given I have the following incoming payment with TR alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are TR alerts displayed
	When I approve the payment
	Then The payment status is 'T24 ERROR'
	And I open the Dashboard page
	And The payment has 'T24 ERROR' status in dashboard

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |

Scenario Outline: Approve Incoming Payment with TDD alert
	Given I have the following incoming payment with TDD alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the payment
	And I open the All Alerts tab	
	Then The payment has 'T24 ERROR' status in dashboard

	Examples: 
	| user              |
	| POM_Automation_CM |

	Scenario Outline: Reject Incoming Payment with TR alert
	Given I have the following incoming payment with TR alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are TR alerts displayed
	When I reject the payment
	And I open the All Incomings tab
	Then The payment has 'REJECTED PS' status in dashboard

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |

	Scenario Outline: Reject Incoming Payment with TDD alert
	Given I have the following incoming payment with TDD alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the payment
	And I open the All Incomings tab	
	Then The payment has 'REJECTED TDD' status in dashboard

	Examples: 
	| user              |
	| POM_Automation_CM |

	Scenario Outline: Hold Incoming payment with no alert
	Given I have the following incoming payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	And There are no alerts displayed
	When I hold the payment
	And I open the Dashboard page
	Then The payment has 'IN PROGRESS PS' status in dashboard

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |

	Scenario Outline: Write Comment in Incoming Payment
	Given I have the following incoming payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Alerts tab
	And I open the payment from the Incoming Dashboard
	When I add a comment 'This is a test comment for Incoming Payment'
	Then In the comment section there is a comment displayed

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |

	Scenario Outline: Download Excel from Incoming Dashboard
	Given I have the following incoming payments with no alerts
	| Status	  |
	| PENDING PS  |
	| PENDING PS  |
	| PENDING TDD |
	| FINALIZED   |
	| REJECTED PS |
	And I am logged into POM application as '<user>'
	And I open the All Incomings tab
	When I click the download excel button
	Then The incoming file is saved in the downloads folder

	Examples: 
	| user                           |
	| POM_Automation_PS_PracticeLead |