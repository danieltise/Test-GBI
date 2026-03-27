# Step Definition Pattern Examples

This file contains step definition patterns extracted from existing MORe project step files.
The agent should reference these patterns when determining if new steps are needed.

---

## Source Files Reference

All step definitions are located in:
`Projects/Project.MORe/Steps/`

| File | Purpose |
|------|---------|
| `LoginSteps.cs` | Login and tenant selection |
| `CustomerMenusSteps.cs` | Dashboard, navigation, application status |
| `CreateNewApplicationSteps.cs` | Application creation |
| `ClientIdentificationSteps.cs` | Tab navigation, customer data reading/editing |
| `AccountMaintenanceSteps.cs` | Account details, authorization |
| `CRPSteps.cs` | Client Risk Profiling |
| `DocumentsSteps.cs` | Document upload and verification |
| `ReviewDetailsSteps.cs` | Review functionality |
| `ExitSteps.cs` | Exit handling |

---

## 1. Step Definition Regex Patterns

### CustomerMenusSteps.cs Patterns
```csharp
// Navigate to specific screen with action
[When(@"I navigate to the (.*), (.*) Screen and use the Existing Customer.")]
public void WhenINavigateToTheScreenAndUseTheExistingCustomer(string tenant, string screen)

// Navigate to screen without action
[When(@"I navigate to the (.*), (.*) Screen.")]
public void WhenINavigateToTheScreen(string tenant, string screen)

// Navigate to customers
[When(@"I Navigate to Customers on (.*).")]
public void WhenINavigateToCustomersOn(string tenant)

// Application status change
[When(@"The (.*) Application Status change to '(.*)' on (.*).")]
public void WhenTheApplicationStatusChangeTo(string accountType, string status, string tenant)

// Open application variants
[When(@"I open the (.*) Application on (.*).")]
public void WhenIOpenTheApplicationOn(string accountType, string tenant)

[When(@"I open the (.*) Application with (.*) Status on (.*).")]
public void WhenIOpenTheApplicationWithStatusOn(string accountType, string status, string tenant)

// Navigate between account holders
[When(@"I Navigate To (.*) Account.")]
public void WhenINavigateToAccount(string accountType)
```

### ClientIdentificationSteps.cs Patterns
```csharp
// Open tab and read customer info
[When(@"I open the (.*) tab and read the Main (.*) Customer information on (.*).")]
public void WhenIOpenTheTabAndReadTheMainCustomerInformationOn(string tab, string customerType, string tenant)

[When(@"I open the (.*) tab and read the (.*) Customer information on (.*).")]
public void WhenIOpenTheTabAndReadTheCustomerInformationOn(string tab, string customerType, string tenant)

// Edit all fields
[When(@"I edit all the fields and save the (.*) tab on (.*).")]
public void WhenIEditAllTheFieldsAndSaveTheTabOn(string tab, string tenant)

// Edit mandatory fields
[When(@"I edit the mandatory fields and save the (.*) tab on (.*).")]
public void WhenIEditTheMandatoryFieldsAndSaveTheTabOn(string tab, string tenant)

// Edit Admin Update fields
[When(@"I edit the Admin Update fields and save the (.*) tab on (.*).")]
public void WhenIEditTheAdminUpdateFieldsAndSaveTheTabOn(string tab, string tenant)

// Tax Information specific patterns
[When(@"I edit the Tax Information tab with (.*) Type on (.*).")]
public void WhenIEditTheTaxInformationTabWithTypeOn(string taxType, string tenant)
```

### AccountMaintenanceSteps.cs Patterns
```csharp
// Complete account details
[When(@"I complete and save the (.*) Account Details.")]
public void WhenICompleteAndSaveTheAccountDetails(string tenant)

[When(@"I complete and save the New Created Account Details on (.*).")]
public void WhenICompleteAndSaveTheNewCreatedAccountDetailsOn(string tenant)

// Send to authorization
[When(@"I send the application to Authorization and the Application Status changed to TO BE AUTHORIZED.")]
public void WhenISendTheApplicationToAuthorization()

// Authorize application
[Then(@"I Authorize the application and the Application Status changed to '(.*)' on (.*).")]
public void ThenIAuthorizeTheApplicationAndTheApplicationStatusChangedTo(string status, string tenant)

[Then(@"I Authorize the Review and the Application Status changed to '(.*)' on (.*).")]
public void ThenIAuthorizeTheReviewAndTheApplicationStatusChangedTo(string status, string tenant)

// Open customer for authorization
[Then(@"I open the (.*) Customer To Be Authorized Application on (.*).")]
public void ThenIOpenTheCustomerToBeAuthorizedApplicationOn(string customerType, string tenant)
```

### CreateNewApplicationSteps.cs Patterns
```csharp
// Navigate to screens
[Given(@"I Navigate to Customer Screen and take the Existing T24 ID for (.*) on (.*) tenant.")]
public void GivenINavigateToCustomerScreenAndTakeTheExistingT24IDForOnTenant(string customerType, string tenant)

[Given(@"I Navigate to Registration Screen.")]
public void GivenINavigateToRegistrationScreen()

// Create applications
[Given(@"I create a new application on (.*) for a (.*) Account Type as an (.*) Product.")]
public void GivenICreateANewApplicationOnForAAccountTypeAsAnProduct(string tenant, string accountType, string productType)

[Given(@"I create a Duplicate application on (.*) for a (.*) Account Type as an (.*) Product.")]
public void GivenICreateADuplicateApplicationOnForAAccountTypeAsAnProduct(string tenant, string accountType, string productType)

// Application list verification
[When(@"The (.*) Application is Created and is displayed at the top (.*) Application List with '(.*)' status.")]
public void WhenTheApplicationIsCreatedAndIsDisplayedAtTheTopApplicationListWithStatus(string accountType, string tenant, string status)
```

### LoginSteps.cs Patterns
```csharp
[Given(@"the user is on the Login page.")]
public void GivenTheUserIsOnTheLoginPage()

[When(@"the user logs in as (.*).")]
public void WhenTheUserLogsInAs(string user)

[When(@"the user selects and continues with the (.*) Tenant.")]
public void WhenTheUserSelectsAndContinuesWithTheTenant(string tenant)

[When(@"the user is on Dashboard Screen and Welcome Message is displayed for (.*).")]
public void WhenTheUserIsOnDashboardScreenAndWelcomeMessageIsDisplayedFor(string username)

[Then(@"the Create New Application Button is enabled.")]
public void ThenTheCreateNewApplicationButtonIsEnabled()

[When(@"I logout from MORe application.")]
public void WhenILogoutFromMOReApplication()
```

### ReviewDetailsSteps.cs Patterns
```csharp
[When(@"I click on Review button, select and save the (.*) Review Type.")]
public void WhenIClickOnReviewButtonSelectAndSaveTheReviewType(string reviewType)
```

---

## 2. Customer Type Parameter Values

The steps use consistent customer type naming:

### For Main Account Holder
| Account Type | Customer Type Parameter |
|-------------|------------------------|
| Single | `Single` or `Main Single` |
| Conjoint | `Main Conjoint` |
| Empowered-Child | `Main Empowered-Child` |
| Empowered-Child II (2 parents) | `Main Empowered-Child II` |
| Single with POA | `Main Single` |
| Empowered | `Main Empowered` |
| Power of Attorney | `Main Power of Attorney` |

### For Secondary Account Holders
| Account Type | Secondary Customer Type |
|-------------|------------------------|
| Conjoint | `Conjoint` or `Second Conjoint` |
| Empowered-Child (1 parent) | `Empowered One` |
| Empowered-Child (2 parents) | `Empowered One II`, `Empowered Two` |
| Single with POA | `Power of Attorney` or `POA` |

---

## 3. Step Implementation Patterns (Switch Statements)

### Customer Type Switch Pattern
```csharp
switch (customerType)
{
    case "Single":
    case "Main Single":
        // Single account holder logic
        break;
    case "Main Conjoint":
        // Main conjoint logic
        break;
    case "Conjoint":
    case "Second Conjoint":
        // Secondary conjoint logic
        break;
    case "Main Empowered-Child":
        // Main empowered-child logic
        break;
    case "Empowered One":
        // First parent empowered logic
        break;
    case "Empowered Two":
        // Second parent empowered logic (Germany only)
        break;
    case "Main Power of Attorney":
    case "POA":
        // POA logic
        break;
}
```

### Tenant Switch Pattern
```csharp
switch (tenant)
{
    case "Germany":
        // Germany-specific logic
        break;
    case "Netherlands":
        // Netherlands-specific logic
        break;
}
```

---

## 4. Tab Name Constants

```csharp
// Client Identification Tabs
"Personal Data"
"Address / Contact Data"
"Identification & Verification"
"Tax Information"
```

---

## 5. Status Values

```csharp
// Application Status Values
"INITIAL SCREENING"
"OPEN"
"DUPLICATE HIT"
"TO BE AUTHORIZED"
"AUTHORIZED"
"REJECTED"
```

---

## 6. Screen Names

```csharp
// Screen Names for Navigation
"On Boarding"
"Account Maintenance"
"Client Risk Profiling"
"Documents"
"Dashboard"
"Registration"
"Customers"
```

---

## 7. Account Type Navigation Mapping

When navigating between account holders using `I Navigate To (.*) Account.`:

| Navigation Parameter | Description |
|---------------------|-------------|
| `Main Conjoint` | Navigate to main conjoint holder |
| `Second Conjoint` | Navigate to second conjoint holder |
| `Main Single` | Navigate to single account holder |
| `POA` | Navigate to POA holder |
| `Empowered-Child` | Navigate to main empowered-child |
| `Empowered-Child One` | Navigate to first parent |
| `Empowered-Child Two` | Navigate to second parent (Germany only) |
| `Empowered-Child One II` | Navigate to first parent (2-parent variant) |
| `Empowered-Child II` | Navigate to child in 2-parent variant |
