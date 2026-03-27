Feature: Outgoing TDD Alerts

Scenario: Create Outgoing payment with TDD 32 Alert
	Given I have the following outgoing payment with 'TDD' alert
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the Input Queue tab
	And I open the payment from the Outgoing dashboard
	When I approve the Outgoing payment
	And I approve the overrides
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
	Then The payment has the following TDD alerts
	     | TDD Alerts                                           |
	     | 32. Outgoing transaction to a risky counterparty     |

Scenario: Create Outgoing payment with TDD 24 25 Alert
	Given I have the following MT101 'INTERNATIONAL' outgoing payment
	And I am logged into POM application as 'POM_Automation_TF3'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	When I open the payment from the Outgoing dashboard
	Then The payment has the following TDD alerts
	     | TDD Alerts                                                              |
	     | 24. MT101 payment instruction needs your approval                       |
	     | 25. Value date is NOT today. If it should be today, please return to PS |

Scenario: Create Outgoing payment with TDD 18 Alert
Given I have the following GBI Direct 'INTERNAL' outgoing payment
	And I am logged into POM application as 'POM_Automation_CM'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	Then The payment has the following TDD alerts
	     | TDD Alerts                                    |
	     | 18. Outgoing-Transactions without explanation |

Scenario: Create Outgoing payment with TDD 12 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0771557787       | 50001        | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTABXX         | TEST DETAILS   | OUR         |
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
	Then The payment has the following TDD alerts
	     | TDD Alerts                                                            |
	     | 12. Outgoing transaction to High Risk Offshore jurisdiction-Corporate |

Scenario: Create Outgoing payment with TDD 13 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0771557787       | 200001       | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTEGXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
	Then I approve the overrides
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
	Then The payment has the following TDD alerts
	     | TDD Alerts                                                    |
	     | 13. Outgoing transaction to High Risk jurisdiction-Corporate  |

Scenario: Create Outgoing payment with TDD 14 15 16 17 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No   | Beneficiary Bank | Payment Detail     | Charge Code |
	    | 0709899238       | 200001       | (EUR) Commerzbank AG | TEST NAME        | 12395912                 | TESTABXX         | TESTING  DETAILS   | OUR         |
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
	Then The payment has the following TDD alerts
	     | TDD Alerts																	|
	     | 14. Outgoing transaction to High Risk Offshore jurisdiction-Individual       |
	     | 15. Outgoing transaction to High Risk jurisdiction-Individual				|
	     | 16. Outgoing-All transactions from Individuals								|
	     | 17. Outgoing-Non-contra account transactions									|

Scenario: Create Outgoing payment with TDD 20 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0771557787       | 5005         | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTROXX         | TEST GAMBLING  | OUR         |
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
	Then The payment has the following TDD alerts
	     | TDD Alerts                                                   |
	     | 20. Outgoing-Transactions with enhanced AML and TF risks     |

Scenario: Create Outgoing payment with TDD 19 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0771557787       | 100001       | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTROXX         | TEST ROYALTY   | OUR         |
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
	Then The payment has the following TDD alerts
	     | TDD Alerts                                         |
	     | 19. Outgoing-Transactions with enhanced tax risks  |

Scenario: Create Outgoing payment with TDD 29 Alert
	Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNATIONAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No    | Beneficiary Name | Beneficiary Account No | Beneficiary Bank | Payment Detail | Charge Code |
	    | 0265701015       | 101          | (EUR) Commerzbank AG | TEST NAME        | 123999                 | TESTBYXX         | TEST DETAILS   | OUR         |
    When I approve the Outgoing payment
	Then I approve the overrides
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
	Then The payment has the following TDD alerts
	     | TDD Alerts																	|
	     | 29. Outgoing transaction to potentially Increased Monitoring country         |

Scenario: Create Outgoing payment with TDD 27 Alert
    Given I have the following generic outgoing payment
	And I am logged into POM application as 'POM_Automation_PS_Junior'
	And I open the Outgoing dashboard
	And I open the payment from the Outgoing dashboard
	And I select the 'INTERNAL' payment
	And I fill in the mandatory fields with the following data
	    | Debit Account No | Debit Amount | Credit Account No | CreditCurrency  | Payment Detail |
	    | 0709937776       | 111          | 0709900694        | EUR             | TEST DETAILS   | 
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
	Then The payment has the following TDD alerts
	     | TDD Alerts							      |
	     | 27. Internal transfer to GMS account       |

Scenario: Create Outgoing payment with TDD 30 Alert
    Given I have the following GBI Direct 'INTERNATIONAL' outgoing payment with 'Restricted Bank' alert
	And I am logged into POM application as 'POM_Automation_PS_PracticeLead'
	And I open the Outgoing dashboard
	And I open the All Pending tab
	And I open the payment from the Outgoing dashboard
	Then The payment has the following TDD alerts
	     | TDD Alerts						|
	     | 30. Restricted bank BIC-IB       |

Scenario: Create Outgoing payment with TDD 26 Alert
	Given I have the following AFAS outgoing payment with '250003' amount
	And I am logged into POM application as 'POM_Automation_EXPM'
	And I open the Outgoing dashboard
	And I open the Alerts tab
	And I open the AFAS payment from the Outgoing dashboard
	Then The payment has the following TDD alerts
	     | TDD Alerts						           |
	     | 26. AFAS payment higher than EUR 250K       |