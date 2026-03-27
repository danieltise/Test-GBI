# Skill: Formatting

## Overview

Shared skill for consistent output formatting across all pipeline stages. Ensures test cases, feature files, code, and reports follow established templates.

---

## Capabilities

### 1. Test Case Formatting (Zephyr-Ready)

Template for every test case:

```markdown
#### TC-###: [Action] [Object] [Context] [(Variant)]
- **Objective:** Verify that [specific behavior/outcome]
- **Preconditions:** 
  - [Precondition 1]
  - [Precondition 2]
- **Test Data:**
  - [Key data values needed]
- **Steps:**
  1. [Action 1]
  2. [Action 2]
- **Expected Result:** 
  - [Verification point 1]
  - [Verification point 2]
- **Related Requirements:** [REQ-ID1, REQ-ID2]
- **Priority:** High/Medium/Low
- **Region:** NL/DE/Both
- **Labels:** [Component, Type]
- **Notes:** [Optional: edge cases, open questions]
```

### 2. Test Case Naming Convention

**Format:** `TC-###: [Action] [Object] [Context] [(Variant)]`

**Components:**
1. `TC-###` — Sequential three-digit number
2. `[Action]` — Verb: View, Add, Update, Change, Remove, Delete, Create, Authorize, Reject, Cancel
3. `[Object]` — Entity: Account, Nominated Account, Posting Restriction, Application
4. `[Context]` — Where/how: via Internet Banking, in MORe, (NL), (DE)
5. `[(Variant)]` — Optional: (Full Happy Path), (Same User Blocked)

**Rules:**
- Under 80 characters
- Specific but concise
- Include region if multi-region
- Include user type if relevant

### 3. Test Case Pack Document Structure

Required sections in order:
1. Document Purpose
2. Scenario-Thinking Patterns
3. Test Case Coverage (grouped by functional area)
4. Documented Requirements NOT Tested
5. Edge Cases & Open Questions
6. Traceability Matrix
7. Test Coverage Summary

### 4. Feature File Formatting

```gherkin
Feature: X.FeatureName

@More_XX @Automated @RecommendedForAutomation
Scenario Outline: Descriptive title (happy flow)
    Given precondition steps
    When action steps
    Then verification steps

    Examples:
        | param1 | param2 |
        | value1 | value2 |
```

### 5. CSV Export Formatting (Zephyr Import)

```csv
TestCaseID,Summary,Preconditions,TestSteps,ExpectedResult,Priority,Labels,Component,LinkedRequirements,Region,Status
```

- Multiline fields use `\n` separator
- Fields with commas wrapped in double quotes
- UTF-8 encoding

### 6. Traceability Matrix Format

```markdown
| Test Case | Requirements | Functional Area | Priority | Region | Test Type |
|-----------|-------------|-----------------|----------|--------|-----------|
| TC-001 | FA-001, ST-001 | Account View | High | NL | HappyPath |
```

### 7. Coverage Summary Format

```markdown
## Test Coverage Summary

| Metric | Value |
|--------|-------|
| Total Test Cases | {N} |
| By Priority | High: {N}, Medium: {N}, Low: {N} |
| By Region | NL: {N}, DE: {N}, Both: {N} |
| Coverage | {X}% |
```

---

## Used By

| Agent | Purpose |
|-------|---------|
| [2_TestDesignAgent](../2_TestDesignAgent.md) | Format test case pack output |
| [3_HumanExtractionGate](../3_HumanExtractionGate.md) | Present Zephyr-friendly format |
| [4_AutomationGenerationAgent](../4_AutomationGenerationAgent.md) | Feature file formatting |
| [6_ExportAgent](../6_ExportAgent.md) | CSV and report formatting |
