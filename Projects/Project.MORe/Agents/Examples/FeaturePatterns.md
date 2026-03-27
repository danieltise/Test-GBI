# Feature File Pattern Examples

This file contains example patterns extracted from existing MORe feature files.
The agent should reference these patterns when generating new scenarios or steps.

---

## 1. Scenario Structure Patterns

### Single Account Scenario (Duplicate Flow)
```gherkin
@More_78 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Single account with existing Data
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Single on <tenant> tenant.
	Given I Navigate to Registration Screen.
	Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
	When I open the Single Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Sinlge Customer information on <tenant>.
	When I edit all the fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Single Customer information on <tenant>.
	When I edit the Tax Information tab with TFA Amount Type on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I complete and save the New Created Account Details on <tenant>.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customers on <tenant>.
	Then I open the Single Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | accountType | productType              | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | Single      | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Single      | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
```

### Conjoint Account Scenario (Multi-Section Pattern)
```gherkin
@More_79 @Automated @RecommendedForAutomation
Scenario Outline: Duplicate Onboarding Flow for Conjoint account (happy flow)
	Given the user is on the Login page.
	When the user logs in as <user>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
	Then the Create New Application Button is enabled.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Main Conjoint on <tenant> tenant.
	Given I Navigate to Customer Screen and take the Existing T24 ID for Second Conjoint on <tenant> tenant.
	Given I Navigate to Registration Screen.
	Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
	When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
	When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
	# --- MAIN CONJOINT SECTION ---
	When I open the Main Conjoint Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	When I click on Review button, select and save the Administrative Update Review Type.
	When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Main Conjoint Customer information on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Main Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with NV Certificate Type on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I complete and save the New Created Account Details on <tenant>.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	# --- SECOND CONJOINT SECTION ---
	Given I Navigate to Registration Screen.
	When I open the Second Conjoint Application with Duplicate Hit Status on <tenant>.
	When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
	When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the Admin Update fields and save the Personal Data tab on <tenant>.
	When I open the Address / Contact Data tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
	When I edit all the fields and save the Address / Contact Data tab on <tenant>.
	When I open the Identification & Verification tab and read the Conjoint Customer information on <tenant>.
	When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.
	When I open the Tax Information tab and read the Conjoint Customer information on <tenant>.
	When I edit the Tax Information tab with Not Applicable Type on <tenant>.
	When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
	# --- AUTHORIZATION SECTION ---
	When I logout from MORe application.
	When the user logs in as <authuser>.
	When the user selects and continues with the <tenant> Tenant.
	When the user is on Dashboard Screen and Welcome Message is displayed for <authusername>.
	When I Navigate to Customers on <tenant>.
	Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
	When I navigate to the <tenant>, Account Maintenance Screen.
	When I Navigate To Main Conjoint Account.
	Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
Examples:
	| user            | tenant      | username            | accountType | productType              | authuser          | authusername          |
	| TstInputterUser | Germany     | TstInputterUsername | Conjoint    | Internetbanking          | TstAuthorizerUser | TstAuthorizerUsername |
	| TstInputterUser | Netherlands | TstInputterUsername | Conjoint    | Gouden Internet Rekening | TstAuthorizerUser | TstAuthorizerUsername |
```

---

## 2. Step Patterns by Category

### Login & Navigation Steps
```gherkin
Given the user is on the Login page.
When the user logs in as <user>.
When the user selects and continues with the <tenant> Tenant.
When the user is on Dashboard Screen and Welcome Message is displayed for <username>.
Then the Create New Application Button is enabled.
When I logout from MORe application.
```

### Customer/Registration Navigation Steps
```gherkin
Given I Navigate to Customer Screen and take the Existing T24 ID for Single on <tenant> tenant.
Given I Navigate to Customer Screen and take the Existing T24 ID for Main Conjoint on <tenant> tenant.
Given I Navigate to Customer Screen and take the Existing T24 ID for Second Conjoint on <tenant> tenant.
Given I Navigate to Registration Screen.
When I Navigate to Customers on <tenant>.
```

### Application Creation Steps
```gherkin
Given I create a new application on <tenant> for a <accountType> Account Type as an <productType> Product.
Given I create a Duplicate application on <tenant> for a <accountType> Account Type as an <productType> Product.
When The <accountType> Application is Created and is displayed at the top <tenant> Application List with 'INITIAL SCREENING' status.
When The <accountType> Application Status change to 'OPEN' on <tenant>.
When The <accountType> Application Status change to 'DUPLICATE HIT' on <tenant>.
```

### Open Application Steps (by account type)
```gherkin
# Single Account
When I open the Single Application on <tenant>.
When I open the Single Application with Duplicate Hit Status on <tenant>.
When I open the Main Single Application with Duplicate Hit Status on <tenant>.

# Conjoint Account
When I open the Main Conjoint Application with Duplicate Hit Status on <tenant>.
When I open the Second Conjoint Application with Duplicate Hit Status on <tenant>.

# Empowered-Child Account
When I open the Empowered-Child Application on <tenant>.
When I open the Empowered-Child Application with Duplicate Hit Status on <tenant>.
When I open the Empowered-Child One Application with Duplicate Hit Status on <tenant>.
When I open the Empowered-Child II Application on <tenant>.

# POA Account
When I open the POA Application with Duplicate Hit Status on <tenant>.

# Empowered Account (Germany only)
When I open the Empowered Application on <tenant>.
```

### Screen Navigation Steps
```gherkin
When I navigate to the <tenant>, On Boarding Screen.
When I navigate to the <tenant>, On Boarding Screen and use the Existing Customer.
When I navigate to the <tenant>, Account Maintenance Screen.
When I navigate to the <tenant>, Client Risk Profiling Screen.
When I navigate to the <tenant>, Documents Screen.
```

### Tab Steps Pattern (Client Identification)
```gherkin
# Open and Read Pattern
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
When I open the Personal Data tab and read the Main Empowered-Child Customer information on <tenant>.
When I open the Personal Data tab and read the Empowered One Customer information on <tenant>.
When I open the Personal Data tab and read the Empowered Two Customer information.
When I open the Personal Data tab and read the Main Power of Attorney Customer information on <tenant>.

# Same pattern applies for other tabs:
When I open the Address / Contact Data tab and read the {CustomerType} Customer information on <tenant>.
When I open the Identification & Verification tab and read the {CustomerType} Customer information on <tenant>.
When I open the Tax Information tab and read the {CustomerType} Customer information on <tenant>.
```

### Edit & Save Steps Pattern
```gherkin
# All Fields Edit
When I edit all the fields and save the Personal Data tab on <tenant>.
When I edit all the fields and save the Address / Contact Data tab on <tenant>.
When I edit all the fields and save the Identification & Verification tab on <tenant>.

# Mandatory Fields Edit
When I edit the mandatory fields and save the Personal Data tab on <tenant>.
When I edit the mandatory fields and save the Address / Contact Data tab on <tenant>.
When I edit the mandatory fields and save the Identification & Verification tab on <tenant>.

# Admin Update Edit
When I edit the Admin Update fields and save the Personal Data tab on <tenant>.

# Tax Information (special patterns)
When I edit the Tax Information tab with TFA Amount Type on <tenant>.
When I edit the Tax Information tab with NV Certificate Type on <tenant>.
When I edit the Tax Information tab with Not Applicable Type on <tenant>.
```

### Account Maintenance Steps
```gherkin
When I complete and save the <tenant> Account Details.
When I complete and save the New Created Account Details on <tenant>.
When I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.
```

### Navigation Between Account Holders
```gherkin
When I Navigate To Main Conjoint Account.
When I Navigate To Second Conjoint Account.
When I Navigate To POA Account.
When I Navigate To Main Single Account.
When I Navigate To Empowered-Child Account.
When I Navigate To Empowered-Child One Account.
When I Navigate To Empowered-Child Two Account.
When I Navigate To Empowered-Child One II Account.
When I Navigate To Empowered-Child II Account.
```

### Authorization Steps
```gherkin
Then I open the Single Customer To Be Authorized Application on <tenant>.
Then I open the Main Conjoint Customer To Be Authorized Application on <tenant>.
Then I open the Second Conjoint Customer To Be Authorized Application on <tenant>.
Then I open the POA Customer To Be Authorized Application on <tenant>.
Then I open the Empowered-Child Customer To Be Authorized Application on <tenant>.
Then I open the Empowered-Child One Customer To Be Authorized Application on <tenant>.

Then I Authorize the application and the Application Status changed to 'AUTHORIZED' on <tenant>.
Then I Authorize the Review and the Application Status changed to 'AUTHORIZED' on <tenant>.
```

### Review Steps
```gherkin
When I click on Review button, select and save the Administrative Update Review Type.
```

---

## 3. Customer Type Naming Conventions

| Account Type | Main Customer | Secondary Customer |
|-------------|---------------|-------------------|
| Single | Main Single Customer | - |
| Conjoint | Main Conjoint Customer | Conjoint Customer |
| Empowered-Child (1 parent) | Main Empowered-Child Customer | Empowered One Customer |
| Empowered-Child (2 parents) | Main Empowered-Child II Customer | Empowered One II Customer, Empowered Two Customer |
| Single with POA | Main Single Customer | Main Power of Attorney Customer |
| Empowered | Main Empowered Customer | - |
| Power of Attorney | Main Power of Attorney Customer | - |

---

## 4. Examples Table Patterns

### Tenant-Specific Product Types
```gherkin
Examples:
	| tenant      | productType              |
	| Germany     | Internetbanking          |
	| Germany     | Offline                  |
	| Netherlands | Gouden Internet Rekening |
	| Netherlands | Gouden Klaver Rekening   |
```

### Standard User Columns
```gherkin
Examples:
	| user            | username            | authuser          | authusername          |
	| TstInputterUser | TstInputterUsername | TstAuthorizerUser | TstAuthorizerUsername |
```

---

## 5. Commented-Out Section Pattern (Exclusions)

When sections are excluded (e.g., Documents, Risk Profiling), they appear commented:
```gherkin
	# When I navigate to the <tenant>, Documents Screen.
	# When I upload a document with the following characteristics on <tenant> Tenant.
	# 	| DocumentCategory | DocumentType | Status   | DocumentName        |
	# 	| Account Opening  | ID Copies    | Received | PDF Test Sample.pdf |
	# When The <tenant>, Due Diligence document is successfully uploaded, is displayed on the table.
```

---

## 6. Tag Conventions

```gherkin
@More_XX          # Scenario ID (sequential numbering)
@Automated        # Scenario is automated
@RecommendedForAutomation  # Marked for automation
```
