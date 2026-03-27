Feature: Outgoing TR Alerts

Scenario: Create Outgoing payment with TR 17 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0709898673       | 10.28        | (EUR) Commerzbank AG | MY CUSTOMER      | 123999                 | ABCDTRXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
    Then The payment has the following TR alerts
	     | TR Alerts                             |
	     | 17. Meaningless beneficiary name      |

Scenario: Create Outgoing payment with TR 18 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0709898673       | 10.28        | (EUR) Commerzbank AG | TEST NAME        | 123999                 | ABCDCUXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
    Then a warning message is displayed 'Payment could not be approved. - Payment has alerts which are marked as errors.'
    Then The payment has the following TR alerts
	     | TR Alerts                                      |
	     | 18. Beneficiary bank country in Blacklist      |

Scenario: Create Outgoing payment with TR 19 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0709898673       | 10.19        | (EUR) Commerzbank AG | TEST NAME        | 123999                 | CRESGIGIXXX      | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
    Then a warning message is displayed 'Payment could not be approved. - Payment has alerts which are marked as errors.'
    Then The payment has the following TR alerts
	     | TR Alerts                            |
	     | 19. Restricted bank BIC              |

Scenario: Create Outgoing payment with TR 26 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank        | Payment Detail | Charge Code |
	    | 0709898673       | 10.19        | (EUR) Commerzbank AG | TEST NAME        | NL50ABNA0431037590     | BANK ROSSIYSKI CAPITAL  | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
    Then The payment has the following TR alerts
	     | TR Alerts                            |
	     | 26. Restricted bank name             |

Scenario: Create Outgoing payment with TR 28 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank  | Payment Detail | Charge Code |
	    | 0709898673       | 10.19        | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTAEXX          | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
    Then The payment has the following TR alerts
	     | TR Alerts                            |
	     | 28. POP code is missing              |