Feature: FilterRequestsInDashboards

@GC_905 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by Customer
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the customer
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_906 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by CUF
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the CUF
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_907 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by Amount
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the Amount From
	And I fill in the Amount To
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_908 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by Currency
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the Currency
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_909 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by Status
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the Status
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_910 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Front Office user can filter requests by Back Office Department
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<FO user>'
	And I expand the filters section
	And I fill in the Back Office Department
	When I press Apply
	Then only filtered requests are displayed in the grid

	Examples:
		| FO user | department |
		| DealCL  | CL         |
		| DealTF1 | TF1        |

@GC_911 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by Customer
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the customer
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_912 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by CUF
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the CUF
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_913 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by Amount
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the Amount From
	And I fill in the Amount To
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_914 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by Currency
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the Currency in BO dashboard
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_915 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by General Status
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the General Status in BO dashboard
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_1390 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by Department Status
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the Department status in BO dashboard
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |

@GC_916 @GC_904 @RecommendedForAutomation @Automated
Scenario Outline: Back Office user can filter requests by Assignee
	Given I have a '<department>' 'cash' utilization request with status 'PROGRESS' and the following tasks
		| Department | TaskStatus | Assignee |
		| BSS        | PROGRESS   | DealBSS  |
		| CCD        | PROGRESS   | DealCCD  |
		| CFI        | PROGRESS   | DealCFI  |
		| CS         | PROGRESS   | DealCS   |
	And I am logged into DEAL application as '<BO user>'
	And I expand the filters section
	And I fill in the Assignee in BO dashboard as '<BO user>'
	When I press Apply
	Then only filtered requests are displayed in the BO grid

	Examples:
		| BO user | department |
		| DealBSS | CL         |
		| DealCS  | TF1        |