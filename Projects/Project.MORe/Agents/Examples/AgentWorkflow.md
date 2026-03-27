# Agent Workflow Examples

This file contains detailed walkthrough examples showing how the agent applies its rules.

---

## 1. Concrete Example: Processing Personal Data Tab Documentation

This section demonstrates the **complete agent workflow** using real documentation.

### Input

**Documentation**: `personal_data_tab_requirements.md`
**Target Feature File**: `5.OnboardingFlow.feature`

### Phase 1: Documentation Analysis

**Rule 1 - Element Identification**:
```
DOCUMENTATION TITLE: "Personal Data Tab -- Requirements"
DOCUMENTATION OVERVIEW: "I want to have a 'Personal Data' tab within the 
                         Client Identification menu where all personal 
                         details of customers are filled in and visible."

EXTRACTED:
  ElementType: Tab
  ElementName: "Personal Data"
  ParentContext: Client Identification menu (Onboarding)
  Domain: Customer personal details
```

**Rule 2 - Field Analysis**:
```
FIELD TABLE ANALYSIS:
  Total Fields: ~20
  Mandatory (M): First name, Initials, Last name, Gender, Date of birth, 
                 Place of birth, Primary citizenship, Tax ID, Profession, 
                 Marital status, FATCA status, CRS status
  Optional (O): Last name prefix, Title/Academic degree, Country of birth,
                Secondary citizenship, Internet banking username, Note
  Conditional: Secondary Tax ID (if secondary citizenship filled),
               US Tax ID (if FATCA = US)

VALIDATION RULES FOUND:
  - Tax ID: Exactly 11 digits, specific algorithm
  - Date of birth: No future dates
  - Internet banking username: Auto-generated format, duplicate check

IMPLICATIONS:
  - "All fields" flow: covers all 20 fields
  - "Mandatory fields" flow: covers ~12 mandatory fields
  - Potential negative tests: Tax ID validation, future date validation
```

**Rule 3 - Action Derivation**:
```
DOCUMENTATION ACTIONS:
  - "filled in" → Edit action
  - "visible" → Read action
  - Implied save functionality

DERIVED ACTIONS:
  1. Open/Navigate to tab
  2. Read existing information
  3. Edit/Fill fields
  4. Save changes
```

### Phase 2: Feature File Analysis

**Rule 4 - Pattern Discovery**:
```
SCANNED 5.OnboardingFlow.feature for similar tabs...

FOUND PATTERNS:
  Address / Contact Data tab:
    "When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>."
    "When I edit all the fields and save the Address / Contact Data tab on <tenant>."
  
  Tax Information tab:
    "When I open the Tax Information tab and read the Main Single Customer information on <tenant>."
    "When I edit the Tax Information tab with TFA Amount Type on <tenant>."

DISCOVERED TEMPLATE:
    Pattern A (standard tabs): 
      When I open the {TabName} tab and read the {CustomerType} Customer information on <tenant>.
      When I edit {FieldScope} and save the {TabName} tab on <tenant>.
    
    Pattern B (special handling - Tax Info):
      When I open the {TabName} tab and read the {CustomerType} Customer information on <tenant>.
      When I edit the {TabName} tab with {SpecialParam} on <tenant>.

SELECTED: Pattern A (Personal Data is standard data-entry tab)
```

**Rule 5 - Position Determination**:
```
DOCUMENTATION CONTEXT:
  "Personal Data tab" - typically first in customer data collection

FEATURE FILE SEQUENCE ANALYSIS:
  Current flow: [Login] → [Create App] → [Open App] → [Navigate to Onboarding] 
                → ??? → [Address/Contact] → [Tax Info] → [Risk Profiling]...

POSITION HINT FROM DOCUMENTATION:
  "Personal details of customers" = foundational customer data
  Should come BEFORE Address/Contact (contact info builds on personal)

DETERMINATION:
  Position: First tab in onboarding sequence
  Anchor: "When I navigate to the <tenant>, On Boarding Screen."
  InsertAfter: This navigation step
```

### Phase 3: Test Scenario Derivation

**Rule 10 - Coverage Scope**:
```
DOCUMENTATION SCOPE: "all personal details of customers"
  → Applies to ALL customer types (Single, Conjoint, Empowered, POA)

FEATURE FILE SCENARIOS:
  ALL FIELDS section: @More_24 through @More_30
  MANDATORY FIELDS section: @More_31 through @More_37

SCOPE RESULT:
  Update ALL onboarding scenarios (14 total)
```

**Rule 11 - Positive Flow**:
```
GENERATED POSITIVE STEPS:

For "All Fields" scenarios:
  When I open the Personal Data tab and read the {CustomerType} Customer information on <tenant>.
  When I edit all the fields and save the Personal Data tab on <tenant>.

For "Mandatory Fields" scenarios:
  When I open the Personal Data tab and read the {CustomerType} Customer information on <tenant>.
  When I edit the mandatory fields and save the Personal Data tab on <tenant>.
```

**Rule 12 - Negative Flow Opportunities**:
```
VALIDATION-BASED NEGATIVE SCENARIOS (optional, new scenarios):

From "Tax ID: Exactly 11 digits":
  Scenario: Personal Data - Tax ID with invalid length shows error
  
From "Date of birth: Future dates not allowed":
  Scenario: Personal Data - Future date of birth shows error

From "Internet banking username: duplicate check":
  Scenario: Personal Data - Duplicate username shows warning

Note: These would be NEW scenarios, not modifications to existing happy-path flows.
```

### Phase 4: Step Generation

**Rule 14 - Wording Consistency**:
```
DISCOVERED VOCABULARY:
  ✅ "open ... tab and read" 
  ✅ "edit all the fields and save"
  ✅ "edit the mandatory fields and save"
  ✅ "Customer information on <tenant>"

GENERATED STEPS USE SAME VOCABULARY
```

**Rule 15 - Element Name**:
```
FROM DOCUMENTATION: "Personal Data" (exact)
GENERATED: "Personal Data tab" (matches pattern)
```

### Final Output

**Generated Steps for @More_24 (Single, All Fields)**:
```gherkin
When I navigate to the <tenant>, On Boarding Screen.
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.
When I open the Address / Contact Data tab and read the Main Single Customer information on <tenant>.
```

**Generated Steps for @More_25 (Conjoint, All Fields) - Two Sections**:
```gherkin
# Main Conjoint section:
When I open the Personal Data tab and read the Main Conjoint Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.

# After "When I Navigate To Conjoint Account.":
When I open the Personal Data tab and read the Conjoint Customer information on <tenant>.
When I edit all the fields and save the Personal Data tab on <tenant>.
```

**Generated Steps for @More_31 (Single, Mandatory Fields)**:
```gherkin
When I open the Personal Data tab and read the Main Single Customer information on <tenant>.
When I edit the mandatory fields and save the Personal Data tab on <tenant>.
```

### Summary

| Phase | Rule Applied | Outcome |
|-------|--------------|---------|
| Documentation Analysis | Rule 1: Element Identification | Tab named "Personal Data" |
| Documentation Analysis | Rule 2: Field Analysis | 20 fields, 12 mandatory, validations identified |
| Documentation Analysis | Rule 3: Action Derivation | Open → Read → Edit → Save pattern |
| Feature File Analysis | Rule 4: Pattern Discovery | 2-step tab pattern discovered |
| Feature File Analysis | Rule 5: Position Determination | After "navigate to Onboarding Screen" |
| Scenario Derivation | Rule 10: Coverage Scope | All 14 onboarding scenarios |
| Scenario Derivation | Rule 11: Positive Flow | Standard edit steps for each flow type |
| Step Generation | Rule 14: Wording Consistency | Matched existing vocabulary |
| Step Generation | Rule 15: Element Name | "Personal Data" from documentation |

---

## 2. Update Instruction Format Examples

### JSON Format for Step Additions

```json
{
  "updateType": "stepAddition",
  "targetFeature": "5.OnboardingFlow.feature",
  "documentation": {
    "source": "GBI-Personal Data tab-290126-150223.pdf",
    "summary": "Add new tab for Identification & Verification",
    "newElement": {
      "type": "tab",
      "name": "Identification & Verification",
      "workflowPosition": "after Address/Contact Data, before Tax Information",
      "actions": ["open and read", "edit and save"]
    }
  },
  "updateInstructions": {
    "discoverPatternFrom": "similar tabs in feature file",
    "applyTo": "all scenarios with onboarding tab steps",
    "respectFlowTypes": true,
    "respectSectionBoundaries": true,
    "respectExclusions": true
  }
}
```

### Simplified Text Format

```
Feature: 5.OnboardingFlow.feature
Documentation Source: GBI-Personal Data tab PDF

NEW ELEMENT:
  Type: Tab
  Name: Identification & Verification
  Position: After Address/Contact Data, Before Tax Information

INSTRUCTIONS:
  - Discover step pattern from existing similar tabs in the feature
  - Apply to all scenarios that have onboarding tab steps
  - Respect flow type variations (all fields vs mandatory)
  - Apply to all customer sections within each scenario
  - Respect any exclusions (commented sections)
```

### Minimal Format (Agent Infers Everything)

```
Add "Identification & Verification" tab to 5.OnboardingFlow.feature
Based on: GBI-Personal Data tab documentation
```

The agent will:
1. Analyze existing tabs to discover the step pattern
2. Determine insertion position from documentation context
3. Apply to all relevant scenarios automatically

---

## 3. Input Requirements Format (MORe-Inspired Pattern)

```json
{
  "id": "More_04",
  "featureName": "2.CreateNewApplication",
  "title": "Create a new Single application with IB Account Type",
  "description": "User can create a new Single account application with Internetbanking product type",
  "workflowType": "CreateApplication",
  "accountTypes": ["Single", "Conjoint", "Empowered-Child_One"],
  "productTypes": ["Internetbanking", "Offline", "Gouden Internet Rekening"],
  "tenants": ["Germany", "Netherlands"],
  "userRoles": ["InputterUser", "AuthorizerUser", "ViewerUser"],
  "mainFlows": [
    "User logs into the application",
    "User selects tenant from list",
    "User clicks Create New Application button",
    "User selects account type and product type",
    "Application is created with INITIAL SCREENING status",
    "Application status transitions to OPEN",
    "User can view application in application list"
  ],
  "alternativeFlows": [
    "User creates application with Offline product type",
    "User creates application in different tenant (Netherlands)",
    "User creates Conjoint account application"
  ],
  "edgeCases": [
    "Viewer user cannot create application (button disabled)",
    "User attempts to create duplicate application"
  ],
  "statusTransitions": [
    "INITIAL SCREENING -> OPEN"
  ],
  "exampleParameters": {
    "inputterUsers": ["TstInputterUser", "InputterUser"],
    "authorizerUsers": ["TstAuthorizerUser", "AuthorizerUser"],
    "tenants": ["Germany", "Netherlands"],
    "accountTypes": ["Single", "Conjoint", "Empowered-Child_One"],
    "productTypes": ["Internetbanking", "Offline", "Gouden Internet Rekening"]
  }
}
```

---

## 4. Usage Examples

### Basic Usage - Update Existing Feature File

```csharp
var agent = new GenerateUpdatedTestScenariosAgent();

var sourceFeatureFile = @"d:\Garanti\...\Features\2.CreateNewApplication.feature";
var intermediaryFolder = @"d:\Garanti\AutomationTests\IntermediaryFeatures";

var updateInstruction = @"{
  ""targetFeature"": ""2.CreateNewApplication"",
  ""targetScenario"": ""More_04"",
  ""documentation"": ""Add validation that application number is generated"",
  ""newSteps"": [
    {
      ""position"": ""after"",
      ""anchor"": ""When The <accountType> Application Status change to 'OPEN' on <tenant>"",
      ""step"": ""Then Application number is generated and displayed""
    }
  ]
}";

var response = await agent.UpdateFeatureAsync(
    sourceFeatureFile,
    intermediaryFolder,
    updateInstruction
);
```

### Batch Update Multiple Features

```csharp
var featuresToUpdate = new[] {
    @"2.CreateNewApplication.feature",
    @"3.EditNewApplication.feature",
    @"5.OnboardingFlow.feature"
};

var response = agent.BatchUpdate(
    featuresToUpdate,
    sourceFolder,
    intermediaryFolder,
    updateInstruction
);
```

---

## 5. Response Structure

### Success Response
```csharp
{
    Success = true,
    Message = "Successfully updated SpecFlow feature file",
    Data = {
        FeatureName = "2.CreateNewApplication",
        OriginalFilePath = "d:\\...\\2.CreateNewApplication.feature",
        UpdatedFilePath = "d:\\...\\IntermediaryFeatures\\2.CreateNewApplication.feature",
        ScenariosModified = 2,
        StepsAdded = 3,
        ChangesSummary = "Added validation steps to More_04 and More_05"
    }
}
```

### Failure Response
```csharp
{
    Success = false,
    Message = "Failed to generate SpecFlow feature file",
    ErrorDetails = "[Exception message details]"
}
```
