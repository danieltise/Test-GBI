# Subagent: Test Design — Gap Analysis

## Overview

Subagent of the **Test Design Agent** (Stage 2). Analyzes existing feature files to build a coverage map and identify gaps against the requirements model.

**Parent Agent:** [2_TestDesignAgent.md](../2_TestDesignAgent.md)
**Invocation Trigger:** `existingFeatureFiles` provided in pipeline input

---

## Purpose

- Parse existing `.feature` files to catalog what is already tested
- Build a coverage map of functional areas, state transitions, authorizations, integrations, user variants, validations, edge cases
- Extract vocabulary (action verbs, objects, contexts, tags) for naming consistency
- Compare coverage map against requirements model to identify gaps
- Return gap list to parent agent for targeted test case generation

---

## Input

| Input | Source |
|-------|--------|
| Existing feature file paths | `input.existingFeatureFiles` from pipeline state |
| Requirements model | `stage1_output` from pipeline state |

---

## Output

```json
{
  "coverageMap": {
    "functionalAreas": ["Area1", "Area2"],
    "stateTransitions": ["Pending→Approved", "Draft→Submitted"],
    "authorizations": ["Approval", "Rejection", "Same-user blocking"],
    "integrations": ["T24 success", "CCN failure"],
    "userVariants": ["Client", "Employee", "Admin"],
    "validations": ["IBAN format", "Name check"],
    "edgeCases": ["Concurrent updates"]
  },
  "vocabulary": {
    "actionVerbs": ["View", "Create", "Edit", "Approve", "Reject"],
    "objects": ["Account", "Contract", "Request", "Nominated Account"],
    "contexts": ["via Internet Banking", "in MORe", "for NL region"],
    "tags": ["@More_01", "@Automated", "@High", "@NL"]
  },
  "gapList": {
    "missingFunctionalAreas": [],
    "missingStateTransitions": [],
    "missingAuthorizations": [],
    "missingIntegrations": [],
    "missingUserVariants": [],
    "missingValidations": [],
    "missingEdgeCases": []
  },
  "alreadyCovered": [
    {
      "requirementId": "FA-001",
      "coveredBy": ["FeatureName.feature - Scenario: XYZ"],
      "coverageLevel": "full | partial"
    }
  ],
  "metrics": {
    "existingScenarios": 0,
    "requirementsCovered": 0,
    "requirementsTotal": 0,
    "currentCoverage": 0.0,
    "gapsIdentified": 0
  }
}
```

---

## Algorithm

```
1. PARSE EXISTING FEATURE FILES
   For each .feature file:
     - Extract all scenario names and descriptions
     - Parse Given/When/Then steps to understand test flow
     - Identify covered functional areas
     - Catalog state transitions tested
     - List authorization scenarios (approve/reject/same-user)
     - Map integration tests (system calls, API tests)
     - Extract user type variants tested
     - Note validation rules tested
     - Record edge cases covered
     - Extract vocabulary (verbs, nouns, contexts)
     - Identify naming patterns
     - Record tag patterns (@More_XX, @Automated, etc.)

2. BUILD COVERAGE MAP
   Aggregate all parsed data into coverageMap structure

3. BUILD VOCABULARY CATALOG
   Extract consistent naming for parent agent to use

4. COMPARE AGAINST REQUIREMENTS
   For each item in stage1_output.requirementsMap:
     IF item found in coverageMap:
       Add to alreadyCovered with coverage level
     ELSE:
       Add to gapList

5. CALCULATE METRICS
   - Count scenarios, coverage, gaps
   - Return to parent agent
```

---

## Coverage Modes

| Mode | Parent Behavior After Receiving Gap Data |
|------|------------------------------------------|
| **gap_analysis** | Generate TCs ONLY for items in gapList |
| **full** | Generate all TCs, flag already-covered items |
| **comprehensive** | Generate all TCs + recommend improvements to existing |
