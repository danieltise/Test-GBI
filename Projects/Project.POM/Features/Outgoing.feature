Feature: Outgoing Payments

Scenario Outline: Create outgoing payment request and send to PS
	Given I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I create a new outgoing payment request with the following data
		| Document status | Customer ID | Account number | Additional information | Number of payments |
		| Received        | 405220      | 0709898673     | test information       | 1                  |
	When I send the payment to PS
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	Then The payment has 'OPEN FOR INPUT' status in outgoing dashboard

	Examples:
		| user              |
		| POM_Automation_CM |

Scenario Outline: Create outgoing payment request and send to CS
	Given I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I create a new outgoing payment request with the following data
		| Document status | Customer ID | Account number | Additional information | Number of payments |
		| Received        | 405220      | 0709898673     | test information       | 1                  |
	When I send the payment to CS
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CS'
	And I open the Outgoing dashboard
	And I open the Requests tab in dashboard
	Then The payment has 'OPEN' status in outgoing dashboard

	Examples:
		| user              |
		| POM_Automation_CM |

Scenario Outline: Create outgoing payment request with attachment
	Given I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I create a new outgoing payment request with the following data
		| Document status | Customer ID | Account number | Additional information | Number of payments |
		| Received        | 405220      | 0709898673     | test information       | 1                  |
	When I upload a document
	And I send the payment to PS
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	Then The payment has 'OPEN FOR INPUT' status in outgoing dashboard

	Examples:
		| user              |
		| POM_Automation_CM |

Scenario Outline: Create multiple outgoing payment request
	Given I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I create a new outgoing payment request with the following data
		| Document status | Customer ID | Account number | Additional information | Number of payments |
		| Received        | 405220      | 0709898673     | test information       | 2                  |
	When I send the payment to PS
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	Then The payment has 'OPEN FOR INPUT' status in outgoing dashboard

	Examples:
		| user              |
		| POM_Automation_CM |

Scenario Outline: Check tabs from Outgoing Dashboard
	Given I have the following outgoing payments with no alerts
		| Status         |
		| OPEN FOR INPUT |
		| IN PROGRESS    |
		| HOLD BY PS     |
		| INPUTTED       |
		| TO BE REVERSED |
		| PENDING PS     |
		| AUTHORIZED     |
		| FINALIZED      |
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	When I open the Input Queue tab
	Then the payments are correctly displayed in the Input Queue tab
	When I open the Authorized Queue tab
	Then the payments are correctly displayed in the Authorized Queue tab
	When I open the All Pending tab
	Then the payments are correctly displayed in the Pending tab
	When I open the All Outgoings tab
	Then the payments are correctly displayed in the All Outgoings tab

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Input and Authorize International Payment
	Given I have the following outgoing payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields
	When I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Input and Authorize SEPA Payment
	Given I have the following outgoing payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	And I select the 'SEPA' payment
	And I fill in the mandatory fields
	When I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Input and Authorize Internal Payment
	Given I have the following outgoing payment with no alerts
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNAL' payment
	And I fill in the mandatory fields
	When I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Approve Outgoing Payment with TR alert
	Given I have the following outgoing payment with 'TR' alert
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	When I approve the Outgoing payment
	Then There are TR alerts displayed
	And I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	And the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Reject Outgoing Payment with TR alert
	Given I have the following outgoing payment with 'TR' alert
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	And I approve the Outgoing payment
	And There are TR alerts displayed
	When I manually reject the payment with comment 'This is a test comment'
	And I open the Authorized Queue tab
	Then the payment has 'MANUALLY REJECTED' status in Dashboard

	Examples:
		| user                           |
		| POM_Automation_PS_PracticeLead |

Scenario Outline: Approve Outgoing Payment with TDD alert
	Given I have the following outgoing payment with 'TDD' alert
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	When I approve the Outgoing payment
	Then I approve the overrides
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Pending tab
	Then the payment has 'PENDING TDD' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Reject Outgoing Payment with TDD alert
	Given I have the following outgoing payment with 'TDD' alert
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	When I approve the Outgoing payment
	Then I approve the overrides
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Pending tab
	Then the payment has 'PENDING TDD' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'CANCELLED' status in Dashboard

	Examples:
		| user                     |
		| POM_Automation_PS_Junior |

Scenario Outline: Download Excel from Outgoing Dashboard
	Given I have the following outgoing payments with no alerts
		| Status      |
		| PENDING PS  |
		| PENDING PS  |
		| PENDING TDD |
		| FINALIZED   |
		| REJECTED PS |
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the All Outgoings tab
	When I click the download excel button
	Then The outgoing file is saved in the downloads folder

	Examples:
		| user                           |
		| POM_Automation_PS_PracticeLead |

Scenario Outline: Create outgoing payment request and send to TCF-MO
	Given I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I create a new outgoing payment request with the following data
		| Document status | Customer ID | Account number | Additional information | Number of payments |
		| Received        | 402810      | 0771567472     | test information       | 1                  |
	When I send the payment to TCF-MO
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_TCFMO'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	Then The payment has 'PENDING TCF-MO' status in outgoing dashboard

	Examples:
		| user               |
		| POM_Automation_TF1 |

Scenario Outline: Send back outgoing payment to FO department by CS
	Given I have the following outgoing payment with no alerts and status 'OPEN'
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	When I return the payment with comment 'This is a test comment'
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	Then the payment has 'NOT VERIFIED' status in Dashboard

	Examples:
		| user              |
		| POM_Automation_CS |

Scenario Outline: Send back outgoing payment to FO department by PS
	Given I have the following outgoing payment with no alerts and status 'OPEN FOR INPUT'
	And I am logged into POM application as '<user>'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	When I return the payment with comment 'This is a test comment'
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	Then the payment has 'RETURNED' status in Dashboard

	Examples:
		| user                           |
		| POM_Automation_PS_PracticeLead |

Scenario Outline: Write comment in outgoing payment
	Given I have the following outgoing payment with no alerts and status 'IN PROGRESS'
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	When I add a comment 'This is a test comment for Outgoing Payment'
	Then In the comment section there is a comment displayed

Scenario Outline: Approve AFAS payment with TDD alert
	Given I have the following AFAS outgoing payment with '2.29' amount
	And I am logged into POM application as 'POM_Automation_EXPM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	And I open the AFAS payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the TDD Alert
	And I open the All Outgoings tab
	Then the AFAS payment has 'AUTHORIZED' status in Dashboard

Scenario Outline: Reject AFAS payment with TDD alert
	Given I have the following AFAS outgoing payment with '2.37' amount
	And I am logged into POM application as 'POM_Automation_EXPM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	And I open the AFAS payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the TDD Alert
	And I open the All Outgoings tab
	Then the AFAS payment has 'CANCELED' status in Dashboard

Scenario Outline: Upload document and preview it in outgoing payment
	Given I have the following outgoing payment with no alerts
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I open the attachements tab
	And I click on upload button
	And I select document type 'Payment Instruction' in upload attachements popup
	When I upload a document in popup
	And I click on upload button in attachements popup
	Then In the attachements section the document is displayed
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Outgoings tab
	And I open the payment from the Outgoing dashboard
	When I open the attachements tab
	Then The user can preview the attached document

Scenario Outline: Approve GBI Direct payment with TDD Alert
	Given I have the following GBI Direct '<paymentType>' outgoing payment with 'TDD' alert
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| paymentType   |
		| INTERNATIONAL |
		| INTERNAL      |
		| SEPA          |

Scenario Outline: Reject GBI Direct OT payment with TDD Alert
	Given I have the following GBI Direct '<paymentType>' outgoing payment with 'TDD' alert
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'CANCELLED' status in Dashboard

	Examples:
		| paymentType   |
		| INTERNATIONAL |
		| INTERNAL      |
		| SEPA          |

Scenario Outline: Approve MT101 payment with TDD Alert
	Given I have the following MT101 '<paymentType>' outgoing payment
	And I am logged into POM application as 'POM_Automation_TF3'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

	Examples:
		| paymentType   |
		| INTERNATIONAL |
		| INTERNAL      |
		| SEPA          |

Scenario Outline: Reject MT101 payment with TDD Alert
	Given I have the following MT101 '<paymentType>' outgoing payment
	And I am logged into POM application as 'POM_Automation_TF3'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are TDD alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the TDD Alert
	And I open the All Outgoings tab
	Then the payment has 'CANCELLED' status in Dashboard

	Examples:
		| paymentType   |
		| INTERNATIONAL |
		| INTERNAL      |
		| SEPA          |

Scenario: Approve Outgoing payment with IB Alert
    Given I have the following GBI Direct 'INTERNATIONAL' outgoing payment with 'IB' alert
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are IB alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I approve the IB Alert
	And I open the All Outgoings tab
	Then the payment has 'AUTHORIZED' status in Dashboard

Scenario: Reject Outgoing payment with IB Alert
    Given I have the following GBI Direct 'INTERNATIONAL' outgoing payment with 'IB' alert
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	And There are IB alerts displayed
	And I add a comment 'This is a test comment before approval'
	When I reject the IB Alert
	And I open the All Outgoings tab
	Then the payment has 'CANCELLED' status in Dashboard

Scenario: Manually reject an outgoing payment
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0709938667       | 111          | (EUR) EUROCLEAR BANK | TEST NAME        | 123999                 | TESTROXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Pending tab
	When I open the payment from the Outgoing dashboard
	And I manually reject the payment with comment 'Manually reject'
	And I open the All Outgoings tab
	Then the payment has 'MANUALLY REJECTED' status in Dashboard

	Scenario: Manually approve an outgoing payment
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0709938667       | 123          | (EUR) EUROCLEAR BANK | TEST NAME        | 123999                 | TESTROXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
	And I approve the overrides
	And I open the Authorized Queue tab
	Then the payment has 'INPUTTED' status in Dashboard
	And I logout from POM application
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the Authorized Queue tab
	And I open the payment from the Outgoing dashboard
	And I fill in the amount
	When I approve the Outgoing payment
	And I open the All Pending tab
	When I open the payment from the Outgoing dashboard
	And I manually approve the payment with comment 'Manually approve'
	And I open the All Outgoings tab
	Then the payment has 'MANUALLY APPROVED' status in Dashboard
